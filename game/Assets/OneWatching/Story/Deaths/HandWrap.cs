using System;
using System.Collections.Generic;
using UnityEngine;
namespace OneWatching
{
    /// <summary>
    /// A second skin over a hand, cut out of the first along clean lines: the bandage, and the palm that is open under it. Nothing here asks the engine for anything,
    /// so it can be run and looked at without it.
    /// </summary>
    static class HandWrap
    {
        public sealed class Sheet { public Vector3[] V, N; public BoneWeight[] W; public Vector2[] Uv; public int[] T; }
        /// <summary>The hand in the space of its mesh: wrist, the way to the knuckles, out of its back, to the thumb. Unit = one metre in that space.</summary>
        public struct Axes
        {
            public Vector3 Wrist, Along, Back, Thumb; public float Knuckle, Unit;
            public static Axes Of(Vector3 wrist, Vector3 middle, Vector3 index, Vector3 ring, float unit)
            {
                var a = new Axes { Wrist = wrist, Along = (middle - wrist).normalized, Knuckle = (middle - wrist).magnitude, Unit = unit }; var t = index - ring; t -= a.Along * Vector3.Dot(t, a.Along); a.Thumb = t.normalized; a.Back = Vector3.Cross(a.Thumb, a.Along).normalized; return a; // a right hand
            }
            /** x to the thumb, y out of the back, z to the knuckles; metres */ public Vector3 In(Vector3 p) { p -= Wrist; return new Vector3(Vector3.Dot(p, Thumb), Vector3.Dot(p, Back), Vector3.Dot(p, Along)) / Unit; } public Vector3 Turn(Vector3 n) => new(Vector3.Dot(n, Thumb), Vector3.Dot(n, Back), Vector3.Dot(n, Along));
        }

        /** the bandage: from here on the wrist to just below the knuckles, metres */ public const float From = -.042f, Round = .215f; public static float To(in Axes a) => a.Knuckle / a.Unit * .86f; /** the open palm, metres */ public const float PalmWide = .11f, PalmLong = .13f, PalmFrom = -.012f;

        /// <param name="hand">for each corner, how much of it belongs to the hand and the wrist</param><param name="thumb">and to the thumb</param><param name="until">metres from the wrist: a bandage that has come off ends early</param>
        public static Sheet Bandage(in Axes a, Vector3[] v, Vector3[] n, BoneWeight[] w, float[] hand, float[] thumb, int[] tris, float until, float lift = .0021f)
        {
            var f = new float[v.Length]; var c = Vector2.zero; int many = 0; for (int i = 0; i < v.Length; i++)
            {
                var p = a.In(v[i]); float wave = .0016f * Mathf.Sin(p.x * 160f + p.y * 90f), edge = Mathf.Min(p.z - From + wave, until - p.z + wave + .0045f * Mathf.Sign(p.x) * Mathf.Min(1f, Mathf.Abs(p.x) / .03f)); f[i] = hand[i] < .3f && thumb[i] < .3f ? -1f : Mathf.Min(edge, (.46f - thumb[i]) * .03f); if (f[i] > 0f) { c += new Vector2(p.x, p.y); many++; }
            }
            if (many == 0) return null; c /= many; var s = Cut(a, v, n, w, f, tris, lift, true, out var ends); if (s == null) return null; float to = To(a);
            Project(s, a, p => new Vector2(Mathf.Atan2(p.x - c.x, -(p.y - c.y)) / (2f * Mathf.PI) + .5f, (p.z - From) / (to - From)), true); return s;
        }
        /// <summary>The inside of the hand, for what is on it.</summary>
        public static Sheet Palm(in Axes a, Vector3[] v, Vector3[] n, BoneWeight[] w, float[] hand, float[] thumb, int[] tris)
        {
            var f = new float[v.Length]; for (int i = 0; i < v.Length; i++) { var p = a.In(v[i]); f[i] = hand[i] + thumb[i] < .5f ? -1f : Mathf.Min(-a.Turn(n[i]).y - .12f, Mathf.Min(Mathf.Min(p.z - PalmFrom, PalmFrom + PalmLong - p.z), PalmWide * .5f - Mathf.Abs(p.x)) * 20f); }
            var s = Cut(a, v, n, w, f, tris, .00045f, false, out _); if (s != null) Project(s, a, p => new Vector2(p.x / PalmWide + .5f, (p.z - PalmFrom) / PalmLong), false); return s;
        }

