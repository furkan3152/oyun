using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using NUnit.Framework;
using OneWatching.Coop;
using UnityEngine;
namespace OneWatching.Tests
{
    /// <summary>A line with delay, jitter and loss. Packets may overtake each other.</summary>
    sealed class BadLine<T>
    {
        readonly System.Random r; readonly double delay, jitter, loss; readonly List<(double at, T v)> on = new(); public BadLine(int seed, double delay, double jitter, double loss) { r = new System.Random(seed); this.delay = delay; this.jitter = jitter; this.loss = loss; }
        public void Send(double now, T v) { if (r.NextDouble() >= loss) on.Add((now + delay + r.NextDouble() * jitter, v)); }
        public IEnumerable<T> Arrived(double now) { var due = on.Where(x => x.at <= now).OrderBy(x => x.at).ToList(); on.RemoveAll(x => x.at <= now); return due.Select(x => x.v); }
    }

    public class WireTests
    {
        [Test] public void EverythingComesBack()
        {
            var w = new WireWriter(); w.Begin(Msg.Avatar).U8(7).Bool(true).U16(65000).U32(4000000000).F32(1.5f).F64(123456.789).V3(new Vector3(-12.34f, 1.7f, 88.2f)).Angle(271.3f).Unit(.4f).Str("çığ 1"); var b = new byte[w.Len]; Array.Copy(w.Buf, b, w.Len); var r = new WireReader(b, w.Len);
            Assert.AreEqual((byte)Msg.Avatar, r.U8()); Assert.AreEqual(7, r.U8()); Assert.IsTrue(r.Bool()); Assert.AreEqual(65000, r.U16()); Assert.AreEqual(4000000000, r.U32()); Assert.AreEqual(1.5f, r.F32()); Assert.AreEqual(123456.789, r.F64());
            Assert.Less((r.V3() - new Vector3(-12.34f, 1.7f, 88.2f)).magnitude, .02f); Assert.Less(Mathf.Abs(Angles.Delta(r.Angle(), 271.3f)), .01f); Assert.AreEqual(.4f, r.Unit(), .005f); Assert.AreEqual("çığ 1", r.Str(64)); Assert.IsTrue(r.Ok && r.AtEnd);
        }
        [Test] public void GarbageNeverThrows() { var rnd = new System.Random(5); for (int n = 0; n < 20000; n++) { var b = new byte[rnd.Next(0, 90)]; rnd.NextBytes(b); var r = new WireReader(b, b.Length); AvatarFrame.Read(ref r); r.Str(32); r.V3(); r.F64(); Handshake.Read(b, out _); Beacon.Read(b, b.Length, out _, out _, out _); } }
        [Test] public void ShortPacketIsNotOk() { var r = new WireReader(new byte[] { 1, 2 }, 2); r.U32(); Assert.IsFalse(r.Ok); }
    }

    public class SmoothingTests
    {
        [Test] public void ClockAgreesOverABadLine()
        {
            const double offset = 5000.25; var c = new ClockSync(); var rnd = new System.Random(2); double now = 100;
            for (int i = 0; i < 60; i++) { double up = .04 + rnd.NextDouble() * .03, down = .04 + rnd.NextDouble() * .03; c.Add(now, now + up + offset, now + up + down); now += .25; c.Tick(.25f); }
            Assert.IsTrue(c.Ready); Assert.AreEqual(now + offset, c.Now(now), .012); Assert.AreEqual(.1f, c.Rtt, .04f);
        }
        [Test] public void SharedClockNeverRunsBackwards() { var c = new ClockSync(); var rnd = new System.Random(3); double last = 0, now = 0; for (int i = 0; i < 3000; i++) { now += .016; if (i % 15 == 0) { double a = rnd.NextDouble() * .2, b = rnd.NextDouble() * .2; c.Add(now - a - b, now - b + 40, now); } c.Tick(.016f); if (!c.Ready) continue; double t = c.Now(now); Assert.GreaterOrEqual(t, last); last = t; } }

