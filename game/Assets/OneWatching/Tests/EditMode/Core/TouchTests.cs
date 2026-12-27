using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
namespace OneWatching.Tests
{
    /// <summary>Two thumbs on a sheet of glass: what they mean, and where the buttons stand on every shape of screen.</summary>
    public class TouchTests
    {
        const float Mm = 16f, Dt = 1f / 60f;
        static TouchPlan Plan(params TouchSpot[] s) { var p = new TouchPlan { Stick = new Rect(0, 0, 1000, 700), PixelsPerMm = Mm }; p.Spots.AddRange(s); return p; }
        static Finger F(int id, float x, float y, bool end = false) => new() { Id = id, At = new Vector2(x, y), Ended = end };
        static void T(TouchHands h, TouchPlan p, params Finger[] f) => h.Tick(f, p, Dt);
        static TouchSpot Spot(GameAction a, float x, float y, TouchSlide s = TouchSlide.Look) => new() { Action = a, At = new Vector2(x, y), Reach = 5 * Mm, Slide = s };

        [Test] public void TheStickStandsWhereTheThumbComesDown()
        {
            var h = new TouchHands(); var p = Plan(); T(h, p, F(1, 300, 200)); Assert.AreEqual(Vector2.zero, h.Move); Assert.AreEqual(new Vector2(300, 200), h.StickAt);
            T(h, p, F(1, 300, 200 + 8 * Mm)); Assert.AreEqual(1f, h.Move.y, .001f); Assert.IsFalse(h.Held(GameAction.Run)); T(h, p, F(1, 300, 200 + 12 * Mm)); Assert.IsTrue(h.Held(GameAction.Run), "further is running"); T(h, p, F(1, 300, 200 + 10 * Mm)); Assert.IsTrue(h.Running, "it does not flutter at the edge");
            T(h, p, F(1, 300, 200 + 8 * Mm)); Assert.IsFalse(h.Running); T(h, p); Assert.AreEqual(Vector2.zero, h.Move); Assert.IsNull(h.StickAt);
        }
        [Test] public void TheStickComesAlongSoTurningRoundIsShort()
        {
            var h = new TouchHands(); var p = Plan(); T(h, p, F(1, 300, 200)); T(h, p, F(1, 300, 200 + 40 * Mm)); T(h, p, F(1, 300, 200 + (40 - 24) * Mm)); Assert.Less(h.Move.y, -.9f);
        }
        [Test] public void ARestingThumbDoesNotTurnTheHead()
        {
            var h = new TouchHands(); var p = Plan(); T(h, p, F(2, 1500, 400)); for (int i = 0; i < 60; i++) { T(h, p, F(2, 1500 + (i % 2) * .25f * Mm, 400)); if (i > 10) Assert.AreEqual(Vector2.zero, h.Look, "looking at one thing for a second, " + i); }
            float sum = 0; for (int i = 1; i <= 100; i++) { T(h, p, F(2, 1500 + i * .2f * Mm, 400)); sum += h.Look.x; } Assert.AreEqual(20f, sum, .5f, "and what it moves is not lost");
        }
        [Test] public void SlowAimsAndFastTurnsRound()
        {
            Assert.AreEqual(TouchLook.Slow, TouchLook.PerMm(5)); Assert.AreEqual(TouchLook.Fast, TouchLook.PerMm(500)); float turn = 0; for (int i = 0; i < 12; i++) turn += TouchLook.Degrees(new Vector2(40f / 12, 0), Dt, 1f).x; Assert.That(turn, Is.InRange(120f, 200f), "a flick of four centimetres looks behind him");
            Assert.AreEqual(Vector2.zero, TouchLook.Tilt(new Vector3(.01f, .01f, 0), Dt, 1), "a hand that shakes a little"); Assert.AreNotEqual(Vector2.zero, TouchLook.Tilt(new Vector3(0, 1, 0), Dt, 1));
        }
        [Test] public void AFingerKeepsItsJob()
        {
            var h = new TouchHands(); var p = Plan(); T(h, p, F(1, 300, 300), F(2, 1500, 400)); p.Spots.Add(Spot(GameAction.Pose, 1500, 400)); T(h, p, F(1, 300, 400), F(2, 1500, 400)); Assert.IsFalse(h.Held(GameAction.Pose), "a button that appears under it is not pressed");
            T(h, p, F(1, 1500, 400), F(2, 1500, 300)); Assert.Greater(h.Move.x, .9f, "the walking thumb may cross the middle"); Assert.Less(h.Look.y, 0f);
        }
        [Test] public void ATapInOneFrameIsHeldForOneFrame()
        {
            var h = new TouchHands(); var p = Plan(Spot(GameAction.Interact, 1700, 200)); T(h, p, F(3, 1700, 200, true)); Assert.IsTrue(h.Pressed(GameAction.Interact)); Assert.IsTrue(h.Held(GameAction.Interact)); T(h, p); Assert.IsFalse(h.Held(GameAction.Interact)); Assert.IsFalse(h.Any);
        }
        [Test] public void ATapBesideTheButtonsIsAUseOnlyWhereItMayBe()
        {
            foreach (bool may in new[] { true, false }) { var h = new TouchHands(); var p = Plan(); p.Taps = may; T(h, p, F(1, 1500, 500)); T(h, p, F(1, 1500, 500, true)); T(h, p); Assert.AreEqual(may, h.Pressed(GameAction.Interact)); T(h, p); Assert.IsFalse(h.Held(GameAction.Interact)); }
            var g = new TouchHands(); var q = Plan(); q.Taps = true; T(g, q, F(1, 1500, 500)); T(g, q, F(1, 1600, 500)); T(g, q, F(1, 1600, 500, true)); T(g, q); Assert.IsFalse(g.Pressed(GameAction.Interact), "looking is not using");
        }
        [Test] public void OneThumbHoldsTheBreathAndLooks()
        {
            var h = new TouchHands(); var p = Plan(Spot(GameAction.HoldBreath, 1800, 100)); T(h, p, F(1, 1800, 100)); T(h, p, F(1, 1800 - 2 * Mm, 100)); Assert.AreEqual(Vector2.zero, h.Look, "a button that slips a little is still only a button"); float x = 0; for (int i = 3; i < 12; i++) { T(h, p, F(1, 1800 - i * Mm, 100)); x += h.Look.x; Assert.IsTrue(h.Held(GameAction.HoldBreath)); } Assert.Less(x, -6f);
        }
        [Test] public void TheGapFollowsTheThumbAndTheHeadTurnsSideways()
        {
            var h = new TouchHands(); var p = Plan(Spot(GameAction.Peek, 1700, 400, TouchSlide.Gap)); T(h, p, F(1, 1700, 400)); Assert.AreEqual(.55f, TouchRules.Gap(h.SlideOf(GameAction.Peek).y), .01f); T(h, p, F(1, 1700, 400 + 9 * Mm)); T(h, p, F(1, 1700, 400 + 9.5f * Mm)); Assert.AreEqual(0f, h.Look.y); Assert.AreEqual(1f, TouchRules.Gap(h.SlideOf(GameAction.Peek).y), .01f); T(h, p, F(1, 1700, 400 - 9 * Mm)); Assert.AreEqual(.2f, TouchRules.Gap(h.SlideOf(GameAction.Peek).y), .01f, "never quite shut while he holds it");
        }
        [Test] public void AtAPanelTheFingerIsTheHand()
        {
            var h = new TouchHands(); var p = Plan(); p.Points = true; T(h, p, F(1, 300, 300)); Assert.AreEqual(new Vector2(300, 300), h.Pointer); Assert.IsTrue(h.Pressed(GameAction.Interact)); T(h, p, F(1, 400, 300)); Assert.AreEqual(new Vector2(400, 300), h.Pointer); Assert.AreEqual(Vector2.zero, h.Move);
        }
        [Test] public void ASecondFingerAtAPanelTakesNothingOutOfTheHand()
        {
            var h = new TouchHands(); var p = Plan(); p.Points = true; T(h, p, F(1, 300, 300)); T(h, p, F(1, 320, 300), F(2, 1500, 500)); Assert.AreEqual(new Vector2(320, 300), h.Pointer); Assert.IsFalse(h.Pressed(GameAction.Interact)); T(h, p, F(2, 1500, 500)); Assert.IsNull(h.Pointer); T(h, p, F(2, 1500, 500), F(3, 400, 300)); Assert.AreEqual(new Vector2(400, 300), h.Pointer, "and the next touch works again");
        }
        [Test] public void UnderAPageNobodyWalks()
        {
            var h = new TouchHands(); var p = Plan(); T(h, p, F(1, 300, 300)); p.Closed = true; T(h, p, F(1, 300, 500), F(2, 1500, 300)); T(h, p, F(1, 300, 500), F(2, 1600, 300)); Assert.AreEqual(Vector2.zero, h.Move); Assert.AreEqual(Vector2.zero, h.Look); p.Closed = false; p.Taken = _ => true; T(h, p, F(1, 300, 500), F(2, 1600, 300), F(3, 1500, 300)); T(h, p, F(1, 300, 500), F(2, 1600, 300), F(3, 1300, 300)); Assert.AreEqual(Vector2.zero, h.Look, "what a page took it keeps");
        }

