using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using NUnit.Framework;
using UnityEngine;
using OneWatching.Coop;
namespace OneWatching.Tests
{
    /// <summary>He, two pairs of eyes, and a line between two homes (16, 2.4).</summary>
    public class DuoNetTests
    {
        const float Dt = .02f; static PairGaze He(Difficulty d = Difficulty.Creator) => new() { Difficulty = d };
        static void Look(PairGaze g, float s, bool a, bool b, float rtt = 0f) { for (float t = 0; t < s - 1e-4f; t += Dt) g.Tick(Dt, a, b, 0f, rtt); }

        // ---- the rule of the four eyes
        [Test] public void OneLooksHeComesBothLookHeStandsBothStopHeWorks()
        {
            var g = He(); Look(g, 1f, true, false); Assert.AreEqual(PairPhase.To, g.Phase); Assert.AreEqual(0, g.Target); Look(g, 1f, true, true); Assert.AreEqual(PairPhase.Between, g.Phase); Assert.AreEqual(-1, g.Target); Look(g, 1f, false, false); Assert.AreEqual(PairPhase.Work, g.Phase);
        }
        [Test] public void WhenOneStopsHisHeadGoesFirst() { foreach (Difficulty d in Enum.GetValues(typeof(Difficulty))) { var g = He(d); Look(g, 2f, true, true); float t = 0f; while (g.Phase != PairPhase.To && t < 5f) { g.Tick(Dt, false, true, 0f, 0f); if (g.Phase == PairPhase.Turning) Assert.AreEqual(1, g.HeadAt); t += Dt; } Assert.AreEqual(PairLook.Gap + PairGaze.TurnTime(d), t, .1f, d.ToString()); Assert.AreEqual(1, g.Target); } }
        [Test] public void HisArmsComeUpOneAfterTheOther() { var g = He(); Look(g, 2.5f, true, true); Assert.AreEqual(0, g.Arms); Look(g, 1.5f, true, true); Assert.AreEqual(1, g.Arms); Look(g, 3f, true, true); Assert.AreEqual(2, g.Arms); Look(g, 1f, false, false); Assert.AreEqual(0, g.Arms); }
        /// <summary>Whoever keeps looking, on his own screen, is never told by the line that he did not (16, 2.4.1).</summary>
        [TestCase(0f, 0f)] [TestCase(.08f, .02f)] [TestCase(.2f, .05f)] public void ALineNeverSaysThatSomebodyDidNotLook(float rtt, float jitter)
        {
            var rnd = new System.Random(4); for (int run = 0; run < 40; run++)
            {
                var g = He(); var wire = new List<(float at, bool sees)>(); bool heard = false; float gap = 0f, nextGap = 3f; bool was = false;
                for (float t = 0; t < 30f; t += Dt)
                {
                    if (t > nextGap) { gap = (float)rnd.NextDouble() * .2f; nextGap = t + 1f + (float)rnd.NextDouble() * 2f; } gap -= Dt; bool sees = gap <= 0f; wire.Add((t + rtt / 2f + (float)rnd.NextDouble() * jitter, sees)); wire.Sort((x, y) => x.at.CompareTo(y.at)); while (wire.Count > 0 && wire[0].at <= t) { heard = wire[0].sees; wire.RemoveAt(0); }
                    g.Tick(Dt, true, heard, 0f, rtt); was |= g.Phase == PairPhase.Between; if (was) Assert.AreEqual(PairPhase.Between, g.Phase, $"run {run} at {t:0.00}: he came although both looked");
                }
                Assert.IsTrue(was);
            }
        }
        /// <summary>Every row of four pairs of answers, half a second each: both look, he stands; nobody looks any more, he works; and he never comes at once out of the middle.</summary>
        [Test] public void EveryRowOfLooks()
        {
            int n = 0; for (int code = 0; code < 1 << 12; code++)
            {
                var g = He(); var last = PairPhase.Work;
                for (int k = 0; k < 6; k++)
                {
                    bool a = (code >> k * 2 & 1) != 0, b = (code >> k * 2 + 1 & 1) != 0, came = g.Phase == PairPhase.To; for (int i = 0; i < 40; i++) { var p = g.Tick(Dt, a, b, 0f, 0f); if (last == PairPhase.Between && p == PairPhase.To) Assert.Fail("he came out of the middle at once"); last = p; n++; }
                    string at = $"row {code}, part {k}"; if (a && b) Assert.AreEqual(PairPhase.Between, g.Phase, at); else if (!a && !b) Assert.AreEqual(came ? PairPhase.To : PairPhase.Work, g.Phase, at); // whoever he is after has to lose him by the rules of the hunt
                    else Assert.IsTrue(g.Phase is PairPhase.To or PairPhase.Turning, at);
                }
            }
            Assert.Greater(n, 900000);
        }
        [Test] public void NobodyIsTakenWhoWasNotShownThatHeComes() { var g = He(); Look(g, 1f, false, true); Assert.IsFalse(g.MayGrab(1, 1f, .9f)); Assert.IsFalse(g.MayGrab(0, 1f, 5f)); Assert.IsFalse(g.MayGrab(1, 1.3f, 5f)); Assert.IsTrue(g.MayGrab(1, 1f, 1f)); }
        [Test] public void WhoeverIsNotThereHasNoEyes() { var g = He(); Look(g, 1f, true, true); g.Absent(1); Look(g, 1.5f, true, false); Assert.AreEqual(0, g.Target); g.Absent(0); Assert.AreEqual(PairPhase.Work, g.Phase); }
        [Test] public void TwiceInARowIsEnough() { var g = He(); g.Caught(1); Assert.IsFalse(g.Spares(1, true)); g.Caught(1); Assert.IsTrue(g.Spares(1, true)); Assert.IsFalse(g.Spares(1, false)); Assert.IsFalse(g.Spares(0, true)); }
        [Test] public void HeGoesToWhoeverWaits() { Assert.AreEqual(1, PairGaze.Prefer(.9f, .5f, 12f, .5f)); Assert.AreEqual(0, PairGaze.Prefer(.9f, .5f, 12f, 9f)); Assert.AreEqual(-1, PairGaze.Prefer(.1f, .2f, 0f, 0f)); Assert.AreEqual(1, PairGaze.Prefer(.1f, .5f, 0f, 20f)); }

