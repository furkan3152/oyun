using System.Collections.Generic;
using UnityEngine;
namespace OneWatching.World
{
    /// <summary>Breaks a pane into pieces that fit together: small near the impact, long towards the frame. 2D, deterministic.</summary>
    public static class Shards
    {
        public static List<List<Vector2>> Cut(Rect pane, Vector2 impact, int rings, int seed)
        {
            var rng = new System.Random(seed); float R() => (float)rng.NextDouble(); var sites = new List<Vector2>(); float max = 0;
            foreach (var c in new[] { pane.min, pane.max, new Vector2(pane.xMin, pane.yMax), new Vector2(pane.xMax, pane.yMin) }) max = Mathf.Max(max, (c - impact).magnitude);
            sites.Add(impact);
            for (int i = 1; i <= rings; i++)
            {
                float r = max * Mathf.Pow(i / (float)rings, 1.7f); int n = 5 + Mathf.Min(i, 5) * 2; float turn = R() * 6.28f;
                for (int k = 0; k < n; k++) { float a = turn + (k + (R() - .5f) * .7f) / n * Mathf.PI * 2, d = r * (.82f + .36f * R()); var p = impact + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * d; if (pane.Contains(p)) sites.Add(p); }
            }
            var cells = new List<List<Vector2>>(); var a0 = new List<Vector2>(); var b0 = new List<Vector2>();
            for (int i = 0; i < sites.Count; i++)
            {
                a0.Clear(); a0.Add(pane.min); a0.Add(new Vector2(pane.xMax, pane.yMin)); a0.Add(pane.max); a0.Add(new Vector2(pane.xMin, pane.yMax));
                for (int k = 0; k < sites.Count && a0.Count > 2; k++)
                {
                    if (k == i) continue; Vector2 n = sites[k] - sites[i], m = (sites[k] + sites[i]) * .5f; if (n.sqrMagnitude < 1e-6f) { if (k < i) a0.Clear(); continue; }
                    b0.Clear(); for (int e = 0; e < a0.Count; e++)
                    {
                        var p = a0[e]; var q = a0[(e + 1) % a0.Count]; float dp = Vector2.Dot(p - m, n), dq = Vector2.Dot(q - m, n);
                        if (dp <= 0) b0.Add(p); if (dp < 0 && dq > 0 || dp > 0 && dq < 0) b0.Add(Vector2.Lerp(p, q, dp / (dp - dq)));
                    }
                    (a0, b0) = (b0, a0);
                }
                if (a0.Count > 2 && Area(a0) > 1e-5f) cells.Add(new List<Vector2>(a0));
            }
            return cells;
        }
        public static float Area(List<Vector2> p) { float a = 0; for (int i = 0; i < p.Count; i++) { var q = p[(i + 1) % p.Count]; a += p[i].x * q.y - q.x * p[i].y; } return Mathf.Abs(a) * .5f; }
        public static Vector2 Centre(List<Vector2> p) { var c = Vector2.zero; foreach (var v in p) c += v; return c / p.Count; }
    }

    /// <summary>One falling piece: tumbles, hits the floor once hard and once soft, then lies flat.</summary>
    public struct Falling
    {
        public Vector3 Pos, Vel, Spin; public Quaternion Rot; public float Delay, Floor; public int Bounces; public bool Rest;
        /// <summary>Returns the impact speed when it hits, else 0.</summary>
        public float Tick(float dt)
        {
            if (Rest) return 0; if (Delay > 0) { Delay -= dt; return 0; }
            Vel += Vector3.down * (9.81f * dt); Pos += Vel * dt; float w = Spin.magnitude; if (w > .001f) Rot = Quaternion.AngleAxis(w * dt, Spin / w) * Rot;
            if (Pos.y > Floor) return 0; float v = -Vel.y; Pos.y = Floor; Bounces++;
            if (Bounces > 2 || v < 1.2f) { Rest = true; Vel = Spin = Vector3.zero; var up = Rot * Vector3.up; var flat = up.y >= 0 ? Vector3.up : Vector3.down; Rot = Quaternion.FromToRotation(up, flat) * Rot; return v; }
            Vel = new Vector3(Vel.x * .55f, v * .16f, Vel.z * .55f); Spin *= .45f; return v;
        }
    }
}
