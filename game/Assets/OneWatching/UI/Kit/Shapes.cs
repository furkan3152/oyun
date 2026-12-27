// Things USS cannot draw: camcorder corners, battery, focus brackets, thumbnail arrow and circle, tape noise. All vector, so they stay sharp from 720p to 4K.
using System;
using UnityEngine;
using UnityEngine.UIElements;
namespace OneWatching.UI
{
    /// <summary>An element that draws itself with a function.</summary>
    public sealed class Art : VisualElement
    {
        readonly Action<Painter2D, float, float> draw;
        public Art(string cls, Action<Painter2D, float, float> draw) { this.draw = draw; this.Cls(cls); pickingMode = PickingMode.Ignore; generateVisualContent += Paint; }
        void Paint(MeshGenerationContext c) { float w = contentRect.width, h = contentRect.height; if (w < 1f || h < 1f) return; draw(c.painter2D, w, h); }
    }

    /// <summary>
    /// The soft dark field a camcorder of the nineties lays under the letters of its display. Full under the text, gone a finger's breadth beside it. In a dark room nobody sees it; on a white floor it is what makes the letters readable.
    /// First child of what it lies under; it takes no room of its own.
    /// </summary>
    public sealed class Shade : VisualElement
    {
        /** the project mixes in linear light: this much black looks like a little more than half */ public const float Dark = .87f; public const float Soft = 26f; const int Rings = 6, Turn = 4, Round = 4 * (Turn + 1);
        public Shade(string cls = null) { this.Cls("shade").Cls(cls); pickingMode = PickingMode.Ignore; generateVisualContent += Paint; }
        /// <summary>How dark it is this far inside its edge, 0..1.</summary>
        public static float At(float inside) { float k = Mathf.Clamp01(inside / Soft); return k * k * (3f - 2f * k); }
        void Paint(MeshGenerationContext c)
        {
            float w = contentRect.width, h = contentRect.height; if (w < 4f || h < 4f) return; float soft = Mathf.Min(Soft, Mathf.Min(w, h) / 2f - .5f); var m = c.Allocate(Rings * Round, (Rings - 1) * Round * 6 + (Round - 2) * 3);
            for (int r = 0; r < Rings; r++)
            {
                float k = r / (Rings - 1f), d = (1f - k) * soft; var tint = new Color(0f, 0f, 0f, Dark * At(k * Soft));
                for (int i = 0; i < Round; i++) { int q = i / (Turn + 1); float a = (180f + 90f * q + 90f * (i % (Turn + 1)) / Turn) * Mathf.Deg2Rad; m.SetNextVertex(new Vertex { position = new Vector3((q is 0 or 3 ? soft : w - soft) + Mathf.Cos(a) * d, (q < 2 ? soft : h - soft) + Mathf.Sin(a) * d, Vertex.nearZ), tint = tint }); }
            }
            for (int r = 0; r < Rings - 1; r++) for (int i = 0; i < Round; i++) { int a = r * Round + i, b = r * Round + (i + 1) % Round; Tri(a, b, b + Round); Tri(a, b + Round, a + Round); } for (int i = 1; i < Round - 1; i++) { int o = (Rings - 1) * Round; Tri(o, o + i, o + i + 1); }
            void Tri(int a, int b, int d) { m.SetNextIndex((ushort)a); m.SetNextIndex((ushort)b); m.SetNextIndex((ushort)d); }
        }
    }

    public static class Shapes
    {
        static Vector2 V(float x, float y) => new(x, y);
        public static void Path(Painter2D p, bool close, params Vector2[] v) { p.BeginPath(); p.MoveTo(v[0]); for (int i = 1; i < v.Length; i++) p.LineTo(v[i]); if (close) p.ClosePath(); }
        public static void Box(Painter2D p, float x, float y, float w, float h, Color c) { p.fillColor = c; Path(p, true, V(x, y), V(x + w, y), V(x + w, y + h), V(x, y + h)); p.Fill(); }
        /// <summary>Every light line of the camcorder display has a dark one behind it, like the real chips draw it: readable on white floors.</summary>
        static void Osd(Painter2D p, float width, Action path) { p.lineCap = LineCap.Butt; p.lineJoin = LineJoin.Miter; p.strokeColor = new Color(0, 0, 0, .55f); p.lineWidth = width + 3f; path(); p.Stroke(); p.strokeColor = Pal.C(0xf4f1ea); p.lineWidth = width; path(); p.Stroke(); }

