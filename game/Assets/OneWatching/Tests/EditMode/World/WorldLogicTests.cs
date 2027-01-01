using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using OneWatching.World;
using UnityEngine;
namespace OneWatching.Tests
{
    public class LightRigTests
    {
        static readonly Bounds Mall = new(new Vector3(0, 2, 0), new Vector3(70, 15, 48));
        [Test] public void FadeReachesItsTargetOnTime() { var r = new LightRig(3); r.Set(1, LightLayer.Main, .4f, 2); for (int i = 0; i < 10; i++) r.Tick(.1f); Assert.That(r.Get(1, LightLayer.Main), Is.EqualTo(.7f).Within(.01f)); for (int i = 0; i < 11; i++) r.Tick(.1f); Assert.That(r.Get(1, LightLayer.Main), Is.EqualTo(.4f).Within(1e-4f)); Assert.That(r.Get(0, LightLayer.Main), Is.EqualTo(1)); }
        [Test] public void ANewFadeStartsWhereTheOldOneWas() { var r = new LightRig(1); r.Set(0, LightLayer.Main, 0, 1); for (int i = 0; i < 5; i++) r.Tick(.1f); float mid = r.Get(0, LightLayer.Main); r.Set(0, LightLayer.Main, 1, 1); r.Tick(.001f); Assert.That(r.Get(0, LightLayer.Main), Is.EqualTo(mid).Within(.02f)); }
        [Test] public void DelayHoldsTheOldValue() { var r = new LightRig(1); r.Set(0, LightLayer.Main, 0, .5f, null, 1); for (int i = 0; i < 9; i++) r.Tick(.1f); Assert.AreEqual(1, r.Get(0, LightLayer.Main)); for (int i = 0; i < 8; i++) r.Tick(.1f); Assert.AreEqual(0, r.Get(0, LightLayer.Main), 1e-4f); }
        [Test] public void FlickerNeverFlashesMoreThanThreeTimesASecond()
        {
            var r = new LightRig(4); for (int z = 0; z < 4; z++) r.Flicker(z, 12, 1); const float dt = 1 / 120f;
            for (int z = 0; z < 4; z++) { var dips = new List<float>(); bool low = false; for (int i = 0; i < 1400; i++) { if (z == 0 || true) r.Tick(dt); float v = r.Get(z, LightLayer.Main); if (v < .55f && !low) { low = true; dips.Add(i * dt); } else if (v > .75f) low = false; } for (int i = 3; i < dips.Count; i++) Assert.Greater(dips[i] - dips[i - 3], 1f); r.Flicker(Mathf.Min(3, z + 1), 12, 1); }
        }
        [Test] public void ReducedFlickerIsOneSlowSag() { var r = new LightRig(1) { Reduced = true }; r.Flicker(0, 2, 1); float last = 1; int turns = 0; bool down = true; float min = 1; for (int i = 0; i < 119; i++) { r.Tick(1 / 60f); float v = r.Get(0, LightLayer.Main); min = Mathf.Min(min, v); Assert.Less(Mathf.Abs(v - last), .03f); if (down && v > last + 1e-4f || !down && v < last - 1e-4f) { turns++; down = !down; } last = v; } Assert.LessOrEqual(turns, 1); Assert.Greater(min, .5f); }
        [Test] public void FlickerCanEndInTheDark() { var r = new LightRig(1); float told = -1; r.Changed += (z, l, v) => told = v; r.Flicker(0, 1, 1, 0); for (int i = 0; i < 80; i++) r.Tick(1 / 60f); Assert.AreEqual(0, r.Get(0, LightLayer.Main)); Assert.AreEqual(0, told); }
        [Test] public void RowsWalkTowardsThePlayerAndFinishOverHim()
        {
            var r = new LightRig(1); var rows = new List<float>(); bool done = false; r.Row += (d, v) => rows.Add(d); r.WaveDone += () => done = true; var me = new Vector3(5, 0, 2); r.StartWave(me, Mall, 6, 0); float at20 = -1, at4 = -1, time = 0;
            while (!done && time < 20) { r.Tick(.02f); time += .02f; if (at20 < 0 && r.MainAt(0, new Vector3(-15, 4, 2)) < .1f) at20 = time; if (at4 < 0 && r.MainAt(0, new Vector3(9, 4, 2)) < .1f) at4 = time; }
            Assert.That(time, Is.EqualTo(6).Within(.05f)); Assert.Greater(at4, at20); Assert.That(rows, Is.Ordered.Descending); Assert.That(rows.Count, Is.GreaterThan(8)); Assert.AreEqual(0, rows[^1]); Assert.AreEqual(0, r.MainAt(0, me), 1e-3f); r.ClearWave(); Assert.AreEqual(1, r.MainAt(0, me));
        }
        [Test] public void AfterTheSwitchTheTubesGlowOnForAMoment() { var r = new LightRig(1); r.Set(0, LightLayer.Main, 0); r.Tick(.01f); Assert.AreEqual(0, r.Power[0].x); Assert.Greater(r.Power[0].z, .1f); for (int i = 0; i < 100; i++) r.Tick(.02f); Assert.Less(r.Power[0].z, .01f); }
    }

