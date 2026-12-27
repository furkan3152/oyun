// Where the buttons of a touch screen stand and when they are there. Numbers only: the view draws what this says, the tests hold it against every shape of screen.
using System;
using System.Collections.Generic;
using UnityEngine;
namespace OneWatching
{
    /// <summary>What the modules have to offer right now, one bit for each GameAction. The player, the panel he works at and the story write it; only the interface reads it.</summary>
    public static class TouchOffers
    {
        /** he has his hands free, and these mean something */ public static int Player; /** the panel he works at */ public static int Panel; /** the scene listens to these without a goal: see Also */ public static int Scene; /** the panel or the desk is worked with the finger itself */ public static bool PanelPoints, DeskPoints; /** he hides where walking moves him nowhere: his left thumb is free */ public static bool StaysPut; /** he hides where walking moves him, on his knees or with the box: both thumbs are busy, and the breath has to stay held without one */ public static bool Creeps; /** 0..1, how far the gap is open that he holds */ public static float Gap => GameInput.UsingTouch ? TouchRules.Gap(GameInput.Hands.SlideOf(GameAction.Peek).y) : 1f;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] public static void Clear() { Player = Panel = Scene = 0; PanelPoints = DeskPoints = StaysPut = Creeps = false; }
        /// <summary>The scene listens to this button without asking for it: it is there until the loan is given back. Nothing but the glass knows of it.</summary>
        public static Loan Also(GameAction a) { Scene |= Bit(a); return new Loan(Bit(a)); }
        public readonly struct Loan : IDisposable { readonly int bit; public Loan(int bit) => this.bit = bit; public void Dispose() => Scene &= ~bit; }
        public static int Bit(GameAction a) => 1 << (int)a; public static bool Has(int mask, GameAction a) => (mask & 1 << (int)a) != 0;
    }

    /// <summary>One moment of the game, as far as buttons are concerned.</summary>
    public struct TouchScene { public bool Play, Cutscene, Skip, Phone, Hiding, Posing, Panel, Coop, Filming; public int Player, PanelOffers, Scene, /** what the prompt on the screen names */ Named; }

    /// <summary>Few buttons, and only while they mean something. Never two for one place.</summary>
    public static class TouchRules
    {
        const int Hands = 1 << (int)GameAction.Interact | 1 << (int)GameAction.Crouch | 1 << (int)GameAction.Flashlight | 1 << (int)GameAction.Pose | 1 << (int)GameAction.HoldBreath | 1 << (int)GameAction.Breathe | 1 << (int)GameAction.Film | 1 << (int)GameAction.Phone | 1 << (int)GameAction.Skip | 1 << (int)GameAction.Talk | 1 << (int)GameAction.Peek | 1 << (int)GameAction.LookBack | 1 << (int)GameAction.Throw;
        public static int Buttons(in TouchScene s)
        {
            if (!s.Play) return 0; int pause = 1 << (int)GameAction.Pause, m = s.Panel ? s.PanelOffers : s.Player | s.Scene | s.Named; m &= Hands;
            if (s.Coop && !s.Panel && !s.Phone) m |= TouchOffers.Bit(GameAction.Talk); if (s.Phone) m = m & ~(TouchOffers.Bit(GameAction.Film) | TouchOffers.Bit(GameAction.Throw) | TouchOffers.Bit(GameAction.Pose)) | TouchOffers.Bit(GameAction.Phone);
            if (s.Cutscene) m &= s.Scene | s.Named | TouchOffers.Bit(GameAction.Talk); m &= ~TouchOffers.Bit(GameAction.Skip); if (s.Skip && !TouchOffers.Has(m, GameAction.Interact)) m |= TouchOffers.Bit(GameAction.Skip);
            // one place, one button: what the prompt names comes first, then what he cannot do otherwise
            int asked = s.Named | s.Scene; bool Named(GameAction a) => TouchOffers.Has(asked, a); One(ref m, GameAction.Pose, Named(GameAction.Film) || s.Filming ? GameAction.Film : GameAction.Throw, GameAction.Throw, GameAction.Film); One(ref m, s.Hiding || Named(GameAction.Peek) ? GameAction.Peek : GameAction.LookBack, GameAction.LookBack, GameAction.Peek);
            if (!s.Panel && !s.Phone && !s.Hiding && !s.Posing && !s.Cutscene) m = Few(m, asked, s.Filming);
            return m | pause;
        }
        /// <summary>No more than these beside each other while he walks. The place of the large one is always counted, so that nothing comes and goes when he looks at a thing.</summary>
        public const int Most = 5;
        // What he cannot be without comes first: what is asked for, the partner, the camera that runs, then what keeps him alive.
        static readonly GameAction[] first = { GameAction.Crouch, GameAction.Pose, GameAction.HoldBreath, GameAction.Flashlight, GameAction.Throw, GameAction.LookBack, GameAction.Peek, GameAction.Breathe, GameAction.Film, GameAction.Phone };
        static int Few(int m, int asked, bool filming)
        {
            int large = TouchOffers.Bit(GameAction.Interact) | TouchOffers.Bit(GameAction.Skip), keep = m & large, left = Most - 1; void Take(int b) { b &= m & ~keep; if (b != 0 && left > 0) { keep |= b; left--; } }
            for (int i = 0; i < first.Length; i++) Take(TouchOffers.Bit(first[i]) & asked); Take(TouchOffers.Bit(GameAction.Talk)); if (filming) Take(TouchOffers.Bit(GameAction.Film)); for (int i = 0; i < first.Length; i++) Take(TouchOffers.Bit(first[i])); return keep;
        }
        static void One(ref int m, params GameAction[] order) { bool taken = false; for (int i = 0; i < order.Length; i++) { int b = 1 << (int)order[i]; if ((m & b) == 0) continue; bool again = false; for (int k = 0; k < i; k++) again |= order[k] == order[i]; if (again) continue; if (taken) m &= ~b; taken = true; } }
        /// <summary>A tap beside the buttons is a use, except where using means giving up his place.</summary>
        public static bool Taps(in TouchScene s, int buttons) => s.Play && !s.Hiding && !s.Posing && !s.Phone && (s.Cutscene || TouchOffers.Has(buttons, GameAction.Interact));
        /// <summary>The finger lies on the button: half a gap. Up opens it, down leaves a slit.</summary>
        public static float Gap(float slide) => Mathf.Clamp(.55f + slide * .6f, .2f, 1f);
        /** seconds: a touch of the breath that is shorter than this keeps it held without the finger */ public const float TapHolds = .35f;
        /// <summary>The breath that was taken with a finger while both thumbs are needed: does it end now? since: how long the finger has been there.</summary>
        public static bool LetsGo(ref float since, bool pressed, bool held, bool creeps, float dt) { if (pressed) { since = 0f; return false; } if (held) { since += dt; return false; } bool was = since > TapHolds; if (was) since = 0f; return was || !creeps; }
        public static TouchSlide Slide(GameAction a, bool hiding) => a == GameAction.Talk ? TouchSlide.Own : a == GameAction.Peek ? hiding ? TouchSlide.Gap : TouchSlide.Own : TouchSlide.Look;
        /// <summary>Holding Talk and sliding: up look, right don't look, left wait, down here. Null: only a tap, and he says what matters most.</summary>
        public static int? Sign(Vector2 slide) => slide.magnitude < .45f ? null : Mathf.Abs(slide.y) >= Mathf.Abs(slide.x) ? slide.y > 0f ? 0 : 3 : slide.x > 0f ? 1 : 2;
    }

    public struct TouchGlass
    {
        public int W, H; /** pixels, origin lower left */ public Rect Safe; public float Dpi; public bool Handheld;
        public static TouchGlass Now => new() { W = Screen.width, H = Screen.height, Safe = Screen.safeArea, Dpi = Screen.dpi, Handheld = Tiers.Phone };
        /// <summary>Pixels on one millimetre. What a phone says about itself is a rounded class, and some say nothing: no phone is smaller than 4.6 inches and no tablet larger than 14.</summary>
        public float PixelsPerMm { get { float d = Dpi > 20f ? Dpi : Handheld ? 0f : 96f, diag = Mathf.Sqrt((float)W * W + (float)H * H); if (Handheld) d = d <= 0f ? diag / 6.3f : Mathf.Clamp(d, diag / 14f, diag / 4.6f); return Mathf.Max(1f, d / 25.4f); } }
        /** screen pixels for one unit of the interface */ public float Scale => Mathf.Max(.01f, (H - 2 * ScreenShape.Bar(W, H)) / ScreenShape.Reference); public float UnitsPerMm => PixelsPerMm / Scale;
        /// <summary>From the interface (origin upper left, inside the bars) to the glass.</summary>
        public Vector2 ToScreen(Vector2 u) => new(u.x * Scale, H - ScreenShape.Bar(W, H) - u.y * Scale);
        /// <summary>What the notch, the round corners and the bar of the system take: left, top, right, bottom, in units.</summary>
        public Vector4 Insets { get { float k = Scale, bar = ScreenShape.Bar(W, H); if (Safe.width < 1f || Safe.height < 1f) return Vector4.zero; return new Vector4(Mathf.Max(0f, Safe.xMin / k), Mathf.Max(0f, (H - Safe.yMax - bar) / k), Mathf.Max(0f, (W - Safe.xMax) / k), Mathf.Max(0f, (Safe.yMin - bar) / k)); } }
    }

    /// <summary>What the player has set.</summary>
    public struct TouchTaste { public bool Left; /** 1 = as large as a thumb needs */ public float Size; /** 0..1 from the edge to the middle, 0..1 from below to above */ public float In, Up; public static TouchTaste Plain => new() { Size = 1f }; public static TouchTaste Of(ISettings s) => s == null ? Plain : new TouchTaste { Left = s.On(Cfg.TouchLeft), Size = s.Get(Cfg.TouchSize, 1f), In = s.Get(Cfg.TouchIn, 0f), Up = s.Get(Cfg.TouchUp, 0f) }; }

    /// <summary>The buttons lie on an arc around the thumb that looks. All numbers in units of the interface, 1080 high, origin upper left.</summary>
    public sealed class TouchLayout
    {
        /// <summary>No target is smaller than this.</summary>
        public const float LeastMm = 9f; const float PlainMm = 9.4f, LeastUnits = 84f; /** a tablet lies further away than a phone: from a glass this high on, in mm, the buttons grow with it, by a fifth at most */ const float PhoneHigh = 85f, TabletHigh = 140f, Grows = .2f;
        public struct Spot { public GameAction Action; public Vector2 At; /** diameter of the drawn disc and of the target */ public float Draw, Hit; }
        public readonly List<Spot> Spots = new(); public float Width { get; private set; } /** one target */ public float Unit { get; private set; } /** so much beside the picture's middle belongs to the thumbs, on both sides: text stays out of it */ public float Side { get; private set; } public Rect Stick { get; private set; } public Vector4 Insets { get; private set; } /** how far the outermost column of the arc reaches from its edge, and how high the whole arc is: what stands in the corners keeps clear of it, whether a button is there or not */ public float Column { get; private set; } public float Full { get; private set; } /** the way back out of a page */ public Spot Back { get; private set; } /** highest edge of the arc */ public float Top { get; private set; }
        // from the lower corner, in targets: across and up. The large one is what he does with things; everything he may need together with it lies around it
        static readonly (GameAction a, float x, float y, float size)[] arc =
        {
            (GameAction.HoldBreath, .5f, .5f, 1f), (GameAction.Breathe, .5f, 1.54f, 1f), (GameAction.Flashlight, .5f, 2.58f, 1f), (GameAction.Phone, .5f, 3.62f, 1f), (GameAction.Crouch, 1.54f, .5f, 1f), (GameAction.Interact, 1.7f, 1.7f, 1.25f), (GameAction.Skip, 1.7f, 1.7f, 1.25f),
            (GameAction.Peek, 1.54f, 2.88f, 1f), (GameAction.LookBack, 1.54f, 2.88f, 1f), (GameAction.Pose, 2.88f, 2f, 1f), (GameAction.Film, 2.88f, 2f, 1f), (GameAction.Throw, 2.88f, 2f, 1f), (GameAction.Talk, 2.62f, .6f, 1f),
        };
        const float Tall = 4.12f;

        public static TouchLayout Of(in TouchGlass g, in TouchTaste t, int buttons, bool still = false)
        {
            var l = new TouchLayout(); float w = l.Width = ScreenShape.WidthInReference(g.W, g.H), h = ScreenShape.Reference, mm = g.UnitsPerMm; var ins = l.Insets = g.Insets; float unit = Mathf.Max(LeastUnits, PlainMm * mm) * Mathf.Max(1f + Grows * Mathf.InverseLerp(PhoneHigh, TabletHigh, g.H / g.PixelsPerMm), Mathf.Clamp(t.Size, 1f, 1.6f)), edge = Mathf.Max(26f, 3f * mm);
            float corner = t.Left ? ins.x : ins.z; unit = Mathf.Min(unit, Mathf.Max(LeastMm * mm, (h - ins.y - ins.w - 2f * edge) / Tall)); l.Unit = unit; float x0 = corner + edge + Mathf.Clamp01(t.In) * Mathf.Max(0f, Mathf.Min((w * .46f - corner - edge - 3.38f * unit) * .8f, w * .5f - 170f - corner - edge - 3.5f * unit)), y0 = ins.w + edge + Mathf.Clamp01(t.Up) * Mathf.Max(0f, h - ins.w - ins.y - 2f * edge - Tall * unit);
            bool left = t.Left; float X(float across) => left ? across : w - across; float side = x0 + 2.04f * unit; l.Top = h;
            foreach (var (a, x, y, size) in arc)
            {
                if (!TouchOffers.Has(buttons, a)) continue;
                // in a locker the breath and the gap are needed together: one for each thumb
                if (still && a == GameAction.HoldBreath) { float far = (t.Left ? ins.z : ins.x) + edge; l.Spots.Add(new Spot { Action = a, At = new Vector2(t.Left ? w - far - unit / 2f : far + unit / 2f, h - ins.w - edge - unit / 2f), Hit = unit, Draw = unit * .86f }); side = Mathf.Max(side, far + unit); continue; }
                var s = new Spot { Action = a, At = new Vector2(X(x0 + x * unit), h - y0 - y * unit), Hit = size * unit, Draw = size * unit * .86f }; l.Spots.Add(s); l.Top = Mathf.Min(l.Top, s.At.y - s.Hit / 2f); if (h - s.At.y - s.Hit / 2f < 190f) side = Mathf.Max(side, x0 + (x + size / 2f) * unit); // what stands as low as the captions
            }
            if (TouchOffers.Has(buttons, GameAction.Pause)) l.Spots.Add(new Spot { Action = GameAction.Pause, At = new Vector2(w / 2f, ins.y + Mathf.Max(unit / 2f, 40f)), Hit = Mathf.Max(LeastMm * mm, 80f), Draw = Mathf.Max(LeastMm * mm, 80f) * .6f });
            l.Side = side + .12f * unit; l.Column = x0 + 1.08f * unit; l.Full = y0 + Tall * unit + 12f; l.Back = new Spot { Action = GameAction.Pause, At = new Vector2(w - (ins.z + edge + unit / 2f), ins.y + edge * .6f + unit / 2f), Hit = unit, Draw = unit * .8f };
            float reach = w * .44f; l.Stick = new Rect(t.Left ? w - reach : 0f, h * .3f, reach, h * .7f); return l;
        }

        /// <summary>For the input: where the fingers meet these buttons.</summary>
        public void Fill(TouchPlan p, in TouchGlass g, bool hiding)
        {
            p.Spots.Clear(); foreach (var s in Spots) p.Spots.Add(new TouchSpot { Action = s.Action, At = g.ToScreen(s.At), Reach = s.Hit / 2f * g.Scale, Slide = TouchRules.Slide(s.Action, hiding) });
            Vector2 a = g.ToScreen(new Vector2(Stick.xMin, Stick.yMax)), b = g.ToScreen(new Vector2(Stick.xMax, Stick.yMin)); p.Stick = Rect.MinMaxRect(Stick.xMin <= 0f ? 0f : a.x, 0f, Stick.xMax >= Width - .5f ? g.W : b.x, b.y); /* the black bar below the picture is glass as well */ p.PixelsPerMm = g.PixelsPerMm;
        }
    }

    /// <summary>Letters that can be read on a small screen held in the hand.</summary>
    public static class TouchText
    {
        /// <summary>The word on a button: two words stand in two lines, and the longer one decides how large the letters are. draw: diameter of the disc.</summary>
        public static (string text, float font) OnButton(string word, float draw) { word ??= ""; int gap = word.IndexOf(' '), longest = gap < 0 ? word.Length : Mathf.Max(gap, word.Length - gap - 1); return (gap < 0 ? word : word.Substring(0, gap) + "\n" + word.Substring(gap + 1), Mathf.Min(draw * .2f, draw * 1.2f / Mathf.Max(5, longest))); }
        /// <summary>First start: how much larger the interface and the captions are than on a desk. The chat has 23 units, a caption 31.</summary>
        public static (float ui, float captions) Sizes(float unitsPerMm) => (Round(Mathf.Clamp(2f * unitsPerMm / 23f, 1f, 1.6f)), Mathf.Round(Mathf.Clamp(2.3f * unitsPerMm / 31f, 1f, 1.5f) * 10f) / 10f);
        static float Round(float v) => Mathf.Round(v * 20f) / 20f;
    }
}
