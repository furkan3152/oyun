using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
namespace OneWatching.Tests
{
    public class SanityLedgerTests
    {
        [Test] public void ClipsCostThreeTwiceThenFive() { var l = new SanityLedger(); foreach (var i in Enumerable.Range(1, 4)) l.Apply("clip:N0" + i, 0, 2); Assert.AreEqual(100 - 3 - 3 - 5 - 5, l.Value); Assert.AreEqual(4, l.Clips); }
        [Test] public void SameClipCountsOnce() { var l = new SanityLedger(); l.Apply("clip:N01", 0, 2); Assert.AreEqual(0, l.Apply("clip:N01", 0, 2)); Assert.AreEqual(97, l.Value); }
        [Test] public void DeathLossesAreCappedAndOnlyInTheNightChapters()
        {
            var l = new SanityLedger(); l.Apply("death_peeky", -2, 1); Assert.AreEqual(100, l.Value);
            for (int i = 0; i < 20; i++) { l.Apply("death_peeky", -2, 2); l.Apply("death_mannequin", -1, 3); } Assert.AreEqual(85, l.Value);
            l.Apply("death_peeky", -2, 5); Assert.AreEqual(85, l.Value); for (int i = 0; i < 5; i++) l.Apply("catch", 0, 5); Assert.AreEqual(79, l.Value);
        }
        [Test] public void BreathingIsFivePerChapter() { var l = new SanityLedger { Value = 50 }; for (int i = 0; i < 9; i++) { l.Apply("breath", 1, 2); l.Apply("breath", 1, 3); l.Apply("breath", 1, 1); } Assert.AreEqual(60, l.Value); }
        [Test] public void UnknownReasonsUseTheirDelta() { var l = new SanityLedger(); Assert.AreEqual(-7, l.Apply("chapel", -7, 3)); }
        [Test] public void FairnessCheckOfTheBeatSheet()
        {
            // two clips, every death, stare and catch loss at its maximum, all voicemails, Mom asked to come: he must still be himself in the morning
            var l = new SanityLedger(); void Vm(int n) => l.Apply("voicemail:vm" + n, 4, 2);
            Vm(1); Vm(2); l.Apply("clip:N01", 0, 2); l.Apply("story:c2.06", -5, 2); l.Apply("clip:N02", 0, 2);
            for (int i = 0; i < 12; i++) { l.Apply("death_peeky", 0, 3); l.Apply("death_mannequin", 0, 3); l.Apply("stare", 0, 3); }
            Vm(3); l.Apply("story:c3.10", -10, 3); Vm(4); l.Apply("story:c4.08", -10, 4); Vm(5); l.Apply("reply:mom", 10, 4); for (int i = 0; i < 3; i++) l.Apply("catch", 0, 5);
            Assert.GreaterOrEqual(l.Value, 60f);
        }
        [Test] public void SurvivesJson() { var l = new SanityLedger(); l.Apply("clip:N01", 0, 2); l.Apply("death_peeky", 0, 2); var c = SaveJson.Parse<SanityLedger>(SaveJson.Text(l)); Assert.AreEqual(l.Value, c.Value); Assert.AreEqual(1, c.Clips); Assert.AreEqual(2, c.Spent("death_peeky")); Assert.AreEqual(0, c.Apply("clip:N01", 0, 2)); }
    }

