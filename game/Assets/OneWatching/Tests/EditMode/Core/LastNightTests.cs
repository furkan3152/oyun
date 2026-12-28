using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
namespace OneWatching.Tests
{
    /// <summary>The third stretch of the night for two in plain rules: his hand, the round of the beds, the chair, the jack, the steel, the three endings and the tape.</summary>
    public sealed class LastNightTests
    {
        const float Dt = 1f / 30f; static int Run(float seconds, Action what) { int n = Mathf.RoundToInt(seconds / Dt); for (int i = 0; i < n; i++) what(); return n; }

        [Test] public void HisHandWantsANewPressAndCanBeLetGoOf()
        {
            var h = new FreshHold(2f); var all = HoldCue.None; Run(4f, () => all |= h.Tick(Dt, true, true, false)); Assert.AreEqual(HoldCue.None, all, "a press that was still on the crank takes no hand");
            h.Tick(Dt, true, false, false); Run(1.2f, () => all |= h.Tick(Dt, true, true, false)); Assert.AreEqual(HoldCue.Closes, all); Assert.AreEqual(HoldCue.Let, h.Tick(Dt, true, false, false)); Assert.IsFalse(h.Done);
            all = HoldCue.None; Run(2.2f, () => all |= h.Tick(Dt, true, true, false)); Assert.AreEqual(HoldCue.Closes | HoldCue.Goes, all); Assert.AreEqual(HoldCue.Let, h.Tick(Dt, true, false, false), "even then"); Assert.AreEqual(HoldCue.None, new FreshHold(1f).Tick(Dt, true, true, true));
        }
        [Test] public void WhileHeHumsHeHearsNothing()
        {
            var b = new BedRound(new[] { 12, 6, 16 }); var at = new Vector3(3f, 5f, 1f); Assert.IsTrue(b.Hears(at, .7f)); Assert.AreEqual(at, b.CalledTo); while (b.Called) b.Tick(Dt); while (!b.Hums) b.Tick(Dt); Run(1.5f, () => b.Tick(Dt)); Assert.IsFalse(b.Hears(at, .9f)); Assert.IsTrue(b.Hears(at, .1f, true), "light he sees all the same");
            b = new BedRound(new[] { 12, 6, 16 }); int off = 0; Run(BedRound.Room * 3f + 1f, () => { if (b.Tick(Dt)) off++; }); Assert.AreEqual(3, off); Assert.AreEqual(1, b.Rounds); float hums = BedRound.HumsTo - BedRound.HumsFrom; Assert.Greater(hums, RopeHaul.Seconds, "a whole pull fits into one song");
        }
        [Test] public void ALampThatStandsStillIsACall() { var l = new LampSpot(); int calls = 0; Run(5f, () => { if (l.Tick(Dt, Vector3.one)) calls++; }); Assert.AreEqual(1, calls); float t = 0f; calls = 0; Run(8f, () => { t += Dt; if (l.Tick(Dt, new Vector3(t * 1.2f, 0f, 0f))) calls++; }); Assert.AreEqual(0, calls); }
        [Test] public void ThreePullsAndALostHalf()
        {
            foreach (bool alone in new[] { false, true }) { var r = new RopeHaul(alone); Run(20f, () => r.Tick(Dt, false, true)); Assert.AreEqual(0f, r.Work, "nothing hangs on it"); int pulls = 0; for (int i = 0; i < 2000 && !r.Up; i++) if ((r.Tick(Dt, true, true) & HaulCue.Pull) != 0) pulls++; Assert.AreEqual(alone ? 2 : 3, pulls); Assert.AreEqual(1f, r.Height, 1e-3f); }
            var s = new RopeHaul(false); Run(4f, () => s.Tick(Dt, true, true)); float was = s.Work; Assert.IsTrue((s.Tick(Dt, true, false) & HaulCue.Slips) != 0); Assert.AreEqual(was * .5f, s.Work, .01f); Assert.AreEqual(HaulCue.None, s.Tick(Dt, true, false));
        }
        [Test] public void TheChairStopsForNobodyAfterTheSeventhTurn()
        {
            var w = new Winch(); Run(1f, () => w.Tick(Dt, true, true, false)); Assert.IsTrue(w.Open); w.Tick(Dt, false, false, false); Assert.AreEqual(0f, w.Turn, "he has got up"); var all = WinchCue.None; Run(10f, () => all |= w.Tick(Dt, true, true, false)); float was = w.Turn; Run(3f, () => w.Tick(Dt, true, true, true)); Assert.AreEqual(was, w.Turn, "who looks behind himself stops it"); while (!w.Him) all |= w.Tick(Dt, true, true, false);
            Assert.IsTrue((all & WinchCue.Shut) != 0 && (all & WinchCue.Steps) != 0 && (all & WinchCue.HeSits) != 0); while (!w.Down) w.Tick(Dt, true, false, false); Assert.IsTrue(w.Down); w = new Winch(); Run(Winch.NobodyWinds + 1f, () => all |= w.Tick(Dt, true, false, false)); Assert.IsTrue((all & WinchCue.HeWinds) != 0, "nobody is left hanging there");
        }
        [Test] public void NoneIsTwentySecondsSideBySide() { var s = new TwoSeats(); Run(19f, () => Assert.IsFalse(s.Tick(Dt, true, true))); s.Tick(Dt, true, false); Run(19f, () => Assert.IsFalse(s.Tick(Dt, true, true))); bool done = false; Run(2f, () => done = s.Tick(Dt, true, true)); Assert.IsTrue(done); }
        [Test] public void WhatTheJackHoldsNobodyTurnsBack()
        {
            var j = new JackWork(); Run(60f, () => j.Tick(Dt, true, false)); Assert.AreEqual(2, j.Stroke, "the third one waits for the crank"); Assert.IsTrue(j.Waits); Run(5f, () => j.Tick(Dt, true, true)); Assert.GreaterOrEqual(j.Stroke, 3); int was = j.Stroke; Run(30f, () => j.TakenBack(5f * Dt)); Assert.AreEqual(was, j.Stroke); Assert.AreEqual(0f, j.Given);
            for (int i = 0; i < 9000 && !j.Done; i++) j.Tick(Dt, true, true); Assert.IsTrue(j.Done); Assert.AreEqual(.40f, j.Gap, 1e-3f); Assert.AreEqual(5, JackWork.Piece(j.Gap)); Assert.AreEqual(0, JackWork.Piece(JackWork.From));
        }
        [Test] public void BothOneNobody()
        {
            var u = new UnderSteel(); Run(3f, () => u.Tick(Dt, 2, true, true)); Assert.AreEqual(3f, u.Away); Assert.AreEqual(.75f, u.Through, .02f); int steps = 0; Run(3f, () => { if ((u.Tick(Dt, 1, true, true) & SteelCue.Step) != 0) steps++; }); Assert.Less(u.Away, 2.2f); Assert.Greater(steps, 0); Assert.AreEqual(.75f, u.Through, .02f, "one pair of eyes holds him where he is, not her"); Run(1f, () => u.Tick(Dt, 0, true, true)); Assert.AreEqual(.5f, u.Through, .02f);
            var all = SteelCue.None; for (int i = 0; i < 900 && (all & SteelCue.Reached) == 0; i++) all |= u.Tick(Dt, 1, false, true); Assert.IsTrue((all & SteelCue.Reached) != 0); u.Again(); all = SteelCue.None; Run(8f, () => all |= u.Tick(Dt, 2, true, true)); Assert.IsTrue((all & SteelCue.Out) != 0 && u.Out); var one = new UnderSteel(); Run(8f, () => one.Tick(Dt, 1, true, true, true)); Assert.IsTrue(one.Out, "alone one pair is enough");
        }
        [Test] public void FourBlowsAndTwelveSeconds()
        {
            var b = new ChainBlows(); int n = 0; Run(1.2f, () => b.Tick(Dt, true)); b.Tick(Dt, false); Assert.AreEqual(0f, b.Time); Run(6.2f, () => { if (b.Tick(Dt, true)) n++; }); Assert.AreEqual(4, n); Assert.IsTrue(b.Off);
            var d = new DriveOut(); Run(5f, () => d.Tick(Dt, true)); float was = d.Way; Assert.IsTrue(d.Rolls); Run(6f, () => d.Tick(Dt, false)); Assert.IsFalse(d.Rolls); Assert.Greater(d.Way, was); Assert.IsFalse(d.Past, "let go of, it rolls out and stands"); d.Set(0f); float t = 0f; while (!d.Past && t < 60f) { d.Tick(Dt, true); t += Dt; } Assert.AreEqual(DriveOut.Seconds, t, .8f);
        }
        [Test] public void ANumberFromTheOtherMachineRunsOn() { var f = new Follows(.25f); f.Tick(Dt, 0f); float said = 0f, t = 0f, worst = 0f, was = 0f; Run(6f, () => { t += Dt; if (Mathf.FloorToInt(t) > Mathf.FloorToInt(t - Dt)) said = t * .25f; float n = f.Tick(Dt, said); worst = Mathf.Max(worst, Mathf.Abs(n - t * .25f)); Assert.GreaterOrEqual(n, was - 1e-4f); was = n; }); Assert.Less(worst, .3f); Run(4f, () => f.Tick(Dt, said)); Assert.AreEqual(said, f.Now, .02f); }

