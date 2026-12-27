using System;
using System.Collections.Generic;
using UnityEngine;
namespace OneWatching.World
{
    /// <summary>Where the light sources are. Answers how bright a point is, and which fixtures matter for things that move.</summary>
    public sealed class LightField
    {
        public struct Fixture { public Vector3 Pos; public Color Color; public float Intensity, Range; public LightLayer Layer; public int Zone; }
        readonly List<Fixture>[] byZone; readonly int[] best; readonly float[] bestScore;
        public LightField(int zones, int pool = 8) { byZone = new List<Fixture>[zones]; for (int i = 0; i < zones; i++) byZone[i] = new(); best = new int[pool]; bestScore = new float[pool]; }
        public void Add(Fixture f) { if (f.Zone >= 0 && f.Zone < byZone.Length) byZone[f.Zone].Add(f); }
        public int CountIn(int zone) => byZone[zone].Count; public void Clear(int zone) => byZone[zone].Clear();
        public Fixture At(int zone, int i) => byZone[zone][i];

        /// <summary>Smooth window that reaches zero at the range, close to inverse square before.</summary>
        public static float Falloff(float dist, float range) { if (range <= 0 || dist >= range) return 0; float k = dist / range, w = 1 - k * k * k * k; return w * w / (1 + dist * dist * .16f); }
        /// <summary>Colour of a white lamp. 4000 and more is the plain white of the mall, 2200 a candle.</summary>
        public static Color Kelvin(float k) { float w = Mathf.InverseLerp(4000, 2200, k <= 0 ? 4000 : k); return new Color(1, Mathf.Lerp(1, .72f, w), Mathf.Lerp(1, .38f, w)); }
        /// <summary>Light sum to the 0..1 of IWorld.LightAt. 0.4 and more reads as "in the light".</summary>
        public static float Tone(float e) => 1 - Mathf.Exp(-Mathf.Max(0, e));
        public float Sum(int zone, Vector3 p, LightRig rig)
        {
            if (zone < 0) return 0; float e = 0; var l = byZone[zone]; float emer = rig.Get(zone, LightLayer.Emergency);
            for (int i = 0; i < l.Count; i++) { var f = l[i]; float k = f.Layer == LightLayer.Main ? rig.MainAt(zone, f.Pos) : emer; if (k > .001f) e += k * f.Intensity * Falloff((f.Pos - p).magnitude, f.Range); }
            return e;
        }
        /// <summary>Panels every 4 m, for zones whose art gives no fixture list.</summary>
        public void Grid(int zone, Rect r, float ceiling, Func<Vector2, bool> free, float step = 4f, float intensity = 1.25f)
        {
            int nx = Mathf.Max(1, Mathf.RoundToInt(r.width / step)), nz = Mathf.Max(1, Mathf.RoundToInt(r.height / step));
            for (int x = 0; x < nx; x++) for (int z = 0; z < nz; z++)
            { var c = new Vector2(r.xMin + (x + .5f) * r.width / nx, r.yMin + (z + .5f) * r.height / nz); if (free == null || free(c)) Add(new Fixture { Pos = new Vector3(c.x, ceiling - .06f, c.y), Color = Color.white, Intensity = intensity, Range = 7.5f, Layer = LightLayer.Main, Zone = zone }); }
        }
        /// <summary>The strongest fixtures around a point, for the light pool. Fixtures in use get a bonus so that lights do not hop.</summary>
        public int Nearest(Vector3 p, LightRig rig, RoomMask zonesNear, Fixture[] result, int max, Fixture[] current, int currentCount)
        {
            max = Mathf.Min(max, Mathf.Min(best.Length, result.Length)); int n = 0;
            for (int z = 0; z < byZone.Length; z++)
            {
                if (!zonesNear.Has(z)) continue; var l = byZone[z]; float emer = rig.Get(z, LightLayer.Emergency);
                for (int i = 0; i < l.Count; i++)
                {
                    var f = l[i]; float k = f.Layer == LightLayer.Main ? rig.MainAt(z, f.Pos) : emer; if (k < .01f) continue;
                    float d2 = (f.Pos - p).sqrMagnitude; if (d2 > 400f) continue; float s = k * f.Intensity / (4f + d2); for (int c = 0; c < currentCount; c++) if (current[c].Pos == f.Pos) { s *= 1.3f; break; }
                    if (n == max && s <= bestScore[n - 1]) continue; int at = n < max ? n++ : n - 1; while (at > 0 && bestScore[at - 1] < s) { bestScore[at] = bestScore[at - 1]; result[at] = result[at - 1]; at--; }
                    bestScore[at] = s; result[at] = f;
                }
            }
            return n;
        }
        /// <summary>Light of one lamp on a point. angle 0 = bulb, else the full cone in degrees.</summary>
        public static float LampAt(Vector3 lamp, Vector3 dir, float intensity, float range, float angle, Vector3 p)
        {
            var d = p - lamp; float dist = d.magnitude, e = intensity * 1.6f * Falloff(dist, range); if (e <= 0 || angle <= 0 || dist < .05f) return e;
            float half = angle * .5f, a = Vector3.Angle(dir, d); return e * Mathf.Clamp01((half - a) / Mathf.Max(2f, half * .25f));
        }
    }
}
