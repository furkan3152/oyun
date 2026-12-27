using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using UnityEngine;
namespace OneWatching
{
    /// <summary>What the player does to feel safe. The order decides between equal leans.</summary>
    public enum Habit { LOOK, HIDE, SHOW, TALK, CARE, PROBE, OBEY }

    /// <summary>mind.json: the numbers of the leans, and the slots of the night with their versions in the order of the design table.</summary>
    public sealed class MindBook
    {
        /// <summary>weight: added to both sides, so one act is no habit. on, off: a habit begins and ends to count. fade: at every border from the one into chapter fade_from. close: almost as strong. turn_rest: seconds before the same habit is betrayed again. told_*: the weaker lean for the slots people tell each other about. second_run: what the last run leaves.</summary>
        public sealed class RuleSet
        {
            public double Weight = 3, On = .4, Off = .25, Fade = .8, Close = .15; [JsonProperty("fade_from")] public int FadeFrom = 3; [JsonProperty("turn_rest")] public double TurnRest = 600; [JsonProperty("in_a_row")] public int InARow = 2; [JsonProperty("in_a_night")] public int InANight = 5;
            [JsonProperty("told_from")] public double ToldFrom = .2; [JsonProperty("told_entries")] public int ToldEntries = 3; [JsonProperty("second_run")] public double SecondRun = .3;
        }
        /// <summary>end: "+" or "-" of the habit. kind: "gift" (the habit pays) or "turn" (the habit is the way in). Whoever builds a version removes its "later".</summary>
        public sealed class Version { public string Id, End = "+", Kind = "gift"; public Habit Habit; /** no chapter plays it yet: the slot goes on as if it were not in the table */ public bool Later; [JsonIgnore] public int Sign => End == "-" ? -1 : 1; [JsonIgnore] public bool Turn => Kind == "turn"; }
        /// <summary>Told: people tell each other about this one. It is never neutral for somebody who has shown a habit, even a weak one.</summary>
        public sealed class Slot { public string Id, Beat; public bool Told; public List<Version> Versions = new(); }
        public RuleSet Rules = new(); public List<Slot> Slots = new(); public Slot Of(string id) { foreach (var s in Slots) if (s.Id == id || Beats.Short(s.Beat) == id) return s; return null; }
        public static MindBook Parse(string json) => JsonConvert.DeserializeObject<MindBook>(json, SaveJson.Settings) ?? new MindBook();
        static MindBook current; /** the file of the game; empty when there is none, then every slot is neutral */ public static MindBook Current { get { if (current != null) return current; string p = Path.Combine(Application.streamingAssetsPath, "mind.json"); return current = File.Exists(p) ? Parse(File.ReadAllText(p)) : new MindBook(); } }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Forget() => current = null;
    }

    /// <summary>The night knows how you play. Answers which version of a scare plays, never when, and never which ending. No dice: the same entries give the same night.</summary>
    [JsonObject(MemberSerialization.OptIn)]
    public sealed class Mind
    {
        public const string Neutral = "neutral"; public const int Kinds = 7; const double Hair = 1e-9; const float Rested = .2f;
        /// <summary>Changes of Strain, by what happened.</summary>
        public static class By { public const float Death = .15f, Catch = .1f, FailedBreath = .05f, LostMinute = .05f, Task = -.1f, Relief30 = -.05f, Joke = -.05f; }
        sealed class Shown { public string Slot, Version; public int Habit = -1; public bool Turn; }
        [JsonProperty] readonly double[] pro = new double[Kinds], con = new double[Kinds], turnAt = { -1e6, -1e6, -1e6, -1e6, -1e6, -1e6, -1e6 }; [JsonProperty] readonly int[] on = new int[Kinds], times = new int[Kinds * 2]; [JsonProperty] readonly HashSet<string> entries = new(); [JsonProperty] readonly List<Shown> shown = new(); [JsonProperty] int border; [JsonProperty] float strain = Rested;
        /// <summary>Versions of earlier runs ("3:hide+"). Null on the first one.</summary>
        public ICollection<string> Seen; /** speedrun, and whatever two players see together */ public bool AlwaysNeutral; readonly MindBook book; double[] forced; public Mind(MindBook b = null) => book = b; MindBook Book => book ?? MindBook.Current; MindBook.RuleSet R => Book.Rules;
        /// <summary>False while nothing he does means anything: set every frame by the game (MindGate). A chance that falls into such a moment is not used up.</summary>
        public bool Reading = true; /** ten seconds without any input: he may not be there. Holding still when told to is the one thing that is done like that */ public bool Away;
        /// <summary>What belongs to the session and not to the save goes over when a save is read.</summary>
        internal void SameSettings(Mind m) { Seen = m.Seen; AlwaysNeutral = m.AlwaysNeutral; Reading = m.Reading; Away = m.Away; forced = m.forced; if (forced != null) ReadAtBeat(); }
        /// <summary>0 calm .. 1 it is too much. Drives relief and help, never the choice of a scare.</summary>
        public float Strain => strain; public void AddStrain(float change) => strain = Math.Clamp(strain + change, 0f, 1f); /** the program was started again: whatever it was, it is over */ public void Rest() => strain = Rested;

