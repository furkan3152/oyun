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

        static NightPanels With(params string[] on) { var p = new NightPanels(); foreach (var id in on) p.Assume(id, true); return p; }
        [Test] public void WhoHoldsTheShutter()
        {
            Assert.AreEqual(ShutterMotor.Can.Nothing, ShutterMotor.Now(With())); Assert.AreEqual(ShutterMotor.Can.Nothing, ShutterMotor.Now(With(NightPanels.A)), "a motor wants the engine"); var p = With(NightPanels.A, NightPanels.Engine); Assert.AreEqual(ShutterMotor.Can.HeldDown, ShutterMotor.Now(p)); Assert.IsTrue(ShutterMotor.Brake(p));
            p.Undo(NightPanels.ConsoleFuse, "c4.05", "player"); Assert.AreEqual(ShutterMotor.Can.Up, ShutterMotor.Now(p)); p.Undo(NightPanels.A, "c4.05", "peeky"); Assert.AreEqual(ShutterMotor.Can.Nothing, ShutterMotor.Now(p)); Assert.IsFalse(ShutterMotor.Brake(p)); p.Work(NightPanels.A, "c4.07"); p.Undo(NightPanels.Motor, "c4.08", "peeky"); Assert.AreEqual(ShutterMotor.Can.Gone, ShutterMotor.Now(p));
        }
        [Test] public void DownIsPressedUpstairsAndHeDoesNotGetTired()
        {
            var m = new ShutterMotor(); Assert.AreEqual(ShutterMotor.Tell.Click, m.Tick(ShutterMotor.Can.Nothing, true, .1f)); Assert.AreEqual(ShutterMotor.Tell.None, m.Tick(ShutterMotor.Can.Nothing, true, .1f), "one click"); m = new ShutterMotor(); float top = 0; var told = new System.Collections.Generic.List<ShutterMotor.Tell>();
            for (int i = 0; i < 400 && m.Falls < 2; i++) { var t = m.Tick(ShutterMotor.Can.HeldDown, true, .05f); if (t != ShutterMotor.Tell.None) told.Add(t); top = Mathf.Max(top, m.Turns); } Assert.AreEqual(2, m.Falls); Assert.LessOrEqual(top, ShutterMotor.Never); CollectionAssert.AreEqual(new[] { ShutterMotor.Tell.Runs, ShutterMotor.Tell.Turned, ShutterMotor.Tell.Shut, ShutterMotor.Tell.Runs, ShutterMotor.Tell.Turned, ShutterMotor.Tell.Shut }, told);
            var d = new ShutterDial(); d.Set(ShutterMotor.Never, false); Assert.Less(d.Height * 3f, .2f, "never more than twenty centimetres"); m = new ShutterMotor(); m.Tick(ShutterMotor.Can.HeldDown, true, 1f); Assert.AreEqual(ShutterMotor.Tell.Turned, m.Tick(ShutterMotor.Can.HeldDown, false, .1f), "let go and it goes down as well");
        }
        [Test] public void WhenItLiesOnTheFloorItIsQuiet([Values(.02f, 1 / 60f, 1 / 144f, .0333f)] float dt)
        {
            for (int held = 1; held < 200; held += 3)
            {
                var m = new ShutterMotor(); for (int i = 0; i < held; i++) m.Tick(ShutterMotor.Can.HeldDown, true, dt); int told = 0; float dial = m.Turns;
                for (int i = 0; i < 1500; i++) { if (!m.Running && !m.Falling) m.Turns = dial; float was = m.Turns; if (m.Tick(ShutterMotor.Can.HeldDown, false, dt) != ShutterMotor.Tell.None) told++; if (m.Turns != was) dial = m.Turns; } // as NightWork drives it, with the dial of the door
                Assert.LessOrEqual(told, 2, $"let go after {held} steps of {dt}: it turns, it falls, and then nothing"); Assert.AreEqual(0f, dial, .011f);
            }
        }
        [Test] public void WithoutTheConsoleItRisesAsLongAsHeHolds()
        {
            var m = new ShutterMotor(); m.Tick(ShutterMotor.Can.Up, true, 3f); float at = m.Turns; Assert.AreEqual(ShutterMotor.Tell.Stops, m.Tick(ShutterMotor.Can.Up, false, .1f)); Assert.AreEqual(at, m.Turns); var t = ShutterMotor.Tell.None; for (int i = 0; i < 300 && t != ShutterMotor.Tell.Open; i++) t = m.Tick(ShutterMotor.Can.Up, true, .05f); Assert.AreEqual(ShutterDial.Full, m.Turns); Assert.AreEqual(ShutterMotor.Tell.Open, t);
        }
        [Test] public void OfTwoPeopleOnlyOneHasTheHandle()
        {
            ThingBook host = new(), guest = new(); var at = new Vector3(3, 0, -2);
            guest.Give("handle"); Assert.IsTrue(host.Theirs("handle", guest.At("handle"), at, 0, false)); Assert.AreEqual(ThingAt.Other, host.At("handle")); Assert.IsFalse(host.Has("handle"));
            Assert.IsTrue(guest.Theirs("handle", host.At("handle"), at, 0, true), "told what he knows"); Assert.IsTrue(guest.Has("handle"));
            guest.Lay("handle", at, 90f); host.Theirs("handle", ThingAt.Lies, at, 90f, false); Assert.AreEqual(at, host.Lies("handle")); Assert.IsTrue(host.Give("handle")); Assert.IsTrue(guest.Theirs("handle", ThingAt.With, at, 0, true)); Assert.AreEqual(ThingAt.Other, guest.At("handle"));
            // both reach for it in the same moment: the host keeps it, on both machines
            host = new(); guest = new(); host.Give("can"); guest.Give("can"); Assert.IsFalse(host.Theirs("can", ThingAt.With, at, 0, false)); Assert.IsTrue(guest.Theirs("can", ThingAt.With, at, 0, true)); Assert.IsTrue(host.Has("can")); Assert.AreEqual(ThingAt.Other, guest.At("can"));
            // the friend leaves with the only handle in his bag
            Assert.IsTrue(guest.Alone()); Assert.AreEqual(ThingAt.Hook, guest.At("can")); Assert.IsFalse(guest.Alone());
        }
        [Test] public void EveryThingIsSomewhereAndADeathPutsItBack()
        {
            var b = new ThingBook(); Assert.AreEqual(ThingAt.Hook, b.At("handle")); Assert.IsTrue(b.Give("handle")); Assert.IsFalse(b.Give("handle")); string checkpoint = SaveJson.Text(b); b.Lay("handle", new Vector3(3, 0, -2), 90f); b.HookAt("handle", "info_hook"); b.NeedAt("can", "generator_door"); Assert.IsFalse(b.Has("handle")); Assert.AreEqual(new Vector3(3, 0, -2), b.Lies("handle"));
            var later = SaveJson.Parse<ThingBook>(SaveJson.Text(b)); Assert.AreEqual(ThingAt.Lies, later.At("handle")); Assert.AreEqual(90f, later.Yaw("handle")); Assert.AreEqual("info_hook", later.Hook("handle")); Assert.AreEqual("generator_door", later.Need("can")); Assert.IsTrue(later.Back("handle")); Assert.IsTrue(later.Take("handle")); Assert.AreEqual(ThingAt.Gone, later.At("handle")); Assert.IsTrue(SaveJson.Parse<ThingBook>(checkpoint).Has("handle")); Assert.IsTrue(ThingBook.TwoHands("fuel_can")); Assert.IsFalse(ThingBook.TwoHands("winding_handle"));
        }
    }
}
