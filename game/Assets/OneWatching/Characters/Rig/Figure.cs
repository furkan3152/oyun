using System;
using System.Collections.Generic;
using UnityEngine;
namespace OneWatching.Chars
{
    public enum FigureKind { Mannequin, Man, Woman, Kid, Peeky }

    /// <summary>
    /// A jointed figure made from turned profiles, the way shop mannequins are made: parts that meet at a seam.
    /// It is the mannequin of the building when no sculpted one exists, and it stands in for any person or suit whose model is missing.
    /// Pure geometry, no engine objects.
    /// </summary>
    public sealed class Figure
    {
        public struct Joint { public string Name; public int Parent; public Vector3 Pos; }
        public struct Skin { public int A, B; public float W; }                      // W = share of B
        public readonly List<Joint> Joints = new(64); public readonly List<Vector3> V = new(9000), N = new(9000); public readonly List<Vector2> UV = new(9000); public readonly List<Color> C = new(9000); public readonly List<Skin> S = new(9000);
        public readonly List<string> Parts = new(); public readonly List<List<int>> Tris = new(); readonly Dictionary<string, int> index = new(); List<int> cur; float fuzz, uv0;
        public int Bone(string n) => index[n]; int J(string n, string parent, float x, float y, float z) { int i = Joints.Count; Joints.Add(new Joint { Name = n, Parent = parent == null ? -1 : index[parent], Pos = new Vector3(x, y, z) }); index[n] = i; return i; }
        void Part(string material) { int i = Parts.IndexOf(material); if (i < 0) { i = Parts.Count; Parts.Add(material); Tris.Add(new List<int>(4096)); } cur = Tris[i]; }

        /// <summary>One cross section: centre, half width, half depth, roundness (2 = ellipse, higher = boxier).</summary>
        struct Ring { public Vector3 P; public float X, Z, Pow; public Skin S; public Ring(Vector3 p, float x, float z, Skin s, float pow = 2f) { P = p; X = x; Z = z; S = s; Pow = pow; } }
        static Skin Mix(Skin a, Skin b, float t) { if (a.A == b.A && a.B == b.B) { a.W = Mathf.Lerp(a.W, b.W, t); return a; } if (a.A == b.B && a.B == b.A) { a.W = Mathf.Lerp(a.W, 1 - b.W, t); return a; } int m = a.W > .5f ? a.B : a.A, n = b.W > .5f ? b.B : b.A; if (a.A == a.B) return b.A == a.A ? new Skin { A = a.A, B = b.B, W = b.W * t } : b.B == a.A ? new Skin { A = a.A, B = b.A, W = (1 - b.W) * t } : new Skin { A = m, B = n, W = t }; if (b.A == b.B) return Mix(b, a, 1 - t); return new Skin { A = m, B = n, W = t }; }
        static Skin K(int a) => new() { A = a, B = a }; static Skin K(int a, int b, float w) => new() { A = a, B = b, W = w };