        static Sheet Cut(in Axes a, Vector3[] v, Vector3[] n, BoneWeight[] w, float[] f, int[] tris, float lift, bool rim, out int ends)
        {
            var P = new List<Vector3>(); var N = new List<Vector3>(); var W = new List<BoneWeight>(); var T = new List<int>(); var known = new Dictionary<long, int>(); var line = new List<(int a, int b)>(); float up = lift * a.Unit; var one = new int[4]; ends = 0;
            int Corner(int i) { long k = i; if (known.TryGetValue(k, out int x)) return x; P.Add(v[i] + n[i] * up); N.Add(n[i]); W.Add(w[i]); return known[k] = P.Count - 1; }
            int Between(int i, int j) { if (i > j) (i, j) = (j, i); long k = ((long)(i + 1) << 32) | (uint)j; if (known.TryGetValue(k, out int x)) return x; float t = f[i] / (f[i] - f[j]); var m = Vector3.Lerp(n[i], n[j], t).normalized; P.Add(Vector3.Lerp(v[i], v[j], t) + m * up); N.Add(m); W.Add(Mix(w[i], w[j], t)); return known[k] = P.Count - 1; }
            for (int t = 0; t + 2 < tris.Length; t += 3)
            {
                int m = 0, from = -1, to = -1; for (int e = 0; e < 3; e++) { int i = tris[t + e], j = tris[t + (e + 1) % 3]; bool x = f[i] > 0f, y = f[j] > 0f; if (x) one[m++] = Corner(i); if (x == y) continue; int cut = one[m++] = Between(i, j); if (x) from = cut; else to = cut; } if (m < 3) continue;
                T.Add(one[0]); T.Add(one[1]); T.Add(one[2]); if (m == 4) { T.Add(one[0]); T.Add(one[2]); T.Add(one[3]); } if (from >= 0 && to >= 0) line.Add((from, to));
            }
            if (T.Count == 0) return null; ends = line.Count; if (rim)
            {
                // cloth has an edge: from the outside down to the skin
                var low = new Dictionary<int, (int o, int i)>(); (int o, int i) Edge(int i) { if (low.TryGetValue(i, out var x)) return x; P.Add(P[i]); N.Add(N[i]); W.Add(W[i]); P.Add(P[i] - N[i] * (up * 1.25f)); N.Add(N[i]); W.Add(W[i]); return low[i] = (P.Count - 2, P.Count - 1); }
                foreach (var (x, y) in line) { var p = Edge(x); var q = Edge(y); T.Add(p.o); T.Add(p.i); T.Add(q.o); T.Add(q.o); T.Add(p.i); T.Add(q.i); }
            }
            return new Sheet { V = P.ToArray(), N = N.ToArray(), W = W.ToArray(), T = T.ToArray() };
        }
        /// <summary>Where each corner lies on the cloth. A turn round the hand ends where it began: there the corners are doubled.</summary>
        static void Project(Sheet s, Axes a, Func<Vector3, Vector2> on, bool round)
        {
            var uv = new List<Vector2>(s.V.Length); foreach (var p in s.V) uv.Add(on(a.In(p))); if (round)
            {
                var v = new List<Vector3>(s.V); var n = new List<Vector3>(s.N); var w = new List<BoneWeight>(s.W); var twin = new Dictionary<int, int>(); int[] t = s.T; for (int i = 0; i + 2 < t.Length; i += 3)
                {
                    float hi = Mathf.Max(uv[t[i]].x, Mathf.Max(uv[t[i + 1]].x, uv[t[i + 2]].x)); for (int k = 0; k < 3; k++) { int c = t[i + k]; if (hi - uv[c].x <= .5f) continue; if (!twin.TryGetValue(c, out int d)) { d = twin[c] = v.Count; v.Add(v[c]); n.Add(n[c]); w.Add(w[c]); uv.Add(uv[c] + Vector2.right); } t[i + k] = d; }
                }
                s.V = v.ToArray(); s.N = n.ToArray(); s.W = w.ToArray();
            }
            s.Uv = uv.ToArray();
        }
        static readonly int[] bone = new int[8]; static readonly float[] weight = new float[8];
        static BoneWeight Mix(BoneWeight a, BoneWeight b, float t)
        {
            int n = 0; void Add(int i, float x) { if (x <= 0f) return; for (int k = 0; k < n; k++) if (bone[k] == i) { weight[k] += x; return; } bone[n] = i; weight[n++] = x; } float s = 1f - t;
            Add(a.boneIndex0, a.weight0 * s); Add(a.boneIndex1, a.weight1 * s); Add(a.boneIndex2, a.weight2 * s); Add(a.boneIndex3, a.weight3 * s); Add(b.boneIndex0, b.weight0 * t); Add(b.boneIndex1, b.weight1 * t); Add(b.boneIndex2, b.weight2 * t); Add(b.boneIndex3, b.weight3 * t);
            for (int i = 1; i < n; i++) for (int k = i; k > 0 && weight[k] > weight[k - 1]; k--) { (weight[k], weight[k - 1]) = (weight[k - 1], weight[k]); (bone[k], bone[k - 1]) = (bone[k - 1], bone[k]); } float all = 0f; for (int i = 0; i < Mathf.Min(4, n); i++) all += weight[i]; if (all <= 0f) return a; var r = new BoneWeight(); if (n > 0) { r.boneIndex0 = bone[0]; r.weight0 = weight[0] / all; } if (n > 1) { r.boneIndex1 = bone[1]; r.weight1 = weight[1] / all; } if (n > 2) { r.boneIndex2 = bone[2]; r.weight2 = weight[2] / all; } if (n > 3) { r.boneIndex3 = bone[3]; r.weight3 = weight[3] / all; } return r;
        }
    }

