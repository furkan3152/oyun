using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
namespace OneWatching.Tests
{
    public class EndingsLogicTests
    {
        static readonly string[] all = { Endings.RedLight, Endings.Viral, Endings.NumberEight, Endings.TakeHisHand };
        [Test] public void TheOfficersSpeakInOrderAndNeverTogetherWithTheRuler()
        {
            foreach (var e in all) foreach (bool again in new[] { false, true })
                {
                    var cut = EvidenceCut.For(e); var w = EvidenceCut.Words(e, again); for (int i = 1; i < w.Count; i++) Assert.Greater(w[i].at, w[i - 1].at, e + " word " + i); Assert.Less(w[^1].at, 1f, e); Assert.AreEqual("ep_01_detective_07", w.First(x => x.at == cut.RulerAt).ids[0]);
                    Assert.AreEqual(e == Endings.TakeHisHand ? "ep_01_detective_20" : again && e != Endings.RedLight ? "ep_01_detective_11" : "ep_01_detective_10", w[^1].ids[^1]);
                    float at = 0f; foreach (var c in cut.Clips) { Assert.AreEqual(at, c.From, 1e-4f); at = c.To; } Assert.AreEqual(1f, at, 1e-4f); Assert.AreEqual(e == Endings.TakeHisHand, w.All(x => !x.ids.Contains("ep_01_detective_09")));
                }
            Assert.AreEqual("ep_01_detective_26", EvidenceCut.Coda(true)[^1]); Assert.AreEqual("ep_01_detective_25", EvidenceCut.Coda(false)[^1]);
        }
        [Test] public void EveryClipIsFoundAndStaysInsideTheRecording() { foreach (var e in all) { var cut = EvidenceCut.For(e); for (float k = 0f; k <= 1f; k += 0.01f) { var c = cut.At(k, out float s); Assert.GreaterOrEqual(s, -1e-3f); Assert.LessOrEqual(s, (c.To - c.From) * cut.Seconds + 1e-3f); Assert.LessOrEqual(EvidenceCut.Into(12f, 15f, s), 12f); } } }
        static float Walk(LeadingHim r, System.Func<float, bool> leads, out float back) { back = 0f; float t = 0f, was = 0f; while (!r.There && t < 300f) { r.Tick(leads(t), 0.02f); if (r.Way < was) back += was - r.Way; was = r.Way; t += 0.02f; } return t; }
        [Test] public void HeLeadsHimInAMinuteWhateverHeDoes()
        {
            var a = new LeadingHim(11.5f, 2.2f, 8.3f); float t = Walk(a, _ => true, out _); Assert.That(t, Is.InRange(19f, 32f), "leads"); Assert.AreEqual(2, a.Pulls); var b = new LeadingHim(11.5f, 2.2f, 8.3f); t = Walk(b, _ => false, out float back); Assert.That(t, Is.InRange(38f, 75f), "does nothing"); Assert.AreEqual(2, b.Pulls); Assert.That(back, Is.InRange(0.9f, 1.45f), "both pulls take him back a little"); Assert.IsTrue(b.There);
            var c = new LeadingHim(11.5f, 2.2f, 8.3f); t = Walk(c, s => (int)(s * 2f) % 2 == 0, out _); Assert.Less(t, 80f, "taps");
        }
        [Test] public void TheHandGoesUpOnlyWhileSheLooksAway() { var h = new RaisedHand(); Assert.IsFalse(h.Press(true)); for (int i = 1; i <= 3; i++) { h.LooksAway(); Assert.IsTrue(h.Press(false)); Assert.IsFalse(h.Press(false), "once each time"); Assert.AreEqual(i, h.Raised); } Assert.IsTrue(h.Up); Assert.IsFalse(h.Finish()); var g = new RaisedHand(); int n = 0; while (g.Finish()) n++; Assert.AreEqual(3, n); Assert.IsFalse(g.Moved); }
        [Test] public void WhoOnlyWaitsIsWalked() { var s = new HeavySteps(); float t = 0f; while (s.Taken < 4 && t < 60f) { s.Tick(false, 0.02f); t += 0.02f; } Assert.AreEqual(4, s.Taken); Assert.That(t, Is.InRange(HeavySteps.Alone, 48f)); var q = new HeavySteps(); t = 0f; while (q.Taken < 4 && t < 60f) { q.Tick(true, 0.02f); t += 0.02f; } Assert.Less(t, 5f); }
        [Test] public void LookingNeverMakesItEndless() { var l = new LettingGo(); float t = 0f; while (!l.Done && !l.TooLong && t < 400f) { l.Tick(true, 0.05f); t += 0.05f; } Assert.IsTrue(l.TooLong); var m = new LettingGo(); t = 0f; while (!m.Done && t < 400f) { m.Tick(false, 0.05f); t += 0.05f; } Assert.AreEqual(LettingGo.First, t, 0.2f); Assert.IsFalse(m.TooLong); }
        [Test] public void TheClockIsTheLastStripe() { for (int n = 8; n < 40; n += 7) for (int last = 0; last < n; last++) for (float k = 0.05f; k < 1f; k += 0.05f) for (int i = 0; i < n; i++) if (i != last) Assert.GreaterOrEqual(Louvre.Slat(i, n, last, k) + 1e-4f, Louvre.Slat(last, n, last, k)); }
        [Test] public void ThePictureNeverGoesUpAgain() { float was = 2.7f; for (float t = 0f; t < 6f; t += 0.02f) { float h = PictureSinks.At(t, 2.7f, 0.95f, 2.4f); Assert.LessOrEqual(h, was + 1e-4f); was = h; } Assert.AreEqual(0.95f, was, 1e-3f); }
    }
}
