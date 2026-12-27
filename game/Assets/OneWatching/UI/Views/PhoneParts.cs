// The parts of the phone that are drawn, not laid out by the style sheet: his handwriting, a call, a prompt, and two pictures that were never his.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
namespace OneWatching.UI
{
    /// <summary>A key and a word, with a bar that fills while the key is held. Stands under the chat, under a message, or at the foot of the phone.</summary>
    public sealed class HoldPrompt : VisualElement
    {
        readonly VisualElement keys, bar, fill; string shown, label; bool paled; float share = -1f; public System.Action Clicked;
        public HoldPrompt()
        {
            pickingMode = PickingMode.Position; style.alignSelf = Align.FlexStart; style.marginTop = 6; style.marginLeft = 6; style.marginBottom = 6; Add(keys = El.Div("row")); Add(bar = El.Div("prompt-bar", fill = El.Div("prompt-fill"))); bar.style.marginTop = 6; bar.style.width = new Length(100, LengthUnit.Percent); bar.style.visibility = Visibility.Hidden;
            RegisterCallback<PointerUpEvent>(e => { if (e.button == 0 && !paled) { e.StopPropagation(); Clicked?.Invoke(); } });
        }
        /// <param name="onPhone">the phone colours its letters itself, the picture needs light ones</param>
        public void Set(string text, float hold, bool pale, System.Func<GameAction, string> key, bool onPhone)
        {
            string l = key(GameAction.Interact) + (onPhone ? "p" : ""); if (text != shown || l != label) { shown = text; label = l; keys.Clear(); foreach (var p in PromptText.Parse(text, key)) keys.Add(p.Key ? El.Div(p.Text.Length > 1 ? "key wide" : "key", El.Txt(p.Text, "key-text").Ink(Pal.C(0x14110d))) : El.Txt(El.Safe(p.Text), onPhone ? "ph-row-t" : "prompt-text")); }
            if (pale != paled) { paled = pale; this.Op(pale ? .4f : 1f); } if (Mathf.Abs(hold - share) > .005f) { share = hold; bar.style.visibility = hold > .001f ? Visibility.Visible : Visibility.Hidden; fill.PctW(hold * 100f); if (onPhone) fill.Fill(Pal.Mustard); }
        }
    }