        /// <summary>One chance was taken (for) or left (against). entry names the chance and begins with its beat ("c2.06.lamp_1"): a beat that is played again after a death adds nothing.</summary>
        public bool Note(Habit habit, bool isFor, string entry, float weight = 1f)
        {
            if (!Reading || Away && habit != Habit.OBEY || string.IsNullOrEmpty(entry) || !entries.Add(habit + ":" + entry)) return false; times[(int)habit * 2 + (isFor ? 0 : 1)]++; if (isFor) pro[(int)habit] += weight; else con[(int)habit] += weight; return true;
        }
        /// <summary>-1 .. +1.</summary>
        public float Lean(Habit habit) => (float)At((int)habit); double At(int h) => forced != null ? forced[h] : (pro[h] - con[h]) / (pro[h] + con[h] + R.Weight);
        /// <summary>+1 or -1 when the habit counts now, 0 when it does not. Changes only in ReadAtBeat.</summary>
        public int On(Habit habit) => on[(int)habit];
        /// <summary>Into a new chapter: from the third on old behaviour fades. Once per border.</summary>
        public void Border(int chapter) { if (chapter <= border) return; border = chapter; if (chapter < R.FadeFrom) return; for (int h = 0; h < Kinds; h++) { pro[h] *= R.Fade; con[h] *= R.Fade; } }
        /// <summary>A beat begins: the only moment in which the leans are read.</summary>
        public void ReadAtBeat() { for (int h = 0; h < Kinds; h++) { double l = At(h); int s = l > 0 ? 1 : -1; if (Math.Abs(l) >= R.On - Hair) on[h] = s; else if (Math.Abs(l) < R.Off || on[h] != s) on[h] = 0; } }
        /// <summary>Second playthrough: a part of what the last run left.</summary>
        public void StartFrom(Mind last) { for (int h = 0; h < Kinds; h++) { pro[h] = last.pro[h] * R.SecondRun; con[h] = last.con[h] * R.SecondRun; } }
        /// <summary>"LOOK=.6,HIDE=-.5": these leans, the others 0, whatever the player does.</summary>
        public void Force(string leans)
        {
            forced = new double[Kinds]; foreach (var part in (leans ?? "").Split(',')) { var kv = part.Split('='); if (kv.Length == 2 && Enum.TryParse(kv[0].Trim(), true, out Habit h) && double.TryParse(kv[1], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out double v)) forced[(int)h] = Math.Clamp(v, -1, 1); } ReadAtBeat();
        }

