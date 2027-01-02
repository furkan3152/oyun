using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
namespace OneWatching.Coop
{
    // Run flow, signs, secrets, split knowledge.
    public sealed partial class CoopService
    {
        readonly StoryFollow follow = new(); readonly SecretVault vault = new(); readonly MeetBook meets = new();
        readonly Dictionary<string, string> posts = new(), partnerPosts = new(); readonly Dictionary<string, (int danny, int zoe)> secrets = new();
        int epoch; string lastHostBeat; bool startingFromHost, /** the host has begun and this copy is still loading: when the line goes now, the night begins all the same, and from there he knocks */ called;

        void ResetRules() { follow.Reset(); vault.Clear(); meets.Clear(); secrets.Clear(); ClearCaughtLocal(); ClearPartnerCaught(); epoch = 0; lastHostBeat = null; }

        // ---- run flow
        void OnRunStarted()
        {
            iLoad = false; if (G.Game.Mode != GameMode.Coop) { night = null; if (link != CoopLink.Off) Leave(); return; } if (IsHost || link == CoopLink.Off) { if (G.Game.Cmd == null || G.Game.Cmd.Num("seed", 0) == 0) runSeed = NewSeed(); Fresh(); }
            TakeUpNight(); if (!IsHost) return; Tables(); lan.StopAnnounce(); friends = null; if (partnerWire) SendBegin(null);
        }
        /// <summary>To a guest who is waiting, or who comes in while they play: where the night is, and where he wakes up.</summary>
        void SendBegin(string beat)
        {
            beat ??= lastHostBeat ?? G.Game.LastCheckpoint; if (night != null && beat != null && night.Beat != beat && KnownBeat(beat)) night.Enter(beat); theyLoad = true; loadLimit = Local + LoadLongest; var s = standIn.Transform;
            w.Begin(Msg.Begin).U32((uint)runSeed).U8((byte)G.Game.Difficulty).Str(beat != null && KnownBeat(beat) ? beat : "").Bool(s != null).V3(s ? s.position : Vector3.zero).Angle(s ? s.eulerAngles.y : 0f); Raw(night != null ? night.ToBytes() : Array.Empty<byte>()); Send(true);
        }
        void ReadBegin(ref WireReader r)
        {
            int seed = (int)r.U32(); int dif = r.U8(); string beat = r.Str(RemoteGuard.MaxKey); bool wakes = r.Bool(); var at = r.V3(); float yaw = r.Angle(); var b = Raw(ref r); if (!r.Ok || dif > (int)Difficulty.Lost || (beat != "" && !KnownBeat(beat)) || wakes && !RemoteGuard.InWorld(at)) return; var s = CoopState.FromBytes(b);
            if (waitingForHost && !offered && InRun && night != null && s != null && s.RunId == night.RunId && CoopState.Further(night, s)) { offered = true; Offer(); return; } // he has got further: the host answers with a new beginning
            waitingForHost = false; standIn.End(); runSeed = seed; Fresh(); Tables(); hadMe = false; iLoad = true; wakeAt = wakes ? at : null; wakeYaw = yaw; Go(CoopLink.Together); if (s != null && beat != "" && s.Beat != beat) s.Enter(beat);
            startingFromHost = true; try { if (s != null) G.Game.StartNight((Difficulty)dif, s); else G.Game.NewRun(GameMode.Coop, (Difficulty)dif, beat == "" ? null : beat); } finally { startingFromHost = false; } called = !InRun;
        }
        static bool KnownBeat(string b) { var l = G.Story?.BeatIds; if (l == null) return RemoteGuard.GoodName(b, RemoteGuard.MaxKey); for (int i = 0; i < l.Count; i++) if (l[i] == b) return true; return false; }
        void OnBeat(string beat)
        {
            if (!InRun) return; NightBeat(beat); if (link == CoopLink.Off || !IsHost) return; epoch = (epoch + 1) & 0xFFFF; lastHostBeat = beat; if (PartnerConnected) { w.Begin(Msg.Beat).U16((ushort)epoch).Str(beat); Send(true); }
        }
        void OnMenu() { hadMe = false; night = null; standIn.End(); if (link != CoopLink.Off && !startingFromHost && (wasInRun || called)) Leave(); wasInRun = false; if (!startingFromHost) called = false; }
        bool wasInRun;

