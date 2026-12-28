using System;
using System.Collections.Generic;
using UnityEngine;
namespace OneWatching.Chars
{
    public struct PeekySenses
    {
        public Vector3 Self, Player, PlayerVel;
        /// <summary>player centred him this frame (±12°, line of sight), or a screen that shows him</summary>
        public bool Centred;
        /// <summary>his own eyes: line of sight and in front of him, never true for a hidden player</summary>
        public bool CanSee;
        public bool PlayerHidden, HoldingBreath, Posing, PlayerDead, Grace;
        public string HideId; public Vector3 HidePos; public float Recentred, Noise; /** walking distance to the player when the actor knows it, else 0 */ public float Gap;
        /// <summary>The hiding place: its kind, what he has learned about it (null: nothing is known, the old rule of breath holds), OCCUPIED outside, how long the player is in there.</summary>
        public string Family; public HideHabit? Habit; public bool Marked; public float HiddenFor;
        /// <summary>The kind he opens first tonight. Waits: near the end he does not look for anybody any more. He sits down outside.</summary>
        public string First; public bool Waits;
        /// <summary>Two pairs of eyes (16, 1.2.1): both play and he follows their rule. Phase says what he does with them; Face is where his head points.</summary>
        public bool Pair; public PairPhase Phase; public Vector3 Face;
    }
    public enum PeekyMove { Hold, Walk, StepBack, Run, Follow }
    [Flags] public enum PeekyCue
    {
        None = 0, Focus = 1, LoseFocus = 2, StepBack = 4, ArmsLength = 8, Catch = 16, Tell = 32, InspectDone = 64, LetGo = 128, LedArrived = 256,
        SearchStart = 512, SpotFound = 1024, GaveUp = 2048, ChaseStart = 4096, Jingle = 8192, CloserBand = 16384, FartherBand = 32768,
        /** at a hiding place */ Listens = 1 << 16, Leans = 1 << 17, Opens = 1 << 18, Touches = 1 << 19, Tidies = 1 << 20, /** he sits down outside; he gets up */ Waits = 1 << 21, GetsUp = 1 << 22, /** he is gone */ Left = 1 << 23,
        CareBegins = 1 << 24, CareTakes = 1 << 25, CareDone = 1 << 26, HandTaken = 1 << 27
    }
    public struct PeekyOrder { public PeekyMove Move; public Vector3 Target, Look; public float Speed, StopAt; public PeekyCue Cue; public PerformAct Act; }

    /// <summary>All decisions of Peeky. No engine objects: the actor feeds senses and carries out orders.</summary>
    public sealed class PeekyBrain
    {
        public const float ArmsLength = 1.25f, BackStep = .75f, /** from the moment he stands at the place he saw you climb into until he has it open */ OpenSeconds = 1.3f, RiseSeconds = 2.5f;
        static readonly float[] bands = { 3f, 5f, 8f, 12f, 18f, 26f };
        public readonly Attention Attention = new(); public readonly SearchPlanner Search = new(); public readonly InspectLogic Inspect = new(); public readonly PerformScript Perform = new(); public readonly DoorRule Doors = new(); public readonly Savour Savour = new(); public readonly CareScript Care = new(); public readonly LedHand Hand = new();
        public PeekyState State { get; private set; } = PeekyState.Dormant; public PeekyState BeforePerform { get; private set; } = PeekyState.Lurk;
        public Difficulty Difficulty = Difficulty.Creator; public bool Permanent, Lethal = true, /** the beat is one in which nobody can kill him */ Learns; bool Kills => Lethal && !Learns; public float Ease = 1f, SpeedScale = 1f; public Vector3 LeadTarget; public bool HasLead; public int Band { get; private set; } = -1;
        public IReadOnlyList<SearchSpot> Spots; public Vector3 LastKnown { get; private set; } public float LostFor { get; private set; } public float StateTime { get; private set; }
        Rng rng = new(8); Vector3 lastDir; float witness = 99f, armTime, seenTime, backLeft; bool armRaised, ledOff; string caughtIn; float openTime, rise, lag; Vector3 leaveTo; bool leaveFirm;
        /// <summary>He saw the player climb in there and is on his way.</summary>
        public bool SawHiding => caughtIn != null; /** the old way of leading: he has arrived or let go for good */ public bool Dropped => ledOff; /** he sits outside and does not look in */ public bool Waiting { get; private set; } public bool Leaving { get; private set; } /** what he was before he had something to do */ public PeekyState BeforeCare { get; private set; } = PeekyState.Lurk;

