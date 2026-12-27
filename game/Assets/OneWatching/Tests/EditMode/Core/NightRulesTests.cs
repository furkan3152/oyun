using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
namespace OneWatching.Tests
{
    public class NightRulesTests
    {
        // ---- endings
        static EndingBook File() => EndingBook.Parse(System.IO.File.ReadAllText(Path.Combine(Application.streamingAssetsPath, "endings.json")));
        [TestCase(3, 5, 3, 1, true, false, false, "end.4_red_light", TestName = "ordinary first run")] [TestCase(2, 6, 3, 1, true, false, false, "end.4_red_light", TestName = "silent all night, three late answers")] [TestCase(1, 9, 1, 2, true, false, false, "end.6_morning", TestName = "careful")] [TestCase(1, 8, 1, 2, true, true, false, "end.6_morning", TestName = "careful, freezes on the plinth")]
        [TestCase(9, 8, 4, 1, false, false, false, "end.5_viral", TestName = "streamer")] [TestCase(6, 9, 3, 1, false, false, false, "end.6_morning", TestName = "films a lot, answers more")] [TestCase(6, 5, 3, 1, false, false, false, "end.5_viral", TestName = "films a lot, answers less")] [TestCase(2, 5, 3, 3, false, false, true, "end.4_red_light", TestName = "takes the hand without the doll")] [TestCase(2, 3, 0, 1, true, true, false, "end.3_number_eight", TestName = "obedient")]
        [TestCase(3, 5, 3, 1, true, true, false, "end.3_number_eight", TestName = "three times no, stays all the same")] [TestCase(3, 5, 4, 1, true, true, false, "end.4_red_light", TestName = "four times no, and stands there")] [TestCase(4, 6, 5, 4, true, false, true, "end.7_take_his_hand", TestName = "reckless and kind")] [TestCase(2, 7, 2, 2, true, false, false, "end.6_morning", TestName = "kind, slow hands")] [TestCase(2, 4, 1, 3, true, true, true, "end.7_take_his_hand", TestName = "kind, freezes on the plinth")] [TestCase(2, 4, 1, 3, true, true, false, "end.4_red_light", TestName = "kind, walks past the hand")]
        public void EveryNightHasItsEnding(int clips, int answers, int refusals, int returns, bool doll, bool plinth, bool hand, string ending)
        {
            Assert.AreEqual(ending, Play(File(), clips, answers, refusals, returns, doll, plinth, hand)); Assert.IsNull(File().Resolve("c5.01", n => null));
        }
        static string Play(EndingBook b, int clips, int answers, int refusals, int returns, bool doll, bool plinth, bool hand)
        {
            string text = ""; object V(string n) => n switch { "clips_night" => clips, "night_answers" => answers, "night_refusals" => refusals, "night_returns" => returns, "doll_in_bag" => doll, "plinth_seconds" => plinth ? 45 : 5, "plinth_input" => plinth, "hand_taken" => hand, "night_text" => text, _ => null };
            text = b.NightText("c4.10", V); return (b.Resolve("c5.05", V) ?? b.Resolve("c5.06", V) ?? b.Resolve("c5.07", V))?.Id;
        }
        [Test] public void NoNightIsWithoutAnEndingAndNoEndingWithoutANight()
        {
            var b = File(); var seen = new HashSet<string>(); int Max(string c) => (int)b.Variables[c].Max;
            for (int c = 0; c <= Max("clips_night"); c++) for (int a = 0; a <= Max("night_answers"); a++) for (int r = 0; r <= Max("night_refusals"); r++) for (int t = 0; t <= Max("night_returns"); t++) for (int y = 0; y < 8; y++) { var e = Play(b, c, a, r, t, (y & 1) > 0, (y & 2) > 0, (y & 4) > 0); if (e == null) Assert.Fail($"{c} {a} {r} {t} {y}"); seen.Add(e); }
            CollectionAssert.AreEquivalent(b.Endings.Select(e => e.Id), seen);
        }
        [Test] public void BrokenConditionsAreNoisy()
        {
            object N(string n) => n == "a" ? 3 : n == "t" ? "x" : n == "b" ? true : (object)null; bool Is(string c) => new Condition(c).Eval(N); Assert.IsTrue(Is("a >= 3 and (b or t == 'y') and not a < 2")); Assert.IsFalse(Is("not b or t != 'x'"));
            foreach (var bad in new[] { "", "a", "a >", "c == 1", "a == 'x'", "t < 'y'", "b b", "(b", "b or c", "a = 3", "'x", "b and", "a >= 3 )" }) Assert.Throws<FormatException>(() => Is(bad), bad);
        }
        [Test] public void AChanceCountsOnce()
        {
            var n = new NightCounters(File()); Assert.IsTrue(n.Once(NightCounters.Answers, "c2.01_first_person")); Assert.IsFalse(n.Once(NightCounters.Answers, "c2.01")); Assert.IsFalse(n.Once(NightCounters.Answers, "c2.02"), "no chance in this beat"); Assert.IsFalse(n.Once("nothing", "c2.01")); Assert.IsTrue(n.Once(NightCounters.Refusals, NightCounters.AnyPose)); Assert.IsFalse(n.Once(NightCounters.Refusals, NightCounters.AnyPose)); Assert.AreEqual(1, n.Count(NightCounters.Answers)); Assert.AreEqual(1, n.Value("night_refusals"));
        }
        [Test] public void ANightCanBeGivenForATest()
        {
            var n = new NightCounters(File()); var f = new Dictionary<string, object>(); n.Give("night_answers=8, doll_in_bag=true night_text=come,plinth_seconds=12", (k, v) => f[k] = v); Assert.AreEqual(8, n.Count(NightCounters.Answers)); Assert.AreEqual(true, f["doll_in_bag"]); Assert.AreEqual("come", f["night_text"]); Assert.AreEqual(12, f["plinth_seconds"]); object Night(string k) => f.TryGetValue(k, out var v) ? v : n.Value(k);
            Assert.AreEqual(Endings.Morning, File().Resolve("c5.07", Night).Id); n.Give("night_returns=99", null); Assert.AreEqual(File().Counts[NightCounters.Returns].Length, n.Count(NightCounters.Returns), "not more than there are"); Assert.Throws<FormatException>(() => n.Give("answers=8", null));
        }
        [Test] public void CountersAndHabitsSurviveDeathHidingDoesNot()
        {
            var r = new RunState(); r.Night.Panels.Work(NightPanels.A, "c2.05"); r.Save("c2.05"); r.Night.Night.Once(NightCounters.Answers, "c2.07"); r.Night.Mind.Note(Habit.HIDE, true, "c2.07.1"); r.Night.Mind.AddStrain(.5f); r.Night.Hides.Used("box"); r.Night.Hides.Used("box"); r.Night.Panels.Work(NightPanels.B, "c2.07"); r.Night.Mind.AlwaysNeutral = true; r.Rewind();
            Assert.AreEqual(1, r.Night.Night.Count(NightCounters.Answers)); Assert.IsFalse(r.Night.Mind.Note(Habit.HIDE, true, "c2.07.1"), "a repeated beat adds nothing"); Assert.AreEqual(.7f, r.Night.Mind.Strain, 1e-4f); Assert.IsTrue(r.Night.Mind.AlwaysNeutral); Assert.AreEqual(0, r.Night.Hides.Uses("box")); Assert.IsTrue(r.Night.Panels.On(NightPanels.A)); Assert.IsFalse(r.Night.Panels.On(NightPanels.B));
            var s = new RunState(); s.Load(SaveData.FromText(r.Checkpoint.ToText())); Assert.AreEqual(1, s.Night.Night.Count(NightCounters.Answers)); Assert.AreEqual(r.Night.Mind.Lean(Habit.HIDE), s.Night.Mind.Lean(Habit.HIDE));
        }

