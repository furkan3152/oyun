using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Object = UnityEngine.Object;
namespace OneWatching.Coop
{
    // What is copied between the machines, and the shared gaze rule.
    public sealed partial class CoopService
    {
        const float AvatarEvery = 1f / 30f, HordeEvery = 1f / 20f, DoorEvery = 0.1f, PowerEvery = 0.25f, PropEvery = 1f / 15f; const int HordePerPacket = 48;
        /// <summary>Ids with these prefixes exist on one machine only.</summary>
        public const string VisionPrefix = "vision_", LeftId = "partner_left";

        sealed class Fig { public ushort Net; public string Id; public int Number; public IMannequin M; public HeldStep Held; public Vector3 Pos; public float Yaw; public byte Pose, State; public bool Visible = true, Fresh; public double ChangedAt; public string PoseSent; }
        sealed class DoorRec { public string Id; public Vector3 Pos; public byte Sent = 255, Truth = 255; public double MineUntil, OddSince = -1; }
        sealed class PropRec { public ushort Net; public string Id; public GameObject Go; public Rigidbody Body; public bool WasKinematic, Captured; public byte Owner; public Vector3 Pos, Euler, SentPos, SentEuler; public bool HasTarget, Resting = true; }
        enum Own : byte { Host, Guest }

        readonly RemoteGuard guard = new(); readonly GazeLedger ledger = new(); readonly AttentionRace race = new(); readonly SnapshotTrack avatarTrack = new(AvatarEvery), peekyTrack = new(HordeEvery);
        PartnerAvatar avatar; AvatarFrame latest; bool hasFrame; ushort avatarSeq, hordeSeq, hordeSeen, seenSeq; byte jumps; Vector3 lastMe; bool hadMe; float avatarIn, hordeIn, doorIn, powerIn, propIn; int hordeCursor;
        readonly List<Fig> figs = new(); readonly Dictionary<string, Fig> figById = new(); readonly Dictionary<ushort, Fig> figByNet = new(); ushort nextFig;
        readonly List<string> poseNames = new(); SeenItem[] seen = new SeenItem[64]; int seenCount, seenHash; bool peekySeenShown; PeekyState peekyState; byte peekyJumps; Vector3 lastPeeky; bool peekyWas;
        readonly List<DoorRec> doors = new(); readonly List<string> zones = new(); byte[] power = Array.Empty<byte>(); readonly List<PropRec> props = new(); string[] hides = Array.Empty<string>(); bool tablesReady; readonly RateLimit asks = new(6, 10), noises = new(10, 15), users = new(40, 120);

        public Transform Partner => avatar?.Transform;
        public PartnerState PartnerInfo
        {
            get
            {
                if (avatar == null || !hasFrame) return default; var f = latest;
                return new PartnerState { Position = avatar.Shown.Pos, Eye = f.Eye, Look = Angles.Dir(f.Yaw, f.Pitch), Yaw = f.Yaw, Pitch = f.Pitch, Speed = avatar.Shown.Speed, Stillness = f.Stillness, Noise = f.Noise, Battery = f.Battery, Sanity = f.Sanity, Panic = f.Panic, Room = G.Layout?.RoomAt(f.Pos + Vector3.up * 0.2f), HidingIn = HideName(f.Hide), CarriedId = PropName(f.Carry),
                    Flashlight = f.Has(AvatarFlags.Flashlight), Crouching = f.Has(AvatarFlags.Crouch), Running = f.Has(AvatarFlags.Run), Filming = f.Has(AvatarFlags.Film), Phone = f.Has(AvatarFlags.Phone), Posing = f.Has(AvatarFlags.Pose), HoldingBreath = f.Has(AvatarFlags.Breath), Caught = PartnerCaught, Dead = f.Has(AvatarFlags.Dead), Paused = f.Has(AvatarFlags.Paused), InMinigame = f.Has(AvatarFlags.Minigame) };
            }
        }
        string HideName(byte i) => i < hides.Length ? hides[i] : null; string PropName(ushort i) { var p = PropByNet(i); return p?.Id; }
        PropRec PropByNet(ushort i) { for (int k = 0; k < props.Count; k++) if (props[k].Net == i) return props[k]; return null; }

        bool readySent;

