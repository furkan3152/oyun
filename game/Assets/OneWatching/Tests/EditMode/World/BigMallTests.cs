using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using OneWatching.Audio;
using OneWatching.World;
namespace OneWatching.Tests
{
    public class BigMallTests
    {
        [Test] public void EveryMallHasRoomForItsZones() { foreach (var (n, l) in Malls.All) { Assert.LessOrEqual(l.Rooms.Count + 2, RoomMask.Size, n); var p = new RoomPortals(l); Assert.AreEqual(l.Rooms.Count, p.Count); _ = new LightRig(l.Rooms.Count + 2); } }
        [Test] public void EverythingThatIsNamedCanBeReached()
        {
            foreach (var (n, l) in Malls.All)
            {
                var p = new RoomPortals(l); var c = new List<Vector3>(); var start = l.Get("spawn_main"); var bad = new List<string>(); int from = p.Index(l.RoomAt(start.Pos + Vector3.up * .5f));
                foreach (var a in l.Anchors.Values.Concat(l.Hide.Values).Concat(l.Pose.Values)) if (!a.Id.StartsWith("closed_shop") && !p.Route(from, p.Index(l.RoomAt(a.Pos + Vector3.up * .5f)), start.Pos, a.Pos, null, c)) bad.Add(a.Id + " in " + l.RoomAt(a.Pos + Vector3.up * .5f)); foreach (var i in l.Items.Values) if (!p.Route(from, p.Index(l.RoomAt(i.Pos + Vector3.up * .2f)), start.Pos, i.Pos, null, c)) bad.Add("item " + i.Id + " in " + l.RoomAt(i.Pos + Vector3.up * .2f)); Assert.IsEmpty(bad, n + ": " + string.Join(", ", bad));
            }
        }
        [Test] public void EveryMarkHasAFloor()
        {
            foreach (var (n, l) in Malls.All) { var s = Solids.Build(l); var bad = l.Anchors.Values.Concat(l.Hide.Values).Concat(l.Pose.Values).Where(a => !s.Any(b => Malls.On(b, a.Pos))).Select(a => a.Id).ToList(); foreach (var k in l.Links) foreach (var e in new[] { k.A, k.B }) if (!s.Any(b => Malls.On(b, e, .12f))) bad.Add(k.Id + " " + e); foreach (var st in l.Steps) foreach (var w in st.Route) if (!s.Any(b => Malls.On(b, w.Pos, .12f)) && !s.Any(b => b.Kind == "ramp" && Malls.In(b, w.Pos + Vector3.down * .1f))) bad.Add(st.Id + " route " + w.Pos); Assert.IsEmpty(bad, n + ": " + string.Join(", ", bad)); }
        }
        [Test] public void EveryCameraSeesItsMark() { foreach (var (n, l) in Malls.All) { var s = Solids.Build(l); var bad = new List<string>(); foreach (var e in CameraTable.Build(l)) if (l.RoomAt(e.Pos) == null || !e.Away && !CameraTable.Clear(s, e.Pos, e.Look, 1.2f)) bad.Add(e.Id + " " + l.RoomAt(e.Pos) + ">" + l.RoomAt(e.Look)); Assert.IsEmpty(bad, n + ": " + string.Join(", ", bad)); } }
        [Test] public void ThePictureComesFromThePlanAndTheMarkFromTheStory()
        {
            var l = Layout.Load(); var before = CameraTable.Build(l); if (l.Cameras.Count > 0) return; var at = new Vector3(3, 3, -3); l.Cameras["cam_2"] = new Layout.CameraDef { Id = "cam_2", Pos = before.Find(e => e.Id == "cam_2").Pos, Look = Vector3.zero, State = "live" }; l.Cameras["cam_20"] = new Layout.CameraDef { Id = "cam_20", Pos = at, Look = at + Vector3.right * 5, State = "turned to the wall" }; l.Cameras["cam_23"] = new Layout.CameraDef { Id = "cam_23", Pos = at, Look = Vector3.zero, State = "dead since 2019" };
            var c = CameraTable.Build(l).ToDictionary(e => e.Id); Assert.AreEqual(3, c.Count); Assert.AreEqual(62f, c["cam_2"].Fov); Assert.AreEqual(before.Find(e => e.Id == "cam_2").Look, c["cam_2"].Look); Assert.IsTrue(c["cam_20"].Away); Assert.Less(c["cam_20"].Look.x, at.x); Assert.IsTrue(c["cam_23"].Dead); Assert.IsFalse(c["cam_2"].Dead);
        }

