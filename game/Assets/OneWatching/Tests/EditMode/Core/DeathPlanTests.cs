using System.Linq;
using NUnit.Framework;
namespace OneWatching.Tests
{
    public class DeathPlanTests
    {
        [Test] public void EveryDeathHasItsPlaceInTheMall()
        {
            foreach (var (name, l) in Malls.All.Where(m => m.l.Deaths.Count > 0))
            {
                var steps = l.Steps.Select(s => s.Id).ToArray(); CollectionAssert.AreEquivalent(Enumerable.Range(1, 8).Select(i => i.ToString()), l.Deaths.Select(d => d.Id), name);
                foreach (var d in l.Deaths) { foreach (var r in d.Rooms) Assert.IsTrue(l.Rooms.ContainsKey(r), $"{name}: {d.Id} {r}"); foreach (var b in d.Beats) CollectionAssert.Contains(steps, b, d.Id); if (d.At != null) Assert.IsTrue(l.TryGet(d.At, out _) || l.Hide.ContainsKey(d.At), $"{name}: {d.Id} at {d.At}"); }
                foreach (var b in l.NoKill) { CollectionAssert.Contains(steps, b); Assert.IsFalse(l.Deaths.Any(d => d.Beats.Contains(b)), b); }
                Assert.AreEqual("2", DeathPlan.Of(l, "fitting", "c4.07_help_arrives")); Assert.AreEqual("1", DeathPlan.Of(l, "concourse_g", "c4.02_tv_wall")); Assert.AreEqual("8", DeathPlan.Of(l, "concourse_g", "c5.02_the_loop")); Assert.AreEqual("1", DeathPlan.Of(l, null, "c9.99"));
                Assert.IsTrue(DeathPlan.Learns(l, "c2.05_bellamys_three_wires")); Assert.IsFalse(DeathPlan.Learns(l, "c2.07_arcade_noise"));
            }
        }
        [Test] public void AMallWithoutTheListKeepsTheHugAndTheGrab() { var l = Malls.Small; Assert.IsNull(DeathPlan.Of(l, "hall", "c4.02")); Assert.IsFalse(DeathPlan.Learns(l, "c2.05")); l.Deaths.Add(new Layout.DeathDef { Id = "1", Rooms = new string[0], Beats = new string[0] }); l.Deaths.Add(new Layout.DeathDef { Id = "8", Anywhere = true, Rooms = new string[0], Beats = new[] { "c5.02" } }); l.Deaths.Add(new Layout.DeathDef { Id = "2", Rooms = new[] { "hall" }, Beats = new string[0] }); Assert.AreEqual("8", DeathPlan.Of(l, "hall", "c5.02_the_loop")); Assert.AreEqual("2", DeathPlan.Of(l, "hall", "c5.01")); Assert.AreEqual("1", DeathPlan.Of(l, "back", "c5.01")); }
    }
}