        // ---- lifetime
        void Tables()
        {
            if (tablesReady || G.Layout == null) return; tablesReady = true;
            hides = G.Layout.Hide.Keys.OrderBy(x => x, StringComparer.Ordinal).ToArray(); zones.Clear(); zones.AddRange(G.Layout.Rooms.Keys.OrderBy(x => x, StringComparer.Ordinal)); power = new byte[zones.Count * 2];
            foreach (var d in G.Layout.Doors.Values.OrderBy(x => x.Id, StringComparer.Ordinal)) doors.Add(new DoorRec { Id = d.Id, Pos = d.Pos });
            foreach (var p in G.Layout.Props.Where(x => x.Dynamic).OrderBy(x => x.Id, StringComparer.Ordinal)) props.Add(new PropRec { Net = (ushort)props.Count, Id = p.Id });
        }
        /// <summary>A new session or a new run: nothing known about the other side.</summary>
        void Fresh()
        {
            guard.Reset(); ledger.Clear(); race.Reset(); avatarTrack.Reset(); peekyTrack.Reset(); figs.Clear(); figById.Clear(); figByNet.Clear(); poseNames.Clear(); nextFig = 0; hasFrame = false; hordeSeen = 0; peekyWas = false; peekySeenShown = false; seenCount = 0;
            doors.Clear(); props.Clear(); tablesReady = false; readySent = false; ResetRules(); FreshNight(); posts.Clear(); partnerPosts.Clear();
        }
        void Resend() { foreach (var f in figs) f.PoseSent = null; foreach (var d in doors) d.Sent = 255; for (int i = 0; i < power.Length; i++) power[i] = 255; foreach (var p in props) p.SentPos = Vector3.positiveInfinity; SendNames(null); }

        void OnTogether()
        {
            Tables(); G.Enemies?.Despawn(LeftId); avatarTrack.Reset(); peekyTrack.Reset(); guard.Reset(); hasFrame = false;
            readySent = false; if (IsHost && InRun) Resend();
            foreach (var kv in posts) { w.Begin(Msg.Post).Str(kv.Key).Str(kv.Value); Send(true); }
        }
        void OnApart() { G.Things?.Alone(); DropAvatar(); race.Release(); ledger.Clear(); ReleaseProps(); ApartRules(); }
        void StopWorld() { DropAvatar(); ReleaseProps(); G.Enemies?.Despawn(LeftId); EndVision(); ClearCaughtLocal(); }
        void DropAvatar() { avatar?.Destroy(); avatar = null; hasFrame = false; }

        // ---- every frame
        void TickWorld(float dt)
        {
            Tables(); if (!tablesReady || !InRun || !PartnerConnected || (!IsHost && !clock.Ready)) return; if (!IsHost && !readySent && Me != null) { readySent = true; w.Begin(Msg.Joined); Send(true); TellEverything(); }
            avatarIn -= dt; if (avatarIn <= 0) { avatarIn = Mathf.Max(avatarIn + AvatarEvery, 0); SendAvatar(); if (!IsHost) SendSeen(false); }
            if (IsHost)
            {
                WatchFigures(); hordeIn -= dt; if (hordeIn <= 0) { hordeIn = Mathf.Max(hordeIn + HordeEvery, 0); SendHorde(); }
                powerIn -= dt; if (powerIn <= 0) { powerIn = PowerEvery; SendPower(); }
                Race(Time.deltaTime);
            }
            else SendSeen(true);
            doorIn -= dt; if (doorIn <= 0) { doorIn = DoorEvery; if (IsHost) SendDoors(); else WatchDoors(); }
            propIn -= dt; if (propIn <= 0) { propIn = Mathf.Max(propIn + PropEvery, 0); SendProps(); }
            TickNight(dt); SharePause();
        }
        void ShowWorld(float dt)
        {
            if (!InRun) return;
            if (hasFrame && PartnerConnected && avatarTrack.HasData)
            {
                avatar ??= new PartnerAvatar(PartnerRole == CoopRole.Zoe ? "zoe" : "danny");
                if (avatarTrack.Sample(SharedTime, dt, out var p)) { avatar.Frame = latest; string mine = Me?.HidingIn; avatar.Show(p, dt, mine != null && mine == HideName(latest.Hide)); }
            }
            if (!IsHost && PartnerConnected) { ShowFigures(); ShowPeeky(dt); }
            ShowProps(dt);
        }

        // ---- players
        void SendAvatar()
        {
            var me = Me; if (me == null || !me.Transform) return; var pos = me.Transform.position; Angles.FromDir(me.LookDir, out float yaw, out float pitch);
            if (hadMe && (pos - lastMe).sqrMagnitude > 2.6f * 2.6f * Mathf.Max(1f, Time.timeScale * 0.5f)) jumps++; lastMe = pos; hadMe = true;
            var fl = AvatarFlags.None; void F(bool on, AvatarFlags f) { if (on) fl |= f; }
            F(me.Flashlight, AvatarFlags.Flashlight); F(me.IsCrouching, AvatarFlags.Crouch); F(me.IsRunning, AvatarFlags.Run); F(me.IsFilming, AvatarFlags.Film); F(G.UI != null && G.UI.PhoneOpen, AvatarFlags.Phone); F(me.IsPosing, AvatarFlags.Pose); F(me.HoldingBreath, AvatarFlags.Breath); F(Caught, AvatarFlags.Caught); F(me.Dead, AvatarFlags.Dead); F(G.Game.Paused, AvatarFlags.Paused); F(G.Minigames != null && G.Minigames.Active, AvatarFlags.Minigame);
            int hide = me.HidingIn == null ? -1 : Array.IndexOf(hides, me.HidingIn); ushort carry = AvatarFrame.NoProp; var held = me.Carried; if (held) { var pr = PropOf(held); if (pr != null) carry = pr.Net; }
            var a = new AvatarFrame { Seq = ++avatarSeq, Time = SharedTime, Pos = pos, Yaw = yaw, Pitch = pitch, EyeHeight = me.EyePos.y - pos.y, Stillness = me.PoseStillness, Noise = me.NoiseLevel, Battery = me.Battery, Sanity = G.Game.Sanity, Panic = G.Game.Panic, Flags = fl, Jumps = jumps, Hide = hide < 0 ? AvatarFrame.None : (byte)hide, Carry = carry, HordeSeen = hordeSeen };
            w.Begin(Msg.Avatar); a.Write(w); Send(false);
        }
        void ReadAvatar(ref WireReader r)
        {
            var f = AvatarFrame.Read(ref r); if (!r.Ok) return; double now = SharedTime; if (!guard.Accept(ref f, now, Time.timeScale)) return;
            avatarTrack.Add(f.Time, f.Pos, f.Yaw, f.Pitch, f.Jumps, now); latest = f; hasFrame = true;
        }