        [TestCase(.03, .02, .02)] [TestCase(.08, .05, .05)] [TestCase(.15, .06, .10)]
        public void WalkingLooksSmooth(double delay, double jitter, double loss)
        {
            // a walk with turns at 2.6 m/s, sent 30 times a second, drawn at 60
            Vector3 Path(double t) => new((float)(6 * Math.Sin(t * .43)), 0, (float)(6 * Math.Cos(t * .43))); var line = new BadLine<(double, Vector3)>(7, delay, jitter, loss); var tr = new SnapshotTrack(1f / 30f); double next = 0; Vector3 last = default; bool have = false; float worstStep = 0, worstErr = 0;
            for (double now = 0; now < 40; now += 1 / 60.0)
            {
                if (now >= next) { line.Send(now, (now, Path(now))); next += 1 / 30.0; } foreach (var (t, p) in line.Arrived(now)) tr.Add(t, p, 0, 0, 0, now);
                if (now < 2 || !tr.Sample(now, 1 / 60f, out var o)) continue; if (have) worstStep = Mathf.Max(worstStep, (o.Pos - last).magnitude); last = o.Pos; have = true; float err = float.MaxValue; for (double b = 0; b < .5; b += .005) err = Mathf.Min(err, (o.Pos - Path(now - b)).magnitude); worstErr = Mathf.Max(worstErr, err);
            }
            Assert.IsTrue(have); Assert.Less(worstStep, .13f, "a frame may move at most three times the normal 4 cm"); Assert.Less(worstErr, .08f, "never off the path that was walked");
        }
        [Test] public void ATeleportIsNotDrawnAsASlide() { var tr = new SnapshotTrack(1f / 30f); double t = 0; for (; t < 1; t += 1 / 30.0) tr.Add(t, Vector3.zero, 0, 0, 0, t); bool jumped = false; for (; t < 2; t += 1 / 30.0) { tr.Add(t, new Vector3(50, 0, 0), 0, 0, 1, t); if (tr.Sample(t, 1 / 30f, out var o)) { Assert.IsTrue(o.Pos.x < .01f || o.Pos.x > 49.9f, o.Pos.x.ToString()); jumped |= o.Jumped; } } Assert.IsTrue(jumped); }
        [Test] public void StopsSoonWhenTheLineIsSilent() { var tr = new SnapshotTrack(1f / 30f); double t = 0; for (; t < 1; t += 1 / 30.0) tr.Add(t, new Vector3((float)t * 4, 0, 0), 0, 0, 0, t); Pose4 o = default; for (double s = t; s < t + 3; s += 1 / 60.0) tr.Sample(s, 1 / 60f, out o); Assert.Less(o.Pos.x, 4f * (1 + SnapshotTrack.MaxExtrapolate) + .05f); Assert.IsTrue(o.Stale); }
        [Test] public void TurnsTheShortWay() => Assert.AreEqual(2f, Mathf.Abs(Angles.Delta(359, 1)), .001f);
    }

    public class GazeTests
    {
        static SeenItem[] See(int id, byte step) => new[] { new SeenItem { Id = (ushort)id, Step = step } }; static readonly SeenItem[] none = new SeenItem[1];

        [Test] public void AReportFreezesForAtLeast150Ms()
        {
            var g = new GazeLedger(); g.Observe(0, Vector3.zero, 0, 0, 1); Assert.IsFalse(g.Frozen(0, 1)); g.Report(1, 1, See(0, g.StepOf(0)), 1); Assert.IsTrue(g.Frozen(0, 1)); Assert.IsTrue(g.Frozen(0, 1.149));
            g.Report(2, 1.05, none, 0); Assert.IsTrue(g.Frozen(0, 1.14)); Assert.IsFalse(g.Frozen(0, 1.30));
        }
        [Test] public void AnOldReportCannotUndoANewOne() { var g = new GazeLedger(); g.Observe(0, Vector3.zero, 0, 0, 1); Assert.IsTrue(g.Report(10, 1, See(0, 0), 1)); Assert.IsFalse(g.Report(9, 1.01, none, 0)); Assert.IsTrue(g.Frozen(0, 1.1)); }
        [Test] public void AStepNobodySawIsTakenBack()
        {
            var g = new GazeLedger(); g.Observe(0, Vector3.zero, 0, 0, 1); byte before = g.StepOf(0); g.Observe(0, new Vector3(1, 0, 0), 0, 1, 2); g.Report(1, 1.12, See(0, before), 1);
            Assert.IsTrue(g.WantsRewind(0, before, 1.12, out var p, out _)); Assert.AreEqual(Vector3.zero, p); g.Rewound(0, 3); Assert.AreEqual(before, g.StepOf(0)); Assert.IsFalse(g.WantsRewind(0, before, 1.13, out _, out _));
        }
        [Test] public void AHeldFigureWaits() { var h = new HeldStep(); Assert.IsTrue(h.Offer(1, true)); Assert.IsFalse(h.Offer(2, true)); Assert.AreEqual(1, h.Shown); Assert.IsTrue(h.Offer(2, false)); Assert.AreEqual(2, h.Shown); }