        // ---- which buttons
        static int M(params GameAction[] a) { int m = 0; foreach (var x in a) m |= TouchOffers.Bit(x); return m; }
        [Test] public void ButtonsAreThereOnlyWhileTheyMeanSomething()
        {
            Assert.AreEqual(0, TouchRules.Buttons(new TouchScene())); Assert.AreEqual(M(GameAction.Pause), TouchRules.Buttons(new TouchScene { Play = true }));
            Assert.AreEqual(M(GameAction.Pause, GameAction.Skip), TouchRules.Buttons(new TouchScene { Play = true, Cutscene = true, Skip = true, Player = M(GameAction.Crouch, GameAction.Film) }));
            Assert.AreEqual(M(GameAction.Pause, GameAction.Pose), TouchRules.Buttons(new TouchScene { Play = true, Cutscene = true, Scene = M(GameAction.Pose) }), "what the scene asks for is always there"); Assert.IsTrue(TouchOffers.Has(TouchRules.Buttons(new TouchScene { Play = true, Named = M(GameAction.HoldBreath) }), GameAction.HoldBreath), "what the prompt names is always there");
            Assert.IsTrue(TouchOffers.Has(TouchRules.Buttons(new TouchScene { Play = true, Phone = true }), GameAction.Phone), "the phone can be put away"); Assert.IsFalse(TouchOffers.Has(TouchRules.Buttons(new TouchScene { Play = true, Panel = true, Player = M(GameAction.Crouch) }), GameAction.Crouch)); Assert.IsTrue(TouchOffers.Has(TouchRules.Buttons(new TouchScene { Play = true, Coop = true }), GameAction.Talk));
        }
        [Test] public void NothingHeldIsGivenAwayByATap() { int all = -1; Assert.IsFalse(TouchRules.Taps(new TouchScene { Play = true, Hiding = true }, all)); Assert.IsFalse(TouchRules.Taps(new TouchScene { Play = true, Posing = true }, all)); Assert.IsTrue(TouchRules.Taps(new TouchScene { Play = true }, all)); Assert.IsFalse(TouchRules.Taps(new TouchScene { Play = true }, 0)); }
        [Test] public void NoMoreThanFiveWhileHeWalks()
        {
            var all = new[] { GameAction.Interact, GameAction.Crouch, GameAction.Flashlight, GameAction.Pose, GameAction.HoldBreath, GameAction.Film, GameAction.Phone, GameAction.Peek, GameAction.LookBack, GameAction.Throw, GameAction.Breathe }; int Count(int m) { int n = 0; m &= ~TouchOffers.Bit(GameAction.Pause); while (m != 0) { n += m & 1; m >>= 1; } return n; }
            for (int k = 0; k < 1 << all.Length; k++) foreach (bool two in new[] { false, true })
            {
                int m = 0; for (int i = 0; i < all.Length; i++) if ((k >> i & 1) != 0) m |= TouchOffers.Bit(all[i]); var s = new TouchScene { Play = true, Player = m, Coop = two }; int b = TouchRules.Buttons(s); Assert.LessOrEqual(Count(b), TouchRules.Most); if (two) Assert.IsTrue(TouchOffers.Has(b, GameAction.Talk));
                // what saves him never gives way to what is only nice to have
                foreach (var a in new[] { GameAction.Interact, GameAction.Crouch, GameAction.HoldBreath }) if (TouchOffers.Has(m, a)) Assert.IsTrue(TouchOffers.Has(b, a), a.ToString()); foreach (var a in all) { if (TouchOffers.Has(m, GameAction.Pose) && (a == GameAction.Film || a == GameAction.Throw)) continue; /* one place: posing comes first there */ s.Named = TouchOffers.Bit(a); Assert.IsTrue(TouchOffers.Has(TouchRules.Buttons(s), a), "what the prompt names is there: " + a); }
            }
            Assert.IsTrue(TouchOffers.Has(TouchRules.Buttons(new TouchScene { Play = true, Player = ~M(GameAction.Pose), Filming = true }), GameAction.Film), "a camera that runs can be switched off");
        }
        [Test] public void ATapHoldsTheBreathWhileBothThumbsAreBusy()
        {
            float t = 0; bool Go(bool pressed, bool held, bool creeps = true) => TouchRules.LetsGo(ref t, pressed, held, creeps, .1f);
            Assert.IsFalse(Go(true, true)); Assert.IsFalse(Go(false, true)); for (int i = 0; i < 50; i++) Assert.IsFalse(Go(false, false), "a tap: it stays held without the finger"); Assert.IsTrue(Go(false, false, false), "he is out of it: nothing stays held");
            Go(true, true); for (int i = 0; i < 6; i++) Assert.IsFalse(Go(false, true, i < 3), "never while the finger is there"); Assert.IsTrue(Go(false, false), "a long touch ends with the finger");
        }
        /// <summary>Moving, the gap and the breath at once: the stick for one thumb, the gap for the other, and the breath with a tap of the second.</summary>
        [Test] public void OnHisKneesTwoThumbsAreEnough()
        {
            foreach (var sc in screens) { var g = Glass(sc); var l = TouchLayout.Of(g, TouchTaste.Plain, TouchRules.Buttons(new TouchScene { Play = true, Hiding = true, Player = M(GameAction.HoldBreath, GameAction.Peek, GameAction.Interact) })); var p = new TouchPlan(); l.Fill(p, g, true); Vector2 At(GameAction a) => p.Spots.Find(s => s.Action == a).At; var stick = new Vector2(sc.w * .15f, sc.h * .3f); Vector2 breath = At(GameAction.HoldBreath), gap = At(GameAction.Peek);
                Finger W(float up) => F(1, stick.x, stick.y + up * g.PixelsPerMm); var h = new TouchHands(); T(h, p, W(0)); T(h, p, W(8), F(2, breath.x, breath.y)); Assert.IsTrue(h.Pressed(GameAction.HoldBreath), sc.name); T(h, p, W(8), F(2, breath.x, breath.y, true)); T(h, p, W(8), F(3, gap.x, gap.y)); T(h, p, W(8), F(3, gap.x, gap.y)); Assert.IsTrue(h.Held(GameAction.Peek), sc.name); Assert.Greater(h.Move.y, .5f, sc.name); Assert.IsFalse(h.Held(GameAction.HoldBreath)); }
        }
        [Test] public void TheWordsOnTheButtonsCanBeRead()
        {
            Assert.AreEqual("Hold\nbreath", TouchText.OnButton("Hold breath", 100).text); Assert.AreEqual("Use", TouchText.OnButton("Use", 100).text);
            foreach (var sc in screens) { var g = Glass(sc); var l = TouchLayout.Of(g, TouchTaste.Plain, M(GameAction.HoldBreath)); var (text, font) = TouchText.OnButton("Hold breath", l.Spots[0].Draw); Assert.GreaterOrEqual(font / g.UnitsPerMm, sc.name.StartsWith("4:3") && sc.inch > 9 ? 1.8f : 1.5f, sc.name + ": letters in mm"); Assert.LessOrEqual(6 * .58f * font, l.Spots[0].Draw * .8f, "and the longer word stays on its disc"); }
        }
        [Test] public void FourSignsWithOneThumb() { Assert.IsNull(TouchRules.Sign(new Vector2(.1f, .2f))); Assert.AreEqual(0, TouchRules.Sign(Vector2.up)); Assert.AreEqual(1, TouchRules.Sign(Vector2.right)); Assert.AreEqual(2, TouchRules.Sign(Vector2.left)); Assert.AreEqual(3, TouchRules.Sign(Vector2.down)); }

