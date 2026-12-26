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
    }
    public enum PeekyMove { Hold, Walk, StepBack, Run, Follow }
    [Flags] public enum PeekyCue
    {
        None = 0, Focus = 1, LoseFocus = 2, StepBack = 4, ArmsLength = 8, Catch = 16, Tell = 32, InspectDone = 64, LetGo = 128, LedArrived = 256,
        SearchStart = 512, SpotFound = 1024, GaveUp = 2048, ChaseStart = 4096, Jingle = 8192, CloserBand = 16384, FartherBand = 32768
    }
    public struct PeekyOrder { public PeekyMove Move; public Vector3 Target, Look; public float Speed, StopAt; public PeekyCue Cue; public PerformAct Act; }

    /// <summary>All decisions of Peeky. No engine objects: the actor feeds senses and carries out orders.</summary>
    public sealed class PeekyBrain
    {
        public const float ArmsLength = 1.25f, BackStep = .75f;
        static readonly float[] bands = { 3f, 5f, 8f, 12f, 18f, 26f };
        public readonly Attention Attention = new(); public readonly SearchPlanner Search = new(); public readonly InspectLogic Inspect = new(); public readonly PerformScript Perform = new(); public readonly DoorRule Doors = new(); public readonly Savour Savour = new();
        public PeekyState State { get; private set; } = PeekyState.Dormant; public PeekyState BeforePerform { get; private set; } = PeekyState.Lurk;
        public Difficulty Difficulty = Difficulty.Creator; public bool Permanent, Lethal = true; public float Ease = 1f, SpeedScale = 1f; public Vector3 LeadTarget; public int Band { get; private set; } = -1;
        public IReadOnlyList<SearchSpot> Spots; public Vector3 LastKnown { get; private set; } public float LostFor { get; private set; } public float StateTime { get; private set; }
        Rng rng = new(8); Vector3 lastDir; float witness = 99f, armTime, seenTime, backLeft; bool armRaised, ledOff; string caughtIn;

        public void Seed(int s) => rng = new Rng(s);
        public void Reset(PeekyState s) { Attention.Reset(); Band = -1; Doors.Reset(); Savour.Reset(); Set(s); }
        public void Set(PeekyState s)
        {
            if (s == PeekyState.Perform && State != PeekyState.Perform) BeforePerform = State is PeekyState.Approach or PeekyState.Lurk or PeekyState.Display ? State : PeekyState.Lurk;
            if (State == PeekyState.Perform && s != PeekyState.Perform) Perform.Stop();
            if (s != PeekyState.Search) Search.Stop(); if (s != PeekyState.Inspect) Inspect.End();
            State = s; StateTime = 0; armTime = 0; armRaised = false; seenTime = 0; LostFor = 0; backLeft = 0; ledOff = false; caughtIn = null;
            if (s == PeekyState.Inspect) Inspect.Begin(Difficulty); if (s == PeekyState.Perform) Perform.Begin((int)rng.Next());
        }
        public void Know(Vector3 p, Vector3 dir) { LastKnown = p; lastDir = dir; LostFor = 0; }
        void StartSearch(ref PeekyOrder o) { var l = LastKnown; var d = lastDir; Set(PeekyState.Search); Search.Begin(Spots, l, d, Difficulty, ref rng); o.Cue |= PeekyCue.SearchStart; }

        public PeekyOrder Tick(float dt, in PeekySenses s)
        {
            var o = new PeekyOrder { Move = PeekyMove.Hold, Target = s.Self, Look = s.Player }; StateTime += dt;
            if (State is PeekyState.Dormant or PeekyState.Sleep or PeekyState.HoldsDown or PeekyState.Occupies) { o.Look = s.Self; return o; }
            var ev = Attention.Tick(dt, s.Centred && !s.PlayerDead, Gaze.PeekyDwell(Difficulty));
            if ((ev & AttentionEvent.FocusGained) != 0) o.Cue |= PeekyCue.Focus; if ((ev & AttentionEvent.FocusLost) != 0) o.Cue |= PeekyCue.LoseFocus;
            float dist = Qx.FlatDist(s.Self, s.Player); if (Mathf.Abs(s.Self.y - s.Player.y) > 2.2f) dist += 12f;
            Whisper(dist, ref o); if (s.CanSee) { witness = 0; Know(s.Player, s.PlayerVel); } else { witness += dt; LostFor += dt; }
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
                    if ((ie & InspectEvent.Caught) != 0) { if (Lethal) o.Cue |= PeekyCue.Catch; else { o.Cue |= PeekyCue.InspectDone; Set(PeekyState.Display); } }
                    break;
                case PeekyState.Led: Led(s, dist, ref o); break;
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
            bool lethal = State == PeekyState.Approach && Lethal && !s.Grace;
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
            if (s.PlayerHidden && witness < 1.1f && caughtIn == null && dist < 9f) caughtIn = s.HideId;      // he saw you climb in
            if (caughtIn != null && s.PlayerHidden)
            {
                o.Move = PeekyMove.Run; o.Target = s.HidePos; o.StopAt = 1f; o.Speed = 2.4f * Ease * SpeedScale;
                if (Lethal && Qx.FlatDist(s.Self, s.HidePos) < 1.5f) { Search.Remember(s.HideId); o.Cue |= PeekyCue.Catch | PeekyCue.SpotFound; }
                return;
            }
            caughtIn = null;
            if (!s.Grace || Permanent && StateTime > .8f)
            {
                if (Lethal && !s.PlayerHidden && s.CanSee && dist < ChaseTuning.CatchReach) { o.Cue |= PeekyCue.Catch; return; }
                o.Move = PeekyMove.Run; o.Target = LastKnown; float gap = s.Gap > 0 ? s.Gap : dist; o.Speed = Savour.Limit(dt, Difficulty, ChaseTuning.Speed(Difficulty, gap, Attention.Feeding, SpeedScale, Ease), Qx.Flat(s.PlayerVel).magnitude, gap); o.StopAt = 0;
            }
            if (Permanent && !s.PlayerHidden) return;
            bool bored = Attention.Value <= 0 && !s.CanSee, there = Qx.FlatDist(s.Self, LastKnown) < .9f;
            if (there && LostFor > .6f || LostFor > 4.5f || bored && LostFor > 1.5f) StartSearch(ref o);
        }

        void Searching(float dt, in PeekySenses s, float dist, ref PeekyOrder o)
        {
            if (s.CanSee) { seenTime += dt; if (seenTime > .45f && !s.Grace) { Set(PeekyState.Chase); Know(s.Player, s.PlayerVel); o.Cue |= PeekyCue.ChaseStart; return; } } else seenTime = Mathf.Max(0, seenTime - dt);
            if (s.Noise > .45f && dist < 5f + 14f * s.Noise && !s.PlayerHidden) Search.Heard(s.Player);
            bool here = s.PlayerHidden && Search.Phase == SearchPhase.Peek && Search.Current.Id == s.HideId; Search.Tick(dt, here, s.HoldingBreath, Difficulty);
            switch (Search.Phase)
            {
                case SearchPhase.Travel: o.Move = PeekyMove.Walk; o.Target = Search.Current.Pos; o.Look = Search.Current.Pos; o.StopAt = Search.Current.IsHide ? 1.15f : .3f; o.Speed = 1.9f * Ease * SpeedScale; if (Qx.FlatDist(s.Self, Search.Current.Pos) < o.StopAt + .25f) Search.Arrived(); break;
                case SearchPhase.Peek: o.Look = Search.Current.Pos; break;
                case SearchPhase.Found: if (Lethal && !s.Grace) { Search.Remember(s.HideId); o.Cue |= PeekyCue.Catch | PeekyCue.SpotFound; } else { Set(PeekyState.Lurk); o.Cue |= PeekyCue.GaveUp; } break;
                case SearchPhase.GaveUp: Set(PeekyState.Lurk); o.Cue |= PeekyCue.GaveUp; break;
            }
        }
        /// <summary>The path to the current spot is blocked: treat it as looked at.</summary>
        public void Unreachable() { if (State == PeekyState.Search) Search.Arrived(); }

        void Led(in PeekySenses s, float dist, ref PeekyOrder o)
        {
            if (ledOff) return;
            if (Attention.Feeding) { ledOff = true; o.Cue |= PeekyCue.LetGo; Set(PeekyState.Display); return; }     // looking breaks it, once and for good
            o.Move = PeekyMove.Follow; o.Target = s.Player; o.StopAt = .95f; o.Speed = Mathf.Clamp(dist * 1.6f, .5f, 2.4f); o.Look = LeadTarget;
            if (Qx.FlatDist(s.Self, LeadTarget) < 1.7f && StateTime > 1.5f) { ledOff = true; o.Cue |= PeekyCue.LedArrived; }
        }
    }
}
