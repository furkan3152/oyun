using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using OneWatching.Minigames;
using UnityEngine;
namespace OneWatching.Tests
{
    public class MinigameLogicTests
    {
        const float Dt = 1 / 60f; static readonly MgInput Idle = new() { Digit = -1 };
        static MgLogic Make(MinigameKind k, int level = 1, Difficulty d = Difficulty.Creator, int seed = 5, string code = null, float from = 0, float to = 1) => MgLogic.Create(k, new MinigameArgs { Level = level, Anchor = "x", Code = code, From = from, To = to }, d, seed);
        /// <summary>A player who moves the hand to a point, with the button as given.</summary>
        static void Hand(MgLogic g, Vector2 to, bool held, float seconds, bool down = false) { for (float t = 0; t < seconds; t += Dt) { var m = to - g.Ptr; g.Tick(Dt, new MgInput { Digit = -1, Held = held, Down = down, Move = Vector2.ClampMagnitude(m, .02f) }, false); down = false; } }
        static void Wait(MgLogic g, float seconds, bool held = false) { for (float t = 0; t < seconds; t += Dt) g.Tick(Dt, new MgInput { Digit = -1, Held = held }, false); }
        static void Solve(MgLogic g, float dt, float limit = 120) { for (float t = 0; t < limit && !g.Done; t += dt) g.Tick(dt, Idle, true); }
        static float Loudest(MgLogic g) => g.Out.Where(e => e.Kind == MgOut.Noise).Select(e => e.A).DefaultIfEmpty(0).Max();

        [Test] public void TheBotSolvesEveryRepairWithoutAMistake([Values] MinigameKind k, [Values(1, 2, 3)] int level, [Values] Difficulty d, [Values(1 / 60f, 8 / 60f)] float dt)
        { for (int seed = 0; seed < 12; seed++) { var g = Make(k, level, d, seed); Solve(g, dt); Assert.IsTrue(g.Done && g.Ok, $"seed {seed}: {g.Progress}"); Assert.AreEqual(0, g.Mistakes, $"seed {seed}"); Assert.AreEqual(1, g.Progress, 1e-3f); } }
        [Test] public void SameSeedSamePuzzle([Values] MinigameKind k) { Assert.AreEqual(Make(k, 3, seed: 9).Clue, Make(k, 3, seed: 9).Clue); }
        [Test] public void NothingSolvesItself([Values] MinigameKind k, [Values(1, 2, 3)] int level) { if (k == MinigameKind.Rhythm) return; for (int s = 0; s < 6; s++) { var g = Make(k, level, seed: s); Wait(g, 30); Assert.IsFalse(g.Done, $"seed {s}"); Assert.AreEqual(0, g.Mistakes, "standing still is not a mistake"); } }

        // ---- wires
        static Wires Seated(out int wire) { var w = (Wires)Make(MinigameKind.Wires); wire = 0; Hand(w, w.End[0], false, .4f); w.Out.Clear(); Hand(w, w.End[0], true, .05f, true); Assert.AreEqual(0, w.Grab); Hand(w, w.Term[w.TermOf(0)], true, .5f); return w; }
        [Test] public void AWireSeatsAtItsTagAndTightensWhileHeld() { var w = Seated(out _); Assert.AreEqual(w.TermOf(0), w.Seat[0]); Wait(w, 2.3f, true); Assert.IsTrue(w.Fixed[0]); }
        [Test] public void LookingBehindCostsOnlyTheHoldInProgress()
        {
            var w = Seated(out _); Wait(w, 2.3f, true); Hand(w, w.End[1], false, .4f); Hand(w, w.End[1], true, .05f, true); Hand(w, w.Term[w.TermOf(1)], true, 1.2f); float had = w.Tight[1]; Assert.That(had, Is.InRange(.2f, .9f)); for (int i = 0; i < 60; i++) w.Tick(Dt, new MgInput { Away = true, Digit = -1, Held = true }, false); Assert.AreEqual(0, w.Tight[1]); Assert.IsTrue(w.Fixed[0]); Assert.AreEqual(0, w.Mistakes); Assert.GreaterOrEqual(w.Seat[1], 0);
        }
        [Test] public void TheWrongTerminalSparksLoudly() { var w = (Wires)Make(MinigameKind.Wires, 2); int bad = Enumerable.Range(0, w.T).First(t => w.TermTag[t] != w.Tag[0]); Hand(w, w.End[0], false, .4f); Hand(w, w.End[0], true, .05f, true); w.Out.Clear(); Hand(w, w.Term[bad], true, 1f); Assert.AreEqual(1, w.Mistakes); Assert.Greater(Loudest(w), .4f); Assert.AreEqual(-1, w.Seat[0]); Assert.IsTrue(w.Out.Any(e => e.Kind == MgOut.Shock)); }
        [Test] public void EveryWireHasExactlyOneTerminal([Values(1, 2, 3)] int level) { for (int s = 0; s < 40; s++) { var w = (Wires)Make(MinigameKind.Wires, level, seed: s); for (int i = 0; i < w.N; i++) Assert.AreEqual(1, w.TermTag.Count(t => t == w.Tag[i])); Assert.AreEqual(w.T, w.TermTag.Distinct().Count()); } }

