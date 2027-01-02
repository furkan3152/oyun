// What lies on the glass for two thumbs: a few round buttons, the stick where the left thumb came down, and the way back out of a page. Where everything stands is in TouchLayout; here it is only drawn.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
namespace OneWatching.UI
{
    /// <summary>One picture for each action, in lines as thick as a marker's. The same picture stands on the button and in the prompt.</summary>
    public static class TouchIcons
    {
        static Vector2 V(float x, float y) => new(x, y);
        /// <param name="s">side of the square it fills, c its middle</param>
        public static void Draw(Painter2D p, GameAction a, Vector2 c, float s, Color ink)
        {
            Vector2 P(float x, float y) => c + new Vector2(x, y) * (s / 2f); p.strokeColor = ink; p.fillColor = ink; p.lineWidth = Mathf.Max(2f, s * .085f); p.lineCap = LineCap.Round; p.lineJoin = LineJoin.Round;
            void Line(params Vector2[] v) { p.BeginPath(); p.MoveTo(v[0]); for (int i = 1; i < v.Length; i++) p.LineTo(v[i]); p.Stroke(); } void Solid(params Vector2[] v) { Shapes.Path(p, true, v); p.Fill(); }
            void Ring(Vector2 at, float r, float from = 0f, float to = 360f) { p.BeginPath(); p.Arc(at, r * s / 2f, Angle.Degrees(from), Angle.Degrees(to)); p.Stroke(); } void Dot(Vector2 at, float r) { p.BeginPath(); p.Arc(at, r * s / 2f, Angle.Degrees(0), Angle.Degrees(360)); p.Fill(); }
            void Eye(float y, float w) { p.BeginPath(); p.MoveTo(P(-w, y)); p.QuadraticCurveTo(P(0, y - w * .95f), P(w, y)); p.QuadraticCurveTo(P(0, y + w * .95f), P(-w, y)); p.Stroke(); Dot(P(0, y), .2f); }
            void Wave(float y) { p.BeginPath(); p.MoveTo(P(-.8f, y)); p.BezierCurveTo(P(-.4f, y - .4f), P(-.2f, y + .4f), P(.15f, y)); p.BezierCurveTo(P(.35f, y - .24f), P(.6f, y - .2f), P(.8f, y)); p.Stroke(); }
            switch (a)
            {
                case GameAction.Interact: Line(P(-.5f, .1f), P(-.5f, -.45f)); Line(P(-.17f, 0f), P(-.17f, -.78f)); Line(P(.16f, 0f), P(.16f, -.78f)); Line(P(.49f, .06f), P(.49f, -.55f)); p.BeginPath(); p.MoveTo(P(-.5f, .1f)); p.BezierCurveTo(P(-.5f, .7f), P(-.2f, .85f), P(.05f, .85f)); p.BezierCurveTo(P(.5f, .85f), P(.6f, .5f), P(.85f, .02f)); p.Stroke(); break;
                case GameAction.Crouch: Dot(P(-.08f, -.62f), .2f); Line(P(-.12f, -.3f), P(-.42f, .22f), P(.25f, .16f), P(.02f, .75f), P(.35f, .75f)); Line(P(-.08f, -.18f), P(.38f, -.06f)); break;
                case GameAction.Flashlight: Solid(P(-.85f, -.16f), P(-.2f, -.16f), P(.02f, -.36f), P(.02f, .36f), P(-.2f, .16f), P(-.85f, .16f)); Line(P(.3f, 0f), P(.82f, 0f)); Line(P(.26f, -.3f), P(.7f, -.56f)); Line(P(.26f, .3f), P(.7f, .56f)); break;
                case GameAction.Pose: Dot(P(0f, -.68f), .19f); Line(P(0f, -.38f), P(0f, .16f)); Line(P(-.34f, .1f), P(-.26f, -.32f), P(.26f, -.32f), P(.34f, .1f)); Line(P(0f, .16f), P(-.13f, .56f)); Line(P(0f, .16f), P(.13f, .56f)); Solid(P(-.55f, .66f), P(.55f, .66f), P(.55f, .86f), P(-.55f, .86f)); break;
                case GameAction.HoldBreath: p.BeginPath(); p.MoveTo(P(-.82f, .02f)); p.BezierCurveTo(P(-.4f, -.5f), P(-.14f, -.42f), P(0f, -.24f)); p.BezierCurveTo(P(.14f, -.42f), P(.4f, -.5f), P(.82f, .02f)); p.BezierCurveTo(P(.4f, .55f), P(-.4f, .55f), P(-.82f, .02f)); p.Stroke(); Line(P(-.78f, .02f), P(.78f, .02f)); break;
                case GameAction.Breathe: Wave(-.45f); Wave(.02f); Wave(.49f); break;
                case GameAction.Film: Line(P(-.82f, -.42f), P(.3f, -.42f), P(.3f, .42f), P(-.82f, .42f), P(-.82f, -.42f)); Solid(P(.42f, -.06f), P(.84f, -.36f), P(.84f, .36f), P(.42f, .06f)); p.fillColor = Pal.Red; Dot(P(-.26f, 0f), .2f); p.fillColor = ink; break;
                case GameAction.Phone: Line(P(-.84f, -.44f), P(.84f, -.44f), P(.84f, .44f), P(-.84f, .44f), P(-.84f, -.44f)); Line(P(.6f, -.12f), P(.6f, .12f)); break;
                case GameAction.Pause: Solid(P(-.5f, -.62f), P(-.16f, -.62f), P(-.16f, .62f), P(-.5f, .62f)); Solid(P(.16f, -.62f), P(.5f, -.62f), P(.5f, .62f), P(.16f, .62f)); break;
                case GameAction.Skip: Solid(P(-.72f, -.5f), P(.02f, 0f), P(-.72f, .5f)); Solid(P(.04f, -.5f), P(.78f, 0f), P(.04f, .5f)); break;
                case GameAction.Talk: Line(P(-.8f, -.6f), P(.8f, -.6f), P(.8f, .34f), P(-.06f, .34f), P(-.4f, .74f), P(-.4f, .34f), P(-.8f, .34f), P(-.8f, -.6f)); break;
                case GameAction.Peek: Line(P(-.62f, -.85f), P(-.62f, .85f)); Eye(0f, .56f); break;
                case GameAction.LookBack: Ring(P(.08f, .06f), .6f, 180f, 420f); Line(P(-.86f, -.2f), P(-.52f, .14f), P(-.2f, -.22f)); break;
                case GameAction.Throw: p.BeginPath(); p.MoveTo(P(-.8f, .6f)); p.QuadraticCurveTo(P(-.1f, -1f), P(.66f, .12f)); p.Stroke(); Line(P(.2f, .06f), P(.7f, .2f), P(.8f, -.32f)); Dot(P(-.74f, .6f), .16f); break;
                case GameAction.Look: Eye(0f, .8f); break;
                case GameAction.Run: Line(P(-.6f, -.5f), P(-.1f, 0f), P(-.6f, .5f)); Line(P(.1f, -.5f), P(.6f, 0f), P(.1f, .5f)); break;
                default: Ring(c, .8f); Dot(c, .3f); break;
            }
        }
        /// <summary>The cross of the way back.</summary>
        public static void Cross(Painter2D p, Vector2 c, float s, Color ink) { p.strokeColor = ink; p.lineWidth = Mathf.Max(3f, s * .1f); p.lineCap = LineCap.Round; float r = s * .3f; p.BeginPath(); p.MoveTo(c + V(-r, -r)); p.LineTo(c + V(r, r)); p.MoveTo(c + V(r, -r)); p.LineTo(c + V(-r, r)); p.Stroke(); }
    }

