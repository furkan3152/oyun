using System;
using System.Collections.Generic;
namespace OneWatching
{
    /// <summary>How the building stands in every beat: doors, grilles, ladders. All of it comes from the steps of layout.json. A mall without steps has no plan: Known is false and every answer is "as by day".</summary>
    public sealed class NightPlan
    {
        readonly Layout l; readonly Dictionary<string, int> at = new(StringComparer.Ordinal); readonly HashSet<string>[] shut, low, opens, folded; readonly int night;
        /// <summary>How far a lowered grille hangs above the floor: a hand.</summary>
        public const float Hand = .1f;
        public NightPlan(Layout layout)
        {
            l = layout; int n = l.Steps.Count; shut = new HashSet<string>[n]; low = new HashSet<string>[n]; opens = new HashSet<string>[n]; folded = new HashSet<string>[n]; night = n;
            for (int i = 0; i < n; i++)
            {
                var s = l.Steps[i]; foreach (var id in Ids(s.Id)) at[id] = i; shut[i] = Real(s.Closed); low[i] = Real(s.Lowered); opens[i] = Real(s.Opens); folded[i] = new HashSet<string>(s.Folded);
                // the night begins when the front shutter is down
                if (night == n) foreach (var d in shut[i]) if (l.Doors.TryGetValue(d, out var def) && def.Exterior && def.HasShutter) night = i;
            }
        }
        HashSet<string> Real(string[] ids) { var r = new HashSet<string>(); foreach (var id in ids) r.Add(l.Real(id)); return r; }
        /// <summary>"c1.03-06" stands for four beats.</summary>
        static IEnumerable<string> Ids(string id)
        {
            yield return id; int dash = id.IndexOf('-'), dot = id.IndexOf('.'); if (dash < 0 || dot < 0 || !int.TryParse(id.Substring(dot + 1, dash - dot - 1), out int a) || !int.TryParse(id.Substring(dash + 1), out int b)) yield break;
            for (int i = a; i <= b; i++) yield return id.Substring(0, dot + 1) + i.ToString("00");
        }
        public bool Known => l.Steps.Count > 0;
        /// <summary>Place of a beat in the story, -1 when the plan does not have it. Long ids and short ids both work; every "end." is the last step.</summary>
        public int Index(string beat) { if (beat == null) return -1; if (at.TryGetValue(Beats.Short(beat), out int i)) return i; return beat.StartsWith("end.", StringComparison.Ordinal) && at.TryGetValue("ending", out i) ? i : -1; }
        public Layout.Step Step(string beat) { int i = Index(beat); return i < 0 ? null : l.Steps[i]; }
        public Layout.Step At(int i) => i >= 0 && i < l.Steps.Count ? l.Steps[i] : null;
        public bool IsNight(string beat) { int i = Index(beat); return i >= 0 && i >= night; }
        /// <summary>Metres a door stands open when the beat begins (after = when it ends: what the beat opens is open then). Null: nothing special, it stands as by day.</summary>
        public float? Gap(string door, string beat, bool after = false)
        {
            int i = Index(beat); if (i < 0) return null; door = l.Real(door); var n = l.Doors.TryGetValue(door, out var d) ? d.Night : null; bool dark = i >= night;
            if (shut[i].Contains(door) || (!after && opens[i].Contains(door))) return dark && n != null ? n.Gap : 0f;
            if (low[i].Contains(door)) return Hand;
            return dark && n != null && n.Gap > 0f ? n.Gap : null;
        }
        /// <summary>A grille somebody has let down again: he gets it up with his hands, it needs neither key nor power.</summary>
        public bool Lowered(string door, string beat) { int i = Index(beat); return i >= 0 && low[i].Contains(l.Real(door)); }
        /// <summary>Is there current on a circuit? By day on all of them. At night on those with a supply of their own, on the others from the beat that brings them back.</summary>
        public bool Live(string circuit, string beat, bool after = false)
        {
            if (!IsNight(beat) || circuit == null || !l.Circuits.TryGetValue(circuit, out var c)) return true; if (c.FedBy == "dead") return false; if (c.Back == null) return true;
            int back = Index(c.Back), i = Index(beat); return back >= 0 && (i > back || after && i == back);
        }
        /// <summary>True while a ladder is still folded up under the ceiling.</summary>
        public bool Folded(string ladder, string beat, bool after = false) { int i = Index(beat); return i >= 0 ? folded[i].Contains(ladder) || (!after && opens[i].Contains(ladder)) : l.Ladders.TryGetValue(ladder, out bool f) && f; }
    }
}
