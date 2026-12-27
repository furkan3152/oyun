using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
namespace OneWatching.Coop
{
    // Run flow, being caught and pulled down, pings, secrets, split knowledge, visions.
    public sealed partial class CoopService
    {
        readonly RescueRules rules = new(); readonly StoryFollow follow = new(); readonly SecretVault vault = new(); readonly MeetBook meets = new(); RescuePoint rescuePoint; VisionPlan visions;
        readonly Dictionary<string, string> posts = new(), partnerPosts = new(); readonly Dictionary<string, (int danny, int zoe)> secrets = new();
        bool passThrough, caughtLocal, caughtPartner; float rescueLeft; int epoch; string lastCause, lastHostBeat; bool startingFromHost;

        void ResetRules() { rules.Reset(); follow.Reset(); vault.Clear(); meets.Clear(); secrets.Clear(); visions = new VisionPlan(runSeed); ClearCaughtLocal(); caughtPartner = false; rescueLeft = 0; epoch = 0; lastHostBeat = null; }
        static bool Boring => G.Story != null && G.Story.InCutscene;

        // ---- run flow
        void OnRunStarted()
        {
            if (startingFromHost || link == CoopLink.Off) return; if (G.Game.Mode != GameMode.Coop) { Leave(); return; }
            if (!IsHost) return; if (G.Game.Cmd == null || G.Game.Cmd.Num("seed", 0) == 0) runSeed = NewSeed(); Fresh(); Tables(); lan.StopAnnounce(); if (partnerWire) { SendBegin(null); Resend(); }
        }
        /// <summary>The run has not started its first scene yet when this goes out, so the saved checkpoint names it.</summary>
        void SendBegin(string beat) { beat ??= G.Game.LastCheckpoint; w.Begin(Msg.Begin).U32((uint)runSeed).U8((byte)G.Game.Difficulty).Str(beat != null && KnownBeat(beat) ? beat : ""); Send(true); }
        void ReadBegin(ref WireReader r)
        {
            int seed = (int)r.U32(); int dif = r.U8(); string beat = r.Str(RemoteGuard.MaxKey); if (!r.Ok || dif > (int)Difficulty.Lost || (beat != "" && !KnownBeat(beat))) return;
            runSeed = seed; Fresh(); Tables(); hadMe = false; startingFromHost = true; try { G.Game.NewRun(GameMode.Coop, (Difficulty)dif, beat == "" ? null : beat); } finally { startingFromHost = false; } if (link == CoopLink.Pending) Go(CoopLink.Together);
        }
        static bool KnownBeat(string b) { var l = G.Story?.BeatIds; if (l == null) return RemoteGuard.GoodName(b, RemoteGuard.MaxKey); for (int i = 0; i < l.Count; i++) if (l[i] == b) return true; return false; }
        void OnBeat(string beat)
        {
            if (link == CoopLink.Off || !InRun) return; if (caughtLocal && (IsHost || !PartnerConnected)) ClearCaughtLocal(); if (!IsHost) return;
            if (rules.Any) { rules.Reset(); ClearPartnerCaught(); w.Begin(Msg.Rescued).U8(2); Send(true); }
            epoch = (epoch + 1) & 0xFFFF; lastHostBeat = beat; if (PartnerConnected) { w.Begin(Msg.Beat).U16((ushort)epoch).Str(beat); Send(true); }
        }
        void OnCheckpoint(string beat)
        {
            if (!IsHost || !InRun || link != CoopLink.Pending) return; // the partner waited for this
            Go(CoopLink.Together); SendBegin(beat); w.Begin(Msg.Beat).U16((ushort)epoch).Str(beat); Send(true); Resend(); Say("co_partner_back");
        }
        void OnMenu() { hadMe = false; if (link != CoopLink.Off && !startingFromHost && wasInRun) Leave(); wasInRun = false; }
        bool wasInRun;

        void GoSolo()
        {
            Say(IsHost ? "co_partner_left" : "co_host_left", 4f); if (!InRun || G.Enemies == null || G.Layout == null) return;
            // whoever left stands on the nearest plinth until they come back
            var from = latest.Seq != 0 ? latest.Pos : Me != null ? Me.Transform.position : Vector3.zero; Layout.Anchor best = null; float d = float.MaxValue;
            foreach (var a in G.Layout.Pose.Values) { float k = (a.Pos - from).sqrMagnitude; if (k < d && !(Me != null && Me.Sees(a.Pos + Vector3.up * 1.2f))) { d = k; best = a; } }
            if (best != null) { var m = G.Enemies.SpawnMannequin(LeftId, best.Pos, best.Yaw, "wave"); if (m != null) m.State = MannequinState.Prop; }
        }
        void ApartRules()
        {
            bool stuck = caughtLocal; rules.Reset(); ClearPartnerCaught(); rescueLeft = 0; EndVision(); partnerPauseWas = false;
            if (stuck) { ClearCaughtLocal(); DieForReal(lastCause); } // nobody is left to pull you down
        }