    /// <summary>A key in a prompt, as the hand on the controls knows it: a cap with a letter, or the picture that stands on the button.</summary>
    public static class KeySign
    {
        public static VisualElement Box(string text, Color? ink = null)
        {
            if (GameInput.ByLabel(text, out var a)) { if (GameInput.UsingTouch) return new Art("key-sign", (p, w, h) => { p.fillColor = Pal.Cream; p.BeginPath(); p.Arc(new Vector2(w / 2, h / 2), w / 2, Angle.Degrees(0), Angle.Degrees(360)); p.Fill(); TouchIcons.Draw(p, a, new Vector2(w / 2, h / 2), w * .6f, Pal.Ink); }); text = GameInput.Label(a); }
            var t = El.Txt(text, "key-text"); if (ink is { } c) t.Ink(c); return El.Div(text.Length > 1 ? "key wide" : "key", t);
        }
    }

    public sealed class TouchView : VisualElement
    {
        sealed class Disc : VisualElement
        {
            public readonly GameAction Of; readonly Art art; readonly Label word; public float Shown; public bool Pressed, Asked, Burns; public float Ring = -1f; int drawn = -1;
            public Disc(GameAction a) { Of = a; pickingMode = PickingMode.Ignore; style.position = Position.Absolute; Add(art = new Art("fill", Paint)); if (a != GameAction.Pause) Add(word = El.Txt("", "touch-word")); }
            void Paint(Painter2D p, float w, float h)
            {
                var c = new Vector2(w / 2, h / 2); float r = w / 2 - 3f; bool plain = Of == GameAction.Pause; p.fillColor = Pressed ? new Color(.89f, .66f, .11f, .85f) : new Color(.05f, .047f, .04f, .62f); p.BeginPath(); p.Arc(c, r, Angle.Degrees(0), Angle.Degrees(360)); p.Fill();
                p.lineWidth = Asked ? w * .045f : w * .022f; p.strokeColor = Asked ? Pal.Mustard : Burns ? Pal.Red : new Color(.94f, .9f, .82f, .5f); p.BeginPath(); p.Arc(c, r, Angle.Degrees(0), Angle.Degrees(360)); p.Stroke();
                if (Ring >= 0f) { p.lineWidth = w * .06f; p.lineCap = LineCap.Butt; p.strokeColor = Ring < .25f ? Pal.Red : Pal.Cream; p.BeginPath(); p.Arc(c, r - w * .03f, Angle.Degrees(-90), Angle.Degrees(-90 + 360 * Mathf.Clamp01(Ring))); p.Stroke(); }
                TouchIcons.Draw(p, Of, plain ? c : c - new Vector2(0, h * (two ? .17f : .1f)), w * (plain ? .42f : two ? .38f : .45f), Pressed ? Pal.Ink : Pal.Cream);
            }
            public void Place(in TouchLayout.Spot s) { this.At(s.At.x - s.Draw / 2f, s.At.y - s.Draw / 2f).Size(s.Draw, s.Draw); if (word != null) { var (text, font) = TouchText.OnButton(TouchWords.Of(Of), s.Draw); two = text.IndexOf('\n') >= 0; word.Set(text); word.Font(font); word.style.bottom = s.Draw * (two ? .1f : .15f); } } bool two;
            public void Refresh() { int k = (Pressed ? 1 : 0) | (Asked ? 2 : 0) | (Burns ? 4 : 0) | (Mathf.RoundToInt(Ring * 60f) + 64) << 3; if (k == drawn) return; drawn = k; word?.Ink(Pressed ? Pal.Ink : Pal.Cream); art.MarkDirtyRepaint(); }
        }
        readonly Disc[] discs = new Disc[17]; readonly Art stick, thumb; readonly Label[] signs = new Label[4]; Vector2 lastBy; float restA; readonly Art back; /** the cross was touched */ public bool Backed; float backA;

