using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
namespace OneWatching.Tests
{
    /// <summary>When something may look at him in secret, what makes it go, and what a save keeps of it (docs/tasarim/18-glimpses.md).</summary>
    public class GlimpseRuleTests
    {
        /// <summary>The flags of a run. Save and Load do what a checkpoint and a death do: only what is kept outlives it.</summary>
        sealed class Night
        {
            public Dictionary<string, float> Flags = new(); public readonly HashSet<string> Kept = new(); public GlimpseBook Book;
            public Night() => Book = new GlimpseBook(k => Flags.TryGetValue(k, out var v) ? v : 0f, (k, v) => Flags[k] = v, k => Kept.Add(k));
            public Dictionary<string, float> Save() => new(Flags); public void Die(Dictionary<string, float> save) { var now = Flags; Flags = new(save); foreach (var k in Kept) Flags[k] = now[k]; Book.Reload(); }
        }
        static GlimpsePlace P(string id) => GlimpsePlaces.All.First(p => p.Id == id); static readonly GlimpseMoment Calm = new() { Plays = true, Now = 2000f, Beat = 20f, Since = 999f };
        static string Why(Night n, string id, GlimpseMoment m) => n.Book.May(P(id), m, out var why) ? null : why;

        [Test] public void AQuietMomentIsGoodForAll() { foreach (var p in GlimpsePlaces.All) Assert.IsNull(Why(new Night(), p.Id, Calm), p.Id); }
        [Test] public void SixToEightInANight() { var slots = GlimpsePlaces.All.Select(p => p.Slot).Distinct().ToList(); Assert.That(slots.Count, Is.InRange(6, GlimpseBook.Most)); foreach (var s in slots) Assert.AreEqual(1, GlimpsePlaces.All.Where(p => p.Slot == s).Select(p => p.Beat).Distinct().Count(), s); Assert.AreEqual(slots.Count, GlimpsePlaces.All.Select(p => p.Beat).Distinct().Count(), "one in a beat"); }
        [Test] public void NothingDuringSpeechOrAHunt()
        {
            foreach (var p in GlimpsePlaces.All)
            {
                bool he = p.Kind == GlimpseKind.He; var m = Calm; m.Hunt = true; Assert.AreEqual("hunt", Why(new Night(), p.Id, m)); m = Calm; m.Scene = true; Assert.AreEqual("scene", Why(new Night(), p.Id, m)); m = Calm; m.Plays = false; Assert.AreEqual("not in this mode", Why(new Night(), p.Id, m)); m = Calm; m.Taken = true; Assert.AreEqual("he is somewhere", Why(new Night(), p.Id, m), p.Id);
                m = Calm; m.Speech = true; Assert.AreEqual(he ? "speech" : null, Why(new Night(), p.Id, m), "a figure is put there while nobody sees it, and does nothing"); m = Calm; m.Hands = true; Assert.AreEqual(he ? "hands" : null, Why(new Night(), p.Id, m)); m = Calm; m.Reads = true; Assert.AreEqual(he ? "reads" : null, Why(new Night(), p.Id, m)); m = Calm; m.Hides = true; Assert.AreEqual(he ? "hides" : null, Why(new Night(), p.Id, m));
            }
        }
        [Test] public void NotRightAfterASaveAndNotAtTheEndOfTheBeat() { foreach (var p in GlimpsePlaces.All) { var m = Calm; m.Since = 7.9f; Assert.AreEqual(p.Kind == GlimpseKind.He ? "just put here" : null, Why(new Night(), p.Id, m), p.Id); m = Calm; m.Beat = 2f; Assert.IsNull(Why(new Night(), p.Id, m), "his way is short: " + p.Id); m.Beat = p.From - .1f; Assert.IsNotNull(Why(new Night(), p.Id, m), p.Id); m.Beat = p.Until + 1f; Assert.IsNotNull(Why(new Night(), p.Id, m), p.Id); } }
        [Test] public void ThreeMinutesAfterHeWasSeen()
        {
            var n = new Night(); n.Book.Note(2000f, true, false); var m = Calm; m.Now = 2179f; Assert.AreEqual("seen too lately", Why(n, "own_frame", m)); Assert.IsNull(Why(n, "coats", m), "a figure is not him"); Assert.IsNull(Why(n, "plush", m)); m.Now = 2181f; Assert.IsNull(Why(n, "own_frame", m));
            n = new Night(); for (float t = 1000f; t < 1003.5f; t += .1f) n.Book.Note(t, true, false); m.Now = 1182f; Assert.IsNotNull(Why(n, "own_frame", m), "the last moment counts, not the last one that was written down"); m.Now = 1184f; Assert.IsNull(Why(n, "own_frame", m));
        }
        [Test] public void OneMinuteHasToDoWhereTheWayIsShort() { var n = new Night(); n.Book.Note(2000f, true, false); var m = Calm; m.Now = 2055f; Assert.AreEqual("seen too lately", Why(n, "wc_corner", m)); m.Now = 2061f; Assert.IsNull(Why(n, "wc_corner", m), "he was behind the screens two minutes ago, and the walk to the doors takes ten seconds"); Assert.AreEqual("seen too lately", Why(n, "own_frame", m)); foreach (var p in GlimpsePlaces.All) Assert.AreEqual(p.Slot == "glass" ? 60f : GlimpseBook.Rest, p.Rest, p.Id); }
        [Test] public void NinetySecondsAfterAHunt() { var n = new Night(); n.Book.Note(2000f, false, true); var m = Calm; m.Now = 2080f; Assert.AreEqual("hunted too lately", Why(n, "ring_ahead", m)); Assert.AreEqual("hunted too lately", Why(n, "coats", m)); m.Now = 2091f; Assert.IsNull(Why(n, "ring_ahead", m)); Assert.IsNull(Why(n, "coats", m)); }
        [Test] public void OnceInANightAndNotTwoInARow()
        {
            var n = new Night(); n.Book.Begin("first", 2000f); n.Book.End("first", GlimpseEnd.Looked, 2010f); var m = Calm; m.Now = 9000f; Assert.AreEqual("used", Why(n, "stairs_ground", m)); Assert.AreEqual("used", Why(n, "stairs_wide", m), "the other place of the same slot"); Assert.AreEqual(GlimpseEnd.Looked, n.Book.Of("first")); Assert.AreEqual(1, n.Book.Count);
            m.Now = 2129f; Assert.AreEqual("too soon after the last", Why(n, "coats", m)); Assert.AreEqual("too soon after the last", Why(n, "ring_ahead", m)); m.Now = 2131f; Assert.IsNull(Why(n, "coats", m)); Assert.IsNull(Why(n, "ring_ahead", m));
        }
        [Test] public void ASceneThatTakesHimHasUsedIt() { var n = new Night(); n.Book.Begin("ring", 2000f); var m = Calm; m.Now = 5000f; Assert.AreEqual("used", Why(n, "ring_ahead", m)); Assert.AreEqual(GlimpseEnd.Broken, n.Book.Of("ring")); }
        [Test] public void ADeathDoesNotBringItBack() { var n = new Night(); var save = n.Save(); n.Book.Begin("ring", 2000f); n.Book.End("ring", GlimpseEnd.Unseen, 2008f); n.Book.Give(); n.Die(save); Assert.IsTrue(n.Book.Given); Assert.AreEqual(GlimpseEnd.Unseen, n.Book.Of("ring")); var m = Calm; m.Now = 5000f; Assert.AreEqual("used", Why(n, "ring_ahead", m)); Assert.AreEqual("used", Why(n, "ring_behind", m)); }
        [Test] public void WhoWasCaughtByHimHasSeenHim() // the clock of the night does not go back with a death, the flags do unless they are kept
        {
            var n = new Night(); n.Book.Note(1500f, true, false); var save = n.Save(); n.Book.Note(1900f, true, true); n.Die(save); var m = Calm; m.Now = 1985f; Assert.AreEqual("hunted too lately", Why(n, "own_frame", m)); m.Now = 2075f; Assert.AreEqual("seen too lately", Why(n, "own_frame", m)); m.Now = 2081f; Assert.IsNull(Why(n, "own_frame", m));
        }
        [Test] public void AClockThatWentBackIsNotTheFuture()
        {
            var n = new Night(); n.Book.Begin("first", 3000f); var m = Calm; m.Now = 1000f; Assert.AreEqual("too soon after the last", Why(n, "coats", m)); // the flag is newer than the clock: as if it was now
            n = new Night(); n.Book.Note(3000f, true, true); n.Book.Note(1000f, false, false); m.Now = 1001f; Assert.IsNotNull(Why(n, "own_frame", m));
        }
        [Test] public void ASaveKeepsWhenHeWasSeen() { var n = new Night(); n.Book.Note(2000f, true, true); var other = new Night { Flags = n.Save() }; var m = Calm; m.Now = 2100f; Assert.AreEqual("seen too lately", Why(other, "own_frame", m)); m.Now = 2200f; Assert.IsNull(Why(other, "own_frame", m)); }