        // ---- storeys above the ceilings
        [Test] public void AboveTheCeilingsOnlyTheWalkwaysCarry()
        {
            foreach (var l in Malls.All.Select(m => m.l).Append(Malls.Small).Where(m => m.Walkways.Count > 0))
            {
                var s = Solids.Build(l); float y = l.FloorY("C"); var up = s.Where(b => b.Walkable && Mathf.Abs(b.Center.y + b.Size.y / 2 - y) < .01f).ToList(); Assert.IsNotEmpty(up); Assert.IsTrue(up.All(b => b.Kind == "walkway")); foreach (var b in up) Assert.IsTrue(l.Walkways.Any(w => w.Contains(new Vector2(b.Center.x, b.Center.z))));
                for (int i = 0; i < up.Count; i++) for (int k = 0; k < i; k++) Assert.IsFalse(Mathf.Abs(up[i].Center.x - up[k].Center.x) < (up[i].Size.x + up[k].Size.x) / 2 - .02f && Mathf.Abs(up[i].Center.z - up[k].Center.z) < (up[i].Size.z + up[k].Size.z) / 2 - .02f, "two gratings on top of each other");
                // rails stand beside the way, never across it
                foreach (var r in s.Where(b => b.Kind == "walk_rail")) foreach (var w in l.Walkways) { var q = new Rect(w.xMin + .1f, w.yMin + .1f, w.width - .2f, w.height - .2f); Assert.IsFalse(q.Overlaps(new Rect(r.Center.x - r.Size.x / 2, r.Center.z - r.Size.z / 2, r.Size.x, r.Size.z)), "a rail across a walkway at " + r.Center); }
                Assert.IsTrue(s.Any(b => b.Kind == "walk_rail"));
            }
        }
        [Test] public void UnderTheSkyThereIsNoCeilingAndThePaneCarriesNobody()
        {
            var l = Malls.Small; var s = Solids.Build(l); Assert.IsEmpty(Solids.Ceiling(l, l.Rooms["roof"])); var pane = s.Single(b => b.Kind == "skylight"); Assert.IsFalse(pane.Walkable); Assert.IsFalse(pane.Opaque); Assert.IsFalse(s.Any(b => Malls.On(b, new Vector3(5, 13, -5)))); Assert.IsTrue(s.Any(b => Malls.On(b, new Vector3(1, 13, -1))));
            Assert.IsFalse(s.Any(b => b.Kind == "roof" && Mathf.Abs(b.Center.x - 5) < b.Size.x / 2 && Mathf.Abs(b.Center.z + 5) < b.Size.z / 2 && b.Center.y < 10 && b.Center.y > 9), "the open ceiling of the shop is closed"); Assert.IsTrue(s.Any(b => b.Kind == "roof" && b.Id == "back"));
        }
        [Test] public void WhoeverStepsOffALadderStandsOnSomething()
        {
            foreach (var l in Malls.All.Select(m => m.l).Append(Malls.Small)) { var s = Solids.Build(l); foreach (var k in l.Links.Where(k => k.Kind == "ladder")) { var top = k.A.y > k.B.y ? k.A : k.B; var foot = k.A.y > k.B.y ? k.B : k.A; var d = Solids.LadderSide(l, foot, top); var p = top + d * .75f; Assert.IsTrue(s.Any(b => Malls.On(b, p)), k.Id); Assert.IsFalse(s.Any(b => !b.Walkable && Malls.In(b, p + Vector3.up)), k.Id + " ends in a wall"); } }
        }
        [Test] public void ALadderEndsOnFreeFloorAlsoWhereSomethingIsBuiltOverIt()
        {
            var floor = new Solid { Kind = "floor", Center = new Vector3(0, -.15f, 0), Size = new Vector3(10, .3f, 10), Rot = Quaternion.identity, Walkable = true }; var house = new Solid { Kind = "furniture", Center = new Vector3(0, .33f, .4f), Size = new Vector3(1.2f, .66f, 1.2f), Rot = Quaternion.identity };
            Assert.AreEqual(Vector3.zero, Solids.Clear(new List<Solid> { floor }, Vector3.zero)); var p = Solids.Clear(new List<Solid> { floor, house }, Vector3.zero); Assert.Less(p.z, -.57f); Assert.Less(p.magnitude, 1.3f);
        }
        [Test] public void AStepOfTheStairsIsNoFurniture()
        {
            foreach (var l in Malls.All.Select(m => m.l)) foreach (var r in l.Ramps.Values)
            {
                float run = r.AlongX ? r.XZ.width : r.XZ.height; int n = Mathf.RoundToInt(run / .25f); for (int i = 0; i < n; i++)
                {
                    float k = (i + .5f) / n, top = Mathf.Lerp(r.YMin, r.YMax, k), low = Mathf.Min(r.YMin, r.YMax); if (top - low < .1f) continue; float at = (r.AlongX ? r.XZ.xMin : r.XZ.yMin) + run * k; var c = r.AlongX ? new Vector3(at, (top + low) / 2, r.XZ.center.y) : new Vector3(r.XZ.center.x, (top + low) / 2, at); float wide = (r.AlongX ? r.XZ.height : r.XZ.width) + .8f;
                    Assert.IsTrue(Solids.IsStep(l, new Bounds(c, r.AlongX ? new Vector3(run / n, top - low, wide) : new Vector3(wide, top - low, run / n))), r.Id); Assert.IsFalse(Solids.IsStep(l, new Bounds(c + Vector3.up, new Vector3(.4f, top - low, .4f))), "something that stands on " + r.Id);
                }
            }
        }
        [Test] public void EveryNarrowDoorIsWideEnoughForWhoeverLooksForAWay()
        {
            // (the small one of the tests has a wall that runs on through its door)
            foreach (var l in Malls.All.Select(m => m.l)) { var real = Solids.Build(l); int walls = real.Count(s => s.Kind == "wall"); var s = Solids.ForFeet(l, real); Assert.AreEqual(walls, real.Count(x => x.Kind == "wall")); foreach (var d in l.Doors.Values.Where(d => d.W >= .7f && d.W <= Solids.Narrow)) for (float t = -d.W / 2 - .02f; t <= d.W / 2 + .02f; t += .05f) Assert.IsFalse(s.Any(x => x.Kind == "wall" && Malls.In(x, d.Pos + (d.AlongX ? Vector3.right : Vector3.forward) * t + Vector3.up)), d.Id); }
        }
        [Test] public void TheCabinIsOpenWhereItHasDoors()
        {
            foreach (var l in Malls.All.Select(m => m.l).Append(Malls.Small)) { var s = Solids.Build(l); foreach (var b in l.Blocks.Where(b => b.Kind == "lift")) { var doors = Solids.LiftDoors(l, b); Assert.IsNotEmpty(doors, b.Id); foreach (var d in doors) for (float t = -.5f; t <= .5f; t += .25f) { var n = d.AlongX ? Vector3.forward : Vector3.right; var p = d.Pos + n * t + Vector3.up; Assert.IsFalse(s.Any(x => x.Kind is "lift" or "block" or "wall" && Malls.In(x, p)), d.Id + " is walled up"); } var mid = new Vector3(b.Center.x, b.Center.y, b.Center.z); Assert.IsFalse(s.Any(x => Malls.In(x, mid)), b.Id); } }
        }