        // ---- the number (16, 1.2.3)
        [Test] public void TheNumberIsTrue()
        {
            for (int k = 0; k < 32; k++) { var f = new WatchFacts { FriendHasMe = (k & 1) != 0, FriendHasEyes = (k & 2) != 0, FriendFilms = (k & 4) != 0, HeFaces = (k & 8) != 0, Off = (k & 16) != 0 }; var w = new Watchers(); for (int i = 0; i < 150; i++) w.Tick(Dt, f); bool friend = f.FriendHasMe && f.FriendHasEyes; Assert.AreEqual(f.Off ? -1 : (friend ? 1 : 0) + (f.HeFaces ? 1 : 0), w.Count, "row " + k); Assert.AreEqual(!f.Off && friend && f.FriendFilms, w.Rec, "row " + k); }
        }
        [Test] public void AGlanceDoesNotCount() { var w = new Watchers(); var f = new WatchFacts { FriendHasMe = true, FriendHasEyes = true }; for (float t = 0; t < .6f; t += Dt) w.Tick(Dt, f); f.FriendHasMe = false; for (float t = 0; t < .5f; t += Dt) { w.Tick(Dt, f); Assert.AreEqual(0, w.Count); } }

        // ---- finished instead of killed (16, 1.6)
        [Test] public void AFriendPullsHimOutInTwoSeconds() { var r = new TuckRules(); var m = Marks.None; Assert.AreEqual(TuckCue.None, r.Catch(1, "hide_bed_2", true)); Assert.IsTrue(r.Held(1)); float t = 0; while (r.Tick(1, Dt, new TuckInput { FriendHand = true, FriendDistance = 1.5f }, ref m) != TuckCue.Freed) { t += Dt; Assert.Less(t, 3f); } Assert.AreEqual(2f, t, .1f); Assert.IsTrue(r.InPeace(1) && r.InPeace(0)); Assert.AreEqual(TuckCue.None, r.Catch(1, "x", true)); Assert.IsFalse(r.Held(1)); Assert.AreEqual(Marks.None, m); }
        [Test] public void NobodyComesTheSongEndsAndHeWakes() { foreach (Difficulty d in Enum.GetValues(typeof(Difficulty))) { var r = new TuckRules { Difficulty = d }; var m = Marks.Band; r.Catch(0, "x", true); float t = 0; TuckCue c; bool marked = false; while (((c = r.Tick(0, .1f, new TuckInput { FriendDistance = 30f }, ref m)) & TuckCue.Over) == 0) { marked |= (c & TuckCue.Marked) != 0; t += .1f; Assert.Less(t, 200f); } Assert.AreEqual(TuckRules.Song(d), t, .3f); Assert.IsTrue(marked); Assert.AreEqual(Marks.Band | Marks.Gloves, m); } }
        [Test] public void EyesShutHeLeavesAndComesBack() { var r = new TuckRules(); var m = Marks.None; r.Catch(0, "x", true); var shut = new TuckInput { EyesShut = true, FriendDistance = 30f }; TuckCue c = 0; for (float t = 0; t < 4.2f; t += Dt) c |= r.Tick(0, Dt, shut, ref m); Assert.IsTrue((c & TuckCue.Leaves) != 0); Assert.IsFalse(r.HeIsThere(0)); Assert.IsTrue(r.Held(0)); c = 0; for (float t = 0; t < 20.2f; t += Dt) c |= r.Tick(0, Dt, shut, ref m); Assert.IsTrue((c & TuckCue.Returns) != 0); }
        [Test] public void BothOrAloneIsTheWholeScene() { var r = new TuckRules(); Assert.AreEqual(TuckCue.Both, r.Catch(0, "x", false)); Assert.IsFalse(r.Any); r.Catch(0, "x", true); Assert.AreEqual(TuckCue.Both, r.Catch(1, "y", true)); Assert.IsFalse(r.Any); }
        [Test] public void ThreeMarksAndNoMore() { var m = Marks.None; var got = new List<Marks>(); for (int i = 0; i < 5; i++) { var n = TuckRules.Next(m); got.Add(n); m |= n; } CollectionAssert.AreEqual(new[] { Marks.Band, Marks.Gloves, Marks.Stitch, Marks.None, Marks.None }, got); }
        [Test] public void ASleeveNeverHoldsForLong() { var s = new Sleeve(); s.Hold(); float t = 0; while (!s.Tick(Dt, true, false, out bool loud)) t += Dt; Assert.AreEqual(1f, t, .1f); s.Hold(); t = 0; bool l; while (!s.Tick(Dt, false, true, out l)) t += Dt; Assert.AreEqual(3f, t, .1f); Assert.IsTrue(l); }

