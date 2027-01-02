using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
namespace OneWatching
{
    /// <summary>One book for the electrical panels of the whole night. Whoever finishes a panel, in whatever beat, tells it here; a beat asks for facts ("on again after c4.05") and never for its own prompt.</summary>
    [JsonObject(MemberSerialization.OptIn)]
    public sealed class NightPanels
    {
        public const string A = "panel_bellamys", B = "panel_arcade", C = "panel_cinema", Engine = "engine", ConsoleFuse = "console_fuse", Motor = "shutter_panel", StageLights = "stage_fuse"; /** a section of the console is a switch: "section_WEST" */ public const string Section = "section_";
        public static readonly string[] All = { A, B, C, Engine, ConsoleFuse, Motor, StageLights }; public static bool Known(string id) => id != null && Array.IndexOf(All, id) >= 0;
        /// <summary>What worked before anybody touched it. Nobody repairs these, somebody can only take them away.</summary>
        static bool Whole(string id) => id is ConsoleFuse or Motor or StageLights;
        sealed class Rec { public bool On, Ever, Early; public string OnIn, OffIn, OffBy; }
        [JsonProperty] readonly Dictionary<string, Rec> all = new(StringComparer.Ordinal); string[] order = { A, B, C, Engine }; readonly Dictionary<string, int> back = new(StringComparer.Ordinal);
        /// <summary>The order in which the battery takes them, from the circuits of layout.json: each waits for the ones before it.</summary>
        public void UseOrder(Layout l)
        {
            var plan = new NightPlan(l); var first = new Dictionary<string, int>();
            foreach (var c in l.Circuits.Values)
            {
                string by = Feeder(c); int at = plan.Index(c.Back); if (at < 0 || by == null) continue;
                if (!first.TryGetValue(by, out int n) || at < n) first[by] = at;
            }
            back.Clear(); foreach (var (id, at) in first) back[id] = at; if (first.Count > 0) order = first.OrderBy(x => x.Value).Select(x => x.Key).ToArray();
        }
        /// <summary>The panel or the engine a circuit gets its current from, or null: the street, a battery, or nothing at all.</summary>
        public static string Feeder(Layout.CircuitDef c) { string by = (c?.FedBy ?? "").Split(' ', ',')[0]; return by == Engine || by.StartsWith("panel_", StringComparison.Ordinal) ? by : null; }
        /// <summary>At the start of a beat: whatever the plan has brought back before it and nobody ever repaired (a jump into the night, a beat a speedrun leaves out) works. Nothing is taken away, and what somebody has switched off since stays off.</summary>
        public void Fill(NightPlan plan, string beat) { int now = plan?.Index(beat) ?? -1; if (now < 0) return; foreach (var (id, at) in back) if (at < now && !Of(id).Ever) Of(id).On = Of(id).Ever = true; }
        /// <summary>He is at a panel before the plan needs it: nobody asked him.</summary>
        public bool Early(string id, NightPlan plan, string beat) { int now = plan?.Index(beat) ?? -1; return now >= 0 && !Of(id).Ever && back.TryGetValue(id, out int at) && now < at; }
        /// <summary>Has this circuit current, as far as a panel decides it? Null: no panel does, the plan alone knows. A circuit the plan brings back later than the first one of the same panel waits for its beat.</summary>
        public bool? Feeds(Layout.CircuitDef c, NightPlan plan, string beat, bool after = false) { string by = Feeder(c); if (by == null || c.Back == null || !back.TryGetValue(by, out int first) || !plan.IsNight(beat)) return null; return On(by) && (plan.Index(c.Back) <= first || plan.Live(c.Id, beat, after)); }
        public IReadOnlyList<string> Order => order; Rec Of(string id) => all.TryGetValue(id, out var r) ? r : all[id] = new Rec { On = Whole(id), Ever = Whole(id) };
        public bool On(string id) => Of(id).On; /** it has worked at least once tonight */ public bool Done(string id) => Of(id).Ever;
        /// <summary>The first panel this one still waits for (the small lamp says so), or null. A panel that has worked once waits for nobody.</summary>
        public string WaitsFor(string id) { if (Of(id).Ever) return null; foreach (var o in order) { if (o == id) return null; if (!Of(o).Ever) return o; } return null; }
        /// <summary>The player has finished the work. False while the panel still waits for another one.</summary>
        public bool Work(string id, string beat) { if (WaitsFor(id) != null) return false; Set(id, true, beat, "player"); return true; }
        /// <summary>A hand switched it off, or took the fuse out.</summary>
        public void Undo(string id, string beat, string who) { var r = Of(id); r.Early = !Of(Engine).Ever; Set(id, false, beat, who); }
        /// <summary>The other machine says so: he stood in front of it, we did not.</summary>
        public void Theirs(string id, bool on, string beat, string who) { if (on) Set(id, true, beat, who); else if (Of(id).On) Undo(id, beat, who); }
        void Set(string id, bool on, string beat, string who) { var r = Of(id); if (on) { r.Ever = true; r.OnIn = Beats.Short(beat); r.Early = false; } else { r.OffIn = Beats.Short(beat); r.OffBy = who; } if (r.On == on) return; r.On = on; Ev.PanelChanged?.Invoke(id, on, who); }
        /// <summary>It was undone in that beat and somebody has made it work again since, whoever, wherever.</summary>
        public bool OnAgain(string id, string undoneIn) { var r = Of(id); return r.On && r.OffIn != null && r.OffIn == Beats.Short(undoneIn); }
        public string OffBy(string id) => Of(id).On ? null : Of(id).OffBy;
        /// <summary>For Setup: the state a beat starts from, without an event.</summary>
        public void Assume(string id, bool on, string beat = null, string who = null) { var r = Of(id); r.On = on; r.Ever |= on; if (beat != null) { if (on) r.OnIn = Beats.Short(beat); else { r.OffIn = Beats.Short(beat); r.OffBy = who; } } }
        /// <summary>What the player undid before the engine ran is as it was (the console fuse, by c4.01). Returns the ids.</summary>
        public List<string> PutBack() { var r = new List<string>(); foreach (var (id, p) in all) if (!p.On && p.Early && p.Ever) r.Add(id); foreach (var id in r) { var p = all[id]; p.On = true; p.Early = false; p.OffIn = p.OffBy = null; Ev.PanelChanged?.Invoke(id, true, "peeky"); } return r; }
    }
}
