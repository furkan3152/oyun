// The cheap filter every thumbnail gets: brighter, louder, darker edges. Horror frames are nearly black, so the exposure is found from the picture itself.
using System;
using System.Collections.Generic;
using UnityEngine;
namespace OneWatching.UI
{
    public static class CheapFilter
    {
        /// <summary>Luma below which the given share of all pixels lies, 0..255.</summary>
        public static int Percentile(Color32[] p, float share) { var h = new int[256]; int n = 0; for (int i = 0; i < p.Length; i += 3) { h[(p[i].r * 54 + p[i].g * 183 + p[i].b * 19) >> 8]++; n++; } int want = (int)(n * share), sum = 0; for (int i = 0; i < 256; i++) if ((sum += h[i]) >= want) return i; return 255; }
        public static float Gain(Color32[] p) => Mathf.Clamp(215f / Mathf.Max(12, Percentile(p, .985f)), 1f, 5.5f);
        public static void Apply(Color32[] p, int w, int h)
        {
            float gain = Gain(p); var curve = new float[256]; for (int i = 0; i < 256; i++) { float v = Mathf.Min(1, i / 255f * gain); v = Mathf.Pow(v, .82f); curve[i] = Mathf.Lerp(v, v * v * (3 - 2 * v), .55f) * 255f; }
            for (int y = 0; y < h; y++)
            {
                float dy = (y / (h - 1f) - .5f) * 2; dy *= dy;
                for (int x = 0; x < w; x++)
                {
                    int i = y * w + x; var c = p[i]; float r = curve[c.r], g = curve[c.g], b = curve[c.b], l = r * .21f + g * .72f + b * .07f, dx = (x / (w - 1f) - .5f) * 2, v = 1f - .42f * Mathf.Max(0, dx * dx + dy - .55f);
                    p[i] = new Color32(B((l + (r - l) * 1.5f) * v), B((l + (g - l) * 1.45f) * v), B((l + (b - l) * 1.5f) * v), 255);
                }
            }
        }
        static byte B(float v) => (byte)(v <= 0 ? 0 : v >= 255 ? 255 : v);
    }

    /// <summary>A camera point as a place on the picture, 0..1 from the top left; the middle when it is behind the camera.</summary>
    public static class Project
    {
        public static Vector2 Point(Vector3 viewport) => viewport.z <= 0.05f ? new Vector2(.5f, .45f) : new Vector2(Mathf.Clamp01(viewport.x), Mathf.Clamp01(1 - viewport.y));
        /// <summary>Marker position on the panel. Points outside slide along an oval border; edge says so.</summary>
        public static Vector2 Marker(Vector3 viewport, Vector2 panel, float margin, out bool edge)
        {
            Vector2 c = panel / 2, p = new((viewport.x - .5f) * panel.x, (.5f - viewport.y) * panel.y); if (viewport.z < 0) p = p.sqrMagnitude < 1 ? new Vector2(0, 1) : -p; Vector2 half = c - new Vector2(margin, margin);
            edge = viewport.z < 0 || Mathf.Abs(p.x) > half.x || Mathf.Abs(p.y) > half.y; if (!edge) return c + p; float k = Mathf.Sqrt(p.x * p.x / (half.x * half.x) + p.y * p.y / (half.y * half.y)); return c + p / Mathf.Max(k, 1e-4f);
        }
    }