    public class BeatRuleTests
    {
        [TestCase("c3.10_tape_the_line", 3)] [TestCase("c0.01_cold_open", 0)] [TestCase("co1.01_who_goes_first", -1)] [TestCase("end.3_number_eight", -1)] [TestCase(null, -1)] public void Chapter(string b, int c) => Assert.AreEqual(c, Beats.Chapter(b));
        [Test] public void LostKeepsEverySecondCheckpointOfAChapter()
        {
            var kept = Beats.Checkpoints.Where(b => Beats.KeepsCheckpoint(b, Difficulty.Lost, GameMode.Story)).ToList();
            CollectionAssert.AreEqual(new[] { "c2.01", "c2.04", "c2.06", "c2.07", "c2.09" }, kept.Where(b => Beats.Chapter(b) == 2).Select(Beats.Short)); foreach (var b in new[] { "c5.21", "c5.02", "c5.05", "co1.01", "co3.05" }) CollectionAssert.Contains(kept.Select(Beats.Short), b); CollectionAssert.DoesNotContain(kept.Select(Beats.Short), "c5.01");
            Assert.IsTrue(Beats.Checkpoints.All(b => Beats.KeepsCheckpoint(b, Difficulty.Creator, GameMode.Story))); Assert.IsTrue(Beats.KeepsCheckpoint("c9.99_new", Difficulty.Lost, GameMode.Story));
        }
        [Test] public void TheOrderOfPlayIsNotTheOrderOfTheNumbers() { int O(string b) => Beats.Order(b); Assert.Less(O("c2.21"), O("c2.04")); Assert.Less(O("c2.22"), O("c2.07")); Assert.Less(O("c4.21"), O("c4.07")); Assert.Less(O("c4.25"), O("c4.09")); Assert.Less(O("c5.21_last_round"), O("c5.01")); Assert.AreEqual(int.MaxValue, O("c3.04")); CollectionAssert.AllItemsAreUnique(Beats.Checkpoints.Select(Beats.Short)); }
        [TestCase("end.3_number_eight", 3)] [TestCase("end.7", 7)] [TestCase("end.6_morning", 6)] [TestCase("end.1_dinner", 0)] [TestCase("end.2_closet", 0)] [TestCase("end.8_viewer", 0)] [TestCase("c5.05", 0)] [TestCase(null, 0)] public void EndingIndex(string id, int n) => Assert.AreEqual(n, Endings.Index(id));
        [Test] public void TheMenuFileOfOlderVersions()
        {
            FlagBag Old(int last, params int[] seen) { var m = new FlagBag(); m.Set("endings", new List<int>(seen)); m.Set("ending_last", last); m.Set("zero_watching", last == 8); EndingLog.Upgrade(m); return m; }
            var a = Old(8, 1, 6, 8, 3); CollectionAssert.AreEqual(new[] { Endings.Morning, Endings.NumberEight }, EndingLog.Seen(a)); Assert.AreEqual(0, a.Get("ending_last", 0)); Assert.IsFalse(a.Get("zero_watching", true)); Assert.IsFalse(a.Has("endings")); Assert.IsTrue(EndingLog.Has(a, "end.3")); Assert.IsFalse(EndingLog.Has(a, "end.5"));
            var b = Old(6, 6); Assert.AreEqual(6, b.Get("ending_last", 0)); Assert.IsTrue(b.Get("zero_watching", false)); EndingLog.Upgrade(b); Assert.AreEqual(1, EndingLog.Seen(b).Count); var c = new FlagBag(); EndingLog.Upgrade(c); Assert.AreEqual(0, EndingLog.Seen(c).Count);
        }
        [Test] public void AnEndingLeavesATraceSupperDoesNot()
        {
            var m = new FlagBag(); Assert.IsFalse(EndingLog.Add(m, "end.1_dinner", 900f, GameMode.Story, "")); Assert.AreEqual(0, m.Get("playthroughs", 0)); Assert.IsFalse(m.Has("best_story"));
            Assert.IsTrue(EndingLog.Add(m, "end.6", 9000f, GameMode.Story, "clips_night=1")); Assert.IsTrue(m.Get("zero_watching", false)); Assert.IsTrue(EndingLog.Add(m, Endings.RedLight, 9500f, GameMode.Story, "x")); Assert.IsTrue(EndingLog.Add(m, Endings.Morning, 8000f, GameMode.Speedrun, "y")); m.Set("zero_watching", false);
            CollectionAssert.AreEqual(new[] { Endings.Morning, Endings.RedLight }, EndingLog.Seen(m)); Assert.AreEqual(2, m.Get("playthroughs", 0), "against the clock it is no night of the story"); Assert.AreEqual(2, m.Get("ending_count_6", 0)); Assert.AreEqual(9000f, m.Get("best_story", 0f)); Assert.AreEqual(8000f, m.Get("best_speedrun", 0f)); Assert.AreEqual(13, NgPlus.PageViews(m.Get("playthroughs", 0)));
            for (int i = 0; i < 60; i++) EndingLog.Add(m, Endings.Viral, 1f, GameMode.Story, i.ToString()); var n = m.Get("nights", new List<string>()); Assert.AreEqual(EndingLog.KeepNights, n.Count); Assert.AreEqual("end.5_viral 59", n[^1]);
        }
        [Test] public void DeathRules()
        {
            var d = new DeathLog(); d.Add("peeky", "c2.06", "bellamys"); Assert.AreEqual(0f, DeathLog.KillSeconds(d.ByPeeky)); Assert.IsFalse(d.SendTranscript("peeky")); d.Add("peeky_hug", "c2.06", "bellamys");
            Assert.IsTrue(d.SendDontLook("bellamys")); Assert.IsTrue(d.SendTranscript("peeky")); Assert.AreEqual(1f, d.Ease("c2.06", Difficulty.Creator, GameMode.Story)); d.Add("mannequin", "c2.06", "arcade"); Assert.AreEqual(.85f, d.Ease("c2.06", Difficulty.Creator, GameMode.Story)); Assert.AreEqual(1f, d.Ease("c2.06", Difficulty.Lost, GameMode.Story));
            Assert.AreEqual(1.5f, DeathLog.KillSeconds(2)); Assert.AreEqual(-1f, DeathLog.KillSeconds(3));
        }
        [Test] public void StareNeedsThreeSecondsAndSurvival()
        {
            var m = new StareMeter(); int n = 0; void T(bool l, float s) { for (float t = 0; t < s; t += .1f) if (m.Tick(l, .1f)) n++; }
            T(true, 2f); T(false, 10f); Assert.AreEqual(0, n); T(true, 1.8f); T(false, .2f); T(true, 1.8f); T(false, 10f); Assert.AreEqual(1, n); T(false, 30f); Assert.AreEqual(1, n); Assert.AreEqual(5.6f, m.Total, .25f); T(false, 10f); Assert.AreEqual(0f, m.Total);
        }
        [Test] public void PageViews() { Assert.AreEqual(11, NgPlus.PageViews(0)); Assert.AreEqual(12, NgPlus.PageViews(1)); Assert.AreEqual(2, NgPlus.UniqueViewers(1)); }
    }