        // ---- gaze
        static readonly float[] bodyY = { 0.15f, 0.65f, 1.10f, 1.45f, 1.72f };
        bool ISee(Vector3 feet) { var me = Me; if (me == null) return false; if (me.GazeAngle(feet + Vector3.up * 1.1f) > Gaze.MannequinHalfAngle + 60f) return false; for (int i = 0; i < bodyY.Length; i++) if (me.InGaze(feet + Vector3.up * bodyY[i], Gaze.MannequinHalfAngle)) return true; return false; }
        /// <summary>From chapter 3 a mannequin in the dark counts as unseen.</summary>
        static bool LightRule { get { var b = G.Story?.CurrentBeat; if (string.IsNullOrEmpty(b)) return false; int i = b.StartsWith("co") ? 2 : 1; return i < b.Length && b[i] >= '3' && b[i] <= '9'; } }
        static bool Lit(Vector3 feet) => !LightRule || G.World == null || G.World.LightAt(feet + Vector3.up * 1.2f) > 0.12f;

        public bool PartnerInGaze(Vector3 p, float half)
        {
            if (!PartnerConnected || !hasFrame || latest.Has(AvatarFlags.Dead) || latest.Has(AvatarFlags.Phone)) return false; var eye = latest.Eye;
            return Angles.Between(eye, Angles.Dir(latest.Yaw, latest.Pitch), p) <= half && (G.World == null || G.World.CanSee(eye, p));
        }
        public bool PartnerSees(Vector3 p) => PartnerInGaze(p, Gaze.MannequinHalfAngle + 2f) || (IsHost && PartnerConnected && ledger.FrozenNear(p, Local)); // two degrees for the turn that is still on its way
        public bool AnyoneSees(Vector3 p) { var me = Me; return (me != null && me.InGaze(p, Gaze.MannequinHalfAngle)) || PartnerSees(p); }
        public bool MayStep(string id)
        {
            if (!IsHost || !PartnerConnected) return true; if (!figById.TryGetValue(id, out var f)) return true;
            return !ledger.Frozen(f.Net, Local);
        }
        public bool MayGrabPartner(string id)
        {
            if (!IsHost || !PartnerConnected || !hasFrame || rules.IsCaught(PartnerRole)) return false; if (latest.HordeSeen == 0) return false;
            return !figById.TryGetValue(id, out var f) || ledger.Shown(f.Net, latest.HordeSeen, Local);
        }
        public float PartnerLight(Vector3 p) { if (avatar == null || !PartnerConnected) return 0; float b = avatar.BeamAt(p); return b > 0.02f && (G.World == null || G.World.CanSee(avatar.Eye, p)) ? b : 0; }
        void Race(float dt)
        {
            var pk = G.Enemies?.Peeky; if (pk == null || !pk.Transform || !pk.Visible || pk.State is PeekyState.Dormant or PeekyState.Sleep) { race.Tick(dt, false, false, 1f); return; }
            var head = pk.Transform.position + Vector3.up * 2.2f; var me = Me; float dwell = Gaze.PeekyDwell(G.Game.Difficulty), own = dwell * (G.Modes?.ChatDwell ?? 1f); // a real chat that calls him makes it shorter, for the one whose chat it is
            race.Tick(dt, me != null && !Caught && me.InGaze(head, Gaze.PeekyHalfAngle), !PartnerCaught && PartnerInGaze(head, Gaze.PeekyHalfAngle), own, dwell); if (PartnerCaught) race.Release();
        }
        public bool PeekyWantsPartner => PartnerConnected && !PartnerCaught && (race.PartnerOwns || Caught);

