using System;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using Newtonsoft.Json.Linq;
using NUnit.Framework;
using OneWatching.Audio;
using UnityEngine;
namespace OneWatching.Tests
{
    /// <summary>Files under Assets, found from this source file so that the tests also run outside the Editor.</summary>
    static class TestFiles { public static string Path(string inAssets, [CallerFilePath] string here = "") { var d = System.IO.Path.GetDirectoryName(here); while (d != null && System.IO.Path.GetFileName(d) != "Assets") d = System.IO.Path.GetDirectoryName(d); return System.IO.Path.Combine(d ?? "Assets", inAssets); } }
    public class AudioLogicTests
    {
        [Test] public void TheFourthNoteWaitsUntilHeIsSafe()
        {
            var n = new FourNotes(); Assert.IsTrue(n.Allow(3)); n.Tick(.1f, true); for (int i = 0; i < 3; i++) Assert.IsTrue(n.Allow(i)); Assert.IsFalse(n.Allow(3)); Assert.IsTrue(n.Owed);
            float t = 0; while (!n.Tick(.1f, false)) { t += .1f; Assert.Less(t, 5); } Assert.GreaterOrEqual(t, FourNotes.SafeSeconds - .2f); Assert.IsFalse(n.Owed); Assert.IsFalse(n.Tick(.1f, false), "resolves once");
        }
        [Test] public void ALittleDangerRestartsTheWait() { var n = new FourNotes(); n.Tick(.1f, true); n.Allow(3); for (int i = 0; i < 20; i++) Assert.IsFalse(n.Tick(.1f, false)); n.Tick(.1f, true); for (int i = 0; i < 20; i++) Assert.IsFalse(n.Tick(.1f, false)); }
        [Test] public void TheWorldLeavesLayerByLayer() { for (float a = 0; a <= 1; a += .01f) for (int i = 1; i < 5; i++) Assert.GreaterOrEqual(Subtraction.LayerGain(a, i, 5) + 1e-5f, Subtraction.LayerGain(a, i - 1, 5)); for (int i = 0; i < 5; i++) { Assert.AreEqual(1, Subtraction.LayerGain(0, i, 5), 1e-5f); Assert.AreEqual(0, Subtraction.LayerGain(1, i, 5), 1e-4f); } }
        [TestCase(1f, 120f, 4, .15, 1.0)] [TestCase(.5f, 120f, 4, .15, 2.0)] public void CuesChangeOnTheBar(float pitch, float bpm, int beats, double lead, double want) => Assert.AreEqual(want, BarClock.UntilBoundary(48000 * 3, 48000, pitch, bpm, beats, lead, 48000 * 16), 1e-6);
        [Test] public void ACueNeverStartsInThePast() { for (int s = 0; s < 48000 * 4; s += 777) Assert.GreaterOrEqual(BarClock.UntilBoundary(s, 48000, 1, 97, 4, .15, 48000 * 40), .15 - 1e-9); }
        [Test] public void TheHeartFollowsFear() { var calm = new BodyClock(); var scared = new BodyClock(); int a = 0, b = 0; for (int i = 0; i < 60 * 20; i++) { if (calm.Tick(1 / 60f, 0, 0, 0, false, 1) == BodyClock.Out.Lub) a++; if (scared.Tick(1 / 60f, 1, 1, 0, false, 1) == BodyClock.Out.Lub) b++; } Assert.Greater(b, a * 1.4f); Assert.Greater(scared.HeartLevel, calm.HeartLevel); }
        [Test] public void NothingIsEverLouderThanTheCeiling()
        {
            var l = new SafetyLimiter(); l.Setup(48000, 2); var r = new System.Random(3); var d = new float[1024]; float peak = 0; for (int k = 0; k < 300; k++) { float g = k % 40 < 4 ? 12 : 1; for (int i = 0; i < d.Length; i++) d[i] = (float)(r.NextDouble() * 2 - 1) * g; l.Process(d, 2); if (k > 0) peak = Mathf.Max(peak, d.Max(Mathf.Abs)); } Assert.LessOrEqual(peak, .9f); Assert.Greater(peak, .2f);
        }
        [Test] public void QuietSoundIsNotTouched() { var l = new SafetyLimiter(); l.Setup(48000, 1); var d = new float[4800]; for (int i = 0; i < d.Length; i++) d[i] = Mathf.Sin(i * .05f) * .1f; var c = (float[])d.Clone(); l.Process(d, 1); for (int i = 0; i + 96 < d.Length; i++) Assert.AreEqual(c[i], d[i + 96], 1e-4f); }
        [Test] public void StandInsAreAudibleAndClean() { foreach (var n in new[] { "scrape", "lens", "body_lub", "body_in", "mg_spark", "mg_main", "mg_crank_slip", "mg_done", "mg_hiss", "jingle_box_4" }) { var d = Synth.Render(n); Assert.IsNotNull(d, n); float p = d.Max(Mathf.Abs); Assert.That(p, Is.InRange(.08f, 1f), n); Assert.IsFalse(d.Any(float.IsNaN), n); Assert.Less(Mathf.Abs(d[d.Length - 1]), n.EndsWith("hiss") ? 1 : .05f, n + " ends with a click"); } }
        [Test] public void DangerSoundsAreCriticalAndCaptioned() { foreach (var n in new[] { "mannequin_scrape", "scrape", "peeky_step", "peeky_step_back", "lens" }) { var i = SoundTable.Of(n); Assert.IsTrue(i.Critical, n); Assert.AreEqual(0, i.Priority, n); Assert.IsNotNull(i.Caption, n); } }
        [Test] public void EveryCaptionHasItsLine() { var j = JObject.Parse(File.ReadAllText(TestFiles.Path("StreamingAssets/lines/ui_audio.json"))); foreach (var s in SoundTable.All) if (s.Caption != null) StringAssert.StartsWith("[", (string)j[s.Caption]?["text"] ?? "", s.Caption); }
    }