        public void Seed(int s) => rng = new Rng(s);
        public void Reset(PeekyState s) { Attention.Reset(); Band = -1; HasLead = false; Hand.Reset(); Doors.Reset(); Savour.Reset(); Set(s); }
        public void Set(PeekyState s)
        {
            if (s == PeekyState.Perform && State != PeekyState.Perform) BeforePerform = State is PeekyState.Approach or PeekyState.Lurk or PeekyState.Display ? State : PeekyState.Lurk;
            if (State == PeekyState.Perform && s != PeekyState.Perform) Perform.Stop();
            if (s != PeekyState.Search) Search.Stop(); if (s != PeekyState.Inspect) Inspect.End(); if (s != PeekyState.Caring) Care.Stop(); else if (State != PeekyState.Caring) BeforeCare = State == PeekyState.Perform ? BeforePerform : State is PeekyState.Chase or PeekyState.Search or PeekyState.Inspect or PeekyState.Dormant ? PeekyState.Lurk : State; if (s != PeekyState.Led) { Hand.Reset(); HasLead = false; }
            State = s; StateTime = 0; armTime = 0; armRaised = false; seenTime = 0; LostFor = 0; backLeft = 0; ledOff = false; caughtIn = null; openTime = lag = noWay = 0; Waiting = Leaving = false;
            if (s == PeekyState.Inspect) Inspect.Begin(Difficulty); if (s == PeekyState.Perform) Perform.Begin((int)rng.Next());
        }
        public void Know(Vector3 p, Vector3 dir) { LastKnown = p; lastDir = dir; LostFor = 0; }
        void StartSearch(ref PeekyOrder o) { var l = LastKnown; var d = lastDir; Set(PeekyState.Search); Search.Begin(Spots, l, d, Difficulty, ref rng, first); o.Cue |= PeekyCue.SearchStart; } string first;
        /// <summary>He has had enough of it and walks off. firm: nothing holds him, not even a look.</summary>
        public void Leave(Vector3 to, bool firm = false) { if (State != PeekyState.Lurk) Set(PeekyState.Lurk); Leaving = true; leaveTo = to; leaveFirm = firm; }
        /// <summary>One more small thing to do. Several calls make a round; afterwards he is what he was before.</summary>
        public void DoCare(string deed, Vector3 at, float seconds) { if (State != PeekyState.Caring) Set(PeekyState.Caring); Care.Add(deed, at, seconds); }
        public void Lead(Vector3 to) { LeadTarget = to; HasLead = true; ledOff = false; }

