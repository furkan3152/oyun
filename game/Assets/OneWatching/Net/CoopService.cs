using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using Unity.Collections;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using UnityEngine;
using Object = UnityEngine.Object;
namespace OneWatching.Coop
{
    /// <summary>
    /// Two player session. The host owns the truth: enemies, doors, power, loose props, the story beat. Each machine owns its player.
    /// The connection is Netcode for GameObjects over Unity Transport; the game's own compact messages run on top of it, because
    /// everything that has to be copied lives behind the Core interfaces and the scene is built by code.
    /// This file: connection, handshake, seats, clock, message pump. World.cs: what is copied. Night.cs: panels and things. Duo.cs: the night for two. Rules.cs: run flow, signs, choices.
    /// </summary>
    [ServiceProvider(40)]
    public sealed partial class CoopService : MonoBehaviour, ICoop
    {
        const string Channel = "ow"; const int MaxMessage = 32 * 1024, Unfragmented = 1100; const float JoinTimeout = 14f;

        NetworkManager nm; UnityTransport transport; ISessionProvider provider; readonly LanSearch lan = new();
        readonly WireWriter w = new(); byte[] rx = new byte[2048]; readonly ClockSync clock = new(); RateLimit inLimit = new(500, 1000);
        ulong partnerId, seatToken, nextId, deadId; bool partnerWire; string joinedWith; float clockIn; int runSeed; bool hostLeft, stopping; CancellationTokenSource life; Hello hello; bool helloReady;

        public bool IsHost { get; private set; } public bool Active => link != CoopLink.Off && (IsHost || link != CoopLink.Solo); public string RoomCode { get; private set; }
        public CoopRole Role { get; private set; } public CoopRole PartnerRole => (CoopRole)(1 - (int)Role); public bool PartnerConnected => link == CoopLink.Together;
        CoopLink link; public CoopLink Link => link; public event Action<CoopLink> LinkChanged; public event Action<string, string> Message; public string LastError { get; private set; }
        public float RttMs => clock.Rtt * 1000f; public double SharedTime => IsHost || !clock.Ready ? Local : clock.Now(Local); static double Local => Time.realtimeSinceStartupAsDouble;
        static bool InRun => G.Game != null && !G.Game.InMenu && G.Game.Mode == GameMode.Coop;
        public bool Solo => InRun && link != CoopLink.Together && link != CoopLink.Reconnecting;
        static IPlayer Me => G.Player is Object o ? (o ? G.Player : null) : G.Player;

        void Awake()
        {
            if (G.Net is Object other && other) { Destroy(this); return; }
            G.Net = this; life = new CancellationTokenSource(); Role = CoopRole.Danny;
            Ev.RunStarted += OnRunStarted; Ev.MenuEntered += OnMenu; Ev.BeatStarted += OnBeat; Ev.Noise += OnNoise; OpenNight();
        }
        void Start()
        {
            var c = G.Game?.Cmd; if (c == null) return;
            bad = new BadLine(c.Num("lag", 0), c.Num("jitter", 0), c.Num("loss", 0) / 100f, (int)c.Num("seed", 1)); if (!bad.On) bad = null; string duo = c.Str("duo"); // two copies on one machine: docs/tech/integration-notes.md
            if (duo != null) AutoplayBot.BackForTwo = () => _ = duo == "host" ? FlagHost(c, true) : FlagJoin("127.0.0.1:" + DirectProvider.Port);
            if (duo == "host" || c.Has("coophost")) _ = FlagHost(c, c.Has("continue")); else if (duo == "join") _ = FlagJoin("127.0.0.1:" + DirectProvider.Port); else if (c.Str("coopjoin") != null) _ = FlagJoin(c.Str("coopjoin"));
        }
        async Awaitable FlagHost(CommandLine c, bool goesOn)
        {
            try
            {
                if (!await Host(life.Token)) { Debug.LogWarning("Co-op: -coophost failed: " + LastError); return; }
                while (link != CoopLink.Together) await Awaitable.NextFrameAsync(life.Token);
                if (G.Game.InMenu) { if (goesOn && G.Game.HasSaveFor(GameMode.Coop)) G.Game.Continue(GameMode.Coop); else G.Game.NewRun(GameMode.Coop, Enum.TryParse(c.Str("difficulty", "Creator"), true, out Difficulty d) ? d : Difficulty.Creator, FullName(c.Str("checkpoint"))); }
            }
            catch (OperationCanceledException) { }
        }
        /** "co3.05" is enough on the command line; the friend is told the whole name */ static string FullName(string beat) { if (beat != null && G.Story?.BeatIds is { } l) foreach (var b in l) if (b == beat || Beats.Short(b) == beat) return b; return beat; }
        async Awaitable FlagJoin(string to)
        {
            try { for (int i = 0; i < 20 && link == CoopLink.Off; i++) if (!await Join(to, life.Token)) await Awaitable.WaitForSecondsAsync(1f, life.Token); if (link == CoopLink.Off) Debug.LogWarning("Co-op: -coopjoin failed: " + LastError); }
            catch (OperationCanceledException) { }
        }
        void OnDestroy()
        {
            if (life == null) return; life.Cancel(); CloseDoor(true); CloseNight(); lan.Dispose(); Ev.RunStarted -= OnRunStarted; Ev.MenuEntered -= OnMenu; Ev.BeatStarted -= OnBeat; Ev.Noise -= OnNoise;
            if (nm) { if (nm.IsListening) nm.Shutdown(true); Destroy(nm.gameObject); } if (ReferenceEquals(G.Net, this)) G.Net = null;
        }