        // ---- caught
        public bool Caught => caughtLocal; public bool PartnerCaught => caughtPartner; public float RescueSecondsLeft => caughtLocal || caughtPartner ? Mathf.Max(0, rescueLeft) : 0; bool Caught1(CoopRole r) => r == Role ? caughtLocal : caughtPartner;
        public bool TryCatch(string cause)
        {
            if (passThrough || !PartnerConnected || !InRun) return false; if (caughtLocal) return true; lastCause = cause;
            if (IsHost) { Judge(Role, cause); return true; }
            w.Begin(Msg.Caught).Str(Short(cause)); Send(true); return true; // the host answers with the plinth
        }
        public bool CatchPartner(string enemyId, string cause) { if (!IsHost || !MayGrabPartner(enemyId)) return false; return Judge(PartnerRole, cause) != CatchOutcome.Ignored; }
        static string Short(string s) => string.IsNullOrEmpty(s) ? "unknown" : s.Length > 40 ? s.Substring(0, 40) : s;
        CatchOutcome Judge(CoopRole who, string cause)
        {
            var o = rules.Catch(who); cause = Short(cause);
            if (o == CatchOutcome.Posed) { int plinth = Plinth(who == Role ? Me.Transform.position : latest.Pos); w.Begin(Msg.Caught).U8((byte)who).U8((byte)plinth).Str(cause); Send(true); Pose(who, plinth, cause); }
            else if (o == CatchOutcome.BothCaught) BothDown(cause);
            return o;
        }
        void BothDown(string cause) { w.Begin(Msg.CaughtBoth).Str(cause); Send(true); rules.Reset(); Down(cause); }
        /// <summary>Nearest plinth on the same storey, else the nearest one.</summary>
        static int Plinth(Vector3 p) { int best = 255, i = 0; float d = float.MaxValue; if (G.Layout == null) return best; foreach (var a in G.Layout.Pose.Values) { float k = (a.Pos - p).sqrMagnitude + (Mathf.Abs(a.Pos.y - p.y) > 2f ? 1e5f : 0); if (k < d) { d = k; best = i; } i++; } return best; }
        void Pose(CoopRole who, int plinth, string cause)
        {
            rescueLeft = RescueRules.Seconds; bool mine = who == Role;
            if (mine)
            {
                caughtLocal = true; lastCause = cause; var me = Me; me.LeaveHiding(); me.Drop(); int i = 0; foreach (var a in G.Layout.Pose.Values) if (i++ == plinth) { me.Teleport(a.Pos, a.Yaw); break; }
                me.Lock("coop_caught"); G.Minigames?.Cancel(); G.Audio?.Sfx("applause_far", null, 0.35f); Say("co_caught_me", 5f);
            }
            else
            {
                caughtPartner = true; if (rescuePoint == null) Interactables.Add(rescuePoint = new RescuePoint(this)); int i = 0; Vector3? at = null; foreach (var a in G.Layout.Pose.Values) if (i++ == plinth) { at = a.Pos; break; }
                G.UI?.Objective("co_rescue", Text("co_rescue_goal"), at); Ev.BotGoal?.Invoke(new BotGoal { Kind = "goto", Id = "coop_rescue", Target = at ?? latest.Pos, Radius = 1.2f });
            }
            Ev.CoopCaught?.Invoke(mine, cause);
        }
        void ClearCaughtLocal() { if (!caughtLocal) return; caughtLocal = false; Me?.Unlock("coop_caught"); }
        void ClearPartnerCaught() { if (!caughtPartner) return; caughtPartner = false; if (rescuePoint != null) { Interactables.Remove(rescuePoint); rescuePoint = null; } G.UI?.ObjectiveDone("co_rescue"); }
        void Down(string cause) { ClearCaughtLocal(); ClearPartnerCaught(); rescueLeft = 0; if (!IsHost) follow.ExpectRestart(); DieForReal(cause); }
        void DieForReal(string cause) { var me = Me; if (me == null) return; passThrough = true; try { me.Die(Short(cause)); } finally { passThrough = false; } }