    /// <summary>Room for the words over the picture. With large letters everything grows out of its own corner; what is in the way moves, nothing is written over something else.</summary>
    public static class WordRoom
    {
        public const float Gap = 12f; /** what the wide columns left and right may take: together not more than the picture */ public static float Column(float picture, float size) => Mathf.Min(430f, (picture / 2f - 75f) / Mathf.Max(.5f, size));
        /// <summary>How many lines of chat fit: large letters, few lines. The rest is on his phone.</summary>
        public static int Lines(int normal, float size) => size <= 1f ? normal : Mathf.Max(normal / 3, Mathf.RoundToInt(normal / Mathf.Pow(size, 1.5f)));
        public static bool Beside(Rect a, Rect b) => a.width <= 0f || b.width <= 0f || a.xMax <= b.xMin || b.xMax <= a.xMin; public static bool Over(Rect a, Rect b) => !Beside(a, b) && a.yMax > b.yMin && b.yMax > a.yMin;
        /// <summary>How far it has to go up to stand above the first of these it would reach. They stand below it: what ends above it is not in its way, unless it gets there on the way up.</summary>
        public static float Up(Rect r, IReadOnlyList<Rect> below)
        {
            float up = 0f; bool moved = true; for (int n = 0; n <= below.Count && moved; n++) { moved = false; foreach (var b in below) if (!Beside(r, b) && b.yMax > r.yMin - up && r.yMax - up + Gap > b.yMin + .5f) { up = Mathf.Round(r.yMax + Gap - b.yMin); moved = true; } } return Mathf.Max(0f, up);
        }
        /// <summary>A caption goes to where nothing is written: down in the upper half, up in the lower. It never leaves the picture at the sides.</summary>
        public static Vector2 Caption(Vector2 at, Vector2 size, Vector2 picture, IReadOnlyList<Rect> taken)
        {
            float half = size.x / 2f + 20f; at.x = half * 2f > picture.x ? picture.x / 2f : Mathf.Clamp(at.x, half, picture.x - half); if (size.x <= 0f) return at; bool down = at.y < picture.y * .4f; var start = at;
            for (int turn = 0; turn < 2; turn++, down = !down)
            {
                at = start; bool moved = true; for (int n = 0; n <= taken.Count && moved; n++) { moved = false; var r = new Rect(at - size / 2f, size); foreach (var t in taken) if (Over(r, t)) { at.y = down ? t.yMax + size.y / 2f + 6f : t.yMin - size.y / 2f - 6f; r.y = at.y - size.y / 2f; moved = true; } }
                if (at.y - size.y / 2f >= 0f && at.y + size.y / 2f <= picture.y) return at;
            }
            // full from top to bottom: beside the words, on the side that is nearer to the sound
            foreach (var t in taken) foreach (float x in start.x < picture.x / 2f ? new[] { t.xMin - size.x / 2f - 6f, t.xMax + size.x / 2f + 6f } : new[] { t.xMax + size.x / 2f + 6f, t.xMin - size.x / 2f - 6f })
            {
                if (x < half || x > picture.x - half) continue; var r = new Rect(x - size.x / 2f, start.y - size.y / 2f, size.x, size.y); bool free = true; foreach (var o in taken) free &= !Over(r, o); if (free) return new Vector2(x, start.y);
            }
            return start;
        }
    }

    /// <summary>What the player does on the channel page, as events for the story. The page itself only draws.</summary>
    public sealed class ChannelFlow
    {
        public int Refreshes { get; private set; } public bool Landed { get; private set; } public bool Opened { get; private set; } bool subs; float idle, busy = -1; readonly Action<string> say; readonly Func<bool> may; public const float IdleAfter = 15f, Loading = .7f; public bool Busy => busy >= 0;
        /** done: how often he has refreshed it already, when the page is opened again */ public ChannelFlow(Action<string> say, Func<bool> may, int done = 0) { this.say = say; this.may = may; Refreshes = done; }
        public bool Refresh() { if (Busy) return false; idle = 0; busy = 0; return true; }
        public void Subs() { idle = 0; if (subs) return; subs = true; say?.Invoke("subs"); }
        public void Open() { idle = 0; if (!Landed || Opened) return; Opened = true; say?.Invoke("comment_open"); }
        public void Touch() => idle = 0;
        /// <returns>true when the page must be drawn again</returns>
        public bool Tick(float dt)
        {
            if (busy >= 0) { busy += dt; if (busy < Loading) return false; busy = -1; Refreshes++; if (!Landed && Refreshes >= 3 && (may?.Invoke() ?? true)) Land(); say?.Invoke("refresh:" + Refreshes); return true; }
            idle += dt; if (!Landed && Refreshes >= 3 && (may?.Invoke() ?? true)) { Land(); return true; } // it also arrives by itself: the page is live
            if (idle < IdleAfter || Landed) return false; say?.Invoke("idle_refresh"); Refresh(); return true;
        }
        void Land() { Landed = true; say?.Invoke("comment"); }
    }

    /// <summary>The evidence player: play, pause, scrub. It stops once where the height question is asked.</summary>
    public sealed class EvidenceFlow
    {
        public readonly float Seconds, StopAt; public float T { get; private set; } public bool Playing { get; private set; } = true; public bool Ruler { get; private set; } public bool Done { get; private set; } float held;
        public EvidenceFlow(float seconds, float rulerAt) { Seconds = Mathf.Max(1, seconds); StopAt = rulerAt; }
        public float Share => T / Seconds; public void Toggle() { if (!Done) { Playing = !Playing; held = 0; } }
        public void Seek(float share) { T = Mathf.Clamp01(share) * Seconds; held = 0; if (StopAt >= 0 && Share < StopAt - .02f) Ruler = false; }
        public void Step(float seconds) => Seek((T + seconds) / Seconds);
        public void Tick(float dt)
        {
            if (Done) return; if (!Playing) { if (Ruler && (held += dt) > 7f) { held = 0; Playing = true; } return; }
            float before = Share; T = Mathf.Min(Seconds, T + dt); if (StopAt >= 0 && !Ruler && before <= StopAt && Share >= StopAt) { Ruler = true; Playing = false; held = 0; } if (T >= Seconds) { Done = true; Playing = false; }
        }
    }
}
