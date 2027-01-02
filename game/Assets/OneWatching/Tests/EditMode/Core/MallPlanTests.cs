using System;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
namespace OneWatching.Tests
{
    public class MallPlanTests
    {
        // ---- a mall of three rooms with a night
        internal static readonly string Mall = @"{ ""version"": 2, ""wall_thickness"": 0.2, ""storeys"": { ""B"": { ""y"": -5, ""h"": 4.2 }, ""G"": { ""y"": 0, ""h"": 4.4 }, ""F"": { ""y"": 5, ""h"": 4.4 }, ""C"": { ""y"": 10, ""h"": 2.4 }, ""R"": { ""y"": 13, ""h"": 2.4 } },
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

        [Test] public void AMaskHasTwoWords()
        {
            for (int i = 0; i < RoomMask.Size; i++) { var m = RoomMask.Bit(i); Assert.AreEqual(1, m.Count, i.ToString()); Assert.IsTrue(m.Has(i)); Assert.IsFalse((~m).Has(i)); Assert.AreEqual(RoomMask.Size - 1, (~m).Count); Assert.AreEqual(i, RoomMask.First(i).Count); Assert.IsFalse(RoomMask.First(i).Has(i)); }
            Assert.IsFalse(RoomMask.Bit(-1).Any); Assert.IsFalse(RoomMask.Bit(128).Any); Assert.IsFalse(RoomMask.All.Has(128)); Assert.AreEqual(RoomMask.All, RoomMask.First(128)); var a = RoomMask.Bit(3) | RoomMask.Bit(100); Assert.IsTrue(a.Overlaps(RoomMask.Bit(100))); Assert.IsTrue((a ^ RoomMask.Bit(3)) == RoomMask.Bit(100)); Assert.IsFalse((a & RoomMask.Bit(99)).Any);
        }
        [Test] public void TodaysMallReadsAsBefore()
        {
            var l = Layout.Load(); Assert.AreEqual(5f, l.FloorY("F")); Assert.AreEqual(-5f, l.FloorY("B")); Assert.AreEqual("G", l.Above("B").Id); foreach (var h in l.Hide.Values) Assert.IsNotNull(h.Family, h.Id);
            if (l.Version > 1) return; var p = new NightPlan(l); Assert.IsFalse(p.Known); Assert.IsNull(p.Gap("d_main", "c2.01")); Assert.AreEqual("box", l.Hide["hide_castle"].Family); Assert.AreEqual("restrooms", l.Real("restrooms")); CollectionAssert.AreEqual(new[] { "chapel" }, l.Group("chapel"));
        }
        [Test] public void TheLargerMallIsReadWhole()
        {
            var l = Layout.Parse(Mall); Assert.AreEqual(10f, l.Holes[0].Center.y); Assert.AreEqual("C", l.Above("F").Id); Assert.IsNull(l.Above("R")); Assert.AreEqual("wc", l.Real("toilet")); Assert.AreEqual(2, l.Group("public").Count);
            Assert.AreEqual("cover", l.Cover["hide_desk"].Family); Assert.IsTrue(l.Has("hide_desk")); var c = l.Hide["hide_crate"]; Assert.AreEqual("box", c.Family); Assert.IsFalse(c.Good); Assert.AreEqual(.8f, c.Eye); Assert.AreEqual(new Vector3(3, 0, -3), l.Items["can"].Pos);
            Assert.AreEqual("home_1", l.AreaAt(new Vector3(2, 1, -2)).Id); Assert.IsNull(l.AreaAt(new Vector3(2, 11, -2))); Assert.IsTrue(l.Switches["sensor"].PerBayGroup); Assert.AreEqual(-180f, l.Switches["btn"].At[0].Yaw); Assert.AreEqual(new Vector3(0, 1, 0), l.Cameras["cam_1"].Look); Assert.AreEqual(10f, l.Links[0].B.y); Assert.AreEqual(2, l.Lifts["lift"].Stops[0].Doors.Length); Assert.AreEqual("desk", l.Camps["sofa"].Id);
        }
        [Test] public void DoorsStandAsTheBeatFindsThem()
        {
            var p = new NightPlan(Layout.Parse(Mall)); Assert.AreEqual(0, p.Index("c1.05_fuel_up")); Assert.AreEqual(0, p.Index("c1.03")); Assert.AreEqual(-1, p.Index("c1.07")); Assert.AreEqual(7, p.Index("end.6_morning"));
            Assert.IsNull(p.Gap("d_shop", "c1.04"), "by day the shop is open"); Assert.AreEqual(0f, p.Gap("d_exit", "c1.04")); Assert.IsFalse(p.IsNight("c1.04")); Assert.IsTrue(p.IsNight("c1.09_mall_is_yours"));
            Assert.AreEqual(1.1f, p.Gap("d_shop", "c2.05")); Assert.AreEqual(.05f, p.Gap("d_exit", "c2.05"), "chained, but it gives a finger"); Assert.AreEqual(0f, p.Gap("d_main", "c2.05"));
            Assert.AreEqual(0f, p.Gap("d_arcade", "c2.07_arcade_noise"), "the beat opens it, it does not begin open"); Assert.IsNull(p.Gap("d_arcade", "c2.07", after: true)); Assert.IsNull(p.Gap("d_arcade", "c3.21")); Assert.IsNull(p.Gap("d_main", "ending")); Assert.AreEqual(NightPlan.Hand, p.Gap("d_arcade", "c5.21")); Assert.IsTrue(p.Lowered("d_arcade", "c5.21")); Assert.IsFalse(p.Lowered("d_arcade", "c3.21"));
            Assert.IsTrue(p.Folded("ladder_exit", "c4.25")); Assert.IsFalse(p.Folded("ladder_exit", "c4.25", after: true)); Assert.IsFalse(p.Folded("ladder_exit", "end.4"));
        }
    }
}
