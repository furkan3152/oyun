using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using UnityEngine;
namespace OneWatching.Modes
{
    /// <summary>
    /// The two clocks of a speedrun. Game time decides: it stands still in menus, in the pause, while something loads and on the death screen, so a slow computer costs nothing. Real time runs through and only stands on the card.
    /// Both begin with the first moment in which he can move.
    /// </summary>
    public sealed class SpeedrunClock
    {
        public struct Chapter { public int Number; public float Seconds, Delta; public bool HasDelta, Gold; public char Rank; }
        readonly List<SplitInfo> splits = new(); readonly List<Chapter> chapters = new(); readonly Dictionary<string, float> best = new(StringComparer.Ordinal), gold = new(StringComparer.Ordinal); float lastSplit, chapterStart; int chapter; double time, real;
        public bool Running { get; private set; } public bool Finished { get; private set; } /** waits for the first moment of control */ public bool Armed { get; private set; } /** false = practice */ public bool Counts { get; private set; }
        public float Time => (float)time; public float Real => (float)real; public IReadOnlyList<SplitInfo> Splits => splits; public IReadOnlyList<Chapter> Chapters => chapters; public string Category { get; private set; } public const string End = "end";

        public void Start(string category, bool counts, string bestTimes, string goldTimes, bool armed = false)
        { splits.Clear(); chapters.Clear(); Read(bestTimes, best); Read(goldTimes, gold); time = real = 0; lastSplit = chapterStart = 0; chapter = 0; Category = category; Counts = counts; Running = true; Finished = false; Armed = armed; }
        public void Stop() => Running = Armed = false; public void Practice() => Counts = false;
        /// <param name="dt">seconds of play; what was run forward counts as long as it lasted</param> <param name="realDt">seconds on the wall</param> <param name="control">he can move</param>
        public void Tick(float dt, bool stopped, float realDt = 0f, bool control = true)
        {
            if (!Running) return; if (Armed) { if (!control || stopped) return; Armed = false; return; }
            if (realDt > 0) real += realDt; if (!stopped && dt > 0) time += dt;
        }
        /// <summary>Time the game lost for the player by its own mistake. The wall clock keeps it.</summary>
        public void Refund(float seconds) { if (Running) time = Math.Max(lastSplit, time - Math.Max(0, seconds)); }

        /// <summary>Splits, golds and the run itself. Reaching a point twice (after a death) counts once.</summary>
        public bool Split(string id, out SplitInfo s)
        {
            s = default; if (!Running || string.IsNullOrEmpty(id)) return false; for (int i = 0; i < splits.Count; i++) if (splits[i].BeatId == id) return false;
            float t = Time, seg = t - lastSplit; bool has = best.TryGetValue(id, out float b), old = gold.TryGetValue(id, out float g); s = new SplitInfo { BeatId = id, Time = t, Segment = seg, HasDelta = has, Delta = has ? t - b : 0, Best = old && seg < g };
            splits.Add(s); lastSplit = t; return true;
        }
        /// <summary>Call when he comes into another chapter. True = the one before is finished.</summary>
        public bool Enter(int next, out Chapter done)
        {
            done = default; if (next == chapter) return false; bool ok = Running && chapter > 0 && next > chapter; if (ok)
            { float sec = Time - chapterStart; string k = ChapterKey(chapter), at = ChapterAt(chapter); bool has = best.TryGetValue(at, out float b); done = new Chapter { Number = chapter, Seconds = sec, Rank = Rank(chapter, sec), HasDelta = has, Delta = has ? Time - b : 0, Gold = gold.TryGetValue(k, out float g) && sec < g }; chapters.Add(done); }
            chapterStart = Time; chapter = next; return ok;
        }
        static string ChapterKey(int c) => "ch" + c; static string ChapterAt(int c) => "ch" + c + "_at";
        /// <returns>true when this is the best run of its category</returns>
        public bool Finish(out SplitInfo last) { bool had = best.TryGetValue(End, out float b); if (!Split(End, out last)) return false; Running = false; Finished = true; return Counts && (!had || last.Time < b); }

        /// <summary>Every time of this run, for the table it becomes the best of.</summary>
        public string BestTimes() { var d = new Dictionary<string, float>(); foreach (var s in splits) d[s.BeatId] = s.Time; float t = splits.Count > 0 && chapters.Count > 0 ? Time : 0f; for (int i = chapters.Count - 1; i >= 0; i--) { d[ChapterAt(chapters[i].Number)] = t; t -= chapters[i].Seconds; } return Write(d); }
        /// <summary>The quickest pieces of a table together with this run.</summary>
        public string GoldTimes(string old) { var d = new Dictionary<string, float>(StringComparer.Ordinal); Read(old, d); void Put(string k, float v) { if (!d.TryGetValue(k, out float g) || v < g) d[k] = v; } foreach (var s in splits) Put(s.BeatId, s.Segment); foreach (var c in chapters) Put(ChapterKey(c.Number), c.Seconds); return Write(d); }
        /// <summary>The time a table of times ends with, 0 without one.</summary>
        public static float EndOf(string times) { var d = new Dictionary<string, float>(StringComparer.Ordinal); Read(times, d); return d.TryGetValue(End, out float t) ? t : 0f; }