        // ---- mannequins and Peeky, host side
        static bool Local1(string id) => id == null || id.StartsWith(VisionPrefix, StringComparison.Ordinal) || id == LeftId;
        void WatchFigures()
        {
            var all = G.Enemies?.Mannequins; if (all == null) return; double now = Local;
            for (int i = 0; i < figs.Count; i++) figs[i].Fresh = false;
            for (int i = 0; i < all.Count; i++)
            {
                var m = all[i]; if (m == null || !m.Transform || Local1(m.Id)) continue;
                if (!figById.TryGetValue(m.Id, out var f)) { f = new Fig { Net = nextFig++, Id = m.Id, Number = m.Number, M = m }; figs.Add(f); figById[m.Id] = f; figByNet[f.Net] = f; SendNames(f); }
                f.M = m; f.Fresh = true; var p = m.Transform.position; float y = m.Transform.eulerAngles.y; byte st = (byte)m.State; bool vis = m.Visible; var pn = m.PoseName;
                if (ledger.Observe(f.Net, p, y, now, (ushort)(hordeSeq + 1)) || st != f.State || vis != f.Visible || pn != f.PoseSent) { f.ChangedAt = now; f.State = st; f.Visible = vis; if (pn != f.PoseSent) { f.PoseSent = pn; f.Pose = PoseIndex(pn); } }
                f.Pos = p; f.Yaw = y;
            }
            for (int i = figs.Count - 1; i >= 0; i--) if (!figs[i].Fresh) { var f = figs[i]; w.Begin(Msg.Despawn).U16(f.Net); Send(true); ledger.Forget(f.Net); figById.Remove(f.Id); figByNet.Remove(f.Net); figs.RemoveAt(i); }
        }
        byte PoseIndex(string name) { if (name == null) return 255; int i = poseNames.IndexOf(name); if (i < 0) { if (poseNames.Count >= 254) return 255; i = poseNames.Count; poseNames.Add(name); w.Begin(Msg.Names).U8(2).U8(1).U16((ushort)i).Str(name).U16(0); Send(true); } return (byte)i; }
        /// <summary>null = everything, for a guest who just arrived.</summary>
        void SendNames(Fig one)
        {
            if (one != null) { w.Begin(Msg.Names).U8(1).U8(1).U16(one.Net).Str(one.Id).U16((ushort)one.Number); Send(true); return; }
            for (int i = 0; i < figs.Count; i += 40) { int n = Mathf.Min(40, figs.Count - i); w.Begin(Msg.Names).U8(1).U8((byte)n); for (int k = i; k < i + n; k++) w.U16(figs[k].Net).Str(figs[k].Id).U16((ushort)figs[k].Number); Send(true); }
            for (int i = 0; i < poseNames.Count; i++) { w.Begin(Msg.Names).U8(2).U8(1).U16((ushort)i).Str(poseNames[i]).U16(0); Send(true); }
            for (int i = 0; i < props.Count; i++) if (props[i].Net >= 0x4000) { w.Begin(Msg.Names).U8(3).U8(1).U16(props[i].Net).Str(props[i].Id).U16(0); Send(true); }
        }
        void SendHorde()
        {
            var e = G.Enemies; if (e == null) return; ushort seq = ++hordeSeq; if (seq == 0) seq = ++hordeSeq; double now = Local; w.Begin(Msg.Horde).U16(seq).F64(now); var pk = e.Peeky;
            bool there = pk != null && pk.Transform; w.Bool(there);
            if (there)
            {
                var p = pk.Transform.position; if (!peekyWas || (p - lastPeeky).sqrMagnitude > 9f) peekyJumps++; peekyWas = true; lastPeeky = p;
                w.U8((byte)pk.State).U8((byte)((pk.Visible ? 1 : 0) | (pk.EyesOn ? 2 : 0) | (pk.PermanentChase ? 4 : 0) | (pk.AsCameraHolder ? 8 : 0) | (race.PartnerOwns ? 16 : 0))).V3(p).Angle(pk.Transform.eulerAngles.y).Unit(pk.Attention).Unit(pk.Smile).U8(peekyJumps);
            }
            // moving figures first, then a slow round over the still ones
            int count = 0, at = w.Len; w.U8(0);
            for (int i = 0; i < figs.Count && count < HordePerPacket; i++) if (now - figs[i].ChangedAt < 1.0) { Put(figs[i]); count++; }
            for (int k = 0; k < figs.Count && k < 6 && count < HordePerPacket; k++) { hordeCursor = (hordeCursor + 1) % figs.Count; var f = figs[hordeCursor]; if (now - f.ChangedAt >= 1.0) { Put(f); count++; } }
            w.Buf[at] = (byte)count; Send(false);
        }
        void Put(Fig f) => w.U16(f.Net).U8(ledger.StepOf(f.Net)).U8((byte)(f.State | (f.Visible ? 128 : 0))).V3(f.Pos).Angle(f.Yaw).U8(f.Pose);