        // ---- which place
        static string First(string beat, bool second, params (Habit h, int s)[] on) => GlimpsePlaces.For(beat, second, h => on.FirstOrDefault(x => x.h == h && x.s != 0).s).First().Id;
        [Test] public void HisHabitsChooseThePlace()
        {
            Assert.AreEqual("ring_ahead", First("c3.21", false)); Assert.AreEqual("ring_ahead", First("c3.21", false, (Habit.HIDE, -1)), "who runs gets it at the end of his way"); Assert.AreEqual("ring_behind", First("c3.21", false, (Habit.LOOK, 1)), "who looks at everything gets it behind his back");
            Assert.AreEqual("stand_corner", First("c2.05", false)); Assert.AreEqual("stand_low", First("c2.05", true)); Assert.IsEmpty(GlimpsePlaces.For("c2.09", false, null)); Assert.IsEmpty(GlimpsePlaces.For(null, false, null));
        }
        [Test] public void TheSecondNightIsAnother() { foreach (var b in GlimpsePlaces.All.GroupBy(p => p.Beat).Where(g => g.Count() > 1).Select(g => g.Key)) Assert.AreNotEqual(First(b, false), First(b, true), b); }
        [Test] public void ThePlaceHePassesFirstDoesNotWin()
        {
            static string Ids(string beat, bool second, float at, Func<GlimpsePlace, bool> there, params Habit[] has) => string.Join(" ", GlimpsePlaces.Open(beat, second, h => has.Contains(h) ? 1 : 0, at, there).Select(p => p.Id));
            Assert.AreEqual("ring_behind", Ids("c3.21", false, 20f, null, Habit.LOOK), "he walks past the other corner first"); Assert.AreEqual("ring_behind", Ids("c3.21", false, 100f, null, Habit.LOOK)); Assert.AreEqual("ring_behind ring_ahead", Ids("c3.21", false, 104f, null, Habit.LOOK), "better late than nowhere");
            Assert.AreEqual("court_corner", Ids("c4.23", true, 30f, null)); Assert.AreEqual("own_door own_frame", Ids("c4.23", true, 36f, p => p.Id != "court_corner"), "a place that is not there keeps nobody waiting"); Assert.AreEqual("own_door", Ids("c4.23", true, 9f, p => p.Id != "court_corner")); Assert.AreEqual("", Ids("c2.05", false, 9f, _ => false)); Assert.AreEqual("stand_corner fitting_edge", Ids("c2.05", false, 3f, null), "whoever goes through the shop never comes by the stand"); Assert.AreEqual("stand_low fitting_low", Ids("c2.05", true, 3f, null));
        }
        [Test] public void TheRestsStayRests() { foreach (var b in "c2.01 c2.02 c2.03 c2.04 c2.09 c2.22 c2.23 c3.03 c3.05 c3.11 c4.04 c4.09 c4.10 c4.22 c4.24 c4.25 c5.04 c5.21".Split(' ')) Assert.IsEmpty(GlimpsePlaces.For(b, false, null), b); }
        [Test] public void NobodyIsNearerThanSevenMetres() { foreach (var p in GlimpsePlaces.All.Where(p => p.Kind == GlimpseKind.He)) { Assert.GreaterOrEqual(p.Near, 7f, p.Id); Assert.Greater(p.Far, p.Near); } foreach (var p in GlimpsePlaces.All.Where(p => p.Slot == "first")) Assert.GreaterOrEqual(p.Near, 9f, "the first one is far"); }
        [Test] public void NobodyLooksIntoARoomThatIsSafe() { var safe = new[] { "chapel", "restrooms", "security", "playhouse", "photo_booth" }; foreach (var p in GlimpsePlaces.All.Where(p => p.Kind == GlimpseKind.He)) Assert.IsEmpty(p.Seen.Split(' ').Intersect(safe), p.Id); }
        [Test] public void WhoIsBehindHisBackGivesHimselfAway() { foreach (var p in GlimpsePlaces.All.Where(p => p.Behind)) Assert.IsTrue(p.Creak || p.Line != null, p.Id + ": nobody would ever turn round"); }
        [Test] public void EveryLineIsThereAndNobodySpeaksIt() { foreach (var id in GlimpsePlaces.All.Select(p => p.Line).Where(l => l != null).Concat(new[] { "glimpse_cap_door", "glimpse_cap_settle", "glimpse_cap_latch", "glimpse_cap_coats", "glimpse_cap_gift" })) { var db = LineDb.Load(); Assert.IsTrue(db.Has(id), id); Assert.IsFalse(db.Get(id).Vo, id); } Assert.AreEqual(2, GlimpsePlaces.All.Select(p => p.Line).Where(l => l != null).Distinct().Count()); }
    }

