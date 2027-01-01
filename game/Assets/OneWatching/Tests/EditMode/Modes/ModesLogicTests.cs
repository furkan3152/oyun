using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using OneWatching.Modes;
using UnityEngine;
namespace OneWatching.Tests
{
    public class IrcTests
    {
        const string Real = "@badge-info=;badges=broadcaster/1;color=#0D4200;display-name=Ron\\sNi;emotes=25:0-4;id=b34ccfc7-4977;mod=0;tmi-sent-ts=1507246572675 :ronni!ronni@ronni.tmi.twitch.tv PRIVMSG #somechannel :Kappa : don't look; ok\r\n";
        [Test] public void ARealLine() { var l = IrcLine.Parse(Real); Assert.AreEqual("PRIVMSG", l.Command); Assert.AreEqual("ronni", l.Nick); Assert.AreEqual("somechannel", l.Channel); Assert.AreEqual("Kappa : don't look; ok", l.Trailing); Assert.AreEqual("Ron Ni", l.Tag("display-name")); Assert.AreEqual("", l.Tag("badge-info")); Assert.IsNull(l.Tag("nope")); }
        [Test] public void EscapedTags() { var l = IrcLine.Parse("@a=x\\:y\\\\z\\;b;c :s PING"); Assert.AreEqual("x;y\\z", l.Tag("a").Substring(0, 5)); Assert.AreEqual("PING", l.Command); }
        [Test] public void GarbageNeverThrows() { var r = new System.Random(1); const string abc = "@:; =#!\\\r\n\u0001PRIVMSG\u0130\ud83d"; for (int i = 0; i < 50000; i++) { var c = new char[r.Next(0, 40)]; for (int k = 0; k < c.Length; k++) c[k] = abc[r.Next(abc.Length)]; IrcLine.Parse(new string(c)); } Assert.IsNull(IrcLine.Parse(null)); Assert.IsNull(IrcLine.Parse("@only=tags")); }

        sealed class Talk { public readonly List<string> Sent = new(); public readonly List<RawChat> Chat = new(); public int Drops; public string Cleared = "-", Deleted; public readonly TwitchSession S; public Talk() { S = new TwitchSession(4) { Send = Sent.Add, OnChat = Chat.Add, Drop = () => Drops++, OnCleared = x => Cleared = x, OnDeleted = x => Deleted = x }; } }
        [Test] public void AnonymousLoginAndChat()
        {
            var t = new Talk(); Assert.IsTrue(t.S.Start("https://www.twitch.tv/SomeChannel?x=1", 0)); t.S.Opened(0); StringAssert.IsMatch("^NICK justinfan\\d+$", t.Sent[1]); Assert.AreEqual("JOIN #somechannel", t.Sent[2]); Assert.IsFalse(t.Sent.Any(x => x.StartsWith("PASS") || x.StartsWith("PRIVMSG")));
            t.S.Receive(":justinfan1.tmi.twitch.tv 366 justinfan1 #somechannel :End of /NAMES list\r\nPING :tmi.twitch.tv\r\n" + Real, 1); Assert.AreEqual(TwitchState.Live, t.S.State); Assert.AreEqual("PONG :tmi.twitch.tv", t.Sent.Last()); Assert.AreEqual(1, t.Chat.Count); Assert.IsTrue(t.Chat[0].Broadcaster);
            t.S.Receive(":x!x@x PRIVMSG #other :hi", 1); Assert.AreEqual(1, t.Chat.Count); t.S.Receive(":x!x@x PRIVMSG #somechannel :\u0001ACTION waves\u0001", 1); Assert.AreEqual("waves", t.Chat[1].Text); t.S.Receive("@target-user-id=1 :tmi.twitch.tv CLEARCHAT #somechannel :x", 1); Assert.AreEqual("x", t.Cleared); t.S.Receive("@login=x;target-msg-id=abc :tmi.twitch.tv CLEARMSG #somechannel :hi", 1); Assert.AreEqual("abc", t.Deleted);
        }
        [Test] public void KeepsTryingAndSlowsDown()
        {
            var t = new Talk(); t.S.Start("abc", 0); double now = 0, last = 0; var waits = new List<double>(); for (int i = 0; i < 10; i++) { t.S.Closed(now); last = now; while (!t.S.Tick(now)) now += .05; waits.Add(now - last); }
            Assert.Less(waits[0], 1.4); Assert.Greater(waits[6], 30); Assert.IsTrue(waits.All(w => w <= 76)); t.S.Opened(now); t.S.Receive(":t ROOMSTATE #abc", now); for (int i = 0; i < 70; i++) { now += 1; t.S.Receive("PING :x", now); t.S.Tick(now); } t.S.Closed(now); last = now; while (!t.S.Tick(now)) now += .05; Assert.Less(now - last, 1.4, "a good connection forgives the past");
        }
        [Test] public void NoSuchChannelIsNotAskedForever() { var t = new Talk(); t.S.Start("nobody_here", 0); t.S.Opened(0); t.S.Tick(13); Assert.AreEqual(TwitchState.NoChannel, t.S.State); Assert.AreEqual(1, t.Drops); t.S.Closed(13); Assert.IsFalse(t.S.Tick(500)); }
        [Test] public void PlannedRestartReconnectsAtOnce() { var t = new Talk(); t.S.Start("abc", 0); t.S.Opened(0); t.S.Receive(":tmi.twitch.tv ROOMSTATE #abc", 1); t.S.Receive(":tmi.twitch.tv RECONNECT", 2); Assert.AreEqual(TwitchState.Retry, t.S.State); Assert.IsTrue(t.S.Tick(3.6)); }
        [Test] public void ASilentLineIsDead() { var t = new Talk(); t.S.Start("abc", 0); t.S.Opened(0); t.S.Receive(":t ROOMSTATE #abc", 1); t.S.Tick(250); Assert.AreEqual("PING :1w", t.Sent.Last()); t.S.Tick(340); Assert.AreEqual(TwitchState.Retry, t.S.State); }
        [TestCase("Shroud", "shroud")] [TestCase("#abc_1", "abc_1")] [TestCase("https://twitch.tv/x_y/videos", "x_y")] [TestCase("a b", null)] [TestCase("x\r\nPRIVMSG", null)] [TestCase("", null)] [TestCase("çok", null)] public void Channels(string s, string want) => Assert.AreEqual(want, TwitchSession.CleanChannel(s));
    }

