using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using UnityEngine;
namespace OneWatching
{
    /// <summary>What the player does to feel safe. The order decides between equal leans.</summary>
    public enum Habit { LOOK, HIDE, SHOW, TALK, CARE, PROBE, OBEY }

    /// <summary>mind.json: the slots of the night and their versions, in the order of the design table.</summary>
    public sealed class MindBook
    {
        /// <summary>end: "+" or "-" of the habit. kind: "gift" (the habit pays) or "turn" (the habit is the way in).</summary>
        public sealed class Version { public string Id, End = "+", Kind = "gift"; public Habit Habit; [JsonIgnore] public int Sign => End == "-" ? -1 : 1; [JsonIgnore] public bool Turn => Kind == "turn"; }
        /// <summary>Told: people tell each other about this one. It is never neutral for somebody who has shown a habit, even a weak one.</summary>
        public sealed class Slot { public string Id, Beat; public bool Told; public List<Version> Versions = new(); }
        public List<Slot> Slots = new(); public Slot Of(string id) { foreach (var s in Slots) if (s.Id == id || Beats.Short(s.Beat) == id) return s; return null; }
        public static MindBook Parse(string json) => JsonConvert.DeserializeObject<MindBook>(json, SaveJson.Settings) ?? new MindBook();
        static MindBook current; /** the file of the game; empty when there is none, then every slot is neutral */ public static MindBook Current { get { if (current != null) return current; string p = Path.Combine(Application.streamingAssetsPath, "mind.json"); return current = File.Exists(p) ? Parse(File.ReadAllText(p)) : new MindBook(); } }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Forget() => current = null;
    }

    /// <summary>The night knows how you play. Answers which version of a scare plays, never when, and never which ending. No dice: the same entries give the same night.</summary>
    [JsonObject(MemberSerialization.OptIn)]
    public sealed class Mind
    {
        public const string Neutral = "neutral"; public const float OnFrom = .4f, OffBelow = .25f, Fade = .8f, Weight = 3f, Close = .15f, TurnRest = 600f, SecondRun = .3f, WeakFrom = .2f; public const int InARow = 2, InANight = 5, Kinds = 7, WeakEntries = 3;
        /// <summary>Changes of Strain, by what happened.</summary>
        public static class By { public const float Death = .15f, Catch = .1f, FailedBreath = .05f, LostMinute = .05f, Task = -.1f, Relief30 = -.05f, Joke = -.05f; }
        sealed class Shown { public string Slot, Version; public int Habit = -1; public bool Turn; }
        [JsonProperty] readonly float[] pro = new float[Kinds], con = new float[Kinds], turnAt = { -1e6f, -1e6f, -1e6f, -1e6f, -1e6f, -1e6f, -1e6f }; [JsonProperty] readonly int[] on = new int[Kinds], times = new int[Kinds * 2]; [JsonProperty] readonly HashSet<string> entries = new(); [JsonProperty] readonly List<Shown> shown = new(); [JsonProperty] int border = 2; [JsonProperty] float strain = .2f;
        /// <summary>Versions of earlier runs ("3:hide+"). Null on the first one.</summary>
        public ICollection<string> Seen; /** speedrun, and whatever two players see together */ public bool AlwaysNeutral; readonly MindBook book; float[] forced; public Mind(MindBook b = null) => book = b;
        /// <summary>What belongs to the session and not to the save goes over when a save is read.</summary>
        internal void SameSettings(Mind m) { Seen = m.Seen; AlwaysNeutral = m.AlwaysNeutral; forced = m.forced; if (forced != null) ReadAtBeat(); }
        /// <summary>0 calm .. 1 it is too much. Drives relief and help, never the choice of a scare.</summary>
        public float Strain => strain; public void AddStrain(float change) => strain = Math.Clamp(strain + change, 0f, 1f);