        [Test] public void EveryCabinHasAFloorAndBelongsToARoom()
        {
            foreach (var (n, l) in Malls.All) { var s = Solids.Build(l); foreach (var lift in l.Lifts.Values) foreach (var stop in lift.Stops) { var at = new Vector3(lift.Shaft.center.x, l.FloorY(stop.Storey), lift.Shaft.center.y); Assert.IsTrue(s.Any(b => b.Walkable && Malls.On(b, at)), $"{n}: he falls down the shaft on {stop.Storey}"); Assert.IsNotNull(l.RoomAt(at + Vector3.up), $"{n}: the cabin on {stop.Storey} is in no room"); } }
        }

        [Test] public void TheBareBuildingStandsInItsRoomAndHasALookForEverything()
        {
            var looks = new WorldManifest(); looks.ReadEnv(File.ReadAllText(Malls.Asset("Art/Env/manifest.json"))); looks.ReadPropMaterials(File.ReadAllText(Malls.Asset("Art/Props/materials.json"))); var bad = new SortedSet<string>();
            foreach (var l in Malls.All.Select(m => m.l).Append(Malls.Small)) { var p = new RoomPortals(l); for (int i = 0; i < p.Count; i++) { var r = p[i]; var parts = Shell.Room(l, r, new LightField(p.Count + 2), i).Parts.ToList(); Assert.IsNotEmpty(parts, r.Id); var b = r.Bounds; Vector3 lo = b.min - new Vector3(1, 1.5f, 1), hi = b.max + new Vector3(1, 1.5f, 1); foreach (var (mat, points) in parts) { if (looks.Find(mat) == null) bad.Add(mat); foreach (var q in points) if (!(q.x > lo.x && q.y > lo.y && q.z > lo.z && q.x < hi.x && q.y < hi.y && q.z < hi.z)) { bad.Add($"{r.Id} {mat} {q}"); break; } } } }
            Assert.IsEmpty(bad, string.Join(", ", bad.Take(40)));
        }

