using NUnit.Framework;
namespace OneWatching.Tests
{
    /// <summary>c4.05: eight monitors and one who feels when somebody stares.</summary>
    public class FollowTests
    {
        const float Dt = 1 / 30f; static LensPatience Look(LensPatience m, bool on, float seconds) { for (float t = 0f; t < seconds; t += Dt) m.Tick(on, Dt); return m; }

        [Test] public void GlancesCostNothing()
        {
            var m = new LensPatience(3.4f, 2.1f); Assert.IsFalse(m.Found); for (int i = 0; i < 20; i++) { Look(m, true, 2.5f); Assert.AreEqual(LensPatience.Mood.Calm, m.Now, $"glance {i}"); Look(m, false, 1.4f); } Assert.IsTrue(m.Found);
        }
        [Test] public void HeWarnsBeforeHeComes()
        {
            foreach (var (feels, grace) in new[] { (4.2f, 2.6f), (3.4f, 2.1f), (2.6f, 1.7f) }) // the three difficulties
            {
                var m = new LensPatience(feels, grace); Look(m, true, feels + .2f); Assert.AreEqual(LensPatience.Mood.Feels, m.Now); Look(m, false, .8f); Look(m, true, .3f); Assert.AreNotEqual(LensPatience.Mood.Turned, m.Now, "whoever looks away at the warning keeps his picture"); Look(m, false, 2.5f); Assert.AreEqual(LensPatience.Mood.Calm, m.Now);
                Look(m, true, feels + grace + .2f); Assert.AreEqual(LensPatience.Mood.Turned, m.Now);
            }
        }
        [Test] public void AWallStaysAWall() { var m = Look(new LensPatience(2f, 1f), true, 4f); Assert.AreEqual(LensPatience.Mood.Turned, m.Now); Look(m, false, 60f); Assert.AreEqual(LensPatience.Mood.Turned, m.Now); Assert.IsFalse(m.Tick(true, Dt)); }
        [Test] public void EveryChangeIsToldOnce() { var m = new LensPatience(2f, 1f); int told = 0; for (float t = 0f; t < 6f; t += Dt) if (m.Tick(true, Dt)) told++; Assert.AreEqual(2, told, "he feels it, he comes"); }
    }
}
