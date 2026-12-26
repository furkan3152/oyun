using NUnit.Framework;
using UnityEngine;
namespace OneWatching.Tests
{
    public class NightThingsTests
    {
        [Test] public void TheShutterSlipsBackUntilHeLetsIt()
        {
            var d = new ShutterDial(); Assert.AreEqual(10f, d.Wind(10)); Assert.AreEqual(0f, d.Height); Assert.AreEqual(30f, d.Wind(200)); Assert.IsTrue(d.RunningBack); Assert.AreEqual(0f, d.Height, "forty turns are slack"); Assert.AreEqual(0f, d.Wind(5), "nobody holds it");
            float t = 0; while (!d.Tick(.1f)) { t += .1f; Assert.Less(t, 30f); } Assert.AreEqual(0f, d.Turns); Assert.IsFalse(d.RunningBack); Assert.Greater(t, 5f);
            d.Set(0, false, ShutterDial.FirstLight); d.Wind(500); Assert.AreEqual(42f, d.Turns); Assert.AreEqual(.3f, d.Percent, 1e-5f); Assert.Greater(d.Height, 0f); Assert.IsTrue(d.Done); Assert.IsFalse(d.Tick(1f)); d.Set(42, false); d.Wind(98); Assert.AreEqual(1f, d.Height); Assert.IsTrue(d.Done);
        }

        [Test] public void HePutsThingsBackAndNeverFurtherAway()
        {
            var p = new PutsBack(); var hook = new Vector3(0, 0, 0); var door = new Vector3(60, 0, 0); p.Hook("can", hook); Assert.AreEqual(hook, p.Place("can", new Vector3(30, 0, 0))); p.Need("can", door); Assert.AreEqual(door, p.Place("can", new Vector3(30, 0, 0)), "left half way it stands at the door"); Assert.AreEqual(hook, p.Place("can", new Vector3(-20, 0, 0)));
            for (int i = 0; i < 200; i++) Assert.IsFalse(p.Tick("can", 24f, false, 1f)); for (int i = 0; i < 89; i++) Assert.IsFalse(p.Tick("can", 26f, false, 1f)); Assert.IsFalse(p.Tick("can", 26f, true, 1f), "never before his eyes"); Assert.IsTrue(p.Tick("can", 26f, false, 1f)); Assert.IsFalse(p.Tick("can", 26f, false, 1f));
        }

        [Test] public void OneBookForAllPanels()
        {
            var p = new NightPanels(); Assert.AreEqual(NightPanels.A, p.WaitsFor(NightPanels.B)); Assert.IsFalse(p.Work(NightPanels.B, "c2.02")); Assert.IsFalse(p.On(NightPanels.B)); Assert.IsTrue(p.Work(NightPanels.A, "c2.05_bellamys")); Assert.IsTrue(p.Work(NightPanels.B, "c2.05")); Assert.IsTrue(p.Work(NightPanels.C, "c2.09"));
            Assert.IsFalse(p.OnAgain(NightPanels.A, "c4.05")); p.Undo(NightPanels.A, "c4.05_a_hand", "peeky"); Assert.IsFalse(p.On(NightPanels.A)); Assert.AreEqual("peeky", p.OffBy(NightPanels.A)); Assert.IsNull(p.WaitsFor(NightPanels.C), "what has worked once waits for nobody"); Assert.IsTrue(p.Work(NightPanels.A, "c4.06"), "whoever repairs it, in whatever beat"); Assert.IsTrue(p.OnAgain(NightPanels.A, "c4.05"));
        }
        [Test] public void AFuseTakenTooEarlyIsBack()
        {
            var p = new NightPanels(); Assert.IsTrue(p.On(NightPanels.ConsoleFuse)); p.Undo(NightPanels.ConsoleFuse, "c2.07", "player"); CollectionAssert.AreEqual(new[] { NightPanels.ConsoleFuse }, p.PutBack()); Assert.IsTrue(p.On(NightPanels.ConsoleFuse)); foreach (var x in p.Order) p.Work(x, "c3.07"); p.Undo(NightPanels.ConsoleFuse, "c4.05", "player"); Assert.IsEmpty(p.PutBack());
        }
        [Test] public void TheOrderOfPanelsComesFromTheFile() { var p = new NightPanels(); p.UseOrder(Layout.Parse(MallPlanTests.Mall)); CollectionAssert.AreEqual(new[] { "panel_one", "panel_two", "engine" }, p.Order); }
    }
}
