using System.Linq;
using NUnit.Framework;
using UnityEngine;
namespace OneWatching.Tests
{
    /// <summary>Whoever moves carries the number of the room he is in. It has to be the number the rooms themselves have.</summary>
    public class RoomLightTests
    {
        [Test] public void EveryRoomHasItsOwnNumberInTheOrderOfThePlan()
        {
            foreach (var (name, l) in Malls.All) { int i = 0; foreach (var r in l.Rooms.Values) { var p = new Vector3(r.XZ.center.x, r.Y + .05f, r.XZ.center.y); string there = l.RoomAt(p + Vector3.up * .3f); if (there == r.Id) Assert.AreEqual(i, RoomLight.At(l, p), $"{name}: {r.Id}"); else if (there != null) Assert.AreEqual(l.Rooms.Keys.ToList().IndexOf(there), RoomLight.At(l, p), $"{name}: {r.Id}, where {there} lies inside"); i++; } }
        }
        [Test] public void TheBedroomAndTheStreetComeAfterThem()
        {
            foreach (var (name, l) in Malls.All) { Assert.AreEqual(l.Rooms.Count, RoomLight.At(l, new Vector3(RoomLight.BedroomFrom + 50f, 0f, 0f)), name); var door = l.Get("main_doors"); var e = l.Rooms["entrance"].XZ; Assert.AreEqual(l.Rooms.Count + 1, RoomLight.At(l, new Vector3(door.Pos.x, 0f, e.yMin - 2f)), name + ": in front of the doors"); }
        }
        [Test] public void InTheMiddleOfAWallHeKeepsTheLightHeHad() { Assert.AreEqual(-1, RoomLight.At(null, Vector3.zero)); foreach (var (name, l) in Malls.All) Assert.AreEqual(-1, RoomLight.At(l, new Vector3(0f, -60f, 0f)), name); }
    }
}