        // ---- the line
        [Test] public void NobodyIsCaughtByALine() { var l = new LineWatch(); var at = new Dictionary<LinePhase, float>(); bool gone = false; for (float t = 0; t < 20f; t += Dt) { gone |= l.Tick(Dt); if (!at.ContainsKey(l.Phase)) at[l.Phase] = t; } Assert.IsTrue(gone); Assert.AreEqual(.5f, at[LinePhase.Absent], .05f); Assert.AreEqual(2f, at[LinePhase.Lost], .05f); Assert.AreEqual(15f, at[LinePhase.Gone], .05f); l.Heard(); Assert.AreEqual(LinePhase.Gone, l.Phase); l.Back(); Assert.IsTrue(l.MayCatch); }
        [Test] public void ABadLineKeepsWhatMustArriveInOrder()
        {
            var l = new BadLine(160f, 40f, .1f, 7); int sent = 0, next = 0, loose = 0; for (double t = 0; t < 40; t += .02) { if (t < 30) { l.Send(t, BitConverter.GetBytes(sent++), true); l.Send(t, BitConverter.GetBytes(-1), false); } while (l.Next(t, out var d, out bool sure)) { if (!sure) { loose++; continue; } Assert.AreEqual(next++, BitConverter.ToInt32(d, 0)); } } Assert.AreEqual(sent, next); Assert.AreEqual(.9f, loose / (float)sent, .04f);
        }
        [Test] public void AFrameHasFiftyBytes() { var w = new WireWriter(); w.Begin(Msg.Avatar); var f = new AvatarFrame { Seq = 7, Time = 12.5, Pos = new Vector3(1, 2, 3), Flags = AvatarFlags.Hand | AvatarFlags.SeesHim | AvatarFlags.Away, Wish = 0xABCD }; f.Write(w); Assert.LessOrEqual(w.Len, 50); var r = new WireReader(w.Buf, w.Len); r.U8(); var g = AvatarFrame.Read(ref r); Assert.IsTrue(r.Ok); Assert.AreEqual(f.Flags, g.Flags); Assert.AreEqual(f.Wish, g.Wish); }
        [Test] public void NobodySeesHimBehindHisBack() { var g = new RemoteGuard(); var f = new AvatarFrame { Seq = 1, Pos = Vector3.zero, EyeHeight = 1.65f, Yaw = 0f, Battery = 50, Sanity = 50 }; g.Accept(ref f, 0, 1); Assert.IsTrue(g.MayLookAt(new Vector3(0, 2, 10), 12f, 45f)); Assert.IsFalse(g.MayLookAt(new Vector3(0, 2, -10), 12f, 45f)); Assert.IsFalse(g.MayLookAt(new Vector3(0, 2, 90), 12f, 45f)); }