        // ---- three endings, four facts
        static string Ends(string beat, LastFacts f) { var s = new CoopState(); s.Enter(beat, 1); LastHour.Set(s, f); return EndingBook.Current.ResolveForTwo(beat, n => LastHour.Value(s, n))?.Id; }
        [Test] public void OnlyWhatHandsDoDecides()
        {
            foreach (var b in new[] { "co3.04_who_sits", "co3.05_out_there_in_there", "co3.06_forty_two" }) { Assert.IsNull(Ends(b, LastFacts.None), b); Assert.AreEqual("end.co_none", Ends(b, LastFacts.HeSat)); Assert.AreEqual("end.co_one", Ends(b, LastFacts.CarPastLine)); Assert.AreEqual("end.co_one", Ends(b, LastFacts.Stayed)); }
            Assert.AreEqual("end.co_two", Ends("co3.06_forty_two", LastFacts.BothOutside)); Assert.IsNull(Ends("co3.05_out_there_in_there", LastFacts.BothOutside)); Assert.IsNull(Ends("co3.02_bedtime", LastFacts.HeSat)); foreach (var e in EndingBook.Current.Coop.Endings) Assert.IsTrue(EndingBook.Current.IsOfTwo(e.Id)); foreach (var e in EndingBook.Current.Endings) Assert.IsFalse(EndingBook.Current.IsOfTwo(e.Id));
            foreach (var p in BotPlan.ForPair) Assert.IsTrue(EndingBook.Current.IsOfTwo(p.Ending), p.Name); CollectionAssert.AreEquivalent(EndingBook.Current.Coop.Endings.Select(e => e.Id), BotPlan.ForPair.Select(p => p.Ending).Distinct());
        }
        [Test] public void GivenBackTheNightHasNoEndingInIt() { var s = new CoopState(); s.Enter("co3.05_out_there_in_there", 0); s.Set("third_out", 2); LastHour.Set(s, LastFacts.Stayed); s.Set(LastHour.Left, 1); var t = CoopState.FromBytes(Convert.FromBase64String(Convert.ToBase64String(s.ToBytes()))); LastHour.Undo(t); Assert.AreEqual("co3.05_out_there_in_there", t.Beat); Assert.AreEqual(2, t.Num("third_out")); Assert.AreEqual(0, t.Num(LastHour.Left)); Assert.IsFalse(LastHour.Is(t, LastFacts.Stayed)); }
        [Test] public void TheNamesOfTheEndingsStayApart() { CollectionAssert.AllItemsAreUnique(new[] { "end.co_none", "end.co_one", "end.co_two" }.Select(Beats.Short)); }

