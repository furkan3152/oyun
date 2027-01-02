using System;
using System.Collections.Generic;
using UnityEngine;
namespace OneWatching.World
{
    /// <summary>Fewer triangles over the same points, for what only throws a shadow. Of everything in one small cube only the outermost corner stays, and each side keeps its own point there, so edges stay closed.
    /// Every connected piece is looked at by itself: a rail or a cable that would fall together takes a finer step, or stays as it is, and so does a piece with a large face that would leave its plane and lie in its own shadow. Nothing gets lost but what is smaller than the step in every direction: a screw, a button.
    /// Not for the picture: sheets that lie a millimetre in front of a board would disappear behind it.</summary>
    public static class Coarse
    {
        /** a piece may lose no more of its surface than this */ const float Keep = .8f;
        static int[] up = new int[0]; static readonly Dictionary<Vector3, int> same = new(); static readonly Dictionary<Vector3Int, int> corner = new(); static readonly Dictionary<long, int> near = new(); static int[] cube = new int[0], side = new int[0]; static readonly List<int> used = new(), outer = new(), best = new(); static readonly HashSet<(int, int, int)> once = new(); static readonly List<int> left = new();
        /// <param name="drop">what is smaller than this in every direction is left out; never less than the step</param>
        /// <param name="plane">how far a large face may leave its plane; 0: a tenth of the step</param>
        /// <param name="thin">a piece that is thinner than this in two directions is left out, however long it is: a wire that would be less than a point of the picture wide</param>
        /// <returns>numbers of the same points; the given list itself if nothing can be saved</returns>
        public static int[] Less(Vector3[] p, Vector3[] n, int[] tris, float step, float drop = 0, float plane = 0, float thin = 0)
        {
            if (!(step > 0) || tris.Length == 0) return tris; lock (corner) return Work(p, n, tris, step, drop, plane, thin); // rooms are made ready beside the picture, too, and there is one set of tables
        }
        static int[] Work(Vector3[] p, Vector3[] n, int[] tris, float step, float drop, float plane, float thin)
        {
            if (up.Length < p.Length) up = new int[p.Length * 2]; for (int i = 0; i < p.Length; i++) up[i] = i; same.Clear(); foreach (int i in tris) if (same.TryGetValue(p[i], out int o)) Join(i, o); else same[p[i]] = i; for (int i = 0; i < tris.Length; i += 3) { Join(tris[i], tris[i + 1]); Join(tris[i], tris[i + 2]); }
            var pieces = new Dictionary<int, List<int>>(); for (int i = 0; i < tris.Length; i += 3) { int r = Root(tris[i]); if (!pieces.TryGetValue(r, out var l)) pieces[r] = l = new(); l.Add(tris[i]); l.Add(tris[i + 1]); l.Add(tris[i + 2]); }
            var all = new List<int>(tris.Length); foreach (var piece in pieces.Values)
            {
                bool done = false; Vector3 lo = p[piece[0]], hi = lo; foreach (int i in piece) { lo = Vector3.Min(lo, p[i]); hi = Vector3.Max(hi, p[i]); } if ((hi - lo).magnitude < Mathf.Max(step, drop) || Middle(hi - lo) < thin) continue; /* a box has nothing to give */ if (piece.Count > 36) { float whole = Area(p, piece) * Keep; for (float s = step; s > step * .05f && !done; s /= 2) { done = Join(p, n, piece, s, plane > 0 ? plane : s * .1f) && left.Count < piece.Count && Area(p, left) >= whole; } }
                all.AddRange(done ? left : piece);
            }
            return all.Count < tris.Length ? all.ToArray() : tris;
        }
        static float Middle(Vector3 v) => Mathf.Max(Mathf.Min(v.x, v.y), Mathf.Min(Mathf.Max(v.x, v.y), v.z));
        static bool Join(Vector3[] p, Vector3[] n, List<int> piece, float step, float most)
        {
            corner.Clear(); near.Clear(); once.Clear(); left.Clear(); used.Clear(); outer.Clear(); best.Clear(); if (cube.Length < p.Length) { cube = new int[p.Length * 2]; side = new int[p.Length * 2]; } var mid = Vector3.zero; foreach (int i in piece) { mid += p[i]; cube[i] = -1; } mid /= piece.Count; foreach (int i in piece) if (cube[i] < 0) { cube[i] = 0; used.Add(i); }
            foreach (int i in used) { var c = Vector3Int.FloorToInt(p[i] / step); if (!corner.TryGetValue(c, out int k)) { corner[c] = k = outer.Count; outer.Add(i); } else if ((p[i] - mid).sqrMagnitude > (p[outer[k]] - mid).sqrMagnitude + 1e-9f) outer[k] = i; cube[i] = k; }
            foreach (int i in used)
            {
                var v = n.Length > 0 ? n[i] : Vector3.up; int dir = (Mathf.RoundToInt(v.x) + 1) * 9 + (Mathf.RoundToInt(v.y) + 1) * 3 + Mathf.RoundToInt(v.z) + 1;
                long key = (long)cube[i] << 8 | (uint)dir; var to = p[outer[cube[i]]]; if (!near.TryGetValue(key, out int k)) { near[key] = k = best.Count; best.Add(i); } else if ((p[i] - to).sqrMagnitude < (p[best[k]] - to).sqrMagnitude) best[k] = i; side[i] = k;
            }
            for (int i = 0; i < piece.Count; i += 3) { int a = piece[i], b = piece[i + 1], c = piece[i + 2]; if (cube[a] == cube[b] || cube[b] == cube[c] || cube[c] == cube[a]) continue; int x = best[side[a]], y = best[side[b]], z = best[side[c]]; var e = p[b] - p[a]; var f = p[c] - p[a]; if (Mathf.Max(e.sqrMagnitude, f.sqrMagnitude) > 36 * step * step && Wide(e, f) > step) { var up = Vector3.Cross(e, f).normalized; if (Mathf.Abs(Vector3.Dot(p[x] - p[a], up)) > most || Mathf.Abs(Vector3.Dot(p[y] - p[a], up)) > most || Mathf.Abs(Vector3.Dot(p[z] - p[a], up)) > most) return false; } if (!once.Add(x < y && x < z ? (x, y, z) : y < z && y < x ? (y, z, x) : (z, x, y))) continue; left.Add(x); left.Add(y); left.Add(z); }
            return true;
        }
        /** how wide a triangle is across its longest side: the side of a rod may turn, a sheet may not */ static float Wide(Vector3 e, Vector3 f) => Vector3.Cross(e, f).magnitude / Mathf.Sqrt(Mathf.Max((f - e).sqrMagnitude, e.sqrMagnitude, f.sqrMagnitude));
        static int Root(int i) { while (up[i] != i) i = up[i] = up[up[i]]; return i; } static void Join(int a, int b) { a = Root(a); b = Root(b); if (a != b) up[Mathf.Max(a, b)] = Mathf.Min(a, b); }
        public static float Area(Vector3[] p, IReadOnlyList<int> t) { double sum = 0; for (int i = 0; i < t.Count; i += 3) sum += Vector3.Cross(p[t[i + 1]] - p[t[i]], p[t[i + 2]] - p[t[i]]).magnitude; return (float)(sum / 2); }
    }
}