        /// <summary>Skins a tube over the rings with rounded ends. right/depth span the cross section.</summary>
        void Loft(IList<Ring> r, Vector3 right, Vector3 depth, int sides, float cap0, float cap1, Func<float, float, float> relief = null)
        {
            var all = new List<Ring>(r.Count + 10); var axis = r.Count > 1 ? (r[^1].P - r[0].P).normalized : Vector3.Cross(right, depth).normalized;
            void Cap(Ring e, float len, Vector3 dir, bool before) { if (len <= 0) { var z = e; z.X = z.Z = .0005f; if (before) all.Insert(0, z); else all.Add(z); return; } int m = len > .03f ? 9 : 4; for (int i = 1; i <= m; i++) { float a = i / (float)m * Mathf.PI / 2; var q = e; q.P += dir * (Mathf.Sin(a) * len); q.X *= Mathf.Max(.004f, Mathf.Cos(a)); q.Z *= Mathf.Max(.004f, Mathf.Cos(a)); if (before) all.Insert(0, q); else all.Add(q); } }
            for (int i = 0; i < r.Count; i++)
            {
                all.Add(r[i]); if (i + 1 >= r.Count || r.Count < 4) continue;
                // a smooth curve through the given sections, so the silhouette never shows them
                Ring a = r[Mathf.Max(0, i - 1)], b = r[i], c = r[i + 1], d = r[Mathf.Min(r.Count - 1, i + 2)]; for (int k = 1; k < 3; k++) { float t = k / 3f, t2 = t * t, t3 = t2 * t, w0 = -.5f * t3 + t2 - .5f * t, w1 = 1.5f * t3 - 2.5f * t2 + 1, w2 = -1.5f * t3 + 2 * t2 + .5f * t, w3 = .5f * t3 - .5f * t2; var q = t < .5f ? b : c; q.P = a.P * w0 + b.P * w1 + c.P * w2 + d.P * w3; q.X = a.X * w0 + b.X * w1 + c.X * w2 + d.X * w3; q.Z = a.Z * w0 + b.Z * w1 + c.Z * w2 + d.Z * w3; q.Pow = Mathf.Lerp(b.Pow, c.Pow, t); q.S = Mix(b.S, c.S, t); all.Add(q); }
            }
            Cap(r[0], cap0, -axis, true); Cap(r[^1], cap1, axis, false);
            int start = V.Count; float along = 0; for (int i = 0; i < all.Count; i++)
            {
                if (i > 0) along += (all[i].P - all[i - 1].P).magnitude; float girth = 2 * Mathf.PI * Mathf.Max(all[i].X, all[i].Z);
                for (int k = 0; k <= sides; k++)
                {
                    float a = 2 * Mathf.PI * k / sides, c = Mathf.Cos(a), s = Mathf.Sin(a), e = 2f / all[i].Pow; float cx = Mathf.Sign(c) * Mathf.Pow(Mathf.Abs(c), e), sz = Mathf.Sign(s) * Mathf.Pow(Mathf.Abs(s), e); float m = relief == null ? 0 : relief(all[i].P.y, a);
                    V.Add(all[i].P + right * (cx * (all[i].X + m)) + depth * (sz * (all[i].Z + m))); N.Add(Vector3.zero); UV.Add(new Vector2(uv0 + k / (float)sides * Mathf.Max(.02f, girth), along) * .5f); C.Add(new Color(fuzz, 1, fuzz > 0 ? .25f : 0, 1)); S.Add(all[i].S);
                }
            }
            int w = sides + 1; bool flip = Vector3.Dot(Vector3.Cross(right, depth), axis) < 0;
            for (int i = 0; i + 1 < all.Count; i++) for (int k = 0; k < sides; k++) { int a = start + i * w + k, b = a + 1, c = a + w, d = c + 1; if (flip) { cur.Add(a); cur.Add(c); cur.Add(b); cur.Add(b); cur.Add(c); cur.Add(d); } else { cur.Add(a); cur.Add(b); cur.Add(c); cur.Add(b); cur.Add(d); cur.Add(c); } }
            // smooth normals inside the part; the seam column is welded, the seam between parts stays hard
            int end = V.Count, t0 = cur.Count - (all.Count - 1) * sides * 6; for (int t = t0; t < cur.Count; t += 3) { var n = Vector3.Cross(V[cur[t + 1]] - V[cur[t]], V[cur[t + 2]] - V[cur[t]]); for (int k = 0; k < 3; k++) N[cur[t + k]] += n; }
            for (int i = 0; i < all.Count; i++) { int a = start + i * w, b = a + sides; var n = N[a] + N[b]; N[a] = N[b] = n; }
            for (int i = start; i < end; i++) N[i] = N[i].sqrMagnitude < 1e-20f ? axis : N[i] / N[i].magnitude; uv0 += .37f;
        }
        void Ball(Vector3 p, float r, int bone, float squash = 1f) => Loft(new[] { new Ring(p, r, r, K(bone)) }, Vector3.right, Vector3.forward, 14, r * squash, r * squash);

        // Darkens creases: a cheap bake against the body axis, so seams and armpits read without a texture.
        void Occlude() { for (int i = 0; i < V.Count; i++) { var c = C[i]; float down = Mathf.Clamp01(-N[i].y) * .35f; c.g = Mathf.Clamp01(1 - down - (Mathf.Abs(V[i].x) < .05f && V[i].y > .2f && V[i].y < .84f ? .15f : 0)); C[i] = c; } }

        public static Figure Build(FigureKind kind, int seed = 0) { var f = new Figure(); if (kind == FigureKind.Peeky) f.Monster(); else f.Human(kind, seed); f.Occlude(); return f; }