    /// <summary>What is painted on it, a few rows at a time. Gauze: turns round the hand, one across the back, thread by thread; dirt from everything he has taken hold of; and what comes through from inside. Palm: a cut, and what has run into the lines of the hand.</summary>
    sealed class HandPaint
    {
        public readonly int Wide, High; public readonly Color32[] Colour, Normal; readonly float[] h; readonly bool gauze, dark; readonly float dirt, soak; readonly bool wet; int row; readonly float along; public bool Done => row >= High * 2;
        /// <param name="along">metres from edge to edge</param><param name="soak">0..1 gauze: how far it has come through. Palm: how much there is round the cut</param><param name="dark">blood reduced: small, brown to black</param>
        public HandPaint(bool gauze, float along, float dirt, float soak, bool wet, bool dark, int wide = 1024, int high = 512) { this.gauze = gauze; this.along = along; this.dirt = dirt; this.soak = dark ? soak * .55f : soak; this.wet = wet && !dark; this.dark = dark; Wide = wide; High = high; Colour = new Color32[wide * high]; Normal = new Color32[wide * high]; h = new float[wide * high]; }
        public void Rows(int n) { for (; n > 0 && !Done; n--, row++) if (row < High) Paint(row); else Bump(row - High); }

        static float Hash(int x, int y) { unchecked { uint k = (uint)(x * 374761393 + y * 668265263); k = (k ^ (k >> 13)) * 1274126177u; return ((k ^ (k >> 16)) & 0xffff) / 65535f; } }
        /** value noise; round: it closes after so many cells in x */ static float Noise(float x, float y, int round = 0) { int i = Mathf.FloorToInt(x), k = Mathf.FloorToInt(y); float u = x - i, v = y - k; u = u * u * (3f - 2f * u); v = v * v * (3f - 2f * v); int j = i + 1; if (round > 0) { i = (i % round + round) % round; j = (j % round + round) % round; } return Mathf.Lerp(Mathf.Lerp(Hash(i, k), Hash(j, k), u), Mathf.Lerp(Hash(i, k + 1), Hash(j, k + 1), u), v); }
        static float S(float a, float b, float t) { t = Mathf.Clamp01((t - a) / (b - a)); return t * t * (3f - 2f * t); }
        static Color32 C(Vector3 c, float a = 1f) => new((byte)(Mathf.Clamp01(c.x) * 255f), (byte)(Mathf.Clamp01(c.y) * 255f), (byte)(Mathf.Clamp01(c.z) * 255f), (byte)(Mathf.Clamp01(a) * 255f));

