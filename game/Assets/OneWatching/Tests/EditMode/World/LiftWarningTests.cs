using NUnit.Framework;
using OneWatching.World;
namespace OneWatching.Tests
{
    public class LiftWarningTests
    {
        /// <summary>c4.24: between the call and the doors there is time to hear him and to step aside, and then he has time to get out.</summary>
        [Test] public void TheLiftGivesAWarningBeforeItBringsHim()
        {
            var l = Layout.Load(); var p = new LiftPlan(l, l.Lifts["lift"]); int top = p.Halts.FindIndex(h => h.Storey == "C"), low = p.Halts.FindIndex(h => h.Storey == "B"); Assert.GreaterOrEqual(top, 0); Assert.GreaterOrEqual(low, 0); var r = new LiftRide(p); p.At = top; bool open = false, shut = true; r.Opens += h => { open = true; shut = false; }; r.Closes += _ => { open = false; shut = true; };
            r.Call(low); float t = 0f; while (!open && t < 60f) { r.Tick(.1f, false, shut); t += .1f; } Assert.AreEqual(low, p.At); Assert.Greater(t, 4.5f + 5f, "he hums for five seconds at the least"); t = 0f; while (open && t < 60f) { r.Tick(.1f, false, shut); t += .1f; } Assert.Greater(t, 5f, "the turn, and two metres to the door");
        }
    }
}