        void Human(FigureKind kind, int seed)
        {
            bool m = kind == FigureKind.Mannequin, woman = kind == FigureKind.Woman || m && (seed & 1) == 1, kid = kind == FigureKind.Kid; float k = kid ? .70f : m ? 1.055f : woman ? .96f : 1.01f, hs = kid ? 1.38f : m ? 1.0f : 1.08f; var rng = new Rng(seed + 11);
            float P(float v) => v * k; Skeleton(k, hs); int hips = Bone("Hips"), spine = Bone("Spine"), chest = Bone("Chest"), up = Bone("UpperChest"), neck = Bone("Neck"), head = Bone("Head");
            float hipW = woman ? 1.05f : .98f, sh = woman ? .90f : 1f, waist = woman ? .88f : 1f, cloth = m ? 0 : .012f; const int Sides = 26;
            Ring R(float y, float x, float z, float dz, Skin s, float pow = 2f) => new(new Vector3(0, P(y), P(dz)), P(x + cloth), P(z + cloth), s, pow);

            // torso: one shell for people, pelvis and bust with a waist seam for mannequins
            Part(m ? "skin" : "cloth_a"); float bust = woman ? .016f : 0;
            var torso = new List<Ring> { R(.990f, .130f * waist, .098f, .001f, K(spine)), R(1.05f, .127f * waist, .097f, .004f, K(spine, chest, .4f)), R(1.10f, .134f * waist, .103f, .004f, K(chest)), R(1.16f, .145f * sh, .110f + bust * .6f, .002f + bust * .5f, K(chest, up, .4f)), R(1.215f, .152f * sh, .112f + bust, .002f + bust * .7f, K(up), 2.2f), R(1.27f, .153f * sh, .102f + bust * .3f, -.002f, K(up), 2.35f), R(1.315f, .138f * sh, .083f, -.006f, K(up), 2.3f), R(1.345f, .098f * sh, .066f, -.012f, K(up), 2.1f), R(1.366f, .060f, .056f, -.014f, K(up)) };
            var hipsR = new List<Ring> { R(.800f, .100f, .092f, -.004f, K(hips), 2.3f), R(.845f, .150f * hipW, .112f, -.010f, K(hips), 2.2f), R(.89f, .160f * hipW, .116f, -.012f, K(hips), 2.1f), R(.94f, .146f * hipW, .106f, -.006f, K(hips)), R(.984f, .132f * waist, .099f, 0, K(hips)) };
            if (m) { Loft(torso, Vector3.right, Vector3.forward, Sides, P(.004f), P(.004f)); Loft(hipsR, Vector3.right, Vector3.forward, Sides, P(.035f), P(.004f)); }
            else { hipsR.RemoveAt(0); hipsR[0] = R(.835f, .158f * hipW, .122f, -.008f, K(hips), 2.2f); hipsR.AddRange(torso); Loft(hipsR, Vector3.right, Vector3.forward, Sides, 0, P(.004f)); Part("cloth_b"); Loft(new[] { R(.795f, .110f, .098f, -.004f, K(hips), 2.3f), R(.86f, .148f * hipW, .112f, -.010f, K(hips), 2.2f) }, Vector3.right, Vector3.forward, Sides, P(.035f), 0); }

            // neck and head. The face is only planes: brow, nose, cheek. Shops did not want customers to feel looked at.
            Part("skin"); Loft(new[] { R(1.340f, .056f - cloth, .056f - cloth, -.014f, K(up, neck, .3f)), R(1.385f, .047f - cloth, .050f - cloth, -.010f, K(neck)), R(1.43f, .044f - cloth, .048f - cloth, -.006f, K(neck)), R(1.475f, .044f - cloth, .049f - cloth, -.002f, K(neck, head, .6f)) }, Vector3.right, Vector3.forward, 18, P(.002f), P(.01f));
            var hc = new Vector3(0, P(1.445f), P(-.010f)); Ring H(float y, float x, float z, float dz, float pow = 2f) => new(hc + new Vector3(0, P(y * hs), P(dz * hs)), P(x * hs), P(z * hs), K(head), pow); float hk = P(hs);
            Loft(new[] { H(.022f, .030f, .030f, .046f), H(.036f, .044f, .052f, .030f), H(.060f, .055f, .070f, .016f, 2.1f), H(.085f, .062f, .080f, .010f, 2.1f), H(.108f, .067f, .087f, .006f), H(.130f, .070f, .091f, .003f), H(.152f, .0725f, .094f, 0), H(.176f, .0735f, .096f, -.002f), H(.196f, .0725f, .0945f, -.004f) }, Vector3.right, Vector3.forward, 40, hk * .012f, hk * .056f, (y, a) => hk * Face((y - hc.y) / hk, a));
            foreach (int s in new[] { -1, 1 }) Loft(new[] { new Ring(hc + new Vector3(s * hk * .071f, hk * .098f, -hk * .004f), hk * .006f, hk * .010f, K(head)), new Ring(hc + new Vector3(s * hk * .077f, hk * .125f, -hk * .010f), hk * .007f, hk * .017f, K(head)), new Ring(hc + new Vector3(s * hk * .080f, hk * .148f, -hk * .014f), hk * .006f, hk * .014f, K(head)) }, Vector3.right, Vector3.forward, 10, hk * .006f, hk * .006f);
            if (!m)
            {
                Part("hair"); float len = woman ? .015f : .115f; var hair = new List<Ring>(); for (int i = 0; i <= 7; i++) { float y = Mathf.Lerp(len, .243f, i / 7f), q = Mathf.Sqrt(Mathf.Max(.05f, 1 - Mathf.Pow(Mathf.Max(0, y - .15f) / .105f, 2))); hair.Add(H(y, .081f * q, .090f * q, -.022f - (woman && y < .1f ? .012f : 0))); }
                Loft(hair, Vector3.right, Vector3.forward, 24, hk * .004f, hk * .012f, (y, a) => hk * .0022f * Mathf.Sin(a * 13 + y * 60 + seed));
            }
            for (int s = 0; s < 2; s++) { Arm(s, k, m, woman, sh); Leg(s, k, m, woman, kid); }
        }
        static float G(float x, float c, float w) { x = (x - c) / w; return Mathf.Exp(-x * x); }
        /// <summary>Relief on the head in head units: y above the neck joint, a = angle (90 degrees is the face).</summary>
        static float Face(float y, float a)
        {
            float d = Mathf.DeltaAngle(a * Mathf.Rad2Deg, 90f) * Mathf.Deg2Rad, ad = Mathf.Abs(d); if (ad > 1.4f) return 0;
            float nose = .016f * G(d, 0, .10f) * (y < .122f ? G(y, .100f, .016f) : Mathf.Lerp(1, .15f, Mathf.Clamp01((y - .1f) / .05f)) * G(y, .100f, .05f)), eye = -.0075f * G(ad, .36f, .16f) * G(y, .136f, .013f), brow = .0032f * G(ad, .34f, .26f) * G(y, .156f, .010f), cheek = .003f * G(ad, .62f, .2f) * G(y, .108f, .02f);
            float lip = .0042f * G(d, 0, .17f) * (G(y, .072f, .0055f) + .9f * G(y, .060f, .006f)) - .0022f * G(d, 0, .2f) * G(y, .066f, .0022f), chin = .005f * G(d, 0, .2f) * G(y, .036f, .011f); return nose + eye + brow + cheek + lip + chin;
        }

