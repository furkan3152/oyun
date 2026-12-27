using System;
using System.Collections.Generic;
using UnityEngine;
namespace OneWatching.World
{
    /// <summary>Fewer triangles over the same points, for what is far away and for shadows. Of everything in one small cube only the outermost corner stays; each side, colour and piece of the picture keeps its own point there, so edges stay closed and nothing gets a foreign colour.
    /// Every connected piece is looked at by itself: a rail or a cable that would fall together takes a finer step, or stays as it is. So nothing gets lost but what is smaller than the step in every direction: a screw, a button.</summary>
    public static class Coarse
    {
        /** a piece may lose no more of its surface than this */ const float Keep = .8f;
        static int[] up = new int[0]; static readonly Dictionary<Vector3, int> same = new(); static readonly Dictionary<Vector3Int, int> corner = new(); static readonly Dictionary<(Vector3Int, (int, int, int, int)), int> near = new(); static readonly HashSet<(int, int, int)> once = new(); static readonly List<int> left = new();
        /// <param name="look">does the point also carry picture and colour? For shadows it does not.</param>
        /// <returns>numbers of the same points; the given list itself if nothing can be saved</returns>
        public static int[] Less(Vector3[] p, Vector3[] n, Vector2[] uv, Color32[] tint, int[] tris, float step, bool look)
        {
            if (!(step > 0) || tris.Length == 0) return tris; if (up.Length < p.Length) up = new int[p.Length * 2]; for (int i = 0; i < p.Length; i++) up[i] = i; same.Clear(); foreach (int i in tris) if (same.TryGetValue(p[i], out int o)) Join(i, o); else same[p[i]] = i; for (int i = 0; i < tris.Length; i += 3) { Join(tris[i], tris[i + 1]); Join(tris[i], tris[i + 2]); }
            var pieces = new Dictionary<int, List<int>>(); for (int i = 0; i < tris.Length; i += 3) { int r = Root(tris[i]); if (!pieces.TryGetValue(r, out var l)) pieces[r] = l = new(); l.Add(tris[i]); l.Add(tris[i + 1]); l.Add(tris[i + 2]); }
            var all = new List<int>(tris.Length); foreach (var piece in pieces.Values)
            {
                bool done = false; Vector3 lo = p[piece[0]], hi = lo; foreach (int i in piece) { lo = Vector3.Min(lo, p[i]); hi = Vector3.Max(hi, p[i]); } if ((hi - lo).magnitude < step) continue; if (piece.Count >= 12) { float whole = Area(p, piece) * Keep; for (float s = step; s > step * .2f && !done; s /= 2) { Join(p, n, uv, tint, piece, s, look); done = left.Count < piece.Count && Area(p, left) >= whole; } }
                all.AddRange(done ? left : piece);
            }
            return all.Count < tris.Length ? all.ToArray() : tris;
        }
        static void Join(Vector3[] p, Vector3[] n, Vector2[] uv, Color32[] tint, List<int> piece, float step, bool look)
        {
            corner.Clear(); near.Clear(); once.Clear(); left.Clear(); var mid = Vector3.zero; foreach (int i in piece) mid += p[i]; mid /= piece.Count;
            foreach (int i in piece) { var c = Cube(p[i], step); if (!corner.TryGetValue(c, out int k) || (p[i] - mid).sqrMagnitude > (p[k] - mid).sqrMagnitude + 1e-9f) corner[c] = i; }
            (Vector3Int, (int, int, int, int)) Key(int i) { var v = n.Length > 0 ? n[i] : Vector3.up; var u = look && uv.Length > 0 ? uv[i] : default; var t = look && tint.Length > 0 ? tint[i] : default; return (Cube(p[i], step), (Mathf.RoundToInt(v.x) * 9 + Mathf.RoundToInt(v.y) * 3 + Mathf.RoundToInt(v.z), Mathf.FloorToInt(u.x * 32), Mathf.FloorToInt(u.y * 32), t.r | t.g << 8 | t.b << 16 | t.a << 24)); }
            foreach (int i in piece) { var k = Key(i); var to = p[corner[k.Item1]]; if (!near.TryGetValue(k, out int was) || (p[i] - to).sqrMagnitude < (p[was] - to).sqrMagnitude) near[k] = i; }
            for (int i = 0; i < piece.Count; i += 3) { var a = Key(piece[i]); var b = Key(piece[i + 1]); var c = Key(piece[i + 2]); if (a.Item1 == b.Item1 || b.Item1 == c.Item1 || c.Item1 == a.Item1) continue; int x = near[a], y = near[b], z = near[c]; if (!once.Add(x < y && x < z ? (x, y, z) : y < z && y < x ? (y, z, x) : (z, x, y))) continue; left.Add(x); left.Add(y); left.Add(z); }
        }
        static Vector3Int Cube(Vector3 v, float step) => Vector3Int.FloorToInt(v / step);
        static int Root(int i) { while (up[i] != i) i = up[i] = up[up[i]]; return i; } static void Join(int a, int b) { a = Root(a); b = Root(b); if (a != b) up[Mathf.Max(a, b)] = Mathf.Min(a, b); }
        public static float Area(Vector3[] p, IReadOnlyList<int> t) { double sum = 0; for (int i = 0; i < t.Count; i += 3) sum += Vector3.Cross(p[t[i + 1]] - p[t[i]], p[t[i + 2]] - p[t[i]]).magnitude; return (float)(sum / 2); }
    }
}
