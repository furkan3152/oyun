// The night for two (docs/tasarim/16): what the line does to it, his eyes and theirs, the one state both machines build from, hands, and being finished instead of killed.
using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
namespace OneWatching.Coop
{
    public sealed partial class CoopService
    {
        const float StateEvery = 1f, JobEvery = .2f, LoadLongest = 90f, HisEyes = 2.2f, SeesFar = 25f; const byte Whole = 0, Again = 1, OnlyJob = 2;
        int I => (int)Role; int He => 1 - (int)Role; /** this machine decides: it is the host's, or nobody else is there */ bool Owns => IsHost || !Active;
        static bool DuoBeat => G.Story?.CurrentBeat is { } b && b.StartsWith("co", StringComparison.Ordinal);

        void FreshDuo() { gaze.Reset(); tuck.Clear(); watch.Back(); mine.Clear(); theirs.Clear(); jobNews = false; pairByte = 0; peekyRule = false; seesHim = false; furtherTaken = offered = false; StandAt = null; BehindSteel = null; song = 0f; sleeve.Clear(); Me?.Unlock("coop_sleeve"); partnerSleeve = false; stateIn = jobIn = 0f; }
        void TickDuo(float dt)
        {
            bool bot = G.Game?.Cmd?.Autoplay == true; /* the automatic player says every frame that somebody is there, unless it rests */ menuFor = G.Game.Paused ? menuFor + dt : 0f; bool scene = G.Story is { InCutscene: true }; iAmAway = !scene && (GameInput.IdleSeconds > LineWatch.AwayAfter || menuFor > LineWatch.AwayAfter);
            bool he = PartnerAway && Fine; if (he && !toldAway) Say("co_partner_away", 4f); toldAway = he;
            TickWish(Time.deltaTime); squeeze.Tick(Time.deltaTime, Me, DuoBeat && (MyWish.sqrMagnitude > .04f || bot /* his pushing is not a key */)); TickHands(); seesHim = LooksAtHim(); if (Owns) { HostGaze(Time.deltaTime); TickTuck(Time.deltaTime); } else if (song > 0f) song = Mathf.Max(0f, song - Time.deltaTime / TuckRules.Song(G.Game.Difficulty));
            TickSleeve(Time.deltaTime); TickWatchers(dt); if (Solo || theyLoad) standIn.Tick(Time.deltaTime, Me, StandAt); if (saying > 0f && (saying -= Time.deltaTime) <= 0f) SpeakOfIt();
            if (!IsHost || !PartnerConnected || theyLoad || night == null) return; night.Seconds = G.Game.RunTime; if ((stateIn -= dt) <= 0f) SendState(Again); if ((jobIn -= dt) <= 0f) SendState(OnlyJob);
        }

        // ---- the line. Nobody is caught by it
        readonly LineWatch watch = new(); bool theyLoad, iLoad, knocking, waitingForHost, offered, furtherTaken, toldAway, iAmAway; double loadLimit; float menuFor; Vector3? wakeAt; float wakeYaw; BadLine bad;
        /** he is there: his machine has spoken a moment ago */ bool Fine => PartnerConnected && !theyLoad && hasFrame && watch.Phase == LinePhase.Fine; bool PartnerAway => hasFrame && latest.Has(AvatarFlags.Away); bool PartnerEyes => Fine && !latest.Has(AvatarFlags.Away | AvatarFlags.EyesShut | AvatarFlags.Dead | AvatarFlags.Phone);
        public bool Away(CoopRole who) => who == Role ? iAmAway : PartnerAway;
        void TickLine(float dt)
        {
            if (!InRun || iLoad || link is not (CoopLink.Together or CoopLink.Reconnecting)) return; if (theyLoad) { if (link == CoopLink.Together && Local < loadLimit) return; theyLoad = false; }
            var was = watch.Phase; if (!watch.Tick(Mathf.Min(dt, .1f))) { if (was < LinePhase.Lost && watch.Phase == LinePhase.Lost) Say("co_partner_lost", 5f); return; }
            if (partnerWire && IsHost) deadId = partnerId; partnerWire = false; Go(CoopLink.Solo); GoSolo(); // fifteen seconds without a word
        }
        void Heard() { bool lost = watch.Phase == LinePhase.Lost; watch.Heard(); if (lost) Say("co_partner_back"); }
        /// <summary>Alone from now on. Whoever is left owns the night; the figure takes the other half; the guest's machine keeps asking at the old door.</summary>
        void GoSolo()
        {
            Say(IsHost ? "co_partner_left" : "co_host_left", 5f); if (!InRun) return; waitingForHost = false; var at = standIn.Transform is { } figure && figure ? figure.position /* he was gone again before he had woken up */ : latest.Seq != 0 ? latest.Pos : Me != null ? Me.Transform.position : Vector3.zero;
            if (DuoBeat) standIn.Begin(at, latest.Yaw, latest.Has(AvatarFlags.Crouch)); if (night != null) { night.Seconds = G.Game.RunTime; G.Game.SaveNight(night); } if (!IsHost) _ = Knock();
        }
        /// <summary>One attempt after another, never two at once: often while the seat is still warm, every ten seconds after that, for as long as he plays.</summary>
        async Awaitable Knock()
        {
            if (knocking) return; knocking = true;
            try { while (!IsHost && joinedWith != null && !stopping && link is CoopLink.Reconnecting or CoopLink.Solo && InRun) { if (await Connect(joinedWith, life.Token)) break; LastError = null; double next = Local + (link == CoopLink.Reconnecting ? .5 : LineWatch.KnockEvery); while (Local < next) await Awaitable.NextFrameAsync(life.Token); } }
            catch (OperationCanceledException) { } finally { knocking = false; }
        }

