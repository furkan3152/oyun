using System.Linq;
using NUnit.Framework;
using UnityEngine;
namespace OneWatching.Tests
{
    /// <summary>c3.02: a row that is shut is shut, a row that has made room lets him through, and there is a way round at all times.</summary>
    public class StoreGapTests
    {
        const float Body = .6f; // his shoulders
        [Test] public void ShutIsShut() { Assert.Less(StoreGaps.Widest(StoreGaps.WideShut, -2.2f, 3.2f), Body); Assert.Less(StoreGaps.Widest(StoreGaps.NarrowShut, 6f, 8.8f), Body); }
        [Test] public void MadeRoomIsRoom() { Assert.Greater(StoreGaps.Widest(StoreGaps.WideOpen, -2.2f, 3.2f), Body + .3f); Assert.Greater(StoreGaps.Widest(StoreGaps.NarrowOpen, 6f, 8.8f), Body + .3f); }
        [Test] public void NobodyStandsInSomebodyElse()
        {
            foreach (var gap in new[] { StoreGaps.WideShut, StoreGaps.WideOpen, StoreGaps.NarrowShut, StoreGaps.NarrowOpen }) { Assert.AreEqual(gap.Length, gap.Distinct().Count()); var all = gap.Concat(StoreGaps.Row.Select(x => new Vector2(x, StoreGaps.Z))).ToList(); for (int i = 0; i < all.Count; i++) for (int k = i + 1; k < all.Count; k++) Assert.Greater(Vector2.Distance(all[i], all[k]), .44f, all[i] + " " + all[k]); }
            Assert.AreEqual(StoreGaps.WideShut.Length, StoreGaps.WideOpen.Length); Assert.AreEqual(StoreGaps.NarrowShut.Length, StoreGaps.NarrowOpen.Length);
        }
        [Test] public void TheWestWallStaysFree()
        {
            foreach (var (name, l) in World())
            {
                var c = l.Anchors["storage_center"].Pos; float x = c.x - 8.5f; // between the two at the west wall, who are in nobody's list
                foreach (var g in StoreGaps.WideShut.Concat(StoreGaps.NarrowShut).Concat(StoreGaps.WideOpen).Concat(StoreGaps.NarrowOpen)) Assert.Greater(Mathf.Abs(c.x + g.x - x), 2f);
                for (float z = c.z - 2f; z < c.z + 2f; z += .2f) foreach (var p in l.Props.Where(p => p.Solid && Mathf.Abs(p.Pos.y - c.y) < .5f)) Assert.IsFalse(Mathf.Abs(p.Pos.x - x) < p.Size.x / 2f + .25f && Mathf.Abs(p.Pos.z - z) < p.Size.z / 2f + .25f && Mathf.Abs(Mathf.DeltaAngle(p.Yaw, 0f)) % 180f < 5f, name + " " + p.Id);
            }
        }
        [Test] public void TheCoatsBarTheDoorAndThenTheyDoNot()
        {
            const float half = .76f, leaf = .9f; // half the rail, half the studio door
            foreach (var (name, l) in World())
            {
                var c = l.Anchors["storage_center"].Pos; float door = l.Doors["d_storage_studio"].Pos.z, shut = c.z - Ch3.railShut.y, open = c.z - Ch3.railOpen.y;
                Assert.Less(Mathf.Max(0f, leaf - Mathf.Abs(shut - door)) - half, Body, name + ": nobody squeezes past"); float free = Mathf.Abs(open - door) - half + leaf; Assert.Greater(free, 1.3f, name + ": room for whoever comes the other way");
                foreach (var at in new[] { shut, open }) foreach (var p in l.Props.Where(p => p.Solid && p.Id.StartsWith("mannequin_storage") && Mathf.Abs(p.Pos.y - c.y) < .5f)) Assert.IsFalse(Mathf.Abs(p.Pos.x - c.x - 9.3f) < .32f + Mathf.Min(p.Size.x, p.Size.z) / 2f - .02f && Mathf.Abs(p.Pos.z - at) < half + Mathf.Max(p.Size.x, p.Size.z) / 2f - .02f, name + " " + p.Id);
            }
        }
        // ---- the one who counts
        static (Tally t, System.Collections.Generic.List<(float at, Tally.Tell what)> told) Play(float seconds, System.Func<Tally, float, bool> moves, System.Func<Tally, bool> runs = null)
        {
            var y = new Tally(2.9f); var told = new System.Collections.Generic.List<(float, Tally.Tell)>(); const float dt = 1f / 30f; for (float s = 0f; s < seconds; s += dt) { var x = y.Tick(moves(y, s), runs?.Invoke(y) ?? false, dt); if (x != Tally.Tell.None) told.Add((s, x)); } return (y, told);
        }
        [Test] public void FourStrokesOneAcrossAndThenItListens()
        {
            var (y, told) = Play(13f, (_, _) => false); Assert.AreEqual(0, y.Strikes); CollectionAssert.AreEqual(new[] { Tally.Tell.Stroke, Tally.Tell.Stroke, Tally.Tell.Stroke, Tally.Tell.Stroke, Tally.Tell.Across, Tally.Tell.Listens, Tally.Tell.CountsOn }, told.Take(7).Select(x => x.what));
            Assert.Greater(told[5].at, 3f, "time to walk in");
        }
        [Test] public void WhoWalksWithTheChalkIsNeverHeard() { var (y, _) = Play(60f, (t, _) => !t.Listening); Assert.AreEqual(0, y.Strikes); Assert.Greater(y.Bundles, 6); }
        [Test] public void WhoStopsHalfASecondLateIsNotHeardEither() { float since = 0f; var (y, _) = Play(60f, (t, s) => { if (!t.Listening) since = s; return s - since < .7f; }); Assert.AreEqual(0, y.Strikes); }
        [Test] public void WhoWalksOnIsHeardInTheFirstSilence() { var (y, told) = Play(9f, (_, _) => true); Assert.AreEqual(1, y.Strikes); Assert.Greater(told.First(x => x.what == Tally.Tell.Heard).at, told.First(x => x.what == Tally.Tell.Listens).at, "never before it has listened"); }
        [Test] public void WhoRunsIsHeardOverTheChalk() { var (y, told) = Play(3f, (_, _) => true, _ => true); Assert.AreEqual(1, y.Strikes); Assert.Less(told.First(x => x.what == Tally.Tell.Heard).at, 1.5f); }
        [Test] public void ItReachesHimBeforeHeIsBored() { float far = 16f; int n = 0; while (far > 1.8f && n < 50) { far -= Mathf.Min(Tally.Stride(far), far - 1.1f); n++; } Assert.LessOrEqual(n, 7); Assert.GreaterOrEqual(n, 4); }

        static System.Collections.Generic.IEnumerable<(string, Layout)> World() => Malls.All.Where(m => m.l.Has("storage_center"));
    }
}