        // Seconds of a clean run of the shortened night: the ways on the plan at 3.5 m/s (seven seconds running, nine to get his breath back), the work as in the story. To be set again after the first twenty real runs.
        static readonly float[] s = { 0, 360, 720, 576, 996, 516 }, a = { 0, 480, 954, 774, 1326, 684 }, b = { 0, 690, 1374, 1110, 1908, 984 };
        /// <summary>At most so many seconds for this rank; 0 for a chapter that is not run.</summary>
        public static float Par(int chapter, char rank = 'S') => chapter < 0 || chapter >= s.Length ? 0 : rank == 'S' ? s[chapter] : rank == 'A' ? a[chapter] : b[chapter];
        public static char Rank(int chapter, float seconds) { if (Par(chapter) <= 0) return 'C'; foreach (char r in "SAB") if (seconds <= Par(chapter, r)) return r; return 'C'; }
        static readonly string[] cut = { "c0.", "c4.09", "ep." };
        public static bool Cuts(string beat) { if (beat != null) foreach (var c in cut) if (beat.StartsWith(c, StringComparison.Ordinal)) return true; return false; }

        public static string Format(float t) { if (t < 0) t = 0; int cs = (int)(t * 100 + .5f), m = cs / 6000; string f = $"{cs / 100 % 60:00}.{cs % 100:00}"; return m >= 60 ? $"{m / 60}:{m % 60:00}:{f}" : $"{m}:{f}"; }
        public static string FormatDelta(float d) => (d < 0 ? "-" : "+") + Format(Math.Abs(d));
        static string Write(Dictionary<string, float> d) { var b = new StringBuilder(); foreach (var kv in d) { if (b.Length > 0) b.Append(';'); b.Append(kv.Key).Append('=').Append(kv.Value.ToString("R", CultureInfo.InvariantCulture)); } return b.ToString(); }
        static void Read(string s, Dictionary<string, float> d) { d.Clear(); if (string.IsNullOrEmpty(s)) return; foreach (var p in s.Split(';')) { int q = p.IndexOf('='); if (q > 0 && float.TryParse(p.Substring(q + 1), NumberStyles.Float, CultureInfo.InvariantCulture, out var v) && v >= 0 && !float.IsInfinity(v)) d[p.Substring(0, q)] = v; } }
    }

    /// <summary>Tables, goals and nights of a speedrun. Which run stands where, and nothing about who ran it.</summary>
    public static class SpeedRules
    {
        public const string Out = "out", RedLight = "red_light", Morning = "morning", Viral = "viral", NumberEight = "number_eight", HisHand = "his_hand", Everything = "everything", Chapter = "chapter"; public const int Tapes = 7, Clips = 10;
        /// <summary>What can be chosen. The three endings behind the front doors fill in by themselves.</summary>
        public static readonly string[] Goals = { Out, NumberEight, HisHand, Everything }; public static readonly string[] All = { Out, RedLight, Morning, Viral, NumberEight, HisHand, Everything };
        public static string Goal(in SpeedPlan p) => p.Chapter > 0 ? Chapter + p.Chapter : Array.IndexOf(Goals, p.Goal) >= 0 ? p.Goal : Out;
        /// <summary>The own table of an ending, null for everything that is none.</summary>
        public static string Of(string ending) => Endings.Index(ending) switch { 3 => NumberEight, 4 => RedLight, 5 => Viral, 6 => Morning, 7 => HisHand, _ => null };
        /// <summary>Through the front doors, whichever way the night ends there. Thirty seconds on a plinth or a hand that is held is not out.</summary>
        public static bool IsOut(string ending) => Endings.Index(ending) is 4 or 5 or 6;
        /// <summary>The tables a finished night stands in.</summary>
        public static List<string> Tables(string ending, bool everything) { var l = new List<string>(); if (Of(ending) is not { } own) return l; if (IsOut(ending)) l.Add(Out); l.Add(own); if (everything) l.Add(Everything); return l; }
        /// <summary>Seven tapes, ten clips of the night, both albums opened.</summary>
        public static bool All7(int tapes, int clips, bool normal, bool posted) => tapes >= Tapes && clips >= Clips && normal && posted;
        /// <summary>The old times (sr_...) are of another building: they stay in the file, are not shown and not compared.</summary>
        public static string Key(string category, Difficulty d, bool any, string what) => $"sr2_{category}_{d.ToString().ToLowerInvariant()}_{(any ? "any" : "night")}_{what}";
        /// <summary>A number people can read out and type in. A new one each time, or the night that is the same for all.</summary>
        public static int Seed(in SpeedPlan p, long ticks) => p.Seed > 0 ? p.Seed : p.Any ? 1 + OneWatching.Rng.For((int)(ticks & 0x7fffffff), "", "night", (int)(ticks >> 31)).Int(999999) : OneWatching.Rng.TheNight;
        /// <summary>Why a run is only practice; null: it counts.</summary>
        /// <param name="bot">the bot plays, or the night was forced from the command line</param> <param name="development">a build with helpers in it</param>
        public static string Practice(in SpeedPlan p, bool atStart, bool bot, bool development) => bot ? "bot" : development ? "build" : p.Seed > 0 ? "seed" : !atStart ? "start" : null;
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