    public class LightFieldTests
    {
        static (LightField, LightRig, RoomPortals, Layout) Mall()
        {
            var l = Layout.Load(); var p = new RoomPortals(l); var f = new LightField(p.Count); for (int i = 0; i < p.Count; i++) { var r = p[i]; f.Grid(i, r.XZ, r.Y + r.H, c => l.RoomAt(new Vector3(c.x, r.Y + 1, c.y)) == r.Id); }
            return (f, new LightRig(p.Count), p, l);
        }
        static void Apply(LightRig rig, RoomPortals p, LightPreset s) { for (int i = 0; i < p.Count; i++) { var k = LightPresets.Look(s, LightPresets.KindOf(p[i].Id, p[i].Style)); rig.Set(i, LightLayer.Main, k.Main); rig.Set(i, LightLayer.Emergency, k.Emer); } rig.Tick(.01f); }
        [Test] public void PresetsReadAsTheyShould()
        {
            var (f, rig, p, l) = Mall(); var at = l.Get("corridor_g_w").Pos + Vector3.up * 1.4f; int z = p.Index("concourse_g"), shop = p.Index("bellamys"); var inShop = l.Get("bellamys_center").Pos + Vector3.up * 1.4f; float L(int zone, Vector3 q) => LightField.Tone(f.Sum(zone, q, rig));
            Apply(rig, p, LightPreset.Open); Assert.Greater(L(z, at), .6f); Apply(rig, p, LightPreset.ClosedNight); float hall = L(z, at); Assert.Less(hall, .15f); /* few lamps on purpose; but a shop stands out from the corridor, and a figure in it counts as lit (from .10) with room to spare */ Assert.Greater(L(shop, inShop), .2f); Assert.Greater(L(shop, inShop), hall * 1.5f); Apply(rig, p, LightPreset.Blackout); Assert.AreEqual(0, L(z, at)); Assert.AreEqual(0, L(shop, inShop)); Apply(rig, p, LightPreset.Generator); Assert.Greater(L(z, at), .2f); Assert.Greater(L(z, at), hall * 2f, "the engine is worth its work");
        }
        [Test] public void LampIsABrightPoolWithAnEdge() { var p = new Vector3(0, 3, 0); Assert.Greater(LightField.Tone(LightField.LampAt(p, Vector3.down, 1, 6, 60, new Vector3(0, 1, 0))), .4f); Assert.AreEqual(0, LightField.LampAt(p, Vector3.down, 1, 6, 60, new Vector3(3, 1, 0))); Assert.AreEqual(0, LightField.LampAt(p, Vector3.down, 1, 6, 0, new Vector3(7, 1, 0))); }
        [Test] public void PoolTakesTheStrongestAndPrefersTheOldOnes()
        {
            var f = new LightField(2); var rig = new LightRig(2); f.Add(new LightField.Fixture { Pos = new Vector3(1, 3, 0), Intensity = 1, Range = 7, Zone = 0 }); f.Add(new LightField.Fixture { Pos = new Vector3(-1.05f, 3, 0), Intensity = 1, Range = 7, Zone = 0 }); f.Add(new LightField.Fixture { Pos = new Vector3(0, 3, 9), Intensity = 1, Range = 7, Zone = 1 });
            var r = new LightField.Fixture[4]; Assert.AreEqual(3, f.Nearest(Vector3.zero, rig, RoomMask.First(2), r, 4, r, 0)); Assert.AreEqual(1, r[0].Pos.x); Assert.AreEqual(2, f.Nearest(Vector3.zero, rig, RoomMask.Bit(0), r, 4, r, 0));
            var old = new[] { new LightField.Fixture { Pos = new Vector3(-1.05f, 3, 0) } }; Assert.AreEqual(1, f.Nearest(Vector3.zero, rig, RoomMask.Bit(0), r, 1, old, 1)); Assert.AreEqual(-1.05f, r[0].Pos.x);
        }
        [Test] public void DarkerPresetsStartFarAwayAndPowerReturnsNearby() { Assert.Greater(LightPresets.Delay(0, 40, 4, true), LightPresets.Delay(40, 40, 4, true)); Assert.Less(LightPresets.Delay(0, 40, 4, false), LightPresets.Delay(40, 40, 4, false)); }
    }

    public class BuildingTests
    {
        static Matrix4x4 View(Vector3 eye, float yaw, float pitch = 0, float fov = 75) => Matrix4x4.Perspective(fov, 16f / 9, .05f, 200) * (Matrix4x4.TRS(eye, Quaternion.Euler(pitch, yaw, 0), new Vector3(1, 1, -1)).inverse);
        static bool Has(RoomPortals p, RoomMask m, string id) => m.Has(p.Index(id));
        static string Names(RoomPortals p, RoomMask m) => string.Join(" ", Enumerable.Range(0, p.Count).Where(i => m.Has(i)).Select(i => p[i].Id));

