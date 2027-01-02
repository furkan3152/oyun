using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
namespace OneWatching.Tests
{
    /// <summary>The rules of the night for two that need no engine (16, 2.4).</summary>
    public class DuoTests
    {
        // ---- nobody can lock the other one out (16, 1.7.6). One player wants to go on; the other one may do anything at all. One tick is ten seconds, and the real class is asked.
        enum P { Help, Idle, Stare, Still, Against, Far, Near, Put, RollBack, Caught, Leave, Back } const float Tick = 10f;
        struct S : IEquatable<S>
        {
            public string Job; public byte Mode, Left, Mine; public bool Undo;
            public bool Equals(S o) => Job == o.Job && Mode == o.Mode && Left == o.Left && Mine == o.Mine && Undo == o.Undo; public override bool Equals(object o) => o is S s && Equals(s); public override int GetHashCode() => HashCode.Combine(Job, Mode, Left, Mine, Undo);
        }
        static string Pack(PairJob j) { var w = new StateWriter(); j.Write(w); return Convert.ToBase64String(w.ToArray()); }
        static S Next(S s, P does, bool he, int steps, JobKind kind, bool thing, JobGuard guards)
        {
            var j = new PairJob("x", steps, Tick, kind, thing) { Guards = guards }; Assert.IsTrue(j.Read(new StateReader(Convert.FromBase64String(s.Job)))); var night = new CoopState { UndoUsed = s.Undo };
            if (s.Mode == 1) { if (--s.Left == 0) s.Mode = 0; does = P.Caught; } else if (s.Mode == 2) { if (does == P.Back) { s.Mode = 0; does = P.Idle; } else does = P.Leave; }
            else if (does == P.Caught) { s.Mode = 1; s.Left = 8; j.UndoByCatch(); } else if (does == P.Leave) s.Mode = 2; else if (does is P.Far or P.Near) j.Take(1); else if (does == P.Put) j.PutDown(1);
            bool here = s.Mode == 0 && does is not (P.Caught or P.Leave), wants = s.Mine == 0; if (!wants) s.Mine--; if (he) j.UndoByHim(night, wants);
            var a = new JobHand { Here = wants, At = wants, Wish = 1f }; var b = new JobHand { Here = here, Holds = j.Holder == 1 };
            if (here) switch (does) { case P.Help: b.At = true; b.Wish = 1f; break; case P.Stare: b.SeesHelper = true; break; case P.Still when kind == JobKind.Carry: b.At = true; break; case P.Against when kind == JobKind.Carry: b.At = true; b.Wish = -1f; break; case P.RollBack when kind == JobKind.Carry && !wants: b.At = true; b.Wish = -1f; break; }
            j.Tick(Tick, a, b, he && does == P.Near); s.Undo = night.UndoUsed; s.Job = Pack(j); return s;
        }
        static readonly P[] all = (P[])Enum.GetValues(typeof(P));
        /// <returns>the longest night he can make of it in ticks; -1 when he can keep it up for ever</returns>
        static int Longest(int steps, JobKind kind, bool thing, bool caught, JobGuard guards, out int states)
        {
            var fresh = new PairJob("x", steps, Tick, kind, thing) { Guards = guards }; var start = new S { Job = Pack(fresh), Mine = (byte)(caught ? 8 : 0) }; var memo = new Dictionary<S, int> { [start] = -1 }; var st = new Stack<(S s, List<S> to, int at)>(); st.Push((start, To(start), 0));
            List<S> To(S s) { var l = new HashSet<S>(); foreach (var p in all) { l.Add(Next(s, p, false, steps, kind, thing, guards)); l.Add(Next(s, p, true, steps, kind, thing, guards)); } return new List<S>(l); }
            bool Done(S s) { var j = new PairJob("x", steps, Tick, kind, thing); j.Read(new StateReader(Convert.FromBase64String(s.Job))); return j.Finished; }
            while (st.Count > 0)
            {
                var (s, to, at) = st.Pop(); if (at == to.Count) { int m = 0; foreach (var t in to) m = Mathf.Max(m, memo[t]); memo[s] = m + 1; continue; } st.Push((s, to, at + 1)); var n = to[at];
                if (memo.TryGetValue(n, out int k)) { if (k < 0) { states = memo.Count; return -1; } continue; } if (Done(n)) { memo[n] = 0; continue; } memo[n] = -1; st.Push((n, To(n), 0));
            }
            states = memo.Count; return memo[start];
        }
        [TestCase(2, JobKind.Places)] [TestCase(3, JobKind.Places)] [TestCase(4, JobKind.Places)] [TestCase(2, JobKind.Carry)] [TestCase(3, JobKind.Carry)] [TestCase(4, JobKind.Carry)] [TestCase(6, JobKind.Carry)]
        public void WhateverTheOtherOneDoesItEnds(int steps, JobKind kind)
        {
            foreach (bool caught in new[] { false, true }) { int t = Longest(steps, kind, true, caught, JobGuard.All, out int n); Console.WriteLine($"{kind} {steps} steps{(caught ? ", just caught" : "")}: {n} states, worst {t * 10 / 60}:{t * 10 % 60:00}"); Assert.Greater(t, 0, $"{kind}, {steps} steps: he can be kept there for ever"); Assert.Less(t * Tick, 60f * 60f, $"{kind}, {steps} steps"); }
        }
        [TestCase(JobGuard.Eyes, JobKind.Places)] [TestCase(JobGuard.Pace, JobKind.Carry)] [TestCase(JobGuard.Anywhere, JobKind.Places)] public void WithoutThisRuleHeCanBeKeptForEver(JobGuard without, JobKind kind) => Assert.AreEqual(-1, Longest(3, kind, true, false, JobGuard.All & ~without, out _));
        [TestCase(JobGuard.Sum)] [TestCase(JobGuard.Once)] public void WithoutThisRuleItGetsWorse(JobGuard without) { int with = Longest(3, JobKind.Places, true, true, JobGuard.All, out _), t = Longest(3, JobKind.Places, true, true, JobGuard.All & ~without, out _); Console.WriteLine($"without {without}: {(t < 0 ? "for ever" : t * 10 / 60 + " min")}, with it {with * 10 / 60} min"); Assert.IsTrue(t < 0 || t > with, $"without {without}: {t}, with it {with}"); }