        // ---- ways between the storeys
        [Test] public void LaddersAndRidesAreWaysAndNeverViews()
        {
            var l = Malls.Small; var p = new RoomPortals(l); var c = new List<Vector3>(); int back = p.Index("back"), attic = p.Index("attic"), roof = p.Index("roof"); Assert.IsTrue(p.Route(back, roof, new Vector3(15, 5, -2), new Vector3(1, 13, -1), null, c)); Assert.IsTrue(c.Any(q => q == l.Links.Find(k => k.Id == "ladder_up").B)); Assert.IsFalse(p.Route(back, roof, new Vector3(15, 5, -2), new Vector3(1, 13, -1), id => id != "ladder_roof", c)); Assert.IsFalse(p.Route(back, attic, new Vector3(15, 5, -2), new Vector3(15, 10, -5), id => id is not ("ladder_up" or "ride_fc" or "ride_gf"), c));
            Assert.IsFalse(p.Neighbours(back).Has(attic)); Assert.IsTrue(p.Neighbours(p.Index("shop")).Has(attic), "the open ceiling is a view"); Assert.IsFalse(p.Portals.Exists(q => q.Link == null && (q.A == back && q.B == attic || q.B == back && q.A == attic)));
            var eye = new Vector3(5, 6.6f, -9); foreach (var q in p.Portals) q.Blocked = q.Door != null; var view = Matrix4x4.Perspective(70, 1.7f, .05f, 100) * Matrix4x4.TRS(eye, Quaternion.Euler(-45, 0, 0), new Vector3(1, 1, -1)).inverse; Assert.IsTrue(p.Visible(p.Index("shop"), eye, view).Has(attic)); Assert.IsFalse(p.Visible(p.Index("shop"), eye, view).Has(back));
        }
        [Test] public void NobodyNeedsTheLift()
        {
            foreach (var (n, l) in Malls.All) { var p = new RoomPortals(l); var c = new List<Vector3>(); var lifts = l.Links.Where(k => k.Kind == "lift").Select(k => k.Id).ToHashSet(); var a = l.Get("atrium_center"); int from = p.Index(l.RoomAt(a.Pos + Vector3.up * .5f)); var bad = l.Anchors.Values.Where(x => !x.Id.StartsWith("closed_shop") && !p.Route(from, p.Index(l.RoomAt(x.Pos + Vector3.up * .5f)), a.Pos, x.Pos, id => !lifts.Contains(id), c)).Select(x => x.Id).ToList(); Assert.IsEmpty(bad, n + ": " + string.Join(", ", bad)); }
        }
        [Test] public void EveryPromptOfTheBuildingHasItsWords() { var j = File.ReadAllText(Malls.Asset("StreamingAssets/lines/ui_world.json")); foreach (var id in new[] { "open", "close", "peek", "ease_shut", "lift_grille", "light_button", "light_timer", "ladder_pull", "lift_call", "lift_floor", "lift_blank" }) StringAssert.Contains($"\"ui_world_{id}\"", j); }
        [Test] public void FarDistrictsSleepAndTheNextOneIsReady()
        {
            var l = Malls.Small; var p = new RoomPortals(l); int n = l.Rooms.Count + 2, far = p.Index("far"), back = p.Index("back"), attic = p.Index("attic"), hall = p.Index("hall"); var d = new Districts(p, n); Assert.IsTrue(d.Awake.Has(far), "until somebody is there everything is awake");
            d.Tick(1, back, RoomMask.None); for (int i = 0; i < 20; i++) d.Tick(1, back, RoomMask.None); Assert.IsFalse(d.Awake.Has(far)); Assert.IsTrue(d.Awake.Has(back)); Assert.IsTrue(d.Awake.Has(attic), "the ladder leads there"); Assert.IsTrue(d.Awake.Has(hall), "the lift goes there"); Assert.IsTrue(d.Awake.Has(n - 1) && d.Awake.Has(n - 2), "the bedroom and the street are no rooms of the mall");
            d.Tick(.1f, back, RoomMask.Bit(far)); Assert.IsTrue(d.Awake.Has(far), "a camera looks there"); d.Tick(1, back, RoomMask.None); Assert.IsTrue(d.Awake.Has(far), "not at once"); d.Tick(Districts.Linger, back, RoomMask.None); Assert.IsFalse(d.Awake.Has(far)); d.Tick(1, -1, RoomMask.None); Assert.IsTrue(d.Awake.Has(far), "nobody knows where he is"); d.Reset(); Assert.IsTrue(d.Awake.Has(far));
            foreach (var (name, m) in Malls.All) { var q = new RoomPortals(m); var w = new Districts(q, q.Count + 2); int at = q.Index(m.RoomAt(m.Get("spawn_main").Pos + Vector3.up * .5f)); for (int i = 0; i < 20; i++) w.Tick(1, at, RoomMask.None); for (int i = 0; i < q.Count; i++) if (q[i].District == q[at].District) Assert.IsTrue(w.Awake.Has(i), name); foreach (var k in q.Portals) if (k.A == at || k.B == at) Assert.IsTrue(w.Awake.Has(k.A) && w.Awake.Has(k.B)); if (m.Rooms.Values.Select(r => r.District).Distinct().Count() < 2) Assert.AreEqual(RoomMask.First(q.Count + 2), w.Awake, name); }
        }
        [Test] public void RoomsInViewWakeFirstAndSleepComesLast()
        {
            var q = new WakeQueue(RoomMask.Bit(0) | RoomMask.Bit(1)); var want = RoomMask.Bit(1) | RoomMask.Bit(2) | RoomMask.Bit(3); Assert.IsTrue(q.Next(want, RoomMask.Bit(3), 8, out int z, out bool w)); Assert.AreEqual(3, z); Assert.IsTrue(w); Assert.IsTrue(q.Next(want, RoomMask.Bit(3), 8, out z, out w)); Assert.AreEqual(2, z); Assert.IsTrue(q.Next(want, RoomMask.Bit(3), 8, out z, out w)); Assert.AreEqual(0, z); Assert.IsFalse(w); Assert.IsFalse(q.Next(want, RoomMask.None, 8, out _, out _)); Assert.IsTrue(q.Take(5)); Assert.IsFalse(q.Take(5));
        }

