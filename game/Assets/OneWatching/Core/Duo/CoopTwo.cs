// The second stretch of the night for two in plain rules (16, co2.01 to co2.08): buttons that light the other corridor, the way of the drum, the hoist, the end of the relay. No engine objects: beats feed them, the host decides with them.
using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
namespace OneWatching
{
    /// <summary>What the guest has done, told on the board of the net (ICoop.Post). The board keeps only the last word, so every word carries the last few before it, and a number: nothing is heard twice and nothing is lost.</summary>
    public sealed class ActLog
    {
        public const int Keeps = 8; readonly string nonce; readonly List<string> last = new(); int n; /** nonce: another one after every start of the program, or its first words would be taken for old ones */ public ActLog(string nonce) { this.nonce = nonce; }
        /** act: letters, digits, "_", ":", "-", "." */ public string Add(string act) { last.Add(++n + "=" + act); if (last.Count > Keeps) last.RemoveAt(0); return nonce + ";" + string.Join(";", last); }
        /// <summary>What has been added since it was last asked. heard is kept by whoever asks, null at first.</summary>
        public static List<string> Fresh(string post, ref string heard)
        {
            var r = new List<string>(); if (string.IsNullOrEmpty(post)) return r; var p = post.Split(';'); int from = 0; if (heard != null) { int k = heard.LastIndexOf('#'); if (k > 0 && heard.Substring(0, k) == p[0]) int.TryParse(heard.Substring(k + 1), NumberStyles.Integer, CultureInfo.InvariantCulture, out from); }
            int top = from; for (int i = 1; i < p.Length; i++) { int e = p[i].IndexOf('='); if (e < 1 || !int.TryParse(p[i].Substring(0, e), NumberStyles.Integer, CultureInfo.InvariantCulture, out int k) || k <= from) continue; r.Add(p[i].Substring(e + 1)); top = Mathf.Max(top, k); } heard = p[0] + "#" + top; return r;
        }
    }

    /// <summary>ONE FOR THE OTHER. 0 = the upper corridor, 1 = the one on the ground. The button of the one lights the lamps of the other.</summary>
    public sealed class CrossLight
    {
        public const float Seconds = 40f; readonly float[] left = new float[2]; public bool Lit(int corridor) => left[corridor] > 0f; public int Left(int corridor) => Mathf.CeilToInt(left[corridor]); public void Set(int corridor, float seconds) => left[corridor] = Mathf.Clamp(seconds, 0f, Seconds);
        public void Press(int button) => left[1 - button] = Seconds; public void Tick(float dt) { for (int i = 0; i < 2; i++) left[i] = Mathf.Max(0f, left[i] - dt); }
        /// <summary>The third hand: forty seconds, off, and on again, though both of them stand here with their hands full.</summary>
        public const float Pause = 2.5f, Again = Seconds + Pause; public static bool ThirdHand(float t) => t >= 0f && t < Seconds || t >= Again && t < Again + Seconds;
    }

    /// <summary>Somebody waits for the other half and it does not come. Every refusal of the night makes the next wait shorter; whoever is alone does not wait at all.</summary>
    public sealed class OnePatience
    {
        public float Waited { get; private set; } /** help has come */ public bool Over { get; private set; }
        /// <summary>True once, when the waiting ends.</summary>
        public bool Tick(float dt, bool waits, bool alone, int refusals) { if (Over || !waits) return false; Waited += dt; if (Waited < (alone ? 3f : PairJob.Patience[Mathf.Clamp(refusals, 0, PairJob.Patience.Length - 1)])) return false; return Over = true; }
        public void Clear() { Waited = 0f; Over = false; }
    }

    /// <summary>The way of a heavy thing, in legs. Work is counted in even bits of time, so that it can go faster where it has become lighter and the job still knows nothing but numbers.</summary>
    public sealed class DrumWay
    {
        public const float Light = 1.6f, Bend = 32f; readonly Vector3[] at; readonly float[] sum; readonly float lightFrom; readonly float[] legs; public float Length => sum[sum.Length - 1]; public float Seconds => Time(Length); public int Steps => Mathf.Clamp(Mathf.CeilToInt(Seconds), 1, 60); public float StepSeconds => Seconds / Steps; public float LightFrom => lightFrom;
        /// <param name="lightFrom">metres from which a third pair of hands helps</param><param name="legs">metres at which a leg begins, besides 0: so far work can be put back</param>
        public DrumWay(Vector3[] way, float lightFrom = float.MaxValue, params float[] legs) { at = way; sum = new float[way.Length]; for (int i = 1; i < way.Length; i++) sum[i] = sum[i - 1] + Flat(way[i - 1], way[i]); this.lightFrom = lightFrom; this.legs = legs; }
        static float Flat(Vector3 a, Vector3 b) { a.y = b.y; return (a - b).magnitude; }
        float Time(float d) => Mathf.Min(d, lightFrom) / PairCarry.Pace + Mathf.Max(0f, d - lightFrom) / Light;
        public float Metres(float work) { float t = Mathf.Clamp(work, 0f, Steps) * StepSeconds, slow = Mathf.Min(Length, lightFrom) / PairCarry.Pace; return Mathf.Min(Length, t <= slow ? t * PairCarry.Pace : lightFrom + (t - slow) * Light); } public float Work(float metres) => Time(Mathf.Clamp(metres, 0f, Length)) / StepSeconds;
        public (Vector3 pos, Vector3 way) At(float work) { float d = Metres(work); int i = 1; while (i < at.Length - 1 && sum[i] < d) i++; float len = sum[i] - sum[i - 1]; var dir = at[i] - at[i - 1]; dir.y = 0f; return (Vector3.Lerp(at[i - 1], at[i], len > 0f ? (d - sum[i - 1]) / len : 1f), dir.normalized); }
        /// <summary>One leg back: to where it began, or, when it has hardly begun, to where the one before it did.</summary>
        public float LegBack(float work) { float d = Metres(work) - 1f, to = 0f; foreach (float l in legs) if (l < d) to = Mathf.Max(to, l); return Work(to); }
        /// <summary>Where the way turns: metres, and to which side for whoever walks forward.</summary>
        public List<(float metres, bool right)> Corners() { var r = new List<(float, bool)>(); for (int i = 1; i < at.Length - 1; i++) { Vector3 a = at[i] - at[i - 1], b = at[i + 1] - at[i]; a.y = b.y = 0f; if (Vector3.Angle(a, b) >= Bend) r.Add((sum[i], a.z * b.x - a.x * b.z > 0f)); } return r; }
    }