        // ---- fuses
        [Test] public void AWrongRatingBangs()
        {
            for (int s = 0; s < 60; s++) { var f = (Fuses)Make(MinigameKind.Fuses, 2, seed: s); int slot = f.All.First(x => x.Blown && x.Slot >= 0).Slot; var bad = f.All.FirstOrDefault(x => x.Slot < 0 && !x.Blown && x.Rating != f.Need[slot]); if (bad == null) continue; var old = f.In(slot); Hand(f, old.Pos, false, .4f); Hand(f, old.Pos, true, .05f, true); Hand(f, new Vector2(-.2f, -.03f), true, .5f); Hand(f, f.Ptr, false, .1f); Assert.IsTrue(old.Gone); Hand(f, bad.Pos, false, .4f); f.Out.Clear(); Hand(f, bad.Pos, true, .05f, true); Hand(f, f.SlotPos[slot], true, .5f); Hand(f, f.Ptr, false, .05f); Assert.AreEqual(1, f.Mistakes); Assert.Greater(Loudest(f), .6f); return; }
            Assert.Fail("no seed offers a wrong fuse");
        }
        [Test] public void TheLiveBoardBitesAtLevelThree() { var f = (Fuses)Make(MinigameKind.Fuses, 3); var x = f.All.First(a => a.Slot >= 0); Hand(f, x.Pos, false, .4f); Hand(f, x.Pos, true, .05f, true); Assert.AreEqual(1, f.Mistakes); Assert.IsNull(f.Grab); }

