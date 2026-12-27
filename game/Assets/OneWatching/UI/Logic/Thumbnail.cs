// The death screen as a clickbait thumbnail: which title, where everything goes. No scene access. Coordinates are 1280 x 720.
using System;
using System.Collections.Generic;
using UnityEngine;
namespace OneWatching.UI
{
    /// <summary>Which of the 24 titles fits a death. Text is in the lines death_title_01..24.</summary>
    public static class DeathTitles
    {
        public struct Case { public string Cause, Room; public float Looked, Battery; public int Total, Here, Chapter; public bool Speedrun; }
        public const int Count = 24;
        static bool Has(string s, params string[] any) { if (s == null) return false; foreach (var a in any) if (s.IndexOf(a, StringComparison.OrdinalIgnoreCase) >= 0) return true; return false; }
        static readonly string[] basement = { "svc_", "chapel", "mannequin_storage", "archive", "studio", "generator", "boiler", "loading", "stairs_b", "workshop", "costume_store", "trailer", "park", "cat_", "plant" };
        /// <summary>0 = does not fit, higher = made for this.</summary>
        public static int Weight(int title, in Case c)
        {
            bool peeky = Has(c.Cause, "peeky"), man = Has(c.Cause, "mannequin"), vac = Has(c.Cause, "vacuum"), pose = Has(c.Cause, "pose", "breath", "inspect"), toy = Has(c.Cause, "toy") || Has(c.Room, "toy");
            switch (title)
            {
                case 1: return peeky || man ? 3 : 0;
                case 2: return Has(c.Room, "play") ? 9 : 0;
                case 3: return peeky ? 4 : 0;
                case 4: return man ? 4 : 0;
                case 5: return man ? 4 : 0;
                case 6: return peeky ? 3 : 0;
                case 7: return Has(c.Room, "bellamys", "toy", "volt", "coffee", "fitting") ? 5 : 0;
                case 8: return 1;
                case 9: return Has(c.Room, "generator") || (Has(c.Room, "arcade", "bellamys") && c.Chapter >= 2) ? 5 : 0;
                case 10: return c.Total >= 4 ? 3 : 0;
                case 11: return peeky ? 5 : 0;
                case 12: return Has(c.Room, "bellamys", "fitting") ? 7 : 0;
                case 13: return peeky && c.Looked >= 1.5f ? 7 : 0;
                case 14: return Has(c.Room, "cinema") ? 8 : 0;
                case 15: return pose ? 10 : 0;
                case 16: return Has(c.Room, basement) ? 5 : 0;
                case 17: return man && c.Chapter >= 3 ? 4 : 0;
                case 18: return toy ? 8 : 0;
                case 19: return vac ? 12 : 0;
                case 20: return c.Total >= 2 ? 2 : 0;
                case 21: return c.Battery <= 0.02f ? 9 : 0;
                case 22: return 1;
                case 23: return c.Speedrun ? 9 : c.Chapter == 5 ? 5 : 0;
                case 24: return c.Chapter >= 4 ? 3 : 1;
                default: return 0;
            }
        }
        /// <summary>1..24. Titles already used in this run come back only when nothing else fits.</summary>
        public static int Pick(in Case c, ICollection<int> used, int seed)
        {
            var rng = new System.Random(seed); float total = 0; var w = new float[Count + 1];
            for (int pass = 0; pass < 2 && total <= 0; pass++)
                for (int i = 1; i <= Count; i++) { int k = Weight(i, c); w[i] = pass == 0 && used != null && used.Contains(i) ? 0 : k * k; total += w[i]; }
            double at = rng.NextDouble() * total; for (int i = 1; i <= Count; i++) if ((at -= w[i]) < 0 && w[i] > 0) return i;
            return 8;
        }
    }

    /// <summary>One thumbnail design. Same seed, same picture. Bad taste, good rules: the title never covers the circle, the arrow always points at it.</summary>
    public sealed class ThumbLayout
    {
        public const float W = 1280, H = 720; public static readonly Rect Canvas = new(0, 0, W, H);
        public struct Line { public string Text; public Rect Box; public int Accent; /** index of the first accented character, -1 = none; length in AccentLength */ public int AccentLength; }
        public readonly List<Line> Lines = new(); public float FontSize, TitleAngle; public bool Wide; public Rect TitleRect; public int AccentColor;
        public Vector2 Circle; public float CircleRadius, CircleSquash, CircleAngle; public Vector2 ArrowTail, ArrowBend, ArrowTip; public float ArrowWidth;
        /// <summary>The photo is zoomed around the subject: scale and top-left offset of the full frame in canvas units.</summary>
        public float Zoom; public Vector2 PhotoOffset; public bool Border; public int Template; public string Duration;