    public class GlimpseActTests
    {
        static (GlimpseEnd end, float until, GlimpseAct a) Play(float stay, Func<float, float> angle, Func<float, bool> stop = null, Func<float, float> metres = null, float closing = 0f, Func<float, bool> bare = null, bool there = false)
        {
            var a = new GlimpseAct(stay, there); float back = -1f; for (float t = 0; t < 60f && a.Now != GlimpseAct.Phase.Gone; t += .05f) { a.Tick(.05f, angle(t), angle(t) < 45f, metres?.Invoke(t) ?? 15f, closing, bare?.Invoke(t) ?? false, stop?.Invoke(t) ?? false); if (a.Now == GlimpseAct.Phase.Draws && back < 0f) back = t; } Assert.AreEqual(GlimpseAct.Phase.Gone, a.Now); return (a.End, back, a);
        }
        [Test] public void LookedAtItDrawsBack() { var (end, back, _) = Play(6.5f, t => t < 4f ? 90f : 3f); Assert.AreEqual(GlimpseEnd.Looked, end); Assert.That(back, Is.InRange(4.4f, 4.7f)); }
        [Test] public void AGlanceIsNotALook() { var (_, back, _) = Play(6.5f, t => t > 3f && t < 3.3f ? 3f : 90f); Assert.Greater(back, 8f); }
        [Test] public void FromTheCornerOfTheEyeItStaysLonger() { var never = Play(6.5f, _ => 90f); var corner = Play(6.5f, _ => 25f); Assert.AreEqual(GlimpseEnd.Unseen, never.end); Assert.AreEqual(GlimpseEnd.Corner, corner.end); Assert.Greater(corner.until, never.until + 3f); }
        [Test] public void NobodyWalksUpToHim()
        {
            foreach (float speed in new[] { 0f, 1.3f, 2.6f, 4.6f }) foreach (bool there in new[] { false, true })
            {
                float from = there ? 14f : GlimpseAct.Room(7f, speed) + .1f; var (_, back, a) = Play(6.5f, _ => 90f, metres: t => from - speed * t, closing: speed, there: there); Assert.GreaterOrEqual(from - speed * (back + a.DrawFor), GlimpseAct.Reach - .3f, $"{speed} m/s: he is behind the wall before somebody is there"); if (speed > 1f && !there) Assert.Greater(back, 3f, $"{speed} m/s: and he has been there for a moment");
            }
        }
        [Test] public void WhoBeginsToRunMakesHimHurry() { var a = new GlimpseAct(6.5f, true); for (float t = 0; t < 1f; t += .05f) a.Tick(.05f, 3f, true, 11f, 0f, false, false); Assert.AreEqual(GlimpseAct.Phase.Draws, a.Now); Assert.IsFalse(a.Quick); a.Tick(.05f, 3f, true, 10f, 4.6f, false, false); Assert.IsTrue(a.Quick); Assert.Less(a.T, .1f); }
        [Test] public void WhoStepsAsideDoesNotFindHimStanding() { var (end, back, _) = Play(6.5f, _ => 90f, bare: t => t > 1f); Assert.AreEqual(GlimpseEnd.Unseen, end); Assert.That(back, Is.InRange(1f, 1.2f)); }
        [Test] public void HeCanBeThereAlready() { Assert.AreEqual(GlimpseAct.Phase.Stays, new GlimpseAct(6.5f, true).Now); var (end, back, _) = Play(6.5f, t => t < 1f ? 90f : 3f, there: true); Assert.AreEqual(GlimpseEnd.Looked, end); Assert.That(back, Is.InRange(1.4f, 1.7f)); }
        [Test] public void WalkingTowardsADoorIsNotLookingIntoIt() { Assert.AreEqual(9f, GlimpseAct.StraightAngle(7f), .01f); Assert.AreEqual(6f, GlimpseAct.StraightAngle(15f), .01f); var a = new GlimpseAct(6.5f, true); for (float t = 0; t < 2f; t += .05f) a.Tick(.05f, 7.5f, true, 15f, 0f, false, false); Assert.AreEqual(GlimpseAct.Phase.Stays, a.Now); }
        [Test] public void AVoiceSendsHimAwayAsSlowlyAsEver() { var (end, back, a) = Play(6.5f, _ => 90f, stop: t => t > 3f); Assert.AreEqual(GlimpseEnd.Broken, end); Assert.That(back, Is.InRange(2.9f, 3.2f)); Assert.GreaterOrEqual(a.Seconds, back + GlimpseAct.DrawsFor - .1f); Assert.AreEqual(GlimpseEnd.Looked, Play(6.5f, _ => 3f, stop: t => t > 3f).end); }
        [Test] public void OnlyTheStayKnowsTheDifficulty() { Assert.Greater(GlimpseAct.Stay(Difficulty.Viewer), GlimpseAct.Stay(Difficulty.Creator)); Assert.Greater(GlimpseAct.Stay(Difficulty.Creator), GlimpseAct.Stay(Difficulty.Lost)); foreach (Difficulty d in Enum.GetValues(typeof(Difficulty))) Assert.Less(Play(GlimpseAct.Stay(d), _ => 25f).a.Seconds, 20f, "after twenty seconds he would begin to perform"); }
        [Test] public void NothingMovesWhileThePictureStands() { var a = new GlimpseAct(6.5f); for (int i = 0; i < 100; i++) a.Tick(0f, 3f, true, 15f, 0f, false, false); Assert.AreEqual(GlimpseAct.Phase.Comes, a.Now); Assert.AreEqual(0f, a.Looked); }
        [Test] public void AFigureGoesOnlyWhenNobodyLooks()
        {
            var s = new GlimpseStill(); for (float t = 0; t < 90f; t += .1f) Assert.IsFalse(s.Tick(.1f, 5f, true, true), "it never moves while he looks"); Assert.IsFalse(s.Tick(.1f, 90f, false, false)); bool gone = false; for (float t = 0; t < 1f; t += .1f) gone |= s.Tick(.1f, 90f, false, false); Assert.IsTrue(gone); Assert.AreEqual(GlimpseEnd.Looked, s.End);
            s = new GlimpseStill(); gone = false; float at = 0f; for (; at < 120f && !gone; at += .1f) gone = s.Tick(.1f, 90f, false, false); Assert.That(at, Is.InRange(89f, 91f), "nobody has seen it"); Assert.AreEqual(GlimpseEnd.Unseen, s.End);
        }
    }