        // ---- the night: one state, two copies, two files
        CoopState night, friends; uint acked; readonly RateLimit offers = new(.2, 2), acks = new(4, 10); float stateIn, jobIn; bool jobNews; readonly JobWatch jobWatch = new(); public CoopState State => InRun ? night : null; public bool BothSaved => !PartnerConnected || night == null || acked == StepKey(night);
        static uint StepKey(CoopState s) => StateBytes.Hash32(s.Beat + ":" + s.Step + ":" + s.RunId);
        void TakeUpNight() { night = G.Game.Night ?? new CoopState { RunId = (uint)Token() | 1u }; if (G.Game.LastCheckpoint is { } at && KnownBeat(at)) night.Enter(at, night.Beat == at ? night.Step : 0); gaze.Restore(night.LastCaught, night.InARow); acked = 0; }
        void NightBeat(string beat) { if (night == null || !Owns || !beat.StartsWith("co", StringComparison.Ordinal) && night.Beat.StartsWith("co", StringComparison.Ordinal)) return; if (night.Beat != beat) night.Enter(beat); handForced = haul = false; StandAt = null; if (tuck.Any) for (int i = 0; i < 2; i++) if (tuck.Held(i)) { tuck.Release(i); Tell(Freed_, i); Show(Freed_, i, 255, lastCause); } KeepStep(); }
        public void StepTo(int step) { if (!Owns || night == null || step < 0 || step > 255 || step == night.Step) return; night.Enter(night.Beat, step); KeepStep(); }
        /// <summary>A step is done: it is on both disks before anybody has turned round.</summary>
        void KeepStep() { night.Seconds = G.Game.RunTime; if (DuoBeat) G.Game.SaveNight(night); if (PartnerConnected && IsHost) SendState(Whole); }
        void SendState(byte kind)
        {
            if (kind == OnlyJob) { jobIn = JobEvery; if (night.Job == null && !tuck.Any) return; } else stateIn = StateEvery; w.Begin(Msg.State).U8(kind); byte[] b; if (kind == OnlyJob) { if (night.Job != null) { var j = new StateWriter(PairJob.Bytes); night.Job.Write(j); b = j.ToArray(); } else b = Array.Empty<byte>(); } else b = night.ToBytes();
            w.Unit(Mathf.Max(tuck.SongLeft(0), tuck.SongLeft(1))); Raw(b); Send(kind == Whole);
        }
        void Raw(byte[] b) { w.U16((ushort)b.Length); foreach (byte x in b) w.U8(x); } static byte[] Raw(ref WireReader r) { int n = r.U16(); if (!r.Ok || n > CoopState.MaxBytes || n > r.Left) { r.Fail(); return null; } var b = new byte[n]; for (int i = 0; i < n; i++) b[i] = r.U8(); return b; }
        void ReadState(ref WireReader r)
        {
            int kind = r.U8(); float left = r.Unit(); var b = Raw(ref r); if (!r.Ok || kind > OnlyJob || night == null) return; song = caughtLocal || caughtPartner ? left : 0f;
            if (kind == OnlyJob) { if (night.Job != null && b.Length == PairJob.Bytes && night.Job.Read(new StateReader(b))) jobNews = true; return; }
            var s = CoopState.FromBytes(b); if (s == null || s.RunId != night.RunId || !KnownBeat(s.Beat)) return; if (night.Take(s)) jobNews = true; if (kind != Whole) return; if (s.Beat.StartsWith("co", StringComparison.Ordinal)) G.Game.SaveNight(night); w.Begin(Msg.SaveAck).U32(StepKey(night)); Send(true);
        }
        public JobCue Work(PairJob job, float dt, in JobHand danny, in JobHand zoe, bool near = false)
        {
            if (!Owns) { var c = JobCue.None; if (jobNews) { jobNews = false; c = jobWatch.Look(job); } job.Tick(dt, danny, zoe, near); return c; } // guessed ahead until the next word of the host
            if (job.HasThing && job.Kind == JobKind.Places) for (int i = 0; i < 2; i++) { var h = i == 0 ? danny : zoe; if (h.Holds && h.Here && job.Holder < 0) job.Take(i); else if (!h.Holds && job.Holder == i) job.PutDown(i); }
            var cue = job.Tick(dt, danny, zoe, near); if ((cue & (JobCue.Step | JobCue.Done | JobCue.Undone)) != 0) KeepStep(); else if (cue != JobCue.None) jobIn = 0f; return cue;
        }