        void ReadSeen(ref WireReader r)
        {
            ushort seq = r.U16(); int n = r.U8(); if (n > seen.Length) { r.Fail(); return; } for (int i = 0; i < n; i++) seen[i] = new SeenItem { Id = r.U16(), Step = r.U8() }; if (!r.Ok) return;
            double now = Local; for (int i = n - 1; i >= 0; i--) if (!figByNet.ContainsKey(seen[i].Id)) seen[i] = seen[--n];
            if (!ledger.Report(seq, now, seen, n)) return;
            for (int i = 0; i < n; i++)
            {
                if (!ledger.WantsRewind(seen[i].Id, seen[i].Step, now, out var pos, out float yaw)) continue; var f = figByNet[seen[i].Id];
                if (f.M == null || !f.M.Transform || f.State == (byte)MannequinState.Returned || (ISee(f.Pos) && Lit(f.Pos)) || (ISee(pos) && Lit(pos))) continue; // the host player would see it slide back
                f.M.Teleport(pos, yaw); f.Pos = pos; f.Yaw = yaw; ledger.Rewound(f.Net, (ushort)(hordeSeq + 1)); f.ChangedAt = now;
            }
        }

        // ---- mannequins and Peeky, guest side
        void SendSeen(bool onlyNews)
        {
            seenCount = 0; int hash = 17;
            for (int i = 0; i < figs.Count && seenCount < seen.Length; i++)
            {
                var f = figs[i]; if (!f.Held.Has || !f.Visible || f.M == null || !f.M.Transform) continue; if (f.State == 0 && Local - f.ChangedAt > 10) continue; // scenery
                var shown = f.M.Transform.position; if (!((ISee(shown) && Lit(shown)) || (f.Held.Shown != f.Held.Wanted && ISee(f.Pos) && Lit(f.Pos)))) continue;
                seen[seenCount++] = new SeenItem { Id = f.Net, Step = f.Held.Shown }; hash = hash * 31 + f.Net * 7 + f.Held.Shown;
            }
            if (onlyNews && hash == seenHash) return; seenHash = hash;
            w.Begin(Msg.Seen).U16(++seenSeq).U8((byte)seenCount); for (int i = 0; i < seenCount; i++) w.U16(seen[i].Id).U8(seen[i].Step); Send(false);
        }
        void ReadNames(ref WireReader r)
        {
            int kind = r.U8(), n = r.U8();
            for (int i = 0; i < n && r.Ok; i++)
            {
                ushort net = r.U16(); string id = r.Str(RemoteGuard.MaxKey); int num = r.U16(); if (!r.Ok || !RemoteGuard.GoodName(id, RemoteGuard.MaxKey)) return;
                if (kind == 1) { if (Local1(id)) continue; if (!figByNet.TryGetValue(net, out var f) || f.Id != id) { if (f != null) { figs.Remove(f); figById.Remove(f.Id); } if (figById.TryGetValue(id, out var o)) { figs.Remove(o); figByNet.Remove(o.Net); } f = new Fig { Net = net, Id = id, Number = num, Pose = 255 }; figs.Add(f); figById[id] = f; figByNet[net] = f; } }
                else if (kind == 2) { while (poseNames.Count <= net && net < 255) poseNames.Add(null); if (net < 255) poseNames[net] = id; }
                else if (kind == 3 && PropByNet(net) == null) props.Add(new PropRec { Net = net, Id = id });
            }
        }
        void ReadHorde(ref WireReader r)
        {
            ushort seq = r.U16(); double t = r.F64(); if (hordeSeen != 0 && !AvatarFrame.Newer(seq, hordeSeen)) return; bool there = r.Bool(); double now = Local;
            if (there)
            {
                var st = (PeekyState)r.U8(); byte fl = r.U8(); var p = r.V3(); float y = r.Angle(), at = r.Unit(), sm = r.Unit(); byte j = r.U8(); if (!r.Ok || !Enum.IsDefined(typeof(PeekyState), st)) return;
                peekyTrack.Add(t, p, y, 0, j, SharedTime); peekyState = st; peekyFlags = fl; peekyAttention = at; peekySmile = sm; peekySeenShown = true;
            }
            int n = r.U8();
            for (int i = 0; i < n && r.Ok; i++)
            {
                ushort id = r.U16(); byte step = r.U8(), st = r.U8(); var p = r.V3(); float y = r.Angle(); byte pose = r.U8(); if (!r.Ok || !RemoteGuard.InWorld(p) || !figByNet.TryGetValue(id, out var f)) continue;
                if (f.Pos != p || f.State != (st & 127) || f.Pose != pose || !f.Held.Has) f.ChangedAt = now;
                f.Pos = p; f.Yaw = y; f.State = (byte)Mathf.Min(st & 127, (int)MannequinState.Returned); f.Visible = (st & 128) != 0; f.Pose = pose; f.Held.Wanted = step; f.Fresh = true;
            }
            if (r.Ok) hordeSeen = seq;
        }
        byte peekyFlags; float peekyAttention, peekySmile;
        void ShowFigures()
        {
            var e = G.Enemies; if (e == null) return;
            for (int i = 0; i < figs.Count; i++)
            {
                var f = figs[i]; if (!f.Fresh) continue; f.Fresh = false;
                if (f.M == null || !f.M.Transform) { f.M = e.Mannequin(f.Id) ?? e.SpawnMannequin(f.Id, f.Pos, f.Yaw, PoseOf(f) ?? "idle", f.Number); if (f.M == null) continue; f.Held.Has = false; }
                if (f.M.State != (MannequinState)f.State) f.M.State = (MannequinState)f.State; if (f.M.Visible != f.Visible) f.M.Visible = f.Visible;
                var at = f.M.Transform.position; bool moves = (at - f.Pos).sqrMagnitude > 0.0004f || Mathf.Abs(Angles.Delta(f.M.Transform.eulerAngles.y, f.Yaw)) > 1f || (PoseOf(f) != null && PoseOf(f) != f.PoseSent);
                bool view = moves && f.Held.Has && f.State != (byte)MannequinState.Returned && ((ISee(at) && Lit(at)) || (ISee(f.Pos) && Lit(f.Pos)));
                if (!f.Held.Offer(f.Held.Wanted, view)) { f.Fresh = true; continue; } // try again next frame
                if (!moves) continue; f.M.Teleport(f.Pos, f.Yaw); var pn = PoseOf(f); if (pn != null) { f.M.SetPose(pn); f.PoseSent = pn; }
                if (f.State is (byte)MannequinState.Stalker or (byte)MannequinState.Hunting) G.Audio?.Sfx("mannequin_scrape", f.Pos); // one scrape, one step
            }
        }
        string PoseOf(Fig f) => f.Pose < poseNames.Count ? poseNames[f.Pose] : null;
        void ShowPeeky(float dt)
        {
            var pk = G.Enemies?.Peeky; if (pk == null || !peekySeenShown || !peekyTrack.Sample(SharedTime, dt, out var p)) return; bool vis = (peekyFlags & 1) != 0;
            if (vis && !pk.Visible) pk.Appear(p.Pos, p.Yaw, peekyState); else if (!vis && pk.Visible) { pk.Vanish(); return; } if (!vis || !pk.Transform) return;
            if (pk.State != peekyState) pk.State = peekyState; pk.EyesOn = (peekyFlags & 2) != 0; pk.PermanentChase = (peekyFlags & 4) != 0; if (pk.AsCameraHolder != ((peekyFlags & 8) != 0)) pk.AsCameraHolder = (peekyFlags & 8) != 0; if (Mathf.Abs(pk.Attention - peekyAttention) > 0.004f) pk.Attention = peekyAttention; pk.Smile = peekySmile;
            if (p.Jumped) pk.Teleport(p.Pos, p.Yaw); else pk.Transform.SetPositionAndRotation(p.Pos, Quaternion.Euler(0, p.Yaw, 0));
        }
        void ReadDespawn(ref WireReader r) { ushort id = r.U16(); if (!r.Ok || !figByNet.TryGetValue(id, out var f)) return; G.Enemies?.Despawn(f.Id); figs.Remove(f); figById.Remove(f.Id); figByNet.Remove(id); }

