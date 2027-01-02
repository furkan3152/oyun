using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
namespace OneWatching.Tests
{
    /// <summary>The fourteen moments that depend on how somebody plays: every one of them is written, somebody can meet every one of them, and nobody meets one of them twice.</summary>
    public class SlotsTests
    {
        static readonly Habit[] habits = (Habit[])Enum.GetValues(typeof(Habit));
        static MindBook Book() => MindBook.Parse(File.ReadAllText(Path.Combine(Application.streamingAssetsPath, "mind.json")));
        static void Did(Mind m, Habit h, int sign, int times, string beat) { for (int i = 0; i < times; i++) m.Note(h, sign > 0, beat + "." + h + i); }

        [Test] public void EveryVersionIsWritten()
        {
            string dir = Path.Combine(Application.dataPath, "OneWatching", "Story", "Chapters"); if (!Directory.Exists(dir)) Assert.Ignore("the sources are not here"); var files = Directory.GetFiles(dir, "*.cs").Select(File.ReadAllText).ToList();
            foreach (var s in Book().Slots)
            {
                // a chapter may ask in one file and answer in another one of the same class
                var asks = files.Where(t => t.Contains("Version(\"" + s.Id + "\")")).ToList(); Assert.IsNotEmpty(asks, "nobody asks for slot " + s.Id); var classes = asks.Select(t => Regex.Match(t, @"partial class (\w+)").Groups[1].Value).ToHashSet(); string all = string.Join("\n", files.Where(t => classes.Any(c => c.Length > 0 && t.Contains("partial class " + c)))) + string.Join("\n", asks);
                foreach (var v in s.Versions) { Assert.IsFalse(v.Later, $"slot {s.Id} {v.Id} is not written"); StringAssert.Contains("\"" + v.Id + "\"", all, "slot " + s.Id); }
            }
        }
        [Test] public void WhoeverBeginsToDoItMeetsIt()
        {
            var b = Book(); foreach (var s in b.Slots) foreach (var v in s.Versions)
            {
                var m = new Mind(b); foreach (var before in b.Slots) { if (before == s) break; Assert.AreEqual(Mind.Neutral, m.Pick(before.Id, 0)); }
                m.Border(Beats.Chapter(s.Beat)); Did(m, v.Habit, v.Sign, 4, "c1.02"); m.ReadAtBeat(); Assert.AreEqual(v.Id, m.Pick(s.Id, 1000), "slot " + s.Id);
            }
        }
        /// <summary>A few thousand people, each with a temper of his own, play the whole night. Then: which moments did nobody see, and did anybody see one twice?</summary>
        [Test] public void AmongManyPlayersEverythingIsSeenAndNothingTwice()
        {
            var b = Book(); var seen = new Dictionary<string, int>(); foreach (var s in b.Slots) foreach (var v in s.Versions) seen[s.Id + ":" + v.Id] = 0; var rng = new System.Random(1996); const int People = 3000;
            for (int who = 0; who < People; who++)
            {
                var temper = habits.ToDictionary(h => h, _ => rng.NextDouble() * 2 - 1); var m = new Mind(b); double now = 0; int n = 0; var told = new Dictionary<string, string>();
                foreach (var s in b.Slots)
                {
                    m.Border(Beats.Chapter(s.Beat)); foreach (var h in habits) { double p = .5 + temper[h] * .5; for (int k = rng.Next(3); k > 0; k--) m.Note(h, rng.NextDouble() < p, Beats.Short(s.Beat) + "." + n++); } m.ReadAtBeat(); now += 240 + rng.Next(500);
                    string got = m.Pick(s.Id, now); told[s.Id] = got; if (got != Mind.Neutral) seen[s.Id + ":" + got]++;
                    // died, asked by the name of the scene, saved and read: it is the same moment
                    if (rng.Next(4) == 0) m = Again(m, b); foreach (var (id, was) in told) Assert.AreEqual(was, m.Pick(id, now + rng.Next(900))); Assert.AreEqual(got, m.Pick(Beats.Short(s.Beat), now));
                }
                var list = m.ShownVersions().ToList(); Assert.AreEqual(b.Slots.Count, list.Count); CollectionAssert.AllItemsAreUnique(list.Select(x => x.Split(':')[0]).ToList());
            }
            var nobody = seen.Where(k => k.Value == 0).Select(k => k.Key).ToList(); Assert.IsEmpty(nobody, "nobody of " + People + " met " + string.Join(", ", nobody)); Console.WriteLine(string.Join("  ", seen.Select(k => $"{k.Key} {100f * k.Value / People:0.0}%")));
        }
        /// <summary>Written and read. What was read asks the book of the game, which is the same file.</summary>
        static Mind Again(Mind m, MindBook b) { Assert.AreEqual(b.Slots.Count, MindBook.Current.Slots.Count); return SaveJson.Parse<Mind>(SaveJson.Text(m)); }
        [Test] public void ASecondNightShowsWhatTheFirstDidNot()
        {
            var b = Book(); foreach (var h in habits) foreach (int sign in new[] { 1, -1 })
            {
                var first = new Mind(b); Play(first); var second = new Mind(b) { Seen = new HashSet<string>(first.ShownVersions()) }; Play(second); CollectionAssert.IsEmpty(first.ShownVersions().Intersect(second.ShownVersions()).ToList(), h + (sign > 0 ? "+" : "-"));
                void Play(Mind m) { double now = 0; foreach (var s in b.Slots) { m.Border(Beats.Chapter(s.Beat)); Did(m, h, sign, 3, Beats.Short(s.Beat)); m.ReadAtBeat(); m.Pick(s.Id, now += 700); } }
            }
        }
    }
}