        // the friend's version of a night both have
        public CoopState FriendsNight => friends; public void TurnDown() => friends = null;
        void Offer() { var s = InRun ? night : G.Game?.SavedNight(); if (s == null || s.Beat == "") return; if (InRun) s.Seconds = G.Game.RunTime; w.Begin(Msg.Further); Raw(s.ToBytes()); Send(true); }
        /// <summary>Host: a guest who kept playing alone brings the night back. Only this night, only when it is further, only once for each time he sits down.</summary>
        void ReadFurther(ref WireReader r)
        {
            var b = Raw(ref r); if (!r.Ok || !offers.Take(Local)) return; var s = CoopState.FromBytes(b); if (s == null || !KnownBeat(s.Beat)) return;
            if (!InRun) { if (G.Game?.SavedNight(s.RunId) is { } mine && CoopState.Further(s, mine)) friends = s; return; }
            if (furtherTaken || night == null || s.RunId != night.RunId || !CoopState.Further(s, night)) { SendBegin(null); return; } furtherTaken = true; theyLoad = true; loadLimit = Local + LoadLongest; G.Game.StartNight(G.Game.Difficulty, s);
        }

        // ---- he and two pairs of eyes
        readonly PairGaze gaze = new(); readonly Wander mine = new(), theirs = new(); bool seesHim, peekyRule; byte pairByte; int toWhom = -1; ushort toSeq; double shownAt = -1;
        static IPeeky Him => G.Enemies?.Peeky is { } p && p.Transform && p.Visible ? p : null; static Vector3 Head(IPeeky p) => p.Transform.position + Vector3.up * HisEyes;
        /// <summary>Judged here, on the picture this player has, and told to the host as one bit.</summary>
        bool LooksAtHim() { var me = Me; if (me == null || me.Dead || EyesShut || iAmAway || Him is not { } p || G.UI is { PhoneOpen: true }) return false; var h = Head(p); return (h - me.EyePos).magnitude <= SeesFar && (me.InGaze(h, Gaze.PeekyHalfAngle) || me.InGaze(p.Transform.position + Vector3.up * 1.5f, Gaze.PeekyHalfAngle)); }
        bool PartnerSeesHim => PartnerEyes && latest.Has(AvatarFlags.SeesHim) && Him is { } p && guard.MayLookAt(Head(p), Gaze.PeekyHalfAngle, SeesFar);
        bool Free(int who) => who == I ? !caughtLocal && !waking && !iAmAway && Me is { Dead: false } && !tuck.InPeace(who) : Fine && !caughtPartner && !PartnerAway && !latest.Has(AvatarFlags.Dead) && !tuck.InPeace(who);
        void HostGaze(float dt)
        {
            var p = Him; peekyRule = PartnerConnected && p != null && !p.PermanentChase && p.State is not (PeekyState.Dormant or PeekyState.Sleep or PeekyState.HoldsDown or PeekyState.Occupies); if (Me is { } me && me.Transform) mine.Tick(dt, me.Transform.position); if (hasFrame) theirs.Tick(dt, latest.Pos);
            if (!peekyRule) { if (gaze.Phase != PairPhase.Work) gaze.Reset(); toWhom = -1; return; } bool a = Free(I), b = Free(He); if (!a) gaze.Absent(I); if (!b) gaze.Absent(He); bool sa = a && seesHim, sb = b && PartnerSeesHim; float rtt = Mathf.Clamp((float)(2 * (SharedTime - latest.Time)), 0f, .5f); gaze.Difficulty = G.Game.Difficulty;
            if (I == 0) gaze.Tick(dt, sa, sb, 0f, rtt); else gaze.Tick(dt, sb, sa, rtt, 0f);
            if (gaze.Phase == PairPhase.Work && p.State != PeekyState.Display) { float na = a && Me.HidingIn == null ? Near(Me.Transform.position, Me.NoiseLevel) : 0f, nb = b && latest.Hide == AvatarFrame.None ? Near(latest.Pos, latest.Noise) : 0f; int who = PairGaze.Prefer(na, nb, mine.Metres, theirs.Metres); if (who >= 0) gaze.Heard(who == 0 ? I : He); float Near(Vector3 at, float loud) => Vector3.Distance(at, p.Transform.position) < 6f + 14f * loud ? loud : 0f; }
            int to = gaze.Phase == PairPhase.To ? gaze.Target : -1; if (to != toWhom) { toWhom = to; toSeq = (ushort)(hordeSeq + 1); shownAt = -1; } if (to == He && shownAt < 0 && latest.HordeSeen != 0 && !AvatarFrame.Newer(toSeq, latest.HordeSeen)) shownAt = Local;
        }
        float Shown(int who) => who == I ? gaze.PhaseTime : shownAt < 0 ? 0f : (float)(Local - shownAt);
        byte PairByte() => (byte)((int)gaze.Phase | gaze.HeadAt + 1 << 3 | gaze.Arms << 5 | (peekyRule ? 128 : 0));
        void ReadPair(byte b) { if ((b & 7) > (int)PairPhase.Held || (b >> 3 & 3) > 2 || (b >> 5 & 3) > 2) return; pairByte = b; }
        public bool PairRule => PartnerConnected && (IsHost ? peekyRule : (pairByte & 128) != 0); public PairPhase PeekyPhase => !PairRule ? PairPhase.Work : IsHost ? gaze.Phase : (PairPhase)(pairByte & 7);
        public CoopRole? PeekyFaces { get { if (!PairRule) return null; int h = IsHost ? gaze.HeadAt : (pairByte >> 3 & 3) - 1; return h < 0 ? null : (CoopRole)h; } } public int PeekyArms => !PairRule ? 0 : IsHost ? gaze.Arms : pairByte >> 5 & 3; public void PeekyLost() { if (IsHost) gaze.Lose(); }
        public bool PeekyWantsPartner => PartnerConnected && !PartnerCaught && Fine && (Caught || (gaze.Target >= 0 ? gaze.Target : gaze.HeadAt) == He); public bool PeekyHearsPartner => PartnerConnected && gaze.Target == He;
        /// <summary>For the shutter of co3.06: his hands are under the steel, only his head decides.</summary>
        public void PeekyHold(bool on) { if (Owns) gaze.Hold(on); }
        public bool MayGrabMe(float distance)
        {
            if (!InRun) return true; if (!PartnerConnected) return !tuck.InPeace(I); if (!watch.MayCatch || !Free(I) || BehindSteel == Role) return false; if (!PairRule) return true; if (gaze.Spares(I, Free(He))) { gaze.Lose(); return false; } return gaze.MayGrab(I, distance, Shown(I));
        }
        bool MayTakePartner(string id) { if (!Free(He) || BehindSteel is { } far && (int)far == He) return false; if (id != "peeky" || !PairRule) return true; if (Him is not { } p) return false; if (gaze.Spares(He, Free(I))) { gaze.Lose(); return false; } var at = avatar != null ? avatar.Shown.Pos : latest.Pos; at.y = p.Transform.position.y; return gaze.MayGrab(He, Vector3.Distance(at, p.Transform.position), Shown(He)); }

