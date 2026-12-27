using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
namespace OneWatching.Tests
{
    public class HerQuestionsTests
    {
        const string A = "c2_01_chat_01", B = "c2_07_chat_01", C = "c2_09_chat_01", D = "c3_07_chat_01", E = "c3_11_chat_01"; static void Run(QuestionBook b, float seconds, bool quiet = true, bool shown = false) { for (float t = 0; t < seconds; t += .25f) b.Tick(.25f, quiet, shown); }
        static QuestionBook Asked(params string[] ids) { var b = new QuestionBook(); foreach (var i in ids) { b.Passes(true); Assert.IsTrue(b.Ask(i)); b.Sent(i); } return b; }
        [Test] public void TheBeatOfAQuestion() { Assert.AreEqual("c2.07", QuestionBook.BeatOf(B)); Assert.AreEqual("co4.04", QuestionBook.BeatOf("co4_04_chat_01")); Assert.AreEqual("", QuestionBook.BeatOf(null)); }
        [Test] public void TwentySecondsThenOnceMoreWhenItIsQuiet()
        {
            var b = Asked(A); Assert.IsTrue(b.Open); Assert.AreEqual(A, b.Stands.Id); Run(b, 19f); Assert.IsTrue(b.Open); Run(b, 2f); Assert.IsNull(b.Stands); Run(b, 60f, quiet: false); Assert.IsNull(b.Stands, "something is near"); Run(b, .5f); Assert.AreEqual(A, b.Stands.Id); Assert.IsFalse(b.Open, "she may write over it"); Run(b, 900f); Assert.AreEqual(A, b.Stands.Id, "it stays until she writes again");
        }
        [Test] public void AHandThatIsBusyGetsMoreTime() { var b = Asked(A); Run(b, 30f, shown: true); Assert.IsTrue(b.Open); Run(b, 11f, shown: true); Assert.IsFalse(b.Open); }
        [Test] public void AfterTheSecondTimeHisThumbAnswers()
        {
            var b = Asked(A); Run(b, 40f); Assert.AreEqual(A, b.Passes(false).Id); Assert.AreEqual(1, b.Thumbs); Assert.IsNull(b.Stands); Assert.IsNull(b.Passes(true)); Assert.IsFalse(b.Ask(A), "nothing is left to ask"); Assert.IsTrue(b.Answer(A), "the roof can still have it"); Assert.IsFalse(b.Answer(A)); Assert.AreEqual(0, b.Thumbs);
        }
        [Test] public void AMessageDoesNotEndAQuestionThatHasNotComeBackYet() { var b = Asked(A); Run(b, 22f, quiet: false); Assert.IsNull(b.Passes(false)); Run(b, 10f); Assert.AreEqual(A, b.Stands.Id); b = Asked(A); Run(b, 22f, quiet: false); var gone = b.Passes(true); Assert.AreEqual(A, gone.Id, "but a new question does"); Assert.IsFalse(gone.Calm, "he never had a quiet moment for it"); }
        [Test] public void TheRoofHasTheLastThree()
        {
            var b = Asked(A, B, C, D, E); CollectionAssert.AreEqual(new[] { C, D, E }, b.Roof().Select(q => q.Id)); b.Answer(D); CollectionAssert.AreEqual(new[] { B, C, E }, b.Roof().Select(q => q.Id)); foreach (var i in new[] { A, B, C, E }) b.Answer(i); Assert.AreEqual(0, b.Roof().Count, "she had no question left");
            b = Asked(A); b.Ask(B); CollectionAssert.AreEqual(new[] { A, B }, b.Roof().Select(q => q.Id), "one that never got through is there too"); b.Broken("mom_vm3"); Assert.AreEqual(2, b.Roof().Count);
        }
        [Test] public void AStoppedVoicemailComesBackOnceWithoutHisThumb() { var b = new QuestionBook(); b.Broken("mom_vm3"); Run(b, 10f); Assert.AreEqual("mom_vm3", b.Stands.Id); Assert.IsNull(b.Passes(false)); Assert.IsNull(b.Stands); Assert.AreEqual(1, b.Thumbs); b.Broken("mom_vm3"); Run(b, 60f); Assert.IsNull(b.Stands); }
        [Test] public void DeathPutsItBackToTheSecondChance()
        {
            var b = SaveJson.Parse<QuestionBook>(SaveJson.Text(Asked(A, B))); b.Reload(x => x == "c2.01"); Assert.IsNull(b.Stands); Run(b, 60f); Assert.IsNull(b.Stands, "c2.07 lies ahead again: she has not asked yet"); Assert.IsTrue(b.Ask(B)); b.Sent(B); Assert.IsFalse(b.Open); Run(b, 9f); Assert.AreEqual(B, b.Stands.Id); Assert.IsFalse(b.Ask(B), "asked twice in one scene");
            b = Asked(A); b.Ask(B); b.Reload(x => x == "c2.01"); CollectionAssert.IsEmpty(b.Queued()); Assert.IsTrue(b.Ask(B)); b.Sent(B); Assert.IsTrue(b.Open, "never seen: from the beginning"); b = Asked(A); b.Ask(B); b.Reload(x => true); CollectionAssert.AreEqual(new[] { B }, b.Queued(), "on its way when he saved");
            b = Asked(A); b.Answer(A); b.Reload(x => false); Assert.IsFalse(b.Ask(A)); Assert.IsNull(b.Stands);
        }
    }