    /// <summary>The places against the plan of the mall: he stands on free floor behind the edge, is hidden from the way before he shows himself, and can be seen from where it begins.</summary>
    public class GlimpsePlaceTests
    {
        static Layout next; static Layout Next => next ??= Layout.Load(Repo.Need("tools/world/layout_next.json"));
        /// <summary>Where the player is when it begins. World coordinates; y is the floor.</summary>
        static readonly Dictionary<string, Vector3[]> ways = new()
        {
            ["stairs_ground"] = new[] { W(-20, 0, 10.5f) }, ["stairs_wide"] = new[] { W(-20, 0, 10.5f) }, ["coats"] = new[] { W(9, 0, -7), W(5, 0, -2), W(1, 0, 3) }, ["coats_film"] = new[] { W(9, 0, -7), W(5, 0, -2), W(1, 0, 3) }, ["ring_ahead"] = new[] { W(9, -5, -9), W(5, -5, -9.2f), W(2, -5, -9.4f) }, ["ring_behind"] = new[] { W(0, -5, -10), W(-2, -5, -9) },
            ["fitting_edge"] = new[] { W(-10, 0, 21.9f), W(-12, 0, 21.8f), W(-14, 0, 21.6f) }, ["fitting_low"] = new[] { W(-10, 0, 21.9f), W(-12, 0, 21.8f), W(-14, 0, 21.6f) }, ["stand_corner"] = new[] { W(-1, 0, 10.4f), W(-8, 0, 10.2f), W(-15, 0, 9.8f) }, ["stand_low"] = new[] { W(-1, 0, 10.4f), W(-8, 0, 10.2f), W(-15, 0, 9.8f) }, ["wc_corner"] = new[] { W(15.8f, 0, 0), W(14.5f, 0, -.5f), W(13, 0, -1.2f) }, ["wc_low"] = new[] { W(15.8f, 0, 0), W(14.5f, 0, -.5f), W(13, 0, -1.2f) },
            ["volt_glass"] = new[] { W(14.5f, 0, -1.5f), W(12, 0, -4) }, ["volt_low"] = new[] { W(14.5f, 0, -1.5f), W(12, 0, -4) }, ["plush"] = new[] { W(0, 0, -11), W(6, 0, -6.5f) }, ["plush_outside"] = new[] { W(0, 0, -11), W(6, 0, -6.5f) },
            ["own_door"] = new[] { W(39, 0, -1), W(42, 0, -1.2f), W(45, 0, -2) }, ["own_frame"] = new[] { W(38.5f, 0, 0), W(41, 0, -.6f), W(42, 0, .6f), W(45, 0, 0) }, ["court_corner"] = new[] { W(32.6f, 0, 0), W(35, 0, 0) },
        };
        static Vector3 W(float x, float y, float z) => new(x, y, z);

