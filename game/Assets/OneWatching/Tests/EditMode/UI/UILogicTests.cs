using System; using System.Collections.Generic; using System.IO; using System.Linq; using System.Text.RegularExpressions;
using NUnit.Framework; using OneWatching.UI; using UnityEngine;
namespace OneWatching.Tests
{
    public class UITextTests
    {
        [Test] public void Numbers()
        {
            Assert.AreEqual("40,118,002", Num.Group(40118002)); Assert.AreEqual("999", Num.Short(999)); Assert.AreEqual("1.2K", Num.Short(1290)); Assert.AreEqual("40.1M", Num.Short(40118002)); Assert.AreEqual("0:21:07", Num.Timecode(1267)); Assert.AreEqual("1:02:03", Num.Clip(3723));
            Assert.AreEqual("1:02:03.45", Num.Run(3723.45)); Assert.AreEqual("3.45", Num.Run(3.45)); Assert.AreEqual("0.00", Num.Run(-1)); Assert.AreEqual("-1.2", Num.Delta(-1.24)); Assert.AreEqual("+1:03.4", Num.Delta(63.4)); Assert.AreEqual("+0.0", Num.Delta(-.01));
            Assert.AreEqual("4.2", Num.Looked(4.2f)); Assert.AreEqual("0.1", Num.Looked(0.02f));
        }
        [Test] public void FillTakesNamesInOrder()
        {
            Assert.AreEqual("Chapter 2, 9:41", Num.Fill("Chapter {chapter}, {time}", 2, "9:41")); Assert.AreEqual("a a b", Num.Fill("{x} {x} {y}", "a", "b")); Assert.AreEqual("only ", Num.Fill("only {x}")); Assert.AreEqual("open { brace", Num.Fill("open { brace", 1)); Assert.AreEqual("", Num.Fill(null)); Assert.AreEqual("{b}", Num.Fill("{a}", "{b}"));
        }
        [Test] public void PromptsShowTheBoundKey()
        {
            string L(GameAction a) => "<" + a + ">"; var p = PromptText.Parse("[{Interact}] Hide", L); Assert.AreEqual(2, p.Count); Assert.IsTrue(p[0].Key); Assert.AreEqual("<Interact>", p[0].Text); Assert.AreEqual("Hide", p[1].Text);
            Assert.AreEqual("<Film>", PromptText.Parse("{Film} Stop", L)[0].Text); Assert.AreEqual("<Interact>", PromptText.Parse("Open", L)[0].Text); Assert.AreEqual("<HoldBreath>", PromptText.Parse("[Hold breath]", L)[0].Text); Assert.AreEqual(0, PromptText.Parse(" ", L).Count); Assert.AreEqual("a [b", PromptText.Parse("a [b", L)[1].Text);
        }
        [Test] public void LongLinesAreCutWhereABreathIs()
        {
            const string s = "Okay. Okay, chat, we are inside. It smells like a swimming pool and pretzels, and I think there is a light on upstairs."; var r = SubtitleSplit.Split(s, 12, 70); Assert.Greater(r.Count, 1); Assert.IsTrue(r[0].text.EndsWith("inside.")); Assert.IsTrue(r.All(x => x.text.Length <= 70)); Assert.AreEqual(12f, r.Sum(x => x.seconds), 1e-3f); Assert.AreEqual(s, string.Join(" ", r.Select(x => x.text)));
            foreach (var (t, sec) in SubtitleSplit.Split(s, 1f, 40)) Assert.GreaterOrEqual(sec, SubtitleSplit.ReadTime(t) - 1e-3f, "a fast voice does not make a fast reader"); Assert.AreEqual(3, SubtitleSplit.Words(" a  b\nc ")); Assert.AreEqual(0, SubtitleSplit.Split("  ", 1).Count); Assert.IsTrue(SubtitleSplit.Split(new string('a', 300), 20, 80).All(x => x.text.Length <= 80));
        }
        [Test] public void WhereASoundIs()
        {
            SoundDirection.Side S(float x, float y, float z) => SoundDirection.Of(Vector3.zero, Vector3.forward, new Vector3(x, y, z)); Assert.AreEqual(SoundDirection.Side.Ahead, S(0, 0, 5)); Assert.AreEqual(SoundDirection.Side.Right, S(5, 0, 0)); Assert.AreEqual(SoundDirection.Side.Left, S(-5, 0, 0)); Assert.AreEqual(SoundDirection.Side.Behind, S(.5f, 0, -5)); Assert.AreEqual(SoundDirection.Side.Above, S(1, 4, 0)); Assert.AreEqual(SoundDirection.Side.Below, S(1, -5, 0)); Assert.AreEqual(SoundDirection.Side.Here, S(.1f, 0, .1f));
            Assert.AreEqual(90, SoundDirection.Angle(Vector3.zero, Vector3.forward, Vector3.right), .01f); Assert.AreEqual(0, SoundDirection.Angle(Vector3.one, Vector3.right, Vector3.one + Vector3.right), .01f);
        }
    }

