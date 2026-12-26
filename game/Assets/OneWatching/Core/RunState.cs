using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json.Linq;
namespace OneWatching
{
    /// <summary>The state of one run without Unity objects: flags, items, sanity, deaths, and the checkpoint they go back to.</summary>
    public sealed class RunState
    {
        public GameMode Mode; public Difficulty Difficulty; public string Beat; public float RunTime; public int Views;
        public readonly FlagBag Flags = new(); public Dictionary<string, int> Items = new(); public SanityLedger Sanity = new(); public DeathLog Deaths = new(); /** counters, habits, hiding, panels */ public readonly NightRun Night = new();
        public SaveData Checkpoint { get; private set; } Dictionary<string, SaveData> branches = new(); readonly HashSet<string> kept = new();
        const string KeptKey = "kept_keys";

        // things that survive death: tapes, notes, dolls, voicemails, clips, replies (beat sheet 0.6)
        static readonly string[] keepWords = { "tape", "note", "doll", "voicemail", "vm", "clip", "film", "reply", "catch", "album", "heard", "seen", "night", "mind" };
        public void Keep(string key) { if (kept.Add(key)) Flags.Set(KeptKey, kept.ToList()); }
        /// <summary>A key is kept when its first word is one of the lasting things ("tape_3", "clips_night", "dolls") or when Keep was called.</summary>
        public bool Keeps(string key)
        {
            if (key == KeptKey || kept.Contains(key)) return true;
            int e = 0; while (e < key.Length && key[e] != '_' && key[e] != '.' && key[e] != ':') e++;
            foreach (var w in keepWords) if (e >= w.Length && string.CompareOrdinal(key, 0, w, 0, w.Length) == 0 && (e == w.Length || (e == w.Length + 1 && key[w.Length] == 's') || (e == w.Length + 2 && key[w.Length] == 'e'))) return true;
            return false;
        }

        SaveData Capture(string beat)
        {
            Night.Write(Flags); var d = new SaveData { Mode = Mode, Difficulty = Difficulty, Beat = beat, RunTime = RunTime, Views = Views, Flags = Flags.ToJson(), Items = new(Items), SavedUtc = DateTime.UtcNow.ToString("o") };
            d.Sanity = SaveJson.Parse<SanityLedger>(SaveJson.Text(Sanity)); d.Deaths = SaveJson.Parse<DeathLog>(SaveJson.Text(Deaths)); return d;
        }
        /// <summary>False when this difficulty skips the checkpoint.</summary>
        public bool Save(string beat)
        {
            Beat = beat; bool keep = Checkpoint == null || Beats.KeepsCheckpoint(beat, Difficulty, Mode); if (keep) Checkpoint = Capture(beat);
            // the way back after an early ending is remembered on every difficulty, also where the checkpoint itself is skipped
            foreach (var e in new[] { Endings.Dinner, Endings.NumberEight }) { var b = Endings.BranchCheckpoint(e); if (Beats.Short(b) == Beats.Short(beat)) branches[b] = Capture(beat); }
            Checkpoint.Branches = branches.Count > 0 ? new(branches) : null; return keep;
        }
        public void Load(SaveData d)
        {
            Mode = d.Mode; Difficulty = d.Difficulty; Beat = d.Beat; RunTime = d.RunTime; Views = d.Views; Flags.Load(d.Flags); Items = new(d.Items ?? new());
            Sanity = SaveJson.Parse<SanityLedger>(SaveJson.Text(d.Sanity)); Deaths = SaveJson.Parse<DeathLog>(SaveJson.Text(d.Deaths));
            Checkpoint = d; branches = d.Branches != null ? new(d.Branches) : new(); kept.Clear(); foreach (var k in Flags.Get(KeptKey, new List<string>())) kept.Add(k); Night.Read(Flags);
        }
        /// <summary>Back to the checkpoint. Lasting things stay as they are now, and so does what was paid for them.</summary>
        public SaveData Rewind()
        {
            var now = Capture(Checkpoint.Beat); var d = Capture(Checkpoint.Beat); d.Branches = Checkpoint.Branches;
            var flags = (JObject)Checkpoint.Flags.DeepClone(); foreach (var (k, v) in now.Flags) if (Keeps(k)) flags[k] = v.DeepClone();
            var items = new Dictionary<string, int>(Checkpoint.Items); foreach (var (k, n) in now.Items) if (Keeps(k)) items[k] = n;
            d.Flags = flags; d.Items = items; Load(d); return d;
        }
        /// <summary>After an ending: the save that "Continue" opens. Null when nothing was saved yet.</summary>
        public SaveData AfterEnding(string ending)
        {
            if (Checkpoint == null) return null; string b = Endings.BranchCheckpoint(ending);
            if (b == null) return Checkpoint;
            if (!branches.TryGetValue(b, out var s)) return Checkpoint;
            var d = SaveJson.Parse<SaveData>(SaveJson.Text(s)); d.Branches = Checkpoint.Branches;
            if (Endings.Index(ending) == 3) { foreach (var (k, v) in Flags.ToJson()) if (Keeps(k)) d.Flags[k] = v; d.Flags["catches"] = 0; }
            return d;
        }
    }
}
