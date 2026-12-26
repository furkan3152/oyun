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
        public const string A = "panel_bellamys", B = "panel_arcade", C = "panel_cinema", Engine = "engine", ConsoleFuse = "console_fuse";
        sealed class Rec { public bool On, Ever, Early; public string OnIn, OffIn, OffBy; }
        [JsonProperty] readonly Dictionary<string, Rec> all = new(StringComparer.Ordinal); string[] order = { A, B, C, Engine };
        /// <summary>The order in which the battery takes them, from the circuits of layout.json: each waits for the ones before it.</summary>
        public void UseOrder(Layout l)
        {
            var plan = new NightPlan(l); var first = new Dictionary<string, int>();
            foreach (var c in l.Circuits.Values)
            {
                string by = (c.FedBy ?? "").Split(' ', ',')[0]; int at = plan.Index(c.Back); if (at < 0 || !(by == Engine || by.StartsWith("panel_", StringComparison.Ordinal))) continue;
                if (!first.TryGetValue(by, out int n) || at < n) first[by] = at;
            }
            if (first.Count > 0) order = first.OrderBy(x => x.Value).Select(x => x.Key).ToArray();
        }
        public IReadOnlyList<string> Order => order; Rec Of(string id) => all.TryGetValue(id, out var r) ? r : all[id] = new Rec { On = id == ConsoleFuse, Ever = id == ConsoleFuse };
        public bool On(string id) => Of(id).On; /** it has worked at least once tonight */ public bool Done(string id) => Of(id).Ever;
        /// <summary>The first panel this one still waits for (the small lamp says so), or null. A panel that has worked once waits for nobody.</summary>
        public string WaitsFor(string id) { if (Of(id).Ever) return null; foreach (var o in order) { if (o == id) return null; if (!Of(o).Ever) return o; } return null; }
        /// <summary>The player has finished the work. False while the panel still waits for another one.</summary>
        public bool Work(string id, string beat) { if (WaitsFor(id) != null) return false; Set(id, true, beat, "player"); return true; }
        /// <summary>A hand switched it off, or took the fuse out.</summary>
        public void Undo(string id, string beat, string who) { var r = Of(id); r.Early = !Of(Engine).Ever; Set(id, false, beat, who); }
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
