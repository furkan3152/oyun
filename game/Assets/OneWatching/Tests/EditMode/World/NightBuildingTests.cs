using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using OneWatching.World;
namespace OneWatching.Tests
{
    /// <summary>Doors, lamps and switches of the building at night.</summary>
    public class NightBuildingTests
    {
        // ---- a mall of three rooms with a night
        static readonly string Plan = @"{ ""version"": 2, ""wall_thickness"": 0.2, ""storeys"": { ""B"": { ""y"": -5, ""h"": 4.2 }, ""G"": { ""y"": 0, ""h"": 4.4 }, ""F"": { ""y"": 5, ""h"": 4.4 }, ""C"": { ""y"": 10, ""h"": 2.4 }, ""R"": { ""y"": 13, ""h"": 2.4 } },
            ""rooms"": { ""hall"": { ""storey"": ""G"", ""rect"": [0, 0, 20, 10], ""style"": ""concourse"", ""y"": 0, ""h"": 4.4, ""district"": 1, ""circuit"": ""main"" }, ""wc"": { ""storey"": ""G"", ""rect"": [20, 0, 24, 10], ""style"": ""restroom"", ""y"": 0, ""h"": 3 }, ""attic"": { ""storey"": ""C"", ""rect"": [0, 0, 20, 10], ""style"": ""attic"", ""y"": 10, ""h"": 2.4 } },
            ""walls"": [], ""windows"": {}, ""blocks"": {}, ""ramps"": {}, ""columns"": [], ""props"": [], ""holes"": [ { ""storey"": ""C"", ""rect"": [1, 1, 3, 3], ""kind"": ""skylight"" } ],
            ""doors"": { ""d_main"": { ""storey"": ""G"", ""pos"": [5, 0, 10], ""axis"": ""x"", ""w"": 5, ""h"": 3, ""kind"": ""glass"", ""exterior"": true, ""shutter"": true, ""night"": { ""gap"": 0, ""why"": ""steel"", ""until"": null } }, ""d_shop"": { ""storey"": ""G"", ""pos"": [2, 0, 0], ""axis"": ""x"", ""w"": 3, ""h"": 3, ""kind"": ""shutter"", ""night"": { ""gap"": 1.1, ""why"": ""habit"", ""until"": null } }, ""d_arcade"": { ""storey"": ""G"", ""pos"": [9, 0, 0], ""axis"": ""x"", ""w"": 3, ""h"": 3, ""kind"": ""shutter"", ""night"": { ""gap"": 0, ""why"": ""no power"", ""until"": ""c2.07"" } }, ""d_exit"": { ""storey"": ""G"", ""pos"": [0, 0, 5], ""axis"": ""z"", ""w"": 1, ""h"": 2, ""kind"": ""exit"", ""night"": { ""gap"": 0.05, ""why"": ""chain"", ""until"": null } } },
            ""anchors"": { ""desk"": { ""storey"": ""G"", ""pos"": [6, 0, 5], ""yaw"": 90, ""room"": ""hall"" }, ""hide_desk"": { ""storey"": ""G"", ""pos"": [6, 0, 6], ""yaw"": 0, ""room"": ""hall"", ""cover"": true, ""wave"": 1 } },
            ""hide"": { ""hide_crate"": { ""storey"": ""G"", ""pos"": [1, 0, 1], ""yaw"": 0, ""kind"": ""crate"", ""family"": ""box"", ""quality"": ""poor"", ""eye"": 0.8, ""room"": ""hall"" } }, ""pose"": {},
            ""alias"": { ""toilet"": ""wc"" }, ""groups"": { ""public"": [""hall"", ""wc""] }, ""areas"": { ""home_1"": { ""room"": ""hall"", ""rect"": [0, 0, 5, 5], ""name"": ""bedroom"", ""floor"": ""carpet"" } }, ""walkways"": [ { ""rect"": [0, 4, 20, 6] } ], ""open"": [ [""hall"", ""wc""] ], ""camps"": { ""sofa"": { ""storey"": ""G"", ""anchor"": ""desk"", ""pos"": [6, 0, 5], ""note"": """" } },
            ""switches"": [ { ""id"": ""btn"", ""kind"": ""button"", ""seconds"": 40, ""room"": ""hall"", ""at"": [ { ""storey"": ""G"", ""pos"": [1, 1.2, 9], ""yaw"": 180 } ] }, { ""id"": ""sensor"", ""kind"": ""motion"", ""seconds"": 12, ""room"": ""hall"", ""at"": [], ""per"": ""bay group"" } ],
            ""items"": { ""can"": { ""storey"": ""G"", ""pos"": [3, 0, 3], ""type"": ""fuel_can"", ""beat"": ""c3.21"", ""where"": ""dock"" } }, ""cameras"": { ""cam_1"": { ""storey"": ""G"", ""pos"": [6, 3.5, 9], ""look"": [0, 1, 0], ""console"": ""WEST"", ""state"": ""live"", ""room"": ""hall"" } },
            ""links"": { ""up"": { ""kind"": ""ladder"", ""a"": { ""storey"": ""G"", ""pos"": [1, 0, 1] }, ""b"": { ""storey"": ""C"", ""pos"": [1, 10, 1] }, ""seconds"": 6 } }, ""ladders"": { ""ladder_exit"": { ""folded"": true } }, ""lifts"": { ""lift"": { ""shaft"": [17, 0, 20, 4], ""stops"": [ { ""label"": ""G"", ""storey"": ""G"", ""doors"": [""a"", ""b""] } ] } },
            ""circuits"": { ""main"": { ""fed_by"": ""panel C (upstairs), engine (rest)"", ""back"": ""c3.21"" }, ""shop_a"": { ""fed_by"": ""panel_one (A)"", ""back"": ""c2.05"" }, ""shop_b"": { ""fed_by"": ""panel_two (B)"", ""back"": ""c2.07"" }, ""generator"": { ""fed_by"": ""engine, B"", ""back"": ""c3.21"" }, ""dead"": { ""fed_by"": ""dead"", ""back"": null } },
            ""steps"": [ " + S("c1.03-06", "d_exit", "", "ladder_exit") + "," + S("c1.09", "d_exit d_main d_arcade", "", "ladder_exit") + "," + S("c2.05", "d_exit d_main d_arcade", "", "ladder_exit") + "," + S("c2.07", "d_exit d_main", "d_arcade", "ladder_exit") + "," + S("c3.21", "d_exit d_main", "", "ladder_exit") + "," + S("c4.25", "d_exit d_main", "ladder_exit", "") + "," + S("c5.21", "d_exit d_main", "", "", "d_arcade") + "," + S("ending", "d_exit", "", "") + @" ] }";
        static string S(string id, string closed, string opens, string folded, string low = "") { string L(string s) => string.Join(",", s.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(x => "\"" + x + "\"")); return $"{{ \"id\": \"{id}\", \"title\": \"\", \"minute\": 1, \"minutes\": 2, \"tension\": 1, \"pos\": null, \"closed\": [{L(closed)}], \"opens\": [{L(opens)}], \"folded\": [{L(folded)}], \"lowered\": [{L(low)}], \"hunt\": [\"hall\"], \"route\": [ {{ \"at\": \"desk\", \"storey\": \"G\", \"pos\": [6, 0, 5], \"room\": \"hall\", \"seconds\": 9, \"what\": \"\" }} ], \"chase\": [] }}"; }
        static Layout Mall => Layout.Parse(Plan);

        // ---- hiding places in the building
        [Test] public void WhatShiftsWithHimIsOneThingPerPlace()
        {
            foreach (var (name, l) in Malls.Night) { var used = new Dictionary<string, string>(); int tents = 0; foreach (var a in l.Hide.Values) { var p = HideThings.Of(l, a); if (p == null) continue; tents++; Assert.IsNotNull(p.Id, $"{name} {a.Id}"); Assert.IsFalse(p.Dynamic, p.Id + " would fall over"); Assert.IsFalse(used.TryGetValue(p.Id, out var other), $"{name}: {a.Id} and {other} share {p.Id}"); used[p.Id] = a.Id; } Assert.Greater(tents, 5, name); }
        }
        static List<Solid> Furnished(Layout l) { var m = new WorldManifest(); m.ReadPropCatalog(System.IO.File.ReadAllText(Malls.Asset("Art/Props/catalog.json"))); var s = Solids.Build(l); m.AddProps(l, s); return s; }
        /// <summary>As the picker does it: from the chest to the place, all but the last hand's breadth.</summary>
        static bool Reaches(List<Solid> near, HashSet<string> own, Vector3 chest, Vector3 focus) { var v = focus - chest; float d = v.magnitude; if (d > 1.9f) return false; for (float t = 0f; t < d - .3f; t += .03f) { var p = chest + v * (t / d); foreach (var s in near) if (Malls.In(s, p) && !Malls.In(s, chest) && !(s.Kind == "furniture" && own.Contains(s.Id))) return false; } return true; }
        [Test] public void EveryHidingPlaceCanBeEnteredByHand() => CollectionAssert.IsEmpty(OutOfReach(l => l.Hide.Values.Select(a => (a.Id + " " + a.Family, a.Pos, PlayerLogic.HideStyle.FocusOf(a), l.FurnitureAt(a.Pos)))));
        [Test] public void EveryToolCanBeTaken() => CollectionAssert.IsEmpty(OutOfReach(l => l.Items.Values.Select(i => (i.Id, new Vector3(i.Pos.x, l.FloorY(i.Storey), i.Pos.z), i.Pos + Vector3.up * .06f, l.FurnitureAt(new Vector3(i.Pos.x, l.FloorY(i.Storey), i.Pos.z))))));
        [Test] public void EverySwitchCanBePressed() => CollectionAssert.IsEmpty(OutOfReach(l => l.Switches.Values.SelectMany(s => s.At).Select(a => (a.Id, new Vector3(a.Pos.x, l.FloorY(a.Storey), a.Pos.z), a.Pos, new HashSet<string>()))));
        static List<string> OutOfReach(Func<Layout, IEnumerable<(string id, Vector3 foot, Vector3 focus, HashSet<string> own)>> places)
        {
            var bad = new List<string>(); foreach (var (name, l) in Malls.All)
            {
                var all = Furnished(l); foreach (var (id, at, focus, own) in places(l))
                {
                    var near = all.Where(s => (s.Center - at).magnitude < 3f + s.Size.magnitude / 2).ToList(); bool ok = false; int free = 0;
                    for (int i = 0; i < 32 && !ok; i++) for (float r = .5f; r < 2f && !ok; r += .15f) { var foot = at + Quaternion.Euler(0, i * 11.25f, 0) * Vector3.forward * r; if (near.Any(s => !s.Walkable && (Malls.In(s, foot + Vector3.up * .5f) || Malls.In(s, foot + Vector3.up * 1.1f)))) continue; free++; ok = Reaches(near, own, foot + Vector3.up * 1.25f, focus) || Reaches(near, own, foot + Vector3.up * .7f, focus); }
                    if (!ok) bad.Add($"{name}: {id}, {free} places to stand");
                }
            }
            return bad;
        }
        [Test] public void AStoryThatPutsHimIntoAPlaceLetsHimOutIntoTheRoom()
        {
            var bad = new List<string>(); foreach (var (name, l) in Malls.All) { var all = Furnished(l); foreach (var a in l.Hide.Values) { var near = all.Where(s => !s.Walkable && (s.Center - a.Pos).magnitude < 3f + s.Size.magnitude / 2).ToList(); if (!PlayerLogic.HideStyle.WaysOut(a.Pos, a.Forward).Any(p => !near.Any(s => Malls.In(s, p + Vector3.up * .5f) || Malls.In(s, p + Vector3.up * 1.2f)))) bad.Add($"{name}: {a.Id} ({a.Family})"); } } CollectionAssert.IsEmpty(bad);
        }
        [Test] public void NobodyHidesWithHisFaceInAWall()
        {
            var bad = new List<string>(); foreach (var (name, l) in Malls.All) { var solids = Solids.Build(l); foreach (var a in l.Hide.Values) { if (!PlayerLogic.HideStyle.Of(a.Family ?? HideKinds.Family(a.Kind)).Front) continue; Vector3 at = a.Pos + Vector3.up * .3f, open = at + a.Forward * .55f; if (solids.Any(s => s.Opaque && (Malls.In(s, open) || Malls.In(s, Vector3.Lerp(at, open, .5f)) || Malls.In(s, at)))) bad.Add($"{name}: {a.Id} ({a.Kind})"); } } CollectionAssert.IsEmpty(bad, "from there one could not be seen, and could see nothing");
        }

        // ---- doors
        [Test] public void MetresAndOpennessAreTwoSidesOfOneDoor([Values] DoorKind kind) { if (kind == DoorKind.Open) return; foreach (float w in new[] { .9f, 1.8f }) foreach (float m in new[] { .05f, .3f, .7f }) { float p = DoorMotion.Openness(kind, w, 2.2f, m); Assert.AreEqual(m, DoorMotion.Metres(kind, w, 2.2f, p), .005f, $"{kind} {w}"); Assert.That(p, Is.InRange(0f, 1f)); } Assert.AreEqual(0f, DoorMotion.Openness(kind, 1, 2, 0)); Assert.AreEqual(1f, DoorMotion.Openness(kind, 1, 2, 99)); }
        [Test] public void AGrilleLetsHimThroughFromAMetreOn()
        {
            Assert.IsTrue(DoorMotion.Passes(DoorKind.Shutter, 3, DoorMotion.Openness(DoorKind.Shutter, 5, 3, 1.1f), true)); Assert.IsFalse(DoorMotion.Passes(DoorKind.Shutter, 3, DoorMotion.Openness(DoorKind.Shutter, 5, 3, NightPlan.Hand), false)); Assert.IsTrue(DoorMotion.Passes(DoorKind.Wood, 2, 0, false), "whoever comes opens it"); Assert.IsFalse(DoorMotion.Passes(DoorKind.Wood, 2, 0, true));
            foreach (var (n, l) in Malls.Night) foreach (var d in l.Doors.Values) if (d.Night != null && d.Night.Gap >= 1 && d.Kind == "shutter") Assert.IsTrue(DoorMotion.Passes(DoorKind.Shutter, d.H, DoorMotion.Openness(DoorKind.Shutter, d.W, d.H, d.Night.Gap), false), n + " " + d.Id);
        }
        [Test] public void ABeatAsksForDoorsThePlanChanges()
        {
            var p = new NightPlan(Mall); var day = DoorWant.Of(p, "d_shop", DoorKind.Shutter, "c1.04", false); Assert.IsTrue(day.Day); Assert.IsFalse(day.Locked); Assert.Greater(day.Gap, 3f); var night = DoorWant.Of(p, "d_shop", DoorKind.Shutter, "c2.05", false); Assert.AreEqual(1.1f, night.Gap); Assert.IsFalse(night.Locked); Assert.IsFalse(night.Lift);
            var shut = DoorWant.Of(p, "d_arcade", DoorKind.Shutter, "c2.05", false); Assert.AreEqual(0f, shut.Gap); Assert.IsTrue(shut.Locked); var low = DoorWant.Of(p, "d_arcade", DoorKind.Shutter, "c5.21", false); Assert.IsTrue(low.Lift); Assert.IsFalse(low.Locked); var exit = DoorWant.Of(p, "d_exit", DoorKind.Exit, "c2.05", false); Assert.AreEqual(.05f, exit.Gap); Assert.IsTrue(exit.Locked, "the chain holds");
        }
        /// <summary>The rear door of the cinema: the beat unlocks it, he is still looking, and the scene already asks it to open.</summary>
        [Test] public void ADoorThePlanHasUnlockedOpensForTheSceneAtOnce()
        {
            var open = new DoorWant(false, 0f, false, false); var shut = new DoorWant(false, 0f, true, false); Assert.IsFalse(DoorWant.StillLocked(true, open)); Assert.IsTrue(DoorWant.StillLocked(true, shut)); Assert.IsTrue(DoorWant.StillLocked(true, null)); Assert.IsFalse(DoorWant.StillLocked(false, shut));
            Assert.IsTrue(DoorWant.LocksOnceShut(false, shut)); Assert.IsFalse(DoorWant.LocksOnceShut(true, shut)); Assert.IsFalse(DoorWant.LocksOnceShut(false, open)); Assert.IsFalse(DoorWant.LocksOnceShut(false, null));
        }

        [Test] public void OnlyWhatTheBeatChangesIsTouched()
        {
            var s = new DoorSteps(new NightPlan(Mall)); bool C(string d, DoorKind k, string beat, out DoorWant w) => s.Change(d, k, beat, false, out w); Assert.IsFalse(C("d_shop", DoorKind.Shutter, "c1.04", out _), "as by day already"); Assert.IsTrue(C("d_shop", DoorKind.Shutter, "c1.09", out var w)); Assert.AreEqual(1.1f, w.Gap); Assert.IsFalse(C("d_shop", DoorKind.Shutter, "c2.05", out _), "the player may have moved it"); Assert.IsFalse(C("d_shop", DoorKind.Shutter, "c3.21", out _));
            Assert.IsTrue(C("d_arcade", DoorKind.Shutter, "c2.05", out _)); Assert.IsTrue(C("d_arcade", DoorKind.Shutter, "c3.21", out w)); Assert.IsTrue(w.Day); s.Forget(); Assert.IsTrue(C("d_shop", DoorKind.Shutter, "c3.21", out _), "a reset puts it back to the day"); Assert.IsFalse(C("d_arcade", DoorKind.Shutter, "c3.21", out _));
        }
        [Test] public void NothingMovesBeforeHisEyes() { Assert.IsTrue(Unseen.Now(true, true, true, 0)); Assert.IsFalse(Unseen.Now(false, true, false, 50)); Assert.IsFalse(Unseen.Now(false, false, true, 5)); Assert.IsFalse(Unseen.Now(false, false, false, 1)); Assert.IsTrue(Unseen.Now(false, false, false, 5)); }
        [Test] public void EveryDoorOfEveryBeatHasAnAnswer()
        {
            foreach (var (n, l) in Malls.Night) { var p = new NightPlan(l); foreach (var st in l.Steps) foreach (var after in new[] { false, true }) foreach (var d in l.Doors.Values) { var w = DoorWant.Of(p, d.Id, d.Kind == "shutter" ? DoorKind.Shutter : DoorKind.Wood, st.Id, after); Assert.GreaterOrEqual(w.Gap, 0f); if (!w.Day && w.Gap <= 0) Assert.IsTrue(w.Locked, n + " " + st.Id + " " + d.Id); } }
        }
        /// <summary>What the player has to do in a beat has to be possible: every point of its way can be reached through the doors as they stand, with what the beat opens.</summary>
        [Test] public void TheWayOfEveryBeatIsOpen()
        {
            foreach (var (n, l) in Malls.Night)
            {
                var plan = new NightPlan(l); var p = new RoomPortals(l); var c = new List<Vector3>(); var bad = new List<string>(); foreach (var st in l.Steps)
                {
                    bool Pass(string id) { if (l.Links.Find(k => k.Id == id) is { } link) return link.Kind == "lift" ? link.Doors.All(d => plan.Gap(d, st.Id, true) is not 0f) : !plan.Folded(id, st.Id, true); if (!l.Doors.TryGetValue(id, out var d)) return true; if (plan.Lowered(id, st.Id)) return true; var g = plan.Gap(id, st.Id, true); return g == null || (d.Kind == "shutter" ? g >= DoorMotion.Duck : g > 0); }
                    for (int i = 1; i < st.Route.Count; i++) { var a = st.Route[i - 1].Pos; var b = st.Route[i].Pos; int ra = p.Index(l.RoomAt(a + Vector3.up * .5f)), rb = p.Index(l.RoomAt(b + Vector3.up * .5f)); if (ra < 0 || rb < 0) continue; if (!p.Route(ra, rb, a, b, Pass, c)) bad.Add($"{st.Id}: {p[ra].Id} > {p[rb].Id}"); }
                }
                Assert.IsEmpty(bad, n + ": " + string.Join(", ", bad));
            }
        }

        // ---- current and lamps
        [Test] public void ACircuitComesBackAtTheEndOfItsBeat()
        {
            var p = new NightPlan(Mall); Assert.IsTrue(p.Live("shop_a", "c1.04"), "by day"); Assert.IsFalse(p.Live("shop_a", "c1.09")); Assert.IsFalse(p.Live("shop_a", "c2.05"), "the beat brings it"); Assert.IsTrue(p.Live("shop_a", "c2.05", after: true)); Assert.IsTrue(p.Live("shop_a", "c2.07")); Assert.IsFalse(p.Live("dead", "c5.21")); Assert.IsTrue(p.Live(null, "c2.05")); Assert.IsTrue(p.Live("nobody", "c2.05")); Assert.IsTrue(p.Live("main", "end.4"));
        }
        [Test] public void TheSwitchByTheDoorIsStrongerThanThePower()
        {
            var r = new LightRig(3); void Run(float s) { for (float t = 0; t < s; t += .05f) r.Tick(.05f); } r.Set(0, LightLayer.Main, .5f); Run(.1f); r.Lamp(0, 1); Run(.1f); Assert.AreEqual(1f, r.Get(0, LightLayer.Main), .01f); Assert.IsTrue(r.Burns(0)); r.Lamp(0, .2f); Run(.1f); Assert.AreEqual(.5f, r.Get(0, LightLayer.Main), .01f, "a button never makes a room darker");
            r.Gate(0, false, .1f); Assert.IsFalse(r.Burns(0)); Run(.3f); Assert.AreEqual(0f, r.Get(0, LightLayer.Main), .001f); r.Set(0, LightLayer.Main, 1); Run(.2f); Assert.AreEqual(0f, r.Get(0, LightLayer.Main), .001f, "off is off through every preset"); r.Gate(0, true); Run(.1f); Assert.AreEqual(1f, r.Get(0, LightLayer.Main), .01f); Assert.AreEqual(1f, r.Get(1, LightLayer.Main), .01f, "its neighbour never noticed");
        }
        [Test] public void AFlickerThatEndsInTheDarkTakesTheButtonLampWithIt() { var r = new LightRig(1); r.Set(0, LightLayer.Main, 0); r.Lamp(0, 1); r.Flicker(0, .6f, .8f, 0); for (int i = 0; i < 40; i++) r.Tick(.05f); Assert.AreEqual(0f, r.Get(0, LightLayer.Main), .001f); Assert.IsFalse(r.Burns(0)); r.Lamp(0, 1); r.Tick(.05f); Assert.AreEqual(1f, r.Get(0, LightLayer.Main), .01f, "the button works again"); }
        [Test] public void LampsThatWaitAreOutAtNightAndOnByDay()
        {
            foreach (LightPresets.Kind k in Enum.GetValues(typeof(LightPresets.Kind))) { foreach (var p in new[] { LightPreset.ClosedNight, LightPreset.Blackout, LightPreset.Generator }) Assert.AreEqual(0f, LightPresets.Waiting(p, LightPresets.Look(p, k)).Main); Assert.AreEqual(LightPresets.Look(LightPreset.Open, k).Main, LightPresets.Waiting(LightPreset.Open, LightPresets.Look(LightPreset.Open, k)).Main); Assert.GreaterOrEqual(LightPresets.Lit(k), .45f); }
        }
        [Test] public void AButtonBurnsItsTimeAndAPressStartsItAgain()
        {
            var b = new SwitchBoard(Mall); var log = new List<string>(); b.Changed += (s, on, was, who) => log.Add($"{s.Id} {on} {was} {who}"); var btn = b.Get("btn"); Assert.IsFalse(btn.On); btn.Press(); Assert.IsTrue(btn.On); Assert.IsTrue(b.Lit("hall")); b.Tick(30); Assert.AreEqual(10f, btn.SecondsLeft, .01f); btn.Press("zoe"); Assert.AreEqual(40f, btn.SecondsLeft); b.Tick(41); Assert.IsFalse(btn.On); CollectionAssert.AreEqual(new[] { "btn True False player", "btn True True zoe", "btn False True time" }, log);
            btn.Works = false; btn.Press(); Assert.IsFalse(btn.On); btn.Works = true; btn.Press(); btn.Works = false; Assert.IsFalse(btn.On, "taking it away puts it out"); b.Reset(); Assert.IsTrue(btn.Works); btn.Press(); b.Quiet("hall"); Assert.IsFalse(btn.On); Assert.IsNull(b.Get("nobody"));
        }
        [Test] public void ASensorSeesItsRoomAndAHallLightsOneBayAtATime()
        {
            var l = Mall; l.Lights.Clear(); l.Lights["main_hall"] = new Layout.LightDef { Id = "main_hall", Room = "hall", Layer = LightLayer.Main, Baked = false, At = new List<Vector3> { new(3, 3, -5), new(17, 3, -5) } }; l.Switches["wc"] = new Layout.SwitchDef { Id = "wc", Kind = "motion", Seconds = 20, Room = "toilet" };
            var b = new SwitchBoard(l); Assert.AreEqual(2, b.Get("sensor").Parts.Count); b.Stir(new Vector3(4, 0, -5), "no_13"); Assert.IsTrue(b.Get("sensor_1").On); Assert.IsFalse(b.Get("sensor_2").On); Assert.IsTrue(b.Get("sensor").On); b.Stir(new Vector3(10, 0, -5), "player"); Assert.IsFalse(b.Get("sensor_2").On, "too far from both"); b.Tick(13); Assert.IsFalse(b.Get("sensor").On); b.Get("sensor").Press(); Assert.IsTrue(b.Get("sensor_2").On, "by hand all of them");
            b.Stir(new Vector3(22, 0, -5), "player"); Assert.IsTrue(b.Get("wc").On); Assert.IsTrue(b.Covers("wc")); b.Get("wc").Works = false; b.Stir(new Vector3(22, 0, -5), "player"); Assert.IsFalse(b.Get("wc").On); b.Stir(new Vector3(300, 0, 0), "player");
        }
        [Test] public void EveryLampThatWaitsHasSomethingToWaitFor()
        {
            Assert.IsTrue(SwitchBoard.Waits("motion 20 s", out string k, out float s)); Assert.AreEqual("motion", k); Assert.AreEqual(20f, s); Assert.IsFalse(SwitchBoard.Waits("hand", out _, out _)); Assert.IsFalse(SwitchBoard.Waits(null, out _, out _));
            foreach (var (n, l) in Malls.All) { var b = new SwitchBoard(l, new RoomPortals(l)); foreach (var d in l.Lights.Values) if (d.Layer == LightLayer.Main && SwitchBoard.Waits(d.SwitchedBy, out _, out _)) Assert.IsTrue(b.Covers(d.Room), n + " " + d.Id); foreach (var i in b.All) Assert.IsTrue(i.Lamp != null || i.Parts.Count > 0 || i.Rooms.All(l.Rooms.ContainsKey), n + " " + i.Id); foreach (var i in b.All) if (i.Kind == "button") Assert.IsNotEmpty(i.Rooms, i.Id); }
        }
        [Test] public void LampsGoOutInOrder()
        {
            var o = new LampOrder(); string Next(float dt) => o.Next(ref dt); Assert.IsNull(Next(1)); o.Start(new[] { "a", "b", "c" }, 2, "no_13"); Assert.AreEqual("no_13", o.Who); Assert.AreEqual("a", Next(.02f), "the first at once"); Assert.AreEqual(2, o.Left); Assert.IsNull(Next(1.9f)); Assert.AreEqual("b", Next(.2f));
            float dt = 5; var got = new List<string>(); o.Start(new[] { "x", "y", "z" }, 2, null); while (o.Next(ref dt) is { } id) got.Add(id); Assert.AreEqual("x y z", string.Join(" ", got), "a long frame holds more than one"); o.Start(new[] { "a", "b" }, 1, null); Next(.01f); o.Start(null, 0, null); Assert.IsNull(Next(9)); Assert.AreEqual(0, o.Left);
        }
        [Test] public void ANameOfLampsIsALampAnAreaOrARoom()
        {
            var l = Mall; l.Lights.Clear(); l.Lights["main_hall"] = new Layout.LightDef { Id = "main_hall", Room = "hall", Baked = true }; l.Lights["lamp_1"] = new Layout.LightDef { Id = "lamp_1", Room = "hall", Area = "home_1", Baked = false }; l.Lights["lamp_2"] = new Layout.LightDef { Id = "lamp_2", Room = "wc", Baked = false };
            var one = LampSet.Of(l, "lamp_1"); CollectionAssert.AreEqual(new[] { "lamp_1" }, one.Lamps); Assert.IsEmpty(one.Rooms); var area = LampSet.Of(l, "home_1"); CollectionAssert.AreEqual(new[] { "lamp_1" }, area.Lamps); Assert.IsEmpty(area.Rooms); var all = LampSet.Of(l, "public"); Assert.AreEqual(2, all.Lamps.Count); Assert.AreEqual(2, all.Rooms.Count); CollectionAssert.AreEqual(new[] { "hall" }, LampSet.Of(l, "main_hall").Rooms); Assert.IsFalse(LampSet.Of(l, "nobody").Any); Assert.IsTrue(LampSet.Of(l, "bedroom_desk", x => x == "bedroom_desk").Any); Assert.AreEqual(1, LampSet.Of(l, "toilet").Rooms.Count, "an old name");
        }
        // ---- what a bare room shows
        [Test] public void FrontsLeaveTheDoorsFree()
        {
            foreach (var (n, l) in Malls.All) foreach (var f in l.Fronts.Values) { var pieces = Shell.FrontPieces(l, f); foreach (var q in pieces) { Assert.Greater(q.width, 0); Assert.Greater(q.height, 0); } var right = Quaternion.Euler(0, f.Yaw, 0) * Vector3.right; foreach (var d in l.Doors.Values) { var v = d.Pos - f.Pos; if (Mathf.Abs(v.y) > 1 || Mathf.Abs(Vector3.Dot(v, Quaternion.Euler(0, f.Yaw, 0) * Vector3.forward)) > .4f || Mathf.Abs(Vector3.Dot(v, right)) > f.W / 2) continue; var at = new Vector2(Vector3.Dot(v, right), 1 + v.y); if (d.Kind != "hidden") Assert.IsFalse(pieces.Any(q => q.Contains(at)), n + " " + f.Id + " covers " + d.Id); } }
        }
        [Test] public void TheLargerMallBringsItsLampsSignsAndLoudspeakers()
        {
            foreach (var (n, l) in Malls.Night) { Assert.IsNotEmpty(l.Lights, n); Assert.IsNotEmpty(l.Speakers); Assert.IsNotEmpty(l.Signs); foreach (var d in l.Lights.Values) { if (!d.Baked) Assert.IsNotEmpty(d.At, d.Id); Assert.IsTrue(l.Rooms.ContainsKey(d.Room), d.Id); foreach (var p in d.At) Assert.IsNotNull(l.RoomAt(p), d.Id + " " + p); } foreach (var s in l.Speakers) Assert.IsNotNull(l.RoomAt(s.Pos), s.Id); foreach (var s in l.Signs) if (s.Door != null) Assert.IsTrue(l.Doors.ContainsKey(s.Door), s.Id + " " + s.Door); }
        }
    }
}