        /// <summary>The version of a slot: "neutral" or an id of mind.json. now = seconds of this run. The same slot always gets the same answer.</summary>
        public string Pick(string slot, double now)
        {
            var s = Book.Of(slot); string id = s?.Id ?? slot; foreach (var x in shown) if (x.Slot == id) return x.Version;
            var v = s == null || AlwaysNeutral ? null : Choose(s, now); shown.Add(new Shown { Slot = id, Version = v?.Id ?? Neutral, Habit = v == null ? -1 : (int)v.Habit, Turn = v?.Turn ?? false }); if (v is { Turn: true }) turnAt[(int)v.Habit] = now; return v?.Id ?? Neutral;
        }
        MindBook.Version Choose(MindBook.Slot s, double now)
        {
            var there = s.Versions.FindAll(v => !v.Later); var may = there.FindAll(v => on[(int)v.Habit] == v.Sign && Free(v, now)); if (may.Count == 0 && s.Told) may = there.FindAll(v => Weak(v) && Free(v, now));
            var last = shown.Count > 0 ? shown[^1] : null; bool gifts = last is { Turn: true }; double L(MindBook.Version v) => Math.Abs(At((int)v.Habit)); double Step(MindBook.Version v) => -Math.Round(L(v), 6);
            may.Sort((a, b) => { int c = gifts ? a.Turn.CompareTo(b.Turn) : 0; if (c == 0) c = Step(a).CompareTo(Step(b)); if (c == 0) c = a.Habit.CompareTo(b.Habit); return c != 0 ? c : a.Turn.CompareTo(b.Turn); });
            bool Old(string version) => Seen != null && Seen.Contains(s.Id + ":" + version); var fresh = may.FindAll(v => !Old(v.Id));
            if (fresh.Count == 0) { if (!Old(Neutral)) return null; foreach (var v in there) if (!Old(v.Id)) return v; if (may.Count == 0) return null; fresh = may; }
            // not twice the same habit when another one is almost as strong
            if (last != null && fresh.Count > 1 && (int)fresh[0].Habit == last.Habit) foreach (var v in fresh) if (v.Habit != fresh[0].Habit) { if (L(fresh[0]) - L(v) <= R.Close) return v; break; }
            return fresh[0];
        }
        bool Free(MindBook.Version v, double now) => (!v.Turn || now - turnAt[(int)v.Habit] >= R.TurnRest) && !Full((int)v.Habit);
        /// <summary>Not a habit yet, but shown often enough in this run to be meant.</summary>
        bool Weak(MindBook.Version v) => At((int)v.Habit) * v.Sign >= R.ToldFrom - Hair && (forced != null || times[(int)v.Habit * 2 + (v.Sign > 0 ? 0 : 1)] >= R.ToldEntries);
        /// <summary>A habit fills two slots running at most, and five in a night.</summary>
        bool Full(int habit) { int n = 0; foreach (var x in shown) if (x.Habit == habit) n++; if (n >= R.InANight) return true; if (shown.Count < R.InARow) return false; for (int i = 1; i <= R.InARow; i++) if (shown[^i].Habit != habit) return false; return true; }
        /// <summary>"slot:version" of this run, for the list of the menu file.</summary>
        public IEnumerable<string> ShownVersions() { foreach (var x in shown) yield return x.Slot + ":" + x.Version; }
        public override string ToString() { var b = new System.Text.StringBuilder(); for (int h = 0; h < Kinds; h++) b.Append((Habit)h).Append(' ').Append(Lean((Habit)h).ToString("+0.00;-0.00;0.00", System.Globalization.CultureInfo.InvariantCulture)).Append(on[h] != 0 ? "* " : " "); return b.Append("STRAIN ").Append(strain.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture)).ToString(); }
    }
    /// <summary>What the menu file knows about the habits of earlier runs: how the last one leaned, and which versions were shown. "Wipe My Memory" deletes both.</summary>
    public static class MindMemory
    {
        const string LastKey = "mind_last", SeenKey = "mind_seen", NewKey = "mind_seen_new";
        static void Add(FlagBag meta, string key, IEnumerable<string> more) { var l = new List<string>(meta.Get(key, new List<string>())); foreach (var x in more) if (!l.Contains(x)) l.Add(x); meta.Set(key, l); }
        /// <summary>A run has ended. Playing on from an earlier chapter of it is still the same night, so what it showed counts as seen only for the next one.</summary>
        public static void Ended(FlagBag meta, Mind mind) { meta.Set(LastKey, SaveJson.Text(mind)); Add(meta, NewKey, mind.ShownVersions()); }
        /// <summary>A new run. saved: the run it replaces, finished or not; null when there is none.</summary>
        public static void Begin(FlagBag meta, Mind mind, Mind saved)
        {
            Add(meta, SeenKey, meta.Get(NewKey, new List<string>())); meta.Remove(NewKey); if (saved != null) Add(meta, SeenKey, saved.ShownVersions());
            string last = meta.Get<string>(LastKey); var from = string.IsNullOrEmpty(last) ? saved : SaveJson.Parse<Mind>(last); if (from != null) mind.StartFrom(from); mind.Seen = Seen(meta);
        }
        /// <summary>Null when there was no earlier run.</summary>
        public static ICollection<string> Seen(FlagBag meta) { var l = meta.Get(SeenKey, new List<string>()); return l.Count > 0 ? new HashSet<string>(l) : null; }
    }

    /// <summary>When what he does is not read, because it says nothing about him.</summary>
    public static class MindGate
    {
        public const float AfterCheckpoint = 8f, AfterStart = 90f, NoInput = 10f;
        /// <param name="sinceTakenUp">since the first Continue after the program was started; a new night begins at once</param> <param name="stopped">pause, menus, no focus, controller gone</param>
        public static bool Open(float sinceCheckpoint, float sinceTakenUp, bool stopped) => !stopped && sinceCheckpoint >= AfterCheckpoint && sinceTakenUp >= AfterStart;
    }
}