        [Test] public void EveryRoomHasAWayInAndAllAnchorsAreReachable()
        {
            var l = Layout.Load(); var p = new RoomPortals(l); var c = new List<Vector3>(); var start = l.Get("spawn_main"); var bad = new List<string>();
            foreach (var a in l.Anchors.Values) if (!p.Route(p.Index(start.Room), p.Index(a.Room), start.Pos, a.Pos, null, c)) bad.Add(a.Id); Assert.IsEmpty(bad.Where(b => !b.StartsWith("closed_shop")).ToList());
        }
        [Test] public void RoutesObeyDoors() { var l = Layout.Load(); var p = new RoomPortals(l); var c = new List<Vector3>(); var a = l.Get("security_desk"); var b = l.Get("concourse_f" == null ? "x" : "gallery_n"); Assert.IsFalse(p.Route(p.Index("security"), p.Index("concourse_f"), a.Pos, b.Pos, d => d != "d_security", c)); Assert.IsTrue(p.Route(p.Index("security"), p.Index("concourse_f"), a.Pos, b.Pos, null, c)); Assert.AreEqual(3, c.Count); }
        [Test] public void AShopIsSeenThroughItsWindowsButNotThroughAWall()
        {
            var l = Layout.Load(); var p = new RoomPortals(l); foreach (var q in p.Portals) q.Blocked = q.Door != null; var eye = new Vector3(-20, 1.6f, 5); int room = p.Index(l.RoomAt(eye));
            var north = p.Visible(room, eye, View(eye, 0)); Assert.IsTrue(Has(p, north, "bellamys"), Names(p, north)); Assert.IsFalse(Has(p, north, "coffee"), Names(p, north)); Assert.IsFalse(Has(p, north, "mannequin_storage"), Names(p, north));
            var south = p.Visible(room, eye, View(eye, 180)); Assert.IsFalse(Has(p, south, "bellamys"), Names(p, south));
        }
        [Test] public void AClosedDoorHidesTheRoomBehindIt()
        {
            var l = Layout.Load(); var p = new RoomPortals(l); var eye = l.Get("svc_west_mid").Pos + Vector3.up * 1.6f; int room = p.Index("svc_west"); Portal(p, "d_storage", true); Assert.IsFalse(Has(p, p.Visible(room, eye, View(eye, 0)), "mannequin_storage")); Portal(p, "d_storage", false); Assert.IsTrue(Has(p, p.Visible(room, eye, View(eye, 0)), "mannequin_storage"));
        }
        [Test] public void ARoomOnlyAppearsBehindTheOpeningsOneSeesItThrough()
        {
            var l = Layout.Load(); var p = new RoomPortals(l); foreach (var q in p.Portals) q.Blocked = q.Door != null; var eye = new Vector3(-20, 1.6f, 5); int room = p.Index(l.RoomAt(eye)), shop = p.Index("bellamys"); var view = View(eye, 0); var holes = new Vector4[p.Count + 2]; var with = p.Visible(room, eye, view, holes); Assert.IsTrue(with == p.Visible(room, eye, view), "asking for the openings changes nothing");
            Assert.AreEqual(new Vector4(-1, -1, 1, 1), holes[room]); for (int i = 0; i < p.Count; i++) { var h = holes[i]; Assert.AreEqual(with.Has(i), h.x < h.z && h.y < h.w, p[i].Id); if (with.Has(i)) Assert.IsTrue(h.x >= -1.001f && h.y >= -1.001f && h.z <= 1.001f && h.w <= 1.001f, p[i].Id); }
            // whatever stands in the middle of a window of the shop has to be left in the picture
            int looked = 0; foreach (var q in p.Portals) if (!q.Blocked && q.Link == null && (q.A == room && q.B == shop || q.B == room && q.A == shop)) { var at = view * new Vector4(q.Mid.x, q.Mid.y, q.Mid.z, 1); if (at.w < .1f || Mathf.Abs(at.x) > at.w || Mathf.Abs(at.y) > at.w) continue; looked++; Assert.IsTrue(RoomPortals.Overlaps(new Bounds(q.Mid, Vector3.one * .1f), holes[shop], view)); } Assert.Greater(looked, 0);
        }
        [Test] public void OnlyWhatLiesOutsideAnOpeningIsLeftOut()
        {
            var view = View(Vector3.zero, 0); var middle = new Vector4(-.2f, -.2f, .2f, .2f); Assert.IsTrue(RoomPortals.Overlaps(new Bounds(new Vector3(0, 0, 10), Vector3.one), middle, view)); Assert.IsFalse(RoomPortals.Overlaps(new Bounds(new Vector3(6, 0, 10), Vector3.one), middle, view)); Assert.IsTrue(RoomPortals.Overlaps(new Bounds(new Vector3(6, 0, 10), new Vector3(12, 1, 1)), middle, view), "it reaches in"); Assert.IsTrue(RoomPortals.Overlaps(new Bounds(new Vector3(3, 0, 0), Vector3.one * 6), middle, view), "the eye stands in it");
        }
        [Test] public void ALampPaysOnlyForRoomsItsLightReaches()
        {
            var l = Layout.Load(); var p = new RoomPortals(l); foreach (var q in p.Portals) q.Blocked = q.Door != null; var at = l.Get("svc_west_mid").Pos + Vector3.up * 2.2f; int room = p.Index("svc_west"); var round = p.Lit(room, at, Vector3.down, 0); Assert.IsTrue(round.Has(room)); Assert.IsFalse(Has(p, round, "mannequin_storage"), Names(p, round)); Portal(p, "d_storage", false); Assert.IsTrue(Has(p, p.Lit(room, at, Vector3.down, 0), "mannequin_storage")); Assert.IsTrue(p.Lit(-1, at, Vector3.down, 60) == p.All);
            var hall = new Vector3(-20, 3.6f, 5); room = p.Index(l.RoomAt(hall)); int looked = 0; // both answers may name a room too many, never one too few: that would be a hole in a shadow
            foreach (var q in p.Portals) if (!q.Blocked && q.Link == null && (q.A == room || q.B == room) && (q.Mid - hall).magnitude > 1) { int behind = q.A == room ? q.B : q.A; looked++; Assert.IsTrue(p.Lit(room, hall, Vector3.down, 0).Has(behind), "bulb: " + p[behind].Id); foreach (float angle in new[] { 40f, 100f, 150f }) Assert.IsTrue(p.Lit(room, hall, (q.Mid - hall).normalized, angle).Has(behind), angle + ": " + p[behind].Id); } Assert.Greater(looked, 2);
        }
        // a tube along x: round, with rings
        static (Vector3[] p, Vector3[] n, int[] t) Tube(float radius, float length, int round, int rings)
        {
            var p = new List<Vector3>(); var n = new List<Vector3>(); var t = new List<int>(); for (int r = 0; r <= rings; r++) for (int i = 0; i <= round; i++) { float a = i % round * Mathf.PI * 2 / round; var d = new Vector3(0, Mathf.Cos(a), Mathf.Sin(a)); p.Add(d * radius + Vector3.right * length * r / rings); n.Add(d); } int w = round + 1; for (int r = 0; r < rings; r++) for (int i = 0; i < round; i++) { int a = r * w + i; t.AddRange(new[] { a, a + 1, a + w, a + 1, a + w + 1, a + w }); } return (p.ToArray(), n.ToArray(), t.ToArray());
        }
        [Test] public void AShadowHasFewerTrianglesButTheSameShape()
        {
            var (p, n, t) = Tube(.3f, 1, 64, 40); var less = Coarse.Less(p, n, t, .05f); Assert.Less(less.Length, t.Length / 2); Assert.Greater(Coarse.Area(p, less), Coarse.Area(p, t) * .79f); Assert.AreEqual(0, less.Length % 3);
            for (int i = 0; i < less.Length; i += 3) { var a = Vector3.Cross(p[less[i + 1]] - p[less[i]], p[less[i + 2]] - p[less[i]]); if (a.magnitude > 1e-4f) Assert.Greater(Vector3.Dot(a.normalized, n[less[i]]) * Mathf.Sign(Vector3.Dot(Vector3.Cross(p[t[1]] - p[t[0]], p[t[2]] - p[t[0]]), n[t[0]])), 0, "no face turns round"); }
        }
        [Test] public void AThinRailIsNeverLost()
        {
            var (p, n, t) = Tube(.004f, 2, 8, 2); foreach (float step in new[] { .006f, .012f, .026f, .05f }) Assert.Greater(Coarse.Area(p, Coarse.Less(p, n, t, step)), Coarse.Area(p, t) * .79f, step + "");
        }
        [Test] public void ALargeFaceStaysInItsPlane()
        {
            // a board with a small step round its front: the outermost corner of each cube lies in front of the board
            var p = new List<Vector3>(); var n = new List<Vector3>(); var t = new List<int>(); void Ring(float half, float z) { p.Add(new Vector3(-half, -half, z)); p.Add(new Vector3(half, -half, z)); p.Add(new Vector3(half, half, z)); p.Add(new Vector3(-half, half, z)); for (int i = 0; i < 4; i++) n.Add(Vector3.back); } Ring(.5f, 0); Ring(.505f, 0); Ring(.51f, -.012f); Ring(.515f, -.012f); Ring(.52f, 0); t.AddRange(new[] { 0, 2, 1, 0, 3, 2 }); for (int r = 0; r < 4; r++) for (int i = 0; i < 4; i++) { int a = r * 4 + i, b = r * 4 + (i + 1) % 4; t.AddRange(new[] { a, b, a + 4, b, b + 4, a + 4 }); }
            var less = Coarse.Less(p.ToArray(), n.ToArray(), t.ToArray(), .03f); for (int i = 0; i < less.Length; i += 3) { float size = Vector3.Cross(p[less[i + 1]] - p[less[i]], p[less[i + 2]] - p[less[i]]).magnitude; if (size > .5f) foreach (int k in new[] { 0, 1, 2 }) Assert.AreEqual(0, p[less[i + k]].z, .0031f); }
        }
        static void Portal(RoomPortals p, string door, bool blocked) { foreach (var q in p.Portals) if (q.Door == door) q.Blocked = blocked; }
        [Test] public void TheChapelIsSeenThroughTheGlassFloor() { var l = Layout.Load(); var p = new RoomPortals(l); foreach (var q in p.Portals) q.Blocked = q.Door != null; var eye = new Vector3(0, 1.6f, -4.5f); var m = p.Visible(p.Index("concourse_g"), eye, View(eye, 0, 50)); Assert.IsTrue(Has(p, m, "chapel"), Names(p, m)); eye = new Vector3(0, 1.6f, -8); m = p.Visible(p.Index("concourse_g"), eye, View(eye, 0, -40)); Assert.IsTrue(Has(p, m, "concourse_f"), Names(p, m)); }
        [Test] public void NothingFallsThroughTheFloor()
        {
            var l = Layout.Load(); var s = Solids.Build(l); foreach (var a in l.Anchors.Values.Concat(l.Hide.Values).Concat(l.Pose.Values)) { bool on = s.Any(b => b.Walkable && Mathf.Abs(b.Center.y + b.Size.y / 2 - a.Pos.y) < .05f && Mathf.Abs(b.Center.x - a.Pos.x) <= b.Size.x / 2 + .01f && Mathf.Abs(b.Center.z - a.Pos.z) <= b.Size.z / 2 + .01f); Assert.IsTrue(on, a.Id); }
        }
        [Test] public void TheGalleryHasRailsExceptWhereTheEscalatorsArrive()
        {
            var s = Solids.Build(Layout.Load()).Where(x => x.Kind == "rail").ToList(); bool At(float x, float z) => s.Any(b => Mathf.Abs(b.Center.y - 5.54f) < .1f && Mathf.Abs(b.Center.x - x) <= b.Size.x / 2 + .1f && Mathf.Abs(b.Center.z - z) <= b.Size.z / 2 + .1f);
            Assert.IsTrue(At(0, 6)); Assert.IsTrue(At(0, -6)); Assert.IsTrue(At(-10, 0)); Assert.IsTrue(At(10, 0)); foreach (var id in new[] { "esc_up", "esc_down" }) { var r = Layout.Load().Ramps[id]; float z = r.XZ.center.y; Assert.IsFalse(At(10, z), id); Assert.IsFalse(At(10, z + .3f), id); Assert.IsFalse(At(10, z - .3f), id); }
        }
        [Test] public void RampsMeetBothFloors()
        {
            var l = Layout.Load(); foreach (var b in Solids.Build(l).Where(x => x.Kind == "ramp")) { var r = l.Ramps[b.Id]; var axis = r.AlongX ? Vector3.right : Vector3.forward; float half = Vector3.Dot(b.Size, axis) / 2; var hi = b.Center + b.Rot * (axis * half + Vector3.up * b.Size.y / 2); var lo = b.Center + b.Rot * (axis * -half + Vector3.up * b.Size.y / 2); Assert.That(hi.y, Is.EqualTo(r.YMax).Within(.01f)); Assert.That(lo.y, Is.EqualTo(r.YMin).Within(.01f)); }
        }
        [Test] public void SubtractKeepsTheArea() { var l = new List<Rect> { new(0, 0, 10, 8) }; Solids.Subtract(l, new Rect(2, 2, 3, 3)); Assert.That(l.Sum(r => r.width * r.height), Is.EqualTo(71).Within(1e-3f)); Assert.IsFalse(l.Any(r => r.Contains(new Vector2(3, 3)))); }
    }