        // ---- the number
        readonly Watchers watchers = new(); public int WatchingMe => InRun && night != null && night.Is(NumberOn) ? watchers.Count : -1; public bool FilmedByFriend => WatchingMe >= 0 && watchers.Rec; /** the lights are out, and only the link between the two phones is left: the beat sets it */ const string NumberOn = "number";
        void TickWatchers(float dt)
        {
            var me = Me; if (me == null || G.World == null) return; var f = new WatchFacts { FriendHasEyes = PartnerEyes, FriendFilms = Fine && latest.Has(AvatarFlags.Film), Off = Watchers.OffIn(G.Layout?.RoomAt(me.Transform.position + Vector3.up * .3f), me.HidingIn) || G.Story is { InCutscene: true } };
            var chest = me.Transform.position + Vector3.up * 1.2f; if (f.FriendHasEyes) f.FriendHasMe = Watchers.InMiddle(latest.Eye, Angles.Dir(latest.Yaw, latest.Pitch), chest) && G.World.CanSee(latest.Eye, chest);
            if (Him is { } p) { var h = Head(p); bool faces = PairRule ? PeekyFaces == Role && Vector3.Distance(h, me.EyePos) <= Watchers.Far : p.State is not (PeekyState.Sleep or PeekyState.Dormant) && Watchers.Faces(h, p.Transform.forward, me.EyePos); f.HeFaces = faces && G.World.CanSee(h, me.EyePos); } watchers.Tick(dt, f);
        }

