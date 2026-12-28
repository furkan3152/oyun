using NUnit.Framework;
namespace OneWatching.Tests
{
    /// <summary>The live picture on the phone: as often as a cheap phone films, whatever the machine around it manages.</summary>
    public class LiveRateTests
    {
        [TestCase(30f, 8f)] [TestCase(30f, 10f)] [TestCase(60f, 14f)] [TestCase(144f, 14f)] public void ItKeepsItsRateAndNeverComesTwiceInARow(float frames, float rate)
        {
            var r = new LiveRate(); int n = 0, last = -9; for (int i = 0; i < frames * 20; i++) if (r.Due(1f / frames, rate)) { Assert.Greater(i - last, 1); last = i; n++; r.Done(rate); } Assert.AreEqual(rate, n / 20f, rate * .08f);
        }
        [Test] public void TheFirstPictureIsThereAtOnceAndALateOneWaits() { var r = new LiveRate(); Assert.IsTrue(r.Due(.016f, 14f)); Assert.IsTrue(r.Due(.016f, 14f), "another camera had the frame"); r.Done(14f); Assert.IsFalse(r.Due(.016f, 14f)); r.Restart(); Assert.IsTrue(r.Due(.016f, 14f)); }
        [Test] public void EveryLevelHasAPicture() { foreach (var t in Tiers.All) { Assert.That(t.LiveRate, Is.InRange(6f, 15f)); Assert.GreaterOrEqual(t.LiveLines, 140); Assert.GreaterOrEqual(t.LiveFar, 2 * 14f, "what counts as filmed is within 14 m"); } }
    }
}