    public class DoorMotionTests
    {
        static float Run(DoorMotion m, float seconds, System.Action<float> each = null) { for (float t = 0; t < seconds; t += 1 / 60f) { m.Tick(1 / 60f); each?.Invoke(m.Pos); } return m.Pos; }
        [Test] public void AllKindsArrive() { foreach (DoorKind k in System.Enum.GetValues(typeof(DoorKind))) { var m = new DoorMotion(k); m.Go(1, 1); Assert.AreEqual(1, Run(m, 2.5f), .001f, k.ToString()); Assert.IsFalse(m.Moving); m.Go(0, 1); Assert.AreEqual(0, Run(m, 2.5f), .001f, k.ToString()); m.Go(.3f, 1); Assert.AreEqual(.3f, Run(m, 2.5f), .001f, k.ToString()); } }
        [Test] public void AHeavyDoorStartsLater() { var a = new DoorMotion(DoorKind.Wood); var b = new DoorMotion(DoorKind.Exit); a.Go(1, 1); b.Go(1, 1); Run(a, .35f); Run(b, .35f); Assert.Greater(a.Pos, b.Pos); }
        [Test] public void ASlamIsFastAndLoudAndEndsShut() { var m = new DoorMotion(DoorKind.Metal, 1); float hit = 0; m.Event += (e, v) => { if (e == "stop") hit = v; }; m.Slam(); Run(m, .3f); Assert.Greater(hit, 4); Assert.AreEqual(0, Run(m, 1), .001f); }
        [Test] public void InterruptedDoorsDoNotJump() { var m = new DoorMotion(DoorKind.Wood); m.Go(1, 1); Run(m, .5f); float p = m.Pos; m.Go(0, 1); m.Tick(1 / 60f); Assert.That(m.Pos, Is.EqualTo(p).Within(.05f)); }
    }