    public class RunStateTests
    {
        static RunState Start(Difficulty d = Difficulty.Creator) { var r = new RunState { Difficulty = d }; r.Save("c2.01_first_person"); return r; }
        [TestCase("tape_3", true)] [TestCase("tapes", true)] [TestCase("clips_night", true)] [TestCase("catches", true)] [TestCase("reply_mom", true)] [TestCase("doll_D04", true)] [TestCase("voicemail_2", true)] [TestCase("panel_bellamys", false)] [TestCase("tapeworm", false)] [TestCase("door_note", false)] [TestCase("live_count", false)]
        public void LastingKeys(string key, bool keeps) => Assert.AreEqual(keeps, new RunState().Keeps(key));
        [Test] public void DeathKeepsLastingThingsAndRewindsTheRest()
        {
            var r = Start(); r.Flags.Set("panel_arcade", true); r.Flags.Set("tapes", new List<string> { "T3" }); r.Items["fuse"] = 2; r.Items["doll_D03"] = 1; r.Sanity.Apply("clip:N01", 0, 2); r.Views = 40000; r.Deaths.Add("peeky", "c2.01_first_person", "arcade"); r.Keep("saw_lamp"); r.Flags.Set("saw_lamp", 1);
            r.Rewind(); Assert.IsFalse(r.Flags.Get("panel_arcade", false)); CollectionAssert.AreEqual(new[] { "T3" }, r.Flags.Get<List<string>>("tapes")); Assert.IsFalse(r.Items.ContainsKey("fuse")); Assert.AreEqual(1, r.Items["doll_D03"]); Assert.AreEqual(97, r.Sanity.Value); Assert.AreEqual(40000, r.Views); Assert.AreEqual(1, r.Deaths.Total); Assert.AreEqual(1, r.Flags.Get("saw_lamp", 0));
            r.Rewind(); Assert.AreEqual(1, r.Flags.Get("saw_lamp", 0), "still kept after a second death");
        }
        [Test] public void SnapshotIsNotAffectedByLaterListChanges() { var r = Start(); var l = new List<int> { 1 }; r.Flags.Set("order", l); r.Save("c2.04_good_luck_doll"); l.Add(2); r.Rewind(); Assert.AreEqual(1, r.Flags.Get<List<int>>("order").Count); }
        [Test] public void LostSkipsCheckpoints() { var r = Start(Difficulty.Lost); Assert.IsFalse(r.Save("c2.21_get_your_bag")); Assert.AreEqual("c2.01_first_person", r.Checkpoint.Beat); Assert.IsTrue(r.Save("c2.04_good_luck_doll")); }
        [Test] public void WhoStopsInTheMiddleOfALongSceneKeepsHowFarHeCame()
        {
            var r = Start(); r.Save("c5.02_the_loop"); r.Flags.Set("loop_gates", 7); r.Keep("loop_gates"); r.Flags.Set("cone_down", true); r.Items["fuse"] = 1; var before = SaveData.FromText(r.Checkpoint.ToText()); Assert.IsNull(before.Flags["loop_gates"], "until now only a death wrote it");
            Assert.IsTrue(r.Remember()); Assert.AreEqual("c5.02_the_loop", r.Checkpoint.Beat); Assert.IsTrue(r.Flags.Get("cone_down", false), "the scene goes on as it was"); Assert.AreEqual(1, r.Items["fuse"]); var c = new RunState(); c.Load(SaveData.FromText(r.Checkpoint.ToText())); Assert.AreEqual(7, c.Flags.Get("loop_gates", 0)); Assert.IsFalse(c.Flags.Has("cone_down")); Assert.IsFalse(c.Items.ContainsKey("fuse")); Assert.IsFalse(new RunState().Remember());
        }
        [Test] public void FromWhere()
        {
            var r = new RunState { Difficulty = Difficulty.Lost }; r.Save("c1.01_intro_takes"); r.Night.Night.Once(NightCounters.Answers, "c1.07"); r.Save("c2.01_first_person"); r.Save("c2.04_good_luck_doll"); r.Night.Night.Once(NightCounters.Clips, "c3.02"); r.Night.Mind.Note(Habit.SHOW, true, "c3.02.film"); r.Items["doll"] = 1; r.Save("c4.01_night_lock"); r.Flags.Set("night_text", "fine"); r.Save("c5.21_last_round"); r.Save("c5.05_eight_plinths");
            var d = SaveData.FromText(r.AfterEnding(Endings.RedLight).ToText()); Assert.AreEqual(Endings.RedLight, d.Ended); Assert.AreEqual("c5.05_eight_plinths", d.Beat); CollectionAssert.AreEqual(new[] { "c1.01_intro_takes", "c2.01_first_person", "c4.01_night_lock", "c5.21_last_round" }, d.ChapterStarts());
            var c = new RunState(); c.Load(d.From("c2.01")); Assert.AreEqual("c2.01_first_person", c.Beat); Assert.IsNull(c.Checkpoint.Ended); Assert.AreEqual(1, c.Night.Night.Count(NightCounters.Answers)); Assert.AreEqual(0, c.Night.Night.Count(NightCounters.Clips)); Assert.AreEqual(0f, c.Night.Mind.Lean(Habit.SHOW)); Assert.IsFalse(c.Flags.Has("night_text")); Assert.IsFalse(c.Items.ContainsKey("doll"));
            CollectionAssert.AreEqual(new[] { "c1.01_intro_takes", "c2.01_first_person" }, c.Checkpoint.ChapterStarts()); c.Night.Night.Once(NightCounters.Answers, "c3.01"); c.Save("c4.01_night_lock"); c.Save("c5.21_last_round"); var e = c.AfterEnding(Endings.Morning); Assert.AreEqual(4, e.ChapterStarts().Count); var f = new RunState(); f.Load(e.From("c4.01")); Assert.AreEqual(2, f.Night.Night.Count(NightCounters.Answers), "chapter 4 of the new way"); Assert.IsNull(d.From("c3.01")); Assert.IsNull(d.From("end.3"));
        }
        /// <summary>Whoever stops during the credits or the officers has his ending already: he goes on behind it. A catch, a flag or an item of the last scene does not come with him, what was kept does.</summary>
        [Test] public void WhoStopsBehindTheLastPictureGoesOnThere()
        {
            var r = Start(); r.Save("c5.07_the_door"); r.Save(Endings.Morning); Assert.AreEqual(Endings.Morning, r.Checkpoint.Beat, "the ending itself is a place to go on from"); r.Flags.Set("morning_stopped", true); r.Keep("morning_stopped"); r.Flags.Set("chain_cut", true);
            var d = SaveData.FromText(r.AfterEnding(Endings.Morning).ToText()); Assert.AreEqual(1, d.After); Assert.AreEqual(Endings.Morning, d.Beat); Assert.AreEqual(Endings.Morning, (string)d.Flags["ending"]); var c = new RunState(); c.Load(d); Assert.IsTrue(c.Flags.Get("morning_stopped", false), "the officers talk about it"); Assert.IsFalse(c.Flags.Has("chain_cut"));
            var again = SaveData.FromText(c.AfterEnding(Endings.Morning).ToText()); Assert.AreEqual(Endings.Morning, again.Ended); Assert.IsTrue((bool)again.Flags["morning_stopped"]); Assert.AreEqual(0, new SaveData().After, "older files know nothing of it");
            var two = new RunState { Mode = GameMode.Coop }; two.Save("co3.05_out_there_in_there"); Assert.AreEqual(0, two.AfterEnding(Endings.Morning).After, "two go back to where they parted");
        }
        [Test] public void AChapterStaysAsItWasThenThroughDeaths() { var r = Start(); r.Night.Night.Once(NightCounters.Answers, "c2.01"); r.Rewind(); r.Save("c2.01_first_person"); Assert.AreEqual(1, r.Night.Night.Count(NightCounters.Answers)); var c = new RunState(); c.Load(r.AfterEnding(Endings.Viral).From("c2.01")); Assert.AreEqual(0, c.Night.Night.Count(NightCounters.Answers)); }
        [Test] public void AStepBackIsSavedOnEveryDifficulty() { var r = Start(Difficulty.Lost); r.Save("c1.01_intro_takes"); r.Flags.Set("supper_back", true); string skipped = Beats.Checkpoints.First(b => Beats.Chapter(b) == 1 && !Beats.KeepsCheckpoint(b, Difficulty.Lost, GameMode.Story)); /* which ones Lost leaves out changes with every place that is added */ Assert.IsFalse(r.Save(skipped)); Assert.IsTrue(r.Save(skipped, true)); r.Rewind(); Assert.IsTrue(r.Flags.Get("supper_back", false)); }
    }
}
