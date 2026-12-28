// Work for two that nobody can lock the other one out of (16, 1.7.3). No engine objects: beats feed it, the host decides with it, the guest shows what the host says.
using System;
using UnityEngine;
namespace OneWatching
{
    /// <summary>Places: each has a half of his own, in two places. Carry: one thing between the two of them.</summary>
    public enum JobKind : byte { Places, Carry }
    /// <summary>The rules that make a lock-out impossible. Each can be taken away, so that a test can show what happens without it. The game never does.</summary>
    [Flags] public enum JobGuard { /** once help was refused, only the eyes of whoever works stop the figure */ Eyes = 1, /** a carried thing moves at 40 % at least */ Pace = 2, /** the thing goes back wherever it is held */ Anywhere = 4, /** putting it down does not start the clock anew */ Sum = 8, /** whoever let it lapse waits until he has worked himself */ Once = 16, /** the figure's work does not count as his */ Own = 32, /** alone it only rolls toward the goal */ Roll = 64, All = 127 }
    [Flags] public enum JobCue { None = 0, Step = 1, Done = 2, /** the figure comes: patience is over, or nobody else is here */ Helper = 4, HelperGone = 8, /** the thing stands at its place again */ ThingBack = 16, Undone = 32 }

    /// <summary>The machine that does not decide: what has happened to the job, read off the numbers the other one has sent. It gives the same cues, a moment later.</summary>
    public sealed class JobWatch
    {
        PairJob of; int step, banned; bool helper, done;
        /// <summary>Ask right after new numbers have come in, before anything is guessed ahead.</summary>
        public JobCue Look(PairJob j)
        {
            var cue = JobCue.None; if (of == j) { if (j.Step > step) cue |= JobCue.Step; else if (j.Step < step) cue |= JobCue.Undone; if (j.Helper && !helper) cue |= JobCue.Helper; if (!j.Helper && helper) cue |= JobCue.HelperGone; if (j.Banned >= 0 && j.Banned != banned) cue |= JobCue.ThingBack; if (j.Finished && !done) cue |= JobCue.Done; }
            else if (j.Finished) cue = JobCue.Done; of = j; step = j.Step; banned = j.Banned; helper = j.Helper; done = j.Finished; return cue;
        }
    }

    /// <summary>What one player does for the job in this frame. The beat fills it in, from bodies and buttons the host has checked.</summary>
    public struct JobHand
    {
        /** he plays: connected, not caught, not away */ public bool Here; /** he does his half now */ public bool At; /** his eyes are on the figure that helps */ public bool SeesHelper; /** he has the thing of this job in his hands, wherever he is */ public bool Holds;
        /** carrying: how far his walking wish points along the way, -1 to 1 */ public float Wish;
        public static JobHand Working => new() { Here = true, At = true, Wish = 1f }; public static JobHand Idle => new() { Here = true };
    }

    /// <summary>One piece of work for two: steps, two halves, the figure that steps in, and the key thing that belongs to nobody. Players are counted 0 = Danny, 1 = Zoe.</summary>
    public sealed class PairJob
    {
        /** one half is done and the other stays empty for so long; every refusal in this night makes the next one shorter */ public static readonly float[] Patience = { 90f, 50f, 20f };
        public const float /** a real step of help gives back */ GivesBack = 10f, /** the figure, or one alone */ HalfPace = .5f, /** the least a carried thing makes */ LeastPace = .4f, /** a key thing without work */ Lapse = 90f, /** so long, all in all, the clock of the thing waits because he is near */ FearLimit = 90f; public const int UndoneByCatch = 2;
        public readonly string Id; public readonly int Steps; /** both of them together need so long for one step */ public readonly float StepSeconds; public readonly JobKind Kind; public readonly bool HasThing; public JobGuard Guards = JobGuard.All;
        public float Work { get; private set; } /** full steps done */ public int Step => Mathf.Min(Steps, Mathf.FloorToInt(Work + .0005f)); /** the most that was ever done: goals and captions do not repeat themselves below it */ public int Best { get; private set; } public bool Finished => Work >= Steps - .0005f; public float Part => Steps > 0 ? Mathf.Clamp01(Work / Steps) : 1f;
        public bool Helper { get; private set; } /** how long one half has been waiting for the other */ public float Waited { get; private set; } /** of the whole night, kept in CoopState */ public int Refusals { get; private set; }
        /** who has the thing: 0, 1 or -1 */ public int Holder { get; private set; } = -1; /** may not take it until he has done a step of work himself, or -1 */ public int Banned { get; private set; } = -1; public float ThingIdle { get; private set; } public int CatchUndos { get; private set; }
        float fear; bool refused; readonly float[] own = new float[2]; int last = -1;

