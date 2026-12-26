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
            // two clips, every death, stare and catch loss at its maximum, all voicemails, Mom asked to come: Morning must stay possible
            var l = new SanityLedger(); void Vm(int n) => l.Apply("voicemail:vm" + n, 4, 2);
            Vm(1); Vm(2); l.Apply("clip:N01", 0, 2); l.Apply("story:c2.06", -5, 2); l.Apply("clip:N02", 0, 2);
            for (int i = 0; i < 12; i++) { l.Apply("death_peeky", 0, 3); l.Apply("death_mannequin", 0, 3); l.Apply("stare", 0, 3); }
            Vm(3); l.Apply("story:c3.10", -10, 3); Vm(4); l.Apply("story:c4.08", -10, 4); Vm(5); l.Apply("reply:mom", 10, 4); for (int i = 0; i < 3; i++) l.Apply("catch", 0, 5);
            Assert.GreaterOrEqual(l.Value, 60f); Assert.AreEqual(Endings.Morning, Endings.Resolve(new Endings.State { Sanity = l.Value, Clips = 2, AskedMom = true, Difficulty = Difficulty.Creator }));
        }
        [Test] public void SurvivesJson() { var l = new SanityLedger(); l.Apply("clip:N01", 0, 2); l.Apply("death_peeky", 0, 2); var c = SaveJson.Parse<SanityLedger>(SaveJson.Text(l)); Assert.AreEqual(l.Value, c.Value); Assert.AreEqual(1, c.Clips); Assert.AreEqual(2, c.Spent("death_peeky")); Assert.AreEqual(0, c.Apply("clip:N01", 0, 2)); }
    }

    public class BeatRuleTests
    {
        [TestCase("c3.10_tape_the_line", 3)] [TestCase("c0.01_cold_open", 0)] [TestCase("co1.01_who_goes_first", -1)] [TestCase("end.3_number_eight", -1)] [TestCase(null, -1)] public void Chapter(string b, int c) => Assert.AreEqual(c, Beats.Chapter(b));
        [Test] public void LostKeepsEverySecondCheckpointOfAChapter()
        {
            var kept = Beats.Checkpoints.Where(b => Beats.KeepsCheckpoint(b, Difficulty.Lost, GameMode.Story)).ToList();
            CollectionAssert.AreEqual(new[] { "c2.01", "c2.05", "c2.07", "c2.10" }, kept.Where(b => Beats.Chapter(b) == 2).Select(Beats.Short)); CollectionAssert.Contains(kept.Select(Beats.Short), "c5.01"); CollectionAssert.DoesNotContain(kept.Select(Beats.Short), "c5.02");
            Assert.IsTrue(Beats.Checkpoints.All(b => Beats.KeepsCheckpoint(b, Difficulty.Creator, GameMode.Story))); Assert.IsTrue(Beats.KeepsCheckpoint("c9.99_new", Difficulty.Lost, GameMode.Story));
        }
        [Test] public void EndingOrder()
        {
            var all = new Endings.State { Sanity = 80, Catches = 3, Tapes = 7, HandTaken = true, StoppedRecording = true, Clips = 9, AskedMom = true, Difficulty = Difficulty.Creator };
            Assert.AreEqual(Endings.NumberEight, Endings.Resolve(all)); all.Catches = 2; Assert.AreEqual(Endings.TakeHisHand, Endings.Resolve(all)); all.Tapes = 6; Assert.AreEqual(Endings.Viewer, Endings.Resolve(all)); all.StoppedRecording = false; Assert.AreEqual(Endings.Viral, Endings.Resolve(all));
            all.Clips = 6; Assert.AreEqual(Endings.Morning, Endings.Resolve(all)); all.Sanity = 59.9f; Assert.AreEqual(Endings.RedLight, Endings.Resolve(all)); all.Sanity = 0; Assert.AreEqual(Endings.NumberEight, Endings.Resolve(all));
        }
        [TestCase("end.3_number_eight", 3)] [TestCase("end.7", 7)] [TestCase("viral", 5)] [TestCase("8", 8)] [TestCase("nothing", 0)] public void EndingIndex(string id, int n) => Assert.AreEqual(n, Endings.Index(id));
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
        [Test] public void LostSkipsCheckpoints() { var r = Start(Difficulty.Lost); Assert.IsFalse(r.Save("c2.04_good_luck_doll")); Assert.AreEqual("c2.01_first_person", r.Checkpoint.Beat); Assert.IsTrue(r.Save("c2.05_bellamys_three_wires")); }
        [Test] public void NumberEightGoesBackToTheCrankWithoutCatches()
        {
            var r = Start(); r.Save("c5.01_the_crank"); r.Flags.Set("catches", 3); r.Flags.Set("tapes", 5); r.Save("c5.05_eight_plinths"); var d = r.AfterEnding(Endings.NumberEight);
            Assert.AreEqual("c5.01_the_crank", d.Beat); var c = new RunState(); c.Load(d); Assert.AreEqual(0, c.Flags.Get("catches", -1)); Assert.AreEqual(5, c.Flags.Get("tapes", 0)); Assert.AreEqual("c5.05_eight_plinths", r.AfterEnding(Endings.RedLight).Beat);
        }
        [Test] public void DinnerGoesBackToTheCallOnlyWhenItHappened() { var r = Start(); r.Save("c1.01_intro_takes"); Assert.AreEqual("c1.01_intro_takes", r.AfterEnding(Endings.Dinner).Beat); r.Save("c1.07_dinners_ready"); Assert.AreEqual("c1.07_dinners_ready", r.AfterEnding(Endings.Dinner).Beat); }
        [Test] public void LostRemembersTheWayBackAfterAnEarlyEnding() { var r = Start(Difficulty.Lost); r.Save("c1.07_dinners_ready"); var d = r.AfterEnding(Endings.Dinner); Assert.AreEqual("c1.07_dinners_ready", d.Beat); var c = new RunState(); c.Load(SaveData.FromText(r.Checkpoint.ToText())); Assert.AreEqual("c1.07_dinners_ready", c.AfterEnding(Endings.Dinner).Beat, "also from the file"); }
        [Test] public void BranchesSurviveTheFile() { var r = Start(); r.Save("c5.01_the_crank"); r.Save("c5.05_eight_plinths"); var c = new RunState(); c.Load(SaveData.FromText(r.Checkpoint.ToText())); Assert.AreEqual("c5.01_the_crank", c.AfterEnding(Endings.NumberEight).Beat); }
    }
}