        // ---- carrying over a line: the drum stays in both pairs of hands, and nobody is pulled about (16, 2.4.8)
        [TestCase(0f)] [TestCase(.06f)] [TestCase(.15f)] public void ADrumBetweenTwoMachines(float rtt)
        {
            var c = new PairCarry(PairCarry.Drum); var a = new Vector3(0, 0, 0); var b = new Vector3(0, 0, 1.6f); var toB = new SnapshotTrack(1f / 30f); var toA = new SnapshotTrack(1f / 30f); var wireB = new BadLine(rtt * 1000f, 10f, .02f, 1); var wireA = new BadLine(rtt * 1000f, 10f, .02f, 2); float send = 0f, worst = 0f, worstPull = 0f; Vector3 seenB = b, seenA = a, lastWishB = Vector3.forward;
            static byte[] V(double t, Vector3 p) { var m = new byte[20]; BitConverter.GetBytes(t).CopyTo(m, 0); BitConverter.GetBytes(p.x).CopyTo(m, 8); BitConverter.GetBytes(p.y).CopyTo(m, 12); BitConverter.GetBytes(p.z).CopyTo(m, 16); return m; } static void In(BadLine l, SnapshotTrack t, double now) { while (l.Next(now, out var d, out _)) t.Add(BitConverter.ToDouble(d, 0), new Vector3(BitConverter.ToSingle(d, 8), BitConverter.ToSingle(d, 12), BitConverter.ToSingle(d, 16)), 0, 0, 0, now); }
            for (double t = 0; t < 40; t += Dt)
            {
                In(wireA, toB, t); In(wireB, toA, t); if (toB.Sample(t, Dt, out var pa)) seenA = pa.Pos; if (toA.Sample(t, Dt, out var pb)) seenB = pb.Pos; var wish = (int)(t / 7) % 3 == 1 ? Vector3.zero : lastWishB; var step = c.Tick(Dt, true, true, Vector3.forward, wish, Vector3.forward, out _); if (t < 2) continue;
                var pullA = c.Pull(a, seenB); var pullB = c.Pull(b, seenA); a += step + pullA * Dt; b += step + pullB * Dt; worstPull = Mathf.Max(worstPull, pullA.magnitude, pullB.magnitude); if (t > 4) worst = Mathf.Max(worst, Mathf.Abs((b - a).magnitude - PairCarry.Drum)); send -= Dt; if (send <= 0f) { send += 1f / 30f; wireA.Send(t, V(t, a), false); wireB.Send(t, V(t, b), false); }
            }
            Assert.Greater(a.z, 25f, "they got on"); Assert.Less(worst, .45f, "arms longer than arms"); Assert.LessOrEqual(worstPull, PairCarry.PullMax);
        }