        public static Art Corners(string cls, float arm, float width) => new(cls, (p, w, h) =>
        {
            float o = width / 2 + 2;
            Osd(p, width, () => { p.BeginPath(); p.MoveTo(V(o, o + arm)); p.LineTo(V(o, o)); p.LineTo(V(o + arm, o)); p.MoveTo(V(w - o - arm, o)); p.LineTo(V(w - o, o)); p.LineTo(V(w - o, o + arm)); p.MoveTo(V(w - o, h - o - arm)); p.LineTo(V(w - o, h - o)); p.LineTo(V(w - o - arm, h - o)); p.MoveTo(V(o + arm, h - o)); p.LineTo(V(o, h - o)); p.LineTo(V(o, h - o - arm)); });
        });
        /// <summary>Camcorder battery with four cells.</summary>
        public static Art Battery(string cls, Func<float> level) => new(cls, (p, w, h) =>
        {
            float b = 3f; Osd(p, b, () => { p.BeginPath(); p.MoveTo(V(8, 3)); p.LineTo(V(w - 3, 3)); p.LineTo(V(w - 3, h - 3)); p.LineTo(V(8, h - 3)); p.ClosePath(); }); Box(p, 2, h * .3f, 5, h * .4f, Pal.C(0xf4f1ea));
            float k = Mathf.Clamp01(level()), x0 = 13, x1 = w - 8, cw = (x1 - x0 - 9) / 4f; for (int i = 0; i < 4; i++) if (k > i / 4f + .02f) Box(p, x1 - (i + 1) * cw - i * 3, 8, cw, h - 16, Pal.C(0xf4f1ea));
        });
        /// <summary>Two rows of level cells, driven by the voice.</summary>
        public static Art Meter(string cls, Func<float> left, Func<float> right) => new(cls, (p, w, h) =>
        {
            const int n = 14; float cw = w / n; for (int r = 0; r < 2; r++) { float v = Mathf.Clamp01(r == 0 ? left() : right()); for (int i = 0; i < n; i++) { Box(p, i * cw, r * (h / 2 + 1), cw - 3, h / 2 - 3, new Color(0, 0, 0, .5f)); if (i < v * n) Box(p, i * cw + 1, r * (h / 2 + 1) + 1, cw - 5, h / 2 - 5, i >= n - 2 ? Pal.Red : Pal.C(0xf4f1ea)); } }
        });
        public static Art Dot(string cls, Color c) => new(cls, (p, w, h) => { p.fillColor = new Color(0, 0, 0, .5f); p.BeginPath(); p.Arc(V(w / 2, h / 2), w / 2, Angle.Degrees(0), Angle.Degrees(360)); p.Fill(); p.fillColor = c; p.BeginPath(); p.Arc(V(w / 2, h / 2), w / 2 - 2, Angle.Degrees(0), Angle.Degrees(360)); p.Fill(); });
        /// <summary>Autofocus brackets: the objective marker.</summary>
        public static Art Brackets(string cls) => new(cls, (p, w, h) => Osd(p, 3f, () => { float a = w * .28f, o = 3; p.BeginPath(); p.MoveTo(V(o + a, o)); p.LineTo(V(o, o)); p.LineTo(V(o, h - o)); p.LineTo(V(o + a, h - o)); p.MoveTo(V(w - o - a, o)); p.LineTo(V(w - o, o)); p.LineTo(V(w - o, h - o)); p.LineTo(V(w - o - a, h - o)); }));
        /// <summary>Small pointer; turned by the element.</summary>
        public static Art Chevron(string cls) => new(cls, (p, w, h) => Osd(p, 4f, () => { p.BeginPath(); p.MoveTo(V(w * .16f, h * .68f)); p.LineTo(V(w / 2, h * .28f)); p.LineTo(V(w * .84f, h * .68f)); }));
        public static Art PauseBars(string cls) => new(cls, (p, w, h) => { Box(p, w * .14f - 2, -2, w * .26f + 4, h + 4, new Color(0, 0, 0, .55f)); Box(p, w * .6f - 2, -2, w * .26f + 4, h + 4, new Color(0, 0, 0, .55f)); Box(p, w * .14f, 0, w * .26f, h, Pal.C(0xf4f1ea)); Box(p, w * .6f, 0, w * .26f, h, Pal.C(0xf4f1ea)); });
        public static Art PlayMark(string cls, Color c) => new(cls, (p, w, h) => { p.fillColor = c; Path(p, true, V(w * .2f, h * .1f), V(w * .9f, h * .5f), V(w * .2f, h * .9f)); p.Fill(); });