    public class FilterTests
    {
        static NameFilter New() { var f = new NameFilter(); f.Reserve(new[] { "user_4471829", "hallmonitor", "Peeky" }); return f; }
        // mild words stand for all of them; the lists are hashed
        [TestCase("holy shit")] [TestCase("sh1t")] [TestCase("SHIIIIIT")] [TestCase("s h i t happens")] [TestCase("s.h.i.t")] [TestCase("\u0455hit")] [TestCase("$hit")] [TestCase("sh\u00edt")] [TestCase("sh\u200bit")] [TestCase("bullshitter")] [TestCase("shitty")] public void Blocked(string s) { Assert.IsTrue(New().Bad(s)); Assert.IsNull(New().Text(s, true)); }
        [TestCase("don't look at him")] [TestCase("Scunthorpe")] [TestCase("he is behind the class window")] [TestCase("my therapist said run")] [TestCase("peacock")] [TestCase("Essex assassin")] [TestCase("grape scraping")] [TestCase("got gotten bitte merhaba nasilsin")] [TestCase("1 2 3 go")] [TestCase("HE MOVED!!!!!")] [TestCase("a i a o")] [TestCase("cocktail")] [TestCase("raccoon")] public void Fine(string s) => Assert.IsFalse(New().Bad(s), s);
        [Test] public void NamesOfTheStoryAreTaken() { var f = New(); Assert.IsNull(f.Name("User_4471829", "user_4471829", false)); Assert.IsNull(f.Name("HallMonitor", "hallmonitor", true)); Assert.IsNull(f.Name("Peeky", "x", true)); Assert.IsNull(f.Name("BigShitFan", "bigshitfan", true)); Assert.AreEqual("BigShitFan", f.Name("BigShitFan", "bigshitfan", false)); Assert.AreEqual("Kat_99", f.Name("Kat_99", "kat_99", true)); }
        [TestCase("go to evil.com now")] [TestCase("https://x")] [TestCase("discord.gg/abc")] [TestCase("call +90 532 123 45 67")] [TestCase("his ip is 192.168.1.44")] [TestCase("mail me a.b@c.org")] [TestCase("evil (dot) com")] public void PrivateThingsNeverPass(string s) => Assert.IsNull(New().Text(s, false), s);
        [TestCase("wait...what")] [TestCase("3.5 meters")] [TestCase("ok.")] [TestCase("room 1996 at 3:12")] public void NotLinks(string s) => Assert.AreEqual(s, New().Text(s, true));
        [Test] public void MarkupAndTricksAreRemoved() { var f = New(); var t = f.Text("<size=900>hi</size> \u202Eabc a\u0301\u0301\u0301\u0301\u0301", true); Assert.IsFalse(t.Contains("<") || t.Contains("\u202E")); Assert.LessOrEqual(t.Count(c => c == '\u0301'), 1); Assert.LessOrEqual(f.Text(string.Concat(Enumerable.Repeat("word ", 90)), true).Length, NameFilter.MaxText + 1); }
        [Test] public void OwnWords() { var f = New(); Assert.IsFalse(f.Bad("the butler did it")); f.SetOwnWords(new[] { "# spoilers", "Butler" }); Assert.IsTrue(f.Bad("the BUTL3R did it")); }
        [Test] public void NoCrashOnAnything() { var f = New(); var r = new System.Random(3); for (int i = 0; i < 30000; i++) { var c = new char[r.Next(1, 200)]; for (int k = 0; k < c.Length; k++) c[k] = (char)(r.Next(4) == 0 ? r.Next(0x20, 0xFFFF) : r.Next(32, 127)); var s = new string(c); f.Text(s, true); f.Name(s, s, true); } }
    }