        void Go(CoopLink to)
        {
            if (link == to) return; bool was = PartnerConnected, linked = link is CoopLink.Together or CoopLink.Reconnecting; link = to; bool now = PartnerConnected;
            if (now) OnTogether(); else if (linked && to != CoopLink.Reconnecting) OnApart(); // a short drop keeps the avatar standing where it was
            if (was != now) Ev.PartnerChanged?.Invoke(now);
            LinkChanged?.Invoke(to);
        }
        bool Fail(string lineId) { LastError = lineId; return false; }

        // ---- opening and joining
        Hello Me_()
        {
            if (!helloReady)
            {
                uint h = 0; try { h = Handshake.Fnv(Shipped.Bytes("layout.json") ?? throw new FileNotFoundException("layout.json")); foreach (var (file, text) in Shipped.All("lines")) h = Handshake.Fnv(text, Handshake.Fnv(file, h)); /* the same mall with another story in it: what one of them hears the other one has never heard of */ h = Handshake.Fnv(Shipped.Text("mind.json"), h); } catch (IOException e) { Debug.LogWarning("Co-op: the files of the game are not readable for the version check: " + e.Message); }
                hello = new Hello { Protocol = Handshake.Protocol, Build = Application.version.Length > 24 ? Application.version.Substring(0, 24) : Application.version, Content = h }; helloReady = true;
            }
            return hello;
        }
        public void PreferRole(CoopRole role) { if (link == CoopLink.Off) { Role = role; G.Game?.SetMeta("coop.role", (int)role); } }

        void EnsureManager()
        {
            if (nm) return;
            var go = new GameObject("CoopConnection"); go.SetActive(false); transport = go.AddComponent<UnityTransport>(); nm = go.AddComponent<NetworkManager>();
            transport.ConnectTimeoutMS = 1000; transport.MaxConnectAttempts = 10; transport.DisconnectTimeoutMS = 8000; transport.HeartbeatTimeoutMS = 500;
            nm.LogLevel = LogLevel.Error; nm.RunInBackground = true;
            nm.NetworkConfig = new NetworkConfig { NetworkTransport = transport, ConnectionApproval = true, EnableSceneManagement = false, ForceSamePrefabs = false, TickRate = 30, ClientConnectionBufferTimeout = 8, ProtocolVersion = Handshake.Protocol };
            nm.ConnectionApprovalCallback = Approve; nm.OnConnectionEvent += OnConnection; nm.OnTransportFailure += OnTransportFailure; go.SetActive(true);
        }
        async Awaitable Settled(CancellationToken ct) { EnsureManager(); if (nm.IsListening && !nm.ShutdownInProgress) nm.Shutdown(true); double limit = Local + 3; while ((nm.ShutdownInProgress || nm.IsListening) && Local < limit) await Awaitable.NextFrameAsync(ct); }