        // ---- doors. bit 0 open, bit 1 locked
        static byte Bits(IDoor d) => (byte)((d.IsOpen ? 1 : 0) | (d.Locked ? 2 : 0));
        void SendDoors() { if (G.World == null) return; for (int i = 0; i < doors.Count; i++) { var d = G.World.Door(doors[i].Id); if (d == null) continue; byte b = Bits(d); if (b == doors[i].Sent) continue; doors[i].Sent = b; w.Begin(Msg.Door).U8((byte)i).U8(b); Send(true); } }
        void WatchDoors()
        {
            if (G.World == null) return; double now = Local;
            for (int i = 0; i < doors.Count; i++)
            {
                var rec = doors[i]; if (rec.Truth == 255) continue; var d = G.World.Door(rec.Id); if (d == null) continue; byte b = Bits(d); if (b == rec.Truth) { rec.OddSince = -1; continue; }
                if (now < rec.MineUntil) continue; bool openDiffers = ((b ^ rec.Truth) & 1) != 0, near = Me != null && (Me.Transform.position - rec.Pos).sqrMagnitude < 25f;
                if (rec.OddSince < 0) { rec.OddSince = now; if (openDiffers && near && asks.Take(now)) { rec.MineUntil = now + 1.0; w.Begin(Msg.DoorAsk).U8((byte)i).Bool((b & 1) != 0); Send(true); } continue; }
                if (now - rec.OddSince > 2.0) { ApplyDoor(d, rec.Truth); rec.OddSince = -1; } // our script ran ahead, or the host said no
            }
        }
        static void ApplyDoor(IDoor d, byte b) { bool open = (b & 1) != 0, locked = (b & 2) != 0; if (d.Locked && !locked) d.Unlock(); if (d.IsOpen != open) { if (open) d.Open(0.7f); else d.Close(0.7f); } if (!d.Locked && locked) d.Lock(); }
        void ReadDoor(ref WireReader r) { int i = r.U8(); byte b = r.U8(); if (!r.Ok || i >= doors.Count) return; doors[i].Truth = b; doors[i].OddSince = -1; doors[i].MineUntil = 0; var d = G.World?.Door(doors[i].Id); if (d != null) ApplyDoor(d, b); }
        void ReadDoorAsk(ref WireReader r)
        {
            int i = r.U8(); bool open = r.Bool(); if (!r.Ok || i >= doors.Count || !asks.Take(Local)) return; var d = G.World?.Door(doors[i].Id); if (d == null) return;
            if (!d.Locked && !Caught1(PartnerRole) && guard.CanReach(doors[i].Pos)) { if (open && !d.IsOpen) d.Open(0.7f); else if (!open && d.IsOpen) d.Close(0.7f); }
            doors[i].Sent = 255; // answer with the truth either way
        }