        [Test] public void EveryPlaceIsInTheLargerMall() { var wrong = new List<string>(); foreach (var p in GlimpsePlaces.All) { if (!GlimpsePlaces.Fits(Next, p, out var why)) wrong.Add($"{p.Id}: {why}"); if (!ways.ContainsKey(p.Id)) wrong.Add(p.Id + ": no way"); } Assert.IsEmpty(wrong, string.Join("\n", wrong)); }
        [Test] public void ThePlayerSeesTheFaceAndNothingElse()
        {
            var wrong = new List<string>(); foreach (var p in GlimpsePlaces.All)
            {
                float y = Next.FloorY(p.Storey); foreach (var at in ways[p.Id])
                {
                    var eye = at + Vector3.up * 1.62f; float d = new Vector2(at.x - p.Edge.x, at.z - p.Edge.y).magnitude; string who = $"{p.Id} from ({at.x}, {at.z}), {d:0.0} m: "; if (d < p.Near || d > p.Far) wrong.Add(who + "too near or too far"); if (!p.Seen.Split(' ').Contains(Next.RoomAt(at + Vector3.up * .3f))) wrong.Add(who + "stands in " + Next.RoomAt(at + Vector3.up * .3f));
                    var shown = p.Shown(y).Select(q => Blocked(eye, q, p)).ToList(); if (shown.Count(x => x == null) < (p.Kind == GlimpseKind.He ? 2 : 1)) wrong.Add(who + "not seen: " + string.Join(", ", shown.Select(x => x ?? "free"))); if (p.Kind != GlimpseKind.He) continue;
                    var out_ = p.Hidden(y).Where(q => Blocked(eye, q, p) == null).ToList(); if (out_.Count > 0) wrong.Add(who + $"he sticks out in {out_.Count} places, first {out_[0]}");
                }
            }
            Assert.IsEmpty(wrong, string.Join("\n", wrong));
        }
        [Test] public void AMallWithoutThePlaceHasNoGlimpse()
        {
            foreach (var p in GlimpsePlaces.All) { Assert.IsFalse(GlimpsePlaces.Fits(null, p, out _)); Assert.IsFalse(GlimpsePlaces.Fits(new Layout(), p, out _), p.Id); if (p.Id.StartsWith("stand_")) continue; /* the closed stand is the same in both malls */ Assert.IsFalse(GlimpsePlaces.Fits(Malls.Small, p, out var why), p.Id); Assert.IsNotEmpty(why); }
            var broken = Layout.Load(Repo.Need("tools/world/layout_next.json")); foreach (var d in new[] { "d_stairs_g", "d_ew_site" }) broken.Doors.Remove(d); broken.Props.RemoveAll(t => t.Id == "toy_kingdom_peeky_plush_big_1");
            foreach (var p in GlimpsePlaces.All) Assert.AreEqual(p.Door == null && p.Thing == null, GlimpsePlaces.Fits(broken, p, out _), p.Id); broken.Walls.Clear(); broken.Blocks.Clear(); foreach (var p in GlimpsePlaces.All.Where(p => p.Kind == GlimpseKind.He)) Assert.IsFalse(GlimpsePlaces.Fits(broken, p, out var why), p.Id + why);
        }
        [Test] public void NothingThrowsWithoutAGame() { var g = new Glimpses(); g.Tick(null, .1f); g.Tick(null, 0f); g.Stop(); Assert.IsNull(g.Now); }
        [Test] public void TheLeafIsWhereHeHoldsIt() { foreach (var p in GlimpsePlaces.All.Where(p => p.Door != null && !p.Pushed)) Assert.IsTrue(GlimpsePlaces.LeafEdges(Next.Doors[p.Door], p.Gap, p.Pushed).Any(e => (e - p.Edge).magnitude < .02f), p.Id); }

