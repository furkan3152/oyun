using System.Collections.Generic;
using UnityEngine;
namespace OneWatching.Minigames
{
    /// <summary>Builds the hardware from code. The player looks along +z, so every front faces -z.</summary>
    public sealed class MeshMaker
    {
        readonly List<Vector3> v = new(), n = new(); readonly List<Vector2> uv = new(); readonly List<int> t = new();
        public int Vertices => v.Count; public IReadOnlyList<Vector3> Points => v; public IReadOnlyList<Vector3> Normals => n; public IReadOnlyList<int> Triangles => t;
        public Mesh Bake(string name) => Bake(new Mesh { name = name });
        public Mesh Bake(Mesh m) { m.Clear(); m.SetVertices(v); m.SetNormals(n); m.SetUVs(0, uv); m.SetTriangles(t, 0); m.RecalculateBounds(); m.RecalculateTangents(); v.Clear(); n.Clear(); uv.Clear(); t.Clear(); return m; }
        int V(Vector3 p, Vector3 nn, Vector2 u) { v.Add(p); n.Add(nn); uv.Add(u); return v.Count - 1; }
        void Tri(int a, int b, int c, Vector3 outward) { var x = Vector3.Cross(v[b] - v[a], v[c] - v[a]); if (x.sqrMagnitude < 1e-16f) return; if (Vector3.Dot(x, outward) < 0) (b, c) = (c, b); t.Add(a); t.Add(b); t.Add(c); }
        static Vector2 Flat(Vector3 p, Vector3 nn) { var a = new Vector3(Mathf.Abs(nn.x), Mathf.Abs(nn.y), Mathf.Abs(nn.z)); return (a.z >= a.x && a.z >= a.y ? new Vector2(p.x, p.y) : a.x >= a.y ? new Vector2(p.z, p.y) : new Vector2(p.x, p.z)) * 4f; }