    public class ShopWindowTests
    {
        static EndingBook Book => EndingBook.Parse(File.ReadAllText(Path.Combine(Application.streamingAssetsPath, "endings.json")));
        [Test] public void TracesAddUpAndTheLatestSetsTheFigures()
        {
            var none = new MenuTraces(); Assert.AreEqual(0, none.Count); for (int i = 1; i <= MenuTraces.Figures; i++) Assert.AreEqual(1, none.Figure(i)); var t = new MenuTraces(new[] { Endings.Morning, Endings.TakeHisHand }, Endings.TakeHisHand, Book); Assert.IsTrue(t.Has(MenuTraces.DoorHandle) && t.Has(MenuTraces.Sitting)); Assert.AreEqual(0, t.Figure(7), "he has gone home"); Assert.AreEqual(2, t.Figure(3));
            t = new MenuTraces(new[] { Endings.TakeHisHand, Endings.Viral }, Endings.Viral, Book); Assert.AreEqual(1, t.Figure(3)); Assert.AreEqual(0, t.Figure(7), "and does not come back"); Assert.AreEqual(5, new MenuTraces(Book.Endings.Select(e => e.Id), null, Book).Count, "every ending leaves one"); Assert.AreEqual(0, new MenuTraces(new[] { "end.1_dinner", "end.8" }, null, Book).Count);
        }
        [Test] public void TheHeadsTurnOneByOne() { for (int n = 0; n <= MenuTraces.Figures; n++) Assert.AreEqual(n, Enumerable.Range(1, 7).Count(i => MainMenu.Turned(i, n))); Assert.IsFalse(MainMenu.Turned(8, 7)); }
        [TestCase(.8f)] [TestCase(1f)] [TestCase(1.3f)] [TestCase(2f)] public void TheBoardHoldsAllLines(float size)
        {
            foreach (var note in new[] { false, true }) for (int i = 0; i < 8; i++) { var r = MainMenu.Row(i, size, note); Assert.LessOrEqual(MainMenu.RowT * size * 1.25f, r.y + .01f, "the letters fit into their line"); Assert.LessOrEqual(r.x + r.y, MainMenu.Board.height - 25.9f); if (i > 0) Assert.GreaterOrEqual(r.x, MainMenu.Row(i - 1, size, note).x + r.y - .01f); }
        }
        [Test] public void TheBoardAndTheEighthAreOnEveryScreen() { foreach (float w in new[] { 1728f, 1920f, 2520f, 2560f }) { float l = MainMenu.Left(w); Assert.GreaterOrEqual(l + MainMenu.Board.x, MainMenu.Margin - .1f); Assert.Less(l + MainMenu.X[7] + 60, w); } }
        [Test] public void TheTapeComesOffWithTheYears() { Assert.AreEqual(0f, MenuTraces.Peel(0)); Assert.AreEqual(0f, MenuTraces.Peel(1)); float last = 0; for (int i = 2; i < 200; i++) { float p = MenuTraces.Peel(i); Assert.GreaterOrEqual(p, last); Assert.Less(p, .81f); last = p; } Assert.Greater(MenuTraces.Peel(6), .2f); }
        [Test] public void TheHandIsNeverWhereItWas() { for (int places = 2; places < 6; places++) for (int was = 0; was < places; was++) for (int roll = 0; roll < 40; roll++) { int now = MenuTraces.Elsewhere(was, places, roll); Assert.AreNotEqual(was, now); Assert.That(now, Is.InRange(0, places - 1)); } Assert.AreEqual(0, MenuTraces.Elsewhere(0, 1, 5)); }
        [Test] public void FilmedByStandsAfterTheTitle()
        {
            var all = new[] { "1 WATCHING", "A night at\nMERRYFIELD MALL", "In front of it\nDANNY" }; var b = CreditText.Blocks(all, "Morning", "Filmed by\n ", out int at); Assert.AreEqual(3, at); Assert.AreEqual("Filmed by\n ", b[3]); Assert.AreEqual("Morning", b[1]); Assert.AreEqual(5, b.Count); b = CreditText.Blocks(all, null, "Filmed by\nZOE", out at); Assert.AreEqual(2, at); Assert.AreEqual("Filmed by\nZOE", b[2]); Assert.AreEqual(3, CreditText.Blocks(all, null, null, out at).Count); Assert.AreEqual(-1, at);
        }
        [Test] public void EveryEndingHasItsNameItsCreditAndItsTrace()
        {
            var db = LineDb.Load(Path.Combine(Application.streamingAssetsPath, "lines")); var known = new[] { MenuTraces.BlackTape, MenuTraces.DoorHandle, MenuTraces.RedCircle, MenuTraces.RaisedHand, MenuTraces.Sitting }; foreach (var e in Book.Endings) { Assert.IsTrue(db.Has(e.Title), e.Title); Assert.IsTrue(db.Has(e.FilmedBy), e.FilmedBy); CollectionAssert.Contains(known, e.Menu); Assert.AreEqual(2, db.Get(e.FilmedBy).Text.Split('\n').Length, e.FilmedBy); }
        }
    }