        // ---- hands
        bool handOut, handForced, haul, squeezed, squeezeWas, eyesShut; float squeezeFor; Vector3 wishFrom; HandPoint handPoint; public bool HandOut { get => handOut; set => handForced = value; } public bool Hauling { get => haul; set => haul = value; } public bool HandInHand => handOut && Fine && latest.Has(AvatarFlags.Hand) && HandNear(TuckRules.HandReach); public bool EyesShut => eyesShut; public event Action Squeezed;
        bool HandNear(float reach) { var me = Me; return me != null && avatar != null && (me.Transform.position - avatar.Shown.Pos).sqrMagnitude <= reach * reach; }
        void TickHands()
        {
            var me = Me; bool may = me != null && !me.Dead && !GameInput.Suspended && !G.Game.Paused && G.UI is not { PhoneOpen: true } && G.Minigames is not { Active: true }; bool was = HandInHand, use = may && GameInput.Held(GameAction.Interact);
            handOut = handForced || use && !haul && Fine && HandNear(TuckRules.HandReach) && (was || Nearest(me)); bool holds = HandInHand; if (holds && !was) G.Audio?.Sfx("cloth_move", avatar?.Shown.Pos, .5f);
            if (holds && may && GameInput.Down(GameAction.Talk)) squeezeFor = .25f; squeezed = holds && squeezeFor > 0f; squeezeFor -= Time.unscaledDeltaTime; bool his = holds && latest.Has(AvatarFlags.Squeeze); if (his && !squeezeWas) Squeezed?.Invoke(); squeezeWas = his;
            eyesShut = may && (holds || caughtLocal) && GameInput.Held(GameAction.Crouch);
            if (PartnerConnected && avatar != null) { if (handPoint == null) Interactables.Add(handPoint = new HandPoint(this)); } else DropHand();
        }
        void DropHand() { if (handPoint == null) return; Interactables.Remove(handPoint); handPoint = null; handOut = squeezed = eyesShut = false; }
        internal bool HandWanted => Fine && !caughtLocal && (caughtPartner || partnerSleeve || latest.Has(AvatarFlags.Hand) || HandNear(1.1f));
        // the hand goes to the friend only when nothing else is nearer to the middle of the picture
        bool Nearest(IPlayer me) { var at = avatar.Shown.Pos + Vector3.up * 1.1f; float mineAt = me.GazeAngle(at); if (mineAt > 40f) return false; var all = Interactables.All; for (int i = 0; i < all.Count; i++) { var x = all[i]; if (x == handPoint || !x.Enabled || (x.Focus - me.EyePos).magnitude > x.Range + .3f) continue; if (me.GazeAngle(x.Focus) < mineAt) return false; } return true; }
        /// <summary>Which way he wants to walk, also when something holds him. A body that is moved without keys (the automatic player) shows its wish by walking.</summary>
        public Vector3 MyWish { get; private set; }
        void TickWish(float dt) { var me = Me; if (me == null || !me.Transform || dt <= 0f) { MyWish = Vector3.zero; return; } var at = me.Transform.position; var d = (at - wishFrom) / dt; wishFrom = at; d.y = 0f; var keys = GameInput.Suspended ? Vector2.zero : GameInput.Move; walked = Vector3.Lerp(walked, d.magnitude < 9f ? d : Vector3.zero, 1f - Mathf.Exp(-8f * dt)); MyWish = keys.sqrMagnitude > .01f ? PairHands.Wish(keys, me.LookDir) : walked.magnitude > .5f && G.Game?.Cmd?.Autoplay == true ? walked.normalized : Vector3.zero; } Vector3 walked;
        AvatarFlags DuoFlags() => (handOut ? AvatarFlags.Hand : 0) | (squeezed ? AvatarFlags.Squeeze : 0) | (haul ? AvatarFlags.Haul : 0) | (eyesShut ? AvatarFlags.EyesShut : 0) | (seesHim ? AvatarFlags.SeesHim : 0) | (iAmAway ? AvatarFlags.Away : 0);

