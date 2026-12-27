using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using NUnit.Framework;
using OneWatching.Modes;
using OneWatching.UI;
using UnityEngine;
namespace OneWatching.Tests
{
    public class SpeedRulesTests
    {
        static SpeedrunClock Go(string best = null, string gold = null, bool counts = true, bool armed = false) { var c = new SpeedrunClock(); c.Start("out", counts, best, gold, armed); return c; }

        [Test] public void BothClocksBeginWithTheFirstStep()
        {
            var c = Go(armed: true); c.Tick(4, false, 4, false); c.Tick(3, true, 3); Assert.AreEqual(0, c.Real); Assert.IsTrue(c.Armed); c.Tick(1, false, 1, true); Assert.IsFalse(c.Armed); Assert.AreEqual(0, c.Time, "the frame in which he can move is the start, not the first second");
            c.Tick(2, false, 2); c.Tick(30, true, 30); Assert.AreEqual(2, c.Time, .001f); Assert.AreEqual(32, c.Real, .001f); c.Tick(8, false, 2); Assert.AreEqual(10, c.Time, .001f, "what was run forward counts as long as it lasted");
        }
        [Test] public void ARunOfThreeHoursIsExact() { var c = Go(); for (int i = 0; i < 3 * 3600 * 60; i++) c.Tick(1f / 60f, false, 1f / 60f); Assert.AreEqual(10800, c.Time, .02f); }
        [Test] public void ARefundIsNotOnTheWall() { var c = Go(); c.Tick(50, false, 50); c.Refund(10); Assert.AreEqual(40, c.Time, .001f); Assert.AreEqual(50, c.Real, .001f); }
        [Test] public void ThePiecesMakeTheWhole()
        {
            var c = Go(); c.Enter(1, out _); float[] part = { 300, 600, 480, 800, 420 }; for (int i = 0; i < 5; i++) { c.Tick(part[i], false); Assert.IsTrue(c.Enter(i == 4 ? 99 : i + 2, out var d)); Assert.AreEqual(part[i], d.Seconds, .01f); } Assert.IsTrue(c.Finish(out var last)); Assert.AreEqual(part.Sum(), c.Chapters.Sum(x => x.Seconds), .01f); Assert.AreEqual(last.Time, SpeedrunClock.EndOf(c.BestTimes()), .001f);
            var n = Go(c.BestTimes(), c.GoldTimes(null)); n.Enter(1, out _); n.Tick(290, false); n.Enter(2, out var one); Assert.IsTrue(one.HasDelta && one.Gold); Assert.AreEqual(-10, one.Delta, .01f); n.Tick(700, false); n.Enter(3, out var two); Assert.IsFalse(two.Gold); Assert.AreEqual(90, two.Delta, .01f, "against the whole way so far, not against the chapter");
        }
        [Test] public void AGoldOfALostRunIsKept() { var c = Go(); c.Split("c1.02", out _); c.Tick(20, false); c.Split("c1.03", out _); string g = c.GoldTimes("c1.03=25;c1.07=9"); StringAssert.Contains("c1.03=20", g); StringAssert.Contains("c1.07=9", g); }