    public class UIFlowTests
    {
        [Test] public void EveryPictureIsThere()
        {
            var ids = new System.Collections.Generic.List<string> { "menu_window", "menu_board", "menu_plan", "menu_way_0", "app_icon", "ui_crt_bezel", "ui_paper", "ui_paper_tear", "ui_phone_body", "ui_phone_smudge", "ui_reflection", "ui_scanlines", "ui_sensor_noise", "ui_gallery_shocked_left", "ui_gallery_shocked_right", "ui_gallery_pointing", "ui_gallery_soup", "ui_gallery_soup_above", "ui_gallery_lasagna" };
            for (int i = 1; i <= 8; i++) { ids.Add($"menu_lamp_{i}"); ids.Add($"menu_sit_{i}"); if (i <= 7) ids.Add($"menu_head_{i}_{i}"); if (i <= 4) ids.Add($"ui_gallery_normal_{i}"); }
            foreach (var id in ids) Assert.IsTrue(System.IO.File.Exists($"{Application.dataPath}/Art/UI/{id}.png") || System.IO.File.Exists($"{Application.dataPath}/Art/UI/{id}.jpg"), id);
        }
        /// <summary>White floor of the mall at noon: .69 of full light, the brightest hundredth of the picture of c1.04 and c1.08.</summary>
        [Test] public void EveryLineOverThePictureCanBeReadOnALightFloor()
        {
            static float Ratio(Color text, float opacity, float black) { float floor = .69f * (1f - black), t = Pal.Light(text) * opacity + floor * (1f - opacity); return (t + .05f) / (floor + .05f); }
            Assert.Greater(Ratio(Pal.C(0xf4f1ea), 1f, Shade.Dark), 4.5f, "camcorder"); Assert.Greater(Ratio(Pal.C(0xf4f1ea), .9f * .8f, Shade.Dark), 4.5f, "a task that is done, after nine seconds"); Assert.Greater(Ratio(Pal.C(0xf1ede4), .85f, Shade.Dark), 4.5f, "the real audience");
            foreach (var who in new[] { "pixelmoth", "grubb_", "tina_m", "user_4471829", "a", "bb", "ccc", "dddd", "eeeee" }) Assert.Greater(Ratio(Pal.Legible(Pal.Name(who)), 1f, Shade.Dark), 4.5f, who); foreach (var c in new[] { Color.black, Color.blue, Color.red }) Assert.Greater(Ratio(Pal.Legible(c), 1f, Shade.Dark), 4.5f, c.ToString());
            Assert.Greater(Ratio(Color.white, 1f, Pal.Under(.55f).a), 4.5f, "subtitles as delivered"); Assert.AreEqual(0f, Pal.Under(0f).a, .001f); Assert.AreEqual(1f, Shade.At(Shade.Soft), .001f); Assert.AreEqual(0f, Shade.At(0f));
        }
        [Test] public void ChatMovesAboveASubtitle()
        {
            Rect chat = new(60, 700, 430, 200), low = new(400, 940, 900, 50), high = new(400, 850, 900, 50), right = new(600, 850, 900, 50), over = new(60, 30, 430, 90); float Up(params Rect[] r) => WordRoom.Up(chat, r);
            Assert.AreEqual(0, Up()); Assert.AreEqual(0, Up(low)); Assert.AreEqual(62, Up(high)); Assert.AreEqual(0, Up(right), "beside it"); Assert.AreEqual(0, Up(over), "what is above is not in its way"); Assert.AreEqual(62, Up(low, high)); Assert.AreEqual(172, Up(high, new Rect(400, 740, 900, 60)), "above the subtitle it would stand on the prompt");
        }
        [Test] public void LargeLettersLeaveRoom([Values(1728f, 1920f, 2360f)] float picture, [Values(1f, 1.3f, 2f)] float size)
        {
            float wide = WordRoom.Column(picture, size) * size; Assert.LessOrEqual(60f + wide, picture - 60f - wide, "chat and tasks do not meet"); Assert.LessOrEqual(WordRoom.Column(picture, size), 430f); Assert.AreEqual(size > 1.9f ? 2 : size > 1f ? 4 : 6, WordRoom.Lines(6, size));
        }
        [Test] public void ACaptionIsNeverCutOffAndNeverOnOtherWords([Values(1728f, 1920f, 2520f)] float wide)
        {
            var screen = new Vector2(wide, 1080); var size = new Vector2(780, 66); var taken = new System.Collections.Generic.List<Rect> { new(wide / 2 - 620, 821, 1240, 141), new(wide - 906, 112, 846, 276), new(wide / 2 - 735, 659, 1470, 80) }; int fixedThings = taken.Count;
            foreach (var a in new float?[] { null, 0, 90, 180, -90, 45 })
            {
                var at = WordRoom.Caption(HudView.CaptionPoint(a, screen), size, screen, taken); var r = new Rect(at - size / 2, size); Assert.GreaterOrEqual(r.xMin, 0); Assert.LessOrEqual(r.xMax, wide); Assert.GreaterOrEqual(r.yMin, 0); Assert.LessOrEqual(r.yMax, 1080); foreach (var t in taken.GetRange(0, fixedThings)) Assert.IsFalse(WordRoom.Over(r, t), $"{a}: {r} on {t}");
            }
        }
        [Test] public void FourSoundsFromOnePlaceStandUnderEachOther([Values(1728f, 1920f, 2460f)] float wide)
        {
            var screen = new Vector2(wide, 1080); foreach (var a in new float?[] { null, 0, 90, 180, -90, 45 })
            {
                var taken = new System.Collections.Generic.List<Rect> { new(wide / 2 - 620, 880, 1240, 60) }; for (int i = 0; i < 4; i++) { var size = new Vector2(260 + 40 * i, 44); var at = WordRoom.Caption(HudView.CaptionPoint(a, screen, 300), size, screen, taken); var r = new Rect(at - size / 2, size); foreach (var t in taken) Assert.IsFalse(WordRoom.Over(r, t), $"{a}: {r} on {t}"); taken.Add(r); }
            }
        }
        [Test] public void WhatIsSaidStandsAboveThePhoneThatLooksOutOfHisPocket()
        {
            Rect said = new(986, 903, 488, 60), phone = new(345, 905, 1035, 175); float up = WordRoom.Up(said, new[] { phone }); Assert.AreEqual(phone.yMin - WordRoom.Gap, said.yMax - up, .6f); Assert.AreEqual(0f, WordRoom.Up(new Rect(1420, 903, 400, 60), new[] { phone }), "beside it"); Assert.IsTrue(WordRoom.Over(new Rect(110, 985, 260, 50), phone), "the date waits");
        }
        [Test] public void NoCaptionIsLostWhenPeopleTalkOverEachOther()
        {
            var f = new SubtitleFlow(); f.Say("Danny", "one", 2, 84); f.Say("Danny", "two", 2, 84); Assert.AreEqual(2, f.Rows.Count, "the first one has not been read yet"); f.Say("Danny", "two", 2, 84); Assert.AreEqual(2, f.Rows.Count, "the same words are one line");
            f.Say("Mom", "three", 1, 84); f.Say("Ricky", "four", 2, 84); f.Say("Zoe", "five", 2, 84); Assert.AreEqual(3, f.Rows.Count); Assert.AreEqual(2, f.Waiting);
            var seen = new System.Collections.Generic.Dictionary<string, float>(); for (int i = 0; i < 200; i++) { foreach (var r in f.Rows) { seen.TryGetValue(r.Text, out var t); seen[r.Text] = t + .05f; } f.Tick(.05f); }
            foreach (var w in new[] { "one", "two", "three", "four", "five" }) Assert.GreaterOrEqual(seen[w], SubtitleSplit.ReadTime(w) - .1f, w); Assert.AreEqual(0, f.Rows.Count); Assert.AreEqual(0, f.Waiting);
        }
        [Test] public void ALineCutOffCanStillBeRead()
        {
            var f = new SubtitleFlow(); f.Say("Danny", "No no no no no", 3, 84); f.Tick(.3f); f.Release(); Assert.AreEqual(1, f.Rows.Count); f.Tick(1.9f); Assert.AreEqual(0, f.Rows.Count); f.Say("Danny", "one", 9, 84); f.Tick(3); f.Release(); Assert.AreEqual(0, f.Rows.Count); f.Say("Mom", "two", 2, 84); f.Clear(); Assert.AreEqual(0, f.Rows.Count);
        }
        [Test] public void TwoLinesAtOnceAreReadOneAfterTheOther()
        {
            const string one = "There is a light on upstairs.", two = "Then somebody is still in here."; var f = new SubtitleFlow(); f.Say("Danny", one, 1, 84); f.Say("Zoe", two, 1, 84); float need = SubtitleSplit.ReadTime(one) + SubtitleSplit.ReadTime(two), t = 0; Assert.AreEqual(need, f.Behind, .01f);
            while (f.Rows.Count > 0 && t < 20f) { f.Tick(.05f); t += .05f; } Assert.AreEqual(need, t, .2f); Assert.AreEqual(0f, f.Behind);
        }
        [Test] public void ALineThatWaitedIsNotLostWhenTheVoiceIsCutOff()
        {
            var f = new SubtitleFlow(); foreach (var w in new[] { "one", "two", "three", "four" }) f.Say(w, w, 1, 84); Assert.AreEqual(1, f.Waiting); f.Release(); bool four = false; for (int i = 0; i < 200; i++) { foreach (var r in f.Rows) four |= r.Text == "four"; f.Tick(.05f); } Assert.IsTrue(four); Assert.AreEqual(0, f.Rows.Count);
        }
        [Test] public void ASlowReaderGetsHisTime()
        {
            const string s = "There is a light on upstairs."; float normal = SubtitleSplit.ReadTime(s); try { Reader.Time = 2f; Assert.AreEqual(2f * normal, SubtitleSplit.ReadTime(s), .001f); var f = new SubtitleFlow(); f.Say("Danny", s, 1, 84); for (float t = 0; t < 2f * normal - .1f; t += .05f) f.Tick(.05f); Assert.AreEqual(1, f.Rows.Count); } finally { Reader.Time = 1f; }
        }
        [Test] public void TheScrapeThatGoesOnIsNotPushedOut()
        {
            var c = new CaptionFlow(); c.Add("scrape", "[porcelain scrape]", null, 2); for (int i = 0; i < 3; i++) c.Add("a" + i, "[x]", null, 2); c.Tick(1); c.Add("scrape", "[porcelain scrape]", null, 2); c.Add("b", "[x]", null, 2); Assert.IsTrue(c.Rows.Any(r => r.Id == "scrape" && r.Count == 2));
            var d = new CaptionFlow(); const string slow = "[slippers: three steps away, three steps back]"; d.Add("s", slow, null, 1); d.Tick(Line.Reading(slow) - .1f); Assert.AreEqual(1, d.Rows.Count);
        }
        [Test] public void CaptionsCount() { var c = new CaptionFlow(); for (int i = 0; i < 3; i++) c.Add("scrape", "[scrape]", Vector3.one, 2); Assert.AreEqual(1, c.Rows.Count); Assert.AreEqual(3, c.Rows[0].Count); for (int i = 0; i < 9; i++) c.Add("x" + i, "[x" + i + "]", null, 2); Assert.AreEqual(CaptionFlow.MaxRows, c.Rows.Count); c.Tick(3); Assert.AreEqual(0, c.Rows.Count); c.Add("cap_hum_three", "[hum]", null, 2); c.Add("c2_04_cap_02", "[hum]", Vector3.one, 2); Assert.AreEqual(1, c.Rows.Count, "the same words never stand there twice"); }
        [Test] public void TheCrowdNeverPushesOutAQuietLine()
        {
            var w = new ChatWindow(); w.Add("user_4471829", "sweetie . . . are you eating", null, true); for (int i = 0; i < 20; i++) { w.Add("u" + i, "LOOK", null, false); w.Tick(.05f); Assert.LessOrEqual(w.Rows.Count, w.MaxRows); }
            Assert.AreEqual("user_4471829", w.Rows[0].User); w.Tick(4); for (int i = 0; i < 6; i++) w.Add("v", "x", null, false); Assert.AreNotEqual("user_4471829", w.Rows[0].User, "it has been readable by now"); Assert.AreEqual(27, w.History.Count);
        }
        [Test] public void MenuNumber()
        {
            var m = new MenuNumber(); m.Tick(.1f, true, false, false); Assert.AreEqual(1, m.Value); m.Tick(.1f, false, false, false); Assert.AreEqual(0, m.Value); m.Tick(.1f, true, true, false); Assert.AreEqual(0, m.Value); m.Tick(.1f, true, false, true); Assert.AreEqual(2, m.Value); m.Tick(.1f, true, true, true); Assert.AreEqual(2, m.Value, "somebody is here again");
            m.StartViral(); int last = int.MaxValue; float t = 0; while (m.Draining && t < 200) { m.Tick(.1f, true, false, false); Assert.LessOrEqual(m.Value, last); last = m.Value; t += .1f; } Assert.AreEqual(1, m.Value); Assert.That(t, Is.InRange(20f, 90f), "they leave slowly, but they all leave");
        }
        [Test] public void CreditsGiveWayAndComeBack() { var n = new ScreenNudge(); for (int i = 0; i < 60; i++) n.Tick(new Vector2(30, 0), 1 / 60f); Assert.Greater(n.Offset.x, 20); Assert.LessOrEqual(n.Offset.magnitude, ScreenNudge.MaxOffset + .01f); Assert.IsTrue(n.Noticed); for (int i = 0; i < 400; i++) n.Tick(default, 1 / 60f); Assert.Less(n.Offset.magnitude, 1); var one = new ScreenNudge(); one.Tick(new Vector2(500, 0), .016f); Assert.IsFalse(one.Noticed, "a bumped desk is not noticing"); for (int i = 0; i < 100; i++) one.Tick(new Vector2(60, 60), 1); Assert.IsFalse(float.IsNaN(one.Offset.x)); }
        [Test] public void Splits() { var b = new SplitBook(new Dictionary<string, double> { ["a"] = 10 }); Assert.IsTrue(b.Add("a", 9)); Assert.IsFalse(b.Add("a", 9)); Assert.IsTrue(b.Add("b", 20)); Assert.IsTrue(b.Rows[0].Gold); Assert.AreEqual(-1, b.Rows[0].Delta.Value, 1e-6); Assert.IsNull(b.Rows[1].Delta); Assert.AreEqual(0, SplitBook.From(null).Rows.Count); }
        [Test] public void ThePhoneClockNeverRunsBack()
        {
            PhoneClock.Use(null); Assert.AreEqual("4:10", PhoneClock.Text(PhoneClock.Minute("c0.02_refresh", 0))); Assert.AreEqual("2:52", PhoneClock.Text(PhoneClock.Minute("c4.08_credits", 900))); int last = 0;
            foreach (var c in Beats.Checkpoints.Where(x => x[0] == 'c' && char.IsDigit(x[1]))) { int m = PhoneClock.Minute(c, 0); Assert.GreaterOrEqual(m, last, c); last = PhoneClock.Minute(c, 6000); Assert.GreaterOrEqual(last, m); }
        }
        [Test] public void TheClockFollowsTheOrderOfPlayAndThePlan()
        {
            PhoneClock.Use(null); int m = PhoneClock.Minute("c2.21_get_your_bag", 0); Assert.Less(PhoneClock.Minute("c2.01_first_person", 6000), m); Assert.Greater(PhoneClock.Minute("c2.02_exit_wont_open", 0), m); int now = PhoneClock.Minute("c2.05_x", 120); Assert.AreEqual(now, PhoneClock.Minute("c2.95_occupied", 600), "a scene without a time keeps it"); Assert.AreEqual(PhoneClock.Minute("c1.03_x", 60), PhoneClock.Minute("c1.05_x", 60)); Assert.Greater(PhoneClock.Minute("c5.21_last_round", 0), PhoneClock.Minute("c4.10_unique_viewers", 6000));
            PhoneClock.Use(new[] { ("c1.03-06", "19:05"), ("c2.05", "00:09"), ("c0.01", "14 Jun 1996"), ("c5.07", "dawn"), ("e6", "05:20") }); Assert.AreEqual("7:05", PhoneClock.Text(PhoneClock.Minute("c1.03_x", 0))); Assert.AreEqual("12:09", PhoneClock.Text(PhoneClock.Minute("c2.05_x", 0))); Assert.AreEqual("5:04", PhoneClock.Text(PhoneClock.Minute("c5.07_the_door", 0))); Assert.AreEqual(97, PhoneClock.CameraBattery(PhoneClock.Minute("c1.01_x", 0))); PhoneClock.Use(null);
        }
        [Test] public void APaperOfAChapterIsNoNumberedNote() { foreach (var id in new[] { "c1_07_note_02", "c4_01_note_02", "c4_05_note_09" }) Assert.AreEqual(0, NoteIds.Parse(id), id); }
        [Test] public void HerDraftComesAndIsTakenBack()
        {
            const int all = 40; int most = 0; Assert.AreEqual(0, UIService.Letters(0f, all)); Assert.AreEqual(all, UIService.Letters(.5f, all)); Assert.AreEqual(0, UIService.Letters(1f, all)); for (int i = 0, was = 0; i <= 100; i++) { int n = UIService.Letters(i / 100f, all); Assert.That(n, Is.InRange(0, all)); if (i <= 50) Assert.GreaterOrEqual(n, was); else Assert.LessOrEqual(n, was); was = n; most = Mathf.Max(most, n); } Assert.AreEqual(all, most);
        }
        [Test] public void NoteNames() { Assert.AreEqual(4, NoteIds.Parse("note_04_stock_count")); Assert.AreEqual(4, NoteIds.Parse("4")); Assert.AreEqual(11, NoteIds.Parse("security_code")); Assert.AreEqual(0, NoteIds.Parse("note_99")); Assert.AreEqual(0, NoteIds.Parse(null)); }
        [Test] public void Arrows()
        {
            var r = new List<Rect> { new(0, 0, 100, 40), new(120, 0, 100, 40), new(0, 60, 100, 40), new(120, 60, 100, 40) }; Assert.AreEqual(1, NavMap.Next(r, 0, Vector2Int.right)); Assert.AreEqual(2, NavMap.Next(r, 0, Vector2Int.up)); Assert.AreEqual(0, NavMap.Next(r, 1, Vector2Int.right)); Assert.AreEqual(1, NavMap.Next(r, 1, Vector2Int.right, false)); Assert.AreEqual(0, NavMap.Next(r, 2, Vector2Int.up)); Assert.AreEqual(-1, NavMap.Next(new List<Rect>(), 0, Vector2Int.up)); Assert.AreEqual(0, NavMap.Next(r, 9, Vector2Int.up));
        }
        [Test] public void Phone()
        {
            var p = new PhoneModel(); Assert.IsTrue(p.AddVoicemail("mom_vm1", 455)); Assert.IsFalse(p.AddVoicemail("mom_vm1", 455)); Assert.AreEqual(1, p.NewVoicemails); p.Heard("mom_vm1"); Assert.AreEqual(0, p.NewVoicemails); Assert.IsTrue(p.AddNote("note_01")); Assert.IsFalse(p.AddNote("note_01")); Assert.IsTrue(p.Unlock("Normal")); Assert.IsTrue(p.Unlocked("normal"));
            p.AddMessage("Mom", "x", "hi", 460); var q = PhoneModel.FromJson(p.ToJson()); Assert.AreEqual(1, q.Voicemails.Count); Assert.IsTrue(q.Voicemails[0].Heard); Assert.IsTrue(q.Unlocked("normal")); Assert.AreEqual(1, q.Messages.Count); Assert.AreEqual(0, PhoneModel.FromJson("{broken").Notes.Count);
            var c = new CodeLock(PhoneModel.Code); foreach (int d in new[] { 1, 2, 3 }) Assert.AreEqual(0, c.Press(d)); Assert.AreEqual(-1, c.Press(4)); c.Press(9); c.Back(); foreach (int d in new[] { 0, 6, 1 }) c.Press(d); Assert.AreEqual(1, c.Press(4)); Assert.IsTrue(c.Open);
        }
        [Test] public void TheCommentLandsAfterThreeRefreshesAndOnlyWhenAllowed()
        {
            bool may = false; var said = new List<string>(); var f = new ChannelFlow(said.Add, () => may); void Load() { Assert.IsTrue(f.Refresh()); Assert.IsFalse(f.Refresh()); for (int i = 0; i < 20 && f.Busy; i++) f.Tick(.1f); } Load(); Load(); Load(); Assert.IsFalse(f.Landed); f.Open(); Assert.IsFalse(f.Opened); may = true; f.Tick(.1f); Assert.IsTrue(f.Landed); f.Open(); f.Open(); f.Subs(); f.Subs();
            CollectionAssert.AreEqual(new[] { "refresh:1", "refresh:2", "refresh:3", "comment", "comment_open", "subs" }, said);
            var idle = new ChannelFlow(said.Add, null); for (int i = 0; i < 1200; i++) idle.Tick(.1f); Assert.IsTrue(idle.Landed, "a player who only waits gets there as well"); CollectionAssert.Contains(said, "idle_refresh");
        }
        [Test] public void TheChannelRemembersWhatHeHasRefreshed() { var said = new List<string>(); bool may = false; var f = new ChannelFlow(said.Add, () => may, 3); f.Tick(.1f); Assert.IsFalse(f.Landed); may = true; f.Tick(.1f); Assert.IsTrue(f.Landed); CollectionAssert.AreEqual(new[] { "comment" }, said); }
        [Test] public void TheOtherPinComesNearer() { Assert.IsNull(OneWatching.UI.MainMenu.Other(0)); var here = new Vector2(-20, -7); float was = float.MaxValue; for (int v = 1; v < 9; v++) { float d = Vector2.Distance(here, OneWatching.UI.MainMenu.Other(v).Value); Assert.Less(d, was); was = d; } Assert.AreEqual(OneWatching.UI.MainMenu.Other(8), OneWatching.UI.MainMenu.Other(500)); }
        [Test] public void EvidenceStopsOnceAtTheRuler() { var e = new EvidenceFlow(60, .4f); for (int i = 0; i < 300; i++) e.Tick(.1f); Assert.IsTrue(e.Ruler); Assert.IsFalse(e.Playing); Assert.AreEqual(.4f, e.Share, .01f); for (int i = 0; i < 80; i++) e.Tick(.1f); Assert.IsTrue(e.Playing); for (int i = 0; i < 600; i++) e.Tick(.1f); Assert.IsTrue(e.Done); var n = new EvidenceFlow(5, -1); for (int i = 0; i < 60; i++) n.Tick(.1f); Assert.IsTrue(n.Done); Assert.IsFalse(n.Ruler); }
        [Test] public void MarkerStaysOnScreen() { var g = new System.Random(3); for (int i = 0; i < 5000; i++) { var p = Project.Marker(new Vector3((float)g.NextDouble() * 6 - 3, (float)g.NextDouble() * 6 - 3, (float)g.NextDouble() * 20 - 10), new Vector2(1920, 1080), 90, out _); Assert.That(p.x, Is.InRange(80f, 1840f)); Assert.That(p.y, Is.InRange(80f, 1000f)); } Project.Marker(new Vector3(.5f, .5f, -1), new Vector2(1920, 1080), 90, out var edge); Assert.IsTrue(edge); }
    }