        // ---- breakers
        [Test] public void ThereIsAlwaysASolutionAndNeverAFreeOne([Values(1, 2, 3)] int level) { for (int s = 0; s < 200; s++) { var b = (Breakers)Make(MinigameKind.Breakers, level, seed: s); Assert.IsFalse(b.Balanced, $"seed {s} starts solved"); for (int i = 0; i < b.N; i++) b.Leg[i] = b.Solution[i]; Assert.IsTrue(b.Balanced, $"seed {s}"); } }
        [Test] public void TheCabinetsOfTheArcadeDrawWhatStandsOnTheirPlates() { var db = LineDb.Load(); for (int i = 0; i < Breakers.Cabinets.Length; i++) StringAssert.EndsWith(" " + Breakers.Cabinets[i], System.Text.RegularExpressions.Regex.Replace(db.Get($"c2_07_cab_{i + 1:00}").Text, @"[^A-Z0-9]*A?$", ""), "cabinet " + (i + 1)); }
        [Test] public void WhoLooksOverHisShoulderSeesTheOneAtHisElbow()
        {
            Assert.AreEqual(0f, OverTheShoulder.Yaw(new float[0], 3), "nobody: straight behind"); Assert.Less(OverTheShoulder.Holds, Gaze.MannequinHalfAngle, "what the look holds must count as seen");
            foreach (var sides in new[] { new[] { 84f }, new[] { -1f, 62f }, new[] { -2f, 84f }, new[] { -80f, 75f }, new[] { -6f, 58f, -53f } }) foreach (float s in sides) { bool held = false; for (int look = 0; look < 2; look++) held |= Mathf.Abs(OverTheShoulder.Yaw(sides, look) - s) <= Gaze.MannequinHalfAngle; if (s != sides.Max() && s != sides.Min()) continue; Assert.IsTrue(held, $"{s} of {string.Join(" ", sides)}"); }
        }
        [Test] public void WhatHeSwitchedOffBeforeHeDiedIsStillOff() { Breakers At(string code, int level = 2) => (Breakers)Make(MinigameKind.Breakers, level, code: code); var all = At(null); var b = At("10110111"); for (int i = 0; i < 8; i++) Assert.AreEqual(i is 1 or 4 ? 0 : all.Leg[i], b.Leg[i], "switch " + i); CollectionAssert.AreEqual(all.Leg, At("101").Leg, "a code of another shape is none"); CollectionAssert.AreEqual(At(null, 1).Leg, At("00000000", 1).Leg, "only the board of the arcade"); }
        [Test] public void MainTripsOnOverload() { var b = (Breakers)Make(MinigameKind.Breakers, 2); Hand(b, b.MainPos, false, .5f); b.Out.Clear(); Hand(b, b.MainPos, true, .7f, true); Assert.AreEqual(1, b.Mistakes); Assert.IsFalse(b.Done); Assert.AreEqual(1f, Loudest(b)); }
        [Test] public void IdleCabinetsTimeOutOneByOne() { var b = (Breakers)Make(MinigameKind.Breakers, 2); int on = b.Leg.Count(x => x != 0); Wait(b, Breakers.IdleOff + 1); Assert.AreEqual(on - 1, b.Leg.Count(x => x != 0)); Assert.IsTrue(b.Out.Any(e => e.Kind == MgOut.Switch && e.N == 0)); }

        // ---- valve
        [Test] public void OverPressureShrieksAndThrowsYouBack() { var v = (Valve)Make(MinigameKind.Valve); float a = 0; for (int i = 0; i < 900 && v.Mistakes == 0; i++) { a -= .13f; v.Tick(Dt, new MgInput { Digit = -1, Stick = new Vector2(Mathf.Cos(a), Mathf.Sin(a)) }, false); } Assert.AreEqual(1, v.Mistakes); Assert.AreEqual(1f, Loudest(v)); Assert.Less(v.Pressure, .5f); }
        [Test] public void TurningBackClosesIt() { var v = (Valve)Make(MinigameKind.Valve); float a = 0; for (int i = 0; i < 60; i++) { a -= .1f; v.Tick(Dt, new MgInput { Digit = -1, Stick = new Vector2(Mathf.Cos(a), Mathf.Sin(a)) }, false); } float open = v.Open; for (int i = 0; i < 40; i++) { a += .1f; v.Tick(Dt, new MgInput { Digit = -1, Stick = new Vector2(Mathf.Cos(a), Mathf.Sin(a)) }, false); } Assert.Greater(open, .2f); Assert.Less(v.Open, open * .5f); }