        // advance widths of ASCII 32..95 in 1/1000 em, measured from the two title fonts
        static readonly int[] anton = { 234, 229, 429, 546, 462, 1057, 520, 214, 291, 291, 452, 355, 236, 311, 229, 405, 494, 331, 494, 494, 494, 494, 494, 494, 494, 494, 242, 245, 321, 311, 321, 492, 864, 485, 479, 474, 493, 412, 399, 485, 499, 227, 466, 472, 397, 746, 498, 486, 472, 494, 477, 461, 396, 474, 469, 712, 484, 446, 410, 318, 405, 318, 474, 365 };
        static readonly int[] bowlby = { 350, 387, 627, 756, 705, 1051, 886, 392, 406, 408, 454, 621, 359, 419, 378, 393, 714, 771, 712, 710, 700, 717, 711, 714, 708, 711, 376, 358, 621, 622, 620, 547, 816, 800, 767, 760, 805, 638, 618, 821, 808, 411, 675, 804, 618, 1071, 843, 803, 746, 802, 762, 725, 644, 789, 759, 1040, 781, 744, 681, 505, 395, 506, 623, 513 };
        public const float LineHeight = 0.98f;
        public static float Width(string s, bool wide, float size) { float w = 0; var t = wide ? bowlby : anton; foreach (char c in s) { int i = char.ToUpperInvariant(c) - 32; w += i >= 0 && i < t.Length ? t[i] : 520; } return w * size / 1000f; }

        /// <summary>Biggest size at which the words fit into the box, trying every number of lines.</summary>
        public static float Fit(string text, bool wide, Vector2 box, float min, float max, List<string> lines)
        {
            var words = text.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries); float best = 0; List<string> keep = null;
            for (int n = 1; n <= 5 && n <= words.Length; n++)
            {
                var l = Wrap(words, wide, n); float widest = 1; foreach (var x in l) widest = Mathf.Max(widest, Width(x, wide, 1f));
                float s = Mathf.Min(box.x / widest, box.y / (l.Count * LineHeight)); if (s > best * 1.04f) { best = s; keep = l; }
            }
            lines.Clear(); if (keep != null) lines.AddRange(keep); return Mathf.Clamp(best, min, max);
        }
        /// <summary>Exactly n lines with the smallest possible longest line.</summary>
        static List<string> Wrap(string[] words, bool wide, int n)
        {
            float lo = 0, hi = Width(string.Join(" ", words), wide, 1f) + 1; foreach (var w in words) lo = Mathf.Max(lo, Width(w, wide, 1f)); var best = Greedy(words, wide, hi);
            for (int k = 0; k < 18; k++) { float mid = (lo + hi) / 2; var g = Greedy(words, wide, mid); if (g.Count <= n) { hi = mid; best = g; } else lo = mid; }
            return best;
        }
        static List<string> Greedy(string[] words, bool wide, float max)
        {
            var r = new List<string>(); string cur = "";
            foreach (var w in words) { string t = cur.Length == 0 ? w : cur + " " + w; if (cur.Length > 0 && Width(t, wide, 1f) > max + 1e-4f) { r.Add(cur); cur = w; } else cur = t; }
            r.Add(cur); return r;
        }