        /// <summary>The red arrow and the circle, with the white outline every cheap thumbnail has.</summary>
        public static Art ThumbMarks(string cls, ThumbLayout L) => new(cls, (p, w, h) =>
        {
            float k = w / ThumbLayout.W; Vector2 S(Vector2 v) => v * k; p.lineJoin = LineJoin.Round; p.lineCap = LineCap.Round;
            void Ring(float width, Color c)
            {
                p.strokeColor = c; p.lineWidth = width * k; p.BeginPath(); float a = L.CircleAngle * Mathf.Deg2Rad, ca = Mathf.Cos(a), sa = Mathf.Sin(a);
                // drawn by hand with a mouse: it does not quite close and overshoots a little
                for (int i = 0; i <= 52; i++) { float t = -1.9f + i / 48f * Mathf.PI * 2, r = L.CircleRadius * (1f + .05f * i / 52f + .012f * Mathf.Sin(t * 3)); Vector2 q = V(Mathf.Cos(t) * r * 1.12f, Mathf.Sin(t) * r * L.CircleSquash); q = L.Circle + V(q.x * ca - q.y * sa, q.x * sa + q.y * ca); if (i == 0) p.MoveTo(S(q)); else p.LineTo(S(q)); }
                p.Stroke();
            }
            Ring(20, Color.white); Ring(11, Pal.Red);
            var d = (L.ArrowTip - L.ArrowBend).normalized; var n = V(-d.y, d.x); float aw = L.ArrowWidth, hl = aw * 2.3f, hw = aw * 1.75f; var neck = L.ArrowTip - d * hl;
            void Arrow(float grow, Color c)
            {
                p.fillColor = p.strokeColor = c; p.lineWidth = grow * 2 * k; const int m = 16; p.BeginPath();
                for (int i = 0; i <= m; i++) { float t = i / (float)m; var b = ThumbLayout.Bezier(L.ArrowTail, L.ArrowBend, neck, t); var tan = (ThumbLayout.Bezier(L.ArrowTail, L.ArrowBend, neck, Mathf.Min(1, t + .02f)) - ThumbLayout.Bezier(L.ArrowTail, L.ArrowBend, neck, Mathf.Max(0, t - .02f))).normalized; var q = b + V(-tan.y, tan.x) * (aw * Mathf.Lerp(.34f, .62f, t)); if (i == 0) p.MoveTo(S(q)); else p.LineTo(S(q)); }
                p.LineTo(S(neck + n * hw)); p.LineTo(S(L.ArrowTip)); p.LineTo(S(neck - n * hw));
                for (int i = m; i >= 0; i--) { float t = i / (float)m; var b = ThumbLayout.Bezier(L.ArrowTail, L.ArrowBend, neck, t); var tan = (ThumbLayout.Bezier(L.ArrowTail, L.ArrowBend, neck, Mathf.Min(1, t + .02f)) - ThumbLayout.Bezier(L.ArrowTail, L.ArrowBend, neck, Mathf.Max(0, t - .02f))).normalized; p.LineTo(S(b - V(-tan.y, tan.x) * (aw * Mathf.Lerp(.34f, .62f, t)))); }
                p.ClosePath(); p.Fill(); if (grow > 0) p.Stroke();
            }
            Arrow(7, Color.white); Arrow(0, Pal.Red);
        });
        /// <summary>App symbols of the phone. Cut from paper, two shapes at most.</summary>
        public static Art App(string cls, PhonePage page) => new(cls, (p, w, h) =>
        {
            Color c = Pal.C(0xffffff), k = new(0, 0, 0, .32f); void Rect(float x, float y, float ww, float hh, Color q) => Box(p, x * w, y * h, ww * w, hh * h, q);
            void Disc(float x, float y, float r, Color q) { p.fillColor = q; p.BeginPath(); p.Arc(V(x * w, y * h), r * w, Angle.Degrees(0), Angle.Degrees(360)); p.Fill(); }
            void Poly(Color q, params Vector2[] v) { for (int i = 0; i < v.Length; i++) v[i] = V(v[i].x * w, v[i].y * h); p.fillColor = q; Path(p, true, v); p.Fill(); }
            switch (page)
            {
                case PhonePage.Live: Disc(.5f, .5f, .3f, c); Disc(.5f, .5f, .13f, Pal.Red); break;
                case PhonePage.Messages: Rect(.2f, .26f, .6f, .38f, c); Poly(c, V(.3f, .6f), V(.3f, .8f), V(.5f, .6f)); break;
                case PhonePage.Voicemail: Disc(.31f, .5f, .15f, c); Disc(.69f, .5f, .15f, c); Disc(.31f, .5f, .065f, k); Disc(.69f, .5f, .065f, k); Rect(.31f, .59f, .38f, .065f, c); break;
                case PhonePage.Gallery: Rect(.2f, .24f, .6f, .52f, c); Poly(k, V(.24f, .72f), V(.42f, .46f), V(.54f, .62f), V(.62f, .54f), V(.76f, .72f)); Disc(.66f, .37f, .055f, k); break;
                case PhonePage.Tasks: for (int i = 0; i < 3; i++) { Rect(.22f, .27f + i * .19f, .11f, .11f, i == 0 ? k : c); Rect(.42f, .295f + i * .19f, .36f, .06f, c); } break;
                case PhonePage.Notes: Poly(c, V(.26f, .2f), V(.62f, .2f), V(.76f, .34f), V(.76f, .8f), V(.26f, .8f)); Poly(k, V(.62f, .2f), V(.76f, .34f), V(.62f, .34f)); break;
                default: Rect(.24f, .58f, .13f, .2f, c); Rect(.435f, .74f, .13f, .04f, c); Rect(.63f, .7f, .13f, .08f, c); break; // one good week, then not
            }
        });
        public static Art Lock(string cls) => new(cls, (p, w, h) => { Box(p, w * .18f, h * .44f, w * .64f, h * .46f, Pal.C(0xffffff)); p.strokeColor = Pal.C(0xffffff); p.lineWidth = w * .1f; p.lineCap = LineCap.Butt; p.BeginPath(); p.Arc(V(w * .5f, h * .44f), w * .22f, Angle.Degrees(180), Angle.Degrees(360)); p.Stroke(); });
        /// <summary>Cracked glass, the same every time: it starts at the corner that hit the chapel floor.</summary>
        public static Art Crack(string cls) => new(cls, (p, w, h) =>
        {
            var g = new System.Random(503); float R(float a, float b) => a + (float)g.NextDouble() * (b - a); var o = V(w * .79f, h * .83f); p.lineCap = LineCap.Butt; p.lineJoin = LineJoin.Miter;
            for (int i = 0; i < 15; i++)
            {
                float a = i / 15f * Mathf.PI * 2 + R(-.16f, .16f), len = R(.16f, i % 4 == 0 ? 1.1f : .5f) * w; var q = o; p.strokeColor = new Color(.86f, .9f, .92f, R(.45f, .85f)); p.lineWidth = R(1f, 2.6f); p.BeginPath(); p.MoveTo(q); int n = 3 + (int)(len / 60f);
                for (int s = 0; s < n; s++) { a += R(-.24f, .24f); q += V(Mathf.Cos(a), Mathf.Sin(a)) * (len / n); p.LineTo(q); } p.Stroke();
            }
            for (int r = 1; r <= 3; r++) { p.strokeColor = new Color(.86f, .9f, .92f, .6f / r); p.lineWidth = 1f; p.BeginPath(); for (int i = 0; i <= 15; i++) { float a = i / 15f * Mathf.PI * 2, d = w * .062f * r * R(.8f, 1.2f); var q = o + V(Mathf.Cos(a) * d, Mathf.Sin(a) * d); if (i == 0 || g.Next(5) == 0) p.MoveTo(q); else p.LineTo(q); } p.Stroke(); }
        });
    }
}