    [Flags] public enum HoistCue { None = 0, /** turn fifteen: a knock, and it is much heavier */ Boards = 1, /** he has hung there for six seconds and looks up */ LooksUp = 2, /** he takes the rope */ Climbs = 4, /** he is upstairs, with whoever holds the brake */ Above = 8, /** he is below, with whoever winds */ Below = 16, /** the drum is upstairs, and he has got off */ Done = 32 }
    /// <summary>Thirty turns from the dock to the food court. Whoever winds feels what is in the cab, whoever holds the brake sees it.</summary>
    public sealed class HandHoist
    {
        public const float Turns = 30f, BoardsAt = 15f, Pace = .9f, HeavyPace = .45f, Up = 6f, Rope = 40f, RopeSeconds = 12f, /** he does not ride for ever, however they wind to and fro */ Longest = 100f;
        public float Turn { get; private set; } /** he sits in it now */ public bool Him { get; private set; } /** he has had his ride */ public bool Rode { get; private set; } public float Hangs { get; private set; } public bool Climbing { get; private set; } public float Climbed { get; private set; } public bool Done => Turn >= Turns && !Him; float aboard; bool looked;
        /** where the cab is, 0 below, 1 above */ public float Height => Turn / Turns; public void Set(float turn, bool him, bool rode) { Turn = Mathf.Clamp(turn, 0f, Turns); Him = him; Rode = rode || him; Off(); Him = him; aboard = 0f; looked = false; }
        /// <param name="wind">1 up, -1 back, 0 nothing</param><param name="brakeOff">somebody above holds the lever, or the pin holds it for whoever is alone</param><param name="half">a figure does the other half</param>
        public HoistCue Tick(float dt, int wind, bool brakeOff, bool half = false)
        {
            if (Done || dt <= 0f) return HoistCue.None; var cue = HoistCue.None; if (Climbing) { Climbed += dt; if (Climbed < RopeSeconds) return cue; Off(); return HoistCue.Above | (Done ? HoistCue.Done : 0); }
            float was = Turn; if (brakeOff && wind != 0) Turn = Mathf.Clamp(Turn + wind * dt * (Him ? HeavyPace : Pace) * (half ? PairJob.HalfPace : 1f), 0f, Turns); bool moved = Mathf.Abs(Turn - was) > 1e-5f;
            if (!Him) { if (!Rode && was < BoardsAt && Turn >= BoardsAt) { Him = Rode = true; cue |= HoistCue.Boards; } }
            else
            {
                aboard += dt; if (moved) { Hangs = 0f; looked = false; } else Hangs += dt; if (!looked && Hangs >= Up) { looked = true; cue |= HoistCue.LooksUp; } if (Hangs >= Rope || aboard >= Longest) { Climbing = true; return cue | HoistCue.Climbs; }
                if (Turn >= Turns) { Off(); cue |= HoistCue.Above; } else if (Turn <= 0f) { Off(); cue |= HoistCue.Below; }
            }
            return Done ? cue | HoistCue.Done : cue;
        }
        void Off() { Him = Climbing = false; Hangs = Climbed = 0f; }
    }

    /// <summary>When the relay is over. Whoever he sees going in he takes out again, so the last one needs the last change.</summary>
    public sealed class RelayEnd
    {
        public const float Lost = 8f, Tired = 150f, SeenWithin = 1.1f; float unseen, all, seenA = 99f, seenB = 99f; bool wasA, wasB; /** 0 or 1: he has seen this one climb in; -1 nobody */ public int TakesOut { get; private set; } = -1; /** nobody goes there: he straightens a poster and leaves */ public bool Gave { get; private set; }
        /// <param name="aHere">he plays: connected, not made ready somewhere</param>
        public bool Tick(float dt, bool inA, bool inB, bool seesA, bool seesB, bool aHere = true, bool bHere = true)
        {
            all += dt; seenA = seesA ? 0f : seenA + dt; seenB = seesB ? 0f : seenB + dt; TakesOut = inA && !wasA && seenA < SeenWithin ? 0 : inB && !wasB && seenB < SeenWithin ? 1 : -1; wasA = inA; wasB = inB; if (TakesOut >= 0) return false; if (all >= Tired) return Gave = true;
            if ((inA || !aHere) && (inB || !bHere) && (inA || inB)) return true; bool lost = inA && !seesB || inB && !seesA; unseen = lost ? unseen + dt : 0f; return unseen >= Lost;
        }
    }
}