        public PeekyOrder Tick(float dt, in PeekySenses s)
        {
            var o = new PeekyOrder { Move = PeekyMove.Hold, Target = s.Self, Look = s.Player }; StateTime += dt; first = s.First; here = s.Self; stuck = blocked; blocked = false;
            if (State is PeekyState.Dormant or PeekyState.Sleep or PeekyState.HoldsDown or PeekyState.Occupies) { o.Look = s.Self; return o; }
            bool looks = s.Centred && !s.PlayerDead; var ev = State == PeekyState.Caring ? Attention.Rest(dt, looks) : Attention.Tick(dt, looks, Gaze.PeekyDwell(Difficulty));
            if ((ev & AttentionEvent.FocusGained) != 0) o.Cue |= PeekyCue.Focus; if ((ev & AttentionEvent.FocusLost) != 0) o.Cue |= PeekyCue.LoseFocus;
            float dist = Qx.FlatDist(s.Self, s.Player); if (Mathf.Abs(s.Self.y - s.Player.y) > 2.2f) dist += 12f;
            Whisper(dist, ref o); if (s.CanSee) { witness = 0; Know(s.Player, s.PlayerVel); } else { witness += dt; LostFor += dt; }
            if (s.Pair && (State is PeekyState.Lurk or PeekyState.Approach or PeekyState.Chase or PeekyState.Search || State is PeekyState.Caring && s.Phase is not (PairPhase.Work or PairPhase.Held) || State is PeekyState.Perform && s.Phase != PairPhase.Work) && !Leaving) { Paired(dt, s, dist, ref o); return o; }
            if (s.PlayerDead) return o;
            switch (State)
            {
                case PeekyState.Display: if ((ev & AttentionEvent.PerformDue) != 0) Set(PeekyState.Perform); break;
                case PeekyState.Lurk: case PeekyState.Approach: Watched(dt, s, dist, ev, ref o); break;
                case PeekyState.Chase: Chase(dt, s, dist, ref o); break;
                case PeekyState.Search: Searching(dt, s, dist, ref o); break;
                case PeekyState.Inspect:
                    var ie = Inspect.Tick(dt, s.Posing, s.Recentred);
                    if ((ie & InspectEvent.JinglePhrase) != 0) o.Cue |= PeekyCue.Jingle; if ((ie & InspectEvent.Tell) != 0) o.Cue |= PeekyCue.Tell; if ((ie & InspectEvent.Done) != 0) { o.Cue |= PeekyCue.InspectDone; Set(PeekyState.Display); }
                    if ((ie & InspectEvent.Caught) != 0) { if (Kills) o.Cue |= PeekyCue.Catch; else { o.Cue |= PeekyCue.InspectDone; Set(PeekyState.Display); } }
                    break;
                case PeekyState.Led: Led(dt, s, dist, ref o); break;
                case PeekyState.Caring: Caring(dt, s, ref o); break;
                case PeekyState.Perform:
                    if (Attention.Feeding) { Set(BeforePerform); break; }
                    o.Act = Perform.Tick(dt); break;
            }
            return o;
        }

        // Every band he crosses is one quiet tell, so a careful listener always knows roughly how far he is.
        void Whisper(float dist, ref PeekyOrder o)
        {
            int b = 0; while (b < bands.Length && dist > bands[b] + (Band < 0 ? 0 : Band > b ? -.35f : .35f)) b++;
            if (Band >= 0 && b != Band) o.Cue |= b < Band ? PeekyCue.CloserBand : PeekyCue.FartherBand; Band = b;
        }

        void Watched(float dt, in PeekySenses s, float dist, AttentionEvent ev, ref PeekyOrder o)
        {
            bool lethal = State == PeekyState.Approach && Kills && !s.Grace;
            if (Leaving)
            {
                if (Attention.Feeding && !leaveFirm) Leaving = false;
                else { o.Move = PeekyMove.Walk; o.Target = o.Look = leaveTo; o.StopAt = .2f; o.Speed = 1.7f * SpeedScale; if (Qx.FlatDist(s.Self, leaveTo) < .6f || StateTime > 40f) { Leaving = false; o.Cue |= PeekyCue.Left; } return; }
            }
            if ((ev & AttentionEvent.PerformDue) != 0) { Set(PeekyState.Perform); return; }
            if ((ev & AttentionEvent.StepBack) != 0 && dist < 24f) { backLeft = BackStep; o.Cue |= PeekyCue.StepBack; }
            if (Attention.Feeding && !s.Grace)
            {
                backLeft = 0;
                if (dist > ArmsLength + .05f)
                {
                    o.Move = PeekyMove.Walk; o.Target = s.Player; o.StopAt = ArmsLength;
                    o.Speed = (State == PeekyState.Approach ? Mathf.Lerp(.9f, 2.5f, Attention.Value) : Mathf.Lerp(.6f, 1.5f, Attention.Value)) * Ease * SpeedScale; armTime = 0;
                    // Full attention and a player who bolts: he is delighted.
                    if (lethal && Attention.Value > .75f && dist < 10f && Qx.Flat(s.PlayerVel).magnitude > 3.4f) { Set(PeekyState.Chase); Know(s.Player, s.PlayerVel); o.Cue |= PeekyCue.ChaseStart; }
                }
                else
                {
                    armTime += dt; if (!armRaised && armTime > .35f) { armRaised = true; o.Cue |= PeekyCue.ArmsLength; }
                    if (lethal && armTime > .55f) o.Cue |= PeekyCue.Catch;
                }
            }
            else if (backLeft > 0)
            {
                var away = Qx.Flat(s.Self - s.Player); o.Move = PeekyMove.StepBack; o.Target = s.Self + (away.sqrMagnitude > .01f ? away.normalized : Vector3.back) * backLeft; o.Speed = 1.1f; backLeft -= 1.1f * dt; armRaised = false; armTime = 0;
            }
            else armTime = 0;
        }