        // ---- where they stand
        static readonly (string name, int w, int h, float inch, float notch)[] screens = { ("20:9 6.7", 2400, 1080, 6.7f, 100), ("20:9 6.0", 2400, 1080, 6.0f, 90), ("20:9 720p", 1600, 720, 6.5f, 60), ("16:9 5.5", 1920, 1080, 5.5f, 0), ("21:9 6.5", 2520, 1080, 6.5f, 110), ("16:10 tablet", 1920, 1200, 10.4f, 0), ("4:3 tablet", 2048, 1536, 9.7f, 0), ("4:3 large", 2732, 2048, 12.9f, 0), ("4:3 small", 1024, 768, 7.9f, 0), ("folded open", 2176, 1812, 7.6f, 60) };
        static TouchGlass Glass((string name, int w, int h, float inch, float notch) s) => new() { W = s.w, H = s.h, Handheld = true, Dpi = Mathf.Sqrt((float)s.w * s.w + (float)s.h * s.h) / s.inch, Safe = new Rect(s.notch, 40, s.w - s.notch, s.h - 40) };
        static IEnumerable<TouchScene> Scenes()
        {
            var some = new[] { GameAction.Interact, GameAction.Crouch, GameAction.Flashlight, GameAction.Pose, GameAction.HoldBreath, GameAction.Film, GameAction.Phone, GameAction.Peek, GameAction.LookBack, GameAction.Throw, GameAction.Breathe };
            for (int k = 0; k < 1 << some.Length; k += 3) { int m = 0; for (int i = 0; i < some.Length; i++) if ((k >> i & 1) != 0) m |= TouchOffers.Bit(some[i]); yield return new TouchScene { Play = true, Player = m, Coop = k % 2 == 0, Hiding = k % 5 == 0, Skip = k % 7 == 0, Named = k % 11 == 0 ? M(GameAction.Peek, GameAction.Film) : 0 }; } yield return new TouchScene { Play = true, Player = -1, Coop = true };
        }
        static IEnumerable<TouchTaste> Tastes() { foreach (bool left in new[] { false, true }) foreach (float size in new[] { 1f, 1.3f, 1.6f }) foreach (float at in new[] { 0f, .5f, 1f }) yield return new TouchTaste { Left = left, Size = size, In = at, Up = at }; }
        static float Gap(Rect r, Vector2 p) => Vector2.Distance(p, new Vector2(Mathf.Clamp(p.x, r.xMin, r.xMax), Mathf.Clamp(p.y, r.yMin, r.yMax)));