        /// <summary>The promise of the whole game, over a bad line: no figure is ever seen moving by the guest, and it still gets closer.</summary>
        [TestCase(.02, .01, .01, 1)] [TestCase(.06, .04, .05, 2)] [TestCase(.12, .06, .10, 3)] [TestCase(.20, .10, .20, 4)]
        public void NobodyEverSeesAFigureMove(double delay, double jitter, double loss, int seed)
        {
            var g = new GazeLedger(); var up = new BadLine<(ushort seq, bool sees, byte step)>(seed, delay, jitter, loss); var down = new BadLine<(ushort seq, byte step, float x)>(seed + 50, delay, jitter, loss); var rnd = new System.Random(seed);
            float hostX = 0; ushort snap = 0, seq = 0, lastSnap = 0; byte wanted = 0; float wantedX = 0, shownX = 0; var held = new HeldStep(); bool look = false, was = false; double flip = 0, nextStep = 0, nextSnap = 0, nextUp = 0; int seenMoves = 0, steps = 0, back = 0; g.Observe(0, Vector3.zero, 0, 0, 1);
            for (double now = 0; now < 300; now += 1 / 60.0)
            {
                if (now >= flip) { look = !look; flip = now + (look ? .3 + rnd.NextDouble() * 1.5 : .2 + rnd.NextDouble() * 1.8); }
                // host
                foreach (var r in up.Arrived(now)) { var it = See(0, r.step); if (g.Report(r.seq, now, it, r.sees ? 1 : 0) && r.sees && g.WantsRewind(0, r.step, now, out var p, out _)) { hostX = p.x; g.Rewound(0, (ushort)(snap + 1)); back++; } }
                if (now >= nextStep && !g.Frozen(0, now)) { hostX += 1; steps++; nextStep = now + .55; } g.Observe(0, new Vector3(hostX, 0, 0), 0, now, (ushort)(snap + 1));
                if (now >= nextSnap) { nextSnap += .05; snap++; down.Send(now, (snap, g.StepOf(0), hostX)); }
                // guest
                foreach (var s in down.Arrived(now)) if (lastSnap == 0 || AvatarFrame.Newer(s.seq, lastSnap)) { lastSnap = s.seq; wanted = s.step; wantedX = s.x; }
                float before = shownX; if (held.Offer(wanted, look)) shownX = wantedX; if (look && was && shownX != before) seenMoves++; was = look;
                if (now >= nextUp) { nextUp += 1 / 30.0; up.Send(now, (++seq, look, held.Shown)); }
            }
            Assert.AreEqual(0, seenMoves); Assert.Greater(steps - back, 40, "it must still come closer"); Assert.Less(Mathf.Abs(hostX - shownX), 4.01f, "both machines must agree about where it is");
        }
        [Test] public void PeekyFollowsWhoeverLookedLast()
        {
            var a = new AttentionRace(); for (int i = 0; i < 60; i++) a.Tick(.02f, true, false, .5f); Assert.IsFalse(a.PartnerOwns); for (int i = 0; i < 60; i++) a.Tick(.02f, true, true, .5f); Assert.IsTrue(a.PartnerOwns);
            for (int i = 0; i < 60; i++) a.Tick(.02f, false, false, .5f); Assert.IsTrue(a.PartnerOwns, "he remembers"); a.Release(); Assert.IsFalse(a.PartnerOwns);
        }
        [Test] public void AChatShortensOnlyTheTimeOfItsOwnPlayer()
        {
            var a = new AttentionRace(); for (int i = 0; i < 15; i++) a.Tick(.02f, true, true, .25f, .5f); Assert.IsFalse(a.PartnerOwns); float mine = First(.25f, .5f, true), theirs = First(.25f, .5f, false); Assert.AreEqual(.25f, mine, .03f); Assert.AreEqual(.5f, theirs, .03f);
            static float First(float own, float other, bool me) { var r = new AttentionRace(); for (int i = 1; i < 100; i++) { r.Tick(.02f, me, !me, own, other); if (me ? r.IFeed : r.TheyFeed) return i * .02f; } return 9f; }
        }
    }