    public class GlassTests
    {
        [Test] public void ShardsFillThePaneExactly() { var pane = new Rect(-4, -3, 8, 6); var c = Shards.Cut(pane, new Vector2(.7f, .4f), 6, 5); Assert.Greater(c.Count, 35); Assert.Less(c.Count, 110); Assert.That(c.Sum(Shards.Area), Is.EqualTo(48).Within(.05f)); var near = c.Where(s => (Shards.Centre(s) - new Vector2(.7f, .4f)).magnitude < 1).Average(Shards.Area); var far = c.Where(s => (Shards.Centre(s) - new Vector2(.7f, .4f)).magnitude > 3).Average(Shards.Area); Assert.Less(near * 3, far); }
        [Test] public void SameSeedSameShards() { var a = Shards.Cut(new Rect(0, 0, 2, 2), Vector2.zero, 4, 9); var b = Shards.Cut(new Rect(0, 0, 2, 2), Vector2.zero, 4, 9); Assert.AreEqual(a.Count, b.Count); Assert.AreEqual(Shards.Area(a[3]), Shards.Area(b[3])); }
        [Test] public void AShardFallsFiveMetresInASecondAndLiesFlat() { var f = new Falling { Pos = Vector3.zero, Rot = Quaternion.identity, Spin = new Vector3(3, 1, 2), Floor = -5 }; float first = -1; for (int i = 0; i < 400; i++) if (f.Tick(1 / 60f) > 0 && first < 0) first = i / 60f; Assert.That(first, Is.EqualTo(1).Within(.05f)); Assert.IsTrue(f.Rest); Assert.AreEqual(-5, f.Pos.y, 1e-3f); Assert.That(Mathf.Abs((f.Rot * Vector3.up).y), Is.GreaterThan(.99f)); }
    }