        public PairJob(string id, int steps, float stepSeconds, JobKind kind = JobKind.Places, bool thing = false, int refusals = 0) { if (steps < 1 || steps > 60) throw new ArgumentOutOfRangeException(nameof(steps)); Id = id; Steps = steps; StepSeconds = Mathf.Max(.1f, stepSeconds); Kind = kind; HasThing = thing || kind == JobKind.Carry; Refusals = Mathf.Max(0, refusals); }

        /// <summary>May he pick the thing up?</summary>
        public bool MayTake(int who) => Holder < 0 && !Finished && ((Guards & JobGuard.Once) == 0 || Banned != who);
        /// <summary>True when he has it now. A carried thing has no holder: both hands are on it.</summary>
        public bool Take(int who) { if (!MayTake(who)) return false; Holder = last = who; return true; }
        /// <summary>He puts it down, on purpose or because he was caught. The clock goes on where it was.</summary>
        public void PutDown(int who) { if (Holder != who) return; Holder = -1; if ((Guards & JobGuard.Sum) == 0) ThingIdle = 0f; }

        /// <param name="heIsNear">he is close to the thing: fear is not refusal. It stops the clock, but not for ever, or somebody could keep him there.</param>
        public JobCue Tick(float dt, in JobHand a, in JobHand b, bool heIsNear = false)
        {
            if (Finished || dt <= 0f) return JobCue.None; var cue = JobCue.None; int before = Step; bool alone = a.Here != b.Here; int one = a.At && a.Here ? 0 : 1; bool atA = a.Here && a.At, atB = b.Here && b.At, both = atA && atB, any = atA || atB;
            if (HasThing && Kind == JobKind.Places) cue |= Thing(dt, a, b, heIsNear, any); bool blocked = HasThing && Kind == JobKind.Places && ThingAway(a, b);
            float rate = 0f; bool byBoth = false;
            if (blocked || !a.Here && !b.Here) { }
            else if (both) { rate = Kind == JobKind.Carry ? Mathf.Max((Guards & JobGuard.Pace) != 0 ? LeastPace : 0f, Mathf.Min(a.Wish, b.Wish)) : 1f; byBoth = Kind == JobKind.Places || Mathf.Min(a.Wish, b.Wish) > 0f; }
            else if (any && Kind == JobKind.Carry) rate = (one == 0 ? a : b).Wish is var w && w < 0f && (Guards & JobGuard.Roll) == 0 ? -HalfPace : HalfPace; // one alone tilts it and rolls it on its edge
            else if (any) { if (alone && !Helper) { Helper = true; cue |= JobCue.Helper; } if (Helper && !Watched(a, b, one)) rate = HalfPace; }
            if (byBoth) { Waited = Mathf.Max(0f, Waited - GivesBack * dt / StepSeconds); if (Helper) { Helper = refused = false; cue |= JobCue.HelperGone; } }
            else if (any && !alone && !Helper && !blocked && Kind == JobKind.Places && (Waited += dt) >= Patience[Mathf.Min(Refusals, Patience.Length - 1)]) { Helper = refused = true; Waited = 0f; Refusals++; cue |= JobCue.Helper; }
            else if (!alone && Helper && !refused) { Helper = false; cue |= JobCue.HelperGone; } // the friend is back: the figure was only standing in for him
            if (rate != 0f) { float was = Work; Work = Mathf.Clamp(Work + rate * dt / StepSeconds, 0f, Steps); Worked(Work - was, atA && (rate > 0f), atB && (rate > 0f), any); if (Finished) Work = Steps; }
            if (Step > before) cue |= JobCue.Step; if (Step > Best) Best = Step; if (Finished) { cue |= JobCue.Done; if (Helper) { Helper = false; cue |= JobCue.HelperGone; } Holder = -1; } return cue;
        }
        // Before a refusal anybody's eyes stop the figure; after it only those of the one who works. Whoever will not help cannot stare the help to a standstill either.
        bool Watched(in JobHand a, in JobHand b, int one) { bool mine = one == 0 ? a.SeesHelper : b.SeesHelper, other = one == 0 ? b.Here && b.SeesHelper : a.Here && a.SeesHelper; return mine || other && (!refused || (Guards & JobGuard.Eyes) == 0); }
        bool ThingAway(in JobHand a, in JobHand b) => Holder >= 0 && !(Holder == 0 ? a.Here && a.At : b.Here && b.At);
        void Worked(float done, bool byA, bool byB, bool any)
        {
            if (done <= 0f) return; ThingIdle = fear = 0f; bool his = (Guards & JobGuard.Own) != 0; for (int i = 0; i < 2; i++) if (his ? i == 0 ? byA : byB : any) { own[i] += done; if (Banned == i && own[i] >= .999f) Banned = -1; }
        }
        // The crank, the pin, the straps belong to nobody.
        JobCue Thing(float dt, in JobHand a, in JobHand b, bool near, bool any)
        {
            if (Holder >= 0 && !(Holder == 0 ? a : b).Here) { last = Holder; Holder = -1; } if (Holder < 0 && ThingIdle <= 0f) return JobCue.None; if (Holder >= 0 && (Holder == 0 ? a : b).At) return JobCue.None;
            if ((Guards & JobGuard.Anywhere) == 0 && Holder >= 0 && (Holder == 0 ? a : b).Holds) return JobCue.None; // without this rule it is enough to hold on to it
            if (near && fear < FearLimit) { fear += dt; return JobCue.None; } ThingIdle += dt; if (ThingIdle < Lapse) return JobCue.None;
            Banned = Holder >= 0 ? Holder : last; Holder = -1; ThingIdle = fear = 0f; if (Banned >= 0) own[Banned] = 0f; return JobCue.ThingBack;
        }
        /// <summary>A catch puts one step of work back, at most twice in a beat. He himself does it at most once in the night, and only when nobody is at it: that is counted in CoopState.</summary>
        public bool UndoByCatch() { if (Finished || CatchUndos >= UndoneByCatch || Work <= 0f) return false; CatchUndos++; Back(); return true; }
        public bool UndoByHim(CoopState night, bool somebodyIsAtIt) { if (Finished || Work <= 0f || somebodyIsAtIt || night == null || night.UndoUsed) return false; night.UndoUsed = true; Back(); return true; }
        void Back() => Work = Mathf.Max(0f, Work - 1f);
        /// <summary>The place in the building the work stands at, for Setup: legs of the way that are behind them.</summary>
        public void Set(float work) { Work = Mathf.Clamp(work, 0f, Steps); Best = Mathf.Max(Best, Step); }

