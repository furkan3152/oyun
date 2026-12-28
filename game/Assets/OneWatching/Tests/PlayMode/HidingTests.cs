#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
namespace OneWatching.Tests
{
    /// <summary>A place to hide is worth nothing when nobody gets into it. The story puts him there by name and asks no wall; a player stands before it, looks at it and presses.</summary>
    public class HidingTests
    {
        [UnityTest, Timeout(1800000)]
        public IEnumerator WhoeverStandsBeforeItGetsIn()
        {
            yield return AutoplayTests.Begin(new[] { "-checkpoint", "c2.21" }); yield return RestartTests.Until("the night begins", () => G.Story is { CurrentBeat: not null } && !G.Game.InMenu && !G.Game.Busy && !G.Player.Locked, 240f);
            Bootstrap.Root.GetComponentInChildren<AutoplayBot>().enabled = false; GameInput.VirtualMove(Vector2.zero); G.Player.BotMove(Vector3.zero, false); var bad = new List<string>(); const int hard = 1 << 8 | 1 << 12 | 1 << 14;
            foreach (var a in G.Layout.Hide.Values.ToList())
            {
                foreach (var d in G.Layout.Doors.Values) if (G.World.Door(d.Id) is { } leaf && (leaf.Position - a.Pos).sqrMagnitude < 9f) { leaf.Unlock(); leaf.Open(.05f); } // a cubicle has a door, and he can open that
                G.Player.Teleport(a.Pos + Vector3.up * .05f, a.Yaw); yield return new WaitForSeconds(.4f); int stands = 0, sees = 0; string before = null; Vector3 look = default; foreach (var i in Interactables.All) if (i.Id == a.Id) look = i.Focus;
                foreach (float r in new[] { .8f, 1.1f, 1.4f, 1.7f }) for (int k = 0; k < 8 && sees == 0; k++)
                {
                    var at = a.Pos + Quaternion.Euler(0f, a.Yaw + k * 45f, 0f) * Vector3.forward * r; if (Physics.CheckCapsule(at + Vector3.up * .45f, at + Vector3.up * 1.45f, .27f, hard, QueryTriggerInteraction.Ignore)) continue;
                    if (!Physics.Raycast(at + Vector3.up * .6f, Vector3.down, out var floor, 1.2f, hard, QueryTriggerInteraction.Ignore) || Mathf.Abs(floor.point.y - a.Pos.y) > .45f) continue; stands++;
                    G.Player.Teleport(floor.point + Vector3.up * .02f, Quaternion.LookRotation(Vector3.ProjectOnPlane(look - at, Vector3.up)).eulerAngles.y); G.Player.LookAt(look, .01f); for (int f = 0; f < 5; f++) yield return null; before = G.Player.InFocus?.Id; if (before == a.Id) sees++;
                }
                if (sees == 0) { bad.Add($"{a.Id} ({a.Kind}, {a.Room}): {stands} places to stand before it, and from none of them it can be used; the last one offers {before ?? "nothing"}"); continue; }
                G.Player.InFocus.OnInteract(); yield return new WaitForSeconds(1.2f); if (G.Player.HidingIn != a.Id) { bad.Add($"{a.Id}: used, and he is not in it"); continue; } G.Player.LeaveHiding(); yield return new WaitForSeconds(1f); if (G.Player.HidingIn != null) bad.Add($"{a.Id}: he does not come out");
            }
            foreach (var b in bad) Debug.Log("NO WAY IN " + b); CollectionAssert.IsEmpty(bad); AutoplayTests.Tear();
        }
    }
}
#endif
