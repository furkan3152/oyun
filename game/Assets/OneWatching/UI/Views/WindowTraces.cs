// What finished nights leave at the shop window, drawn over the picture: tape on the red light, a chained door handle, a marker ring on the glass, a message she never sent.
using System;
using UnityEngine;
using UnityEngine.UIElements;
namespace OneWatching.UI
{
    public static class TraceArt
    {
        static Vector2 V(float x, float y) => new(x, y);
        /// <summary>Drawn on the glass by hand: it does not close where it began.</summary>
        public static Art Ring(string cls) => new(cls, (p, w, h) =>
        {
            void Round(float width, Color c, float off) { p.lineCap = LineCap.Round; p.lineJoin = LineJoin.Round; p.strokeColor = c; p.lineWidth = width; p.BeginPath(); for (int i = 0; i <= 64; i++) { float t = i / 58f, a = -2.2f + t * Mathf.PI * 2, r = .43f + .02f * Mathf.Sin(a * 2 + .7f) + .028f * t; var q = V(w / 2 + Mathf.Cos(a) * r * w + off, h / 2 + Mathf.Sin(a) * r * h + off); if (i == 0) p.MoveTo(q); else p.LineTo(q); } p.Stroke(); }
            Round(17, new Color(0, 0, 0, .28f), 5); Round(15, Pal.C(0xc81a18, .92f), 0); Round(5, Pal.C(0xf0524c, .5f), -3);
        });
        /// <summary>A strip of black tape. off: 0 sticks everywhere, 1 has come off; the right end curls up first (over the red light it lies the other way round: the light comes out before the letters).</summary>
        public static Art Tape(string cls, Func<float> off) => new(cls, (p, w, h) =>
        {
            float x = w * (1f - .72f * Mathf.Clamp01(off())), curl = Mathf.Min(w - x, h * 1.5f); Shapes.Box(p, 3, 5, x, h, new Color(0, 0, 0, .35f)); p.fillColor = Pal.C(0x25231e); Shapes.Path(p, true, V(0, 3), V(5, 0), V(x, 0), V(x, h), V(4, h), V(0, h - 6), V(3, h * .5f)); p.Fill(); Shapes.Box(p, 6, h * .18f, x - 10, 2, new Color(1, 1, 1, .1f)); Shapes.Box(p, 9, h * .71f, x - 14, 1.5f, new Color(1, 1, 1, .05f));
            if (curl < 2) return; p.fillColor = Pal.C(0x47443b); Shapes.Path(p, true, V(x, 0), V(x, h), V(x - curl * .55f, h * .8f - curl * .25f), V(x - curl * .5f, -curl * .32f)); p.Fill(); p.strokeColor = new Color(1, 1, 1, .12f); p.lineWidth = 2; Shapes.Path(p, false, V(x, 0), V(x, h)); p.Stroke();
        });
        /// <summary>A phone on the ledge, seen from the side it lies on. Lit: somebody is still being watched.</summary>
        public static Art PhoneLies(string cls, bool lit) => new(cls, (p, w, h) =>
        {
            Shapes.Box(p, 4, h - 7, w - 4, 7, new Color(0, 0, 0, .45f)); p.fillColor = Pal.C(0x0b0c0e); Shapes.Path(p, true, V(w * .12f, 3), V(w * .97f, 0), V(w * .9f, h - 6), V(2, h - 4)); p.Fill();
            if (lit) { p.fillColor = Pal.C(0xb9c9d6, .16f); Shapes.Path(p, true, V(-8, -26), V(w + 8, -30), V(w * .93f, 2), V(w * .12f, 4)); p.Fill(); } p.fillColor = lit ? Pal.C(0xc7d6e0, .95f) : Pal.C(0x1b1f24); Shapes.Path(p, true, V(w * .18f, 6), V(w * .92f, 3.5f), V(w * .86f, h - 9), V(w * .08f, h - 7)); p.Fill();
        });
        /// <summary>The last two letters of the sign on the roof, back to front, as the glass has them.</summary>
        public static Art Letters(string cls) => new(cls, (p, w, h) =>
        {
            p.lineCap = LineCap.Butt; p.lineJoin = LineJoin.Miter; void Draw(float width, Color c, float off) { p.strokeColor = c; p.lineWidth = width; Shapes.Path(p, false, V(w * .92f + off, h * .06f), V(w * .92f + off, h * .92f), V(w * .62f + off, h * .92f)); p.Stroke(); Shapes.Path(p, true, V(w * .42f + off, h * .08f), V(w * .24f + off, h * .08f), V(w * .1f + off, h * .3f), V(w * .1f + off, h * .7f), V(w * .24f + off, h * .92f), V(w * .42f + off, h * .92f)); p.Stroke(); }
            Draw(20, Pal.C(0xd8b46a, .07f), 0); Draw(9, Pal.C(0xe9cf96, .13f), -3);
        });
        /// <summary>The handle of the glass door, from inside, with the chain through it.</summary>
        public static Art Handle(string cls) => new(cls, (p, w, h) =>
        {
            float x = w * .42f; void Bar(float width, Color c, float dx) { p.lineCap = LineCap.Round; p.lineJoin = LineJoin.Round; p.strokeColor = c; p.lineWidth = width; Shapes.Path(p, false, V(w + 10, h * .07f), V(x + 26, h * .07f), V(x + dx, h * .12f), V(x + dx, h * .88f), V(x + 26, h * .93f), V(w + 10, h * .93f)); p.Stroke(); }
            Bar(38, new Color(0, 0, 0, .45f), 6); Bar(32, Pal.C(0x4d5357), 0); Bar(20, Pal.C(0x757d82), -2); Bar(5, Pal.C(0xb9c2c7, .8f), -8);
            void Link(Vector2 at, float turn, bool flat) { float c = Mathf.Cos(turn), s = Mathf.Sin(turn); foreach (var (lw, col) in new[] { (12f, new Color(0, 0, 0, .55f)), (8f, Pal.C(0x5d5a52)), (2.5f, Pal.C(0xa8a392, .8f)) }) { p.strokeColor = col; p.lineWidth = lw; p.BeginPath(); for (int i = 0; i <= 20; i++) { float a = i / 20f * Mathf.PI * 2, u = Mathf.Cos(a) * 21, v = Mathf.Sin(a) * (flat ? 3 : 11); var q = at + V(u * c - v * s, u * s + v * c); if (i == 0) p.MoveTo(q); else p.LineTo(q); } p.Stroke(); } }
            for (int i = 0; i < 6; i++) Link(V(x - 48 + i * 27, h * .47f + (i - 2.5f) * (i - 2.5f) * 2.4f), i % 2 == 0 ? .12f : -.1f, i % 2 == 1); for (int i = 0; i < 6; i++) Link(V(x - 40 + i * 4, h * .53f + i * 31), Mathf.PI / 2 + (i % 2 == 0 ? .1f : -.08f), i % 2 == 0);
        });
    }