        // ---- he does not kill, he finishes people
        const byte Put_ = 0, Leaves = 1, Returns = 2, Mark = 3, Freed_ = 4, Over = 5, Both = 6, SleeveOn = 7, SleeveOff = 8; readonly TuckRules tuck = new(); readonly Sleeve sleeve = new(); readonly StandIn standIn = new(); readonly Squeeze squeeze = new(); readonly RateLimit askCatch = new(2, 3), tuckIn = new(5, 20);
        bool caughtLocal, caughtPartner, partnerSleeve, passThrough, waking; string lastCause; float song, saying; int sayMark; public bool Caught => caughtLocal; public bool PartnerCaught => caughtPartner; public float SongLeft => caughtLocal || caughtPartner ? Owns ? Mathf.Max(tuck.SongLeft(0), tuck.SongLeft(1)) : song : 0f; public Marks MarksOf(CoopRole who) => night?.Marked[(int)who] ?? Marks.None; public Transform Standing => standIn.Transform; public Vector3? StandAt { get; set; }
        static string Short(string s) => string.IsNullOrEmpty(s) ? "unknown" : s.Length > 40 ? s.Substring(0, 40) : s;
        public bool TryCatch(string cause)
        {
            if (passThrough || !InRun || !PartnerConnected && link != CoopLink.Reconnecting && !DuoBeat) return false; if (caughtLocal || waking || tuck.InPeace(I)) return true; lastCause = Short(cause); if (link == CoopLink.Reconnecting || PartnerConnected && !watch.MayCatch) return true;
            if (DeathLog.IsMannequin(cause)) { HoldSleeve(); return true; } if (Owns) { Judge(I, lastCause); return true; } if (askCatch.Take(Local)) { w.Begin(Msg.Caught).Str(lastCause); Send(true); } return true; // the host answers with the place
        }
        public bool CatchPartner(string enemyId, string cause) { if (!IsHost || !MayGrabPartner(enemyId)) return false; if (DeathLog.IsMannequin(cause)) { if (partnerSleeve) return false; partnerSleeve = true; Tell(SleeveOn, He); return true; } return Judge(He, Short(cause)); }
        public CoopRole? BehindSteel { get; set; }
        public void LetsGo() { if (!Owns || night == null) return; for (int who = 0; who < 2; who++) if (tuck.Held(who)) { tuck.Release(who); Tell(Freed_, who); Show(Freed_, who, 255, lastCause); } }
        public void Rescue() { } // the hand itself does it, for as long as it is held out: TickTuck
        void Tell(byte kind, int who, int place = 255, string cause = "") { if (!PartnerConnected) return; w.Begin(Msg.Tuck).U8(kind).U8((byte)who).U8((byte)place).Str(cause); Send(true); }
        bool Judge(int who, string cause)
        {
            var all = PutPlaces.All(G.Layout); if (night == null || all.Count == 0) return false; bool other = Free(1 - who) && PartnerConnected; Vector3 a = Me.Transform.position, b = latest.Pos; int place = PutPlaces.Pick(all, who == I ? a : b, other ? who == I ? b : a : null); tuck.Difficulty = G.Game.Difficulty;
            var cue = tuck.Catch(who, all[place].id, other); if (cue == TuckCue.None && !tuck.Held(who)) return false; night.Caught[who]++; night.InARow = night.LastCaught == who ? night.InARow + 1 : 1; night.LastCaught = who; gaze.Caught(who);
            byte kind = cue == TuckCue.Both ? Both : Put_; if (kind == Both) night.Job?.UndoByCatch(); Tell(kind, who, place, cause); Show(kind, who, place, cause); KeepStep(); return true;
        }
        void TickTuck(float dt)
        {
            if (night == null || link == CoopLink.Reconnecting || PartnerConnected && !Fine) return; // the song waits for the line
            float apart = Me != null && hasFrame ? Vector3.Distance(Me.Transform.position, avatar != null ? avatar.Shown.Pos : latest.Pos) : 999f;
            for (int who = 0; who < 2; who++)
            {
                bool me = who == I; TuckInput i = default; if (tuck.Held(who)) { var place = Him is { } p ? Head(p) : me ? Me.EyePos : latest.Eye; i = me ? new TuckInput { EyesShut = eyesShut, LooksAtHim = seesHim, FriendHand = latest.Has(AvatarFlags.Hand), FriendFilms = latest.Has(AvatarFlags.Film) && guard.MayLookAt(place, 25f, 25f) } : new TuckInput { EyesShut = latest.Has(AvatarFlags.EyesShut), LooksAtHim = PartnerSeesHim, FriendHand = handOut, FriendFilms = Me.IsFilming && Me.InGaze(place, 25f) }; i.FriendDistance = apart; }
                var cue = tuck.Tick(who, dt, i, ref night.Marked[who]); if (cue == TuckCue.None) continue; if ((cue & TuckCue.Marked) != 0) Both_(Mark, who, (int)night.Marked[who]); if ((cue & TuckCue.Leaves) != 0) Both_(Leaves, who); if ((cue & TuckCue.Returns) != 0) Both_(Returns, who); if ((cue & TuckCue.Freed) != 0) Both_(Freed_, who); if ((cue & TuckCue.Over) != 0) { night.Job?.UndoByCatch(); Both_(Over, who); } if ((cue & (TuckCue.Marked | TuckCue.Over)) != 0) KeepStep();
            }
            void Both_(byte kind, int who, int n = 255) { Tell(kind, who, n); Show(kind, who, n, lastCause); }
        }
        void ReadTuck(ref WireReader r)
        {
            int kind = r.U8(), who = r.U8(), place = r.U8(); string cause = r.Str(48); if (!r.Ok || kind > SleeveOff || who > 1 || !tuckIn.Take(Local) || Me == null) return;
            if (IsHost) { if (who != He) return; if (kind == SleeveOff) partnerSleeve = false; else if (kind == SleeveOn) partnerSleeve = true; return; } // of himself he may say that a sleeve holds him, and nothing else
            if (kind == SleeveOn) { if (who == I) HoldSleeve(); else partnerSleeve = true; return; } if (kind == SleeveOff) { if (who != I) partnerSleeve = false; return; } Show((byte)kind, who, place, cause);
        }
        /// <summary>The same on both machines.</summary>
        void Show(byte kind, int who, int n, string cause)
        {
            bool me = who == I; var p = IsHost || !PartnerConnected ? G.Enemies?.Peeky : null;
            switch (kind)
            {
                case Put_:
                {
                    var all = PutPlaces.All(G.Layout); if (n >= all.Count) return; var at = all[n]; song = 1f; if (p != null && p.Transform) { var side = at.pos + Forward(at.yaw) * .9f; if (p.Visible) p.Teleport(side, at.yaw + 180f); else p.Appear(side, at.yaw + 180f); p.State = PeekyState.Display; }
                    if (me) { caughtLocal = true; lastCause = cause; var pl = Me; pl.LeaveHiding(); pl.Drop(); pl.Teleport(at.pos, at.yaw); pl.Lock("coop_caught"); G.Minigames?.Cancel(); G.Audio?.Sfx("peeky_hug", null, .8f); G.Audio?.Sfx("blanket_on", null, .6f); Say("co_caught_me", 5f); }
                    else { caughtPartner = true; G.UI?.Objective("co_rescue", Text("co_rescue_goal"), at.pos); if (BehindSteel != Role) Ev.BotGoal?.Invoke(new BotGoal { Kind = "hold", Id = "coop_rescue", Target = at.pos + Vector3.up * 1.1f, Radius = 1.6f }); } Ev.CoopCaught?.Invoke(me, cause); break;
                }
                case Mark: if (night != null && n <= 7) night.Marked[who] = (Marks)n; sayMark = n; G.Audio?.Sfx((n & 4) != 0 ? "peeky_stitch" : (n & 2) != 0 ? "glove_pull" : "band_slip", me ? null : avatar?.Shown.Pos, .8f); break;
                case Leaves: if (p != null && p.Visible) p.Vanish(); break;
                case Returns: if (p != null && !p.Visible && tuck.Place(who) is { } id && G.Layout.TryGet(id, out var a)) p.Appear(a.Pos + Forward(a.Yaw) * .9f, a.Yaw + 180f); break;
                case Freed_: if (p != null && p.Visible) p.State = PeekyState.Lurk; if (me) { ClearCaughtLocal(); Me?.Revive(); Say("co_freed_me"); } else ClearPartnerCaught(); G.Audio?.Sfx("blanket_off", me ? Me?.Transform.position : avatar?.Shown.Pos); if (sayMark != 0) { saying = 4f; sayWho = who; } Ev.CoopRescued?.Invoke(me); break;
                case Over: if (p != null && p.Visible) p.Vanish(); if (me) _ = Wake(false, cause); else ClearPartnerCaught(); break;
                case Both: if (p != null && p.Visible) p.Vanish(); tuck.Clear(); tuck.Release(0); tuck.Release(1); ClearPartnerCaught(); _ = Wake(true, cause); break;
            }
        }
        int sayWho; static Vector3 Forward(float yaw) => Angles.Dir(yaw, 0f);
        // Danny says what he finds on himself, Zoe what she finds; the stitch is only seen by the other one
        void SpeakOfIt() { int n = (sayMark & 4) != 0 ? 3 : (sayMark & 2) != 0 ? 2 : 1; sayMark = 0; bool zoe = n == 3 ? sayWho == 0 : sayWho == 1; string id = $"co_tuck_{(n == 3 ? sayWho == 0 ? "zoe" : "danny" : sayWho == 1 ? "zoe" : "danny")}_0{n}", t = T(id); if (t == null) return; bool me = zoe == (Role == CoopRole.Zoe); float s = G.Audio?.Say(id, me ? Me?.Transform : avatar?.Transform) ?? 0f; G.UI?.Subtitle(me ? MyName : PartnerName, t, Mathf.Max(2f, s)); }
        /// <summary>The song is over. No reload: the friend's night goes on, he wakes where they last rested.</summary>
        async Awaitable Wake(bool both, string cause)
        {
            if (waking) return; waking = true; var ct = life.Token; Me?.Lock("coop_wake"); bool first = night != null && !night.Is("piece_seen"); if (night != null && Owns) night.Set("piece_seen", 1); // the numbers of the state belong to whoever decides
            try
            {
                if (both && G.UI != null) await G.UI.ShowDeath(new DeathInfo { Views = 2, Cause = cause, Room = G.Layout?.RoomAt(Me.Transform.position + Vector3.up * .3f), Frame = Me.DeathFrame }, ct);
                else { G.Audio?.Sfx("peeky_hug", null, 1f); if (G.UI != null) await G.UI.Fade(1f, first ? 1.6f : .5f, ct); double t = Local + (first ? 3f : 1f); while (Local < t) await Awaitable.NextFrameAsync(ct); }
                if (G.UI != null) await G.UI.Fade(1f, 0f, ct); ClearCaughtLocal(); if (InRun && Me is { } me && night != null && G.Layout.TryGet(night.Rest, out var bed)) { me.LeaveHiding(); me.Teleport(bed.Pos + (both ? Angles.Dir(bed.Yaw + 90f, 0f) * (I == 0 ? -.45f : .45f) : Vector3.zero), bed.Yaw + (both && I == 1 ? 180f : 0f)); } G.Audio?.Sfx("breath_in_close", null, .7f); if (InRun && G.UI != null) await G.UI.Fade(0f, 1.4f, ct);
            }
            catch (OperationCanceledException) { } finally { waking = false; ClearCaughtLocal(); Me?.Unlock("coop_wake"); }
        }
        void ClearCaughtLocal() { if (!caughtLocal) return; caughtLocal = false; Me?.Unlock("coop_caught"); }
        void ClearPartnerCaught() { if (!caughtPartner) return; caughtPartner = false; G.UI?.ObjectiveDone("co_rescue"); G.Story?.GoalAgain(); }
        void HoldSleeve() { if (sleeve.Held || caughtLocal) return; sleeve.Hold(); var me = Me; me?.LeaveHiding(); me?.Lock("coop_sleeve"); Tell(SleeveOn, I); }
        void TickSleeve(float dt)
        {
            if (!sleeve.Held) return; bool friend = Fine && latest.Has(AvatarFlags.Hand) && HandNear(TuckRules.HandReach); if (!sleeve.Tick(dt, friend, GameInput.Held(GameAction.Interact) || G.Game.Cmd?.Autoplay == true, out bool loud)) return; Me?.Unlock("coop_sleeve"); Tell(SleeveOff, I); G.Audio?.Sfx("cloth_move", Me?.Transform.position, 1f); if (!loud || Me == null) return; var at = Me.Transform.position; if (Owns) G.Enemies?.MakeNoise(at, Sleeve.Noise); else OnNoise(at, Sleeve.Noise, "player");
        }
        /// <summary>The other one is gone: nobody can pull him out, so he wakes; whoever was held over there is not here any more.</summary>
        void ApartDuo()
        {
            bool stuck = caughtLocal; tuck.Clear(); partnerSleeve = false; if (stuck) { if (DuoBeat) Show(Over, I, 255, lastCause); else { ClearCaughtLocal(); DieForReal(lastCause); } } ClearPartnerCaught(); DropHand(); partnerPauseWas = false;
        }
        void DieForReal(string cause) { var me = Me; if (me == null) return; passThrough = true; try { me.Die(Short(cause)); } finally { passThrough = false; } }

