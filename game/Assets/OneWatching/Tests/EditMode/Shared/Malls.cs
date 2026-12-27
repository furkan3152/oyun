using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using OneWatching.World;
namespace OneWatching.Tests
{
    /// <summary>The malls every rule of the building has to hold in: the one of the game, and a second file when the variable OW_LAYOUT_NEXT names one.</summary>
    static class Malls
    {
        static List<(string name, Layout l)> all;
        public static List<(string name, Layout l)> All { get { if (all != null) return all; all = new() { ("layout", Layout.Load()) }; string p = Environment.GetEnvironmentVariable("OW_LAYOUT_NEXT"); if (!string.IsNullOrEmpty(p) && File.Exists(p)) all.Add(("next", Layout.Load(p))); return all; } }
        public static IEnumerable<(string name, Layout l)> Night => All.Where(m => new NightPlan(m.l).Known);
        /// <summary>Two rooms, a loft with walkways above them, a roof above that, a lift with three stops, two ladders.</summary>
        public static Layout Small => Layout.Parse(@"{ 'version': 2, 'wall_thickness': 0.2, 'storeys': { 'G': { 'y': 0, 'h': 4.4 }, 'F': { 'y': 5, 'h': 4.4 }, 'C': { 'y': 10, 'h': 2.4 }, 'R': { 'y': 13, 'h': 2.4 } },
            'rooms': { 'hall': { 'storey': 'G', 'rect': [0, 0, 20, 10], 'style': 'concourse', 'y': 0, 'h': 4.4 }, 'shop': { 'storey': 'F', 'rect': [0, 0, 10, 10], 'style': 'home', 'y': 5, 'h': 4.4, 'district': 1 }, 'back': { 'storey': 'F', 'rect': [10, 0, 20, 10], 'style': 'service', 'y': 5, 'h': 4.4, 'district': 1 }, 'far': { 'storey': 'G', 'rect': [40, 0, 50, 10], 'style': 'concourse_old', 'y': 0, 'h': 4.4, 'district': 2 },
                         'attic': { 'storey': 'C', 'rect': [0, 0, 20, 10], 'style': 'attic', 'y': 10, 'h': 2.4 }, 'roof': { 'storey': 'R', 'rect': [0, 0, 20, 10], 'style': 'roof', 'y': 13, 'h': 2.4, 'outdoor': true } },
            'walls': [ { 'storey': 'F', 'axis': 'z', 'c': 10, 'a': 0, 'b': 10, 'y0': 5, 'y1': 9.4 } ], 'windows': {}, 'ramps': {}, 'columns': [], 'props': [], 'anchors': {}, 'hide': {}, 'pose': {},
            'blocks': { 'lift_g': { 'storey': 'G', 'rect': [17, 4, 20, 8], 'y0': 0, 'y1': 4.4, 'kind': 'lift' }, 'lift_f': { 'storey': 'F', 'rect': [17, 4, 20, 8], 'y0': 5, 'y1': 9.4, 'kind': 'lift' }, 'lift_c': { 'storey': 'C', 'rect': [17, 4, 20, 8], 'y0': 10, 'y1': 12.4, 'kind': 'lift' } },
            'holes': [ { 'storey': 'C', 'rect': [2, 2, 8, 8], 'kind': 'open_ceiling' }, { 'storey': 'R', 'rect': [2, 2, 8, 8], 'kind': 'skylight' } ], 'walkways': [ { 'rect': [0, 4, 17, 6] }, { 'rect': [12, 0, 13.4, 10] } ],
            'doors': { 'd_lg': { 'storey': 'G', 'pos': [17, 0, 6], 'axis': 'z', 'w': 1.6, 'h': 2.3, 'kind': 'lift' }, 'd_lf': { 'storey': 'F', 'pos': [17, 5, 6], 'axis': 'z', 'w': 1.6, 'h': 2.3, 'kind': 'lift' }, 'd_lc': { 'storey': 'C', 'pos': [17, 10, 6], 'axis': 'z', 'w': 1.6, 'h': 2.0, 'kind': 'lift' }, 'd_back': { 'storey': 'F', 'pos': [10, 5, 8], 'axis': 'z', 'w': 1, 'h': 2.1, 'kind': 'wood' } },
            'links': { 'ladder_up': { 'kind': 'ladder', 'a': { 'storey': 'C', 'pos': [12.7, 10, 5] }, 'b': { 'storey': 'F', 'pos': [12.7, 5, 5] }, 'seconds': 12 }, 'ladder_roof': { 'kind': 'ladder', 'a': { 'storey': 'C', 'pos': [12.7, 10, 9] }, 'b': { 'storey': 'R', 'pos': [12.7, 13, 9] }, 'seconds': 10 },
                         'ride_gf': { 'kind': 'lift', 'a': { 'storey': 'G', 'pos': [16.4, 0, 6] }, 'b': { 'storey': 'F', 'pos': [16.4, 5, 6] }, 'seconds': 14, 'from': 'c3.08', 'doors': ['d_lg', 'd_lf'] }, 'ride_fc': { 'kind': 'lift', 'a': { 'storey': 'F', 'pos': [16.4, 5, 6] }, 'b': { 'storey': 'C', 'pos': [16.4, 10, 6] }, 'seconds': 14, 'from': 'c3.08', 'doors': ['d_lf', 'd_lc'] } },
            'ladders': { 'ladder_up': { 'folded': true }, 'ladder_roof': { 'folded': false } }, 'lifts': { 'lift': { 'shaft': [17, 4, 20, 8], 'stops': [ { 'label': 'G', 'storey': 'G', 'doors': ['d_lg'] }, { 'label': '1', 'storey': 'F', 'doors': ['d_lf'] }, { 'label': '', 'storey': 'C', 'doors': ['d_lc'] } ] } } }".Replace('\'', '"'));
        public static string Asset(string path) => Path.Combine(Application.dataPath, path);
        public static bool On(Solid b, Vector3 p, float e = .05f) => b.Walkable && Mathf.Abs(b.Center.y + b.Size.y / 2 - p.y) < e && Mathf.Abs(b.Center.x - p.x) <= b.Size.x / 2 + .01f && Mathf.Abs(b.Center.z - p.z) <= b.Size.z / 2 + .01f;
        public static bool In(Solid s, Vector3 p) { var q = Quaternion.Inverse(s.Rot) * (p - s.Center); return Mathf.Abs(q.x) < s.Size.x / 2 && Mathf.Abs(q.y) < s.Size.y / 2 && Mathf.Abs(q.z) < s.Size.z / 2; }
    }
}
