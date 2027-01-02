using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
namespace OneWatching.Tests
{
    /// <summary>What lies between the rules for two and the game: the copy on the other machine, who does which half, the file of each night.</summary>
    public class DuoFrameTests
    {
        static CoopState Night(int step) { var s = new CoopState { RunId = 77, Rest = "camp_sofa", Seconds = 12f }; s.Enter("co2.06_how_heavy", step); s.Set("number", 1); s.Put("drum", new ThingPlace(new Vector3(1, 2, 3))); return s; }

        [Test] public void TheCopyBecomesTheSameAndKeepsItsObjects()
        {
            var host = Night(1); var job = host.Begin(new PairJob("hoist", 3, 10f)); for (int i = 0; i < 120; i++) job.Tick(.1f, JobHand.Working, JobHand.Working);
            var guest = Night(0); guest.Set("old", 4); Assert.IsFalse(guest.Take(CoopState.FromBytes(host.ToBytes()))); var own = guest.Begin(new PairJob("hoist", 3, 10f)); Assert.AreEqual(1, own.Step); Assert.AreEqual(host.Hash(), guest.Hash()); Assert.AreEqual(0, guest.Num("old"));
            for (int i = 0; i < 100; i++) job.Tick(.1f, JobHand.Working, JobHand.Working); Assert.IsTrue(guest.Take(CoopState.FromBytes(host.ToBytes()))); Assert.AreSame(own, guest.Job); Assert.AreEqual(2, own.Step); Assert.AreEqual(host.Hash(), guest.Hash());
            host.Enter("co2.07_pass_him_on"); guest.Take(CoopState.FromBytes(host.ToBytes())); Assert.IsNull(guest.Job, "the job of an old beat is over"); Assert.AreEqual(host.Hash(), guest.Hash());
        }
        [Test] public void TheClockDoesNotMakeANightFurther() { var a = Night(1); var b = Night(1); a.Seconds = 900f; Assert.IsFalse(CoopState.Further(a, b)); Assert.IsFalse(CoopState.Further(b, a)); b.Step = 2; Assert.IsTrue(CoopState.Further(b, a)); a.Enter("co3.01_he_helps"); Assert.IsTrue(CoopState.Further(a, b)); }

        /// <summary>The other machine sees only every tenth of the numbers and must still hear of every step once.</summary>
        [Test] public void TheSameCuesAMomentLater()
        {
            var host = new PairJob("x", 4, 2f); var guest = new PairJob("x", 4, 2f); var watch = new JobWatch(); watch.Look(guest); int here = 0, there = 0, done = 0;
            for (int i = 0; i < 400; i++)
            {
                if ((host.Tick(.05f, JobHand.Working, JobHand.Working) & JobCue.Step) != 0) here++; guest.Tick(.05f, JobHand.Working, JobHand.Working); if (i % 10 != 9) continue;
                var w = new StateWriter(PairJob.Bytes); host.Write(w); Assert.IsTrue(guest.Read(new StateReader(w.ToArray()))); var c = watch.Look(guest); if ((c & JobCue.Step) != 0) there++; if ((c & JobCue.Done) != 0) done++;
            }
            Assert.AreEqual(4, here); Assert.AreEqual(4, there); Assert.AreEqual(1, done);
        }

