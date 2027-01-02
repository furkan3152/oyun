using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using OneWatching.Chars;
using UnityEditor;
using UnityEngine;
namespace OneWatching.Tests.Characters
{
    public class CrowdTests
    {
        static readonly Rect Hole = Rect.MinMaxRect(-4, -3, 4, 3);
        static CrowdFloor Hall() { var f = new CrowdFloor(Rect.MinMaxRect(-31, -24, 31, 12), 0); f.Open(Rect.MinMaxRect(-31, -12, 31, 12), .55f); f.Open(Rect.MinMaxRect(-7, -24, 7, -12), .7f); f.Open(Rect.MinMaxRect(-3.5f, -13.2f, 3.5f, -10.8f)); f.Block(Hole, .5f); f.Block(Rect.MinMaxRect(-25, -2.5f, -19, 2.5f), .45f); foreach (var x in new[] { -28f, -16f, 0f, 16f, 28f }) f.AddGoal(new Vector3(x, 0, 10)); f.AddGoal(new Vector3(0, 0, -23)); return f; }
        static CrowdSim Sim(int n, bool leaving = false) { var s = new CrowdSim(96, Hall(), 5) { Exit = 5 }; s.Shoppers(n, 6, 2, leaving); return s; }

        [Test] public void WhoeverFilmsHasAPhoneAndItsGlassFacesHim()
        {
            foreach (var n in new[] { "film", "copy_film", "phone", "phone_look" }) Assert.AreNotEqual(PhoneInHand.Hold.None, PhoneInHand.Of(n, false), n); foreach (var n in new[] { "idle", "walk", "crouch", null }) Assert.AreEqual(PhoneInHand.Hold.None, PhoneInHand.Of(n, true)); Assert.AreEqual(PhoneInHand.Hold.Palm, PhoneInHand.Of("phone", true)); Assert.AreEqual(PhoneInHand.Hold.Ends, PhoneInHand.Of("film", true));
            foreach (var n in new[] { "copy_film", "phone_look" })
            {
                var p = Poses.Get(n); PhoneInHand.Place(PhoneInHand.Hold.Ends, p.HandR, p.FingersR, p.BackR, p.HandR, out var at, out var turn); Vector3 mid = at + turn * new Vector3(0f, .03f, .005f), eye = new(0f, 1.6f, .1f), glass = turn * Vector3.forward; Assert.Less(Mathf.Abs(mid.x), .03f, n + ": between both hands"); Assert.Greater(Vector3.Dot(glass, (eye - mid).normalized), .75f, n + ": he sees the glass"); Assert.Greater(Mathf.Abs((turn * Vector3.up).x), .95f, n + ": it lies"); Assert.Less((mid - p.HandR).magnitude, .2f);
            }
        }
        [Test] public void EveryGoalIsReachable() { var f = Hall(); Assert.AreEqual(6, f.Goals.Count); for (int g = 0; g < 6; g++) Assert.IsTrue(f.Reaches(new Vector3(-28, 0, 0), g)); }
        [Test] public void NobodyWalksOnTheGlassOrThroughWalls()
        {
            var f = Hall(); var s = new CrowdSim(96, f, 5) { Exit = 5 }; s.Shoppers(70, 6, 2, false); int bad = 0, jumps = 0; var last = s.Bodies.Select(b => b.Pos).ToArray();
            for (int t = 0; t < 3600; t++) { s.Tick(1 / 30f, new Vector3(8, 0, 6), true); for (int i = 0; i < s.Count; i++) { var p = s.Bodies[i].Pos; if (Hole.Contains(new Vector2(p.x, p.z)) || !f.Free(p)) bad++; if ((p - last[i]).magnitude > 1.7f / 30f) jumps++; last[i] = p; } }
            Assert.AreEqual(0, bad); Assert.AreEqual(0, jumps);
        }
        [Test] public void TheCrowdKeepsFlowing()
        {
            var s = Sim(70); var start = s.Bodies.Take(70).Select(b => b.Pos).ToArray(); var far = new float[70]; for (int t = 0; t < 3600; t++) { s.Tick(1 / 30f, default, false); for (int i = 0; i < 70; i++) far[i] = Mathf.Max(far[i], (s.Bodies[i].Pos - start[i]).magnitude); }
            Assert.Greater(far.Count(d => d > 6), 62, "somebody is stuck"); int walking = s.Bodies.Take(70).Count(b => b.Act == CrowdAct.Walk); Assert.That(walking, Is.InRange(20, 66));
        }
        [Test] public void TheyMakeRoomForThePlayer()
        {
            var s = Sim(70); var me = new Vector3(-10, 0, 7); int close = 0, n = 0; for (int t = 0; t < 2400; t++) { s.Tick(1 / 30f, me, true); if (t < 150) continue; for (int i = 0; i < s.Count; i++) { n++; if (Qx.FlatDist(s.Bodies[i].Pos, me) < .45f) close++; } } Assert.Less(close, n / 5000, "people walk through the player");
        }
        [Test] public void ClosingTimeEmptiesTheMallOnlyWhereNobodyLooks()
        {
            var s = Sim(18, true); bool look = true; s.Hidden = _ => !look; for (int t = 0; t < 30 * 90; t++) s.Tick(1 / 30f, default, false); Assert.AreEqual(18, s.Bodies.Take(18).Count(b => !b.Gone)); look = false; for (int t = 0; t < 30 * 60; t++) s.Tick(1 / 30f, default, false); Assert.Greater(s.Bodies.Take(18).Count(b => b.Gone), 14);
        }
        static CrowdSim Audience() { var s = new CrowdSim(128, null, 3); s.Audience(Seats.Studio(), 6, 0); return s; }
        [Test] public void AudienceFillsTheRisers() { var seats = Seats.Studio(); Assert.That(seats.Count, Is.InRange(60, 90)); Assert.IsTrue(seats.All(p => p.x > -11 && p.x < 11 && p.z > 11 && p.z < 24 && (p.x < -2 || p.x > 2))); Assert.Greater(Audience().Count, seats.Count * .85f); }
        [Test] public void NobodyClapsInTime()
        {
            var s = Audience(); s.React("clap", null, 1); var began = new HashSet<int>(); int first = -1, last = -1; for (int t = 0; t < 60; t++) { s.Tick(1 / 30f, default, false); for (int i = 0; i < s.Count; i++) if (s.Bodies[i].Act == CrowdAct.SitClap && began.Add(i)) { if (first < 0) first = t; last = t; } } Assert.AreEqual(s.Count, began.Count); Assert.Greater(last - first, 12); var phases = s.Bodies.Take(s.Count).Select(b => Mathf.Repeat(b.Clock, 1)).ToArray(); Assert.Greater(phases.Max() - phases.Min(), .8f);
        }
        [Test] public void OneOfThemLooksAtYouAndKeepsClapping()
        {
            var s = Audience(); var me = new Vector3(0, -5, 23); s.React("clap", null, 1); s.React("stare_one", me, 1); for (int t = 0; t < 30 * 20; t++) s.Tick(1 / 30f, me, true); Assert.GreaterOrEqual(s.Starer, 0); var b = s.Bodies[s.Starer]; Assert.AreEqual(CrowdAct.SitClap, b.Act); float yaw = Qx.Delta(b.Yaw, Qx.YawOf(me - b.Pos)); Assert.Less(Mathf.Abs(Qx.Delta(b.HeadYaw, Mathf.Clamp(yaw, -88, 88))), 3f); Assert.AreEqual(1, s.Bodies.Take(s.Count).Count(x => x.Stares)); s.React("hush", null, 1); for (int t = 0; t < 90; t++) s.Tick(1 / 30f, me, true); Assert.AreEqual(1, s.Bodies.Take(s.Count).Count(x => x.Act == CrowdAct.SitClap));
        }
        [Test] public void ApplauseDiesWithTheLights() { var s = Audience(); s.Applause = 1; for (int t = 0; t < 300; t++) s.Tick(1 / 30f, default, false); Assert.Greater(s.Bodies.Take(s.Count).Count(b => b.Act == CrowdAct.SitClap), s.Count * .7f); s.Applause = 0; s.React("hush", null, 1); for (int t = 0; t < 90; t++) s.Tick(1 / 30f, default, false); Assert.AreEqual(0, s.Bodies.Take(s.Count).Count(b => b.Act == CrowdAct.SitClap)); }
        [Test] public void FreezeStopsEverythingAndLetsGoAgain() { var s = Sim(40); for (int t = 0; t < 60; t++) s.Tick(1 / 30f, default, false); s.React("freeze", null, 1); var p = s.Bodies.Take(40).Select(b => (b.Pos, b.Clock)).ToArray(); for (int t = 0; t < 60; t++) s.Tick(1 / 30f, default, false); Assert.IsTrue(s.Bodies.Take(40).Select(b => (b.Pos, b.Clock)).SequenceEqual(p)); s.React("freeze", null, 0); for (int t = 0; t < 300; t++) s.Tick(1 / 30f, default, false); Assert.IsFalse(s.Bodies.Take(40).Select(b => (b.Pos, b.Clock)).SequenceEqual(p)); }