        void Skeleton(float k, float hs)
        {
            J("Root", null, 0, 0, 0); J("Hips", "Root", 0, .90f * k, -.005f * k); J("Spine", "Hips", 0, .985f * k, -.005f * k); J("Chest", "Spine", 0, 1.085f * k, -.008f * k); J("UpperChest", "Chest", 0, 1.195f * k, -.012f * k); J("Neck", "UpperChest", 0, 1.365f * k, -.020f * k); J("Head", "Neck", 0, 1.445f * k, -.010f * k);
            J("Jaw", "Head", 0, (1.445f + .095f * hs) * k, -.005f * k); J("PropHead", "Head", 0, (1.445f + .255f * hs) * k, -.010f * k); J("PropBack", "UpperChest", 0, 1.22f * k, -.12f * k);
            for (int s = 0; s < 2; s++)
            {
                float o = s == 0 ? -k : k; string n = s == 0 ? "Left" : "Right"; J(n + "Eye", "Head", .0445f * hs * o, (1.445f + .115f * hs) * k, .065f * hs * k);
                J(n + "Shoulder", "UpperChest", .028f * o, 1.315f * k, -.010f * k); J(n + "UpperArm", n + "Shoulder", .150f * o, 1.305f * k, -.014f * k); J(n + "LowerArm", n + "UpperArm", .385f * o, 1.305f * k, -.014f * k); J(n + "Hand", n + "LowerArm", .600f * o, 1.305f * k, -.014f * k);
                string[] f = { "Index", "Middle", "Ring", "Pinky" }; float[] fz = { .024f, .003f, -.018f, -.037f }, fx = { .088f, .092f, .088f, .078f }; float[][] fl = { new[] { .036f, .025f }, new[] { .040f, .028f }, new[] { .037f, .026f }, new[] { .028f, .020f } };
                for (int i = 0; i < 4; i++) { float x = .600f + fx[i]; string p = n + "Hand"; for (int j = 0; j < 3; j++) { string b = n + f[i] + (j == 0 ? "Proximal" : j == 1 ? "Intermediate" : "Distal"); J(b, p, x * o, 1.305f * k, (-.014f + fz[i]) * k); p = b; if (j < 2) x += fl[i][j]; } }
                J(n + "ThumbProximal", n + "Hand", .622f * o, 1.297f * k, .014f * k); J(n + "ThumbIntermediate", n + "ThumbProximal", .650f * o, 1.288f * k, .040f * k); J(s == 0 ? "PropL" : "PropR", n + "Hand", .672f * o, 1.275f * k, -.014f * k);
                J(n + "UpperLeg", "Hips", .082f * o, .855f * k, -.005f * k); J(n + "LowerLeg", n + "UpperLeg", .084f * o, .470f * k, 0); J(n + "Foot", n + "LowerLeg", .086f * o, .095f * k, -.018f * k); J(n + "Toes", n + "Foot", .092f * o, .030f * k, .105f * k);
            }
        }

