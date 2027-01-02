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
        static System.Collections.Generic.IEnumerable<(string, Layout)> World() => Malls.All.Where(m => m.l.Has("storage_center"));
    }
}