        public void Rescue()
        {
            if (!caughtPartner || caughtLocal || Me == null) return; if (!IsHost) { w.Begin(Msg.Rescue); Send(true); return; }
            if (rules.Rescue(PartnerRole, Vector3.Distance(Me.Transform.position, avatar != null ? avatar.Shown.Pos : latest.Pos))) Freed(PartnerRole);
        }
        void Freed(CoopRole who) { w.Begin(Msg.Rescued).U8((byte)who); Send(true); ApplyFreed(who == Role); }
        void ApplyFreed(bool mine) { rescueLeft = 0; if (mine) { ClearCaughtLocal(); Me?.Revive(); Say("co_freed_me"); } else { ClearPartnerCaught(); } G.Audio?.Sfx("pose_release", mine ? Me?.Transform.position : avatar?.Shown.Pos); Ev.CoopRescued?.Invoke(mine); }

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
                case Msg.Joined when host: Resend(); TellEverything(); if (lastHostBeat != null) { w.Begin(Msg.Beat).U16((ushort)epoch).Str(lastHostBeat); Send(true); } break; // the guest's mall is loaded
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
                case Msg.Beat when !host: { int e = r.U16(); string b = r.Str(RemoteGuard.MaxKey); if (!r.Ok || !KnownBeat(b) || (e == epoch && follow.Beat == b)) return; epoch = e; follow.HostBeat(b, G.Story?.BeatIds, G.Story?.CurrentBeat); break; }
                case Msg.Arrive when host: { string p = r.Str(RemoteGuard.MaxKey); bool here = r.Bool(); if (!r.Ok || !RemoteGuard.GoodName(p, RemoteGuard.MaxKey)) return; if (!here) meets.Leave(p, PartnerRole); else if (meets.Arrive(p, PartnerRole)) { w.Begin(Msg.ArriveBoth).Str(p); Send(true); } break; }
                case Msg.ArriveBoth when !host: { string p = r.Str(RemoteGuard.MaxKey); if (r.Ok) meets.MarkBoth(p); break; }
                case Msg.Secret when host: { string id = r.Str(RemoteGuard.MaxKey + 8); int o = r.U8(); if (r.Ok && o < 100 && RemoteGuard.GoodName(id, RemoteGuard.MaxKey + 8) && vault.Lock(id, PartnerRole, o)) Reveal(id); break; }
                case Msg.SecretBoth when !host: { string id = r.Str(RemoteGuard.MaxKey + 8); int d = r.U8(), z = r.U8(); if (r.Ok) secrets[id] = (d, z); break; }
                case Msg.Caught when host: { string c = r.Str(48); if (r.Ok && Me != null && hasFrame) Judge(PartnerRole, c); break; }
                case Msg.Caught when !host: { var who = (CoopRole)(r.U8() & 1); int p = r.U8(); string c = r.Str(48); if (r.Ok && Me != null) Pose(who, p, c); break; }
                case Msg.CaughtBoth when !host: { string c = r.Str(48); if (r.Ok) Down(c); break; }
                case Msg.Rescue when host: if (Me != null && rules.Rescue(Role, Vector3.Distance(guard.Last.Pos, Me.Transform.position))) Freed(Role); break;
                case Msg.Rescued when !host: { int who = r.U8(); if (!r.Ok) return; if (who == 2) { ClearCaughtLocal(); ClearPartnerCaught(); } else ApplyFreed((CoopRole)(who & 1) == Role); break; }
                case Msg.Ping: { int k = r.U8(); if (r.Ok && k <= (int)PingKind.Here && noises.Take(Local)) ShowPing((PingKind)k, false); break; }
                case Msg.Noise when host: { var p = r.V3(); float loud = r.Unit(); if (r.Ok && noises.Take(Local) && guard.CanReach(p, 14f)) G.Enemies?.MakeNoise(p, loud, "partner"); break; }
                case Msg.Vision when !host: { int k = r.U8(); uint seed = r.U32(); if (r.Ok && k <= (int)VisionKind.Applauder) ShowVision((VisionKind)k, seed); break; }
            }
        }

        void TickRules()
        {
            wasInRun |= InRun; if (!InRun || !PartnerConnected) return; float dt = Time.deltaTime; if (caughtLocal || caughtPartner) rescueLeft -= dt;
            if (IsHost)
            {
                if (rules.Tick(dt)) BothDown(lastCause ?? "posed");
                bool calm = !Boring && !rules.Any && !G.Game.Paused && Me != null && !Me.Dead && G.Enemies != null && !G.Enemies.AnyoneHunting && VisionBeat(G.Story?.CurrentBeat);
                if (visions.Tick(dt, calm, Role == CoopRole.Danny ? G.Game.Sanity : latest.Sanity, Role == CoopRole.Zoe ? G.Game.Sanity : latest.Sanity, out var v))
                { if (v.For == Role) ShowVision(v.Kind, v.Seed); else { w.Begin(Msg.Vision).U8((byte)v.Kind).U32(v.Seed); Send(true); } }
            }
            else if (follow.Tick(dt, G.Story?.CurrentBeat, Me == null || Me.Dead) == FollowAction.Start && G.Story != null) { ClearCaughtLocal(); ClearPartnerCaught(); hadMe = false; G.Story.Start(follow.Beat); }
            TickVision(dt); PingInput();
        }
        void OnNoise(Vector3 p, float loud, string who) { if (IsHost || !InRun || !PartnerConnected || !noises.Take(Local)) return; w.Begin(Msg.Noise).V3(p).Unit(loud); Send(true); }

        // ---- talking without a microphone
        ButtonControl padHold; double talkSince = -1; bool pinged, signed; static readonly Key[] digits = { Key.Digit1, Key.Digit2, Key.Digit3, Key.Digit4 };
        void PingInput()
        {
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

        // ---- things only you can see
        const string FigureId = VisionPrefix + "figure", DoubleId = VisionPrefix + "double"; IActor vision; Vector3 visionPos; float visionAge, partnerLook; bool visionDone; VisionKind visionKind; float clapIn;
        static bool VisionBeat(string b) => b != null && (b.StartsWith("co2.") || b.StartsWith("co3.")) && !b.StartsWith("co2.02") && !b.StartsWith("co3.03") && !b.StartsWith("co3.04"); // not where a second truth is already the puzzle
        public bool VisionActive => vision != null;
        void ShowVision(VisionKind kind, uint seed)
        {
            EndVision(); var me = Me; if (me == null || G.Layout == null || G.Enemies == null || G.World == null) return; var eye = me.EyePos; string room = G.Layout.RoomAt(me.Transform.position + Vector3.up * 0.3f); var rng = new Trust.Rng(seed); Layout.Anchor pick = null; int n = 0;
            foreach (var a in G.Layout.Anchors.Values)
            {   // at the edge of what you see, never in the middle, never where the partner looks
                float d = Vector3.Distance(a.Pos, eye); if (d < 6f || d > 18f || a.Kind == "ceiling") continue; if (a.Room != room && d > 11f) continue; var chest = a.Pos + Vector3.up * 1.2f; float g = me.GazeAngle(chest); if (g < 24f || g > 95f || !G.World.CanSee(eye, chest) || PartnerInGaze(chest, 55f)) continue;
                if (avatar != null && (avatar.Shown.Pos - a.Pos).sqrMagnitude < 9f) continue; if (rng.Range(++n) == 0) pick = a;
            }
            if (pick == null) return; var to = eye - pick.Pos; float yaw = Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg; visionPos = pick.Pos; visionKind = kind; visionAge = partnerLook = 0; visionDone = false; clapIn = 2.5f;
            if (kind == VisionKind.Double) vision = G.Enemies.SpawnCharacter(PartnerRole == CoopRole.Zoe ? "zoe" : "danny", DoubleId, pick.Pos, yaw + 180f); // your partner, facing the wall. Your partner is also next to you
            else { var m = G.Enemies.SpawnMannequin(FigureId, pick.Pos, yaw, kind == VisionKind.Applauder ? "clap_open" : "idle"); if (m != null) m.State = MannequinState.Prop; vision = m; }
        }
        void TickVision(float dt)
        {
            if (vision == null) return; if (vision is UnityEngine.Object o && !o) { vision = null; return; } var me = Me; if (me == null) return; visionAge += dt; var chest = visionPos + Vector3.up * 1.2f;
            partnerLook = PartnerInGaze(chest, 30f) ? partnerLook + dt : 0; if (partnerLook > 0.35f || visionAge > 50f || (me.Transform.position - visionPos).sqrMagnitude < 9f) visionDone = true; bool iSee = me.Sees(chest, 0.05f);
            if (visionKind == VisionKind.Applauder && !visionDone && !iSee && (clapIn -= dt) <= 0) { clapIn = 7f; G.Audio?.Sfx("clap_single", chest, 0.35f); }
            if (visionDone && !iSee) EndVision(); // it is simply not there any more when you look back
        }
        void EndVision() { if (vision == null) return; vision = null; G.Enemies?.Despawn(FigureId); G.Enemies?.Despawn(DoubleId); }
    }
}