        /// <summary>One chance was taken (for) or left (against). entry names the chance and begins with its beat ("c2.06.lamp_1"): a beat that is played again after a death adds nothing.</summary>
        public bool Note(Habit habit, bool isFor, string entry, float weight = 1f)
        {
            if (string.IsNullOrEmpty(entry) || !entries.Add(habit + ":" + entry)) return false; times[(int)habit * 2 + (isFor ? 0 : 1)]++; if (isFor) pro[(int)habit] += weight; else con[(int)habit] += weight; return true;
        }
        /// <summary>-1 .. +1.</summary>
        public float Lean(Habit habit) { int h = (int)habit; return forced != null ? forced[h] : (pro[h] - con[h]) / (pro[h] + con[h] + Weight); }
        /// <summary>+1 or -1 when the habit counts now, 0 when it does not. Changes only in ReadAtBeat.</summary>
        public int On(Habit habit) => on[(int)habit];
        /// <summary>Into a new chapter: from the third on old behaviour fades. Once per border.</summary>
        public void Border(int chapter) { if (chapter <= border) return; border = chapter; for (int h = 0; h < Kinds; h++) { pro[h] *= Fade; con[h] *= Fade; } }
        /// <summary>A beat begins: the only moment in which the leans are read.</summary>
        public void ReadAtBeat() { for (int h = 0; h < Kinds; h++) { float l = Lean((Habit)h); int s = l > 0 ? 1 : -1; if (Math.Abs(l) >= OnFrom - 1e-4f) on[h] = s; else if (Math.Abs(l) < OffBelow || on[h] != s) on[h] = 0; } }
        /// <summary>Second playthrough: a part of what the last run left.</summary>
        public void StartFrom(Mind last) { for (int h = 0; h < Kinds; h++) { pro[h] = last.pro[h] * SecondRun; con[h] = last.con[h] * SecondRun; } }
        /// <summary>"LOOK=.6,HIDE=-.5": these leans, the others 0, whatever the player does.</summary>
        public void Force(string leans)
        {
            forced = new float[Kinds]; foreach (var part in (leans ?? "").Split(',')) { var kv = part.Split('='); if (kv.Length == 2 && Enum.TryParse(kv[0].Trim(), true, out Habit h) && float.TryParse(kv[1], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float v)) forced[(int)h] = Math.Clamp(v, -1f, 1f); } ReadAtBeat();
        }

        /// <summary>The version of a slot: "neutral" or an id of mind.json. now = seconds of this run. The same slot always gets the same answer.</summary>
        public string Pick(string slot, float now)
        {
            var s = (book ?? MindBook.Current).Of(slot); string id = s?.Id ?? slot; foreach (var x in shown) if (x.Slot == id) return x.Version;
            var v = s == null || AlwaysNeutral ? null : Choose(s, now); shown.Add(new Shown { Slot = id, Version = v?.Id ?? Neutral, Habit = v == null ? -1 : (int)v.Habit, Turn = v?.Turn ?? false }); if (v is { Turn: true }) turnAt[(int)v.Habit] = now; return v?.Id ?? Neutral;
        }
        MindBook.Version Choose(MindBook.Slot s, float now)
        {
            var may = s.Versions.FindAll(v => on[(int)v.Habit] == v.Sign && Free(v, now)); if (may.Count == 0 && s.Told) may = s.Versions.FindAll(v => Weak(v) && Free(v, now));
            var last = shown.Count > 0 ? shown[^1] : null; bool gifts = last is { Turn: true }; float L(MindBook.Version v) => Math.Abs(Lean(v.Habit));
            may.Sort((a, b) => { int c = gifts ? a.Turn.CompareTo(b.Turn) : 0; if (c == 0) c = -L(a).CompareTo(L(b)); if (c == 0) c = a.Habit.CompareTo(b.Habit); return c != 0 ? c : a.Turn.CompareTo(b.Turn); });
            bool Old(string version) => Seen != null && Seen.Contains(s.Id + ":" + version); var fresh = may.FindAll(v => !Old(v.Id));
            if (fresh.Count == 0) { if (!Old(Neutral)) return null; foreach (var v in s.Versions) if (!Old(v.Id)) return v; if (may.Count == 0) return null; fresh = may; }
            // not twice the same habit when another one is almost as strong
            if (last != null && fresh.Count > 1 && (int)fresh[0].Habit == last.Habit) foreach (var v in fresh) if (v.Habit != fresh[0].Habit) { if (L(fresh[0]) - L(v) <= Close) return v; break; }
            return fresh[0];
        }
        bool Free(MindBook.Version v, float now) => (!v.Turn || now - turnAt[(int)v.Habit] >= TurnRest) && !Full((int)v.Habit);
        /// <summary>Not a habit yet, but shown often enough in this run to be meant.</summary>
        bool Weak(MindBook.Version v) => Lean(v.Habit) * v.Sign >= WeakFrom - 1e-4f && (forced != null || times[(int)v.Habit * 2 + (v.Sign > 0 ? 0 : 1)] >= WeakEntries);
        /// <summary>A habit fills two slots running at most, and five in a night.</summary>
        bool Full(int habit) { int n = 0; foreach (var x in shown) if (x.Habit == habit) n++; if (n >= InANight) return true; if (shown.Count < InARow) return false; for (int i = 1; i <= InARow; i++) if (shown[^i].Habit != habit) return false; return true; }
        /// <summary>"slot:version" of this run, for the list of the menu file.</summary>
        public IEnumerable<string> ShownVersions() { foreach (var x in shown) yield return x.Slot + ":" + x.Version; }
        public override string ToString() { var b = new System.Text.StringBuilder(); for (int h = 0; h < Kinds; h++) b.Append((Habit)h).Append(' ').Append(Lean((Habit)h).ToString("+0.00;-0.00;0.00", System.Globalization.CultureInfo.InvariantCulture)).Append(on[h] != 0 ? "* " : " "); return b.Append("STRAIN ").Append(strain.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture)).ToString(); }
    }
}