    /// <summary>The red light of the picture, and the tape over it.</summary>
    public sealed class RecLight : VisualElement
    {
        readonly Art dot; float t; public RecLight(float? tape)
        {
            this.Cls("rec-top"); style.top = StyleKeyword.Auto; style.bottom = 48; pickingMode = PickingMode.Ignore; Add(dot = Shapes.Dot("rec-dot", Pal.Red)); Add(El.Txt(T.S("ui_osd_rec"), "osd").Font(34)); if (tape is not { } off) return;
            var strip = TraceArt.Tape(null, () => off); strip.style.position = Position.Absolute; strip.style.scale = new Scale(new Vector2(-1, 1)); Add(strip.At(-22, -7).Size(142, 50).Turn(-3.5f + off * 2f));
        }
        public void Tick(float dt, bool calm) { t = (t + dt) % 1f; dot.Op(calm || t < .62f ? 1 : .25f); }
    }

    /// <summary>What she wrote, and has not sent.</summary>
    public sealed class UnsentBox : VisualElement
    {
        readonly VisualElement bar; float t; public UnsentBox()
        {
            pickingMode = PickingMode.Ignore; style.position = Position.Absolute; style.left = 72; style.bottom = 46; style.width = 430; style.height = 54; style.flexDirection = FlexDirection.Row; style.alignItems = Align.Center; style.paddingLeft = 20; style.borderTopLeftRadius = style.borderTopRightRadius = style.borderBottomLeftRadius = style.borderBottomRightRadius = 27; this.Fill(new Color(.06f, .055f, .05f, .82f));
            Add(El.Txt(T.S("ui_menu_unsent"), "chat-text").Font(27)); Add(bar = El.Div().Size(3, 30).Fill(Pal.Cream)); bar.style.marginLeft = 4;
        }
        public void Tick(float dt) { t = (t + dt) % 1.06f; bar.Op(t < .53f ? .9f : 0); }
    }
}