    public static class PhoneParts
    {
        /// <summary>How many pictures he has posted that are not his.</summary>
        public const int Posted = 2;
        static Font hand; static Font Hand1 => hand ? hand : hand = AssetCatalog.Get<Font>("OvertheRainbow");
        /// <summary>His list. Every line sits a little crooked, always the same way; what is done has a line through it; what came later is squeezed in between.</summary>
        public static VisualElement Hand(IReadOnlyList<ListLine> lines, bool plain)
        {
            var box = El.Div(); box.style.paddingLeft = 52; box.style.paddingRight = 24; box.style.paddingTop = plain ? 2 : 6; box.style.paddingBottom = 20;
            for (int i = 0; i < lines.Count; i++)
            {
                var l = lines[i]; if (string.IsNullOrEmpty(l.Text)) continue; uint h = Seed(l.Text); float r1 = (h & 255) / 255f - .5f, r2 = (h >> 8 & 255) / 255f - .5f; var t = El.Txt(El.Safe(l.Text)).Font(l.Squeezed ? 28 : 38); if (!plain && Hand1) t.style.unityFontDefinition = FontDefinition.FromFont(Hand1); t.style.whiteSpace = WhiteSpace.Normal;
                var row = El.Div(null, t); row.style.alignSelf = Align.FlexStart; row.style.marginLeft = (l.Squeezed ? 96 : 0) + r1 * 16; row.style.marginTop = plain ? 4 : l.Squeezed ? -24 : -9; row.style.marginBottom = plain ? 0 : l.Squeezed ? -20 : -9; if (!plain) row.Turn(l.Squeezed ? -4f + r2 * 2f : r2 * 2.4f); if (l.Struck) { t.Op(.6f); row.Add(Strike(h)); } box.Add(row);
            }
            return box;
        }
        static uint Seed(string s) { uint h = 2166136261; foreach (char c in s) h = (h ^ c) * 16777619; return h; }
        static Art Strike(uint h)
        {
            var a = new Art(null, (p, w, hh) => { p.strokeColor = Pal.C(0x26343b); p.lineWidth = 3.4f; p.lineCap = LineCap.Round; float y = hh * (.5f + ((int)(h & 15) - 7) * .008f); p.BeginPath(); p.MoveTo(new Vector2(-6, y + 3)); p.BezierCurveTo(new Vector2(w * .3f, y - 6), new Vector2(w * .65f, y + 7), new Vector2(w + 9, y - 3)); p.Stroke(); });
            a.style.position = Position.Absolute; a.style.left = a.style.right = a.style.top = a.style.bottom = 0; return a;
        }
        public static VisualElement Banner(string text) => El.Div("ph-banner", El.Txt(El.Safe(text), "ph-banner-t"));
        /// <summary>The box a text is written in.</summary>
        public static VisualElement Composer(out Label typed) => El.Div("ph-composer", typed = El.Txt("", "ph-composer-t"));
        /// <summary>Somebody rings. Everything stands in the upper half: the phone only comes half out of the pocket.</summary>
        public static VisualElement Call(string who, string kind, out Label time, out VisualElement foot)
        {
            who = El.Safe(who); return El.Div("ph-call", El.Div(who == "Mom" ? "ph-call-face mom" : "ph-call-face", El.Txt(who.Length > 0 ? who.Substring(0, 1) : "", "ph-call-n")), El.Div("grow", El.Txt(kind, "ph-call-kind"), El.Txt(who, "ph-call-who"), time = El.Txt("", "ph-call-time"), foot = El.Div("ph-call-foot")));
        }
        /// <summary>Views since spring, one bar for each day somebody watched: it is always one, and it is always the same height. 0: only the empty lines, the rest did not load.</summary>
        public static VisualElement Curve(int views) => new Art("an-curve", (p, w, h) =>
        {
            Color line = Pal.C(0x1a1814, .16f), bar = Pal.C(0x2f6f77); float floor = h - 3; for (int i = 0; i < 4; i++) Shapes.Box(p, 0, Mathf.Lerp(2, floor, i / 3f), w, i == 3 ? 3 : 1.5f, line);
            int n = Mathf.Min(views, 60); float step = w / Mathf.Max(n, 11), wide = Mathf.Min(26, step * .5f), high = (floor - 2) / 3f; for (int i = 0; i < n; i++) Shapes.Box(p, i * step + (step - wide) / 2, floor - high, wide, high, bar);
        });