        static readonly Vector3 P = Vector3.zero, Q = new(1.5f, 0, 0), Far = new(30, 0, 0), Above = new(0, 4.8f, 0);
        static void Halves(Vector3? d, Vector3? z, bool halves, bool a, bool b, int free) => Assert.AreEqual((a, b, free), PairHands.At(d, z, P, Q, 1f, halves));
        [Test] public void EverybodyNeedsAPlaceOfHisOwn()
        {
            Halves(P, Q, false, true, true, -1); Halves(Q, P, false, true, true, -1); Halves(P, P, false, true, false, 1); Halves(P + Vector3.right * .4f, P, false, false, true, 1); Halves(P, null, false, true, false, 1); Halves(null, Q, false, false, true, 0); Halves(Far, Far, false, false, false, -1); Halves(Above, Q, false, false, true, 0); // both between the two places: each gets one
            var mid = new Vector3(.75f, 0, 0); Halves(mid, mid, false, true, true, -1);
        }
        [Test] public void AHalfThatBelongsToOne() { Halves(P, Q, true, true, true, -1); Halves(Q, P, true, false, false, -1); Halves(P, P, true, true, false, 1); Halves(Q, Q, true, false, true, 0); }
        [Test] public void AWishPointsAlongTheWay() { var w = PairHands.Wish(new Vector2(0, 1), new Vector3(3, -2, 0)); Assert.AreEqual(1f, PairHands.Along(w, Vector3.right), .001f); Assert.AreEqual(-1f, PairHands.Along(w, Vector3.left), .001f); Assert.AreEqual(0f, PairHands.Along(PairHands.Wish(new Vector2(1, 0), Vector3.right), Vector3.right), .001f); Assert.AreEqual(1f, PairHands.Along(PairHands.Wish(new Vector2(1, 0), Vector3.forward), Vector3.right), .001f); }

        // ---- files
        static SaveData Save(string id, string beat, string at) { var d = new SaveData { Mode = GameMode.Coop, Beat = beat, SavedUtc = at }; d.Flags[SaveData.NightKey] = id; return d; }
        static void InAFolder(Action<string> what) { var dir = Path.Combine(Path.GetTempPath(), "ow_duo_" + Guid.NewGuid().ToString("N")); try { what(dir); } finally { if (Directory.Exists(dir)) Directory.Delete(dir, true); } }
        [Test] public void EveryNightHasItsOwnFile() => InAFolder(dir =>
        {
            var disk = new SaveSystem(dir); disk.Write(Save("0000000a", "co1.05_thirty", "2026-01-02T00:00:00Z")); disk.Write(Save("0000000b", "co2.04_the_drum", "2026-01-01T00:00:00Z")); disk.Flush();
            Assert.AreEqual("0000000a", disk.Read(GameMode.Coop).NightId, "the one that was played last"); Assert.AreEqual("co2.04_the_drum", disk.ReadNight("0000000b").Beat); Assert.IsNull(disk.ReadNight("0000000c")); Assert.IsNull(disk.ReadNight("../story")); Assert.IsNull(disk.Read(GameMode.Story));
            disk.Delete(GameMode.Coop); disk.Flush(); Assert.IsNull(disk.Read(GameMode.Coop)); Assert.IsNull(disk.ReadNight("0000000b"));
        });
        [Test] public void OnlyTheLastNightsAreKept() => InAFolder(dir => { var disk = new SaveSystem(dir); for (int i = 0; i < 9; i++) { disk.Write(Save("0000000" + i, "co1.05_thirty", $"2026-01-0{i + 1}T00:00:00Z")); disk.Flush(); System.Threading.Thread.Sleep(15); } Assert.AreEqual(SaveSystem.NightsKept, Directory.GetFiles(Path.Combine(dir, "saves"), "coop_????????.sav").Length); Assert.AreEqual("00000008", disk.Read(GameMode.Coop).NightId); });
        [TestCase("0000000a", true)] [TestCase("0000000A", false)] [TestCase("a", false)] [TestCase("../../ab", false)] [TestCase(null, false)] public void NamesOfNights(string id, bool ok) => Assert.AreEqual(ok, SaveData.IsNight(id));

        /// <summary>Whoever plays with a friend first must not lose the story of the other night.</summary>
        [Test] public void NoLineGivesTheOtherNightAway()
        {
            var bad = new Regex(@"\b(Sam|Nell|1996|tapes?|contest|sister|unique|page views|chairs above)\b", RegexOptions.IgnoreCase); var lines = LineDb.Load(); foreach (var l in lines.All.Where(l => l.Id.StartsWith("co", StringComparison.Ordinal) && (l.Id[2] == '_' || char.IsDigit(l.Id[2])))) Assert.IsFalse(bad.IsMatch(l.Text), l.Id + ": " + l.Text);
        }
    }
}
