// He and two pairs of eyes (16, 1.2.1). Plain rules: the host ticks them, what is looked at is told by each player's own machine.
using System;
using UnityEngine;
namespace OneWatching.Coop
{
    /// <summary>Is he looking at him? Centred for the dwell time without a gap longer than a quarter of a second; and he stops only when he has not been centred for a quarter of a second and the way of the message. Nobody is ever told by another computer that he did not look.</summary>
    public struct PairLook
    {
        public const float Gap = .25f; float on, off; public bool Looks { get; private set; }
        public bool Tick(float dt, bool centred, float dwell, float rtt) { if (centred) { on += dt; off = 0f; if (on >= dwell - 1e-4f) Looks = true; } else { off += dt; if (Looks) { if (off > Gap + Mathf.Clamp(rtt, 0f, .5f)) { Looks = false; on = 0f; } } else if (off > Gap) on = 0f; } return Looks; }
        public void Clear() { on = off = 0f; Looks = false; }
    }

    /// <summary>0 = Danny, 1 = Zoe.</summary>
    public sealed class PairGaze
    {
        public const float Reach = 1.15f, /** so long the machine of whoever he comes for has shown him coming */ Shown = 1f, HeadEvery = 1.2f, Arm1 = 3f, Arm2 = 6f, /** when he is tired of being handed on */ Slow = 3f, StillMetres = 2f; public const int StillSeconds = 10;
        /** how long his head needs before he goes to the one who still looks */ public static float TurnTime(Difficulty d) => d == Difficulty.Lost ? .4f : .8f; public static int TakeOvers(Difficulty d) => d switch { Difficulty.Viewer => 8, Difficulty.Creator => 5, _ => 3 };
        public Difficulty Difficulty = Difficulty.Creator; public PairPhase Phase { get; private set; } = PairPhase.Work; /** whom he goes to, or -1 */ public int Target { get; private set; } = -1; /** at whom his face points, or -1: at his hands */ public int HeadAt { get; private set; } = -1; /** arms he has raised in Between: 0, 1, 2. For each a figure begins to step */ public int Arms { get; private set; } public int Taken { get; private set; } public float PhaseTime { get; private set; }
        PairLook a, b; float slow; int first; int lastCaught = -1, row; public bool Looks(int who) => who == 0 ? a.Looks : b.Looks;

        /// <summary>What he does with these two pairs of eyes. rtt: seconds to that player's machine and back, 0 for the one that runs this.</summary>
        public PairPhase Tick(float dt, bool seesA, bool seesB, float rttA, float rttB)
        {
            float dwell = Gaze.PeekyDwell(Difficulty); bool la = a.Tick(dt, seesA, dwell, rttA), lb = b.Tick(dt, seesB, dwell, rttB); if (Phase == PairPhase.Held) { Heads(dt, la, lb); return Phase; } PhaseTime += dt; int one = la == lb ? -1 : la ? 0 : 1;
            switch (Phase)
            {
                case PairPhase.Work: if (la && lb) Go(PairPhase.Between); else if (one >= 0) To(one); break;
                case PairPhase.To:
                    if (la && lb) { Go(PairPhase.Between); break; } if (one < 0 || one == Target) { slow = 0f; break; }
                    if (Taken >= TakeOvers(Difficulty) && (slow += dt) < Slow) break; Taken++; To(one); break; // he is handed on
                case PairPhase.Between: if (la && lb) { Arms = PhaseTime >= Arm2 ? 2 : PhaseTime >= Arm1 ? 1 : 0; Heads(dt, true, true); } else if (one < 0) Go(PairPhase.Work); else Turn(one); break;
                case PairPhase.Turning: if (la && lb) Go(PairPhase.Between); else if (one < 0) Go(PairPhase.Work); else if (one != HeadAt) Turn(one); else if (PhaseTime >= TurnTime(Difficulty)) To(one); break;
            }
            return Phase;
        }
        void Go(PairPhase p) { if (p == PairPhase.Between) first = Target >= 0 ? Target : HeadAt >= 0 ? HeadAt : 0; Phase = p; PhaseTime = 0f; slow = 0f; Arms = 0; Target = -1; HeadAt = p == PairPhase.Between ? first : -1; } void To(int i) { Go(PairPhase.To); Target = HeadAt = i; } void Turn(int i) { Go(PairPhase.Turning); HeadAt = i; }
        void Heads(float dt, bool la, bool lb) { if (Phase == PairPhase.Held) PhaseTime += dt; if (la && lb) HeadAt = (Mathf.FloorToInt(PhaseTime / HeadEvery) + first) % 2; else HeadAt = la ? 0 : lb ? 1 : HeadAt; }
        /// <summary>The hands under the shutter (co3.06): he holds, and only his head decides. Off: back to what he was doing.</summary>
        public void Hold(bool on) { if (on == (Phase == PairPhase.Held)) return; Go(on ? PairPhase.Held : PairPhase.Work); }
        /// <summary>By the rules of the hunt he has lost him, or somebody is not to be touched now: back to work.</summary>
        public void Lose() { if (Phase is PairPhase.To or PairPhase.Turning) Go(PairPhase.Work); }
        /// <summary>That one is not there: no eyes, and nothing to go to.</summary>
        public void Absent(int who) { if (who == 0) a.Clear(); else b.Clear(); if (Target == who || Phase == PairPhase.Turning && HeadAt == who) Go(PairPhase.Work); }
        /// <summary>He has heard somebody in the open while he worked: as if that one had looked.</summary>
        public void Heard(int who) { if (Phase == PairPhase.Work) To(who); }
        /// <param name="shown">so long the machine of that player has been showing him coming</param>
        public bool MayGrab(int who, float distance, float shown) => Phase == PairPhase.To && Target == who && distance <= Reach && shown >= Shown;
        /// <summary>He was caught. Twice in a row is enough: the third time it is the other one, as long as there is another one.</summary>
        public void Caught(int who) { row = lastCaught == who ? row + 1 : 1; lastCaught = who; Go(PairPhase.Work); a.Clear(); b.Clear(); } public bool Spares(int who, bool otherFree) => otherFree && lastCaught == who && row >= 2; public void Restore(int who, int inARow) { lastCaught = who; row = inARow; }
        public void Reset() { Go(PairPhase.Work); a.Clear(); b.Clear(); Taken = 0; }
        /// <summary>Of two noises he goes to the one who has hardly moved: he prefers whoever waits. -1 when neither is loud enough.</summary>
        public static int Prefer(float noiseA, float noiseB, float movedA, float movedB, float least = .35f) { bool x = noiseA >= least, y = noiseB >= least; if (x != y) return x ? 0 : 1; if (!x) return -1; bool wa = movedA < StillMetres, wb = movedB < StillMetres; return wa != wb ? wa ? 0 : 1 : noiseA >= noiseB ? 0 : 1; }
    }

    /// <summary>Metres somebody has gone in the last ten seconds.</summary>
    public sealed class Wander
    {
        readonly float[] m = new float[PairGaze.StillSeconds]; int at; float t; Vector3? last; public float Metres { get; private set; }
        public void Tick(float dt, Vector3 pos) { if (last is { } l) { float d = new Vector2(pos.x - l.x, pos.z - l.z).magnitude; if (d < 3f) { m[at] += d; Metres += d; } } last = pos; if ((t += dt) < 1f) return; t = 0f; at = (at + 1) % m.Length; Metres = Mathf.Max(0f, Metres - m[at]); m[at] = 0f; }
        /** a new place: what was before does not count */ public void Clear() { Array.Clear(m, 0, m.Length); Metres = 0f; last = null; t = 0f; }
    }
}