        // ---- the way out of this home
        readonly PortDoor door = new(); bool doorAsked; const string PortKey = "coop.port"; public bool AskRouter { get => G.Game?.Meta(PortKey, false) ?? false; set { G.Game?.SetMeta(PortKey, value); if (IsHost && nm && nm.IsListening && provider is DirectProvider) _ = OpenDoor(transport.ConnectionData.Port); } }
        public string LineOfRoom => !IsHost || RoomCode == null || !(provider is DirectProvider) || door.Asking ? null : !doorAsked ? PortTalk.IsPublic(Coop.RoomCode.LocalAddress()) ? "ui_coop_line_open" : "ui_coop_line_house" : door.Line switch { LineKind.Open => "ui_coop_line_open", LineKind.Shared => "ui_coop_line_shared", _ => "ui_coop_line_house" };
        /// <summary>Only when the player has asked for it. The code of the room says the address a friend can really reach.</summary>
        async Awaitable OpenDoor(ushort port)
        {
            var ip = Coop.RoomCode.LocalAddress(); if (!AskRouter) { door.Close(); doorAsked = false; if (RoomCode != null) RoomCode = Coop.RoomCode.Encode(ip, port); return; } doorAsked = true; await door.Open(port, ip); if (this == null || !IsHost || RoomCode == null || !doorAsked) return;
            RoomCode = door.Line == LineKind.Open ? Coop.RoomCode.Encode(door.Outer, door.OuterPort) : Coop.RoomCode.Encode(ip, port);
        }
        void CloseDoor(bool wait) { doorAsked = false; door.Close(wait); }
    }
}