        // ---- goals and tables
        [TestCase("red_light")] [TestCase("morning")] [TestCase("viral")] public void ThroughTheDoorsStandsInTwo(string own) { string e = EndingOf(own); CollectionAssert.AreEqual(new[] { "out", own }, SpeedRules.Tables(e, false)); CollectionAssert.AreEqual(new[] { "out", own, "everything" }, SpeedRules.Tables(e, true)); }
        [TestCase("number_eight")] [TestCase("his_hand")] public void WhoStaysIsNotOut(string own) => CollectionAssert.AreEqual(new[] { own }, SpeedRules.Tables(EndingOf(own), false));
        static string EndingOf(string table) => EndingBook.Current.Endings.Select(x => x.Id).First(x => SpeedRules.Of(x) == table);
        [Test] public void NoEndingNoTable() { Assert.IsEmpty(SpeedRules.Tables(null, true)); Assert.IsEmpty(SpeedRules.Tables("nonsense", true)); }
        [Test] public void EveryGoalHasATable() { CollectionAssert.IsSubsetOf(SpeedPlan.Goals, SpeedPlan.Tables); Assert.AreEqual(7, SpeedPlan.Tables.Length); Assert.AreEqual("out", SpeedRules.Goal(new SpeedPlan { Goal = "../save" })); Assert.AreEqual("chapter3", SpeedRules.Goal(new SpeedPlan { Goal = "his_hand", Chapter = 3 })); }
        [Test] public void EverythingIsAllOfIt() { Assert.IsTrue(SpeedRules.All7(7, 10, true, true)); Assert.IsFalse(SpeedRules.All7(6, 10, true, true)); Assert.IsFalse(SpeedRules.All7(7, 9, true, true)); Assert.IsFalse(SpeedRules.All7(7, 10, true, false)); }
        [Test] public void NoTwoTablesShareAKey() { var all = new HashSet<string>(); foreach (var g in SpeedPlan.Tables.Concat(new[] { "chapter1", "chapter2", "chapter3", "chapter4", "chapter5" })) foreach (Difficulty d in Enum.GetValues(typeof(Difficulty))) foreach (bool any in new[] { false, true }) foreach (var what in new[] { "best", "gold", "time", "seed", "build" }) { string k = SpeedRules.Key(g, d, any, what); StringAssert.StartsWith("sr2_", k); Assert.IsTrue(all.Add(k), k); } }
        [Test] public void WhatIsPractice()
        {
            var p = new SpeedPlan { Goal = "out" }; Assert.IsNull(SpeedRules.Practice(p, true, false, false)); Assert.IsNull(SpeedRules.Practice(new SpeedPlan { Any = true }, true, false, false)); Assert.IsNull(SpeedRules.Practice(new SpeedPlan { Chapter = 3 }, true, false, false), "a chapter has its own best");
            Assert.AreEqual("seed", SpeedRules.Practice(new SpeedPlan { Seed = 12 }, true, false, false)); Assert.AreEqual("start", SpeedRules.Practice(p, false, false, false)); Assert.AreEqual("bot", SpeedRules.Practice(p, true, true, false)); Assert.AreEqual("build", SpeedRules.Practice(p, true, false, true));
        }
        [Test] public void TheRunBeginsWhereHeCanMove() { Assert.AreEqual("c1.01", Beats.Short(Beats.SpeedStart)); Assert.IsFalse(SpeedrunClock.Cuts(Beats.SpeedStart)); for (int c = 1; c <= 5; c++) { Assert.AreEqual(c, Beats.Chapter(Beats.ChapterStart(c))); Assert.IsFalse(SpeedrunClock.Cuts(Beats.ChapterStart(c))); } }
        // the plan as it stands today, metres on foot and seconds on stairs, in lifts and on ladders (tools/world/walk_night.py, the way of every beat): a rank must leave room for the work
        [TestCase(1, 182)] [TestCase(2, 220)] [TestCase(3, 118)] [TestCase(4, 255)] [TestCase(5, 108)] public void ARankIsPossibleOnTheseWays(int chapter, int walking) { float s = SpeedrunClock.Par(chapter); Assert.Greater(s, walking * 1.6f); Assert.Less(s, SpeedrunClock.Par(chapter, 'A')); Assert.Less(SpeedrunClock.Par(chapter, 'A'), SpeedrunClock.Par(chapter, 'B')); Assert.AreEqual('S', SpeedrunClock.Rank(chapter, s)); Assert.AreEqual('C', SpeedrunClock.Rank(chapter, SpeedrunClock.Par(chapter, 'B') + 1)); }

