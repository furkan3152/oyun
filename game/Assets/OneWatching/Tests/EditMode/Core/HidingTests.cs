using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
namespace OneWatching.Tests
{
    public class HidingTests
    {
        [Test] public void HeLearnsKindsNotPlaces()
        {
            var m = new HideMemory(); Assert.AreEqual(HideHabit.Elsewhere, m.Used("box")); Assert.IsNull(m.Favourite()); Assert.AreEqual(HideHabit.Touches, m.Used("box")); Assert.AreEqual("box", m.Favourite()); Assert.AreEqual(HideHabit.LooksFirst, m.Used("box")); Assert.AreEqual("box", m.First);
            Assert.AreEqual(HideHabit.Elsewhere, m.Used("rack"), "another kind is new to him"); Assert.AreEqual(HideHabit.Touches, m.Habit("box"), "and this one goes a step back"); Assert.IsNull(m.First); m.Used("rack"); Assert.AreEqual(HideHabit.Elsewhere, m.Habit("box")); m.Used("rack"); Assert.AreEqual("rack", m.Favourite(), "among equals the latest");
            var again = SaveJson.Parse<HideMemory>(SaveJson.Text(m)); Assert.AreEqual("rack", again.First); Assert.AreEqual(3, again.Uses("box"));
        }
        [Test] public void HeKeepsThePlacesThemselvesForTheTelevisions()
        {
            var m = new HideMemory(); m.Used("locker", "locker_b"); m.Used("booth", "booth"); m.Used("locker", "locker_b"); m.Used("pose"); CollectionAssert.AreEqual(new[] { "locker_b", "booth" }, m.Places, "the latest first, each once"); CollectionAssert.AreEqual(m.Places, SaveJson.Parse<HideMemory>(SaveJson.Text(m)).Places);
            for (int i = 0; i < 20; i++) m.Used("rack", "rack_" + i); Assert.AreEqual(8, m.Places.Count); Assert.AreEqual("rack_19", m.Places[0]);
        }
        [Test] public void AShiftedPlaceStaysWhereHeLeftIt() { HidePlaces.Clear(); try { var a = new Layout.Anchor { Id = "tent", Pos = new Vector3(3f, 0f, 1f) }; int v = HidePlaces.Version; HidePlaces.Move("tent", new Vector3(.5f, 0f, 0f)); Assert.AreEqual(new Vector3(3.5f, 0f, 1f), HidePlaces.At(a)); Assert.Greater(HidePlaces.Version, v); v = HidePlaces.Version; HidePlaces.Move("tent", new Vector3(.5f, 0f, 0f)); Assert.AreEqual(v, HidePlaces.Version, "nothing moved"); HidePlaces.Clear(); Assert.AreEqual(a.Pos, HidePlaces.At(a)); Assert.Greater(HidePlaces.Version, v); } finally { HidePlaces.Clear(); } }
        [Test] public void OccupiedPlacesAreTold() { var told = new List<string>(); void On(string id) => told.Add(id); Ev.HidePlaceChanged += On; try { HidePlaces.Clear(); HidePlaces.Occupy("a", "figure"); HidePlaces.Occupy("a", "figure"); Assert.IsFalse(HidePlaces.IsFree("a")); HidePlaces.Free("a"); HidePlaces.Free("a"); HidePlaces.Mark("b"); Assert.IsTrue(HidePlaces.Marked("b")); Assert.IsTrue(HidePlaces.IsFree("b")); CollectionAssert.AreEqual(new[] { "a", "a", "b" }, told); } finally { Ev.HidePlaceChanged -= On; HidePlaces.Clear(); } }
        [Test] public void HisFavouritePlaceStandsInTheFurnitureShop()
        {
            var l = new Layout(); foreach (var id in new[] { "hide_coats_19", "hide_bed_14", "hide_closet_14", "hide_shower" }) l.Hide[id] = new Layout.Anchor { Id = id }; l.Cover["hide_isle"] = new Layout.Anchor { Id = "hide_isle" };
            var m = new HideMemory(); Assert.IsNull(HideTwins.Of(m, l)); m.Used("under"); Assert.IsNull(HideTwins.Of(m, l), "once is no habit"); m.Used("under"); Assert.AreEqual("hide_bed_14", HideTwins.Of(m, l));
            for (int i = 0; i < 3; i++) m.Used("stall"); Assert.AreEqual("stall", m.Favourite()); Assert.IsNull(HideTwins.Of(m, l), "there it is the bathroom door"); for (int i = 0; i < 4; i++) m.Used("cover"); Assert.AreEqual("hide_isle", HideTwins.At(m, l).Id, "cover has a twin too");
            for (int i = 0; i < 5; i++) m.Used("deaf"); Assert.IsNull(HideTwins.Of(m, l), "a place that is not there is no twin"); foreach (var s in new[] { "rack", "rail", "curtain", "under", "box", "locker", "booth", "row", "ballpit", "sheet", "deaf", "cover", "pose" }) { var one = new HideMemory(); one.Used(s); one.Used(s); foreach (var id in new[] { "hide_closet_14" }) Assert.AreNotEqual(id, HideTwins.Of(one, l)); }
        }
        [Test] public void EveryKindHasATwinInTheNightMall()
        {
            foreach (var (name, l) in Malls.Night) foreach (var f in HideTwins.Families) { var a = HideTwins.For(f, l); Assert.IsNotNull(a, name + ": " + f); Assert.IsTrue(a.Room.StartsWith("home_", System.StringComparison.Ordinal), name + ": " + a.Id + " is in " + a.Room); }
            var own = Malls.Small; own.Hide["a"] = new Layout.Anchor { Id = "a" }; own.Twins["box"] = "a"; Assert.AreEqual("a", HideTwins.For("box", own).Id, "the layout says it"); own.Twins["box"] = HideTwins.Way; Assert.IsNull(HideTwins.For("box", own), "never the way");
        }
    }
}