        // ---- messages
        void Receive(Msg m, ref WireReader r)
        {
            bool host = IsHost;
            switch (m)
            {
                case Msg.Clock when host: { double t = r.F64(); if (!r.Ok) return; w.Begin(Msg.ClockReply).F64(t).F64(Local); Send(false); break; }
                case Msg.ClockReply when !host: { double a = r.F64(), b = r.F64(); if (r.Ok) clock.Add(a, b, Local); break; }
                case Msg.Welcome when !host: ReadWelcome(ref r); break;
                case Msg.Begin when !host: ReadBegin(ref r); break;
                case Msg.Further when host: ReadFurther(ref r); break;
                case Msg.SaveAck when host: { uint k = r.U32(); if (r.Ok && acks.Take(Local)) acked = k; break; }
                case Msg.Bye: { bool h = host; ulong id = partnerId; Lost(true); if (h) nm.DisconnectClient(id); break; }
                case Msg.User: { if (!users.Take(Local)) return; string t = r.Str(RemoteGuard.MaxType), j = r.Str(RemoteGuard.MaxJson); if (r.Ok && RemoteGuard.GoodName(t)) Message?.Invoke(t, j); break; }
                case Msg.Post: { string k = r.Str(RemoteGuard.MaxKey), j = r.Str(RemoteGuard.MaxJson); if (r.Ok && RemoteGuard.GoodName(k, RemoteGuard.MaxKey) && (partnerPosts.Count < RemoteGuard.MaxPosts || partnerPosts.ContainsKey(k))) partnerPosts[k] = j; break; }
                default: if (InRun && PartnerConnected) InGame(m, ref r); break;
            }
        }
        void InGame(Msg m, ref WireReader r)
        {
            bool host = IsHost;
            switch (m)
            {
                case Msg.Avatar: ReadAvatar(ref r); break;
                case Msg.Panel: case Msg.Switch: case Msg.Thing: case Msg.Book: case Msg.Dial: ReadNight(m, ref r); break;
                case Msg.State when !host: ReadState(ref r); break;
                case Msg.Tuck: ReadTuck(ref r); break;
                case Msg.Joined when host: if (theyLoad) { theyLoad = false; if (standIn.Transform is { } figure && figure) G.Audio?.Sfx("friend_wake", figure.position + Vector3.up * 1.4f, 1f); /* in the middle of the figure somebody draws breath */ standIn.End(); Say("co_partner_back"); } watch.Back(); Resend(); TellEverything(); if (night != null) SendState(Whole); if (lastHostBeat != null) { w.Begin(Msg.Beat).U16((ushort)epoch).Str(lastHostBeat); Send(true); } break; // the guest's mall is loaded
                case Msg.Seen when host: ReadSeen(ref r); break;
                case Msg.Names when !host: ReadNames(ref r); break;
                case Msg.Horde when !host: ReadHorde(ref r); break;
                case Msg.Despawn when !host: ReadDespawn(ref r); break;
                case Msg.Door when !host: ReadDoor(ref r); break;
                case Msg.DoorAsk when host: ReadDoorAsk(ref r); break;
                case Msg.Power when !host: ReadPower(ref r); break;
                case Msg.Prop: ReadProps(ref r); break;
                case Msg.PropDrop when host: ReadDrop(ref r); break;
                case Msg.PropClaim when host: ReadClaim(ref r); break;
                case Msg.PropClaimReply when !host: ReadClaimReply(ref r); break;
                case Msg.Beat when !host: { int e = r.U16(); string b = r.Str(RemoteGuard.MaxKey); if (!r.Ok || !KnownBeat(b) || (e == epoch && follow.Beat == b)) return; epoch = e; follow.HostBeat(b, G.Story?.BeatIds, G.Story?.CurrentBeat, b.StartsWith("co", StringComparison.Ordinal)); break; }
                case Msg.Arrive when host: { string p = r.Str(RemoteGuard.MaxKey); bool here = r.Bool(); if (!r.Ok || !RemoteGuard.GoodName(p, RemoteGuard.MaxKey)) return; if (!here) meets.Leave(p, PartnerRole); else if (meets.Arrive(p, PartnerRole)) { w.Begin(Msg.ArriveBoth).Str(p); Send(true); } break; }
                case Msg.ArriveBoth when !host: { string p = r.Str(RemoteGuard.MaxKey); if (r.Ok) meets.MarkBoth(p); break; }
                case Msg.Secret when host: { string id = r.Str(RemoteGuard.MaxKey + 8); int o = r.U8(); if (r.Ok && o < 100 && RemoteGuard.GoodName(id, RemoteGuard.MaxKey + 8) && vault.Lock(id, PartnerRole, o)) Reveal(id); break; }
                case Msg.SecretBoth when !host: { string id = r.Str(RemoteGuard.MaxKey + 8); int d = r.U8(), z = r.U8(); if (r.Ok) secrets[id] = (d, z); break; }
                case Msg.Caught when host: { string c = r.Str(48); if (r.Ok && Me != null && hasFrame && askCatch.Take(Local) && watch.MayCatch && Free(He)) Judge(He, Short(c)); break; }
                case Msg.Ping: { int k = r.U8(); if (r.Ok && k <= (int)PingKind.Here && noises.Take(Local)) ShowPing((PingKind)k, false); break; }
                case Msg.Noise when host: { var p = r.V3(); float loud = r.Unit(); if (r.Ok && noises.Take(Local) && guard.CanReach(p, 14f)) G.Enemies?.MakeNoise(p, loud, "partner"); break; }
            }
        }