        // ---- keypad
        static void Type(MgLogic g, string s) { foreach (char c in s) { g.Tick(Dt, new MgInput { Digit = c - '0' }, false); Wait(g, .1f); } }
        [Test] public void TheGivenCodeOpens() { var k = (Keypad)Make(MinigameKind.Keypad, 3, code: "0719"); Assert.IsNull(k.NoteText); Type(k, "0719"); Assert.IsTrue(k.Ok); Assert.IsTrue(k.Out.Any(e => e.Kind == MgOut.Code && e.Name == "0719" && e.I == 1)); }
        [Test] public void ThreeWrongCodesLockItWithAnAlarm() { var k = (Keypad)Make(MinigameKind.Keypad, 1, code: "0719"); for (int i = 0; i < 3; i++) { Type(k, "1111"); Wait(k, .3f); } Assert.AreEqual(3, k.Mistakes); Assert.Greater(k.Lock, 0); Type(k, "0719"); Assert.IsFalse(k.Done); Wait(k, 8); Type(k, "0719"); Assert.IsTrue(k.Ok); }
        [Test] public void WithoutACodeTheTapeAndTheWornKeysGiveIt() { for (int s = 0; s < 50; s++) { var k = (Keypad)Make(MinigameKind.Keypad, 2, seed: s); Assert.AreEqual(k.Right, k.NoteText); Assert.That(k.Smudge, Is.InRange(0, 3)); Assert.IsTrue(k.Worn[k.Right[k.Smudge] - '0']); Assert.AreEqual(k.Right.Distinct().Count(), k.Worn.Count(x => x)); } }
        [TestCase("12a4")] [TestCase("1")] [TestCase("12345678")] public void ABrokenCodeFallsBackToItsOwn(string code) { var k = (Keypad)Make(MinigameKind.Keypad, code: code); Assert.AreEqual(4, k.Right.Length); Assert.IsNotNull(k.NoteText); }

        // ---- signal
        [Test] public void TargetsAreNeverWhereTheKnobStartsNorInTheHowl() { for (int s = 0; s < 200; s++) { var g = (Signal)Make(MinigameKind.Signal, 3, Difficulty.Viewer, s); for (int i = 0; i < 3; i++) { Assert.Greater(Mathf.Abs(g.Value[i] - g.Target[i]), .25f); Assert.Greater(Mathf.Abs(g.Howl[i] - g.Target[i]), .2f); } } }
        [Test] public void ThePhoneFindsItsBarAnywhereInReach() { for (int s = 0; s < 100; s++) { var g = (Signal)MgLogic.Create(MinigameKind.Signal, new MinigameArgs { Anchor = "coffee_table" }, Difficulty.Lost, s); Assert.IsTrue(g.Phone); Assert.LessOrEqual(Mathf.Abs(g.Sweet.x), g.Area.x); Assert.LessOrEqual(Mathf.Abs(g.Sweet.y), g.Area.y); } }