        // ---- the router (16, 7.0)
        static readonly string about = "<?xml version=\"1.0\"?><root><device><serviceList><service><serviceType>urn:schemas-upnp-org:service:Layer3Forwarding:1</serviceType><controlURL>/l3</controlURL></service><service><serviceType>urn:schemas-upnp-org:service:WANIPConnection:1</serviceType><controlURL>/ctl/ip</controlURL></service></serviceList></device></root>";
        [Test] public void OnlyTheRouterThatAnsweredIsAsked()
        {
            var ip = IPAddress.Parse("192.168.1.1"); string R(string u) => "HTTP/1.1 200 OK\r\nLOCATION: " + u + "\r\n\r\n"; Assert.IsTrue(PortTalk.Location(R("http://192.168.1.1:5000/d.xml"), ip, out var at)); foreach (var u in new[] { "http://192.168.1.9:5000/d.xml", "http://example.org/d.xml", "https://192.168.1.1/d.xml", "file:///etc/passwd" }) Assert.IsFalse(PortTalk.Location(R(u), ip, out _), u); Assert.IsFalse(PortTalk.Location(R("http://8.8.8.8/d.xml"), IPAddress.Parse("8.8.8.8"), out _));
            Assert.IsTrue(PortTalk.Control(about, at, out var desk, out var s)); Assert.AreEqual("http://192.168.1.1:5000/ctl/ip", desk.ToString()); Assert.IsTrue(s.EndsWith("WANIPConnection:1")); Assert.IsFalse(PortTalk.Control(about.Replace("/ctl/ip", "http://10.0.0.7/x"), at, out _, out _));
        }
        [TestCase("84.17.200.1", true, LineKind.Open)] [TestCase("84.17.200.1", false, LineKind.House)] [TestCase("100.70.1.2", true, LineKind.Shared)] [TestCase("192.168.0.2", true, LineKind.Shared)] [TestCase(null, true, LineKind.House)] public void TheHonestSentence(string outer, bool opened, LineKind k) => Assert.AreEqual(k, PortTalk.Judge(opened, outer == null ? null : IPAddress.Parse(outer)));
        /// <summary>A small router on this machine: it is asked for one port, and the port is given back.</summary>
        [TestCase("84.17.200.1", LineKind.Open)] [TestCase("100.70.1.2", LineKind.Shared)] public void ARouterIsAskedAndGetsItsPortBack(string outer, LineKind kind)
        {
            var log = new List<string>(); var web = new TcpListener(IPAddress.Loopback, 0); web.Start(); int port = ((IPEndPoint)web.LocalEndpoint).Port; using var udp = new UdpClient(new IPEndPoint(IPAddress.Loopback, 0)); var find = (IPEndPoint)udp.Client.LocalEndPoint;
            _ = Task.Run(async () => { try { while (true) { var q = await udp.ReceiveAsync(); var a = Encoding.ASCII.GetBytes($"HTTP/1.1 200 OK\r\nLOCATION: http://127.0.0.1:{port}/d.xml\r\n\r\n"); await udp.SendAsync(a, a.Length, q.RemoteEndPoint); } } catch (Exception x) when (x is SocketException or ObjectDisposedException) { } });
            _ = Task.Run(async () => { try { while (true) { using var c = await web.AcceptTcpClientAsync(); var s = c.GetStream(); var b = new byte[8192]; int n = await s.ReadAsync(b, 0, b.Length); string q = Encoding.UTF8.GetString(b, 0, n); lock (log) log.Add(q); string body = q.StartsWith("GET") ? about : $"<s:Envelope><s:Body><NewExternalIPAddress>{outer}</NewExternalIPAddress></s:Body></s:Envelope>"; var a = Encoding.UTF8.GetBytes("HTTP/1.1 200 OK\r\nCONNECTION: close\r\n\r\n" + body); await s.WriteAsync(a, 0, a.Length); } } catch (Exception x) when (x is SocketException or ObjectDisposedException or IOException or InvalidOperationException) { } });
            var d = new PortDoor(IPAddress.Loopback, 1, find); Assert.IsTrue(Task.Run(() => d.Open(7777, IPAddress.Parse("192.168.1.42"))).Wait(9000)); Assert.AreEqual(kind, d.Line); if (kind == LineKind.Open) { Assert.AreEqual(outer, d.Outer.ToString()); Assert.AreEqual(7777, d.OuterPort); } d.Close(true); web.Stop();
            lock (log) { Assert.IsTrue(log.Exists(x => x.Contains("AddPortMapping") && x.Contains("<NewProtocol>UDP") && x.Contains("<NewInternalClient>192.168.1.42<"))); Assert.IsTrue(log.Exists(x => x.Contains("DeletePortMapping") && x.Contains("<NewExternalPort>7777<"))); }
        }
        [Test] public void NoRouterNoHarm() { var d = new PortDoor(IPAddress.Loopback, 1, new IPEndPoint(IPAddress.Loopback, 9)); Assert.IsTrue(Task.Run(() => d.Open(7777, IPAddress.Loopback)).Wait(12000)); Assert.AreEqual(LineKind.House, d.Line); }
    }
}
