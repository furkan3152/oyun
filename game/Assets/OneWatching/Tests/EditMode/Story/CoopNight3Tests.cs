using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
namespace OneWatching.Tests
{
    /// <summary>The third stretch of the night for two: the list, its saves, its endings. Free floor and ways are measured by tools/story/check_coop3.py.</summary>
    public sealed class CoopNight3Tests
    {
        [Test] public void FiveScenesThreeEndingsAndATape()
        {
            var b = new CoopNight3().Beats().ToList(); CollectionAssert.AreEqual(new[] { "co3.01_he_helps", "co3.02_bedtime", "co3.04_who_sits", "co3.05_out_there_in_there", "co3.06_forty_two", "end.co_none", "end.co_one", "end.co_two", "co3.08_the_other_tape" }, b.Select(x => x.Id)); foreach (var x in b) { Assert.AreEqual(Beats.Checkpoints.Contains(x.Id), x.Checkpoint, x.Id); Assert.IsNotNull(x.Run, x.Id); Assert.IsNotNull(x.Setup, x.Id); }
            Assert.IsFalse(b[^1].When(null), "nobody comes there by walking on: it follows the credits"); foreach (var e in EndingBook.Current.Coop.Endings) Assert.IsTrue(b.Any(x => x.Id == e.Scene), e.Scene);
        }
        [Test] public void ThePlacesAreTurnedRoundForTheEngine() // the plan counts z to the south, the engine to the north
        {
            Vector3 P(string n) => (Vector3)typeof(CoopNight3).GetField(n, BindingFlags.Static | BindingFlags.NonPublic).GetValue(null); Assert.Less(P("ChairDown").z, -24f); Assert.Greater(P("Shaft").z, P("AtJack").z); foreach (var (_, l) in Malls.All.Where(m => m.Item2.TryGet("shutter_shaft", out _) && m.Item2.Rooms.ContainsKey("home_floor"))) { l.TryGet("shutter_shaft", out var a); Assert.Less((a.Pos - P("Shaft")).magnitude, 1.5f); l.TryGet("roof_hatch", out var h); Assert.Less((h.Pos - P("AtHatch")).magnitude, 3f); }
        }
        [Test] public void NoWordOfItLooksOverTheEdge()
        {
            foreach (var f in Directory.GetFiles(Malls.Asset("OneWatching/Story/Coop"), "CoopNight3*.cs")) { string s = File.ReadAllText(f), n = Path.GetFileName(f); foreach (Match m in Regex.Matches(s, "\"(co3_[a-z0-9_]+)\"")) Assert.IsTrue(LineDb.Load().Get(m.Groups[1].Value) != null, n + ": " + m.Groups[1].Value); StringAssert.DoesNotContain("UnityEngine.Random", s, n); }
        }
    }
}