        public async Awaitable<bool> Host(CancellationToken ct)
        {
            Leave(); LastError = null; using var both = CancellationTokenSource.CreateLinkedTokenSource(ct, life.Token);
            if (G.Game != null) Role = (CoopRole)Mathf.Clamp(G.Game.Meta("coop.role", (int)Role), 0, 1);
            stopping = false; IsHost = true; Go(CoopLink.Hosting);
            try
            {
                await Settled(both.Token); provider = SessionProviders.ForHost(); string code = null;
                for (int attempt = 0; attempt < 3 && !nm.IsListening; attempt++)
                {
                    code = await provider.PrepareHost(transport, attempt, both.Token); if (stopping) return false;
                    nm.NetworkConfig.ConnectionData = Handshake.Write(Me_()); if (nm.StartHost()) break;
                    await Settled(both.Token);
                }
                if (!nm.IsListening) { Close(); return Fail("co_err_port"); }
                nm.CustomMessagingManager.RegisterNamedMessageHandler(Channel, OnWire);
                RoomCode = code; seatToken = 0; runSeed = NewSeed(); Fresh();
                if (provider is DirectProvider) { var h = Me_(); h.WantedRole = (byte)Role; lan.Announce(h, transport.ConnectionData.Port); if (AskRouter) _ = OpenDoor(transport.ConnectionData.Port); }
                return true;
            }
            catch (OperationCanceledException) { Close(); return Fail(null); }
            catch (SessionException e) { Debug.LogWarning("Co-op: cannot open a room: " + (e.InnerException?.Message ?? e.LineId)); Close(); return Fail(e.LineId); }
        }

        public async Awaitable<bool> Join(string codeOrIp, CancellationToken ct)
        {
            Leave(); LastError = null; provider = SessionProviders.ForCode(codeOrIp); if (provider == null) return Fail("co_err_code");
            stopping = false; IsHost = false; Go(CoopLink.Joining); using var both = CancellationTokenSource.CreateLinkedTokenSource(ct, life.Token);
            try { if (await Connect(codeOrIp, both.Token)) { joinedWith = codeOrIp; return true; } Close(); return false; }
            catch (OperationCanceledException) { Close(); return Fail(null); }
        }
        async Awaitable<bool> Connect(string code, CancellationToken ct)
        {
            try { await Settled(ct); await provider.PrepareJoin(transport, code, ct); }
            catch (SessionException e) { return Fail(e.LineId); }
            var h = Me_(); h.WantedRole = (byte)Role; h.Token = seatToken; nm.NetworkConfig.ConnectionData = Handshake.Write(h); clock.Reset(); partnerWire = false; welcomed = false;
            if (!nm.StartClient()) return Fail("co_err_unreachable");
            nm.CustomMessagingManager.RegisterNamedMessageHandler(Channel, OnWire);
            double limit = Local + (link is CoopLink.Reconnecting or CoopLink.Solo ? 5f : JoinTimeout);
            while (!welcomed)
            {
                if (stopping) return Fail(null);
                if (!nm.IsListening || nm.ShutdownInProgress || Local > limit) { string why = nm.DisconnectReason; return Fail(why != null && why.StartsWith("co_err_") ? why : "co_err_unreachable"); }
                await Awaitable.NextFrameAsync(ct);
            }
            return true;
        }
        bool welcomed;

        public void Leave()
        {
            if (link == CoopLink.Off) return; if (partnerWire) { w.Begin(Msg.Bye); Deliver(w.Buf, w.Len, true); }
            stopping = true; Close();
        }
        void Close()
        {
            CloseDoor(false); bad?.Clear(); friends = null; theyLoad = iLoad = waitingForHost = false; lan.StopAnnounce(); StopWorld(); partnerWire = false; joinedWith = null; seatToken = IsHost ? 0 : seatToken; RoomCode = null; provider?.Closed();
            if (nm && nm.IsListening && !nm.ShutdownInProgress) nm.Shutdown(); IsHost = false; Go(CoopLink.Off);
        }