        void Chase(float dt, in PeekySenses s, float dist, ref PeekyOrder o)
        {
            bool heard = s.Noise > .35f && dist < 6f + 14f * s.Noise && !s.PlayerHidden;
            if (Permanent && !s.PlayerHidden || heard) Know(s.Player, s.PlayerVel);
            if (s.Waits && s.PlayerHidden) { Wait(s, ref o); return; }
            if (Waiting) { if (rise >= RiseSeconds) o.Cue |= PeekyCue.GetsUp; rise -= dt; if (rise > 0) return; Waiting = false; }
            if (s.PlayerHidden && witness < 1.1f && caughtIn == null && dist < 9f && !s.Marked) { caughtIn = s.HideId ?? HideKinds.Pose; openTime = 0; }      // he saw you climb in
            if (caughtIn != null && s.PlayerHidden)
            {
                o.Move = PeekyMove.Run; o.Target = s.HidePos; o.StopAt = 1f; o.Speed = 2.4f * Ease * SpeedScale;
                // Even now nothing happens in the first second: he listens, the door moves, and whoever runs has a chance.
                float d = Qx.FlatDist(s.Self, s.HidePos); if (stuck && d >= 3f && openTime <= 0) { if ((noWay += dt) > 4f) { Set(PeekyState.Lurk); o.Cue |= PeekyCue.GaveUp; } return; } if (d < 1.5f || stuck && d < 3f || openTime > 0 && d < 3f) { if (openTime <= 0) o.Cue |= PeekyCue.Opens; openTime += dt; if (openTime > OpenSeconds && Lethal && !(s.Grace && !Permanent)) { Search.Remember(s.HideId); o.Cue |= PeekyCue.Catch | PeekyCue.SpotFound; } else if (openTime > 3f) { Set(PeekyState.Lurk); o.Cue |= PeekyCue.GaveUp; } }
                return;
            }
            caughtIn = null;
            if (!s.Grace || Permanent && StateTime > .8f)
            {
                if (Kills && !s.PlayerHidden && s.CanSee && dist < ChaseTuning.CatchReach) { o.Cue |= PeekyCue.Catch; return; }
                o.Move = PeekyMove.Run; o.Target = LastKnown; float gap = s.Gap > 0 ? s.Gap : dist; o.Speed = Savour.Limit(dt, Difficulty, ChaseTuning.Speed(Difficulty, gap, Attention.Feeding, SpeedScale, Ease), Qx.Flat(s.PlayerVel).magnitude, gap); o.StopAt = 0;
            }
            if (Permanent && !s.PlayerHidden) return;
            bool bored = Attention.Value <= 0 && !s.CanSee, there = Qx.FlatDist(s.Self, LastKnown) < .9f;
            if (there && LostFor > .6f || LostFor > 4.5f || bored && LostFor > 1.5f) StartSearch(ref o);
        }

