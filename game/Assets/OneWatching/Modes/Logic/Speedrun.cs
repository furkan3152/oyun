using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using UnityEngine;
namespace OneWatching.Modes
{
    /// <summary>
    /// The clock of a speedrun. Game time, so a slow computer and a loading screen cost nothing. It stands still in menus, cutscenes and on the death screen; everything else counts.
    /// </summary>
    public sealed class SpeedrunClock
    {
        public struct Chapter { public int Number; public float Seconds; public char Rank; }
        readonly List<SplitInfo> splits = new(); readonly Dictionary<string, float> best = new(StringComparer.Ordinal), gold = new(StringComparer.Ordinal); float lastSplit, chapterStart; int chapter; double time;
        public bool Running { get; private set; } public bool Finished { get; private set; } /** false = practice: started somewhere in the middle, or the speed of the game was changed */ public bool Counts { get; private set; }
        public float Time => (float)time; public IReadOnlyList<SplitInfo> Splits => splits; public string Category { get; private set; } public const string End = "end";

        public void Start(string category, bool counts, string bestTimes, string goldTimes)
        { splits.Clear(); Read(bestTimes, best); Read(goldTimes, gold); time = 0; lastSplit = chapterStart = 0; chapter = 0; Category = category; Counts = counts; Running = true; Finished = false; }
        public void Stop() => Running = false; public void Practice() => Counts = false;
        public void Tick(float dt, bool stopped) { if (Running && !stopped && dt > 0) time += dt; }
        /// <summary>Time the game lost for the player by its own mistake.</summary>
        public void Refund(float seconds) { if (Running) time = Math.Max(lastSplit, time - Math.Max(0, seconds)); }

        /// <summary>Splits, golds and the run itself. Reaching a point twice (after a death) counts once.</summary>
        public bool Split(string id, out SplitInfo s)
        {
            s = default; if (!Running || string.IsNullOrEmpty(id)) return false; for (int i = 0; i < splits.Count; i++) if (splits[i].BeatId == id) return false;
            float t = Time, seg = t - lastSplit; bool has = best.TryGetValue(id, out float b), old = gold.TryGetValue(id, out float g); s = new SplitInfo { BeatId = id, Time = t, Segment = seg, HasDelta = has, Delta = has ? t - b : 0, Best = old && seg < g };
            if (Counts && (!old || seg < g)) gold[id] = seg; splits.Add(s); lastSplit = t; return true;
        }
        /// <summary>Call when a split belongs to another chapter than the one before. True = the old chapter is finished.</summary>
        public bool Enter(int next, out Chapter done) { done = default; if (next == chapter) return false; bool ok = chapter >= 0 && next > chapter; if (ok) { float sec = Time - chapterStart; done = new Chapter { Number = chapter, Seconds = sec, Rank = Rank(chapter, sec) }; } chapterStart = Time; chapter = next; return ok; }
        /// <returns>true when this is the best run of its category</returns>
        public bool Finish(out SplitInfo last) { bool had = best.TryGetValue(End, out float b); if (!Split(End, out last)) return false; Running = false; Finished = true; return Counts && (!had || last.Time < b); }
        public string BestTimes() { var d = new Dictionary<string, float>(); foreach (var s in splits) d[s.BeatId] = s.Time; return Write(d); } public string GoldTimes() => Write(gold);

        // minutes of play in the script, without cutscenes and without the scenes a speedrun leaves out
        static readonly float[] minutes = { 0.9f, 21.7f, 31.6f, 33.8f, 32.5f, 13.7f };
        public static float Par(int chapter) => chapter >= 0 && chapter < minutes.Length ? minutes[chapter] * 60 : 0;
        public static char Rank(int chapter, float seconds) { float par = Par(chapter); if (par <= 0) return 'C'; float k = seconds / par; return k <= .35f ? 'S' : k <= .5f ? 'A' : k <= .7f ? 'B' : 'C'; }
        static readonly string[] cut = { "c0.02", "c0.03", "c4.09", "ep." };
        public static bool Cuts(string beat) { if (beat != null) foreach (var c in cut) if (beat.StartsWith(c, StringComparison.Ordinal)) return true; return false; }

        public static string Format(float t) { if (t < 0) t = 0; int cs = (int)(t * 100 + .5f), m = cs / 6000; string f = $"{cs / 100 % 60:00}.{cs % 100:00}"; return m >= 60 ? $"{m / 60}:{m % 60:00}:{f}" : $"{m}:{f}"; }
        public static string FormatDelta(float d) => (d < 0 ? "-" : "+") + Format(Math.Abs(d));
        static string Write(Dictionary<string, float> d) { var b = new StringBuilder(); foreach (var kv in d) { if (b.Length > 0) b.Append(';'); b.Append(kv.Key).Append('=').Append(kv.Value.ToString("R", CultureInfo.InvariantCulture)); } return b.ToString(); }
        static void Read(string s, Dictionary<string, float> d) { d.Clear(); if (string.IsNullOrEmpty(s)) return; foreach (var p in s.Split(';')) { int q = p.IndexOf('='); if (q > 0 && float.TryParse(p.Substring(q + 1), NumberStyles.Float, CultureInfo.InvariantCulture, out var v) && v >= 0 && !float.IsInfinity(v)) d[p.Substring(0, q)] = v; } }
    }

    /// <summary>Gets the player out of a place the game should never have put him in.</summary>
    public sealed class SoftlockWatch
    {
        public enum Do { Nothing, PutBack, Restart } public const float FrozenLimit = 45f; Vector3 safe, older; float since, frozen, nextMark; bool has; int puts;
        public Vector3 Safe => older; public float Lost => since;
        /// <summary>Anything that shows that the story is still moving: a line, a new objective, a scene.</summary>
        public void Alive() { frozen = 0; }
        public void Reset() { has = false; since = frozen = nextMark = 0; puts = 0; }
        /// <param name="inRoom">the feet are inside a room of the mall</param> <param name="floor">height nobody can be below</param>
        /// <param name="held">controls are locked with nothing on screen that explains it</param>
        public Do Tick(float dt, Vector3 feet, bool inRoom, float floor, bool held)
        {
            if (dt <= 0) return Do.Nothing; frozen = held ? frozen + dt : 0; if (frozen >= FrozenLimit) { since = frozen; frozen = 0; return Do.Restart; }
            if (feet.y < floor || float.IsNaN(feet.x + feet.y + feet.z)) { since += dt; if (has && ++puts <= 3) { nextMark = 1; return Do.PutBack; } puts = 0; return Do.Restart; }
            since = 0; nextMark -= dt; if (inRoom && nextMark <= 0 && (!has || Mathf.Abs(feet.y - safe.y) < .4f)) { nextMark = 1; older = has ? safe : feet; safe = feet; has = true; } else if (inRoom && nextMark < -3) has = false; // stairs or another storey: start again
            if (inRoom && puts > 0 && nextMark <= 0) puts = 0; return Do.Nothing;
        }
    }
}