        // ---- crank
        [Test] public void HoldingThroughTheReturnSlipsAndTheMallHears() { var c = (Crank)Make(MinigameKind.Crank); Wait(c, 4, true); Assert.GreaterOrEqual(c.Mistakes, 1); Assert.Greater(Loudest(c), .9f); }
        [Test] public void AssistForgivesALateRelease() { var c = (Crank)Make(MinigameKind.Crank); c.Assist = true; Wait(c, 6, true); Assert.AreEqual(0, c.Mistakes); Assert.Greater(c.Height, .1f); }
        [Test] public void ItStopsExactlyWhereTheStoryAsks() { var c = (Crank)Make(MinigameKind.Crank, from: .1f, to: .3f); Assert.AreEqual(.1f, c.Height, 1e-4f); Solve(c, Dt); Assert.AreEqual(.3f, c.Height, 1e-3f); }
        /// <summary>The front doors without a world: a dial, and somebody who lets time pass.</summary>
        sealed class Shaft : IShutter { public ShutterDial Dial { get; } = new(); public float Wind(float t) => Dial.Wind(t); public void Set(float t, bool slips, float limit = ShutterDial.Full) => Dial.Set(t, slips, limit); }
        static Crank AtTheDoors(Shaft s, Difficulty d = Difficulty.Creator, int level = 1) => new(level, d, 5, 0, 1, s);
        static float Wind(Crank c, Shaft s, float limit = 300) { float t = 0; for (; t < limit && !c.Done; t += Dt) { c.Tick(Dt, Idle, true); s.Dial.Tick(Dt); } return t; }
        [Test] public void OneRoundOfTheArmIsOneTurnOfTheDial() { var s = new Shaft(); s.Set(0, false, ShutterDial.FirstLight); var c = AtTheDoors(s); int rounds = 0; for (float t = 0; t < 200 && !c.Done; t += Dt) { c.Tick(Dt, Idle, true); rounds += c.Out.Count(e => e.Name == "mg_crank_turn"); c.Out.Clear(); } Assert.IsTrue(c.Ok); Assert.AreEqual(42f, s.Dial.Turns, 1e-3f); Assert.That(rounds, Is.InRange(41, 43)); Assert.AreEqual(.3f, c.Progress, 1e-3f); }
        [Test] public void TheLastTimeEndsWithTheShutterUp() { var s = new Shaft(); s.Set(ShutterDial.FirstLight, false); var c = AtTheDoors(s, level: 3); float t = Wind(c, s); Assert.IsTrue(c.Ok); Assert.AreEqual(1f, s.Dial.Height); Assert.That(t, Is.InRange(60f, 150f), "about two minutes for 98 turns"); }
        [Test] public void AtFortyTheHandleComesBackAndNobodyIsBlamed() { var s = new Shaft(); var c = AtTheDoors(s); bool back = false; for (float t = 0; t < 200 && !c.Done; t += Dt) { c.Tick(Dt, Idle, true); s.Dial.Tick(Dt); if (c.RunsBack) back = true; } Assert.IsTrue(back); Assert.IsTrue(c.Done); Assert.IsFalse(c.Ok); Assert.AreEqual(0, c.Mistakes); Assert.AreEqual(0f, s.Dial.Turns); }
        [Test] public void AWorldThatNeverTurnsItBackDoesNotKeepHim() { var s = new Shaft(); var c = AtTheDoors(s); Solve(c, Dt, 200); Assert.IsTrue(c.Done); Assert.IsFalse(c.Ok); }
        [Test] public void HeTakesUpTheDialWhereItStands() { var s = new Shaft(); s.Set(0, false); var c = AtTheDoors(s); for (float t = 0; t < 15; t += Dt) c.Tick(Dt, Idle, true); float at = s.Dial.Turns; Assert.Greater(at, 8f); Assert.AreEqual(at / ShutterDial.Full, AtTheDoors(s).Progress, 1e-4f); }
        [Test] public void WhatWindsUpWindsDown() { var c = (Crank)Make(MinigameKind.Crank, code: Crank.Grille, from: .8f, to: 0); Assert.IsTrue(c.Down); Assert.IsTrue(c.Live); Solve(c, Dt); Assert.IsTrue(c.Ok); Assert.AreEqual(0f, c.Height, 1e-3f); }
        [Test] public void WithoutADialNothingHasChanged() { var c = (Crank)Make(MinigameKind.Crank, from: .4f, to: .4f); Assert.IsFalse(c.Down); Assert.IsFalse(c.Live); Assert.AreEqual(1f, c.To); }
        [Test] public void LettingGoNeverDropsBelowTheStart() { var c = (Crank)Make(MinigameKind.Crank, from: .2f); for (int i = 0; i < 40; i++) { Wait(c, .3f, true); Wait(c, .9f); } Assert.GreaterOrEqual(c.Height, .2f); }

        // ---- projector
        [Test] public void AFilmPathNeverRepeatsByAccident() { var seen = new HashSet<string>(); for (int s = 0; s < 40; s++) seen.Add(Make(MinigameKind.Projector, 3, seed: s).Clue); Assert.Greater(seen.Count, 15); }
        [Test] public void SkippingARollerThrowsTheFilmOff() { var p = (OneWatching.Minigames.Projector)Make(MinigameKind.Projector, 2); Hand(p, p.Tip, false, .5f); Hand(p, p.Tip, true, .05f, true); Assert.IsTrue(p.Grabbed); Hand(p, p.Node[3], true, 1f); Assert.AreEqual(1, p.Mistakes); Assert.IsFalse(p.Grabbed); }