    public class GuardTests
    {
        static AvatarFrame F(ushort seq, double t, Vector3 p) => new() { Seq = seq, Time = t, Pos = p, EyeHeight = 1.65f, Battery = 80, Sanity = 70, Hide = AvatarFrame.None, Carry = AvatarFrame.NoProp };
        [Test] public void OrdinaryWalkingPasses() { var g = new RemoteGuard(); for (int i = 0; i < 300; i++) { var f = F((ushort)(i + 1), i / 30.0, new Vector3(i * .15f, 0, 0)); Assert.IsTrue(g.Accept(ref f, i / 30.0 + .05, 1), i.ToString()); } Assert.IsFalse(g.Abusive); }
        [Test] public void FlyingThroughTheMallDoesNot() { var g = new RemoteGuard(); for (int i = 0; i < 900; i++) { var f = F((ushort)(i + 1), i / 30.0, new Vector3(i % 2 * 60, 0, 0)); if (g.Accept(ref f, i / 30.0, 1)) Assert.Less(f.Pos.x, 1f); } Assert.IsTrue(g.Abusive); }
        [Test] public void ALagSpikeIsForgiven() { var g = new RemoteGuard(); float x = 0; double t = 0; for (int n = 0; n < 5; n++) { bool back = false; x += 40; for (int i = 0; i < 300; i++) { t += 1 / 30.0; var f = F((ushort)(n * 300 + i + 1), t, new Vector3(x, 0, 0)); back = g.Accept(ref f, t, 1); } Assert.IsTrue(back); } Assert.IsFalse(g.Abusive); }
        [Test] public void NonsenseIsRefused() { var g = new RemoteGuard(); var f = F(1, 0, new Vector3(float.NaN, 0, 0)); Assert.IsFalse(g.Accept(ref f, 0, 1)); f = F(2, 0, new Vector3(9999, 0, 0)); Assert.IsFalse(g.Accept(ref f, 0, 1)); }
        [Test] public void Reach() { var g = new RemoteGuard(); Assert.IsFalse(g.CanReach(Vector3.zero)); var f = F(1, 0, Vector3.zero); g.Accept(ref f, 0, 1); Assert.IsTrue(g.CanReach(new Vector3(3, 1, 0))); Assert.IsFalse(g.CanReach(new Vector3(12, 1, 0))); }
        [Test] public void TheLimitHoldsAndRecovers() { var r = new RateLimit(10, 5); int n = 0; for (int i = 0; i < 100; i++) if (r.Take(0)) n++; Assert.AreEqual(5, n); Assert.IsTrue(r.Take(1)); }
        [TestCase("tandem.gate_1", true)] [TestCase("", false)] [TestCase("a b", false)] [TestCase("<b>", false)] [TestCase("../x", false)] public void Names(string s, bool ok) => Assert.AreEqual(ok, RemoteGuard.GoodName(s));
        [Test] public void TheDoor()
        {
            var host = new Hello { Protocol = Handshake.Protocol, Build = "1.0", Content = 5 }; var h = host; Assert.AreEqual(GateResult.Accept, Handshake.Decide(Handshake.Write(h), host, false, 0, out _)); Assert.AreEqual(GateResult.Full, Handshake.Decide(Handshake.Write(h), host, true, 77, out _)); h.Token = 77; Assert.AreEqual(GateResult.Rejoin, Handshake.Decide(Handshake.Write(h), host, true, 77, out _));
            h = host; h.Content = 6; Assert.AreEqual(GateResult.Content, Handshake.Decide(Handshake.Write(h), host, false, 0, out _)); h = host; h.Build = "0.9"; Assert.AreEqual(GateResult.Version, Handshake.Decide(Handshake.Write(h), host, false, 0, out _)); Assert.AreEqual(GateResult.NotOurs, Handshake.Decide(new byte[] { 1, 2, 3 }, host, false, 0, out _)); Assert.AreEqual(GateResult.NotOurs, Handshake.Decide(null, host, false, 0, out _));
        }
        [TestCase("192.168.1.42", 7777)] [TestCase("10.0.0.3", 7777)] [TestCase("172.20.5.9", 7780)] [TestCase("84.17.200.1", 50000)]
        public void CodesRoundTrip(string ip, int port) { var c = RoomCode.Encode(IPAddress.Parse(ip), (ushort)port); Assert.IsTrue(RoomCode.TryParse(" " + c.ToLowerInvariant() + " ", out var a, out var p), c); Assert.AreEqual(ip, a); Assert.AreEqual(port, p); }
        [Test] public void OneWrongLetterIsNoticed() { var c = RoomCode.Encode(IPAddress.Parse("192.168.1.42")).Replace("-", ""); int slipped = 0, n = 0; for (int i = 0; i < c.Length; i++) foreach (char x in "0123456789ABCDEFGHJKMNPQRSTVWXYZ") { if (x == c[i]) continue; n++; if (RoomCode.TryParse(c.Substring(0, i) + x + c.Substring(i + 1), out _, out _)) slipped++; } Assert.Less(slipped, n / 20); }
        [TestCase("192.168.1.5", true)] [TestCase("192.168.1.5:7790", true)] [TestCase("", false)] [TestCase("999.1.1.1", false)] [TestCase("hello there", false)] public void PlainAddresses(string s, bool ok) => Assert.AreEqual(ok, RoomCode.TryParse(s, out _, out _));
    }