        // ---- connection events
        void Approve(NetworkManager.ConnectionApprovalRequest q, NetworkManager.ConnectionApprovalResponse a)
        {
            a.CreatePlayerObject = false; if (q.ClientNetworkId == NetworkManager.ServerClientId) { a.Approved = true; return; }
            var r = Handshake.Decide(q.Payload, Me_(), partnerWire || (nextId != 0 && nm.PendingClients.Count > 1), seatToken, out _);
            a.Approved = r is GateResult.Accept or GateResult.Rejoin; if (!a.Approved) { a.Reason = Handshake.LineId(r); return; }
            if (r == GateResult.Rejoin && partnerWire) { deadId = partnerId; partnerWire = false; if (InRun && link == CoopLink.Together) Go(CoopLink.Reconnecting); }
            nextId = q.ClientNetworkId; if (r == GateResult.Accept) { seatToken = 0; }
        }
        void OnConnection(NetworkManager m, ConnectionEventData e)
        {
            if (stopping) return;
            if (IsHost)
            {
                if (e.ClientId == NetworkManager.ServerClientId) return;
                if (e.EventType == ConnectionEvent.ClientConnected && e.ClientId == nextId) { nextId = 0; Seat(e.ClientId); }
                else if (e.EventType == ConnectionEvent.ClientDisconnected && partnerWire && e.ClientId == partnerId) Lost(false);
            }
            else if (e.EventType == ConnectionEvent.ClientConnected) { partnerId = NetworkManager.ServerClientId; partnerWire = true; }
            else if (e.EventType == ConnectionEvent.ClientDisconnected && partnerWire) Lost(false);
        }
        void OnTransportFailure() { Debug.LogWarning("Co-op: the network adapter failed."); LastError = "co_err_network"; if (IsHost) { Lost(true); Close(); } else Lost(false); }

        /// <summary>Host: a guest sits down. During a run he comes in at once, at this step; the same player after a short drop simply goes on.</summary>
        void Seat(ulong id)
        {
            partnerId = id; partnerWire = true; bool same = seatToken != 0, quick = same && link == CoopLink.Reconnecting; if (!same) { seatToken = Token(); partnerPosts.Clear(); }
            guard.Reset(); inLimit = new RateLimit(500, 1000); watch.Back(); furtherTaken = false; bad?.Clear(); friends = null; bool enters = InRun && !quick; if (enters) { theyLoad = true; loadLimit = Local + LoadLongest; }
            w.Begin(Msg.Welcome).U32((uint)seatToken).U32((uint)(seatToken >> 32)).U8((byte)PartnerRole).U32((uint)runSeed).Bool(quick).Bool(InRun).F64(Local); Send(true);
            lan.StopAnnounce(); Go(CoopLink.Together); if (enters) { SendBegin(null); } else if (quick) Say("co_partner_back");
        }
        void ReadWelcome(ref WireReader r)
        {
            ulong lo = r.U32(); ulong token = lo | (ulong)r.U32() << 32; var role = (CoopRole)(r.U8() & 1); int seed = (int)r.U32(); bool quick = r.Bool(), running = r.Bool(); r.F64(); if (!r.Ok) return; quick &= link == CoopLink.Reconnecting && token == seatToken; seatToken = token; watch.Back(); offered = false; welcomed = true;
            if (InRun && !quick) { if (link == CoopLink.Reconnecting) Go(CoopLink.Solo); waitingForHost = true; Role = role; if (!running) Offer(); return; } // he goes on alone until the night begins again over there; what he has reached is offered
            Role = role; runSeed = seed; if (!quick) Fresh(); Go(CoopLink.Together); if (quick) Say("co_partner_back"); else if (!running) Offer();
        }

        /// <summary>The line is dead or the partner said goodbye.</summary>
        void Lost(bool goodbye)
        {
            if (link == CoopLink.Off) return; partnerWire = false; theyLoad = false; bool ran = InRun; string why = !IsHost && nm ? nm.DisconnectReason : null; bool refused = why != null && why.StartsWith("co_err_");
            if (IsHost)
            {
                if (!ran) { Go(CoopLink.Hosting); if (provider is DirectProvider) { var h = Me_(); h.WantedRole = (byte)Role; lan.Announce(h, transport.ConnectionData.Port); } return; }
                Go(goodbye ? CoopLink.Solo : CoopLink.Reconnecting); if (goodbye) GoSolo(); return;
            }
            if (link == CoopLink.Joining) return; if (!ran || joinedWith == null) { LastError = goodbye ? "co_err_host_left" : refused ? why : "co_err_lost"; Close(); return; }
            if (link == CoopLink.Solo) { waitingForHost = false; _ = Knock(); return; } // the other one closed the game again before the night began
            if (goodbye || refused) { Go(CoopLink.Solo); GoSolo(); return; } Go(CoopLink.Reconnecting); _ = Knock();
        }
        static ulong Token() { var b = Guid.NewGuid().ToByteArray(); return BitConverter.ToUInt64(b, 0) ^ BitConverter.ToUInt64(b, 8) | 1ul; }
        static int NewSeed() { int forced = (int)(G.Game?.Cmd?.Num("seed", 0) ?? 0); return forced != 0 ? forced : (int)(Token() & 0x7FFFFFFF); }

