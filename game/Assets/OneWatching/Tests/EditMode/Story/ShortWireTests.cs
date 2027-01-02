using System.Linq;
using NUnit.Framework;
using UnityEngine;
namespace OneWatching.Tests
{
    /// <summary>The hand's width of wire that panel A lacks (Ch2.ShortWire): three places have one, each can be reached, and each asks another price.</summary>
    public class ShortWireTests
    {
        const float Reach = 1.9f;
        static bool Inside(Layout.PropDef p, Vector3 at, float body) { var d = Quaternion.Euler(0f, -p.Yaw, 0f) * (at - p.Pos); return Mathf.Abs(d.x) < p.Size.x * .5f + body && Mathf.Abs(d.z) < p.Size.z * .5f + body; }
        static bool Stands(Layout l, Vector3 at, string room) => l.RoomAt(at) == room && !l.Props.Any(p => p.Solid && Mathf.Abs(p.Pos.y - at.y) < 1.5f && Inside(p, at, .3f));
        /** somewhere within an arm of it there is room for a man */
        static bool CanBeTaken(Layout l, Vector3 thing, float floor, params string[] rooms) => Enumerable.Range(0, 24).Any(i => { foreach (float r in new[] { .7f, 1f, 1.3f }) { var at = thing + Quaternion.Euler(0f, i * 15f, 0f) * Vector3.forward * r; at.y = floor; if (rooms.Any(q => Stands(l, at, q))) return true; } return false; });
        static float Flat(Vector3 a, Vector3 b) { a.y = b.y = 0f; return Vector3.Distance(a, b); }

        [Test] public void ThreePlacesHaveAPieceOfWire()
        {
            foreach (var (name, l) in Malls.Night)
            {
                var box = l.Anchors[NightPanels.A]; var rail = l.Props.FirstOrDefault(p => p.Id == "fitting_rack_rail_1"); var till = l.Props.FirstOrDefault(p => p.Id == "register_bellamys"); var shy = l.Anchors["fitting_2"]; Assert.IsNotNull(rail, name); Assert.IsNotNull(till, name);
                Assert.IsTrue(CanBeTaken(l, rail.Pos, box.Pos.y, "fitting", "bellamys"), name + ": the hanger"); Assert.IsTrue(CanBeTaken(l, till.Pos, box.Pos.y, "bellamys"), name + ": the cord of the till"); Assert.IsTrue(CanBeTaken(l, shy.Pos, box.Pos.y, "fitting"), name + ": the wrist");
            }
        }
        [Test] public void TheSafeWireIsTheFarOne()
        {
            foreach (var (name, l) in Malls.Night)
            {
                var box = l.Anchors[NightPanels.A].Pos; float hanger = Flat(box, l.Props.First(p => p.Id == "fitting_rack_rail_1").Pos), till = Flat(box, l.Props.First(p => p.Id == "register_bellamys").Pos), wrist = Flat(box, l.Anchors["fitting_2"].Pos);
                Assert.Less(hanger, 6f, name); Assert.Less(wrist, 6f, name); Assert.Greater(till, 12f, name + ": clean copper costs the way through the whole shop, twice"); Assert.Greater(hanger, Reach, name + ": not by mistake while he is at the box"); Assert.Greater(wrist, Reach, name);
            }
        }
        [Test] public void EveryWordOfItExists()
        {
            var db = LineDb.Load(); foreach (var id in new[] { "c2_05_ui_02", "c2_05_ui_02_hint", "c2_05_ui_short", "c2_05_ui_hanger", "c2_05_ui_till", "c2_05_ui_wrist", "c2_05_ui_got_steel", "c2_05_ui_got_cord", "c2_05_ui_got_wrist", "c2_05_cap_02", "c2_05_ngp_note", "c2_05_note_01", "c2_05_chat_02", "c2_05_chat_03", "c2_05_danny_08", "c2_05_danny_09", "c2_05_danny_10", "c2_05_danny_11", "c2_10_ui_02", "c2_10_danny_06" }) Assert.IsFalse(string.IsNullOrEmpty(db.Get(id).Text), id);
        }
    }
}