        void TickRules()
        {
            wasInRun |= InRun; if (!InRun || iLoad || !PartnerConnected) return; if (!IsHost && follow.Tick(Time.deltaTime, G.Story?.CurrentBeat, Me == null || Me.Dead) == FollowAction.Start && G.Story != null) { ClearCaughtLocal(); ClearPartnerCaught(); hadMe = false; G.Story.Start(follow.Beat); } PingInput();
        }
        void OnNoise(Vector3 p, float loud, string who) { if (IsHost || !InRun || !PartnerConnected || !noises.Take(Local)) return; w.Begin(Msg.Noise).V3(p).Unit(loud); Send(true); }

        // ---- talking without a microphone
        ButtonControl padHold; double talkSince = -1; bool pinged, signed; static readonly Key[] digits = { Key.Digit1, Key.Digit2, Key.Digit3, Key.Digit4 };
        void PingInput()
        {
            if (HandInHand) { EndPad(); signed = false; return; } // while they hold hands the same button squeezes
            if (G.Game.Paused || (G.UI != null && G.UI.PhoneOpen) || (G.Minigames != null && G.Minigames.Active)) { EndPad(); signed = false; return; }
            var kb = Keyboard.current; if (kb != null && !GameInput.Suspended) for (int i = 0; i < 4; i++) if (kb[digits[i]].wasPressedThisFrame) { Ping((PingKind)i); return; }
            if (padHold != null)
            {   // hold Talk on the pad, then a face button: up look, right don't look, left wait, down here
                var g = Gamepad.current; if (g == null) { EndPad(); return; } if (!pinged) { int k = g.buttonNorth.wasPressedThisFrame ? 0 : g.buttonEast.wasPressedThisFrame ? 1 : g.buttonWest.wasPressedThisFrame ? 2 : g.buttonSouth.wasPressedThisFrame ? 3 : -1; if (k >= 0) { pinged = true; Ping((PingKind)k); } }
                if (!padHold.isPressed) { bool tap = !pinged && Local - talkSince < 0.35; EndPad(); if (tap) Ping(Guess()); } return;
            }
            if (GameInput.UsingTouch) { bool here = GameInput.Hands.Held(GameAction.Talk) && !GameInput.Suspended; if (here) signed = true; else if (signed) { signed = false; if (!GameInput.Suspended) Ping(TouchRules.Sign(GameInput.Hands.LastSlide(GameAction.Talk)) is { } way ? (PingKind)way : Guess()); } return; } // slid up, right, left or down; a tap leaves it to him
            if (!GameInput.Down(GameAction.Talk)) return;
            if (GameInput.UsingGamepad && Gamepad.current != null) { foreach (var c in Gamepad.current.allControls) if (c is ButtonControl { isPressed: true } b && !b.synthetic) { padHold = b; break; } if (padHold != null) { talkSince = Local; pinged = false; GameInput.Suspend("coop_ping"); return; } }
            Ping(Guess());
        }
        void EndPad() { if (padHold == null) return; padHold = null; GameInput.Resume("coop_ping"); }
        /// <summary>One button: says the thing that matters most right now.</summary>
        PingKind Guess()
        {
            var e = G.Enemies; if (e == null || avatar == null) return PingKind.Here; var pk = e.Peeky; if (pk != null && pk.Transform && pk.Visible && PartnerInGaze(pk.Transform.position + Vector3.up * 2.2f, 25f)) return PingKind.DontLook;
            var l = e.Mannequins; for (int i = 0; i < l.Count; i++) { var m = l[i]; if (m != null && m.Transform && m.State is MannequinState.Stalker or MannequinState.Hunting && (m.Transform.position - avatar.Shown.Pos).sqrMagnitude < 100f && !PartnerInGaze(m.Transform.position + Vector3.up * 1.2f, 40f)) return PingKind.Look; }
            return PingKind.Here;
        }
        readonly RateLimit myPings = new(1.5, 3); static readonly string[] pingId = { "co_ping_look_", "co_ping_dont_", "co_ping_wait_", "co_ping_here_" };
        public void Ping(PingKind k) { if (!PartnerConnected || !myPings.Take(Local)) return; w.Begin(Msg.Ping).U8((byte)k); Send(true); ShowPing(k, true); }
        void ShowPing(PingKind k, bool mine)
        {
            string id = pingId[(int)k] + ((mine ? Role : PartnerRole) == CoopRole.Zoe ? "zoe" : "danny"), t = T(id); if (t == null) return; var from = mine ? Me?.Transform : avatar?.Transform;
            float s = G.Audio?.Say(id, from) ?? 0; G.UI?.Subtitle(mine ? MyName : PartnerName, t, Mathf.Max(1.4f, s)); Ev.Pinged?.Invoke(k, mine);
        }

