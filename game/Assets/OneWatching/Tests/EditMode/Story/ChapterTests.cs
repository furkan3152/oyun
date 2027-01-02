using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
namespace OneWatching.Tests
{
    /// <summary>What every chapter has to keep to, whoever writes it, and whether the guide for them still tells the truth.</summary>
    public class ChapterTests
    {
        static List<Beat> all; static List<Beat> Written => all ??= typeof(StoryRunner).Assembly.GetTypes().Where(t => !t.IsAbstract && typeof(Chapter).IsAssignableFrom(t)).Select(t => (Chapter)Activator.CreateInstance(t)).OrderBy(c => c.Order).SelectMany(c => c.Beats()).ToList();
        static IEnumerable<string> Sources { get { string story = Malls.Asset("OneWatching/Story"); foreach (var d in new[] { "Chapters", "Coop", "Deaths" }) if (Directory.Exists(Path.Combine(story, d))) foreach (var f in Directory.GetFiles(Path.Combine(story, d), "*.cs")) yield return f; foreach (var f in Directory.GetFiles(Malls.Asset("OneWatching/Tests/EditMode/Story"), "Example*.cs")) yield return f; } }

        [Test] public void EveryBeatStandsInTheOrderOfThePlan()
        {
            Assert.AreEqual(Written.Count, Written.Select(b => b.Id).Distinct().Count());
            foreach (var (name, l) in Malls.Night)
            {
                var plan = new NightPlan(l); int last = -1; string before = null;
                foreach (var b in Written.Where(b => BeatOrder.MainLine(b.Id) && !b.Id.StartsWith("co", StringComparison.Ordinal))) { int at = plan.Index(b.Step ?? b.Id); Assert.GreaterOrEqual(at, 0, $"{name}: {b.Id} has no step"); Assert.GreaterOrEqual(at, last, $"{name}: {b.Id} comes after {before}"); last = at; before = b.Id; }
            }
        }
        [Test] public void CheckpointsAreThoseOfTheList() { foreach (var b in Written) Assert.AreEqual(Beats.Checkpoints.Contains(b.Id), b.Checkpoint, b.Id); }
        [Test] public void AnEndingHasTheIdOfTheFile() { foreach (var b in Written.Where(b => b.Id.StartsWith("end.", StringComparison.Ordinal))) Assert.IsTrue(EndingBook.Current.Endings.Concat(EndingBook.Current.Coop.Endings).Any(e => e.Scene == b.Id), b.Id); }

        /// <summary>Ids of lines in the code of the chapters. A line somebody may still have to write is asked for with Has.</summary>
        [Test] public void EveryLineThatIsSpokenIsWritten()
        {
            var lines = LineDb.Load(); var missing = new List<string>();
            foreach (var f in Sources) { string s = File.ReadAllText(f); foreach (Match m in Regex.Matches(s, "\"((?:c\\d|co\\d|e\\d|ep|t\\d)_\\w+_(?:danny|mom|chat|ui|pa|crowd|peeky|zoe|cap|n\\d\\d|reply)\\w*_\\d\\d(?:_hint)?)\"")) { string id = m.Groups[1].Value; if (!lines.Has(id) && !s.Contains($"Has(\"{id}\")") && !s.Contains($"If(\"{id}\")")) missing.Add(Path.GetFileName(f) + " " + id); } }
            CollectionAssert.IsEmpty(missing.Distinct());
        }
        /// <summary>By night the doors belong to layout.json, time to the runner and the panels to the night work.</summary>
        [Test] public void TheNightIsNotBuiltTwice()
        {
            foreach (var f in Sources)
            {
                string s = File.ReadAllText(f), n = Path.GetFileName(f); StringAssert.DoesNotContain("Time.timeScale", s, n); StringAssert.DoesNotContain("WaitForSeconds", s, n); StringAssert.DoesNotContain("catch (OperationCanceledException", s, n);
                if (!n.StartsWith("Ch0") && !n.StartsWith("Ch1") && n != "Endings.Home.cs") Assert.IsFalse(Regex.IsMatch(s, @"\bDoors\s*=|c\.Doors\("), n + " sets doors");
            }
        }

        /// <summary>The lines are long here: a remark in the middle of one swallows everything behind it, and it still compiles. In c3.02 nobody walked any more because of that.</summary>
        [Test] public void NoRemarkSwallowsAStatement()
        {
            foreach (var f in Sources) { int n = 0; foreach (var line in File.ReadAllLines(f)) { n++; var m = Regex.Match(Regex.Replace(line, "\"(?:[^\"\\\\]|\\\\.)*\"", "\"\""), @"[;{}]\s*//(?!/)(.*)$"); if (m.Success) Assert.IsFalse(Regex.IsMatch(m.Groups[1].Value, @"[\w\])](\+\+|--|\s*[-+]?=\s*[^;=]+|\([^;]*\));"), $"{Path.GetFileName(f)}:{n}: {m.Groups[1].Value}"); } }
        }

        // ---- the guide
        static string Guide => File.ReadAllText(Repo.Need("docs/tech/story-authoring.md")).Replace("\r", "");
        [TestCase("ExampleChapter.cs")] [TestCase("ExampleDeath.cs")] [TestCase("ExamplePair.cs")] public void TheGuideShowsTheCodeThatCompiles(string file) => StringAssert.Contains(File.ReadAllText(Malls.Asset("OneWatching/Tests/EditMode/Story/" + file)).Replace("\r", "").Trim(), Guide);
        [Test] public void EveryWordOfTheGuideExists()
        {
            string g = Guide; void Check(string owner, Type t) { if (owner is "d" or "he") g = Guide.Substring(Guide.IndexOf("## 5. A death", StringComparison.Ordinal), Guide.IndexOf("## 5b.", StringComparison.Ordinal) - Guide.IndexOf("## 5. A death", StringComparison.Ordinal)); var have = new HashSet<string>(t.GetMembers().Select(m => m.Name)); foreach (var i in t.GetInterfaces()) have.UnionWith(i.GetMembers().Select(m => m.Name)); var gone = Regex.Matches(g, @"(?<![\w.])" + Regex.Escape(owner) + @"\??\.(\w+)").Cast<Match>().Select(m => m.Groups[1].Value).Where(n => !have.Contains(n)).Distinct(); CollectionAssert.IsEmpty(gone, owner); }
            Check("c", typeof(StoryContext)); Check("G", typeof(G)); Check("G.Enemies", typeof(IEnemies)); Check("G.Player", typeof(IPlayer)); Check("G.World", typeof(IWorld)); Check("G.Things", typeof(IThings)); Check("G.Run", typeof(NightRun)); Check("G.Run.Panels", typeof(NightPanels)); Check("G.Coop", typeof(ICoop)); Check("HidePlaces", typeof(HidePlaces)); Check("Side", typeof(Side)); Check("d", typeof(DeathShot)); Check("he", typeof(IPeeky)); Check("NightPanels", typeof(NightPanels)); Check("ShutterDial", typeof(ShutterDial));
        }
    }
}