        /// <summary>Both are here. Nobody: his own work. One looks: he comes, and it is a hunt like any other, only that nothing but the other one's eyes ends it at once. Both look: he stands, and does not know whom to go to.</summary>
        void Paired(float dt, in PeekySenses s, float dist, ref PeekyOrder o)
        {
            if (s.Phase == PairPhase.Work) { if (State is not (PeekyState.Lurk or PeekyState.Caring)) Set(PeekyState.Lurk); o.Look = s.Face; return; }
            if (s.Phase != PairPhase.To) { if (State is PeekyState.Search or PeekyState.Caring or PeekyState.Perform) Set(PeekyState.Lurk); o.Look = s.Face; LostFor = 0f; return; }
            if (s.PlayerDead) { o.Cue |= PeekyCue.GaveUp; return; } if (State is not (PeekyState.Chase or PeekyState.Search)) { Set(PeekyState.Chase); Know(s.Player, s.PlayerVel); if (!s.PlayerHidden) witness = 0f; o.Cue |= PeekyCue.ChaseStart; }
            if (State == PeekyState.Search) Searching(dt, s, dist, ref o); else { Chase(dt, s, dist, ref o); if (State == PeekyState.Chase && o.Move == PeekyMove.Run && caughtIn == null) o.Speed = Savour.Limit(dt, Difficulty, PairTuning.HuntSpeed(Difficulty) * Ease * SpeedScale, Qx.Flat(s.PlayerVel).magnitude, s.Gap > 0 ? s.Gap : dist); if (!Kills && State == PeekyState.Chase && o.Move == PeekyMove.Run && caughtIn == null) o.StopAt = ArmsLength; /* he may not take anybody now: then he stands before you, and does not push you through the hall */ }
            if (State is not (PeekyState.Chase or PeekyState.Search)) o.Cue |= PeekyCue.GaveUp; // he has lost him: back to his work
        }

        // Hiding is staying now, and staying is what he wants. He has all the time there is.
        void Wait(in PeekySenses s, ref PeekyOrder o)
        {
            caughtIn = null; Know(s.HidePos, Vector3.zero); o.Look = s.HidePos; if (Waiting) { rise = RiseSeconds; return; }
            float d = Qx.FlatDist(s.Self, s.HidePos); if (d < 1.75f || stuck && d < 6f) { Waiting = true; rise = RiseSeconds; o.Cue |= PeekyCue.Waits; return; } o.Move = PeekyMove.Walk; o.Target = s.HidePos; o.StopAt = 1.4f; o.Speed = 2.2f * Ease * SpeedScale;
        }

        void Searching(float dt, in PeekySenses s, float dist, ref PeekyOrder o)
        {
            if (s.Waits && s.PlayerHidden) { Set(PeekyState.Chase); Wait(s, ref o); return; }
            if (s.CanSee) { seenTime += dt; if (seenTime > .45f && !s.Grace) { Set(PeekyState.Chase); Know(s.Player, s.PlayerVel); o.Cue |= PeekyCue.ChaseStart; return; } } else seenTime = Mathf.Max(0, seenTime - dt);
            if (s.Noise > .45f && dist < 5f + 14f * s.Noise && !s.PlayerHidden) Search.Heard(s.Player);
            Search.Rule(s.PlayerHidden || s.Family == HideKinds.Cover ? s.HideId : null, s.Family, s.Habit); if (s.PlayerHidden && s.Habit != null && !s.Marked && s.HiddenFor > 1.5f && s.Noise > .45f && dist < 5f + 14f * s.Noise) Search.HeardInside(s.HideId, s.HidePos);
            bool here = s.PlayerHidden && Search.Phase == SearchPhase.Peek && Search.Current.Id == s.HideId; var c = Search.Tick(dt, here, s.HoldingBreath, Difficulty); if (c != SearchCue.None) o.Cue |= ((c & SearchCue.Listens) != 0 ? PeekyCue.Listens : 0) | ((c & SearchCue.Leans) != 0 ? PeekyCue.Leans : 0) | ((c & SearchCue.Opens) != 0 ? PeekyCue.Opens : 0) | ((c & SearchCue.Touches) != 0 ? PeekyCue.Touches : 0) | ((c & SearchCue.Tidies) != 0 ? PeekyCue.Tidies : 0);
            switch (Search.Phase)
            {
                case SearchPhase.Travel: o.Move = PeekyMove.Walk; o.Target = Search.Current.Pos; o.Look = Search.Current.Pos; o.StopAt = Search.Current.IsHide ? 1.15f : .3f; o.Speed = (Search.Kind == PeekKind.Slow ? 1.3f : 1.9f) * Ease * SpeedScale; if (Qx.FlatDist(s.Self, Search.Current.Pos) < o.StopAt + .25f) Search.Arrived(); break;
                case SearchPhase.Peek: o.Look = Search.Current.Pos; break;
                case SearchPhase.Found: if (Kills && !s.Grace) { Search.Remember(s.HideId); o.Cue |= PeekyCue.Catch | PeekyCue.SpotFound; } else { Set(PeekyState.Lurk); o.Cue |= PeekyCue.GaveUp; } break;
                case SearchPhase.GaveUp: Set(PeekyState.Lurk); o.Cue |= PeekyCue.GaveUp; break;
            }
        }
        /// <summary>There is no way to where he wants to go: he looks into a place an arm away and leaves out the others, a deed is done from where he stands.</summary>
        public void Unreachable()
        {
            if (State == PeekyState.Search) { var c = Search.Current.Pos; if (Qx.FlatDist(here, c) < 3f && Mathf.Abs(here.y - c.y) < 2f) Search.Arrived(); else Search.NoWay(); } else if (State == PeekyState.Caring) Care.Arrive(); else if (Leaving) leaveTo = here; else if (State == PeekyState.Chase) blocked = true;
        }
        Vector3 here; bool blocked, stuck; /** he saw the player climb in, and a wall is in between */ float noWay;

