using System.Linq;
using NUnit.Framework;
using UnityEngine;
namespace OneWatching.Tests
{
    public class FirstTimeTests
    {
        static float Mean(System.Func<float> f) => Enumerable.Range(0, 400).Average(_ => f());
        [Test] public void TheHabitExistsAndBringsNoOther() { var h = new BotHabits("first", 1); Assert.IsTrue(h.First); Assert.IsFalse(h.Errands || h.Pauses || h.Runs || h.Walks); Assert.IsFalse(new BotHabits("wanders,walks", 1).First); CollectionAssert.Contains(BotHabits.Names, "first"); }
        [Test] public void APageTakesAsLongAsReadingIt() { var quick = new FirstTime(0f, 3); var slow = new FirstTime(1f, 3); Assert.That(Mean(() => quick.Reading(40)), Is.InRange(40 / 4f, 40 / 3.8f)); Assert.That(Mean(() => slow.Reading(40)), Is.InRange(40 / 3.5f, 40 / 3.3f)); Assert.AreEqual(0f, quick.Reading(0)); Assert.Greater(quick.Page(1), .8f); }
        [Test] public void TheCarefulOneIsNeverTheQuickerOne()
        {
            var a = new FirstTime(0f, 5); var b = new FirstTime(1f, 5); Assert.Less(Mean(() => a.Finds(6)), Mean(() => b.Finds(6))); Assert.Less(Mean(() => a.Chooses(12, 3)), Mean(() => b.Chooses(12, 3))); Assert.Less(Mean(() => a.Reaches(.3f, .03f)), Mean(() => b.Reaches(.3f, .03f))); Assert.Less(Mean(() => a.Of(FirstTime.Across)), Mean(() => b.Of(FirstTime.Across)));
            foreach (var x in new[] { FirstTime.Across, FirstTime.Listens, FirstTime.Lingers, FirstTime.Thinks }) for (int i = 0; i < 50; i++) Assert.That(a.Of(x), Is.InRange(x.Low, x.High));
        }
        [Test] public void SameSeedSamePerson() { var a = new FirstTime(.4f, 9); var b = new FirstTime(.4f, 9); for (int i = 0; i < 20; i++) Assert.AreEqual(a.Of(FirstTime.Listens), b.Of(FirstTime.Listens)); }
        [Test] public void WhatHeWorkedOutBeforeHeDiedStays() { var f = new FirstTime(.5f, 1); Assert.AreEqual(1f, f.Left); f.Again = 1; Assert.That(f.Left, Is.InRange(.4f, .5f)); f.Again = 9; Assert.AreEqual(.2f, f.Left, 1e-5f); }
        [Test] public void OneGetsUsedToANoise() { var f = new FirstTime(.5f, 2); int Times(int heard) => Enumerable.Range(0, 400).Count(_ => f.StillListens(heard)); Assert.AreEqual(400, Times(0)); Assert.Less(Times(6), Times(1)); }
        [Test] public void TheOrderNamesTheRoomOrDoesNot()
        {
            var cinema = new Layout.Room { Id = "cinema", Name = "Cinema", District = 1 }; var generator = new Layout.Room { Id = "generator", Name = "Generator room", District = 7 };
            Assert.IsTrue(FirstTime.Names("Get to the cinema", cinema)); Assert.IsFalse(FirstTime.Names("Get to the cinema", generator)); Assert.IsTrue(FirstTime.Names("Find the generator room", generator)); Assert.IsFalse(FirstTime.Names("Do not stop", cinema)); Assert.IsFalse(FirstTime.Names("", cinema)); Assert.IsFalse(FirstTime.Names("Get out", null));
        }
        [Test] public void EveryRoomHeCanBeToldOfExists()
        {
            var layout = G.Layout ?? Layout.Load(); foreach (var (word, rooms) in FirstTime.Spoken) foreach (string r in rooms.Split(' ')) Assert.IsTrue(layout.Rooms.ContainsKey(r), $"{word}: there is no room {r}");
        }
        [Test] public void PagesAndMessagesAreCountedOnce() { var f = new FirstTime(.5f, 1); f.Shows("one two three"); Assert.AreEqual(3, f.PageWords); f.Writes("one two"); f.Writes("three"); Assert.AreEqual(3, f.TakeMail()); Assert.AreEqual(0, f.Mail); Assert.IsFalse(f.Noise(out _, out _)); f.Hears("step", Vector3.one); Assert.IsTrue(f.Noise(out string id, out var at)); Assert.AreEqual("step", id); Assert.AreEqual(Vector3.one, at); }
    }
}
