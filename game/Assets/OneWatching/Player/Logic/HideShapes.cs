using UnityEngine;
namespace OneWatching.PlayerLogic
{
    /// <summary>What hangs, stands or closes in front of the eyes inside a hiding place, painted on a small sphere round the head. Angles in degrees from the middle of the opening: yaw to the right, pitch down. a = 1 is solid, 0 is open.</summary>
    public static class HideShapes
    {
        public const float Radius = .5f;
        /// <summary>Kinds whose walls are real (seats) paint nothing.</summary>
        public static bool Paints(HideView v) => v is not HideView.Ankles;
        /// <summary>What is painted takes the place of this part of the thing he is in: the door of the locker, the drawn curtain of the shower. The model itself is closed and has no gap; drawn as well, it would stand right behind the gap that is painted.</summary>
        /// <param name="type">of the prop</param><param name="part">name of the piece of its model</param>
        public static bool Replaces(HideView v, string type, string part) => v switch
        {
            HideView.Slats or HideView.Hole or HideView.Cloth or HideView.Dark or HideView.Slits => true,
            HideView.Floor => type.Contains("bed"), // the blanket hangs to the floor
            HideView.Gap => part.StartsWith("curtain", System.StringComparison.OrdinalIgnoreCase) || type == "photo_backdrop",
            HideView.Window => part.StartsWith("curtain", System.StringComparison.OrdinalIgnoreCase),
            _ => false
        };
        /// <summary>Leaning to the opening looks through another hole than sitting still: the gap under the door, the lid held ajar.</summary>
        public static bool OwnPeek(HideView v) => v is HideView.UnderDoor or HideView.Balls or HideView.Dark;
        /// <summary>Where the eyes go when he leans: to the right, up, forward, in metres from where they rest.</summary>
        public static Vector3 Lean(HideView v, float eye) => v switch { HideView.UnderDoor => new Vector3(0f, .36f - eye, .16f), HideView.Balls => new Vector3(0f, .34f, 0f), HideView.Dark => new Vector3(0f, 0f, .12f), HideView.Floor => new Vector3(0f, -.04f, .34f), HideView.Ankles => new Vector3(0f, .42f, .06f), HideView.Window => new Vector3(0f, .02f, .22f), _ => new Vector3(0f, 0f, .27f) };