        void Arm(int s, float k, bool m, bool woman, float sh)
        {
            string n = s == 0 ? "Left" : "Right"; float o = s == 0 ? -1 : 1; int ua = Bone(n + "UpperArm"), la = Bone(n + "LowerArm"), h = Bone(n + "Hand"); Vector3 dir = new(o, 0, 0), up = Vector3.up, fw = Vector3.forward; float g = (woman ? .88f : 1f) * k, c = m ? 0 : .010f;
            Ring X(float x, float y, float z, Skin sk, float dy = 0) => new(new Vector3(o * x * k, (1.305f + dy) * k, -.014f * k), y * g + c, z * g + c, sk);
            Part(m ? "skin" : "cloth_a");
            if (m)
            {
                Loft(new[] { X(.150f, .049f, .047f, K(ua), -.010f), X(.185f, .049f, .047f, K(ua), -.006f), X(.24f, .043f, .043f, K(ua)), X(.31f, .039f, .040f, K(ua)), X(.368f, .036f, .036f, K(ua)) }, up, fw, 18, .040f * k, .010f * k);
                Ball(new Vector3(o * .385f * k, 1.305f * k, -.014f * k), .0335f * g, la); Loft(new[] { X(.401f, .036f, .037f, K(la)), X(.44f, .038f, .039f, K(la)), X(.50f, .033f, .034f, K(la)), X(.56f, .025f, .028f, K(la)), X(.589f, .022f, .027f, K(la)) }, up, fw, 18, .010f * k, .003f * k);
            }
            else Loft(new[] { X(.110f, .062f, .056f, K(Bone("UpperChest"), ua, .45f), -.012f), X(.15f, .060f, .055f, K(ua), -.008f), X(.21f, .050f, .049f, K(ua)), X(.29f, .046f, .046f, K(ua)), X(.35f, .043f, .044f, K(ua, la, .15f)), X(.385f, .042f, .043f, K(ua, la, .5f)), X(.42f, .042f, .043f, K(ua, la, .85f)), X(.48f, .040f, .041f, K(la)), X(.55f, .034f, .036f, K(la)), X(.592f, .031f, .034f, K(la)) }, up, fw, 16, .02f * k, .002f);
            Part("skin"); Vector3 hp = new(o * .600f * k, 1.305f * k, -.014f * k); Ring W(float x, float y, float z, float dz = 0) => new(hp + new Vector3(o * x * k, 0, dz * k), y * g, z * g, K(h), 2.4f);
            Loft(new[] { W(.000f, .0185f, .0255f), W(.020f, .0170f, .0290f, .002f), W(.050f, .0155f, .0400f, .002f), W(.078f, .0135f, .0415f, -.004f), W(.090f, .0115f, .0390f, -.005f) }, up, fw, 18, .006f * k, .006f * k);
            string[] f = { "Index", "Middle", "Ring", "Pinky" }; float[] r = { .0088f, .0092f, .0087f, .0076f };
            for (int i = 0; i < 4; i++) for (int j = 0; j < 3; j++) { int b = Bone(n + f[i] + (j == 0 ? "Proximal" : j == 1 ? "Intermediate" : "Distal")); Vector3 a = Joints[b].Pos, e = j < 2 ? Joints[Bone(n + f[i] + (j == 0 ? "Intermediate" : "Distal"))].Pos : a + dir * (.021f * k); float q = r[i] * g * (1 - .10f * j); Loft(new[] { new Ring(a, q, q, K(b)), new Ring(Vector3.Lerp(a, e, .5f), q * .95f, q * .95f, K(b)), new Ring(e, q * (j == 2 ? .78f : .90f), q * (j == 2 ? .82f : .90f), K(b)) }, up, fw, 10, q * .8f, q * .9f); }
            int t0 = Bone(n + "ThumbProximal"), t1 = Bone(n + "ThumbIntermediate"); Vector3 p0 = Joints[t0].Pos, p1 = Joints[t1].Pos, p2 = p1 + new Vector3(o * .030f, -.010f, .020f) * k; Loft(new[] { new Ring(p0, .0125f * g, .0125f * g, K(t0)), new Ring(p1, .0105f * g, .0105f * g, K(t0, t1, .5f)), new Ring(p2, .0085f * g, .0085f * g, K(t1)) }, up, Vector3.Cross(p2 - p0, up).normalized * -o, 10, .010f * k, .009f * k);
        }