        // ---- "Posted". A picture and where it really comes from
        /// <summary>One of the two, for the strip or for the pair. Without the preview mark when it is small.</summary>
        public static VisualElement Posting(int n, bool stock, bool small = false)
        {
            string id = "ui_gallery_posted_" + n + (stock ? "_stock" : ""); var pic = El.Div(); if (AssetCatalog.Get<Texture2D>(id) != null) pic.Pic(id); else pic.Add(Photo(n, stock, !small)); return pic;
        }
        /// <summary>Both side by side; the one he rests on is bright.</summary>
        public static VisualElement Pair(int n, bool stock)
        {
            VisualElement One(bool s) => El.Div(s == stock ? "ph-pair-one" : "ph-pair-one pale", Posting(n, s).Cls("ph-pair-pic"), El.Txt(El.Safe(T.S("ui_posted_" + n + (s ? "_file" : ""))), "ph-caption")); return El.Div("ph-pair", One(false), One(true));
        }
        /// <summary>1 a sunset over the sea, 2 a sports car in front of a house nobody he knows lives in. Drawn, until somebody delivers photographs under the same names.</summary>
        public static VisualElement Photo(int n, bool stock, bool mark = true)
        {
            var a = new Art(null, (p, w, h) => { if (n == 1) Sunset(p, w, h, stock); else Car(p, w, h, stock); }); a.style.position = Position.Absolute; a.style.left = a.style.right = a.style.top = a.style.bottom = 0; a.style.overflow = Overflow.Hidden;
            if (stock && mark) for (int i = 0; i < 3; i++) { var l = El.Txt(T.S("ui_posted_mark")).Font(34).Ink(new Color(1, 1, 1, .5f)).Turn(-24); l.style.position = Position.Absolute; l.At(-10 + i * 128, 24 + i % 2 * 74); a.Add(l); }
            return a;
        }
        static void Bands(Painter2D p, float w, float y0, float y1, Color a, Color b, int n) { for (int i = 0; i < n; i++) Shapes.Box(p, 0, Mathf.Lerp(y0, y1, i / (float)n), w, (y1 - y0) / n + 1, Color.Lerp(a, b, i / (n - 1f))); }
        static void Disc(Painter2D p, float x, float y, float r, Color c) { p.fillColor = c; p.BeginPath(); p.Arc(new Vector2(x, y), r, Angle.Degrees(0), Angle.Degrees(360)); p.Fill(); }
        /// <summary>His version is pushed until the sky burns, and a little to the left the sea is smeared: something stood there.</summary>
        static Color Push(int rgb, bool stock) { var c = Pal.C(rgb); if (stock) return Color.Lerp(c, new Color(.55f, .55f, .58f), .25f); Color.RGBToHSV(c, out float h, out float s, out float v); return Color.HSVToRGB(h, Mathf.Min(1, s * 1.35f + .06f), Mathf.Min(1, v * 1.1f)); }
        static void Sunset(Painter2D p, float w, float h, bool stock)
        {
            Color C(int c) => Push(c, stock); float hor = h * .6f; Bands(p, w, 0, hor, C(0x4a5a8c), C(0xf0b27a), 14); Disc(p, w * .62f, hor - h * .05f, h * .2f, new Color(1, .85f, .6f, .25f)); Disc(p, w * .62f, hor - h * .05f, h * .12f, C(0xffe0a0)); Bands(p, w, hor, h, C(0xb9785e), C(0x2c3a56), 12);
            for (int i = 0; i < 9; i++) { float y = hor + 3 + i * i * 1.25f, ww = w * (.05f + .018f * i); Shapes.Box(p, w * .62f - ww / 2 + (i % 2 * 6 - 3), y, ww, 2f + i * .3f, new Color(1, .87f, .62f, .65f)); }
            p.fillColor = C(0x1b2030); Shapes.Path(p, true, new Vector2(0, hor), new Vector2(w * .1f, hor - h * .07f), new Vector2(w * .21f, hor - h * .03f), new Vector2(w * .3f, hor)); p.Fill(); if (!stock) for (int i = 0; i < 4; i++) Shapes.Box(p, w * .12f + i * 7, hor + h * .13f + i * 5, w * .34f, 7, new Color(.62f, .36f, .33f, .42f));
        }
        static void Car(Painter2D p, float w, float h, bool stock)
        {
            Color C(int c) => Push(c, stock); Bands(p, w, 0, h * .55f, C(0x86b0d8), C(0xdfe8ee), 10); Shapes.Box(p, w * .5f, h * .16f, w * .5f, h * .48f, C(0xe9e4da)); for (int i = 0; i < 3; i++) Shapes.Box(p, w * (.56f + i * .14f), h * .26f, w * .09f, h * .2f, C(0x5f7f95)); Shapes.Box(p, 0, h * .5f, w * .5f, h * .14f, C(0x5d8a4e)); Bands(p, w, h * .64f, h, C(0x9a958c), C(0x6e6a64), 6);
            Vector2 V(float x, float y) => new(x * w, y * h); p.fillColor = new Color(0, 0, 0, .32f); Shapes.Path(p, true, V(.12f, .86f), V(.9f, .86f), V(.84f, .91f), V(.18f, .91f)); p.Fill();
            p.fillColor = C(0xc93a24); Shapes.Path(p, true, V(.1f, .8f), V(.11f, .7f), V(.3f, .64f), V(.42f, .53f), V(.62f, .53f), V(.76f, .65f), V(.9f, .69f), V(.92f, .82f)); p.Fill(); p.fillColor = C(0x20303a); Shapes.Path(p, true, V(.35f, .645f), V(.44f, .56f), V(.52f, .56f), V(.52f, .65f)); p.Fill(); Shapes.Path(p, true, V(.545f, .56f), V(.61f, .56f), V(.7f, .65f), V(.545f, .65f)); p.Fill();
            foreach (float x in new[] { .27f, .76f }) { Disc(p, x * w, .82f * h, h * .085f, C(0x17181b)); Disc(p, x * w, .82f * h, h * .048f, C(0xb9bcc0)); } if (!stock) for (int i = 0; i < 3; i++) Shapes.Box(p, w * .02f + i * 5, h * (.69f + i * .05f), w * .1f, h * .045f, new Color(.62f, .6f, .57f, .5f));
        }
    }
}
