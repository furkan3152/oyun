using System.Linq;
using NUnit.Framework;
using UnityEngine;
namespace OneWatching.Tests
{
    /// <summary>The three places of chapter 2 in which somebody is in the way (Ch2.InTheWay): each can be passed, and each has a way round.</summary>
    public class InTheWayTests
    {
        static bool Free(Layout l, Vector3 at, float body) => !l.Props.Any(p => p.Solid && Mathf.Abs(p.Pos.y - at.y) < 1.5f && p.Type != "traffic_cone" && Inside(p, at, body));
        static bool Inside(Layout.PropDef p, Vector3 at, float body) { var d = Quaternion.Euler(0f, -p.Yaw, 0f) * (at - p.Pos); return Mathf.Abs(d.x) < p.Size.x * .5f + body && Mathf.Abs(d.z) < p.Size.z * .5f + body; }

        [Test] public void TheConeLiesFarEnoughFromTheSteps()
        {
            foreach (var (name, l) in Malls.Night)
            {
                var foot = l.Anchors["esc_bottom"]; Vector3 cone = foot.Pos + foot.Rot * new Vector3(3.9f, 0f, 7f), stands = foot.Pos + foot.Rot * new Vector3(0f, 0f, -.7f);
                Assert.AreEqual("concourse_g", l.RoomAt(cone), name); Assert.Greater(Vector3.Distance(cone, stands), 5f, name + ": while he bends over it the foot is free"); Assert.IsTrue(Free(l, cone, .36f), name + ": he can stand there"); Assert.IsTrue(Free(l, stands, .36f), name + ": he can stand at the foot");
            }
        }
        [Test] public void TwoInTheDoorAndASecondDoor()
        {
            foreach (var (name, l) in Malls.Night)
            {
                var a = l.Doors["d_cinema_hall"]; var b = l.Doors["d_cinema_hall2"]; const float side = .44f, body = .22f, player = .56f; Assert.Less(a.W * .5f - side - body, player, name + ": not past them along the frame"); Assert.Less(2f * (side - body), player, name + ": not between them");
                Assert.IsTrue(a.AlongX && b.AlongX && Mathf.Abs(a.Pos.z - b.Pos.z) < .1f && Mathf.Abs(a.Pos.x - b.Pos.x) > 6f, name + ": the way round is another door of the same hall"); float s = Mathf.Sign(l.Anchors["cinema_box"].Pos.z - a.Pos.z);
                foreach (var at in new[] { new Vector3(a.Pos.x - side, a.Pos.y, a.Pos.z + s * .7f), new Vector3(a.Pos.x + side, a.Pos.y, a.Pos.z + s * .7f), new Vector3(a.Pos.x - 1.4f, a.Pos.y, a.Pos.z + s * .5f), new Vector3(a.Pos.x - 3.4f, a.Pos.y, a.Pos.z + s * 3f) }) { Assert.AreEqual("cinema_foyer", l.RoomAt(at), $"{name} {at}"); Assert.IsTrue(Free(l, at, body), $"{name} {at}: something stands there"); }
                Assert.AreEqual("cinema", l.RoomAt(new Vector3(a.Pos.x, a.Pos.y, a.Pos.z - s * 1.6f)), name);
            }
        }
        [Test] public void AnEmptyPlaceBesideTheWindowHeWorksOn()
        {
            foreach (var (name, l) in Malls.Night)
            {
                var at = l.Get("pose_cinema"); Assert.AreEqual("cinema_foyer", l.RoomAt(at.Pos), name); Assert.IsTrue(l.Hide.Values.Any(h => h.Pos.y > 3f && Vector3.Distance(h.Pos, at.Pos) < 12f), name + ": or a place to hide"); var door = l.Doors["d_stairs_f"]; Assert.Greater(Vector3.Distance(door.Pos, at.Pos), 18f, name + ": he is heard on the stairs long before he is here");
            }
        }
    }
}
