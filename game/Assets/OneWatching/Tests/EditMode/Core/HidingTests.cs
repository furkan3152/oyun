using System.Collections.Generic;
using NUnit.Framework;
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
        [Test] public void OccupiedPlacesAreTold() { var told = new List<string>(); void On(string id) => told.Add(id); Ev.HidePlaceChanged += On; try { HidePlaces.Clear(); HidePlaces.Occupy("a", "figure"); HidePlaces.Occupy("a", "figure"); Assert.IsFalse(HidePlaces.IsFree("a")); HidePlaces.Free("a"); HidePlaces.Free("a"); HidePlaces.Mark("b"); Assert.IsTrue(HidePlaces.Marked("b")); Assert.IsTrue(HidePlaces.IsFree("b")); CollectionAssert.AreEqual(new[] { "a", "a", "b" }, told); } finally { Ev.HidePlaceChanged -= On; HidePlaces.Clear(); } }
    }
}