    public class HungerTests
    {
        static float Pull(int chatters, int feeding, float strength = 1) { var h = new ChatHunger(); h.Visible(true, 0); h.Visible(true, 10); for (int i = 0; i < feeding; i++) h.Message((ulong)i, "LOOK at him", 10, 0); return h.Rate(10.1, chatters, strength); }
        [TestCase("look")] [TestCase("dont LOOK")] [TestCase("l00k")] [TestCase("PEEKY!!")] public void Food(string s) => Assert.IsTrue(ChatHunger.Feeds(s)); [TestCase("nice")] [TestCase("outlook is bad")] [TestCase("")] public void NotFood(string s) => Assert.IsFalse(ChatHunger.Feeds(s));
        [Test] public void SmallAndBigChannelsCountTheSame() { Assert.AreEqual(Pull(8, 2), Pull(8000, 2000), .001f); Assert.AreEqual(ChatHunger.MaxPerSecond, Pull(8, 2), .001f); Assert.Less(Pull(8000, 20), .002f); }
        [Test] public void SpamDoesNothing() { var h = new ChatHunger(); h.Visible(true, 0); h.Visible(true, 5); for (int i = 0; i < 500; i++) h.Message(1, "look", 5, 0); Assert.AreEqual(ChatHunger.MaxPerSecond / 5, h.Rate(5, 20, 1), .001f); Assert.AreEqual(1, h.Recent(5)); }
        [Test] public void OffMeansOff() => Assert.AreEqual(0, Pull(8, 8, 0));
        [Test] public void OnlyWhenTheViewerCouldSeeHim() { var h = new ChatHunger(); for (double t = 0; t < 60; t += .1) h.Visible(t > 20 && t < 25, t); Assert.IsFalse(h.Message(1, "look", 22, 10), "he is on the stream only ten seconds later"); Assert.IsTrue(h.Message(1, "look", 32, 10)); Assert.IsFalse(h.Message(1, "look", 45, 10)); }
        [Test] public void MeasuredAudience() { var a = new Audience(); for (int i = 0; i < 40; i++) a.Seen(Audience.Key("u" + i), i); Assert.AreEqual(40, a.Chatters(60)); Assert.AreEqual(200, a.Viewers(60, 0)); Assert.AreEqual(12, a.Viewers(60, 12)); Assert.AreEqual(0, a.Chatters(2000)); }
        [TestCase(1)] [TestCase(10)] [TestCase(1000)] [TestCase(200000)] public void ReadableAtAnySize(int viewers) { var p = new ChatPace<int>(1); int shown = 0; for (double t = 0; t < 60; t += 1 / 60.0) { for (int i = 0; i < 5; i++) p.Offer(i); if (p.Take(t, viewers, out _)) shown++; } Assert.That(shown, Is.InRange(40, 245)); }
        [Test] public void AQuietChatIsShownWhole() { var p = new ChatPace<int>(1); int shown = 0; for (int i = 0; i < 1000; i++) { if (i % 50 == 0) p.Offer(1); if (p.Take(i * .1, 10, out _)) shown++; } Assert.AreEqual(20, shown); }
    }