        void Caring(float dt, in PeekySenses s, ref PeekyOrder o)
        {
            if (Care.Stage == CareStage.Off) { o.Look = s.Self; return; }
            var at = Care.At; float d = Qx.FlatDist(s.Self, at), stand = Care.Deed.Stand; var c = Care.Tick(dt, d < stand + .3f); o.Look = d < .25f ? s.Self : at;
            if ((c & CareCue.Begins) != 0) o.Cue |= PeekyCue.CareBegins; if ((c & CareCue.Takes) != 0) o.Cue |= PeekyCue.CareTakes; if ((c & CareCue.Done) != 0) { o.Cue |= PeekyCue.CareDone; return; }
            if (Care.Stage == CareStage.Go) { o.Move = PeekyMove.Walk; o.Target = at; o.StopAt = stand; o.Speed = 1.25f * SpeedScale; }
        }
        /// <summary>After CareDone, when everybody has been told. On to the next one, or back to what he was.</summary>
        public void CareOver() { if (State == PeekyState.Caring && !Care.GoOn()) Set(BeforeCare); }

        void Led(float dt, in PeekySenses s, float dist, ref PeekyOrder o)
        {
            if (Hand.Out)
            {
                var h = Hand.Tick(dt, Attention.Feeding, HasLead); if ((h & HandCue.Taken) != 0) o.Cue |= PeekyCue.HandTaken; if ((h & HandCue.LetGo) != 0) o.Cue |= PeekyCue.LetGo; o.Look = s.Self; if (!Hand.Held || !HasLead) return;
                // Danny leads, walking backwards. His step comes half a beat late.
                lag = dist > 1.2f ? lag + dt : dist < 1f ? 0 : lag; if (lag > .4f) { o.Move = PeekyMove.Follow; o.Target = s.Player; o.StopAt = .95f; o.Speed = Mathf.Clamp(dist * 1.3f, .4f, 1.9f); } o.Look = s.Player;
                if (!ledOff && Qx.FlatDist(s.Self, LeadTarget) < 1.7f) { ledOff = true; o.Cue |= PeekyCue.LedArrived; } return;
            }
            if (ledOff) return;
            if (Attention.Feeding) { ledOff = true; o.Cue |= PeekyCue.LetGo; Set(PeekyState.Display); return; }     // looking breaks it, once and for good
            o.Move = PeekyMove.Follow; o.Target = s.Player; o.StopAt = .95f; o.Speed = Mathf.Clamp(dist * 1.6f, .5f, 2.4f); o.Look = LeadTarget;
            if (Qx.FlatDist(s.Self, LeadTarget) < 1.7f && StateTime > 1.5f) { ledOff = true; o.Cue |= PeekyCue.LedArrived; }
        }
    }
}