    public class HazardTests
    {
        static float Box(Vector3 p, Vector3 d, float max) { float t = max; if (d.x > 0) t = Mathf.Min(t, (4 - p.x) / d.x); if (d.x < 0) t = Mathf.Min(t, (-4 - p.x) / d.x); if (d.z > 0) t = Mathf.Min(t, (3 - p.z) / d.z); if (d.z < 0) t = Mathf.Min(t, (-3 - p.z) / d.z); return t; }
        [Test] public void AVacuumStaysInTheRoomAndCoversIt() { var v = new VacuumBrain(Vector3.zero, 30, 4); var seen = new HashSet<(int, int)>(); int bumps = 0; for (int i = 0; i < 60 * 600; i++) { v.Tick(1 / 60f, Box); if (v.Bumped) bumps++; Assert.LessOrEqual(Mathf.Abs(v.Pos.x), 4); Assert.LessOrEqual(Mathf.Abs(v.Pos.z), 3); seen.Add((Mathf.FloorToInt(v.Pos.x), Mathf.FloorToInt(v.Pos.z))); } Assert.Greater(bumps, 20); Assert.Greater(seen.Count, 38); }
        [Test] public void AVacuumThatIsPennedInIsQuietAndOneWithAGapGetsOut()
        {
            float Pen(Vector3 p, Vector3 d, float max) { float r = max; if (d.x > 1e-4f) r = Mathf.Min(r, (.22f - p.x) / d.x); if (d.x < -1e-4f) r = Mathf.Min(r, (-.22f - p.x) / d.x); if (d.z > 1e-4f) r = Mathf.Min(r, (.22f - p.z) / d.z); if (d.z < -1e-4f) r = Mathf.Min(r, (-.22f - p.z) / d.z); return Mathf.Max(0, r); }
            var v = new VacuumBrain(Vector3.zero, 20, 3); int bumps = 0; for (int i = 0; i < 60 * 120; i++) { v.Tick(1 / 60f, Pen); if (v.Bumped) bumps++; } Assert.LessOrEqual(bumps, 2, "it has no room to run up: it turns, and nobody hears it");
            float Lane(Vector3 p, Vector3 d, float max) { if (p.z > .6f) return max; float r = max; if (d.x > 1e-4f) r = Mathf.Min(r, (.45f - p.x) / d.x); if (d.x < -1e-4f) r = Mathf.Min(r, (-.45f - p.x) / d.x); if (d.z < -1e-4f) r = Mathf.Min(r, (-.6f - p.z) / d.z); return Mathf.Max(0, r); }
            for (int seed = 1; seed < 9; seed++) { v = new VacuumBrain(Vector3.zero, 180, seed * 31); float at = 99; for (int i = 0; i < 60 * 60 && at > 90; i++) { v.Tick(1 / 60f, Lane); if (v.Pos.z > 1) at = i / 60f; } Assert.Less(at, 40, "vacuum " + seed + " finds the open side of its shelf"); }
        }
        [Test] public void ItTripsRunnersOnceAndLeavesCrouchersAlone() { var v = new VacuumBrain(Vector3.zero, 0, 1); var feet = new Vector3(.2f, 0, 0); Assert.IsFalse(v.Trips(feet, 1.3f, true)); Assert.IsFalse(v.Trips(feet, 0, false)); Assert.IsTrue(v.Trips(feet, 4, false)); Assert.IsFalse(v.Trips(feet, 4, false)); Assert.AreEqual(VacuumBrain.Mode.Stuck, v.State); }
        [Test] public void OneStepWakesFortyToys()
        {
            var c = new ToyChain(); for (int i = 0; i < 40; i++) c.Add(new Vector3(i % 8, 0, i / 8)); int started = 0, alarms = 0; c.Started += _ => started++; c.Alarm += _ => alarms++; c.StepOn(new Vector3(5, 0, 5), 2); Assert.AreEqual(0, started); c.StepOn(new Vector3(3.1f, 0, 2), 2); Assert.AreEqual(1, started);
            int most = 0; for (int i = 0; i < 60 * 9; i++) { c.Tick(1 / 60f); most = Mathf.Max(most, c.Running); } Assert.AreEqual(40, started); Assert.AreEqual(1, alarms); Assert.AreEqual(40, most); Assert.AreEqual(0, c.Running);
        }
        [Test] public void AToyWithAnEmptyBatteryIsNoDanger()
        {
            var c = new ToyChain(); c.Add(Vector3.zero); c.Add(new Vector3(3, 0, 0)); int n = 0; c.Alarm += _ => n++; Assert.AreEqual(0, c.Nearest(new Vector3(1, 0, 0))); c.Kill(0); Assert.AreEqual(1, c.Awake); Assert.AreEqual(1, c.Nearest(new Vector3(1, 0, 0))); Assert.AreEqual(2f, c.Next(new Vector3(1, 0, 0)), 1e-4f);
            c.StepOn(Vector3.zero, 1); Assert.AreEqual(0, n); c.Kill(1); Assert.AreEqual(-1, c.Nearest(Vector3.zero)); Assert.AreEqual(float.MaxValue, c.Next(Vector3.zero)); c.StepOn(new Vector3(3, 0, 0), 1); Assert.AreEqual(0, n);
        }
        [Test] public void CarefulFeetPassCloser() { var c = new ToyChain(); c.Add(Vector3.zero); int n = 0; c.Alarm += _ => n++; c.StepOn(new Vector3(.25f, 0, 0), 1, .55f); Assert.AreEqual(0, n); c.StepOn(new Vector3(.25f, 0, 0), 0); Assert.AreEqual(0, n); c.StepOn(new Vector3(.25f, 0, 0), 1); Assert.AreEqual(1, n); }
        [Test] public void OneCameraPerFrameAndNoneWhileAMirrorIsUsed()
        {
            var s = new FeedSchedule(); for (int i = 0; i < 4; i++) { s.Add(); s.Want(i, true); } var n = new int[4]; for (int f = 0; f < 600; f++) { int i = s.Next(1 / 60f, false, 10, 1); if (i >= 0) n[i]++; } foreach (int c in n) Assert.That(c, Is.InRange(80, 101));
            for (int f = 0; f < 60; f++) Assert.AreEqual(-1, s.Next(1 / 60f, true, 10, 1)); for (int i = 0; i < 4; i++) s.Want(i, false); Assert.AreEqual(-1, s.Next(1, false, 10, 1));
        }
    }