        /// <param name="cloth">the opening is half closed by a red curtain, as in the photo booth: to the right of the gap its folds are seen from behind</param>
        public static Color Paint(HideView v, bool peek, float yaw, float pitch, int seed, bool cloth = false)
        {
            float ay = Mathf.Abs(yaw);
            switch (v)
            {
                case HideView.Slits: { Stripe(yaw, 17f, 4.2f, seed, out float gap, out float tone, out int n); float a = (1f - gap) * Band(pitch, -34f, 48f, 5f); return Cloth(n, tone * .8f, a); }
                case HideView.Bags: { Stripe(yaw, 26f, 2.2f, seed, out float gap, out float tone, out _); float a = Mathf.Lerp(.9f, .1f, gap) * Band(pitch, -38f, 52f, 5f); return Grey(.20f + .10f * tone, a, .02f); }
                case HideView.Gap: { float w = 3.4f + .9f * Mathf.Sin(pitch * .09f + seed) + .02f * Mathf.Max(0f, pitch), c = 1.5f * Mathf.Sin(pitch * .05f), fold = .5f + .5f * Mathf.Sin(yaw * .62f + 1.7f * Mathf.Sin(yaw * .13f)); return Grey(.05f + .09f * fold, Mathf.Clamp01((Mathf.Abs(yaw - c) - w) / 1.6f) * Edge(ay, 52f, 4f), .03f); }
                case HideView.UnderDoor:
                    if (peek) return Grey(.10f, 1f - Band(pitch, 4f, 40f, 1.5f) * Edge(ay, 50f, 3f), .01f);
                    return Grey(.13f, Edge(ay, 37f, .8f) * Band(pitch, -24f, 60f, .8f) * (1f - .85f * Mathf.Clamp01(1f - Mathf.Abs(ay - 35.2f) / .8f)), .01f);
                case HideView.Floor: return Grey(.06f, 1f - Band(pitch, -7f + 1.2f * Mathf.Sin(yaw * .21f + seed), 70f, 3f), .02f);
                case HideView.Hole: { float r = Mathf.Sqrt(yaw * yaw / 56f + pitch * pitch / 24f), crack = .5f * Mathf.Clamp01(1f - Mathf.Abs(yaw + 31f + pitch * .1f) / .5f) * Band(pitch, -18f, 26f, 6f); return Grey(.10f + .015f * Mathf.Sin(yaw * 1.9f), Mathf.Clamp01((r - 1f) / .22f) * (1f - crack), .035f); }
                case HideView.Slats: { float t = Mathf.Repeat(pitch + 60f, 5.2f), open = Mathf.Clamp01(Mathf.Min(t - 1.4f, 4f - t) / .45f) * Edge(ay, 27f, .8f) * Band(pitch, -14f, 25f, .5f); return Grey(.09f + .05f * Mathf.Clamp01(t / 1.4f), 1f - open, 0f); }
                case HideView.Window when cloth && yaw > 30f:
                {
                    // Deep folds that hang from the rail: each a little wider or narrower than the next, wavering towards the hem, the edge of the cloth rolled and a shade lighter. The weave shows as fine threads.
                    float hem = 37.5f + 1.3f * Mathf.Sin(pitch * .06f + seed) + .025f * Mathf.Max(0f, pitch), x = (yaw - hem) * .74f + 1.3f * Mathf.Sin(yaw * .17f + seed) + .35f * Mathf.Sin(pitch * .045f), fold = .5f + .5f * Mathf.Sin(x), t = (.22f + .78f * fold * fold) * (.9f + .1f * Mathf.Sin(pitch * 11f + yaw * 2f)) * Mathf.Lerp(1f, .72f, Mathf.Clamp01((pitch - 10f) / 50f)); t = Mathf.Max(t, .85f * Mathf.Clamp01(1f - Mathf.Abs(yaw - hem - 1f) / 1.2f));
                    float over = 1f - Band(pitch, -22f, 80f, 3f), side = Mathf.Clamp01((yaw - hem) / .9f); var red = new Color(.05f + .19f * t, .045f * (1f - t * .3f), .04f * (1f - t * .25f), 1f); var c = Color.Lerp(red, Grey(.07f + .05f * Mathf.Sin(yaw * .7f), 1f, .02f), over); c.a = Mathf.Max(over, side); return c; // over the opening the same board as on the left
                }
                case HideView.Window: return Grey(.07f + .05f * Mathf.Sin(yaw * .7f), 1f - Edge(yaw, 40f, 5f) * Edge(-yaw, 58f, 2f) * Band(pitch, -22f, 80f, 3f), .02f);
                case HideView.Balls: return Balls(yaw, pitch, seed, peek ? 16f : -27f);
                case HideView.Cloth:
                {
                    // Two edges meet before his face and do not quite close: a slit he can look through, wider at the bottom, with a darker hem. The rest is thin enough for a shadow that passes
                    float mid = -3f + 2.2f * Mathf.Sin(pitch * .06f + seed), wide = Mathf.Lerp(2.2f, 5.2f, Mathf.InverseLerp(-30f, 42f, pitch)) * Band(pitch, -34f, 64f, 14f), off = Mathf.Abs(yaw - mid), slit = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(wide * .72f, wide, off)), hem = 1f - .55f * (1f - Mathf.Clamp01((off - wide) / 2.4f)); float fold = .5f + .5f * Mathf.Sin(yaw * .11f + 2f * Mathf.Sin(yaw * .031f + pitch * .02f + seed)); return Grey((.34f + .14f * fold) * hem, (.76f + .14f * fold) * slit * Band(pitch, -90f, 58f, 8f), .02f);
                }
                case HideView.Dark: return Grey(.02f, peek ? 1f - Mathf.Clamp01((3.2f - ay) / .9f) * Band(pitch, -34f, 40f, 4f) : 1f, 0f);
                default: return new Color(0f, 0f, 0f, 0f);
            }
        }
        /// <summary>1 inside the limit, 0 outside.</summary>
        static float Edge(float x, float limit, float soft) => Mathf.Clamp01((limit - x) / soft); static float Band(float x, float from, float to, float soft) => Mathf.Clamp01((x - from) / soft) * Mathf.Clamp01((to - x) / soft);
        static Color Grey(float v, float a, float warm) => new(v + warm, v, Mathf.Max(0f, v - warm), Mathf.Clamp01(a));
        static readonly Color[] coats = { new(.26f, .16f, .11f), new(.12f, .15f, .22f), new(.20f, .21f, .17f), new(.30f, .24f, .15f), new(.16f, .13f, .15f) };
        static Color Cloth(int n, float tone, float a) { var c = coats[(int)(Ease.Hash(n * 7 + 3) * coats.Length) % coats.Length]; return new Color(c.r * tone, c.g * tone, c.b * tone, Mathf.Clamp01(a)); }
        /// <summary>Things that hang side by side: none as wide as its neighbour, and nearly always one gap right in front.</summary>
        static void Stripe(float yaw, float width, float gapWidth, int seed, out float gap, out float tone, out int n)
        {
            float x = yaw / width + 100f; n = Mathf.FloorToInt(x + .5f); float near = x - n, shift = n == 100 ? 0f : (Ease.Hash(seed + n) - .5f) * .3f, half = gapWidth / width * .5f * (n == 100 ? 1f : .35f + 1.1f * Ease.Hash(seed + n * 13)), d = Mathf.Abs(near - shift); gap = Mathf.Clamp01((half - d) * width / .9f + .5f); tone = Mathf.Lerp(.35f, 1f, Mathf.Clamp01(d * 3.2f));
        }
        static readonly Color[] balls = { new(.55f, .09f, .07f), new(.62f, .45f, .06f), new(.08f, .20f, .50f), new(.09f, .38f, .16f) };
        static Color Balls(float yaw, float pitch, int seed, float top)
        {
            const float size = 21f; float px = yaw / size, py = pitch / size, best = 9f; int id = 0; int cx = Mathf.FloorToInt(px), cy = Mathf.FloorToInt(py);
            for (int j = -1; j <= 1; j++) for (int i = -1; i <= 1; i++) { int k = (cx + i) * 73 + (cy + j) * 179 + seed; float dx = cx + i + .5f + .3f * (Ease.Hash(k) - .5f) - px, dy = cy + j + .5f + .3f * (Ease.Hash(k + 5) - .5f) - py, d = Mathf.Sqrt(dx * dx + dy * dy); if (d < best) { best = d; id = k; } }
            var c = balls[(int)(Ease.Hash(id + 9) * balls.Length) % balls.Length]; float r = best / .47f, shade = .06f + .94f * Mathf.Sqrt(Mathf.Max(0f, 1f - r * r)); return new Color(c.r * shade, c.g * shade, c.b * shade, Mathf.Clamp01((pitch - top - 6f * (best - .3f)) / 2.5f));
        }
    }
}
