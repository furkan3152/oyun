using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using OneWatching.Minigames;
using UnityEngine;
namespace OneWatching.Tests
{
    /// <summary>The hands of somebody who has never seen the box: slower than the machine's, with mistakes, and they get there.</summary>
    public class FirstHandsTests
    {
        static readonly MgInput Idle = new() { Digit = -1 };
        static float Play(MinigameKind k, int level, float pace, int seed, out MgLogic g, float dt = 1 / 30f, float limit = 420f)
       
        {
            g = MgLogic.Create(k, new MinigameArgs { Level = level, Anchor = "x", From = 0, To = 1 }, Difficulty.Creator, seed); if (k == MinigameKind.Signal && level == 3) limit = 1800f; /* three knobs and one picture: that is a search for minutes, and it is written down as such */ if (pace >= 0f) g.Hands = new FirstHands(new FirstTime(pace, seed)); float t = 0f; for (; t < limit && !g.Done; t += dt) g.Tick(dt, Idle, true); return t;
        }
        [Test] public void HeGetsEveryRepairDone([Values] MinigameKind k, [Values(1, 2, 3)] int level, [Values(0f, .5f, 1f)] float pace)
        {
            int failed = 0; for (int seed = 0; seed < 12; seed++) { float t = Play(k, level, pace, seed, out var g); Assert.IsTrue(g.Done, $"seed {seed} stands at {g.Progress:0.00} after {t:0} s"); if (!g.Ok) failed++; }
            if (k == MinigameKind.Rhythm) Assert.Less(failed, 12, "a beat may be lost, and is played again"); else Assert.AreEqual(0, failed);
        }
        [Test] public void HeIsSlowerThanTheMachine([Values] MinigameKind k)
        {
            var says = new List<string>(); foreach (int level in new[] { 1, 2, 3 }) { float machine = Enumerable.Range(0, 12).Average(s => Play(k, level, -1f, s, out _)), quick = Enumerable.Range(0, 12).Average(s => Play(k, level, 0f, s, out _)), careful = Enumerable.Range(0, 12).Average(s => Play(k, level, 1f, s, out _)); says.Add($"{k} {level}: machine {machine:0.0}, quick {quick:0.0}, careful {careful:0.0}"); if (k == MinigameKind.Rhythm) continue; Assert.Greater(quick, machine, says[^1]); Assert.Greater(careful, quick, says[^1]); }
            System.Console.WriteLine(string.Join("\n", says));
        }
        [Test] public void HeMakesMistakesWhereOneCan() { int wrong = 0; for (int seed = 0; seed < 30; seed++) { Play(MinigameKind.Breakers, 2, 1f, seed, out var g); wrong += g.Mistakes; } Assert.Greater(wrong, 5, "eight numbers in the head, and MAIN never trips?"); }
        [Test] public void ASecondTryIsQuicker() { float Mean(int again) => Enumerable.Range(0, 20).Average(s => { var g = MgLogic.Create(MinigameKind.Breakers, new MinigameArgs { Level = 2, Anchor = "x", From = 0, To = 1 }, Difficulty.Creator, s); g.Hands = new FirstHands(new FirstTime(1f, s) { Again = again }); float t = 0f; for (; t < 420f && !g.Done; t += 1 / 30f) g.Tick(1 / 30f, Idle, true); return t; }); Assert.Less(Mean(1), Mean(0) * .8f); }
        [Test] public void TheSpeedOfTheClockChangesLittle([Values(MinigameKind.Wires, MinigameKind.Valve, MinigameKind.Signal, MinigameKind.Crank)] MinigameKind k) { float fine = Enumerable.Range(0, 20).Average(s => Play(k, 2, .5f, s, out _, 1 / 60f)), coarse = Enumerable.Range(0, 20).Average(s => Play(k, 2, .5f, s, out _, .3f)); Assert.AreEqual(1f, coarse / fine, .2f, $"{fine:0.0} and {coarse:0.0} s"); }
    }
}