        public TouchView()
        {
            this.Cls("fill"); pickingMode = PickingMode.Ignore;
            Add(stick = new Art("touch-stick", (p, w, h) => { var c = new Vector2(w / 2, h / 2); p.fillColor = new Color(.05f, .047f, .04f, .34f); p.BeginPath(); p.Arc(c, w * .5f - 3, Angle.Degrees(0), Angle.Degrees(360)); p.Fill(); p.strokeColor = new Color(.94f, .9f, .82f, .5f); p.lineWidth = 3f; p.BeginPath(); p.Arc(c, w * .5f * TouchHands.Full / TouchHands.RunFrom, Angle.Degrees(0), Angle.Degrees(360)); p.Stroke(); p.strokeColor = new Color(.94f, .9f, .82f, .22f); p.BeginPath(); p.Arc(c, w * .5f - 3, Angle.Degrees(0), Angle.Degrees(360)); p.Stroke(); }));
            Add(thumb = new Art("touch-stick", (p, w, h) => { p.fillColor = new Color(.94f, .9f, .82f, .6f); p.BeginPath(); p.Arc(new Vector2(w / 2, h / 2), w * .5f, Angle.Degrees(0), Angle.Degrees(360)); p.Fill(); })); stick.Show(false); thumb.Show(false);
            for (int i = 0; i < 4; i++) { Add(signs[i] = El.Txt("", "touch-sign")); signs[i].Show(false); }
            Add(back = new Art("touch-back", (p, w, h) => { var c = new Vector2(w / 2, h / 2); p.fillColor = new Color(.05f, .047f, .04f, .72f); p.BeginPath(); p.Arc(c, w * .4f, Angle.Degrees(0), Angle.Degrees(360)); p.Fill(); TouchIcons.Cross(p, c, w * .55f, Pal.Cream); })); back.pickingMode = PickingMode.Position; back.Show(false); back.RegisterCallback<PointerUpEvent>(e => { if (e.button != 0) return; e.StopPropagation(); Backed = true; });
        }