    public class CameraAndArtTests
    {
        [Test] public void FeetOnTheGlassAreNotInTheChapel() { var l = Layout.Load(); var a = l.Get("atrium_center").Pos; Assert.AreEqual("concourse_g", l.RoomAt(a)); Assert.AreEqual("concourse_g", l.RoomAt(a + Vector3.up * .02f)); Assert.AreEqual("chapel", l.RoomAt(a + Vector3.down * .3f)); foreach (var k in l.Anchors.Values) if (k.Room is "concourse_g" or "chapel") Assert.AreEqual(k.Room, l.RoomAt(k.Pos), k.Id); }
        [Test] public void EveryCameraHangsInARoomAndSeesItsMark()
        {
            // where two rooms are one open floor (Bellamy's Home) it may look from one into the other. A wall between them is the mistake
            foreach (var (name, l) in Malls.All) { var s = Solids.Build(l); var bad = new List<string>(); var ids = new HashSet<string>(); foreach (var e in CameraTable.Build(l)) { Assert.IsTrue(ids.Add(e.Id)); if (l.RoomAt(e.Pos) == null || l.RoomAt(e.Look) == null || !CameraTable.Clear(s, e.Pos, e.Look)) bad.Add(e.Id + " " + l.RoomAt(e.Pos) + ">" + l.RoomAt(e.Look)); } Assert.IsEmpty(bad, name + ": " + string.Join(", ", bad)); }
        }
        [Test] public void CamerasShowTheRoomsOfTheStory() { var l = Layout.Load(); var c = CameraTable.Build(l).ToDictionary(e => e.Id, e => l.RoomAt(e.Pos)); Assert.AreEqual("security", c["cam_4"]); Assert.AreEqual("volthouse", c["cam_5"]); Assert.AreEqual("security", c["cam_6"]); Assert.AreEqual(l.RoomAt(l.Get("panel_bellamys").Pos + Vector3.up), c["cam_2"]); }
        [Test] public void ToysLeaveRoomForAFoot() { var p = Scatter.Floor(new Rect(-8.5f, 12.5f, 19, 11), 0, 40, .95f, q => q.x < 8, 614); Assert.AreEqual(40, p.Count); for (int i = 0; i < p.Count; i++) { Assert.Less(p[i].x, 8); for (int k = 0; k < i; k++) Assert.Greater((p[i] - p[k]).magnitude, .949f); } Assert.AreEqual(p[7], Scatter.Floor(new Rect(-8.5f, 12.5f, 19, 11), 0, 40, .95f, q => q.x < 8, 614)[7]); }
        [Test] public void AZoneOfTheManifestIsRead()
        {
            var m = new WorldManifest(); m.ReadEnv(@"{ 'materials': { 'mat_a': { 'set': 'brushed', 'col': '#ff0000', 'metal': 0.9, 'smooth': 0.8 }, 'emi_em_x': { 'set': 'smooth', 'col': '#ffffff', 'emi': '#00ff00', 'estr': 3, 'layer': 'emer' } }, 'zones': { 'restrooms': { 'fixtures': [ { 'pos': [8, 4, 14], 'color': '#ffeedd', 'intensity': 60, 'layer': 'main' }, { 'pos': [9, 3, 15], 'color': '#ffffff', 'intensity': 20, 'layer': 'emer' } ], 'cols': [ { 'kind': 'box', 'min': [1, 0, 2], 'max': [2, 1, 4] } ], 'rail_glass': [ [[0, 1], [4, 1], 5, 6] ], 'sky_glass': [], 'glass': [], 'extra': { 'mirror': { 'rect_z': [14, 18], 'y': [1, 2], 'x': 16.8, 'normal': [-1, 0, 0] } } } }, 'props': [ { 'id': 'p1', 'type': 'bench', 'pos': [1, 0, 2], 'yaw': 90, 'era': '1996' } ] }".Replace('\'', '"'));
            var z = m.Zones["restrooms"]; Assert.AreEqual(2, z.Fixtures.Count); Assert.AreEqual(new Vector3(8, 4, -14), z.Fixtures[0].Pos); Assert.AreEqual(LightLayer.Emergency, z.Fixtures[1].Layer); Assert.That(z.Fixtures[0].Intensity, Is.InRange(.7f, 1f)); Assert.AreEqual(new Vector3(1.5f, .5f, -3), z.Cols[0].box.center); Assert.AreEqual(new Vector3(1, 1, 2), z.Cols[0].box.size); Assert.AreEqual(4, z.Rails[0].Length);
            Assert.IsNotNull(z.Mirror); Assert.AreEqual(new Vector3(16.8f, 1.5f, -16), z.Mirror.Value.at); Assert.AreEqual(4, z.Mirror.Value.w); Assert.AreEqual(-90, m.Props[0].Yaw); Assert.AreEqual("1996", m.Props[0].Extra["era"]); var g = m.Find("emi_em_x"); Assert.AreEqual(1, g.Layer); Assert.Greater(g.Emission.g, 2.9f); Assert.AreEqual("brushed_a", m.Find("mat_a").Base); Assert.IsNull(m.Find("mat_nobody")); Assert.IsNotNull(m.Find("mat_wall_cream"));
        }
        [Test] public void ThePropListsOnDiskAreRead()
        {
            string dir = Path.Combine(Application.dataPath, "Art", "Props"); if (!File.Exists(Path.Combine(dir, "catalog.json"))) Assert.Ignore("props not made yet"); var m = new WorldManifest(); m.ReadPropMaterials(File.ReadAllText(Path.Combine(dir, "materials.json"))); m.ReadPropCatalog(File.ReadAllText(Path.Combine(dir, "catalog.json")));
            Assert.Greater(m.PropSizes.Count, 50); foreach (var (n, s) in m.PropSizes) Assert.Greater(s.x + s.y + s.z, 0, n); Assert.IsTrue(m.Find("mat_plastic_clear").Transparent); Assert.IsTrue(m.Find("emi_screen").Emits);
        }
        [Test] public void TheRoomOfDannyIgnoresTheMall() { var a = LightPresets.Look(LightPreset.Open, LightPresets.Kind.Set); var b = LightPresets.Look(LightPreset.Blackout, LightPresets.Kind.Set); Assert.AreEqual(a.Main, b.Main); Assert.AreEqual(a.Sky, b.Sky); Assert.Greater(LightPresets.Look(LightPreset.FakeMorning, LightPresets.Kind.Set).Sky.r, a.Sky.r * 4); }
    }
    public class MirrorTests
    {
        static bool HisBack(float x, float z, out Vector3 onFront, out Vector3 onBehind, out Vector3 side, out Vector3 middle)
        {
            Vector3 front = new(42.835f, 1.3f, 10f), eye = new(x, 1.66f, z), h = Quaternion.Euler(0f, 55f, 0f) * Vector3.forward, n = h * Mathf.Cos(6f * Mathf.Deg2Rad) + Vector3.up * Mathf.Sin(6f * Mathf.Deg2Rad), look = Vector3.right; middle = new Vector3(40f, .918f, 9.4f) + h * .02f; side = Quaternion.Euler(0f, 55f, 0f) * Vector3.right; onFront = onBehind = default;
            for (int i = 0; i < 8; i++) { var back = new Vector3(x, 1.36f, z) - look * .15f + Vector3.Cross(Vector3.up, look) * .045f; if (!MirrorMath.Twice(eye, back, front, Vector3.left, middle, n, out onFront, out onBehind)) return false; look = onFront - eye; look.y = 0f; look.Normalize(); } return true;
        }
        [Test] public void BehindTheFirstChairOneSeesOnesOwnBack()
        {
            foreach (var (x, z) in new[] { (40.6f, 10.2f), (41f, 10.6f), (41.2f, 10.8f) }) { Assert.IsTrue(HisBack(x, z, out var a, out var b, out var side, out var mid), x + " " + z); Assert.That(a.y, Is.InRange(.86f, 1.74f), "inside the glass on the wall"); Assert.That(a.z, Is.InRange(9.65f, 10.35f)); Assert.Less(Mathf.Abs(Vector3.Dot(b - mid, side)), .24f, "inside the standing one"); Assert.Less(Mathf.Abs(b.y - mid.y), .77f); }
            Assert.IsFalse(HisBack(41f, 8.2f, out var c, out var d, out var s, out var m) && Mathf.Abs(c.z - 10f) < .35f && Mathf.Abs(Vector3.Dot(d - m, s)) < .24f, "from the door it is only a mirror");
        }
        [Test] public void AGlassTurnsTheWorldRoundOnce() { Vector3 n = Vector3.back; var (at, look) = MirrorMath.Across(new Vector3(.3f, 1.6f, -2f), Quaternion.identity, Vector3.up * 1.5f, n); Assert.AreEqual(2f, at.z, 1e-5f); Assert.AreEqual(.3f, at.x, 1e-5f); Assert.AreEqual(-1f, (look * Vector3.forward).z, 1e-5f); Assert.AreEqual(1f, (look * Vector3.up).y, 1e-5f); }
    }
}