        /// <summary>The first thing between two points: walls, blocks, pillars, things, the floors, the leaves of his door. Glass and shop grilles that are up do not count, doors stand open.</summary>
        static string Blocked(Vector3 a, Vector3 b, GlimpsePlace p)
        {
            foreach (var w in Next.Walls) if (Cuts(w.Center, w.Size, 0f, a, b)) return "wall"; foreach (var w in Next.Blocks) if (Cuts(w.Center, w.Size, 0f, a, b)) return w.Id; foreach (var c in Next.Pillars) if (Cuts(c.Foot + Vector3.up * (c.H / 2), new Vector3(c.Radius * 1.8f, c.H, c.Radius * 1.8f), 0f, a, b)) return "pillar";
            foreach (var t in Next.Props) if (t.Id != p.Thing && Mathf.Max(t.Size.x, t.Size.y, t.Size.z) > .25f && Cuts(t.Pos + Vector3.up * (t.Size.y / 2), t.Size, t.Yaw, a, b)) return t.Id;
            if (p.Glass && Cuts(new Vector3(21, 1.6f, 12), new Vector3(5, 3.2f, .1f), 0f, a, b)) return "the grille of the TV shop, down until c4.02";
            if (p.Door != null) { var d = Next.Doors[p.Door]; var free = GlimpsePlaces.LeafEdges(d, p.Gap, p.Pushed).ToList(); var along = d.AlongX ? new Vector2(1, 0) : new Vector2(0, -1); for (int i = 0; i < free.Count; i++) { var hinge = new Vector2(d.Pos.x, d.Pos.z) + along * ((i == 0 ? -1 : 1) * d.W / 2); var mid = (hinge + free[i]) / 2; var l = free[i] - hinge; if (Cuts(new Vector3(mid.x, d.Pos.y + d.H / 2, mid.y), new Vector3(.05f, d.H, l.magnitude), Mathf.Atan2(l.x, l.y) * Mathf.Rad2Deg, a, b)) return "leaf"; } }
            foreach (var s in Next.Storeys.Values) { if (s.Id == "B" || (a.y - s.Y) * (b.y - s.Y) >= 0f) continue; var q = Vector3.Lerp(a, b, (s.Y - a.y) / (b.y - a.y)); if (!Next.Holes.Any(h => h.Id == s.Id && h.Kind != "glass_floor" && Mathf.Abs(h.Center.x - q.x) <= h.Size.x / 2 && Mathf.Abs(h.Center.z - q.z) <= h.Size.z / 2)) return "floor"; } return null;
        }
        static bool Cuts(Vector3 c, Vector3 size, float yaw, Vector3 a, Vector3 b)
        {
            Vector3 L(Vector3 p) { var d = p - c; float r = yaw * Mathf.Deg2Rad, s = Mathf.Sin(r), k = Mathf.Cos(r); return new Vector3(d.x * k - d.z * s, d.y, d.x * s + d.z * k); } var p = L(a); var v = L(b) - p; float t0 = 0f, t1 = .999f;
            for (int i = 0; i < 3; i++) { float h = size[i] / 2; if (Mathf.Abs(v[i]) < 1e-6f) { if (Mathf.Abs(p[i]) > h) return false; continue; } float x = (-h - p[i]) / v[i], z = (h - p[i]) / v[i]; t0 = Mathf.Max(t0, Mathf.Min(x, z)); t1 = Mathf.Min(t1, Mathf.Max(x, z)); } return t0 < t1;
        }
    }
}