        /// <param name="asked">what the prompt names or the scene waits for</param>
        public void Tick(TouchLayout l, in TouchGlass g, int asked, float alpha, float udt, bool films, float air, bool rests)
        {
            for (int i = 0; i < discs.Length; i++)
            {
                TouchLayout.Spot? s = null; foreach (var x in l.Spots) if ((int)x.Action == i) s = x; var d = discs[i]; if (s == null && d == null) continue; if (d == null) { discs[i] = d = new Disc((GameAction)i); Insert(0, d); }
                d.Shown = Mathf.MoveTowards(d.Shown, s != null ? 1f : 0f, udt * 7f); d.Show(d.Shown > 0f); if (d.Shown <= 0f) continue; if (s is { } at) d.Place(at);
                bool finger = GameInput.Hands.Held(d.Of); d.Pressed = finger || GameInput.Stays(d.Of); d.Asked = TouchOffers.Has(asked, d.Of); d.Burns = films && d.Of == GameAction.Film; d.Ring = d.Of == GameAction.HoldBreath && air < .995f ? air : d.Of == GameAction.Peek && d.Pressed ? TouchOffers.Gap : -1f; d.Refresh(); d.Op(d.Shown * (d.Pressed || d.Asked ? Mathf.Max(alpha, .9f) : d.Of == GameAction.Pause ? alpha * .6f : alpha));
            }
            var hold = GameInput.Hands.StickAt; float mm = g.UnitsPerMm, wide = 2f * TouchHands.RunFrom * mm; Vector2 from = hold is { } h ? Units(h, g) : new Vector2(l.Stick.xMin < 1f ? l.Insets.x + 24f * mm : l.Stick.xMax - l.Insets.z - 24f * mm, ScreenShape.Reference - l.Insets.w - 21f * mm); restA = Mathf.MoveTowards(restA, hold != null ? 1f : rests ? .45f : 0f, udt * 5f);
            stick.Show(restA > 0f); thumb.Show(restA > 0f); if (restA > 0f) { stick.At(from.x - wide / 2, from.y - wide / 2).Size(wide, wide).Op(restA * alpha); float t = 6.5f * mm; var by = Vector2.ClampMagnitude(GameInput.Hands.StickBy, TouchHands.RunFrom / TouchHands.Full); lastBy = hold != null ? new Vector2(by.x, -by.y) * (TouchHands.Full * mm) : Vector2.zero; thumb.At(from.x + lastBy.x - t / 2, from.y + lastBy.y - t / 2).Size(t, t).Op(restA * alpha); }
            bool talk = GameInput.Hands.Held(GameAction.Talk); int way = talk ? TouchRules.Sign(GameInput.Hands.SlideOf(GameAction.Talk)) ?? -1 : -1; Vector2 mid = default; foreach (var x in l.Spots) if (x.Action == GameAction.Talk) mid = x.At;
            for (int i = 0; i < 4; i++) { var s = signs[i]; s.Show(talk && mid != default); if (!talk) continue; s.Set(T.S("touch_sign_" + i)); s.Is("on", way == i); float o = l.Unit * .72f; s.At(mid.x + (i == 1 ? o : i == 2 ? -o : 0f) - 110f, mid.y + (i == 0 ? -o : i == 3 ? o * .9f : 0f) - 22f); s.Font(Mathf.Max(26f, 2f * mm)); }
        }
        static Vector2 Units(Vector2 px, in TouchGlass g) => new(px.x / g.Scale, (g.H - ScreenShape.Bar(g.W, g.H) - px.y) / g.Scale);
        public void Back(bool on, TouchLayout l, float udt) { backA = Mathf.MoveTowards(backA, on ? 1f : 0f, udt * 8f); back.Show(on || backA > 0f); back.pickingMode = on ? PickingMode.Position : PickingMode.Ignore; if (l == null) return; var s = l.Back; back.At(s.At.x - s.Hit / 2, s.At.y - s.Hit / 2).Size(s.Hit, s.Hit).Op(backA); }
        public void Nothing() { foreach (var d in discs) if (d != null) { d.Shown = 0f; d.Show(false); } restA = 0f; stick.Show(false); thumb.Show(false); foreach (var s in signs) s.Show(false); }
    }
}