        void Paint(int y) { for (int x = 0; x < Wide; x++) { float u = (x + .5f) / Wide, v = (y + .5f) / High; int i = y * Wide + x; if (gauze) Colour[i] = Gauze(u, v, out h[i]); else Colour[i] = Palm(u, v, out h[i]); } }
        Color32 Gauze(float u, float v, out float height)
        {
            float x = u * HandWrap.Round, y = v * along, turn = u * 2f * Mathf.PI, slack = (Noise(u * 14f, v * 5f, 14) - .5f) * .004f;
            // the turns, each a third over the one before
            float across = y + .008f * Mathf.Sin(turn + .7f) + slack, pitch = .0165f, k = across / pitch, t = k - Mathf.Floor(k); int which = Mathf.FloorToInt(k); float edge = 1f - S(0f, .07f, t), under = S(.80f, 1f, t); height = .55f + .25f * (1f - t); float tone = 1f - .26f * under - .05f * edge + .05f * (Hash(which, 3) - .5f), threadX = x, threadY = across;
            // and one across the back, from the wrist on the side of the thumb up to the small finger
            float b = u > .5f ? u - 1f : u; float bx = b * HandWrap.Round; if (Mathf.Abs(b) < .30f) { float d = y - .050f - .62f * bx + slack, half = .0195f; float inside = half - Mathf.Abs(d), open = S(.30f, .26f, Mathf.Abs(b)); if (inside > 0f && open > .5f) { height = .95f + .1f * (d / half); tone = 1f - .06f * (1f - S(0f, .0016f, inside)); threadX = bx * .85f + y * .53f; threadY = d; } else if (inside > -.0035f && open > .5f) tone *= 1f - .32f * S(-.0035f, 0f, inside); }
            // threads, a millimetre and a half apart, never quite straight
            float wob = (Noise(x * 260f, y * 260f) - .5f) * .7f, wx = Mathf.Sin(threadX * 4189f + wob), wy = Mathf.Sin(threadY * 4189f + wob * 1.3f), weave = Mathf.Max(wx, wy), hole = S(-.15f, -.75f, weave); height += .10f * weave; tone *= .93f + .07f * weave; tone *= 1f - .22f * hole; tone *= .94f + .12f * Noise(x * 90f, y * 90f); var c = new Vector3(.835f, .805f, .725f) * tone;
            // what he has taken hold of tonight: iron, rust, dust, coins. Most of it on the inside and at the edge by the fingers
            if (dirt > 0f) { float inner = S(.36f, .08f, Mathf.Abs(u - .5f)), rough = Noise(u * 22f, v * 13f, 22) * .6f + Noise(u * 70f, v * 40f, 70) * .4f, g = dirt * (.22f + .55f * inner + .55f * S(.72f, 1f, v) + .3f * edge) * S(.18f, .75f, rough + dirt * .25f); g = Mathf.Clamp01(g); c = Vector3.Lerp(c, Vector3.Scale(c, new Vector3(.50f, .43f, .34f)), g); float smear = S(.70f, .84f, Noise(u * 9f, v * 26f + 7f, 9)) * inner * dirt; c = Vector3.Lerp(c, new Vector3(.17f, .15f, .13f), smear * .55f); }
            if (soak > 0f) { float sx = (u - .5f) * HandWrap.Round + .004f, sy = y - .096f - .28f * sx, r = Mathf.Sqrt(sx * sx * .42f + sy * sy) + (Noise(u * 60f, v * 34f, 60) - .5f) * .007f + (Noise(u * 160f, v * 90f, 160) - .5f) * .003f + .0022f * hole, big = .004f + .015f * soak; float on = S(big + .0012f, big - .0045f, r), rim = on * S(big - .0045f, big - .0008f, r); if (on > 0f) { var core = dark ? new Vector3(.20f, .135f, .11f) : wet ? new Vector3(.30f, .03f, .027f) : new Vector3(.265f, .085f, .06f); var line = dark ? new Vector3(.24f, .17f, .13f) : new Vector3(.34f, .19f, .12f); c = Vector3.Lerp(c, Vector3.Lerp(core * (.45f + .55f * tone), line, wet ? rim * .35f : rim), on * .9f); } }
            return C(c);
        }
        Color32 Palm(float u, float v, out float height)
        {
            float x = (u - .5f) * HandWrap.PalmWide, y = v * HandWrap.PalmLong + HandWrap.PalmFrom, n = Noise(u * 26f, v * 30f), fine = Noise(u * 90f, v * 100f);
            // the cut: a link of a chain, from the ball of the thumb across to the small finger. Short, not straight, and no more than a dark line
            float s = (x + .026f) / .046f, line = .052f + .015f * (1f - s) - .006f * Mathf.Sin(Mathf.Clamp01(s) * Mathf.PI) + (Noise(u * 40f, 3f) - .5f) * .0022f, d = Mathf.Abs(y - line), ends = S(0f, .30f, s) * S(1f, .6f, s), open = .0011f * ends * (.7f + .6f * n), lip = open + .0011f * ends; bool inside = s > 0f && s < 1f;
            // what has run: downhill to the wrist, thin where he has made a fist, and dark in the lines of the hand
            float pores = Noise(u * 210f, v * 240f), run = Noise(u * 30f, v * 6f + 2f), below = y < line ? 1f : 0f, near = Mathf.Exp(-Mathf.Pow((y - line) / (below > 0f ? .012f + .022f * run : .007f), 2f)) * S(-.30f, .12f, s) * S(1.30f, .85f, s), thin = Mathf.Exp(-Mathf.Pow((y - line + .008f) / .034f, 2f)) * S(-.7f, .2f, s) * S(1.7f, .8f, s); float Line(float at, float wide) => 1f - S(wide * .35f, wide, Mathf.Abs(at));
            float crease = Mathf.Max(Line(y - .077f - .16f * x + .005f * Mathf.Sin(x * 70f), .0010f), Line(x - .014f + (y - .055f) * .45f, .0008f) * S(.075f, .05f, y) * S(.005f, .03f, y)) * S(.46f, .70f, thin * (.35f + .9f * fine));
            float all = Mathf.Max(near * (.62f + .5f * fine), thin * (.30f + .42f * n)) * soak + .75f * crease * soak - .30f * pores, a = S(.36f, .44f, all);
            var c = dark ? Vector3.Lerp(new Vector3(.24f, .17f, .14f), new Vector3(.13f, .09f, .075f), S(.4f, .8f, all)) : Vector3.Lerp(new Vector3(.47f, .13f, .095f), new Vector3(.23f, .016f, .016f), S(.36f, .74f, all)); height = .35f * a;
            if (inside && d < lip) { float deep = 1f - S(open * .5f, open + .0003f, d); c = Vector3.Lerp(dark ? new Vector3(.30f, .20f, .16f) : new Vector3(.47f, .17f, .13f), dark ? new Vector3(.09f, .06f, .05f) : new Vector3(.12f, .01f, .012f), deep); a = 1f; height = deep > .5f ? -.35f : .5f; }
            return C(c, a);
        }
        void Bump(int y)
        {
            int up = Mathf.Min(High - 1, y + 1), dn = Mathf.Max(0, y - 1); float k = gauze ? 1.7f : 1.1f; for (int x = 0; x < Wide; x++) { int l = gauze ? (x + Wide - 1) % Wide : Mathf.Max(0, x - 1), r = gauze ? (x + 1) % Wide : Mathf.Min(Wide - 1, x + 1); var n = new Vector3((h[y * Wide + l] - h[y * Wide + r]) * k, (h[dn * Wide + x] - h[up * Wide + x]) * k, 1f).normalized; Normal[y * Wide + x] = new Color32((byte)(n.x * 127.5f + 127.5f), (byte)(n.y * 127.5f + 127.5f), (byte)(n.z * 127.5f + 127.5f), 255); }
        }
    }
}