    public class CoopRuleTests
    {
        [Test] public void PulledDownInTime() { var r = new RescueRules(); Assert.AreEqual(CatchOutcome.Posed, r.Catch(CoopRole.Zoe)); Assert.IsFalse(r.Tick(20)); Assert.IsFalse(r.Rescue(CoopRole.Zoe, 9)); Assert.IsTrue(r.Rescue(CoopRole.Zoe, 1.5f)); Assert.IsFalse(r.Any); Assert.AreEqual(CatchOutcome.Ignored, r.Catch(CoopRole.Zoe), "a moment of mercy"); r.Tick(RescueRules.Mercy + .1f); Assert.AreEqual(CatchOutcome.Posed, r.Catch(CoopRole.Zoe)); }
        [Test] public void BothCaughtOrTooLate() { var r = new RescueRules(); r.Catch(CoopRole.Danny); Assert.AreEqual(CatchOutcome.BothCaught, r.Catch(CoopRole.Zoe)); r.Reset(); r.Catch(CoopRole.Danny); Assert.IsFalse(r.Tick(29.9f)); Assert.IsTrue(r.Tick(.2f)); }
        [Test] public void TheGuestCatchesUpWithTheStory()
        {
            var order = new[] { "co1.01", "co1.02", "co1.03" }; var f = new StoryFollow(); f.HostBeat("co1.02", order, "co1.02"); for (int i = 0; i < 20; i++) Assert.AreEqual(FollowAction.None, f.Tick(1, "co1.02", false));
            f.HostBeat("co1.03", order, "co1.02"); int at = -1; for (int i = 0; i < 20 && at < 0; i++) if (f.Tick(1, "co1.02", false) == FollowAction.Start) at = i; Assert.That(at, Is.InRange(4, 8)); Assert.AreEqual("co1.03", f.Beat);
        }
        [Test] public void SecretsOpenTogetherAndCannotBeChanged() { var v = new SecretVault(); Assert.IsFalse(v.Lock("x", CoopRole.Danny, 1)); Assert.IsFalse(v.Read("x", out _, out _)); Assert.IsFalse(v.Lock("x", CoopRole.Danny, 0)); Assert.IsTrue(v.Lock("x", CoopRole.Zoe, 0)); Assert.IsTrue(v.Read("x", out int d, out int z)); Assert.AreEqual(1, d); Assert.AreEqual(0, z); }
        [Test] public void Meeting() { var m = new MeetBook(); Assert.IsFalse(m.Arrive("a", CoopRole.Danny)); m.Leave("a", CoopRole.Danny); Assert.IsFalse(m.Arrive("a", CoopRole.Zoe)); Assert.IsTrue(m.Arrive("a", CoopRole.Danny)); Assert.IsTrue(m.Both("a")); m.Forget("a"); Assert.IsFalse(m.Both("a")); }
        [Test] public void EveryClueBelongsToExactlyOne() { for (int s = 0; s < 500; s++) for (int n = 2; n < 9; n++) { var d = Trust.Clues(s, n, CoopRole.Danny); var z = Trust.Clues(s, n, CoopRole.Zoe); for (int i = 0; i < n; i++) Assert.AreNotEqual(d[i], z[i]); Assert.IsTrue(d.Any(x => x) && z.Any(x => x)); } }
        [Test] public void ExactlyOneFigureDiffers() { for (int s = 0; s < 500; s++) { var d = Trust.Figures(s, 12, 5, CoopRole.Danny); var z = Trust.Figures(s, 12, 5, CoopRole.Zoe); int diff = 0, at = -1; for (int i = 0; i < 12; i++) if (d[i] != z[i]) { diff++; at = i; } Assert.AreEqual(1, diff); Assert.AreEqual(Trust.OddIndex(s, 12), at); } }
        [Test] public void VisionsAreRareAndGoToTheLowerMind()
        {
            int danny = 0, zoe = 0; for (int s = 0; s < 40; s++) { var v = new VisionPlan(s); double last = -999; for (int i = 0; i < 36000; i++) if (v.Tick(.1f, true, 85, 20, out var o)) { Assert.Greater(i * .1 - last, VisionPlan.MinGap / 2); last = i * .1; if (o.For == CoopRole.Zoe) zoe++; else danny++; } }
            Assert.Greater(zoe, danny); Assert.Greater(danny, 0); var q = new VisionPlan(1); for (int i = 0; i < 20000; i++) Assert.IsFalse(q.Tick(.1f, false, 0, 0, out _));
        }
    }
}