        // ---- habits
        static MindBook.Version Ver(string id, Habit h, string kind = "gift", string end = "+") => new() { Id = id, Habit = h, Kind = kind, End = end };
        static MindBook Slots(int n, params MindBook.Version[] v) { var b = new MindBook(); for (int i = 1; i <= n; i++) b.Slots.Add(new MindBook.Slot { Id = i.ToString(), Beat = "c2." + i.ToString("00") + "_x", Versions = new(v) }); return b; }
        static void Do(Mind m, Habit h, int pro, int con = 0) { for (int i = 0; i < pro + con; i++) m.Note(h, i < pro, "c1.01." + h + i); m.ReadAtBeat(); }
        [Test] public void OneActIsNoHabit()
        {
            var m = new Mind(new MindBook()); m.Note(Habit.LOOK, true, "c1.02.a"); m.ReadAtBeat(); Assert.AreEqual(.25f, m.Lean(Habit.LOOK), 1e-5f); Assert.AreEqual(0, m.On(Habit.LOOK)); m.Note(Habit.LOOK, true, "c1.02.b"); Assert.AreEqual(0, m.On(Habit.LOOK), "read only when a beat begins"); m.ReadAtBeat(); Assert.AreEqual(1, m.On(Habit.LOOK));
            m.Note(Habit.LOOK, false, "c2.06.a"); m.ReadAtBeat(); Assert.AreEqual(0, m.On(Habit.LOOK), "1/6 is below .25"); for (int i = 0; i < 9; i++) m.Note(Habit.LOOK, false, "c2.08." + i); m.ReadAtBeat(); Assert.AreEqual(-1, m.On(Habit.LOOK)); double l = m.Lean(Habit.LOOK); m.Border(2); Assert.AreEqual(l, m.Lean(Habit.LOOK)); m.Border(3); Assert.Greater(m.Lean(Habit.LOOK), l); l = m.Lean(Habit.LOOK); m.Border(3); Assert.AreEqual(l, m.Lean(Habit.LOOK));
        }
        [Test] public void NothingShownIsNeutralAndTheAnswerStays() { var m = new Mind(Slots(2, Ver("hide", Habit.HIDE))); Assert.AreEqual(Mind.Neutral, m.Pick("1", 0)); Do(m, Habit.HIDE, 4); Assert.AreEqual(Mind.Neutral, m.Pick("1", 5)); Assert.AreEqual("hide", m.Pick("c2.02", 5)); Assert.AreEqual(Mind.Neutral, m.Pick("c9.99", 5)); m.AlwaysNeutral = true; Assert.AreEqual("hide", m.Pick("2", 9)); }
        [Test] public void AHabitIsBetrayedOnceInTenMinutes()
        {
            var m = new Mind(Slots(4, Ver("turn", Habit.HIDE, "turn"), Ver("care", Habit.CARE))); Do(m, Habit.HIDE, 9); Do(m, Habit.CARE, 3); Assert.AreEqual("turn", m.Pick("1", 0)); Assert.AreEqual("care", m.Pick("2", 60)); Assert.AreEqual("care", m.Pick("3", 120)); Assert.AreEqual("turn", m.Pick("4", 700));
        }
        [Test] public void AfterATurnAGift() { var m = new Mind(Slots(2, Ver("look", Habit.LOOK, "turn"), Ver("show", Habit.SHOW, "turn"), Ver("talk", Habit.TALK))); Do(m, Habit.LOOK, 9); Do(m, Habit.SHOW, 8); Do(m, Habit.TALK, 2); Assert.AreEqual("look", m.Pick("1", 0)); Assert.AreEqual("talk", m.Pick("2", 60)); }
        [Test] public void NobodySeesTheNightThroughOneHabit()
        {
            var m = new Mind(Slots(14, Ver("show", Habit.SHOW))); Do(m, Habit.SHOW, 20); var got = new List<string>(); for (int i = 1; i <= 14; i++) got.Add(m.Pick(i.ToString(), i * 60)); Assert.AreEqual(5, got.Count(x => x == "show")); for (int i = 2; i < 14; i++) Assert.IsFalse(got[i] == "show" && got[i - 1] == "show" && got[i - 2] == "show");
            m = new Mind(Slots(2, Ver("show", Habit.SHOW), Ver("hide", Habit.HIDE))); Do(m, Habit.SHOW, 9); Do(m, Habit.HIDE, 7); Assert.AreEqual("show", m.Pick("1", 0)); Assert.AreEqual("hide", m.Pick("2", 60), "almost as strong: a change");
        }
        [Test] public void ASecondNightIsAnotherOne()
        {
            var book = Slots(1, Ver("show", Habit.SHOW), Ver("hide", Habit.HIDE)); string Night(params string[] seen) { var m = new Mind(book) { Seen = seen }; Do(m, Habit.SHOW, 9); return m.Pick("1", 0); }
            Assert.AreEqual("show", Night()); Assert.AreEqual("neutral", Night("1:show")); Assert.AreEqual("hide", Night("1:show", "1:neutral")); Assert.AreEqual("show", Night("1:show", "1:neutral", "1:hide")); var a = new Mind(book); Do(a, Habit.SHOW, 10); var b = new Mind(book); b.StartFrom(a); Assert.AreEqual(3f / 6f, b.Lean(Habit.SHOW), 1e-5f);
        }
        [Test] public void TheScaresPeopleTellAreRarelyNeutral()
        {
            var b = Slots(2, Ver("show", Habit.SHOW), Ver("care", Habit.CARE)); b.Slots[1].Told = true; var m = new Mind(b); Do(m, Habit.SHOW, 3, 1); Do(m, Habit.CARE, 2, 1); Assert.AreEqual(0, m.On(Habit.SHOW)); Assert.AreEqual(Mind.Neutral, m.Pick("1", 0)); Assert.AreEqual("show", m.Pick("2", 0), "2/7 is weak, but it was shown three times");
            m = new Mind(b); Do(m, Habit.CARE, 1); Assert.AreEqual(Mind.Neutral, m.Pick("2", 0), "one act is one act");
        }
        [Test] public void TheBotSetsLeans() { var m = new Mind(new MindBook()); m.Force("LOOK=.6, HIDE=-.5"); Assert.AreEqual(1, m.On(Habit.LOOK)); Assert.AreEqual(-1, m.On(Habit.HIDE)); Assert.AreEqual(0f, m.Lean(Habit.TALK)); }
        [Test] public void TheFileOfTheHabitsFits()
        {
            var b = MindBook.Parse(System.IO.File.ReadAllText(Path.Combine(Application.streamingAssetsPath, "mind.json"))); Assert.AreEqual(14, b.Slots.Count); CollectionAssert.AreEqual(Enumerable.Range(1, 14).Select(i => i.ToString()), b.Slots.Select(s => s.Id)); int last = -1;
            foreach (var s in b.Slots) { Assert.AreSame(s, b.Of(Beats.Short(s.Beat))); int c = Beats.Chapter(s.Beat); Assert.GreaterOrEqual(c, last); last = c; CollectionAssert.AllItemsAreUnique(s.Versions.Select(v => v.Id)); foreach (var v in s.Versions) { Assert.AreEqual(v.Habit.ToString().ToLowerInvariant() + v.End, v.Id); Assert.IsTrue(v.Kind is "gift" or "turn", s.Id + v.Id); Assert.IsTrue(v.End is "+" or "-"); } }
            foreach (var s in b.Slots.Where(s => s.Told)) Assert.IsFalse(s.Versions.Any(v => v.Later), "people talk about slot " + s.Id + ": all of it is built first"); var r = b.Rules; Assert.Greater(r.On, r.Off); Assert.Less(r.ToldFrom, r.On); Assert.IsTrue(r.Fade > 0 && r.Fade < 1 && r.SecondRun > 0 && r.SecondRun < 1); Assert.AreEqual(1 / (1 + r.Weight), .25, 1e-9, "one act is no habit"); Assert.GreaterOrEqual(2 / (2 + r.Weight), r.On, "two are");
        }
        [Test] public void AVersionNobodyHasBuiltIsNotThere()
        {
            var b = Slots(2, Ver("show", Habit.SHOW), Ver("hide", Habit.HIDE)); b.Slots[0].Versions = new() { new() { Id = "show", Habit = Habit.SHOW, Later = true }, Ver("hide", Habit.HIDE) }; var m = new Mind(b); Do(m, Habit.SHOW, 9); Do(m, Habit.HIDE, 2); Assert.AreEqual("hide", m.Pick("1", 0)); Assert.AreEqual("show", m.Pick("2", 60));
            m = new Mind(b) { Seen = new[] { "1:hide", "1:neutral" } }; Do(m, Habit.SHOW, 9); Assert.AreEqual("neutral", m.Pick("1", 0), "nothing new is left, and what is not built is never shown");
        }
        [Test] public void WhatTheMenuFileKnowsAboutHabits()
        {
            var book = Slots(2, Ver("show", Habit.SHOW), Ver("hide", Habit.HIDE)); var meta = new FlagBag(); var first = new Mind(book); MindMemory.Begin(meta, first, null); Assert.IsNull(first.Seen); Assert.AreEqual(0f, first.Lean(Habit.SHOW)); Do(first, Habit.SHOW, 10); Assert.AreEqual("show", first.Pick("1", 0));
            MindMemory.Ended(meta, first); Assert.IsNull(MindMemory.Seen(meta), "going on from chapter 2 is the same night"); var second = new Mind(book); MindMemory.Begin(meta, second, null); Assert.AreEqual(3f / 6f, second.Lean(Habit.SHOW), 1e-5f); CollectionAssert.AreEquivalent(new[] { "1:show" }, second.Seen); second.ReadAtBeat(); Assert.AreEqual("neutral", second.Pick("1", 0));
            var third = new Mind(book); MindMemory.Begin(meta, third, second); CollectionAssert.AreEquivalent(new[] { "1:show", "1:neutral" }, third.Seen, "a run that was given up has been seen too"); var copy = new FlagBag(); copy.Load(meta.ToJson()); Assert.AreEqual(2, MindMemory.Seen(copy).Count);
        }
        [Test] public void WhatSaysNothingAboutHimIsNotRead()
        {
            Assert.IsFalse(MindGate.Open(7.9f, 999f, false)); Assert.IsFalse(MindGate.Open(99f, 89f, false)); Assert.IsFalse(MindGate.Open(99f, 999f, true)); Assert.IsTrue(MindGate.Open(8f, 90f, false));
            var m = new Mind(new MindBook()) { Reading = false }; Assert.IsFalse(m.Note(Habit.HIDE, true, "c2.05.a")); m.Reading = true; m.Away = true; Assert.IsFalse(m.Note(Habit.HIDE, true, "c2.05.a")); Assert.IsTrue(m.Note(Habit.OBEY, true, "c3.09.pose"), "standing still is what he was told"); m.Away = false; Assert.IsTrue(m.Note(Habit.HIDE, true, "c2.05.a"), "the chance was not used up");
        }
        [Test] public void AMindBookReads() { var b = MindBook.Parse(@"{ ""slots"": [ { ""id"": ""3"", ""beat"": ""c2.05"", ""versions"": [ { ""id"": ""hide-"", ""habit"": ""HIDE"", ""end"": ""-"", ""kind"": ""turn"" } ] } ] }"); var v = b.Of("c2.05").Versions[0]; Assert.AreEqual(-1, v.Sign); Assert.IsTrue(v.Turn); Assert.AreEqual(Habit.HIDE, v.Habit); }
        [Test] public void AloneEverybodyIsDanny() { Assert.AreEqual(CoopRole.Danny, Side.Role); Assert.AreEqual("a", Side.Pick("a", "b")); Assert.AreEqual("x", Side.Line("x")); }
    }
}