    public class HerQueueTests
    {
        static MomClock Clock(float voice = -9999f) { var c = new MomClock(); c.Voice(voice); return c; } static string Go(MomQueue q, float now, MomClock c, bool open = false, bool stands = false, bool voice = false) { var n = q.Next(now, c, open, stands, voice); if (n == null) return null; q.Sent(n.Value.id, now); return n.Value.id; }
        [Test] public void NothingWithinAMinuteOfHerVoice() { var q = new MomQueue(); var c = Clock(100f); q.Add("a", MomQueue.Kind.Story, 110f); Assert.IsNull(Go(q, 159f, c)); Assert.AreEqual("a", Go(q, 161f, c)); q.Add("b", MomQueue.Kind.Story, 110f); c.Known = true; Assert.AreEqual("b", Go(q, 162f, c), "he knows"); }
        [Test] public void FortySecondsBetweenTwoQuestions()
        {
            var q = new MomQueue(); var c = Clock(); q.Add("one", MomQueue.Kind.Question, 0f); q.Add("two", MomQueue.Kind.Question, 0f); q.Add("then", MomQueue.Kind.Story, 0f); Assert.AreEqual("one", Go(q, 1f, c)); Assert.IsNull(Go(q, 20f, c, open: true)); Assert.IsNull(Go(q, 40f, c), "and what comes after it does not overtake"); Assert.AreEqual("two", Go(q, 41f, c)); Assert.IsNull(Go(q, 45f, c, open: true)); Assert.AreEqual("then", Go(q, 62f, c)); Assert.AreEqual(0, q.Count);
        }
        [Test] public void WhatSheAnswersGoesFirst() { var q = new MomQueue(); var c = Clock(); q.Add("story", MomQueue.Kind.Story, 0f); q.Add("back", MomQueue.Kind.Reply, 14f); Assert.IsNull(Go(q, 10f, c)); Assert.AreEqual("back", Go(q, 14f, c)); Assert.AreEqual("story", Go(q, 15f, c)); }
        [Test] public void SmallTalkWaitsBehindTheStoryAndIsDropped()
        {
            var q = new MomQueue(); var c = Clock(); q.Add("warn", MomQueue.Kind.Habit, 0f, 30f); q.Add("soon", MomQueue.Kind.Story, 12f); Assert.IsNull(Go(q, 5f, c)); Assert.AreEqual("soon", Go(q, 12f, c)); Assert.IsNull(Go(q, 13f, c, stands: true), "not over a question"); Assert.AreEqual("warn", Go(q, 14f, c)); q.Add("late", MomQueue.Kind.Habit, 0f, 30f); Assert.IsNull(Go(q, 31f, c)); Assert.AreEqual(0, q.Count);
        }
        [Test] public void HerVoiceHasTheNextTurn() { var q = new MomQueue(); var c = Clock(); q.Add("a", MomQueue.Kind.Story, 0f); Assert.IsNull(Go(q, 5f, c, voice: true)); Assert.AreEqual("a", Go(q, 6f, c)); q.Add("b", MomQueue.Kind.Story, 0f); q.Hold(9f); Assert.IsNull(Go(q, 8f, c)); Assert.AreEqual("b", Go(q, 9f, c)); }
        /// <summary>A whole night of her voice and messages in random order: never nearer than a minute, and no question is lost.</summary>
        [Test] public void ANightOfBoth([NUnit.Framework.Range(1, 12)] int seed)
        {
            var rng = new System.Random(seed); var q = new MomQueue(); var b = new QuestionBook(); var c = new MomClock(); var sent = new List<string>(); int asked = 0, voices = 0; float voiceEnd = -999f, lastChat = -999f, lastQuestion = -999f; bool wants = false;
            for (float t = 0; t < 7200f; t += .5f)
            {
                if (rng.Next(900) == 0 && asked < 8) { string id = $"c{asked + 2}_01_chat_01"; asked++; b.Ask(id); q.Add(id, MomQueue.Kind.Question, t); } if (rng.Next(700) == 0) q.Add("s" + t, MomQueue.Kind.Story, t); if (rng.Next(1500) == 0) wants = true; b.Tick(.5f, rng.Next(3) > 0);
                if (wants && t > voiceEnd && c.UntilVoice(t) <= 0f) { wants = false; voices++; Assert.GreaterOrEqual(t - lastChat, 59.9f); voiceEnd = t + 6f; c.Voice(voiceEnd); }
                if (t > voiceEnd && q.Next(t, c, b.Open, b.Stands != null, wants) is { } n) { Assert.GreaterOrEqual(t - voiceEnd, 59.9f); Assert.IsFalse(b.Open); if (b.Passes(n.kind == MomQueue.Kind.Question) != null) { q.Hold(t + 2f); continue; } if (n.kind == MomQueue.Kind.Question) { Assert.GreaterOrEqual(t - lastQuestion, 40f); lastQuestion = t; } q.Sent(n.id, t); b.Sent(n.id); sent.Add(n.id); c.Chat(t); lastChat = t; }
            }
            Assert.Greater(voices, 1); Assert.AreEqual(asked, sent.Count(x => x[0] == 'c') + b.Queued().Count);
        }
    }