    public class UIDeathTests
    {
        static readonly string[] Causes = { "peeky", "mannequin", "vacuum", "pose", "breath", "toys", "" }, Rooms = { "atrium", "bellamys", "toy_store", "arcade", "cinema", "svc_corridor", "generator", "play_place", "loading_dock" };
        static bool Hits(ThumbLayout L, Rect r) { var c = L.Circle; float x = Mathf.Clamp(c.x, r.xMin, r.xMax) - c.x, y = Mathf.Clamp(c.y, r.yMin, r.yMax) - c.y; return x * x + y * y < L.CircleRadius * L.CircleRadius * .8f; }
        [Test] public void TitlesFitTheDeath()
        {
            var vac = new DeathTitles.Case { Cause = "vacuum", Room = "atrium", Battery = 1, Chapter = 2, Total = 1 }; int n = 0; for (int s = 0; s < 200; s++) if (DeathTitles.Pick(vac, null, s) == 19) n++; Assert.Greater(n, 150);
            foreach (var c in Causes) foreach (var r in Rooms) for (int s = 0; s < 20; s++) { var k = new DeathTitles.Case { Cause = c, Room = r, Battery = 1, Chapter = 3, Total = 2, Looked = .5f }; int t = DeathTitles.Pick(k, null, s); Assert.Greater(DeathTitles.Weight(t, k), 0); Assert.AreNotEqual(13, t); }
        }
        [Test] public void TitlesDoNotRepeatUntilTheyMust() { var used = new HashSet<int>(); var c = new DeathTitles.Case { Cause = "peeky", Room = "atrium", Battery = 1, Chapter = 4, Total = 5, Looked = 4 }; int all = 0; for (int i = 1; i <= DeathTitles.Count; i++) if (DeathTitles.Weight(i, c) > 0) all++; for (int i = 0; i < all; i++) Assert.IsTrue(used.Add(DeathTitles.Pick(c, used, i))); Assert.That(DeathTitles.Pick(c, used, 1), Is.InRange(1, 24)); }
        [Test] public void EveryLayoutObeysTheRules()
        {
            var titles = LineDb.Load(Path.Combine(Application.dataPath, "StreamingAssets/lines")).Pool("death_title_"); Assert.AreEqual(24, titles.Count); int covered = 0, total = 0; var g = new System.Random(5); var kinds = new HashSet<int>();
            foreach (var t in titles) for (int s = 0; s < 60; s++)
            {
                var L = ThumbLayout.Make(t.Text, new Vector2((float)g.NextDouble(), (float)g.NextDouble()), s); total++; kinds.Add(L.Template); Assert.AreEqual(t.Text.ToUpperInvariant(), string.Join(" ", L.Lines.Select(x => x.Text)));
                foreach (var l in L.Lines) { Assert.GreaterOrEqual(l.Box.xMin, 20, t.Text); Assert.LessOrEqual(l.Box.xMax, 1262, t.Text); Assert.GreaterOrEqual(l.Box.yMin, 10, t.Text); Assert.LessOrEqual(l.Box.yMax, 712, t.Text); }
                Assert.GreaterOrEqual(L.FontSize, 60, t.Text); Assert.LessOrEqual(L.PhotoOffset.x, 0); Assert.GreaterOrEqual(L.PhotoOffset.x + 1280 * L.Zoom, 1279.9f); Assert.LessOrEqual(L.PhotoOffset.y, 0); Assert.GreaterOrEqual(L.PhotoOffset.y + 720 * L.Zoom, 719.9f);
                Assert.That(L.ArrowTip.x, Is.InRange(0f, 1280f)); Assert.That(L.ArrowTail.y, Is.InRange(0f, 720f)); if (Hits(L, L.TitleRect)) covered++;
            }
            Assert.AreEqual(5, kinds.Count); Assert.Less(covered, total / 100 + 1, "the title may not cover the circle"); Assert.AreEqual(ThumbLayout.Make("POV: You Looked", Vector2.one / 2, 7).Circle, ThumbLayout.Make("POV: You Looked", Vector2.one / 2, 7).Circle);
        }
        [Test] public void DarkFramesBecomeLoud() { var p = new Color32[64 * 36]; for (int i = 0; i < p.Length; i++) p[i] = new Color32((byte)(i % 40), (byte)(i % 30), (byte)(i % 20), 255); float before = (float)p.Average(c => c.r + c.g + c.b); CheapFilter.Apply(p, 64, 36); Assert.Greater((float)p.Average(c => c.r + c.g + c.b), before * 2); var black = new Color32[64 * 36]; CheapFilter.Apply(black, 64, 36); Assert.AreEqual(0, black[0].r); }
    }