        // ---- the lift
        [Test] public void TheLiftComesStopsAndRidesOn()
        {
            var l = Malls.Small; var p = new LiftPlan(l, l.Lifts["lift"]); Assert.AreEqual(3, p.Halts.Count); Assert.AreEqual("G", p.Halts[p.At].Storey); Assert.AreEqual(14f, p.Seconds(1, 0)); Assert.AreEqual(14f, p.Seconds(1, 2)); Assert.Greater(p.Seconds(0, 2), 14f); Assert.AreEqual("c3.08", p.From); Assert.AreEqual(1, p.CabinAt(new Vector3(18, 5, -6))); Assert.AreEqual(-1, p.CabinAt(new Vector3(12, 5, -6))); Assert.AreEqual(2, p.HaltOf("d_lc"));
            var r = new LiftRide(p); var log = new List<string>(); r.Opens += h => log.Add("open " + h); r.Closes += h => log.Add("close " + h); r.Carries += (a, b) => log.Add($"carry {a}{b}"); r.Arrives += h => log.Add("at " + h); r.Starts += h => log.Add("start " + h);
            void Run(float s, bool held, bool shut) { for (float t = 0; t < s; t += .1f) r.Tick(.1f, held, shut); }
            r.Call(1); Run(12, false, true); Assert.IsEmpty(log, "it takes its time"); Run(3, false, true); CollectionAssert.AreEqual(new[] { "at 1", "open 1" }, log); log.Clear(); Run(20, true, false); Assert.IsEmpty(log, "it waits for whoever stands in it");
            r.Press(2); Assert.AreEqual("close 1", log[0]); Run(3, true, false); Assert.AreEqual(1, log.Count, "the doors are not shut yet"); Run(1, true, true); Assert.AreEqual("start 1", log[1]); r.Press(0); Run(14.5f, true, true); CollectionAssert.AreEqual(new[] { "close 1", "start 1", "carry 12", "at 2", "open 2" }, log); Assert.AreEqual(2, p.At);
            log.Clear(); r.Call(0); r.Tick(.1f, false, false); Assert.AreEqual("close 2", log[0]); Run(40, false, true); Assert.IsTrue(log.Contains("open 0")); Assert.IsFalse(log.Exists(x => x.StartsWith("carry"))); r.Reset(); Assert.AreEqual("G", p.Halts[p.At].Storey); Assert.AreEqual(LiftRide.Phase.Stands, r.Now);
        }
        [Test] public void NobodyCallsItAndItGoesHome()
        {
            var l = Malls.Small; var p = new LiftPlan(l, l.Lifts["lift"]); var r = new LiftRide(p) { Rest = 2 }; var log = new List<string>(); r.Opens += h => log.Add("open " + h); r.Arrives += h => log.Add("at " + h); void Run(float s, bool held, bool shut) { for (float t = 0; t < s; t += .1f) r.Tick(.1f, held, shut); }
            Run(LiftRide.Idle * 2, true, true); Assert.AreEqual(0, p.At, "not with him in it"); Run(LiftRide.Idle + 1, false, true); Assert.AreEqual(2, p.At); Assert.IsEmpty(log, "and nobody hears it"); r.Call(0); Run(LiftRide.Wait - 1, false, true); Assert.IsEmpty(log); Run(2, false, true); CollectionAssert.AreEqual(new[] { "at 0", "open 0" }, log);
        }
        [Test] public void ALongRideStopsOnceWhereNobodyIs()
        {
            var l = Malls.Small; var p = new LiftPlan(l, l.Lifts["lift"]); var r = new LiftRide(p); var log = new List<string>(); float t = 0; r.Opens += h => log.Add("open " + h); r.Closes += h => log.Add("close " + h); r.Carries += (a, b) => log.Add($"carry {a}{b}"); r.Trip(40, 1); r.Call(0); r.Press(2); while (p.At != 2 && t < 99) { t += .1f; r.Tick(.1f, true, true); }
            CollectionAssert.AreEqual(new[] { "open 0", "close 0", "carry 01", "open 1", "close 1", "carry 12", "open 2" }, log); Assert.AreEqual(40, t, 4); log.Clear(); r.Press(1); t = 0; while (p.At != 1 && t < 99) { t += .1f; r.Tick(.1f, true, true); } Assert.AreEqual(14, t, 1, "the next one is an ordinary ride");
        }
        [Test] public void EveryStopOfEveryLiftHasItsDoors() { foreach (var (n, l) in Malls.All) foreach (var d in l.Lifts.Values) { var p = new LiftPlan(l, d); foreach (var h in p.Halts) foreach (var id in h.Doors) { Assert.IsTrue(l.Doors.ContainsKey(id), n + " " + id); Assert.AreEqual(h.Y, l.Doors[id].Pos.y, .1f, id); } } }

