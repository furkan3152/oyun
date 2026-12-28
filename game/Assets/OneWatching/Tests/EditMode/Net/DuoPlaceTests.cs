using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using OneWatching.Coop;
using UnityEngine;
namespace OneWatching.Tests
{
    /// <summary>Where he puts somebody down, and how the figure in the friend's clothes gets about.</summary>
    public class DuoPlaceTests
    {
        static readonly List<(string id, Vector3 pos, float yaw)> three = new() { ("a", new(0, 0, 0), 0), ("b", new(50, 0, 0), 0), ("c", new(0, 4.8f, 2), 0) };
        [Test] public void NearHimButWithinReachOfTheFriend() { Assert.AreEqual(0, PutPlaces.Pick(three, new(3, 0, 0), new Vector3(20, 0, 0))); Assert.AreEqual(1, PutPlaces.Pick(three, new(3, 0, 0), new Vector3(60, 0, 0)), "too far for the friend"); Assert.AreEqual(1, PutPlaces.Pick(three, new(0, 0, 0), new Vector3(200, 0, 0)), "then at least the nearest for him"); Assert.AreEqual(0, PutPlaces.Pick(three, new(3, 0, 0), null)); Assert.AreEqual(-1, PutPlaces.Pick(new List<(string, Vector3, float)>(), default, null)); }
        [Test] public void TheSameStoreyFirst() => Assert.AreEqual(2, PutPlaces.Pick(three, new(0, 4.8f, 0), new Vector3(0, 4.8f, 6)));
        [TestCase("chapel", false)] [TestCase("svc_nursery", false)] [TestCase("bellamys", true)] [TestCase(null, true)] public void NeverThere(string room, bool ok) => Assert.AreEqual(ok, PutPlaces.Allowed(room));

        /// <summary>From wherever somebody can stand, one place is within forty metres of the friend; both malls.</summary>
        [Test] public void APlaceIsNearFromEveryRoom()
        {
            foreach (var (name, l) in Malls.Night)
            {
                var all = PutPlaces.All(l); Assert.GreaterOrEqual(all.Count, 5, name); Assert.IsTrue(all.All(p => PutPlaces.Allowed(l.TryGet(p.id, out var a) ? a.Room : null)), name);
                var far = l.Rooms.Values.Where(r => !r.Outdoor && all.Min(p => new Vector2(p.pos.x - r.Center.x, p.pos.z - r.Center.z).magnitude + Mathf.Abs(p.pos.y - r.Y) * 4f) > TuckRules.PutWithin).Select(r => r.Id).ToList(); Debug.Log($"{name}: {all.Count} places; farther than {TuckRules.PutWithin} m: {string.Join(", ", far)}"); Assert.Less(far.Count, l.Rooms.Count / 3, name);
            }
        }

        static float Walk(StandRules r, float way, float seconds, bool work, System.Func<float, bool> seen, List<float> steps = null) { for (float t = 0; t < seconds; t += .05f) { float go = r.Tick(.05f, seen(t), way, work, out bool jump); if (go > 0f && !jump) steps?.Add(go); way -= go; } return way; }
        [Test] public void ItStandsWhileSomebodyLooks() => Assert.AreEqual(12f, Walk(new StandRules(), 12f, 30f, false, _ => true));
        [Test] public void ItComesInStepsAndKeepsItsDistance() { var s = new List<float>(); Assert.AreEqual(2f, Walk(new StandRules(), 12f, 30f, false, _ => false, s), .06f); Assert.IsTrue(s.All(x => x <= StandRules.Step + .001f)); }
        [Test] public void AtTheWorkItStandsAtItsPlace() => Assert.LessOrEqual(Walk(new StandRules(), 9f, 30f, true, t => t % 3f < 1.5f), .2f);
        [Test] public void NobodyLeavesItBehind() => Assert.Less(Walk(new StandRules(), 140f, 2f, false, _ => false), StandRules.Far);
    }
}