        void Leg(int s, float k, bool m, bool woman, bool kid)
        {
            string n = s == 0 ? "Left" : "Right"; float o = s == 0 ? -1 : 1; int ul = Bone(n + "UpperLeg"), ll = Bone(n + "LowerLeg"), ft = Bone(n + "Foot"), to = Bone(n + "Toes"); float g = k * (woman ? .96f : 1f), c = m ? 0 : .011f;
            Ring Y(float y, float x, float z, float dx, float dz, Skin sk) => new(new Vector3(o * (.083f + dx) * k, y * k, dz * k), x * g + c, z * g + c, sk);
            Part(m ? "skin" : "cloth_b");
            if (m)
            {
                Loft(new[] { Y(.492f, .046f, .050f, .001f, .002f, K(ul)), Y(.55f, .053f, .056f, .001f, .002f, K(ul)), Y(.64f, .064f, .067f, .001f, 0, K(ul)), Y(.73f, .073f, .078f, 0, -.003f, K(ul)), Y(.81f, .076f, .084f, -.001f, -.006f, K(ul)), Y(.835f, .073f, .082f, -.001f, -.006f, K(ul)) }, Vector3.right, Vector3.forward, 20, .008f * k, .028f * k);
                Ball(new Vector3(o * .084f * k, .470f * k, .002f * k), .043f * g, ll); Loft(new[] { Y(.106f, .030f, .036f, .003f, -.016f, K(ll)), Y(.17f, .030f, .036f, .003f, -.014f, K(ll)), Y(.26f, .041f, .049f, .003f, -.014f, K(ll)), Y(.34f, .049f, .056f, .002f, -.011f, K(ll)), Y(.41f, .045f, .049f, .001f, -.003f, K(ll)), Y(.448f, .044f, .048f, .001f, 0, K(ll)) }, Vector3.right, Vector3.forward, 20, .003f * k, .010f * k);
            }
            else Loft(new[] { Y(.055f, .056f, .064f, .003f, -.012f, K(ll)), Y(.12f, .052f, .060f, .003f, -.012f, K(ll)), Y(.26f, .053f, .060f, .003f, -.010f, K(ll)), Y(.38f, .056f, .061f, .001f, -.004f, K(ll)), Y(.44f, .056f, .061f, .001f, 0, K(ll, ul, .25f)), Y(.47f, .057f, .062f, .001f, 0, K(ll, ul, .5f)), Y(.50f, .058f, .064f, .001f, 0, K(ll, ul, .75f)), Y(.60f, .064f, .070f, .001f, 0, K(ul)), Y(.72f, .074f, .081f, 0, -.004f, K(ul)), Y(.82f, .080f, .092f, -.002f, -.006f, K(ul, Bone("Hips"), .4f)), Y(.88f, .070f, .088f, -.010f, -.006f, K(Bone("Hips"))) }, Vector3.right, Vector3.forward, 18, 0, .01f * k);
            // foot: mannequins stand on moulded bare feet, people wear shoes
            Part(m ? "skin" : "detail"); float b = m ? 1f : 1.16f; Ring F(float z, float x, float h, Skin sk) => new(new Vector3(o * (.088f + Mathf.Max(0, z) * .03f) * k, h * k * .5f * b, z * k), x * g * b, h * k * .5f * b, sk, 2.5f);
            Loft(new[] { F(-.066f, .026f, .050f, K(ft)), F(-.045f, .031f, .074f, K(ft)), F(-.015f, .032f, .100f, K(ft)), F(.02f, .034f, .086f, K(ft)), F(.06f, .038f, .062f, K(ft)), F(.10f, .042f, .046f, K(ft, to, .5f)), F(.14f, .040f, .034f, K(to)), F(.165f, .032f, .026f, K(to)) }, Vector3.right, Vector3.up, 18, .012f * k, .014f * k);
            if (m) Ball(new Vector3(o * .086f * k, .092f * k, -.018f * k), .028f * g, ft);
        }