        // ---- power of every zone and layer; blackouts and flicker ends arrive as values
        void SendPower()
        {
            if (G.World == null) return; w.Begin(Msg.Power).U8(0); int n = 0;
            for (int i = 0; i < power.Length && n < 250; i++) { byte v = (byte)Mathf.Clamp(Mathf.RoundToInt(G.World.GetPower(zones[i / 2], (LightLayer)(i & 1)) * 100f), 0, 250); if (Mathf.Abs(v - power[i]) < 2 && power[i] != 255) continue; power[i] = v; w.U8((byte)i).U8(v); n++; }
            if (n == 0) return; w.Buf[1] = (byte)n; Send(true);
        }
        void ReadPower(ref WireReader r) { int n = r.U8(); for (int k = 0; k < n; k++) { int i = r.U8(); float v = r.U8() / 100f; if (!r.Ok || i >= power.Length) return; var l = (LightLayer)(i & 1); if (G.World != null && Mathf.Abs(G.World.GetPower(zones[i / 2], l) - v) > 0.04f) G.World.SetPower(zones[i / 2], l, v, PowerEvery); } }

        // ---- loose props
        PropRec PropOf(GameObject go) { for (int i = 0; i < props.Count; i++) if (Bind(props[i]) && props[i].Go == go) return props[i]; return null; }
        bool Bind(PropRec p) { if (p.Go) return true; p.Go = G.World?.Prop(p.Id); if (!p.Go) return false; p.Body = p.Go.GetComponent<Rigidbody>(); p.Captured = false; p.SentPos = Vector3.positiveInfinity; return true; }
        PropRec AddProp(string id) { foreach (var p in props) if (p.Id == id) return p; if (!IsHost || props.Count > 400) return null; ushort net = 0x4000; foreach (var p in props) if (p.Net >= net) net = (ushort)(p.Net + 1); var rec = new PropRec { Net = net, Id = id }; props.Add(rec); w.Begin(Msg.Names).U8(3).U8(1).U16(net).Str(id).U16(0); Send(true); return rec; }
        bool Mine(PropRec p) => p.Owner == (byte)(IsHost ? Own.Host : Own.Guest);
        /// <summary>While the other machine moves a prop, its physics rest here.</summary>
        static void Quiet(PropRec p, bool quiet) { if (!p.Body || p.Captured == quiet) return; if (quiet) { p.WasKinematic = p.Body.isKinematic; if (!p.Body.isKinematic) { p.Body.linearVelocity = Vector3.zero; p.Body.angularVelocity = Vector3.zero; } p.Body.isKinematic = true; } else p.Body.isKinematic = p.WasKinematic; p.Captured = quiet; }
        void ReleaseProps() { foreach (var p in props) { if (p.Go) Quiet(p, false); p.Owner = 0; p.HasTarget = false; } }