    public class VoteTests
    {
        static readonly string[] o = { "Left", "Right", "Wait" };
        [TestCase("1", 0)] [TestCase("#2", 1)] [TestCase("!3", 2)] [TestCase(" 2 2 2 ", 1)] [TestCase("right", 1)] [TestCase("2!", 1)] [TestCase("4", -1)] [TestCase("12", -1)] [TestCase("1 2", -1)] [TestCase("I have 2 cats", -1)] [TestCase("", -1)] public void Reads(string s, int want) => Assert.AreEqual(want, VoteTally.Parse(s, o));
        [Test] public void OnePersonOneVote() { var v = new VoteTally(); v.Start("?", o, 20, 0, 0); for (int i = 0; i < 50; i++) v.Vote(1, "1", i * .1); v.Vote(2, "2", 6); v.Vote(3, "2", 7); v.Vote(3, "3", 8); CollectionAssert.AreEqual(new[] { 1, 1, 1 }, v.Counts); Assert.IsFalse(v.Tick(19, out _)); Assert.IsTrue(v.Tick(20, out int w)); Assert.AreEqual(0, w, "first to get there wins a tie"); }
        [Test] public void LateViewersCanVote() { var v = new VoteTally(); v.Start("?", o, 20, 0, 8); Assert.IsTrue(v.Vote(1, "2", 27)); Assert.IsFalse(v.Tick(27.9, out _)); Assert.AreEqual(0, v.SecondsLeft(27)); Assert.IsTrue(v.Tick(28, out int w)); Assert.AreEqual(1, w); Assert.IsFalse(v.Vote(2, "1", 29)); }
        [Test] public void NobodyVoted() { var v = new VoteTally(); v.Start("?", o, 5, 0, 0); Assert.IsTrue(v.Tick(5, out int w)); Assert.AreEqual(-1, w); }
        [TestCase("c3.05_chapel", false)] [TestCase("c3.10_tape_the_line", false)] [TestCase("c4.09_x", false)] [TestCase("c4.10_unique_viewers", false)] [TestCase("c3.01_light", false)] [TestCase("c4.22_eight_plates", false)] [TestCase("c1.10_scooter_run", true)] [TestCase("c3.11_elevator", true)] [TestCase("co1.03_camp", false)] [TestCase(null, false)] [TestCase("c5.02_the_loop", false)] public void Quiet(string beat, bool ok) => Assert.AreEqual(ok, VoteTally.Allowed(beat));
    }

    public class VotePlaceTests
    {
        /// <summary>Where the audience may vote somebody asks it, and where somebody asks it may: a place without a question is a promise, a question without a place is never heard.</summary>
        [Test] public void EveryPlaceHasItsQuestion()
        {
            string dir = System.IO.Path.Combine(Application.dataPath, "OneWatching", "Story", "Chapters"); if (!System.IO.Directory.Exists(dir)) Assert.Ignore("the sources are not here"); int asks = System.IO.Directory.GetFiles(dir, "*.cs").Sum(f => System.Text.RegularExpressions.Regex.Matches(System.IO.File.ReadAllText(f), @"\b\w+\.Vote\(""tw_q_").Count);
            foreach (var b in new[] { "c1.03", "c1.04", "c1.05", "c1.06", "c1.09", "c1.10", "c2.07", "c3.11" }) Assert.IsTrue(VoteTally.Allowed(b), b); Assert.AreEqual(7, Beats.Checkpoints.Count(VoteTally.Allowed), "the speakers of c1.10 are no checkpoint"); Assert.AreEqual(5, asks, "the four dares are one question; then the speakers, the bed, the name on the machine, the music of the lift");
        }
    }