        /// <summary>A convex polygon whose outside is away from the given inner point.</summary>
        public MeshMaker Poly(Vector3 inside, params Vector3[] p)
        {
            var nn = Vector3.zero; for (int i = 0; i < p.Length; i++) nn += Vector3.Cross(p[i], p[(i + 1) % p.Length]); nn.Normalize(); if (Vector3.Dot(nn, p[0] - inside) < 0) nn = -nn;
            int b = v.Count; foreach (var q in p) V(q, nn, Flat(q, nn)); for (int i = 2; i < p.Length; i++) Tri(b, b + i - 1, b + i, nn); return this;
        }
        /// <summary>A box with worn, chamfered edges: that catch-light is what makes it read as metal or bakelite.</summary>
        public MeshMaker Box(Vector3 c, Vector3 size, float bevel = .002f)
        {
            var h = size * .5f; bevel = Mathf.Min(bevel, Mathf.Min(h.x, Mathf.Min(h.y, h.z)) * .9f); var i = h - Vector3.one * bevel;
            Vector3 P(int ax, int sx, int sy, int sz) => c + new Vector3(sx * (ax == 0 ? h.x : i.x), sy * (ax == 1 ? h.y : i.y), sz * (ax == 2 ? h.z : i.z));
            for (int s = -1; s <= 1; s += 2)
            {
                Poly(c, P(0, s, -1, -1), P(0, s, 1, -1), P(0, s, 1, 1), P(0, s, -1, 1)); Poly(c, P(1, -1, s, -1), P(1, 1, s, -1), P(1, 1, s, 1), P(1, -1, s, 1)); Poly(c, P(2, -1, -1, s), P(2, 1, -1, s), P(2, 1, 1, s), P(2, -1, 1, s));
                for (int q = -1; q <= 1; q += 2) { Poly(c, P(0, s, q, -1), P(0, s, q, 1), P(1, s, q, 1), P(1, s, q, -1)); Poly(c, P(0, s, -1, q), P(0, s, 1, q), P(2, s, 1, q), P(2, s, -1, q)); Poly(c, P(1, -1, s, q), P(1, 1, s, q), P(2, 1, s, q), P(2, -1, s, q)); for (int w = -1; w <= 1; w += 2) Poly(c, P(0, s, q, w), P(1, s, q, w), P(2, s, q, w)); }
            }
            return this;
        }
        /// <summary>Turned part around the z axis. Profile points are (radius, z), from the front to the back. A range below a full circle gets closed ends.</summary>
        public MeshMaker Lathe(Vector3 c, int seg, float from, float to, params Vector2[] prof)
        {
            bool full = to - from > 359.9f;
            for (int k = 1; k < prof.Length; k++)
            {
                Vector2 a = prof[k - 1], b = prof[k], d = b - a; if (d.sqrMagnitude < 1e-12f) continue; var nn = new Vector2(d.y, -d.x).normalized; int s = v.Count;
                for (int i = 0; i <= seg; i++) { float g = Mathf.Deg2Rad * Mathf.Lerp(from, to, i / (float)seg), co = Mathf.Cos(g), si = Mathf.Sin(g); var o = new Vector3(co * nn.x, si * nn.x, nn.y); V(c + new Vector3(co * a.x, si * a.x, a.y), o, new Vector2(i / (float)seg * 4, a.y * 4 + a.x * 4)); V(c + new Vector3(co * b.x, si * b.x, b.y), o, new Vector2(i / (float)seg * 4, b.y * 4 + b.x * 4)); }
                for (int i = 0; i < seg; i++) { int q = s + i * 2; Tri(q, q + 1, q + 3, n[q]); Tri(q, q + 3, q + 2, n[q]); }
            }
            if (!full) for (int e = 0; e < 2; e++)
                {
                    float g = Mathf.Deg2Rad * (e == 0 ? from : to), co = Mathf.Cos(g), si = Mathf.Sin(g); var o = new Vector3(si, -co, 0) * (e == 0 ? 1 : -1); float z0 = float.MaxValue, z1 = float.MinValue; foreach (var p in prof) { z0 = Mathf.Min(z0, p.y); z1 = Mathf.Max(z1, p.y); }
                    int m = V(c + new Vector3(0, 0, (z0 + z1) * .5f), o, Vector2.zero), s = v.Count; foreach (var p in prof) V(c + new Vector3(co * p.x, si * p.x, p.y), o, p * 4); for (int i = 1; i < prof.Length; i++) Tri(m, s + i - 1, s + i, o);
                }
            return this;
        }
        /// <summary>A round layer with something bitten out of it. Seen from the point c each edge point is reached by a straight line; profile = (distance from the axis, near z, far z).
        /// Walls along bitten edges go to the other maker, because the inside has another colour than the crust.</summary>
        public MeshMaker Bitten(Vector2 c, Vector2[] edge, bool[] cut, Vector3[] profile, MeshMaker inner)
        {
            Vector2 Z(float d) { for (int i = 1; i < profile.Length; i++) if (d <= profile[i].x) { float k = Mathf.Clamp01((d - profile[i - 1].x) / Mathf.Max(1e-5f, profile[i].x - profile[i - 1].x)); return new Vector2(Mathf.Lerp(profile[i - 1].y, profile[i].y, k), Mathf.Lerp(profile[i - 1].z, profile[i].z, k)); } var q = profile[profile.Length - 1]; return new Vector2(q.y, q.z); }
            const int Rings = 7; int count = edge.Length;
            for (int face = 0; face < 2; face++)
            {
                int s = v.Count; for (int r = 0; r <= Rings; r++) for (int i = 0; i < count; i++)
                    {
                        float f = r / (float)Rings; f = 1 - (1 - f) * (1 - f); var p = c + (edge[i] - c) * f; float d = p.magnitude; Vector2 z = Z(d), z2 = Z(d + .002f), z1 = Z(Mathf.Max(0, d - .002f)); float slope = face == 0 ? (z2.x - z1.x) / .004f : (z1.y - z2.y) / .004f; var o = d > 1e-4f ? p / d : Vector2.zero;
                        V(new Vector3(p.x, p.y, face == 0 ? z.x : z.y), new Vector3(o.x * slope, o.y * slope, face == 0 ? -1 : 1).normalized, p * 8);
                    }
                for (int r = 0; r < Rings; r++) for (int i = 0; i < count; i++) { int a = s + r * count + i, b = s + r * count + (i + 1) % count, u = a + count, w = b + count; var o = face == 0 ? Vector3.back : Vector3.forward; Tri(a, b, w, o); Tri(a, w, u, o); }
            }
            for (int i = 0; i < count; i++)
            {
                int j = (i + 1) % count; Vector2 a = edge[i], b = edge[j], za = Z(a.magnitude), zb = Z(b.magnitude); var o = new Vector3(b.y - a.y, a.x - b.x, 0).normalized; if (Vector3.Dot(o, (Vector3)((a + b) * .5f - c)) < 0) o = -o; var m = cut[i] || cut[j] ? inner ?? this : this;
                int q = m.V(new Vector3(a.x, a.y, za.x), o, new Vector2(i, 0)); m.V(new Vector3(b.x, b.y, zb.x), o, new Vector2(i + 1, 0)); m.V(new Vector3(b.x, b.y, zb.y), o, new Vector2(i + 1, 1)); m.V(new Vector3(a.x, a.y, za.y), o, new Vector2(i, 1)); m.Tri(q, q + 1, q + 2, o); m.Tri(q, q + 2, q + 3, o);
            }
            return this;
        }
        /// <summary>A sesame seed lying on the bun, pointing along the given direction.</summary>
        public MeshMaker Seed(Vector3 c, Vector2 along) { along = along.normalized; var x = new Vector3(along.x, along.y, 0) * .0034f; var y = new Vector3(-along.y, along.x, 0) * .0017f; var top = new Vector3(0, 0, -.0013f); for (int i = 0; i < 6; i++) { float a = i * 60 * Mathf.Deg2Rad, b = a + 60 * Mathf.Deg2Rad; Poly(c + Vector3.forward * .01f, c + top, c + x * Mathf.Cos(a) + y * Mathf.Sin(a), c + x * Mathf.Cos(b) + y * Mathf.Sin(b)); } return this; }
        public MeshMaker Rod(Vector3 c, float r, float len, float bevel = .001f, int seg = 20) => Lathe(c, seg, 0, 360, new Vector2(0, -len / 2), new Vector2(r - bevel, -len / 2), new Vector2(r, -len / 2 + bevel), new Vector2(r, len / 2 - bevel), new Vector2(r - bevel, len / 2), new Vector2(0, len / 2));
        public MeshMaker Ring(Vector3 c, float R, float r, int seg = 40, int sides = 10)
        {
            int s = v.Count; for (int i = 0; i <= seg; i++) { float a = i * Mathf.PI * 2 / seg; var o = new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0); for (int k = 0; k <= sides; k++) { float b = k * Mathf.PI * 2 / sides; var nn = o * Mathf.Cos(b) + Vector3.forward * Mathf.Sin(b); V(c + o * R + nn * r, nn, new Vector2(i * 6f / seg, k / (float)sides)); } }
            for (int i = 0; i < seg; i++) for (int k = 0; k < sides; k++) { int q = s + i * (sides + 1) + k, w = q + sides + 1; Tri(q, q + 1, w + 1, n[q] + n[w + 1]); Tri(q, w + 1, w, n[q] + n[w + 1]); } return this;
        }
        /// <summary>A flat printed arc facing the player. Angles in degrees, counter-clockwise from +x.</summary>
        public MeshMaker Arc(Vector3 c, float r0, float r1, float a0, float a1, int seg = 24)
        {
            int s = v.Count; for (int i = 0; i <= seg; i++) { float g = Mathf.Deg2Rad * Mathf.Lerp(a0, a1, i / (float)seg); var d = new Vector3(Mathf.Cos(g), Mathf.Sin(g), 0); V(c + d * r0, Vector3.back, new Vector2(i / (float)seg, 0)); V(c + d * r1, Vector3.back, new Vector2(i / (float)seg, 1)); }
            for (int i = 0; i < seg; i++) { int q = s + i * 2; Tri(q, q + 1, q + 3, Vector3.back); Tri(q, q + 3, q + 2, Vector3.back); } return this;
        }
        public MeshMaker Quad(Vector3 c, float w, float h, float turn = 0) { float a = turn * Mathf.Deg2Rad; var x = new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0) * w * .5f; var y = new Vector3(-Mathf.Sin(a), Mathf.Cos(a), 0) * h * .5f; int s = v.Count; V(c - x - y, Vector3.back, new(0, 0)); V(c - x + y, Vector3.back, new(0, 1)); V(c + x + y, Vector3.back, new(1, 1)); V(c + x - y, Vector3.back, new(1, 0)); Tri(s, s + 1, s + 2, Vector3.back); Tri(s, s + 2, s + 3, Vector3.back); return this; }
        /// <summary>One cell of a curved surface with a picture stretched over all of it.</summary>
        public MeshMaker Patch(System.Func<float, float, Vector3> f, int x, int y, int nx, int ny)
        {
            int s = v.Count; for (int j = 0; j < 2; j++) for (int i = 0; i < 2; i++) { float a = (x + i) / (float)nx, b = (y + j) / (float)ny; V(f(a, b), Vector3.back, new Vector2(a, b)); } Tri(s, s + 1, s + 3, Vector3.back); Tri(s, s + 3, s + 2, Vector3.back); return this;
        }
        /// <summary>Eight tags that differ in shape, not in colour: disc, square, triangle, cross, ring, two bars, star, half disc.</summary>
        public MeshMaker Symbol(Vector3 c, float r, int id)
        {
            switch (id & 7)
            {
                case 0: return Arc(c, 0, r, 0, 360, 28); case 1: return Quad(c, r * 1.7f, r * 1.7f); case 2: return Arc(c - Vector3.up * r * .2f, 0, r * 1.15f, 90, 450, 3); case 3: return Quad(c, r * 2.1f, r * .62f).Quad(c, r * .62f, r * 2.1f);
                case 4: return Arc(c, r * .58f, r, 0, 360, 28); case 5: return Quad(c + Vector3.up * r * .5f, r * 1.9f, r * .55f).Quad(c - Vector3.up * r * .5f, r * 1.9f, r * .55f); case 6: return Quad(c, r * 2.2f, r * .42f).Quad(c, r * 2.2f, r * .42f, 60).Quad(c, r * 2.2f, r * .42f, 120); default: return Arc(c - Vector3.up * r * .4f, 0, r * 1.1f, 0, 180, 18);
            }
        }
    }

    /// <summary>A cable or a strip of film that is redrawn every frame without garbage.</summary>
    public sealed class Cable
    {
        readonly Vector3[] v, n; readonly Vector2[] uv; readonly int sides; public readonly Vector3[] P; public readonly Mesh Mesh; readonly float r, tile;
        public Cable(int points, int sides, float radius, float tile)
        {
            this.sides = sides; r = radius; this.tile = tile; P = new Vector3[points]; int w = sides + 1; v = new Vector3[points * w]; n = new Vector3[v.Length]; uv = new Vector2[v.Length]; var t = new int[(points - 1) * sides * 6]; int k = 0;
            for (int i = 0; i < points - 1; i++) for (int s = 0; s < sides; s++) { int a = i * w + s; t[k++] = a; t[k++] = a + 1; t[k++] = a + w + 1; t[k++] = a; t[k++] = a + w + 1; t[k++] = a + w; }
            Mesh = new Mesh { name = "cable" }; Mesh.MarkDynamic(); Mesh.SetVertices(v); Mesh.SetNormals(n); Mesh.SetUVs(0, uv); Mesh.SetTriangles(t, 0); Mesh.bounds = new Bounds(Vector3.zero, Vector3.one * 2);
        }
        public void Bezier(Vector3 a, Vector3 b, Vector3 c, Vector3 d) { for (int i = 0; i < P.Length; i++) { float t = i / (P.Length - 1f), u = 1 - t; P[i] = u * u * u * a + 3 * u * u * t * b + 3 * u * t * t * c + t * t * t * d; } }
        public void Upload()
        {
            int w = sides + 1; float len = 0; var side = Vector3.forward;
            for (int i = 0; i < P.Length; i++)
            {
                var d = P[Mathf.Min(P.Length - 1, i + 1)] - P[Mathf.Max(0, i - 1)]; d = d.sqrMagnitude < 1e-10f ? Vector3.right : d.normalized; if (i > 0) len += Vector3.Distance(P[i], P[i - 1]); var x = Vector3.Cross(d, Mathf.Abs(d.z) > .95f ? Vector3.up : side).normalized; var y = Vector3.Cross(d, x);
                for (int s = 0; s <= sides; s++) { float a = s * Mathf.PI * 2 / sides; var nn = x * Mathf.Cos(a) + y * Mathf.Sin(a); int k = i * w + s; v[k] = P[i] + nn * r; n[k] = nn; uv[k] = new Vector2(s / (float)sides, len * tile); }
            }
            Mesh.SetVertices(v); Mesh.SetNormals(n); Mesh.SetUVs(0, uv);
        }
        /// <summary>For the tests: outward facing triangles of the first segment.</summary>
        public Vector3 Vertex(int i) => v[i];
    }
}