        // ---- the tape
        static TapeRing Filled() { var r = new TapeRing(); for (int i = 0; i < TapeClip.Frames + 7; i++) r.Add(new[] { new TapeBody { Pos = new Vector3(i * .1f, 5f, -20.25f), Yaw = 90f, Kind = 1 }, new TapeBody { Pos = new Vector3(-3f, 0f, i * -.05f), Yaw = 270f, Kind = 2 } }, 9); return r; }
        [Test] public void ATapeIsTheSameAfterTheSave()
        {
            Assert.IsNull(new TapeRing().Keep(Moment.Waits, "x"), "nothing is made up"); var c = TapeClip.Read(Filled().Keep(Moment.Waits, "gallery").Text()); Assert.AreEqual(Moment.Waits, c.Kind); Assert.AreEqual("gallery", c.Room); Assert.AreEqual(100, c.Count); Assert.AreEqual(.7f, c.Body(0, 0).Pos.x, .011f); Assert.AreEqual(-20.25f, c.Body(50, 0).Pos.z, .011f); Assert.AreEqual(270f, c.Body(3, 1).Yaw, 1f); Assert.AreEqual(0, c.Body(3, 2).Kind); Assert.IsTrue(c.Lamp(0, 0) && !c.Lamp(0, 1) && c.Lamp(0, 3)); Assert.AreEqual(.75f, c.At(.05f, 0).Pos.x, .02f); Assert.Less(c.Text().Length, 6000);
            foreach (var s in new[] { null, "", "4|x|100|AAAA", "99|x|2|", "a|b", "4|x|100|***" }) Assert.IsNull(TapeClip.Read(s), s);
        }
        [Test] public void TheMomentsInWhichHeCameAreShownFirst()
        {
            var r = Filled(); foreach (var k in new[] { Moment.SaysNothing, Moment.WrongWay, Moment.Waits, Moment.WindsBack, Moment.LooksBackAtTheDoors, Moment.Together }) Assert.IsNotNull(r.Keep(k, "")); Assert.IsNull(r.Keep(Moment.Waits, ""), "the first one stays"); Assert.IsNotNull(r.Keep(Moment.RunsToYou, "")); Assert.IsFalse(r.Kept.ContainsKey(Moment.SaysNothing)); Assert.LessOrEqual(r.Kept.Count, TapeRing.Most);
            CollectionAssert.AreEqual(new[] { Moment.RunsToYou, Moment.Waits, Moment.WindsBack, Moment.LooksBackAtTheDoors }, TapeRing.Shown(r.Kept.Values).Select(c => c.Kind));
        }
        [Test] public void WhoRunsToYouIsSeen() { var w = new MomentWatch(); var got = Moment.None; float d = 40f; Run(7f, () => { d -= 3f * Dt; var m = w.Tick(Dt, true, new Vector3(d, 0f, 0f), Vector3.zero, 3f, 1f); if (m != Moment.None && got == Moment.None) got = m; }); Assert.AreEqual(Moment.RunsToYou, got); w = new MomentWatch(); got = Moment.None; Run(11f, () => { var m = w.Tick(Dt, false, new Vector3(30f, 0f, 0f), Vector3.zero, 0f, 0f); if (m != Moment.None) got = m; }); Assert.AreEqual(Moment.Waits, got); }
    }
}