        public bool ClaimProp(string id, bool claim)
        {
            if (!PartnerConnected) return true; if (!RemoteGuard.GoodName(id, RemoteGuard.MaxKey)) return false;
            if (IsHost) { var p = AddProp(id); if (p == null || (claim && p.Owner == (byte)Own.Guest)) return false; Give(p, Own.Host); return true; }
            var mine = props.Find(x => x.Id == id); if (mine != null) { mine.Owner = (byte)(claim ? Own.Guest : Own.Host); if (Bind(mine)) Quiet(mine, !claim); } w.Begin(Msg.PropClaim).Str(id).Bool(claim); Send(true); return true;
        }
        void Give(PropRec p, Own to) { p.Owner = (byte)to; p.SentPos = Vector3.positiveInfinity; p.HasTarget = false; if (Bind(p)) Quiet(p, !Mine(p)); w.Begin(Msg.PropClaimReply).U16(p.Net).U8((byte)to); Send(true); }
        void ReadClaim(ref WireReader r)
        {
            string id = r.Str(RemoteGuard.MaxKey); bool claim = r.Bool(); if (!r.Ok || !RemoteGuard.GoodName(id, RemoteGuard.MaxKey)) return; var p = AddProp(id); if (p == null || !Bind(p)) return;
            var held = Me?.Carried; if (claim && (held == p.Go || !guard.CanReach(p.Go.transform.position, 1.5f))) { Give(p, Own.Host); return; } if (claim || p.Owner == (byte)Own.Guest) Give(p, claim ? Own.Guest : Own.Host);
        }
        void ReadClaimReply(ref WireReader r) { ushort net = r.U16(); byte own = r.U8(); if (!r.Ok || own > 1) return; var p = PropByNet(net); if (p == null) return; p.Owner = own; p.HasTarget = false; if (Bind(p)) { Quiet(p, !Mine(p)); if (!Mine(p) && Me != null && Me.Carried == p.Go) Me.Drop(); } }
        GameObject heldBefore;
        void SendProps()
        {
            // picking something up claims it, letting go hands it back with its speed
            var held = Me?.Carried; if (held != heldBefore)
            {
                if (heldBefore) { var o = PropOf(heldBefore); if (o != null) { if (!IsHost) { var t = heldBefore.transform; var v = o.Body && !o.Body.isKinematic ? o.Body.linearVelocity : Vector3.zero; w.Begin(Msg.PropDrop).U16(o.Net).V3(t.position).V3(v).Angle(t.eulerAngles.x).Angle(t.eulerAngles.y).Angle(t.eulerAngles.z); Send(true); o.Owner = 0; } else Give(o, Own.Host); } }
                if (held) { var n = PropOf(held); if (n != null) ClaimProp(n.Id, true); } heldBefore = held;
            }
            w.Begin(Msg.Prop).U8(0); int count = 0;
            for (int i = 0; i < props.Count && count < 40; i++)
            {
                var p = props[i]; if (!Mine(p) || !Bind(p)) continue; var t = p.Go.transform; var pos = t.position; var eu = t.eulerAngles;
                bool moved = (pos - p.SentPos).sqrMagnitude > 0.0004f || Mathf.Abs(Angles.Delta(eu.x, p.SentEuler.x)) + Mathf.Abs(Angles.Delta(eu.y, p.SentEuler.y)) + Mathf.Abs(Angles.Delta(eu.z, p.SentEuler.z)) > 2f;
                if (!moved && p.Resting) continue; p.SentPos = pos; p.SentEuler = eu; p.Resting = !moved; // the last one goes out once more, reliably
                if (!moved) { restQueue.Add(p.Net); continue; }
                w.U16(p.Net).V3(pos).Angle(eu.x).Angle(eu.y).Angle(eu.z); count++;
            }
            if (count > 0) { w.Buf[1] = (byte)count; Send(false); }
            for (int i = 0; i < restQueue.Count; i++) { var p = PropByNet(restQueue[i]); if (p == null) continue; w.Begin(Msg.Prop).U8(1).U16(p.Net).V3(p.SentPos).Angle(p.SentEuler.x).Angle(p.SentEuler.y).Angle(p.SentEuler.z); Send(true); } restQueue.Clear();
        }
        readonly List<ushort> restQueue = new();
        void ReadProps(ref WireReader r)
        {
            int n = r.U8(); for (int i = 0; i < n; i++)
            {
                ushort net = r.U16(); var pos = r.V3(); var eu = new Vector3(r.Angle(), r.Angle(), r.Angle()); if (!r.Ok) return; var p = PropByNet(net); if (p == null || Mine(p) || !RemoteGuard.InWorld(pos)) continue;
                if (IsHost && !guard.CanReach(pos, 3f)) continue; p.Pos = pos; p.Euler = eu; if (Bind(p)) { if (!p.HasTarget) Quiet(p, true); p.HasTarget = true; }
            }
        }
        void ReadDrop(ref WireReader r)
        {
            ushort net = r.U16(); var pos = r.V3(); var v = r.V3(); var eu = new Vector3(r.Angle(), r.Angle(), r.Angle()); if (!r.Ok) return; var p = PropByNet(net); if (p == null || p.Owner != (byte)Own.Guest || !Bind(p)) return;
            if (guard.CanReach(pos, 2f)) p.Go.transform.SetPositionAndRotation(pos, Quaternion.Euler(eu)); Give(p, Own.Host); if (p.Body && !p.Body.isKinematic) p.Body.linearVelocity = Vector3.ClampMagnitude(v, 12f);
        }
        void ShowProps(float dt)
        {
            if (!PartnerConnected) return; float k = 1f - Mathf.Exp(-16f * dt); ushort carried = hasFrame ? latest.Carry : AvatarFrame.NoProp;
            for (int i = 0; i < props.Count; i++)
            {
                var p = props[i]; if (Mine(p) || !p.Go) continue; var t = p.Go.transform;
                if (p.Net == carried && avatar != null && p.Owner == (byte)(IsHost ? Own.Guest : Own.Host)) { t.SetPositionAndRotation(avatar.Hand.position, avatar.Hand.rotation); continue; }
                if (!p.HasTarget) continue; if ((t.position - p.Pos).sqrMagnitude > 9f) t.SetPositionAndRotation(p.Pos, Quaternion.Euler(p.Euler)); else t.SetPositionAndRotation(Vector3.Lerp(t.position, p.Pos, k), Quaternion.Slerp(t.rotation, Quaternion.Euler(p.Euler), k));
            }
        }

        // ---- the world goes on while one of you is in the menu, so the other should know
        bool partnerPauseWas;
        void SharePause() { bool theirs = hasFrame && latest.Has(AvatarFlags.Paused); if (theirs == partnerPauseWas) return; partnerPauseWas = theirs; if (theirs) Say("co_paused", 4f); }
    }
}