    public class RoomGraphTests
    {
        static Layout L => Layout.Parse(File.ReadAllText(TestFiles.Path("StreamingAssets/layout.json")));
        [Test] public void SoundFindsAWayBetweenAllOpenRooms() { var l = L; var g = new RoomGraph(l); var a = l.Get("atrium_center"); g.Solve(a.Room, a.Pos + Vector3.up * 1.6f); foreach (var id in new[] { "panel_bellamys", "security_desk", "food_center", "generator_main", "chapel_center", "cinema_screen" }) { var x = l.Get(id); Assert.Less(g.Evaluate(g.Room(x.Room), x.Pos).Distance, 150, id); } }
        [Test] public void AClosedDoorMufflesAndAnOpenOneDoesNot()
        {
            var l = L; var g = new RoomGraph(l); var ear = l.Get("bellamys_center"); var src = l.Get("atrium_center"); var p = g.Portals.Find(x => x.Door == "d_bellamys"); Assert.IsNotNull(p); foreach (var q in g.Portals) if (q.Door != null) q.Open = 0; g.Solve(ear.Room, ear.Pos + Vector3.up * 1.6f); var shut = g.Evaluate(g.Room(src.Room), src.Pos); p.Open = 1; g.Solve(ear.Room, ear.Pos + Vector3.up * 1.6f); var open = g.Evaluate(g.Room(src.Room), src.Pos); Assert.Greater(open.Gain, shut.Gain * 2); Assert.Greater(open.Cutoff, shut.Cutoff * 2); Assert.IsFalse(open.SameRoom);
        }
        [Test] public void InTheSameRoomNothingIsLost() { var l = L; var g = new RoomGraph(l); var a = l.Get("bellamys_center"); g.Solve(a.Room, a.Pos); var p = g.Evaluate(g.Room(a.Room), a.Pos + Vector3.right * 3); Assert.IsTrue(p.SameRoom); Assert.AreEqual(1, p.Gain, 1e-4f); Assert.AreEqual(3, p.Distance, .01f); }
    }
}