        // ---- the night
        [Test] public void TheNightAnyNightAndATypedOne()
        {
            Assert.AreEqual(OneWatching.Rng.TheNight, SpeedRules.Seed(new SpeedPlan(), 1)); Assert.AreEqual(OneWatching.Rng.TheNight, SpeedRules.Seed(new SpeedPlan(), 999)); Assert.AreEqual(77, SpeedRules.Seed(new SpeedPlan { Any = true, Seed = 77 }, 5)); var any = new HashSet<int>(); for (long t = 0; t < 1000; t++) { int s = SpeedRules.Seed(new SpeedPlan { Any = true }, t * 10000000); Assert.That(s, Is.InRange(1, 999999)); any.Add(s); } Assert.Greater(any.Count, 990);
        }
        [Test] public void OneSeedTwiceIsTheSameNight()
        {
            static List<uint> Draws(int seed) { var l = new List<uint>(); foreach (var beat in new[] { "c1.03_giant_burger", "c2.04_good_luck", "c3.09_nell", "c5.02_the_loop" }) foreach (var topic in new[] { "peeky", "wait", "figure_3", "repair" }) for (int n = 0; n < 5; n++) { var r = OneWatching.Rng.For(seed, beat, topic, n); for (int i = 0; i < 4; i++) l.Add(r.Next()); } return l; }
            CollectionAssert.AreEqual(Draws(140), Draws(140)); for (int s = 1; s <= 1000; s++) if (s != 140) Assert.AreNotEqual(Draws(140)[0], Draws(s)[0], "seed " + s);
        }
        [Test] public void WhatHeDoesInOneRoomMovesNothingInAnother() { var a = OneWatching.Rng.For(140, "c2.04_x", "peeky"); for (int i = 0; i < 100; i++) a.Next(); Assert.AreEqual(OneWatching.Rng.For(140, "c2.04", "figure_1").Next(), OneWatching.Rng.For(140, "c2.04_other_words", "figure_1").Next()); }
        [Test] public void ThrowsAreEven() { int[] n = new int[10]; float sum = 0; for (int s = 0; s < 1000; s++) for (int k = 0; k < 10; k++) { var r = OneWatching.Rng.For(s, "c2.01", "wait", k); float v = r.Value; Assert.That(v, Is.InRange(0f, .9999999f)); n[(int)(v * 10)]++; sum += v; } Assert.AreEqual(.5f, sum / 10000, .02f); foreach (int c in n) Assert.That(c, Is.InRange(850, 1150)); }
        /// <summary>F6: the seed may shift a moment by a few seconds and a sound by a few metres. It never decides where something is that he has to go to.</summary>
        [Test] public void TheSeedNeverMakesAWayLonger()
        {
            string dir = Path.GetDirectoryName(Repo.Need("game/Assets/OneWatching/Story/Chapters/Ch1.Day.cs")); int seen = 0; foreach (var f in Directory.GetFiles(dir, "*.cs"))
            {
                string s = File.ReadAllText(f), name = Path.GetFileName(f); Assert.IsFalse(Regex.IsMatch(s, @"(UnityEngine\.)?Random\.(Range|value|inside|on)|new (System\.)?Random\("), name + ": dice that no seed knows");
                foreach (Match m in Regex.Matches(s, @"\.Roll\(""\w+"",\s*(-?[\d.]+)f?,\s*(-?[\d.]+)f?\)")) { seen++; float a = float.Parse(m.Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture), b = float.Parse(m.Groups[2].Value, System.Globalization.CultureInfo.InvariantCulture); float worst = 0; for (int seed = 1; seed <= 1000; seed++) { var r = OneWatching.Rng.For(seed, name, "scene"); worst = Mathf.Max(worst, Mathf.Abs(r.Range(a, b) - a)); } Assert.LessOrEqual(worst, 15f, name + ": " + m.Value); }
            }
            Assert.Greater(seen, 5);
        }
    }