        // ------------------------------------------------------------------ the suit
        void Monster()
        {
            J("root", null, 0, 0, 0); J("hips", "root", 0, .74f, -.03f); J("spine_01", "hips", 0, .92f, -.03f); J("spine_02", "spine_01", 0, 1.15f, -.035f); J("chest", "spine_02", 0, 1.40f, -.035f); J("neck", "chest", 0, 1.66f, -.02f); J("head", "neck", 0, 1.80f, -.01f); J("jaw", "head", 0, 2.02f, .06f); J("bow", "chest", 0, 1.68f, .27f); J("zip_pull", "chest", 0, 1.55f, -.36f); J("sock_camera", "head", 0, 2.62f, .30f);
            for (int s = 0; s < 2; s++)
            {
                float o = s == 0 ? -1 : 1; string q = s == 0 ? "_l" : "_r"; J("eye" + q, "head", o * .155f, 2.33f, .30f); J("clavicle" + q, "chest", o * .08f, 1.52f, -.03f); J("arm_1" + q, "clavicle" + q, o * .30f, 1.52f, -.03f); J("arm_2" + q, "arm_1" + q, o * .72f, 1.50f, -.03f); J("arm_3" + q, "arm_2" + q, o * 1.10f, 1.48f, -.03f); J("hand" + q, "arm_3" + q, o * 1.46f, 1.46f, -.03f);
                string[] f = { "index", "middle", "ring" }; for (int i = 0; i < 3; i++) { string p = "hand" + q; for (int j = 1; j <= 3; j++) { string b = f[i] + "_" + j + q; J(b, p, o * (1.60f + .062f * (j - 1)), 1.46f, -.03f + (1 - i) * .05f); p = b; } } J("thumb_1" + q, "hand" + q, o * 1.50f, 1.45f, .03f); J("sock_hand" + q, "hand" + q, o * 1.60f, 1.40f, -.03f);
                J("leg_1" + q, "hips", o * .185f, .70f, -.03f); J("leg_2" + q, "leg_1" + q, o * .205f, .40f, -.015f); J("foot" + q, "leg_2" + q, o * .222f, .115f, -.05f); J("toe" + q, "foot" + q, o * .23f, .05f, .12f);
            }
            int hips = Bone("hips"), s1 = Bone("spine_01"), s2 = Bone("spine_02"), ch = Bone("chest"), ne = Bone("neck"), hd = Bone("head"); Ring R(float y, float x, float z, float dz, Skin k) => new(new Vector3(0, y, dz), x, z, k);
            fuzz = 1; Part("mat_peeky_fur"); Loft(new[] { R(.60f, .26f, .24f, -.02f, K(hips)), R(.72f, .36f, .33f, 0, K(hips)), R(.88f, .40f, .38f, .02f, K(hips, s1, .5f)), R(1.05f, .39f, .37f, .02f, K(s1)), R(1.22f, .35f, .33f, .01f, K(s1, s2, .6f)), R(1.38f, .31f, .28f, 0, K(s2, ch, .4f)), R(1.52f, .27f, .23f, -.01f, K(ch)), R(1.64f, .19f, .18f, -.01f, K(ch, ne, .5f)), R(1.76f, .17f, .17f, 0, K(ne)) }, Vector3.right, Vector3.forward, 36, .06f, .02f);
            Loft(new[] { R(1.84f, .22f, .21f, .02f, K(hd)), R(1.95f, .31f, .29f, .03f, K(hd)), R(2.10f, .36f, .33f, .03f, K(hd)), R(2.26f, .365f, .33f, .02f, K(hd)), R(2.42f, .33f, .30f, .01f, K(hd)), R(2.55f, .24f, .22f, 0, K(hd)) }, Vector3.right, Vector3.forward, 40, .05f, .08f);
            foreach (int o in new[] { -1, 1 }) Loft(new[] { new Ring(new Vector3(o * .24f, 2.50f, -.02f), .10f, .06f, K(hd)), new Ring(new Vector3(o * .29f, 2.62f, -.02f), .085f, .05f, K(hd)) }, Vector3.right, Vector3.forward, 18, .04f, .05f);
            for (int s = 0; s < 2; s++)
            {
                float o = s == 0 ? -1 : 1; string q = s == 0 ? "_l" : "_r"; int a1 = Bone("arm_1" + q), a2 = Bone("arm_2" + q), a3 = Bone("arm_3" + q), h = Bone("hand" + q), l1 = Bone("leg_1" + q), l2 = Bone("leg_2" + q), ft = Bone("foot" + q); Ring X(float x, float r, Skin k) => new(new Vector3(o * x, 1.53f - .05f * x, -.03f), r, r, k); Ring Y(float x, float y, float r, float dz, Skin k) => new(new Vector3(o * x, y, dz), r, r * 1.04f, k);
                fuzz = 1; Part("mat_peeky_fur"); Loft(new[] { X(.20f, .13f, K(ch, a1, .5f)), X(.34f, .125f, K(a1)), X(.55f, .105f, K(a1)), X(.72f, .098f, K(a1, a2, .5f)), X(.90f, .092f, K(a2)), X(1.10f, .088f, K(a2, a3, .5f)), X(1.28f, .084f, K(a3)), X(1.43f, .078f, K(a3)) }, Vector3.up, Vector3.forward, 22, .06f, .02f);
                Loft(new[] { Y(.222f, .10f, .13f, -.03f, K(l2)), Y(.215f, .25f, .135f, -.02f, K(l2)), Y(.205f, .40f, .145f, -.015f, K(l2, l1, .5f)), Y(.195f, .55f, .165f, -.02f, K(l1)), Y(.18f, .70f, .18f, -.03f, K(l1, hips, .5f)) }, Vector3.right, Vector3.forward, 22, .03f, .06f); fuzz = .7f; Loft(new[] { new Ring(new Vector3(o * .225f, .075f, -.17f), .10f, .07f, K(ft)), new Ring(new Vector3(o * .23f, .085f, -.03f), .135f, .085f, K(ft)), new Ring(new Vector3(o * .235f, .075f, .14f), .15f, .075f, K(ft, Bone("toe" + q), .5f)), new Ring(new Vector3(o * .235f, .06f, .24f), .13f, .058f, K(Bone("toe" + q))) }, Vector3.right, Vector3.up, 22, .05f, .06f);
                fuzz = 0; Part("mat_porcelain"); Loft(new[] { new Ring(new Vector3(o * 1.42f, 1.46f, -.03f), .040f, .045f, K(h)), new Ring(new Vector3(o * 1.50f, 1.46f, -.03f), .036f, .075f, K(h)), new Ring(new Vector3(o * 1.60f, 1.46f, -.03f), .030f, .082f, K(h)) }, Vector3.up, Vector3.forward, 20, .02f, .014f);
                string[] f = { "index", "middle", "ring" }; for (int i = 0; i < 3; i++) for (int j = 1; j <= 3; j++) { int b = Bone(f[i] + "_" + j + q); var a = Joints[b].Pos; var e = a + new Vector3(o * .060f, 0, 0); float r = .022f - .002f * j; Loft(new[] { new Ring(a, r, r, K(b)), new Ring(e, r * .9f, r * .9f, K(b)) }, Vector3.up, Vector3.forward, 12, r * .8f, r * .9f); }
                var tb = Joints[Bone("thumb_1" + q)].Pos; Loft(new[] { new Ring(tb, .024f, .024f, K(Bone("thumb_1" + q))), new Ring(tb + new Vector3(o * .05f, -.01f, .06f), .020f, .020f, K(Bone("thumb_1" + q))) }, Vector3.up, new Vector3(1, 0, -o).normalized, 12, .015f, .018f);
                int eye = Bone("eye" + q); Vector3 ep = new(o * .155f, 2.33f, .29f); Part("mat_peeky_parts"); Loft(new[] { new Ring(ep, .088f, .088f, K(eye)), new Ring(ep + Vector3.forward * .05f, .084f, .084f, K(eye)) }, Vector3.right, Vector3.up, 28, 0, 0); Part("emi_rec"); Loft(new[] { new Ring(ep + Vector3.forward * .050f, .078f, .078f, K(eye)), new Ring(ep + Vector3.forward * .054f, .072f, .072f, K(eye)) }, Vector3.right, Vector3.up, 28, 0, 0); Part("mat_peeky_glass"); Loft(new[] { new Ring(ep + Vector3.forward * .052f, .064f, .064f, K(eye)) }, Vector3.right, Vector3.up, 28, .002f, .030f);
            }
            // the smile: a strip of teeth that follows the head
            Part("mat_teeth"); int jw = Bone("jaw"); for (int i = -5; i <= 5; i++) { float a = i * .155f; Vector3 c = new(Mathf.Sin(a) * .315f, 2.045f + a * a * .10f, .03f + Mathf.Cos(a) * .315f); Loft(new[] { new Ring(c + Vector3.down * .028f, .021f, .010f, K(hd, jw, .3f), 3), new Ring(c + Vector3.up * .028f, .023f, .011f, K(hd), 3) }, new Vector3(Mathf.Cos(a), 0, -Mathf.Sin(a)), new Vector3(Mathf.Sin(a), 0, Mathf.Cos(a)), 10, .006f, .004f); }
            Part("mat_bow"); int bw = Bone("bow"); foreach (int o in new[] { -1, 1 }) Loft(new[] { new Ring(new Vector3(o * .015f, 1.68f, .27f), .022f, .02f, K(bw)), new Ring(new Vector3(o * .09f, 1.68f, .27f), .06f, .035f, K(bw)), new Ring(new Vector3(o * .15f, 1.68f, .26f), .075f, .03f, K(bw)) }, Vector3.up, Vector3.forward, 14, .01f, .012f); Ball(new Vector3(0, 1.68f, .28f), .034f, bw);
        }
    }
}
