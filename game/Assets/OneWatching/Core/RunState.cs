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
        /// <summary>False when this difficulty skips the checkpoint. always: the story sends him back to this beat, so it has to be there on every difficulty.</summary>
        public bool Save(string beat, bool always = false)
        {
            Beat = beat; bool keep = always || Checkpoint == null || Beats.KeepsCheckpoint(beat, Difficulty, Mode); if (keep) Checkpoint = Capture(beat);
            int c = Beats.Chapter(beat); if (c >= 0 && !branches.Keys.Any(b => Beats.Chapter(b) == c)) branches[beat] = Capture(beat); // a chapter begins, and stays as it was then
            Checkpoint.Branches = branches.Count > 0 ? new(branches) : null; return keep;
        }
        public void Load(SaveData d)
        {
            Mode = d.Mode; Difficulty = d.Difficulty; Beat = d.Beat; RunTime = d.RunTime; Views = d.Views; Flags.Load(d.Flags); Items = new(d.Items ?? new());
            Sanity = SaveJson.Parse<SanityLedger>(SaveJson.Text(d.Sanity)); Deaths = SaveJson.Parse<DeathLog>(SaveJson.Text(d.Deaths));
            Checkpoint = d; branches = d.Branches != null ? new(d.Branches) : new(); kept.Clear(); foreach (var k in Flags.Get(KeptKey, new List<string>())) kept.Add(k); Night.Read(Flags);
        }
        /// <summary>Back to the checkpoint. Lasting things stay as they are now, and so does what was paid for them.</summary>
        public SaveData Rewind() { var d = Back(); Load(d); return d; }
        /// <summary>What is kept goes into the save of the checkpoint now, not only with the next death: how far he has come in a long scene, for somebody who stops in the middle of it. False when there is nothing to write it into.</summary>
        public bool Remember() { if (Checkpoint == null || Checkpoint.Ended != null) return false; Checkpoint = Back(); return true; }
        SaveData Back()
        {
            var now = Capture(Checkpoint.Beat); var d = Capture(Checkpoint.Beat); d.Branches = Checkpoint.Branches;
            var flags = (JObject)Checkpoint.Flags.DeepClone(); foreach (var (k, v) in now.Flags) if (Keeps(k)) flags[k] = v.DeepClone();
            var items = new Dictionary<string, int>(Checkpoint.Items); foreach (var (k, n) in now.Items) if (Keeps(k)) items[k] = n;
            d.Flags = flags; d.Items = items; return d;
        }
        /// <summary>After an ending: the save the menu finds. Marked as ended, so that Continue asks where to go on from. Null when nothing was saved yet.</summary>
        public SaveData AfterEnding(string ending)
        {
            if (Checkpoint == null) return null; var d = SaveJson.Parse<SaveData>(SaveJson.Text(Checkpoint.Ended == null ? Back() : Checkpoint)); d.Ended = Endings.Index(ending) > 0 ? ending : null; d.After = d.Ended != null && Mode == GameMode.Story ? 1 : 0; if (d.Ended != null) d.Flags["ending"] = ending; return d;
        }
    }
}