    public class HostileChatTests
    {
        sealed class Room { public readonly TwitchSession S; public readonly NameFilter F = new(); public readonly Audience A = new(); public readonly ChatHunger H = new(); public readonly ChatPace<string> P = new(3); public readonly VoteTally V = new(); public readonly ChatWindow W = new() { MaxRows = 4 }; public readonly List<string> Sent = new(); public int Heard; public double Now;
            public Room() { S = new TwitchSession(5) { Send = Sent.Add, Drop = () => { }, OnChat = m => { Heard++; ulong who = Audience.Key(m.Login); A.Seen(who, Now); if (V.Open && V.Vote(who, m.Text, Now)) return; H.Message(who, m.Text, Now, 0); if (F.Text(m.Text, true) is { } t) P.Offer((F.Name(m.Name, m.Login, true) ?? "viewer") + ": " + t); } }; S.Start("abc", 0); S.Opened(0); S.Receive(":t ROOMSTATE #abc", 0); }
            public void Say(string who, string text, string tags = "") => S.Receive($"{tags}:{who}!{who}@x PRIVMSG #abc :{text}", Now); public string Shown() { string s = null; while (P.Take(Now, 10, out var t)) { W.Add("", t, null, false); s = t; Now += .3; } return s; } }

        [Test] public void AVeryLongLineIsShort() { var r = new Room(); r.Say("a", string.Concat(Enumerable.Repeat("he is behind you ", 400))); Assert.LessOrEqual(r.Shown().Length, NameFilter.MaxText + 40); r.Say("b", new string('w', 16000)); Assert.LessOrEqual(r.Shown()?.Length ?? 0, NameFilter.MaxText + 40); r.Say("c", new string('x', 300000)); Assert.AreEqual(2, r.Heard, "longer than a line of this protocol can be"); }
        [TestCase("<color=red>x</color>")] [TestCase("<size=900>big")] [TestCase("<sprite index=1>")] [TestCase("<link=\"x\">y</link>")] [TestCase("</color></color>")] public void MarkupIsText(string s) { var r = new Room(); r.Say("a", s); string t = r.Shown(); Assert.IsFalse(t != null && (t.Contains('<') || t.Contains('>')), t); Assert.IsFalse(El.Safe(s).Contains("<c") || El.Safe(s).Contains("<s") || El.Safe(s).Contains("</") || El.Safe(s).Contains("<l"), "and once more before it is drawn"); }
        [Test] public void AFloodStaysReadable()
        {
            var r = new Room(); r.H.Visible(true, 0); int shown = 0; for (double t = 0; t < 30; t += 1 / 60.0) { r.Now = t; r.H.Visible(true, t); for (int i = 0; i < 100; i++) r.Say("bot" + i % 7, "LOOK LOOK LOOK " + i); if (r.P.Take(t, 10, out var m)) { r.W.Add("", m, null, false); shown++; } r.W.Tick(1 / 60f); Assert.LessOrEqual(r.W.Rows.Count, 4); }
            Assert.AreEqual(180100, r.Heard, 200); Assert.LessOrEqual(shown, 4 * 30); Assert.LessOrEqual(r.W.History.Count, ChatWindow.MaxHistory); Assert.LessOrEqual(r.H.Rate(30, r.A.Chatters(30), 1), ChatHunger.MaxPerSecond); Assert.AreEqual(7, r.H.Recent(30)); Assert.AreEqual(3, r.Sent.Count, "nobody in chat can make the game write");
        }
        [Test] public void AMillionPeopleDoNotFillTheMemory() { var a = new Audience(); var v = new VoteTally(); v.Start("?", new[] { "a", "b" }, 60, 0, 0); for (int i = 0; i < 100000; i++) { a.Seen((ulong)i, i * .001); v.Vote((ulong)i, "1", i * .0005); } Assert.LessOrEqual(a.Chatters(100), 20000); Assert.AreEqual(20000, v.Counts[0]); }
        [Test] public void BrokenEncodingIsHarmless()
        {
            var rng = new System.Random(9); var r = new Room(); for (int i = 0; i < 5000; i++) { var b = new byte[rng.Next(1, 300)]; rng.NextBytes(b); r.Now += .01; Assert.DoesNotThrow(() => r.S.Receive(":x!x@x PRIVMSG #abc :" + Encoding.UTF8.GetString(b), r.Now)); }
            foreach (var s in new[] { "\ud83d", "\udc00\ud800", "a\ud83d", "\uffff\ufffe", "\0\0\0", "\u202e\u2066\u2069", new string('\u0301', 500), "\ud83d\ude00\ud83d", "\u0130\u0131\u00df", "\ufb01sh" }) { Assert.DoesNotThrow(() => r.Say("y", s), s.Length.ToString()); string t = r.F.Text(s, true); if (t != null) foreach (char c in t) Assert.IsFalse(char.IsControl(c)); Assert.DoesNotThrow(() => r.F.Name(s, s, true)); Assert.DoesNotThrow(() => VoteTally.Parse(s, new[] { "a", "b" })); }
        }
        [Test] public void TagsCannotBeForged() { var r = new Room(); r.Say("x", "hi", "@color=</color><size=99>;display-name=<b>Mom</b>\\s\\n\\r;id=;;=;===; "); Assert.AreEqual(1, r.Heard); string t = r.Shown(); Assert.IsFalse(t.Contains('<') || t.Contains('\n')); r.S.Receive(":x!x@x PRIVMSG #abc :hello\r\n:evil RECONNECT\r\n", r.Now); Assert.AreEqual(2, r.Heard); }
        [Test] public void TheLineMayDropAsOftenAsItLikes()
        {
            var r = new Room(); double now = 0; var rng = new System.Random(4); int opened = 0; for (int i = 0; i < 2000; i++) { now += rng.NextDouble() * 20; r.Now = now; switch (rng.Next(5)) { case 0: r.S.Closed(now); break; case 1: r.S.Receive(null, now); break; case 2: r.S.Receive(":t RECONNECT", now); break; case 3: r.Say("a", "look"); break; } if (r.S.Tick(now)) { opened++; r.S.Opened(now); r.S.Receive(":t ROOMSTATE #abc", now); } Assert.That(r.S.State, Is.Not.EqualTo(TwitchState.Off).And.Not.EqualTo(TwitchState.BadName)); } Assert.Greater(opened, 50);
            r.S.Stop(); int heard = r.Heard; r.Say("a", "look"); Assert.AreEqual(heard, r.Heard, "sent home means home"); Assert.IsFalse(r.S.Tick(now + 1000)); Assert.IsNull(r.S.Channel);
        }
        [Test] public void AVoteSurvivesTheLine() { var r = new Room(); r.V.Start("?", new[] { "A music box", "A toy" }, 20, 0, 0); r.Now = 2; r.Say("a", "2"); r.S.Closed(3); r.Now = 5; r.Say("b", "1"); r.S.Tick(9); r.S.Opened(9); r.Now = 12; r.Say("c", "a toy"); Assert.IsTrue(r.V.Tick(20, out int w)); Assert.AreEqual(1, w); CollectionAssert.AreEqual(new[] { 0, 2 }, r.V.Counts); }
        [Test] public void AVoteIsNotReadAloud() { var r = new Room(); r.V.Start("?", new[] { "A", "B" }, 20, 0, 0); r.Say("a", "2"); Assert.IsNull(r.Shown()); r.Say("a", "I have 2 cats"); Assert.IsNotNull(r.Shown()); }
        [Test] public void TwoChatsTogetherStopAtTheSameLevel() { float at = 0; for (int i = 0; i < 1000; i++) for (int chat = 0; chat < 2; chat++) if (ChatHunger.MayBite(at)) at += ChatHunger.Bite; Assert.LessOrEqual(at, ChatHunger.ChatCeiling); Assert.GreaterOrEqual(at, .5f); }
        [Test] public void ADwellIsNeverShorterThanHalf() { Assert.AreEqual(1f, ChatHunger.Dwell(0)); Assert.AreEqual(.5f, ChatHunger.Dwell(ChatHunger.MaxPerSecond), .001f); Assert.AreEqual(.5f, ChatHunger.Dwell(99)); Assert.AreEqual(1f, ChatHunger.Dwell(-1)); }
        [TestCase("c0.01_cold_open", true)] [TestCase("c1.07_dinner", true)] [TestCase("c3.05_chapel", true)] [TestCase("c4.10_one_viewer", true)] [TestCase("c5.04_quiet", true)] [TestCase("c5.07_the_door", true)] [TestCase("end.4_red_light", true)] [TestCase("co3.07_x", true)] [TestCase(null, true)] [TestCase("c2.04_good_luck", false)] [TestCase("c5.02_the_loop", false)] [TestCase("c5.21_last_round", false)] public void QuietScenes(string beat, bool quiet) => Assert.AreEqual(quiet, ChatHunger.Quiet(beat));
        [Test] public void NoVoteInAQuietScene() { foreach (var c in Beats.Checkpoints) if (ChatHunger.Quiet(c)) Assert.IsFalse(VoteTally.Allowed(c), c); }
    }