        [Test] public void TwoTogetherNeedTheTimeOfThePlan() { var j = new PairJob("j", 4, 5f); var h = JobHand.Working; float t = 0f; int steps = 0; while (!j.Finished && t < 60f) { if ((j.Tick(.02f, h, h) & JobCue.Step) != 0) steps++; t += .02f; } Assert.AreEqual(20f, t, .2f); Assert.AreEqual(4, steps); }
        [Test] public void AFriendWhoIsGoneIsReplacedAtOnce() { var j = new PairJob("j", 2, 5f); var cue = j.Tick(.1f, JobHand.Working, default); Assert.IsTrue((cue & JobCue.Helper) != 0); float t = 0f; while (!j.Finished && t < 60f) { j.Tick(.1f, JobHand.Working, default); t += .1f; } Assert.AreEqual(20f, t, .5f); }
        [Test] public void TheFigureStandsWhileHeLooksAtIt() { var j = new PairJob("j", 2, 5f); var a = JobHand.Working; a.SeesHelper = true; j.Tick(.1f, a, default); for (int i = 0; i < 500; i++) j.Tick(.1f, a, default); Assert.AreEqual(0f, j.Work); }

        // ---- the state of the night
        static CoopState Full()
        {
            var s = new CoopState { RunId = 0xDEADBEEF, Seconds = 5400, Rest = "chapel_center", Sits = 1, UndoUsed = true, LastCaught = 0, InARow = 2, Refusals = 2 }; s.Enter("co3.05_the_letters", 7); s.Marked[0] = Marks.Band | Marks.Gloves; s.Marked[1] = Marks.Stitch; s.Cut[1] = true; s.Caught[0] = 3; s.Caught[1] = 1;
            for (int i = 0; i < 10; i++) s.Put("thing_" + i, new ThingPlace(new Vector3(i * 3.3f, 5f, -31.12f), i * 36f, i % 4 - 1)); for (int i = 0; i < 40; i++) s.Set("number_" + i, i * 7 - 60); var j = s.Begin(new PairJob("letters", 7, 6f, JobKind.Places, true)); j.Take(1); j.Tick(3f, JobHand.Working, JobHand.Working); return s;
        }
        [Test] public void ANightFitsInto400BytesAndComesBack()
        {
            var s = Full(); var b = s.ToBytes(); Assert.LessOrEqual(b.Length, CoopState.MaxBytes); var t = CoopState.FromBytes(b); Assert.IsNotNull(t); Assert.AreEqual(s.Hash(), t.Hash()); CollectionAssert.AreEqual(b, t.ToBytes()); Assert.AreEqual("co3.05_the_letters", t.Beat); Assert.AreEqual(7, t.Step); Assert.AreEqual(s.Num("number_3"), t.Num("number_3")); Assert.IsTrue(s.Thing("thing_4").Value.Equals(t.Thing("thing_4").Value));
            var job = t.Begin(new PairJob("letters", 7, 6f, JobKind.Places, true)); Assert.AreEqual(1, job.Holder); Assert.AreEqual(s.Job.Work, job.Work, .001f); Assert.AreEqual(s.Hash(), t.Hash());
        }
        [Test] public void AtEveryStepBothWouldBuildTheSameRoom()
        {
            var host = new CoopState { RunId = 5 }; CoopState guest = null; var rnd = new System.Random(3); int n = 0;
            foreach (var beat in new[] { "co1.02_x", "co1.06_x", "co2.04_x", "co3.06_x" }) for (int step = 0; step < 6; step++)
            {
                host.Enter(beat, step); host.Set(beat + "_n", rnd.Next(100)); host.Put("drum", new ThingPlace(new Vector3(rnd.Next(-30, 30), 0, rnd.Next(-30, 30)), rnd.Next(360))); if (step == 2) host.Begin(new PairJob(beat, 3, 5f)); if (step > 2) host.Job.Tick(rnd.Next(1, 6), JobHand.Working, JobHand.Working);
                guest = CoopState.FromBytes(host.ToBytes()); Assert.AreEqual(host.Hash(), guest.Hash(), beat + " step " + step); if (step >= 2) guest.Begin(new PairJob(beat, 3, 5f)); Assert.AreEqual(host.Hash(), guest.Hash(), beat + " built, step " + step); n++;
            }
            Assert.AreEqual(24, n);
        }
        [Test] public void DamagedBytesAreNoState()
        {
            var b = Full().ToBytes(); var rnd = new System.Random(7); for (int i = 0; i < b.Length; i++) { var c = new byte[i]; Array.Copy(b, c, i); Assert.IsNull(CoopState.FromBytes(c), "cut at " + i); }
            for (int i = 0; i < 20000; i++) { var c = (byte[])b.Clone(); for (int k = 0; k < 4; k++) c[rnd.Next(c.Length)] = (byte)rnd.Next(256); CoopState.FromBytes(c)?.Begin(new PairJob("letters", 7, 6f, JobKind.Places, true)); var g = new byte[rnd.Next(0, 420)]; rnd.NextBytes(g); if (g.Length > 0) g[0] = 1; CoopState.FromBytes(g)?.Hash(); }
        }
        [Test] public void TheFurtherNightWins()
        {
            CoopState N(string b, int s, float t) { var x = new CoopState { Seconds = t }; x.Enter(b, s); return x; } Assert.Less(CoopState.Compare(N("co1.06_a", 9, 900), N("co2.01_b", 0, 10)), 0); Assert.Greater(CoopState.Compare(N("co2.01_b", 3, 0), N("co2.01_b", 2, 900)), 0); Assert.AreEqual(0, CoopState.Compare(N("co2.01_b", 3, 5.2f), N("co2.01_b", 3, 5.8f))); Assert.Greater(CoopState.Compare(N("co1.02_a", 0, 0), null), 0);
        }
        /// <summary>The host is gone in the middle; the guest plays on from what it has, and the host comes back to the guest's night.</summary>
        [Test] public void WhoeverPlaysOnKeepsTheNight()
        {
            var host = new CoopState { RunId = 9 }; host.Enter("co2.03_one_hollow", 1); host.Put("drum", new ThingPlace(new Vector3(-13, 0, -31))); host.Begin(new PairJob("co2.03", 4, 5f)).Tick(5f, JobHand.Working, JobHand.Working); var guest = CoopState.FromBytes(host.ToBytes()); guest.Begin(new PairJob("co2.03", 4, 5f)); for (int i = 0; i < 40; i++) guest.Job.Tick(1f, default, JobHand.Working); guest.Enter("co2.04_the_drum", 2);
            Assert.Greater(CoopState.Compare(guest, host), 0); var back = CoopState.FromBytes(guest.ToBytes()); Assert.AreEqual(guest.Hash(), back.Hash()); Assert.AreEqual(9u, back.RunId);
        }