    public class SpeedrunTests
    {
        static SpeedrunClock Go(string best = null, string gold = null) { var c = new SpeedrunClock(); c.Start("creator", true, best, gold); return c; }
        [Test] public void OnlyPlayCounts() { var c = Go(); c.Tick(10, false); c.Tick(100, true); c.Tick(5, false); Assert.AreEqual(15, c.Time, .001f); }
        [Test] public void SplitsOnceAndCompares() { var c = Go("a=20;b=50", "a=20;b=25"); c.Tick(18, false); Assert.IsTrue(c.Split("a", out var s)); Assert.AreEqual(-2, s.Delta, .001f); Assert.IsTrue(s.Best && s.HasDelta); c.Tick(5, false); Assert.IsFalse(c.Split("a", out _)); c.Tick(30, false); c.Split("b", out s); Assert.AreEqual(35, s.Segment, .001f); Assert.IsFalse(s.Best); Assert.AreEqual(3, s.Delta, .001f); }
        [Test] public void BestTimesSurviveSaving() { var c = Go(); c.Tick(12.34f, false); c.Split("c1.01_intro_takes", out _); c.Tick(20, false); Assert.IsTrue(c.Finish(out _)); var d = Go(c.BestTimes(), c.GoldTimes(null)); d.Tick(12, false); d.Split("c1.01_intro_takes", out var s); Assert.AreEqual(-.34f, s.Delta, .001f); d.Tick(40, false); Assert.IsFalse(d.Finish(out _), "slower"); }
        [Test] public void PracticeIsNeverABest() { var c = Go(); c.Practice(); c.Tick(5, false); c.Split("a", out _); Assert.IsFalse(c.Finish(out _)); Assert.AreEqual("a=2", c.GoldTimes("a=2")); }
        [Test] public void DamagedSaveIsIgnored() { var c = Go("a=;=3;b=NaN;c=-4;;d=7", "x"); c.Tick(5, false); Assert.IsTrue(c.Split("b", out var s)); Assert.IsFalse(s.HasDelta); c.Split("d", out s); Assert.IsTrue(s.HasDelta); }
        [Test] public void ChapterRanks() { var c = Go(); c.Tick(40, false); Assert.IsFalse(c.Enter(1, out var d), "nothing lies before the first"); c.Tick(SpeedrunClock.Par(1) * .3f, false); Assert.IsFalse(c.Enter(1, out _)); Assert.IsTrue(c.Enter(2, out d)); Assert.AreEqual('S', d.Rank); Assert.AreEqual(1, d.Number); c.Tick(SpeedrunClock.Par(2), false); c.Enter(3, out d); Assert.AreEqual('S', d.Rank); c.Tick(SpeedrunClock.Par(3, 'B') + 1f, false); c.Enter(99, out d); Assert.AreEqual('C', d.Rank); Assert.AreEqual(3, c.Chapters.Count); }
        [TestCase("c0.02_refresh", true)] [TestCase("c0.03_x", true)] [TestCase("c4.09_x", true)] [TestCase("ep.01_x", true)] [TestCase("c0.01_cold_open", true)] [TestCase("c1.01_intro_takes", false)] [TestCase("end.5_x", false)] [TestCase("c4.08_credits", false)] public void Cuts(string b, bool cut) => Assert.AreEqual(cut, SpeedrunClock.Cuts(b));
        [TestCase(0f, "0:00.00")] [TestCase(59.999f, "1:00.00")] [TestCase(83.456f, "1:23.46")] [TestCase(3723.5f, "1:02:03.50")] public void Reads(float t, string s) => Assert.AreEqual(s, SpeedrunClock.Format(t));
        [Test] public void ARefundNeverCutsIntoTheLastSplit() { var c = Go(); c.Tick(50, false); c.Split("a", out _); c.Tick(10, false); c.Refund(45); Assert.AreEqual(50, c.Time, .001f); }

        [Test] public void FallingOutPutsYouBackThenRestarts()
        {
            var w = new SoftlockWatch(); for (int i = 0; i < 50; i++) Assert.AreEqual(SoftlockWatch.Do.Nothing, w.Tick(.1f, new Vector3(i * .2f, 0, 0), true, -10, false)); Assert.AreEqual(SoftlockWatch.Do.PutBack, w.Tick(.1f, new Vector3(9, -11, 0), false, -10, false)); Assert.AreEqual(0, w.Safe.y); Assert.Less(w.Safe.x, 9);
            w.Tick(.1f, new Vector3(9, -11, 0), false, -10, false); w.Tick(.1f, new Vector3(9, -11, 0), false, -10, false); Assert.AreEqual(SoftlockWatch.Do.Restart, w.Tick(.1f, new Vector3(9, -11, 0), false, -10, false));
        }
        [Test] public void FrozenControls() { var w = new SoftlockWatch(); int n = 0; for (int i = 0; i < 440; i++) if (w.Tick(.1f, Vector3.zero, true, -10, true) != SoftlockWatch.Do.Nothing) n++; Assert.AreEqual(0, n); w.Alive(); for (int i = 0; i < 440; i++) Assert.AreEqual(SoftlockWatch.Do.Nothing, w.Tick(.1f, Vector3.zero, true, -10, true)); bool r = false; for (int i = 0; i < 20; i++) r |= w.Tick(.1f, Vector3.zero, true, -10, true) == SoftlockWatch.Do.Restart; Assert.IsTrue(r); }
    }
}