    public class StreamPrivacyTests
    {
        static float Default(string key) { Assert.IsTrue(Cfg.TryGet(key, out var d), key); return d.Value; }
        [Test] public void EverythingIsOffUntilSomebodyWantsIt() { Assert.AreEqual(0, Default(Cfg.StreamNames)); Assert.AreEqual(0, Default(Cfg.StreamShow)); Assert.AreEqual(0, Default(Cfg.StreamVotes)); Assert.AreEqual(1, Default(Cfg.StreamFilter)); Assert.AreEqual(1, Default(Cfg.StreamSafe)); Assert.AreEqual(.5f, Default(Cfg.StreamFeed), .001f); }
        [Test] public void ACodeComesOutForTenSeconds() { bool safe = true; var c = new Curtain(() => safe); Assert.AreEqual(Curtain.Dots, c.Of("ABCD2345")); Assert.IsFalse(Curtain.Dots.Any(char.IsLetterOrDigit)); c.Open(); Assert.AreEqual("ABCD2345", c.Of("ABCD2345")); bool shut = false; for (int i = 0; i < 99; i++) shut |= c.Tick(.1f); Assert.IsFalse(shut); Assert.IsTrue(c.Tick(.2f) | c.Tick(.2f)); Assert.AreEqual(Curtain.Dots, c.Of("ABCD2345")); Assert.IsNull(c.Of(null)); safe = false; Assert.AreEqual("ABCD2345", c.Of("ABCD2345")); }
        [Test] public void NoLineOfTheGameKnowsThisComputer()
        {
            string dir = Path.GetDirectoryName(Repo.Need("game/Assets/StreamingAssets/lines/ui_modes.json")); var own = new[] { Environment.UserName, Environment.MachineName, Environment.GetFolderPath(Environment.SpecialFolder.UserProfile) }.Where(x => !string.IsNullOrEmpty(x) && x.Length > 4 && x != "root" && x != "localhost").ToArray();
            foreach (var f in Directory.GetFiles(dir, "*.json")) { string s = File.ReadAllText(f), n = Path.GetFileName(f); Assert.IsFalse(Regex.IsMatch(s, @"\b\d{1,3}\.\d{1,3}\.\d{1,3}\.\d{1,3}\b"), n + ": an address"); foreach (var o in own) Assert.IsFalse(s.Contains(o), n + ": " + o); Assert.IsFalse(Regex.IsMatch(s, @"\{(user|host|computer|machine|home)(_?name)?\}", RegexOptions.IgnoreCase), n); }
        }
        [Test] public void TheVotesHaveTheirWords()
        {
            string lines = Path.GetDirectoryName(Repo.Need("game/Assets/StreamingAssets/lines/ui_modes.json")), story = Path.GetDirectoryName(Repo.Need("game/Assets/OneWatching/Story/Chapters/Ch1.Day.cs")); string all = string.Concat(Directory.GetFiles(lines, "*.json").Select(File.ReadAllText)); int n = 0;
            foreach (var f in Directory.GetFiles(story, "*.cs")) foreach (Match m in Regex.Matches(File.ReadAllText(f), "\"(tw_[qo]_\\w+)\"")) { n++; StringAssert.Contains("\"" + m.Groups[1].Value + "\"", all); } Assert.Greater(n, 12);
            foreach (var g in SpeedPlan.Tables) StringAssert.Contains("\"sr_cat_" + g + "\"", all); foreach (var g in SpeedPlan.Goals) StringAssert.Contains("\"sr_goal_" + g + "\"", all);
        }
        [Test] public void NothingInTheModesWritesAChatLineToTheLog() { string dir = Path.GetDirectoryName(Repo.Need("game/Assets/OneWatching/Modes/ModesService.cs")); foreach (var f in Directory.GetFiles(dir, "*.cs", SearchOption.AllDirectories)) foreach (Match m in Regex.Matches(File.ReadAllText(f), @"Debug\.Log\w*\((.*)")) Assert.IsFalse(Regex.IsMatch(m.Groups[1].Value.Split(new[] { "); " }, StringSplitOptions.None)[0], @"channel|\.Text|\.Name\b(?<!GetType\(\)\.Name)|Login|Id\b"), Path.GetFileName(f) + ": " + m.Value.Substring(0, Math.Min(100, m.Value.Length))); }
    }