        [Test] public void ClipRowsStayInsideTheirClip()
        {
            foreach (bool pp in new[] { true, false }) { var c = new CrowdClip { Start = 40, Count = 12, Length = 1.7f, PingPong = pp }; float lastRow = -1; for (float t = 0; t < 20; t += .01f) { c.At(t, out int a, out int b, out float k); Assert.That(a, Is.InRange(40, 51)); Assert.That(b, Is.InRange(40, 51)); Assert.That(k, Is.InRange(0f, 1f)); if (pp) { float row = Mathf.Lerp(a, b, k); if (lastRow >= 0) Assert.Less(Mathf.Abs(row - lastRow), .2f); lastRow = row; } } }
        }
        static int Doubles(CrowdSim s, float near, bool standing = false) { int n = 0; for (int i = 0; i < s.Count; i++) for (int k = i + 1; k < s.Count; k++) if (!s.Bodies[i].Gone && !s.Bodies[k].Gone && s.Bodies[i].Model == s.Bodies[k].Model && (!standing || s.Bodies[i].Speed < .2f && s.Bodies[k].Speed < .2f) && Qx.FlatDist(s.Bodies[i].Pos, s.Bodies[k].Pos) < near) n++; return n; }
        [Test] public void NobodyStandsBesideHisDouble([Values(1, 2, 3, 4, 5, 6, 7, 8)] int seed)
        {
            var s = new CrowdSim(96, Hall(), seed) { Exit = 5 }; s.Regulars(26, 6, 0, false); Assert.AreEqual(0, Doubles(s, 2f), "at the start"); s.Hidden = _ => true; int met = 0, stood = 0, n = 0; for (int t = 0; t < 30 * 120; t++) { s.Tick(1 / 30f, default, false); if (t % 30 == 0) { n++; if (Doubles(s, 1.6f) > 0) met++; if (Doubles(s, 1.6f, true) > 0) stood++; } } Assert.LessOrEqual(stood, n * .02f, "standing about"); Assert.Less(met, n * .12f, "passing each other");
            var hall = new CrowdSim(128, null, seed); hall.Audience(Seats.Studio(), 6, 0); Assert.LessOrEqual(Doubles(hall, .7f), 1, "in the rows");
        }
        [Test] public void AFewPeopleAreStillAlive()
        {
            var rest = new List<(Vector3, float)> { (new Vector3(-12, 0, 6.6f), 180), (new Vector3(-11.2f, 0, 6.6f), 180), (new Vector3(12, 0, 7), 180), (new Vector3(20, 0, 8), 180), (new Vector3(27, 0, -8), 0) };
            var s = new CrowdSim(96, Hall(), 5) { Exit = 5 }; s.Regulars(22, 6, 2, false, rest, 4); Assert.AreEqual(26, s.Count); Assert.AreEqual(4, s.Bodies.Take(26).Count(b => b.Seated)); Assert.AreEqual(4, s.Bodies.Take(26).Where(b => b.Seated).Select(b => b.Pos).Distinct().Count());
            for (int i = 0; i < 22; i++) { if (s.Bodies[i].Model >= 6) Assert.Greater(s.Bodies[i].Mate, 0, "a child on its own"); if (s.Bodies[i].Mate > 0) { ref var m = ref s.Bodies[s.Bodies[i].Mate - 1]; Assert.Less(m.Model, 6); Assert.AreEqual(0, m.Mate); } }
            Assert.Greater(s.Bodies.Take(22).Count(b => b.Mate > 0), 4); var start = s.Bodies.Take(26).Select(b => b.Pos).ToArray(); var far = new float[26]; int apart = 0, pairs = 0; float quick = 0;
            for (int t = 0; t < 5400; t++) { s.Tick(1 / 30f, new Vector3(8, 0, 6), true); for (int i = 0; i < 26; i++) { ref var b = ref s.Bodies[i]; far[i] = Mathf.Max(far[i], (b.Pos - start[i]).magnitude); Assert.IsTrue(b.Seated || !Hole.Contains(new Vector2(b.Pos.x, b.Pos.z))); if (b.Mate > 0) { pairs++; if (Qx.FlatDist(b.Pos, s.Bodies[b.Mate - 1].Pos) > 3.5f) apart++; } if (!b.Seated) quick = Mathf.Max(quick, b.Speed); } }
            Assert.Greater(far.Take(22).Count(d => d > 6), 19, "somebody is stuck"); Assert.IsTrue(far.Skip(22).All(d => d == 0), "whoever sits stays where he is"); Assert.Less(apart, pairs * .06f, "they lose each other"); Assert.Less(quick, 1.65f);
        }
        [Test] public void TheCrowdCanBeDrawnInABuiltGame()
        {
            // The build leaves out the instanced version of a shader when no material of the project has instancing switched on.
            var m = AssetDatabase.FindAssets("OneWatchingCrowdPeople t:Material").Select(g => AssetDatabase.LoadAssetAtPath<Material>(AssetDatabase.GUIDToAssetPath(g))).FirstOrDefault(); Assert.IsTrue(m, "the material of the crowd is gone"); Assert.IsTrue(m.enableInstancing); Assert.AreEqual("OneWatching/Crowd", m.shader.name);
        }
        [Test] public void FarMeshIsMuchLighterAndStillWhole()
        {
            var f = Figure.Build(FigureKind.Man, 0); var bone = Enumerable.Repeat(0, f.V.Count).ToList(); int before = 0, after = 0; var used = new List<Vector3>(); foreach (var tris in f.Tris) { var v = new List<int>(); var t = new List<int>(); Decimate.Cluster(f.V, f.UV, bone, tris, .028f, v, t); before += tris.Count; after += t.Count; Assert.IsTrue(t.All(i => i >= 0 && i < v.Count)); used.AddRange(v.Select(i => f.V[i])); }
            Assert.Less(after, before * .6f); Assert.Greater(after, before * .05f); Assert.Less(f.V.Max(p => p.y) - used.Max(p => p.y), .03f); Assert.Less(used.Min(p => p.y) - f.V.Min(p => p.y), .03f);
        }
        [Test] public void FiguresAreSound([Values] FigureKind kind)
        {
            var f = Figure.Build(kind, 1); Assert.AreEqual(f.V.Count, f.N.Count); Assert.AreEqual(f.V.Count, f.S.Count); Assert.AreEqual(f.Parts.Count, f.Tris.Count); Assert.IsTrue(f.V.All(p => !float.IsNaN(p.x + p.y + p.z))); Assert.IsTrue(f.N.All(n => Mathf.Abs(n.magnitude - 1) < .02f)); foreach (var t in f.Tris) { Assert.AreEqual(0, t.Count % 3); Assert.IsTrue(t.All(i => i >= 0 && i < f.V.Count)); }
            float h = f.V.Max(p => p.y) - f.V.Min(p => p.y); Assert.That(h, kind == FigureKind.Peeky ? Is.InRange(2.4f, 3.1f) : kind == FigureKind.Kid ? Is.InRange(1.05f, 1.5f) : Is.InRange(1.55f, 2f));
        }
        [Test] public void EveryPoseTheStoryAsksForExists([Values("idle", "display_coat", "window", "lie_front", "clap", "phone", "repair", "reach", "hand_on_hip", "cover_eyes", "wave", "clap_open", "clap_shut", "sit", "copy_crouch")] string name) => Assert.IsTrue(Poses.Has(name));
        [Test] public void TheHugIsLongOnceShortTwiceThenNever() { Assert.Greater(Director.KillSeconds(true, 0, false), 3f); Assert.Less(Director.KillSeconds(true, 1, false), 1.5f); Assert.AreEqual(0, Director.KillSeconds(true, 2, false)); Assert.Less(Director.KillSeconds(true, 0, true), 1.5f); Assert.Less(Director.KillSeconds(false, 0, false), 1.3f); }
    }
}
