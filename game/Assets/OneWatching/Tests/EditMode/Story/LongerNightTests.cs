using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
namespace OneWatching.Tests
{
    /// <summary>The scenes of chapters 4 and 5 in which somebody is in the way: what they need of the building, so that there is always a way round.</summary>
    public class LongerNightTests
    {
        static Vector3 At(Layout l, string id) => l.Anchors[id].Pos; static float Flat(Vector3 a, Vector3 b) { a.y = b.y = 0f; return Vector3.Distance(a, b); }

        /// <summary>c4.24: whoever lets him out of the lift stands in the dark of another bay than those he walks through, and is there before the doors open.</summary>
        [Test] public void BesideHisWayThereIsADarkBay()
        {
            var l = Layout.Load(); Vector3 lift = At(l, "lift_b_e_door"), door = At(l, "park_door"), aside = door + new Vector3(2.9f, .5f, 9f), wagon = At(l, "park_wagon"); Assert.AreEqual("car_park", l.RoomAt(aside)); Assert.Less((Flat(lift, door) + Flat(door, aside)) / 2.6f, 9.5f + 1.6f + Flat(lift, door) / 1.55f - 6f, "on foot, and still for six seconds"); var way = wagon - door; way.y = 0f; var to = aside - door; to.y = 0f; Assert.Greater((to - Vector3.Project(to, way)).magnitude, 7f);
        }

        /// <summary>c5.02: he comes from in front, far enough away, and the corridor is nearer than he is.</summary>
        [Test] public void TheCorridorIsNearerThanHeIs()
        {
            var l = Layout.Load(); Vector3 corner = At(l, "gallery_s") + new Vector3(12.6f, 0f, .1f), ahead = At(l, "gallery_s") + new Vector3(-5f, 0f, 0f), mouth = l.Doors["d_exit_corr"].Pos; Assert.Greater(Flat(corner, ahead), 14f); Assert.Less(Flat(corner, mouth), Flat(ahead, mouth) - 5f); Assert.AreEqual("concourse_f", l.RoomAt(ahead + Vector3.up * .5f));
        }
        /// <summary>The way out is none, and beside it there is a dark room one can wait in: with a door on that corridor, and a place he does not see from the corridor.</summary>
        [Test] public void BesideTheFalseWayOutIsARoom()
        {
            var l = Layout.Load(); Assert.AreEqual("exit_lobby", l.RoomAt(At(l, "exit_door") + Vector3.up * .5f)); Assert.IsTrue(l.Doors["d_exit"].Exterior); var d = l.Doors["d_firstaid"].Pos + Vector3.up * .5f; var n = new HashSet<string> { l.RoomAt(d + Vector3.forward * .6f), l.RoomAt(d + Vector3.back * .6f) }; CollectionAssert.AreEquivalent(new[] { "exit_corridor", "first_aid" }, n);
            var dark = At(l, "first_aid_bed") + new Vector3(.9f, .5f, 0f); Assert.AreEqual("first_aid", l.RoomAt(dark)); Assert.Greater(Flat(dark, l.Doors["d_firstaid"].Pos), 4.6f); Assert.AreEqual("exit_corridor", l.RoomAt(At(l, "exit_door") + new Vector3(-6f, .5f, 3.5f)));
        }
    }
}