        // ---- rhythm
        [Test] public void ThreeBadBitesEndTheBurger() { var r = (Rhythm)Make(MinigameKind.Rhythm); Wait(r, 20); Assert.IsTrue(r.Done); Assert.IsFalse(r.Ok); Assert.AreEqual(3, r.Fails); }
        [Test] public void BreathingCannotFail() { var r = (Rhythm)MgLogic.Create(MinigameKind.Rhythm, new MinigameArgs { Code = "breathe" }, Difficulty.Lost, 1); Assert.IsTrue(r.Breath); Wait(r, 60); Assert.IsFalse(r.Done); Assert.AreEqual(0, r.Mistakes); Solve(r, Dt); Assert.IsTrue(r.Ok); }
        [Test] public void AssistWidensTheBeat() { var r = (Rhythm)Make(MinigameKind.Rhythm, 3, Difficulty.Lost); float w = r.Window; r.Assist = true; Assert.Greater(r.Window, w * 1.5f); }

        [Test] public void AFastFrameKeepsTheHandMoving() { var w = (Wires)Make(MinigameKind.Wires); var to = new Vector2(.1f, .1f); for (int i = 0; i < 2000; i++) w.Tick(1 / 500f, new MgInput { Digit = -1, Move = (to - w.Ptr) * .1f }, false); Assert.Less(Vector2.Distance(w.Ptr, to), .01f); }
    }

    public class MinigameModelTests
    {
        static void Outward(MeshMaker m, Vector3 c) { for (int i = 0; i < m.Triangles.Count; i += 3) { Vector3 a = m.Points[m.Triangles[i]], b = m.Points[m.Triangles[i + 1]], d = m.Points[m.Triangles[i + 2]], f = Vector3.Cross(b - a, d - a); Assert.Greater(Vector3.Dot(f, m.Normals[m.Triangles[i]]), 0); Assert.Greater(Vector3.Dot(f, (a + b + d) / 3 - c), 0, $"triangle {i / 3} faces inwards"); } }
        [Test] public void BoxesAndTurnedPartsFaceOutwards() { var c = new Vector3(.3f, -.2f, .1f); Outward(new MeshMaker().Box(c, new Vector3(.1f, .04f, .2f), .004f), c); Outward(new MeshMaker().Rod(c, .02f, .1f, .003f), c); }
        [Test] public void ABittenLayerIsClosedAndShowsItsInside()
        {
            const int n = 40; var c = new Vector2(0, .02f); var e = new Vector2[n]; var cut = new bool[n]; for (int i = 0; i < n; i++) { float a = i * Mathf.PI * 2 / n; e[i] = new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * .07f; if (e[i].y < -.03f) { e[i].y = -.03f; cut[i] = true; } }
            var inner = new MeshMaker(); var m = new MeshMaker().Bitten(c, e, cut, new[] { new Vector3(0, -.05f, .01f), new Vector3(.05f, -.04f, .01f), new Vector3(.07f, -.01f, 0) }, inner); Assert.Greater(inner.Triangles.Count, 0); Outward(m, new Vector3(0, .02f, -.01f)); Outward(inner, new Vector3(0, .02f, -.01f)); foreach (var p in inner.Points) Assert.AreEqual(-.03f, p.y, .02f);
        }
        [Test] public void EveryTagIsPrintedTowardsThePlayer() { for (int i = 0; i < 8; i++) { var m = new MeshMaker().Symbol(Vector3.zero, .01f, i); Assert.Greater(m.Triangles.Count, 0); foreach (var n in m.Normals) Assert.AreEqual(-1f, n.z, 1e-4f); foreach (var p in m.Points) Assert.Less(p.magnitude, .0165f); } }
        [Test] public void CardsReadLikeSentencesNotCode() { Assert.AreEqual("A:15  B:20  C:5\nD:30", PartnerCard.Format(MinigameKind.Fuses, 2, "15 20 5 30")); Assert.AreEqual("44\n51 - 63", PartnerCard.Format(MinigameKind.Valve, 1, "44 51 63")); StringAssert.Contains("20A*", PartnerCard.Format(MinigameKind.Breakers, 1, "20! 10 10")); Assert.AreEqual("4 7 1 1", PartnerCard.Format(MinigameKind.Keypad, 1, "4711")); }
    }
}