        /// <param name="subject">where the killer is in the frame, 0..1 from the top left; the centre when unknown</param>
        public static ThumbLayout Make(string title, Vector2 subject, int seed)
        {
            var g = new System.Random(seed); float R(float a, float b) => a + (float)g.NextDouble() * (b - a); int I(int n) => g.Next(n);
            var L = new ThumbLayout { Template = I(5), Wide = I(3) == 0, AccentColor = I(3), Border = I(3) == 0, Duration = $"{8 + I(17)}:{I(60):00}" };
            subject = new Vector2(Mathf.Clamp(subject.x, .08f, .92f), Mathf.Clamp(subject.y, .08f, .92f));
            title = title.ToUpperInvariant();
            // title areas: bottom band, top band, left column, right column, tilted corner
            Rect area = L.Template switch { 0 => new(44, 452, 1192, 226), 1 => new(44, 34, 1192, 226), 2 => new(40, 60, 560, 600), 3 => new(680, 60, 560, 560), _ => new(50, 430, 860, 246) };
            L.TitleAngle = L.Template == 4 ? R(-5f, -3f) : L.Template >= 2 ? R(-2f, 1.5f) : 0f;
            var lines = new List<string>(); float size = Fit(title, L.Wide, new Vector2(area.width, area.height), 44, L.Template >= 2 && L.Template <= 3 ? 170 : 190, lines); L.FontSize = size;
            float hh = lines.Count * size * LineHeight, y = L.Template == 1 ? area.yMin : L.Template >= 2 && L.Template <= 3 ? area.center.y - hh / 2 : area.yMax - hh; bool centre = L.Template <= 1 && I(2) == 0; float maxW = 0;
            foreach (var s in lines) maxW = Mathf.Max(maxW, Width(s, L.Wide, size));
            float left = centre ? area.center.x - maxW / 2 : L.Template == 3 ? area.xMax - maxW : area.xMin; L.TitleRect = new Rect(left, y, maxW, hh);
            int al = 0, a0 = 0, n0 = 0; Accent(lines, g, ref al, ref a0, ref n0);
            for (int i = 0; i < lines.Count; i++) { float w = Width(lines[i], L.Wide, size); L.Lines.Add(new Line { Text = lines[i], Box = new Rect(centre ? area.center.x - w / 2 : left, y + i * size * LineHeight, w, size * LineHeight), Accent = i == al ? a0 : -1, AccentLength = i == al ? n0 : 0 }); }
            // the photo: put the subject into the free part of the picture
            Rect free = L.Template switch { 0 => new(120, 70, 1040, 330), 1 => new(120, 330, 1040, 320), 2 => new(700, 120, 460, 460), 3 => new(120, 120, 460, 460), _ => new(330, 70, 830, 300) };
            L.CircleRadius = R(84, 118); L.CircleSquash = R(.8f, .96f); L.CircleAngle = R(-20, 20);
            // where the middle of the circle may be: inside the picture and clear of the title. A tall title makes a smaller circle
            var tr = L.TitleRect; const float gap = 10; Rect room = L.Template switch { 1 => Rect.MinMaxRect(0, tr.yMax, W, H), 2 => Rect.MinMaxRect(tr.xMax, 0, W, H), 3 => Rect.MinMaxRect(0, 0, tr.xMin, H), _ => Rect.MinMaxRect(0, 0, W, tr.yMin - (L.Template == 4 ? 34 : 0)) };
            L.CircleRadius = Mathf.Max(64, Mathf.Min(L.CircleRadius, Mathf.Min(room.width, room.height) / 2 - gap)); float pad = L.CircleRadius + gap;
            Vector2 In(Vector2 p) => new(Mid(p.x, room.xMin + pad, room.xMax - pad), Mid(p.y, room.yMin + pad, room.yMax - pad)); static float Mid(float v, float a, float b) => a > b ? (a + b) / 2 : Mathf.Clamp(v, a, b);
            Vector2 want = In(new Vector2(R(Mathf.Lerp(free.xMin, free.xMax, .3f), Mathf.Lerp(free.xMin, free.xMax, .7f)), R(Mathf.Lerp(free.yMin, free.yMax, .4f), Mathf.Lerp(free.yMin, free.yMax, .6f))));
            L.Zoom = R(1.18f, 1.55f); L.PhotoOffset = Offset(subject, want, L.Zoom); L.Circle = In(new Vector2(L.PhotoOffset.x + subject.x * W * L.Zoom, L.PhotoOffset.y + subject.y * H * L.Zoom));
            // the arrow: from the roomier side, never over the title
            L.ArrowWidth = R(24, 34); float bestScore = float.MinValue;
            for (int k = 0; k < 24; k++)
            {
                float a = k / 24f * Mathf.PI * 2 + R(-.1f, .1f), len = R(190, 290); Vector2 dir = new(Mathf.Cos(a), Mathf.Sin(a)), tip = L.Circle + dir * (L.CircleRadius + 16), tail = tip + dir * len, side = new(-dir.y, dir.x), bend = (tip + tail) / 2 + side * R(-70, 70);
                float score = -Mathf.Abs(Mathf.Abs(dir.y) - .45f) * 60 + R(0, 40);
                foreach (var p in new[] { tail, bend, tip }) { if (p.x < 24 || p.x > W - 24 || p.y < 24 || p.y > H - 24) score -= 1000; if (Grow(L.TitleRect, 14).Contains(p)) score -= 700; }
                for (int q = 1; q < 8; q++) if (Grow(L.TitleRect, 6).Contains(Bezier(tail, bend, tip, q / 8f))) score -= 300;
                if (score > bestScore) { bestScore = score; L.ArrowTail = tail; L.ArrowBend = bend; L.ArrowTip = tip; }
            }
            return L;
        }
        /// <summary>Moves the zoomed photo so the subject lands near "want" while the photo still covers the whole canvas.</summary>
        static Vector2 Offset(Vector2 s, Vector2 want, float z) => new(Mathf.Clamp(want.x - s.x * W * z, W - W * z, 0), Mathf.Clamp(want.y - s.y * H * z, H - H * z, 0));
        public static Vector2 Bezier(Vector2 a, Vector2 b, Vector2 c, float t) => (1 - t) * (1 - t) * a + 2 * (1 - t) * t * b + t * t * c;
        static Rect Grow(Rect r, float m) => new(r.x - m, r.y - m, r.width + 2 * m, r.height + 2 * m);
        /// <summary>One word gets the loud colour: a long one, never a small connecting word.</summary>
        static void Accent(List<string> lines, System.Random g, ref int line, ref int start, ref int len)
        {
            var c = new List<(int, int, int)>(); int longest = 0;
            for (int i = 0; i < lines.Count; i++) for (int k = 0; k < lines[i].Length;) { int e = lines[i].IndexOf(' ', k); if (e < 0) e = lines[i].Length; int n = e - k; if (n >= 4) c.Add((i, k, n)); longest = Mathf.Max(longest, n); k = e + 1; }
            c.RemoveAll(x => x.Item3 < longest - 3); if (c.Count == 0) { len = 0; return; } (line, start, len) = c[g.Next(c.Count)];
        }
    }
}