        // ---- two and a drum
        [Test] public void NobodyCanHoldTheOtherOneBack() { var way = Vector3.forward; Assert.AreEqual(1.25f, PairCarry.Speed(way, way, way), .001f); foreach (var w in new[] { Vector3.zero, Vector3.back, Vector3.left }) Assert.AreEqual(.5f, PairCarry.Speed(way, w, way), .001f); Assert.AreEqual(.5f, PairCarry.Speed(Vector3.back, Vector3.back, way), .001f); }
        [Test] public void OneWhoLetsGoDropsItTogetherTheySetItDown()
        {
            var c = new PairCarry(PairCarry.Drum); CarryCue all = 0; void Go(float s, bool a, bool b) { for (float t = 0; t < s; t += .02f) { c.Tick(.02f, a, b, Vector3.forward, Vector3.forward, Vector3.forward * 9f, out var q); all |= q; } } Go(1.2f, true, true); Assert.IsTrue(c.Up); all = 0; Go(.2f, true, false); Go(.3f, false, false); Assert.IsTrue((all & CarryCue.SetDown) != 0 && (all & CarryCue.Dropped) == 0); Go(1.2f, true, true); all = 0; Go(.8f, true, false); Assert.IsTrue((all & CarryCue.Dropped) != 0);
        }
        [Test] public void WishesSurviveTwoBytes() { for (int a = 0; a < 360; a += 7) { var v = new Vector3(Mathf.Sin(a * Mathf.Deg2Rad), 0f, Mathf.Cos(a * Mathf.Deg2Rad)) * .8f; Assert.Less((PairCarry.UnpackWish(PairCarry.PackWish(v)) - v).magnitude, .02f, "at " + a); } Assert.AreEqual(Vector3.zero, PairCarry.UnpackWish(PairCarry.PackWish(Vector3.zero))); }
        [Test] public void TakingTurnsNobodyIsHeard() { var b = new PairBreath(); bool a = true; for (float t = 0; t < 40; t += .02f) { if (b.Air(a ? 0 : 1) < .3f && b.Air(a ? 1 : 0) > .9f) a = !a; Assert.IsFalse(b.Tick(.02f, a, !a), "at " + t); } b = new PairBreath(); float s = 0; while (!b.Tick(.02f, false, false)) { s += .02f; Assert.Less(s, 3f); } Assert.AreEqual(1.5f, s, .1f); }
    }
}