        // ---- story helpers
        public void Send(string type, string json, bool reliable = true)
        { if (!partnerWire) return; if (!RemoteGuard.GoodName(type)) throw new ArgumentException($"co-op message type '{type}' must be ASCII letters, digits, _ . - : and at most {RemoteGuard.MaxType} long"); if (json != null && json.Length > RemoteGuard.MaxJson / 3) if (System.Text.Encoding.UTF8.GetByteCount(json) > RemoteGuard.MaxJson) throw new ArgumentException($"co-op message '{type}' is larger than {RemoteGuard.MaxJson} bytes"); w.Begin(Msg.User).Str(type).Str(json ?? ""); Send(reliable); }
        public void Post(string key, string json) { if (!RemoteGuard.GoodName(key, RemoteGuard.MaxKey)) throw new ArgumentException("bad co-op post key: " + key); posts[key] = json ?? ""; if (partnerWire) { w.Begin(Msg.Post).Str(key).Str(json ?? ""); Send(true); } }
        public string PartnerPost(string key) => partnerPosts.TryGetValue(key, out var v) ? v : null;
        public int SharedSeed(string topic) => Trust.Seed(runSeed, topic);
        public bool[] Clues(string topic, int count) { if (PartnerConnected) return Trust.Clues(SharedSeed(topic), count, Role); var all = new bool[count]; for (int i = 0; i < count; i++) all[i] = true; return all; }
        public int[] Figures(string topic, int count, int variants) => Trust.Figures(SharedSeed(topic), count, variants, Role);
        public bool IsOddFigure(string topic, int count, int index) => Trust.OddIndex(SharedSeed(topic), count) == index;

        public async Awaitable<bool> Meet(string point, float timeout, CancellationToken ct)
        {
            if (!PartnerConnected) return false; if (!RemoteGuard.GoodName(point, RemoteGuard.MaxKey)) throw new ArgumentException("bad meeting point name: " + point); bool ok = false;
            if (IsHost) { if (meets.Arrive(point, Role)) { w.Begin(Msg.ArriveBoth).Str(point); Send(true); } } else { w.Begin(Msg.Arrive).Str(point).Bool(true); Send(true); }
            try { for (float t = 0; t < timeout && link is CoopLink.Together or CoopLink.Reconnecting; t += Time.deltaTime) { if (meets.Both(point)) { ok = true; break; } await Awaitable.NextFrameAsync(ct); } return ok; }
            finally { if (ok) meets.Forget(point); else if (IsHost) meets.Leave(point, Role); else { w.Begin(Msg.Arrive).Str(point).Bool(false); Send(true); } }
        }
        public async Awaitable<SecretResult> Secret(string id, int option, float timeout, int fallback, CancellationToken ct)
        {
            if (option < 0) option = fallback; var alone = new SecretResult { Mine = option, Theirs = fallback }; if (!PartnerConnected) return alone; string key = id + ":" + epoch; secrets.Remove(key);
            if (IsHost) { if (vault.Lock(key, Role, option)) Reveal(key); } else { w.Begin(Msg.Secret).Str(key).U8((byte)option); Send(true); }
            for (float t = 0; ; t += Time.deltaTime)
            {
                if (secrets.TryGetValue(key, out var v)) { secrets.Remove(key); bool danny = Role == CoopRole.Danny; int theirs = danny ? v.zoe : v.danny; return new SecretResult { Mine = option, Theirs = theirs >= 100 ? theirs - 100 : theirs, TheyChose = theirs < 100 }; }
                if (link is not (CoopLink.Together or CoopLink.Reconnecting)) return alone;
                if (IsHost && t > timeout) { vault.Lock(key, PartnerRole, fallback + 100); Reveal(key); } else if (t > timeout + 5f) return alone; // +100 marks an answer nobody gave
                await Awaitable.NextFrameAsync(ct);
            }
        }
        void Reveal(string key) { if (!vault.Read(key, out int d, out int z)) return; secrets[key] = (d, z); w.Begin(Msg.SecretBoth).Str(key).U8((byte)d).U8((byte)z); Send(true); }
    }
}