        [Test] public void EveryTargetIsAsLargeAsAFingertipAndNoneCoversAnother()
        {
            foreach (var sc in screens) { var g = Glass(sc); float mm = g.UnitsPerMm, w = ScreenShape.WidthInReference(sc.w, sc.h); foreach (var t in Tastes()) foreach (var s in Scenes())
            {
                var l = TouchLayout.Of(g, t, TouchRules.Buttons(s)); string at = $"{sc.name} left {t.Left} size {t.Size} in {t.In}"; var i = l.Insets; for (int a = 0; a < l.Spots.Count; a++)
                {
                    var x = l.Spots[a]; Assert.GreaterOrEqual(x.Hit / mm, TouchLayout.LeastMm - .01f, at + " " + x.Action); float r = x.Hit / 2; Assert.IsTrue(x.At.x - r >= i.x - .5f && x.At.x + r <= w - i.z + .5f && x.At.y - r >= i.y - .5f && x.At.y + r <= 1080 - i.w + .5f, at + " under the notch: " + x.Action + x.At);
                    for (int b = a + 1; b < l.Spots.Count; b++) Assert.GreaterOrEqual(Vector2.Distance(x.At, l.Spots[b].At), (x.Draw + l.Spots[b].Draw) / 2, at + ": " + x.Action + " on " + l.Spots[b].Action);
                }
            } }
        }
        [Test] public void TheThumbsLieOnNothingThatMatters()
        {
            foreach (var sc in screens) { var g = Glass(sc); float w = ScreenShape.WidthInReference(sc.w, sc.h); foreach (bool left in new[] { false, true }) foreach (var s in Scenes())
            {
                var t = TouchTaste.Plain; t.Left = left; var l = TouchLayout.Of(g, t, TouchRules.Buttons(s)); string at = sc.name + (left ? " left" : ""); float text = w - 2 * l.Side; Assert.Greater(text, 480f, at + ": a caption has room"); var subs = new Rect(l.Side, 1080 - 74 - 116, text, 116); var count = new Rect(Mathf.Max(l.Insets.x, l.Insets.z) + 48, l.Insets.y + 30, 400, 54); var faces = new Rect(w * .32f, 200, w * .36f, 600);
                foreach (var x in l.Spots) { Assert.GreaterOrEqual(Gap(subs, x.At), x.Draw / 2 - 1, at + ": captions under " + x.Action); Assert.GreaterOrEqual(Gap(count, x.At), x.Draw / 2 - 1, at + ": the count under " + x.Action); Assert.GreaterOrEqual(Gap(faces, x.At), x.Draw / 2, at + ": the middle under " + x.Action); }
            } }
        }
        [Test] public void InALockerEveryThumbHasOneOfTheTwo()
        {
            foreach (var sc in screens) { var g = Glass(sc); foreach (var t in Tastes())
            {
                var l = TouchLayout.Of(g, t, -1, true); var breath = l.Spots.Find(s => s.Action == GameAction.HoldBreath); var gap = l.Spots.Find(s => s.Action == GameAction.Peek); string at = $"{sc.name} left {t.Left} size {t.Size} in {t.In}"; Assert.AreEqual(1, l.Spots.FindAll(s => s.Action == GameAction.HoldBreath).Count);
                Assert.IsTrue(breath.At.x < l.Width / 2 != gap.At.x < l.Width / 2, at); float r = breath.Hit / 2; Assert.IsTrue(breath.At.x - r >= l.Insets.x - .5f && breath.At.x + r <= l.Width - l.Insets.z + .5f && breath.At.y + r <= 1080 - l.Insets.w + .5f, at + ": on the glass"); Assert.GreaterOrEqual(l.Side, Mathf.Min(breath.At.x, l.Width - breath.At.x) + r - .5f, at + ": captions beside it"); Assert.Less(1080 - breath.At.y + r, 33f * g.UnitsPerMm + 1f + l.Insets.w + (t.Size - 1f) * 33f * g.UnitsPerMm, at + ": below the chat");
            } }
        }
        [Test] public void TheBlackBarBelowThePictureIsTheStickToo()
        {
            foreach (bool left in new[] { false, true }) foreach (var sc in screens) { var g = Glass(sc); var t = TouchTaste.Plain; t.Left = left; var p = new TouchPlan(); TouchLayout.Of(g, t, 0).Fill(p, g, false); Assert.IsTrue(p.Stick.Contains(new Vector2(left ? sc.w - 2 : 1, 1)), sc.name); Assert.IsFalse(p.Stick.Contains(new Vector2(left ? 1 : sc.w - 2, 1)), sc.name); }
        }
        [Test] public void WhatTheSceneListensToIsLentAndGivenBack() { TouchOffers.Clear(); using (TouchOffers.Also(GameAction.Film)) Assert.AreEqual(M(GameAction.Film), TouchOffers.Scene); Assert.AreEqual(0, TouchOffers.Scene); }
        [Test] public void AfterASetSizeThereIsStillRoomForTheCaption() { foreach (var sc in screens) foreach (var t in Tastes()) { var l = TouchLayout.Of(Glass(sc), t, -1); Assert.Greater(l.Width - 2 * l.Side, 300f, $"{sc.name} size {t.Size} in {t.In}"); } }
        [Test] public void WhatIsDrawnIsWhatIsTouched()
        {
            var g = Glass(screens[6]); var l = TouchLayout.Of(g, TouchTaste.Plain, M(GameAction.Interact, GameAction.Pause)); var p = new TouchPlan(); l.Fill(p, g, false); Assert.AreEqual(2, p.Spots.Count); foreach (var s in p.Spots) { Assert.That(s.At.x, Is.InRange(0, 2048)); Assert.That(s.At.y, Is.InRange(0, 1536)); } Assert.Less(p.Spots[0].At.y, 768, "use is below, and the glass counts from below"); Assert.Greater(p.Spots[1].At.y, 1000); Assert.Less(p.Stick.xMax, 1024);
        }
        [Test] public void APhoneThatSaysNothingAboutItself() { var g = new TouchGlass { W = 2400, H = 1080, Handheld = true }; Assert.That(g.PixelsPerMm, Is.InRange(14f, 19f)); g.Dpi = 9999; Assert.Less(g.PixelsPerMm, 24f); g.Dpi = 30; Assert.Greater(g.PixelsPerMm, 7f); }
        [Test] public void LettersOnASmallScreenAreTwoMillimetres()
        {
            foreach (var sc in screens) { var g = Glass(sc); var (ui, cap) = TouchText.Sizes(g.UnitsPerMm); Assert.GreaterOrEqual(23 * ui / g.UnitsPerMm, 1.95f, sc.name + " chat"); Assert.GreaterOrEqual(31 * cap / g.UnitsPerMm, 2.2f, sc.name + " captions"); Assert.That(ui, Is.InRange(1f, 1.6f)); }
        }
        [Test] public void AShakeIsShortAndSometimesOnlyShorter()
        {
            Assert.AreEqual((0, 0), Buzz.Plan(0, 1, true)); Assert.AreEqual((0, 0), Buzz.Plan(.05f, .2f, false)); var (ms, strength) = Buzz.Plan(.25f, .1f, true); Assert.AreEqual((100, 128), (ms, strength)); Assert.AreEqual((50, 255), Buzz.Plan(.25f, .1f, false)); Assert.LessOrEqual(Buzz.Plan(1, 60, true).ms, 400);
        }
    }
}