    public class NightAlbumTests
    {
        [Test] public void OneOfAScene() { string f = NightAlbum.With("", "c2.04_good_luck", "room"); Assert.AreEqual("c2.04=room", f); Assert.IsFalse(NightAlbum.Wants(f, "c2.04", "room")); f = NightAlbum.With(f, "c2.04", "hide"); Assert.AreEqual("c2.04=hide", f); Assert.AreEqual(f, NightAlbum.With(f, "c2.04", "run"), "what says less does not take the place of what says more"); }
        [Test] public void FortyOfANight() { string f = ""; for (int i = 0; i < 60; i++) f = NightAlbum.With(f, $"c{2 + i / 20}.{i % 20:00}", "clip"); Assert.AreEqual(NightAlbum.Most, NightAlbum.Read(f).Count); }
        [Test] public void TheWallHangsInOrder() { string f = "c2.01=hide;c2.02=run;c2.03=hide;c3.01=clip;c3.02=run;c4.01=room"; CollectionAssert.AreEqual(new[] { "c2.01", "c2.03", "c4.01" }, NightAlbum.Pick(f, 3, "hide").Select(x => x.Beat)); CollectionAssert.AreEqual(new[] { "c3.02", "c4.01" }, NightAlbum.Pick(f, 2, null).Select(x => x.Beat)); Assert.AreEqual(6, NightAlbum.Pick(f, 11, "care").Count); }
        [TestCase("../../save=hide")] [TestCase("c:\\x=hide")] [TestCase("a/b=hide")] [TestCase("..=hide")] [TestCase("=hide")] [TestCase("c2.01=nonsense")] [TestCase(";;;=;")] [TestCase("averyveryverylongname=hide")] public void ADamagedSaveNamesNoFile(string flag) { Assert.IsEmpty(NightAlbum.Read(flag)); if (!flag.StartsWith("c2.01", StringComparison.Ordinal)) Assert.IsNull(NightAlbum.FileOf(flag.Split('=')[0])); }
        [Test] public void TheMenuShowsNoDeath() { var d = new SaveData(); d.Flags[NightAlbum.Flag] = "c2.01=hide;c3.01=run;c3.02=death"; Assert.AreEqual("c3.01", NightAlbum.Last(d)); Assert.AreEqual("c2.01", NightAlbum.Last(d, 2)); Assert.IsNull(NightAlbum.Last(d, 5)); Assert.IsNull(NightAlbum.Last(new SaveData())); Assert.IsNull(NightAlbum.Last(null)); }
    }
}