    public class RoofAndPlinthTests
    {
        static string Write(string text) { var b = new System.Text.StringBuilder(); var sent = new List<string>(); foreach (var s in RoofText.Steps(text, "can you come get me", "lights", "can you co", "im fine go to bed")) { b.Length -= Math.Min(b.Length, s.Delete); b.Append(s.Text); if (s.Send) { sent.Add(b.ToString()); b.Clear(); } } Assert.AreEqual(0, b.Length, "nothing is left unsent"); return string.Join("|", sent); }
        [Test] public void WhatHisThumbsWrite() { Assert.AreEqual("can you come get me|lights", Write("stage")); Assert.AreEqual("can you come get me", Write("come")); Assert.AreEqual("im fine go to bed", Write("fine")); Assert.Greater(RoofText.Sanity("come"), 0f); Assert.Less(RoofText.Sanity("stage"), 0f); }
        [Test] public void EveryTextOfTheFileIsWritten() { var b = EndingBook.Parse(File.ReadAllText(Path.Combine(Application.streamingAssetsPath, "endings.json"))); foreach (var t in b.Texts) CollectionAssert.Contains(new[] { RoofText.Stage, RoofText.Come, RoofText.Fine }, t.Id); Assert.AreEqual(PlinthMeter.Cues[^1], b.Variables["plinth_seconds"].Max.Value, "the last cue is the end"); }

        [Test] public void EveryClipThatCountsHasItsFilmSpot() { var b = EndingBook.Parse(File.ReadAllText(Path.Combine(Application.streamingAssetsPath, "endings.json"))); foreach (var beat in b.Counts[NightCounters.Clips]) Assert.IsTrue(StoryTables.Clips.Any(c => c.Beat == beat), beat); }

        static PlinthMeter.Is Stand(PlinthMeter m, float seconds, float push = 0f, bool eyes = false, bool stopped = false, List<int> cues = null) { for (float t = 0; t < seconds; t += .1f) { var r = m.Tick(.1f, stopped, push, eyes, false); if (r == PlinthMeter.Is.Beat) cues?.Add(m.Cue); else if (r != PlinthMeter.Is.Standing) return r; } return PlinthMeter.Is.Standing; }
        [Test] public void WhoStaysAndIsThereStays() { var m = new PlinthMeter(30f, false); var cues = new List<int>(); Assert.AreEqual(PlinthMeter.Is.Standing, Stand(m, 20f, cues: cues)); Stand(m, 1f, eyes: true, cues: cues); Assert.AreEqual(PlinthMeter.Is.Stays, Stand(m, 12f, cues: cues)); CollectionAssert.AreEqual(new[] { 0, 1, 2 }, cues); Assert.IsTrue(m.Input); }
        [Test] public void WhoHasLeftTheRoomDoesNotEndHere() { Assert.AreEqual(PlinthMeter.Is.Gone, Stand(new PlinthMeter(30f, false), 40f)); var m = new PlinthMeter(30f, false); Stand(m, 1f, eyes: true); Assert.AreEqual(PlinthMeter.Is.Gone, Stand(m, 40f), "one look at the beginning is not enough"); m = new PlinthMeter(30f, false); Stand(m, 25f); Stand(m, .2f, eyes: true); Assert.AreEqual(PlinthMeter.Is.Gone, Stand(m, 10f), "a nudge is no look"); }
        [Test] public void OnlyAStepOnPurposeStepsDown() { var m = new PlinthMeter(30f, false); Assert.AreEqual(PlinthMeter.Is.Standing, Stand(m, 5f, push: 1f), "the key was down before the light went out"); Stand(m, 1f, push: .4f); Assert.AreEqual(PlinthMeter.Is.Down, Stand(m, 1f, push: 1f)); }
        [Test] public void WhoNeverRefusedFindsHisLegsSlow() { var m = new PlinthMeter(30f, true); Stand(m, 5f); Assert.AreEqual(PlinthMeter.Is.Stuck, Stand(m, .2f, push: 1f)); Assert.AreEqual(PlinthMeter.Is.Standing, Stand(m, .8f)); Assert.AreEqual(PlinthMeter.Is.Down, Stand(m, .4f)); }
        [Test] public void PauseStopsTheCount() { var m = new PlinthMeter(30f, false); Stand(m, 10f); Assert.AreEqual(PlinthMeter.Is.Standing, Stand(m, 60f, push: 1f, stopped: true)); Assert.AreEqual(10f, m.Seconds, .11f); }
    }
}
