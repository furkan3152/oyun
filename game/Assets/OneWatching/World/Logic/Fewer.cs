using System;
using UnityEngine;
namespace OneWatching.World
{
    /// <summary>Fewer triangles over the same points, for what is seen from further away. One point after the other falls together with a neighbour, always the one whose loss moves the surface least, until the next would move it further than allowed.
    /// Open edges and the rims of leaves and sheets only get shorter along themselves. No face turns over. A corner takes the place of another only on the same piece of both pictures, so paint and baked light stay where they are; where that cannot be, only patches so small that nobody sees them.
    /// tools/dev/coarse.c does the same for tools/dev/phone_budget.py.</summary>
    public static class Fewer
    {
        struct Quad
        {
            double a, b, c, d, e, f, g, h, i, j; public double W;
            public void Plane(in D3 n, double o, double w) { a += w * n.X * n.X; b += w * n.Y * n.Y; c += w * n.Z * n.Z; d += w * n.X * n.Y; e += w * n.X * n.Z; f += w * n.Y * n.Z; g += w * n.X * o; h += w * n.Y * o; i += w * n.Z * o; j += w * o * o; }
            public double Off(in D3 v) { double r = a * v.X * v.X + b * v.Y * v.Y + c * v.Z * v.Z + 2 * (d * v.X * v.Y + e * v.X * v.Z + f * v.Y * v.Z + g * v.X + h * v.Y + i * v.Z) + j; return W > 0 ? Math.Abs(r) / W : 0; }
            public void Add(in Quad o) { a += o.a; b += o.b; c += o.c; d += o.d; e += o.e; f += o.f; g += o.g; h += o.h; i += o.i; j += o.j; W += o.W; }
        }
        struct D3
        {
            public double X, Y, Z; public D3(double x, double y, double z) { X = x; Y = y; Z = z; } public static D3 operator -(in D3 a, in D3 b) => new(a.X - b.X, a.Y - b.Y, a.Z - b.Z); public static D3 operator *(in D3 a, double k) => new(a.X * k, a.Y * k, a.Z * k); public static double Dot(in D3 a, in D3 b) => a.X * b.X + a.Y * b.Y + a.Z * b.Z; public double Square => X * X + Y * Y + Z * Z;
            public static D3 Side(in D3 a, in D3 b, in D3 c) { var e = b - a; var f = c - a; return new(e.Y * f.Z - e.Z * f.Y, e.Z * f.X - e.X * f.Z, e.X * f.Y - e.Y * f.X); }
        }
        struct Way : IComparable<Way> { public double Cost; public int From, To; public int CompareTo(Way o) => Cost < o.Cost ? -1 : Cost > o.Cost ? 1 : From != o.From ? From.CompareTo(o.From) : To.CompareTo(o.To); }
        struct Edge { public int A, B, Turn, Own; public bool Hem, Seam; public D3 In; }
        /// <summary>A table from numbers to numbers that is emptied, not thrown away.</summary>
        sealed class Map
        {
            ulong[] k = new ulong[1024]; int[] v = new int[1024]; int mask;
            public void Clear(int n) { int m = 16; while (m < n * 2 + 2) m *= 2; if (k.Length < m) { k = new ulong[m]; v = new int[m]; } mask = m - 1; Array.Fill(v, -1, 0, m); }
            public ref int At(ulong key) { int i = (int)((uint)(unchecked(key * 11400714819323198485ul) >> 32) & (uint)mask); while (v[i] >= 0 && k[i] != key) i = (i + 1) & mask; k[i] = key; return ref v[i]; }
        }
        // one set of tables for all: rooms are made ready beside the picture, too
        static readonly object one = new(); static readonly Map map = new(); static int[] up = new int[0], pos = new int[0], wedge = new int[0], start = new int[0], of = new int[0], rim = new int[0], busy = new int[0], into = new int[0], first = new int[0], t = new int[0]; static D3[] at = new D3[0], lo = new D3[0], hi = new D3[0], normal = new D3[0]; static Vector4[] places = new Vector4[0]; static Color32[] tints = new Color32[0]; static Quad[] quads = new Quad[0]; static Way[] ways = new Way[0]; static Edge[] edges = new Edge[0];
        static void Room<T>(ref T[] a, int n) { if (a.Length < n) a = new T[n + n / 2]; }
        static int Root(int i) { while (up[i] != i) i = up[i] = up[up[i]]; return i; }
        static ulong Key(int a, int b) => a < b ? (ulong)(uint)a << 32 | (uint)b : (ulong)(uint)b << 32 | (uint)a;
        static ulong Mix(Vector3 p) { static ulong N(float v) => (ulong)((long)Math.Round(v * 5000.0, MidpointRounding.AwayFromZero) + 1048576) & 2097151; return N(p.x) << 42 | N(p.y) << 21 | N(p.z); }
        /// <param name="u">places in the picture</param> <param name="v">places in the light map</param>
        /// <param name="most">how far the surface may move</param>
        /// <param name="drop">a piece that is smaller than this in every direction is left out</param> <param name="thin">and one that is thinner than this in two directions</param>
        /// <param name="patch">so large may a triangle be that takes a point from another piece of the pictures</param>
        /// <param name="sheet">so far may a large face leave its plane: what hangs flat on a wall stays in front of it</param>
        /// <returns>numbers of the same points; the given list itself if nothing can be saved</returns>
        public static int[] Of(Vector3[] p, Vector3[] n, Vector2[] u, Vector2[] v, Color32[] tint, int[] tris, float most, float drop, float thin, float patch, float sheet)
        {
            if (!(most > 0) || tris.Length < 6) return tris; lock (one) return Work(p, n, u, v, tint, tris, most, drop, thin, patch, sheet);
        }
        static int[] Work(Vector3[] p, Vector3[] n, Vector2[] u, Vector2[] v, Color32[] tint, int[] tris, double most, double drop, double thin, double patch, double sheet)
        {
            // wedges are the points of the mesh, points the places they lie at
            int m = tris.Length, count = 0, np = 0; Room(ref t, m); Room(ref first, m); Room(ref wedge, p.Length); Room(ref pos, m); foreach (int i in tris) wedge[i] = -1; for (int i = 0; i < m; i++) { int q = tris[i]; if (wedge[q] < 0) { wedge[q] = count; first[count++] = q; } }
            Room(ref up, count); Room(ref at, count); Room(ref normal, count); Room(ref places, count); Room(ref tints, count); Room(ref into, count); map.Clear(count);
            for (int i = 0; i < count; i++) { int q = first[i]; ref int k = ref map.At(Mix(p[q])); if (k < 0) { k = np; up[np] = np; at[np++] = new D3(p[q].x, p[q].y, p[q].z); } pos[i] = k; normal[i] = n.Length > 0 ? new D3(n[q].x, n[q].y, n[q].z) : new D3(0, 1, 0); var a = u.Length > 0 ? u[q] : default; var b = v.Length > 0 ? v[q] : default; places[i] = new Vector4(a.x, a.y, b.x, b.y); tints[i] = tint.Length > 0 ? tint[q] : new Color32(255, 255, 255, 255); }
            for (int i = 0; i < m; i += 3) for (int k = 1; k < 3; k++) { int a = Root(pos[wedge[tris[i]]]), b = Root(pos[wedge[tris[i + k]]]); if (a != b) up[Math.Max(a, b)] = Math.Min(a, b); }
            Room(ref lo, np); Room(ref hi, np); for (int i = 0; i < np; i++) { int r = Root(i); var c = at[i]; if (r == i) { lo[r] = hi[r] = c; continue; } var l_ = lo[r]; var h_ = hi[r]; lo[r] = new D3(Math.Min(l_.X, c.X), Math.Min(l_.Y, c.Y), Math.Min(l_.Z, c.Z)); hi[r] = new D3(Math.Max(h_.X, c.X), Math.Max(h_.Y, c.Y), Math.Max(h_.Z, c.Z)); }
            int l = 0; for (int i = 0; i < m; i += 3) { int r = Root(pos[wedge[tris[i]]]); var s = hi[r] - lo[r]; double mid = Math.Max(Math.Min(s.X, s.Y), Math.Min(Math.Max(s.X, s.Y), s.Z)); if (Math.Sqrt(s.Square) < drop || mid < thin) continue; for (int k = 0; k < 3; k++) t[l * 3 + k] = wedge[tris[i + k]]; l++; } int had = l;
            Room(ref quads, np); Array.Clear(quads, 0, np); for (int i = 0; i < l; i++) { int a = pos[t[i * 3]], b = pos[t[i * 3 + 1]], c = pos[t[i * 3 + 2]]; var s = D3.Side(at[a], at[b], at[c]); double w = Math.Sqrt(s.Square); if (w < 1e-14) continue; s *= 1 / w; double o = -D3.Dot(s, at[a]); w /= 2; quads[a].Plane(s, o, w); quads[b].Plane(s, o, w); quads[c].Plane(s, o, w); quads[a].W += w; quads[b].W += w; quads[c].W += w; }
            Room(ref start, np + 1); Room(ref rim, np); Room(ref busy, np); Room(ref of, l * 3); Room(ref ways, l * 6); Room(ref edges, l * 3); double limit = most * most;
            for (int pass = 0; pass < 24 && l > 4; pass++)
            {
                // which triangles meet in each point, and which edges are open
                Array.Clear(start, 0, np + 1); Array.Clear(rim, 0, np); Array.Clear(busy, 0, np); for (int i = 0; i < l * 3; i++) start[pos[t[i]] + 1]++; for (int i = 0; i < np; i++) start[i + 1] += start[i]; for (int i = 0; i < l * 3; i++) { int a = pos[t[i]]; of[start[a] + busy[a]++] = i / 3; } Array.Clear(busy, 0, np);
                int c = 0, ne = 0; map.Clear(l * 3);
                for (int i = 0; i < l * 3; i++)
                {
                    int f = i / 3 * 3, a = pos[t[i]], b = pos[t[f + (i + 1) % 3]], o = pos[t[f + (i + 2) % 3]], x = Math.Min(a, b), y = Math.Max(a, b); ref int e = ref map.At(Key(a, b)); if (e < 0) { e = ne; edges[ne++] = new Edge { A = x, B = y, Hem = true, Own = a < b ? t[i] : t[f + (i + 1) % 3] }; } ref var g = ref edges[e]; g.Turn += a < b ? 1 : -1; if (pass > 0) continue; if (Hue(tints[g.Own], tints[a < b ? t[i] : t[f + (i + 1) % 3]]) > .07) g.Seam = true; // where one paint ends and another begins
                    var d = at[y] - at[x]; var r = at[o] - at[x]; r -= d * (D3.Dot(d, r) / (d.Square + 1e-30)); r *= 1 / (Math.Sqrt(r.Square) + 1e-30); if (g.In.X == 0 && g.In.Y == 0 && g.In.Z == 0) g.In = r; else if (D3.Dot(g.In, r) < .5) g.Hem = false; // all of them lie on the same side of it: the end of a sheet, however many skins it has
                }
                for (int i = 0; i < ne; i++) { ref var g = ref edges[i]; if (g.Turn != 0) { rim[g.A]++; rim[g.B]++; } if (pass == 0 && (g.Hem || g.Turn != 0 || g.Seam)) { double o = -D3.Dot(g.In, at[g.A]), w = (at[g.A] - at[g.B]).Square * 3; quads[g.A].Plane(g.In, o, w); quads[g.B].Plane(g.In, o, w); } }
                for (int i = 0; i < ne; i++) for (int s = 0; s < 2; s++) { int x = s > 0 ? edges[i].B : edges[i].A, y = s > 0 ? edges[i].A : edges[i].B; if (rim[x] > 0 && (edges[i].Turn == 0 || rim[x] != 2)) continue; double e = quads[x].Off(at[y]); if (e <= limit) ways[c++] = new Way { Cost = e, From = x, To = y }; }
                if (c == 0) break; Array.Sort(ways, 0, c); int did = 0; for (int i = 0; i < count; i++) into[i] = i;
                for (int i = 0; i < c; i++)
                {
                    int a = ways[i].From, b = ways[i].To; if (busy[a] > 0 || busy[b] > 0 || !Free(a, b, patch * patch, sheet)) continue;
                    for (int j = start[a]; j < start[a + 1]; j++)
                    {
                        int f = of[j] * 3, k = Corner(f, a), w = t[f + k]; if (into[w] != w) continue; int best = Partner(a, b, w); if (best < 0) best = Kin(a, b, w, into[t[f + (k + 1) % 3]], into[t[f + (k + 2) % 3]]);
                        if (best < 0) { double near = -9; for (int g = start[b]; g < start[b + 1]; g++) for (int h = 0; h < 3; h++) { int r = t[of[g] * 3 + h]; if (pos[r] != b) continue; double s = D3.Dot(normal[r], normal[w]) / Math.Sqrt(normal[r].Square + 1e-30) - 3 * Hue(tints[r], tints[w]); if (s > near) { near = s; best = r; } } } into[w] = best;
                    }
                    quads[b].Add(quads[a]); busy[a] = busy[b] = 1; did++;
                }
                if (did == 0) break; int n_ = 0; for (int i = 0; i < l; i++) { int a = into[t[i * 3]], b = into[t[i * 3 + 1]], d = into[t[i * 3 + 2]]; if (pos[a] == pos[b] || pos[b] == pos[d] || pos[d] == pos[a]) continue; t[n_ * 3] = a; t[n_ * 3 + 1] = b; t[n_ * 3 + 2] = d; n_++; } l = n_; if (did * 50 < l) break;
            }
            if (l * 3 == m && l == had) return tris; var result = new int[l * 3]; for (int i = 0; i < result.Length; i++) result[i] = first[t[i]]; return result;
        }
        /** metres; a face that reaches so far stays in its plane */ const double Large = .8;
        static int Corner(int f, int a) => pos[t[f]] == a ? 0 : pos[t[f + 1]] == a ? 1 : 2;
        /// <summary>May everything that hangs on point a move to point b? No face turns over, and no large one gets a corner that belongs to another piece of the pictures.</summary>
        static bool Free(int a, int b, double patch, double sheet)
        {
            for (int j = start[a]; j < start[a + 1]; j++)
            {
                int f = of[j] * 3, k = Corner(f, a), y = into[t[f + (k + 1) % 3]], z = into[t[f + (k + 2) % 3]]; if (pos[y] == b || pos[z] == b || pos[y] == pos[z] || pos[y] == a || pos[z] == a) continue;
                var o = D3.Side(at[a], at[pos[y]], at[pos[z]]); var u = D3.Side(at[b], at[pos[y]], at[pos[z]]); if (D3.Dot(o, u) <= .3 * Math.Sqrt(o.Square * u.Square)) return false; double size = Math.Sqrt(o.Square) + 1e-30; if (size > .5 && Math.Abs(D3.Dot(o, at[b] - at[a])) > sheet * size && Wide(at[pos[y]] - at[a], at[pos[z]] - at[a]) > Large * Large) return false; if (Partner(a, b, t[f + k]) >= 0 || Kin(a, b, t[f + k], y, z) >= 0) continue; double e = Wide(at[pos[y]] - at[b], at[pos[z]] - at[b]); if (e > patch || e > patch / 16 && Other(b, t[f + k])) return false;
            }
            return true;
        }
        static double Wide(in D3 a, in D3 b) => Math.Max(a.X * a.X, b.X * b.X) + Math.Max(a.Y * a.Y, b.Y * b.Y) + Math.Max(a.Z * a.Z, b.Z * b.Z);
        /// <summary>The wedge of b in a triangle with wedge w of a: there the same piece goes on.</summary>
        static int Partner(int a, int b, int w)
        {
            for (int g = start[a]; g < start[a + 1]; g++) { int f = of[g] * 3; for (int h = 0; h < 3; h++) if (t[f + h] == w) for (int k = 0; k < 3; k++) if (pos[into[t[f + k]]] == b) return into[t[f + k]]; } return -1;
        }
        /// <summary>The wedge of b that is nearly the same: the normal, and in both pictures no further away than a step of this length is in the triangle w y z.</summary>
        static int Kin(int a, int b, int w, int y, int z)
        {
            double way = Math.Sqrt((at[a] - at[b]).Square), len = 0, r0 = 0, r1 = 0, near = 1e9; int best = -1; var pw = places[w];
            for (int s = 0; s < 2; s++) { int o = s > 0 ? z : y; double d = (at[a] - at[pos[o]]).Square; if (d > len) { len = d; Apart(pw, places[o], out double x, out double q); r0 = Math.Sqrt(x / d); r1 = Math.Sqrt(q / d); } }
            for (int g = start[b]; g < start[b + 1]; g++) for (int h = 0; h < 3; h++) { int o = t[of[g] * 3 + h]; if (pos[o] != b) continue; double like = D3.Dot(normal[o], normal[w]); if (like < .5) continue; double hue = Hue(tints[o], tints[w]); if (hue > .07) continue; Apart(pw, places[o], out double x, out double q); x = Math.Sqrt(x); q = Math.Sqrt(q); if (x > 1.6 * r0 * way + .002 || q > 1.6 * r1 * way + .002) continue; double s = x + q + 1 - like + hue; if (s < near) { near = s; best = o; } }
            return best;
        }
        static double Hue(Color32 a, Color32 b) => Math.Max(Math.Abs(root[a.r] - root[b.r]), Math.Max(Math.Abs(root[a.g] - root[b.g]), Math.Abs(root[a.b] - root[b.b]))); /* as the eye takes it: dark paints differ, too */ static readonly double[] root = Roots(); static double[] Roots() { var r = new double[256]; for (int i = 0; i < 256; i++) r[i] = Math.Sqrt(i / 255.0); return r; }
        /// <summary>Has point b nothing of about the colour of wedge w? Where many paints share one material the colour is all that tells them apart.</summary>
        static bool Other(int b, int w) { for (int g = start[b]; g < start[b + 1]; g++) for (int h = 0; h < 3; h++) { int o = t[of[g] * 3 + h]; if (pos[o] == b && Hue(tints[o], tints[w]) <= .07) return false; } return true; }
        static void Apart(in Vector4 a, in Vector4 b, out double u, out double v) { double x = (double)a.x - b.x, y = (double)a.y - b.y, z = (double)a.z - b.z, w = (double)a.w - b.w; u = x * x + y * y; v = z * z + w * w; }
    }
}