        // ---- what is sent and saved: 17 bytes
        public const int Bytes = 17; static byte Q(float v, float max) => (byte)Mathf.RoundToInt(Mathf.Clamp01(v / max) * 250f); static float U(byte b, float max) => b / 250f * max;
        /// <param name="clocks">false: without everything that runs on by itself, so that two machines can be compared</param>
        public void Write(StateWriter w, bool clocks = true)
        {
            w.U16(StateBytes.Hash16(Id)); w.U16((ushort)Mathf.RoundToInt((clocks ? Work : Step) * 1000f)); w.U8((byte)Best); w.U8((byte)((Helper ? 1 : 0) | (refused ? 2 : 0) | (Holder + 1) << 2 | (Banned + 1) << 4 | (last + 1) << 6)); w.U8((byte)Mathf.Min(255, Refusals)); w.U8((byte)CatchUndos);
            w.U16(clocks ? (ushort)Mathf.RoundToInt(Mathf.Clamp(Waited, 0, 120) * 100f) : (ushort)0); w.U16(clocks ? (ushort)Mathf.RoundToInt(Mathf.Clamp(ThingIdle, 0, 120) * 100f) : (ushort)0); w.U16(clocks ? (ushort)Mathf.RoundToInt(Mathf.Clamp(fear, 0, 120) * 100f) : (ushort)0); w.U8(clocks ? Q(Mathf.Min(1f, own[0]), 1f) : (byte)0); w.U8(clocks ? Q(Mathf.Min(1f, own[1]), 1f) : (byte)0); w.U8((byte)Steps);
        }
        /// <summary>False when it belongs to another job, or is nonsense: then the job begins as the beat has built it.</summary>
        public bool Read(StateReader r)
        {
            ushort id = r.U16(); float work = r.U16() / 1000f; int best = r.U8(), bits = r.U8(), ref_ = r.U8(), undos = r.U8(); float wait = r.U16() / 100f, idle = r.U16() / 100f, f = r.U16() / 100f, o0 = U(r.U8(), 1f), o1 = U(r.U8(), 1f); int steps = r.U8();
            if (r.Bad || id != StateBytes.Hash16(Id) || steps != Steps || work > Steps || best > Steps || undos > UndoneByCatch || (bits >> 2 & 3) == 3 || (bits >> 4 & 3) == 3 || bits >> 6 == 3) return false;
            Work = work; Best = best; Helper = (bits & 1) != 0; refused = (bits & 2) != 0; Holder = (bits >> 2 & 3) - 1; Banned = (bits >> 4 & 3) - 1; last = (bits >> 6) - 1; Refusals = ref_; CatchUndos = undos; Waited = wait; ThingIdle = idle; fear = f; own[0] = o0; own[1] = o1; return true;
        }
    }
}