        // ---- LAN list
        public void StartSearch() => lan.Start(Me_()); public void StopSearch() => lan.Stop(); public IReadOnlyList<LanGame> Found => lan.Poll();

        // ---- pump
        /// <summary>Sends what is in w.</summary>
        void Send(bool reliable)
        {
            if (!partnerWire || !nm || !nm.IsListening || nm.CustomMessagingManager == null || w.Len > MaxMessage) return;
            if (!reliable && w.Len > Unfragmented) reliable = true;
            if (bad == null) { Deliver(w.Buf, w.Len, reliable); return; } var copy = new byte[w.Len]; Array.Copy(w.Buf, copy, w.Len); bad.Send(Local, copy, reliable);
        }
        void Deliver(byte[] data, int n, bool reliable)
        {
            if (!partnerWire || !nm || !nm.IsListening || nm.CustomMessagingManager == null) return; using var b = new FastBufferWriter(n, Allocator.Temp); b.WriteBytesSafe(data, n);
            nm.CustomMessagingManager.SendNamedMessage(Channel, partnerId, b, !reliable ? NetworkDelivery.UnreliableSequenced : n > Unfragmented ? NetworkDelivery.ReliableFragmentedSequenced : NetworkDelivery.ReliableSequenced);
        }
        void OnWire(ulong from, FastBufferReader data)
        {
            if (IsHost && (!partnerWire || from != partnerId)) return; if (!IsHost && from != NetworkManager.ServerClientId) return; if (!IsHost) { partnerId = from; partnerWire = true; }
            int n = data.Length - data.Position; if (n < 1 || n > MaxMessage || !inLimit.Take(Local)) return;
            if (rx.Length < n) rx = new byte[Mathf.NextPowerOfTwo(n)]; data.ReadBytesSafe(ref rx, n);
            var r = new WireReader(rx, n); var m = (Msg)r.U8();
            try { Receive(m, ref r); }
            catch (Exception e) when (e is KeyNotFoundException or ArgumentException or InvalidOperationException) { Debug.LogWarning($"Co-op: message {m} was refused: {e.Message}"); }
        }

        void Update()
        {
            if (link == CoopLink.Off) { if (InRun && night != null) TickDuo(Time.unscaledDeltaTime); return; } if (deadId != 0) { ulong d = deadId; deadId = 0; nm.DisconnectClient(d); } float dt = Time.unscaledDeltaTime;
            if (bad != null) while (bad.Next(Local, out var late, out bool sure)) Deliver(late, late.Length, sure); TickLine(dt);
            if (IsHost && link == CoopLink.Hosting && InRun) Go(CoopLink.Solo);
            if (partnerWire)
            {
                if (!IsHost) { clock.Tick(dt); clockIn -= dt; if (clockIn <= 0) { clockIn = clock.Ready ? 0.5f : 0.1f; w.Begin(Msg.Clock).F64(Local); Send(false); } }
                if (guard.Abusive) { Debug.LogWarning("Co-op: the partner's data makes no sense, connection closed."); if (IsHost) nm.DisconnectClient(partnerId, "co_err_kicked"); else Leave(); guard.Reset(); return; }
            }
            TickWorld(dt); TickRules(); if (InRun && !iLoad) TickDuo(dt);
        }
        void LateUpdate() { if (link != CoopLink.Off) ShowWorld(Time.unscaledDeltaTime); }

        static string T(string id) => G.Lines != null && G.Lines.Has(id) ? G.Lines.Get(id).Text : null;
        /// <summary>A short message with the partner's name filled in.</summary>
        void Say(string id, float seconds = 3f) { var t = T(id); if (t != null) G.UI?.Toast(Named(t), seconds); }
        string Named(string t) => t.Replace("{partner}", PartnerName); internal string Text(string id) { var t = T(id); return t == null ? id : Named(t); }
        string PartnerName => T(PartnerRole == CoopRole.Zoe ? "who_zoe" : "who_danny") ?? PartnerRole.ToString(); string MyName => T(Role == CoopRole.Zoe ? "who_zoe" : "who_danny") ?? Role.ToString();
    }
}