    /// <summary>The pictures of his clips are 16:9 in every window, cut from the middle, never squeezed, and without the bars.</summary>
    public class ClipPictureTests
    {
        [TestCase(1920, 1080)] [TestCase(3440, 1440)] [TestCase(1920, 1200)] [TestCase(1280, 1024)] [TestCase(1080, 1920)] public void IsTheMiddle(int w, int h)
        {
            var see = ScreenShape.View(w, h); var r = UIService.ClipPart(see, w, h); Assert.AreEqual(16f / 9f, r.width * w / (r.height * h), .003f); Assert.GreaterOrEqual(r.xMin, see.xMin - .0001f); Assert.LessOrEqual(r.xMax, see.xMax + .0001f); Assert.GreaterOrEqual(r.yMin, see.yMin - .0001f); Assert.LessOrEqual(r.yMax, see.yMax + .0001f);
            Assert.AreEqual(see.center.x, r.center.x, .0001f); Assert.AreEqual(see.center.y, r.center.y, .0001f); Assert.IsTrue(Mathf.Abs(r.width - see.width) < .001f || Mathf.Abs(r.height - see.height) < .001f, "smaller than it has to be");
        }
    }

    public class UISettingTests
    {
        static string Dir => Path.Combine(Application.dataPath, "StreamingAssets/lines");
        [Test] public void EverySettingHasAPlaceAndAName()
        {
            var db = LineDb.Load(Dir); var seen = new HashSet<string>(); foreach (var g in SettingText.Groups) foreach (var d in SettingText.Rows(g)) { Assert.IsTrue(seen.Add(d.Key)); Assert.IsTrue(db.Has("ui_set_" + d.Key), d.Key); if (SettingText.Of(d) == SettingText.Kind.Named) for (float v = d.Min; v <= d.Max; v++) Assert.IsTrue(db.Has($"ui_opt_{d.Key}_{(v < 0 ? "custom" : ((int)v).ToString())}"), d.Key + v); }
            foreach (var d in Cfg.All) if (d.Key.StartsWith("toggle_", StringComparison.Ordinal)) Assert.IsTrue(db.Has("ui_" + d.Key), d.Key); foreach (GameAction a in Enum.GetValues(typeof(GameAction))) Assert.IsTrue(db.Has("ui_act_" + a.ToString().ToLowerInvariant()), a.ToString());
        }
        /// <summary>A line in the settings that nobody reads is a promise with nothing behind it.</summary>
        [Test] public void EverySettingIsReadBySomebody()
        {
            string dir = Path.Combine(Application.dataPath, "OneWatching"); if (!Directory.Exists(dir)) Assert.Ignore("the sources are not here"); var code = string.Join("\n", Directory.GetFiles(dir, "*.cs", SearchOption.AllDirectories).Where(f => !f.Replace('\\', '/').Contains("/Tests/") && !f.EndsWith("Cfg.cs") && !f.EndsWith("SettingText.cs")).Select(File.ReadAllText));
            foreach (var f in typeof(Cfg).GetFields(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static).Where(f => f.IsLiteral && f.FieldType == typeof(string))) { string key = (string)f.GetRawConstantValue(); if (key.StartsWith("vol_", StringComparison.Ordinal)) continue; /* read by their names, all in one place */ Assert.IsTrue(Regex.IsMatch(code, @"Cfg\." + f.Name + @"\b") || code.Contains("\"" + key + "\""), key + " is shown and nobody reads it"); }
        }
        /// <summary>The engine takes no limit below thirty pictures a second, so none is offered: off, 30, 40, and back the same way.</summary>
        [Test] public void NoLimitThatDoesNothing() { var d = Cfg.All.First(x => x.Key == Cfg.FpsCap); var seen = new List<float> { 0f }; for (int i = 0; i < 3; i++) seen.Add(SettingText.Step(d, seen[^1], 1)); Assert.AreEqual(0f, seen[0]); Assert.AreEqual(30f, seen[1]); Assert.Greater(seen[2], 30f); float v = seen[2]; v = SettingText.Step(d, v, -1); Assert.AreEqual(30f, v); Assert.AreEqual(0f, SettingText.Step(d, v, -1)); }
        /// <summary>Whoever holds a gamepad is not told to press Enter.</summary>
        [Test] public void TheFootOfAMenuKnowsTheGamepad() { var db = LineDb.Load(Dir); foreach (var k in new[] { "move", "ok", "back" }) { Assert.IsTrue(db.Has("ui_foot_" + k)); string pad = db.Get("ui_foot_pad_" + k).Text; StringAssert.DoesNotContain("Enter", pad); StringAssert.DoesNotContain("Esc", pad); StringAssert.DoesNotContain("Arrow", pad); } Assert.IsTrue(db.Has("ui_diff_again"), "nobody is told that the second night is another one"); }
        [Test] public void EveryValueCanBeReached() { foreach (var d in Cfg.All) { if (d.Key is Cfg.ResWidth or Cfg.ResHeight) continue; float v = d.Min; int n = 0; while (v < d.Max && n++ < 2000) { float w = SettingText.Step(d, v, 1); Assert.Greater(w, v, d.Key); v = w; } Assert.AreEqual(d.Max, v, 1e-3f, d.Key); Assert.AreEqual(d.Min, SettingText.Cycle(d, d.Max, 1), 1e-3f, d.Key); Assert.IsNotEmpty(SettingText.Value(d, d.Value, null)); } }
        [Test] public void Sizes() { var s = new[] { new Vector2Int(1280, 720), new Vector2Int(1920, 1080) }; Assert.AreEqual(s[0], SettingText.NextSize(s, Vector2Int.zero, 1)); Assert.AreEqual(s[1], SettingText.NextSize(s, Vector2Int.zero, -1)); Assert.AreEqual(Vector2Int.zero, SettingText.NextSize(s, s[1], 1)); Assert.AreEqual(Vector2Int.zero, SettingText.NextSize(s, s[0], -1)); Assert.AreEqual(s[0], SettingText.NextSize(s, s[1], -1)); }
        [Test] public void Typing() { Assert.AreEqual("AB", TextEntry.Type("A", 'b', TextEntry.CodeKeys, 6, true)); Assert.AreEqual("A", TextEntry.Type("A", 'O', TextEntry.CodeKeys, 6, true)); Assert.AreEqual("", TextEntry.Type("A", '\b', TextEntry.CodeKeys, 6, true)); Assert.AreEqual("ABCDEF", TextEntry.Type("ABCDEF", 'G', TextEntry.CodeKeys, 6, true)); }
        /// <summary>Every fixed line id in the interface code exists, so no player ever reads an id.</summary>
        [Test] public void EveryLineOfTheInterfaceExists()
        {
            var db = LineDb.Load(Dir); var src = string.Join("\n", Directory.GetFiles(Path.Combine(Application.dataPath, "OneWatching/UI"), "*.cs", SearchOption.AllDirectories).Select(File.ReadAllText)); int n = 0;
            foreach (Match m in Regex.Matches(src, "T\\.S\\(\"([a-z0-9_]+)\"[,)]")) { n++; Assert.IsTrue(db.Has(m.Groups[1].Value), m.Groups[1].Value); } Assert.Greater(n, 80); for (int i = 1; i <= NoteIds.Count; i++) if (i < 11) Assert.IsTrue(db.Has($"note_{i:00}") && db.Has($"note_{i:00}_title"), "note " + i);
        }
        [Test] public void TheSheetLoadsNothingThatIsMissing() { string dir = Path.Combine(Application.dataPath, "Art/UI"); var css = File.ReadAllText(Path.Combine(dir, "ow_ui.uss")); foreach (Match m in Regex.Matches(css, "url\\(\"([^\"]+)\"\\)")) Assert.IsTrue(File.Exists(Path.Combine(dir, m.Groups[1].Value)), m.Groups[1].Value); }
        [Test] public void EveryButtonOnTheGlassHasAWord() { var db = LineDb.Load(Dir); foreach (GameAction a in Enum.GetValues(typeof(GameAction))) { string id = "touch_" + a.ToString().ToLowerInvariant(); Assert.IsTrue(db.Has(id), id); Assert.LessOrEqual(db.Get(id).Text.Length, 13, id); } for (int i = 0; i < 4; i++) Assert.IsTrue(db.Has("touch_sign_" + i)); }
        [Test] public void WhatTheSceneWaitsForIsAButton() { Assert.AreEqual(TouchOffers.Bit(GameAction.HoldBreath), UIService.Asks("press", "HoldBreath")); Assert.AreEqual(TouchOffers.Bit(GameAction.Pose), UIService.Asks("pose", null)); Assert.AreEqual(TouchOffers.Bit(GameAction.Interact), UIService.Asks("hold", null)); Assert.AreEqual(0, UIService.Asks("press", "Move")); Assert.AreEqual(0, UIService.Asks("go", "x")); Assert.AreEqual(0, UIService.Asks("press", "")); }
        [Test] public void CaptionsKeepClearOfTheHands() { var screen = new Vector2(2400, 1080); for (int a = -180; a < 180; a += 15) { var p = HudView.CaptionPoint(a, screen, 500); Assert.That(p.x, Is.InRange(500f, 1900f), "" + a); } Assert.AreEqual(HudView.CaptionPoint(90, screen), HudView.CaptionPoint(90, screen, 0)); }
    }
}