        // ---- the clock over the street
        [Test] public void TheClockStopsWithTheCurrentAndComesBackWrong()
        {
            foreach (var (n, l) in Malls.Night)
            {
                var plan = new NightPlan(l); string back = l.Circuits["generator"].Back; var c = new StreetClock(plan, "c1.12", back); float? stood = c.Shows("c2.05", 0, out bool runs); Assert.IsFalse(runs, n); Assert.IsNotNull(stood); Assert.AreEqual(stood, c.Shows("c2.05", 9, out _), "it stands"); float? late = c.Shows("c4.02", 0, out runs); Assert.IsTrue(runs); float real = StreetClock.Minutes(plan.Step("c4.02").Clock) ?? 0; Assert.AreNotEqual(real % 720, late % 720, "nobody has set it"); Assert.AreEqual((late + 3) % 1440, c.Shows("c4.02", 3, out _) % 1440);
            }
            Assert.AreEqual(23f * 60 + 41, StreetClock.Minutes("23:41")); Assert.IsNull(StreetClock.Minutes("late"));
        }
    }
    public class SoundInTheMallTests
    {
        [Test] public void SoundFallsThroughAnOpenCeilingAndAFoldedLadderIsAShutHatch()
        {
            var l = Malls.Small; var g = new RoomGraph(l); var ear = new Vector3(5, 6.6f, -5); var above = new Vector3(1, 11, -5); RoomGraph.Path From(int room, Vector3 p) { g.Solve("shop", ear); return g.Evaluate(room, p); } Assert.Greater(From(g.Room("attic"), above).Gain, .7f); foreach (var d in g.Portals) if (d.Door != null) d.Open = 0; var hatch = g.Portals.Find(p => p.Ladder == "ladder_up"); Assert.AreEqual(0f, hatch.Open);
            g.Solve("back", new Vector3(15, 6.6f, -2)); float shut = g.Evaluate(g.Room("attic"), new Vector3(15, 11, -5)).Gain; hatch.Open = 1; g.Solve("back", new Vector3(15, 6.6f, -2)); Assert.Greater(g.Evaluate(g.Room("attic"), new Vector3(15, 11, -5)).Gain, shut * 2); var pane = g.Portals.Find(p => p.A == g.Room("roof") && p.Ladder == null || p.B == g.Room("roof") && p.Ladder == null); Assert.AreEqual(0f, pane.Open, "the pane of the roof is glass");
        }
        [Test] public void EveryRoomOfEveryMallIsHeardSomewhere() { foreach (var (n, l) in Malls.All) { var g = new RoomGraph(l); foreach (var p in g.Portals) p.Open = 1; var a = l.Get("atrium_center"); g.Solve(l.RoomAt(a.Pos), a.Pos + Vector3.up * 1.6f); foreach (var x in l.Anchors.Values) if (!x.Id.StartsWith("closed_shop")) { int room = g.Room(l.RoomAt(x.Pos + Vector3.up * .5f)); Assert.GreaterOrEqual(room, 0, n + " " + x.Id); var e = g.Evaluate(room, x.Pos); Assert.Greater(e.Gain, 0); Assert.Less(e.Distance, 400, n + " " + x.Id); } } }
    }
}
