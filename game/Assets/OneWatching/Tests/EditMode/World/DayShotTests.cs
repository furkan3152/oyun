using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using OneWatching.PlayerLogic;
using OneWatching.World;
namespace OneWatching.Tests
{
    /// <summary>Chapter 1 in the real rooms: Danny stands whole at the third of the picture or he is not in it, and no lens is in a wall.</summary>
    public class DayShotTests
    {
        /// <summary>The building round one place, with its furniture. A ball that touches a box at the start does not feel it, as in the engine.</summary>
        sealed class Room : IOperatorEyes
        {
            readonly List<Solid> all; public Room(List<Solid> mall, Vector3 at, float r) { all = mall.Where(s => (s.Center - at).magnitude < r + s.Size.magnitude / 2).ToList(); }
            public float Clear(Vector3 from, Vector3 dir, float distance, float radius) => Mathf.Min(Ball(from, dir, distance, radius), Mathf.Max(0f, Ball(from, dir, distance + radius, 0f) - radius)); // a thin ray as well, as OperatorEyes does it
            float Ball(Vector3 from, Vector3 dir, float distance, float radius)
            {
                float best = distance; foreach (var s in all)
                {
                    var inv = Quaternion.Inverse(s.Rot); Vector3 o = inv * (from - s.Center), d = inv * dir, h = s.Size / 2f + Vector3.one * radius; if (Mathf.Abs(o.x) < h.x && Mathf.Abs(o.y) < h.y && Mathf.Abs(o.z) < h.z) continue; float a = 0f, b = best; bool hit = true;
                    for (int k = 0; k < 3 && hit; k++) { if (Mathf.Abs(d[k]) < 1e-6f) { hit = Mathf.Abs(o[k]) < h[k]; continue; } float t0 = (-h[k] - o[k]) / d[k], t1 = (h[k] - o[k]) / d[k]; if (t0 > t1) (t0, t1) = (t1, t0); a = Mathf.Max(a, t0); b = Mathf.Min(b, t1); hit = a <= b; } if (hit) best = Mathf.Min(best, a);
                }
                return best;
            }
            public string At(Vector3 p) { foreach (var s in all) if (Malls.In(s, p)) return s.Kind + " " + s.Id; return null; }
            public bool Stands(Vector3 feet) { foreach (var s in all) if (!s.Walkable) for (int i = 0; i < 9; i++) if (Malls.In(s, feet + Vector3.up * (i % 3 * .5f + .4f) + Quaternion.Euler(0f, i * 40f, 0f) * Vector3.forward * .28f)) return false; return true; }
        }
        /// <summary>Everywhere chapter 1 puts him or sends him.</summary>
        static readonly string[] places = "spawn_main peeky_statue bellamys_door bellamys_window_l bellamys_window_r bellamys_center bellamys_counter photo_booth main_doors info_desk atrium_center atrium_glass toys_door peeky_selfie corridor_g_sw corridor_g_se corridor_g_nw corridor_g_ne corridor_g_e play_ballpit gallery_s gallery_n cinema_popcorn cinema_box chapel_glass_above arcade_door arcade_center arcade_cabinet arcade_claw volt_door scooter_start home_landing home_14 food_table food_counter food_center coffee_counter".Split(' ');
        static IEnumerable<(string who, Vector3 feet, float yaw, Room room)> Stands()
        {
            foreach (var (name, l) in Malls.All)
            {
                var mall = HideEyeTests.Furnished(l); foreach (var id in places)
                {
                    if (!l.TryGet(id, out var a)) continue; var stand = id.StartsWith("bellamys_window") ? new[] { a.Pos + a.Forward * 2.7f, a.Pos + a.Forward * 1.2f } : new[] { a.Pos, a.Pos + a.Forward * .8f, a.Pos - a.Forward * .8f };
                    for (int i = 0; i < stand.Length; i++) { var room = new Room(mall, stand[i], 6f); if (room.Stands(stand[i])) yield return ($"{name} {id} {i}", stand[i], a.Yaw, room); }
                }
            }
        }

        [Test] public void NobodyFilmsHalfOfHim([Values(16f / 9f, 21f / 9f, 16f / 10f)] float aspect)
        {
            var bad = new List<string>(); int shots = 0, gone = 0, third = 0; foreach (var (who, feet, face, room) in Stands())
            {
                var op = new OperatorBrain(); for (int n = 0; n < 12; n++) foreach (float pitch in new[] { -14f, 6f })
                {
                    float yaw = face + n * 30f, half = GazeMath.VerticalFov(75f) / 2f; op.Cut(feet, yaw, pitch); for (int i = 0; i < 44; i++)
                    {
                        op.Tick(feet, Vector3.zero, yaw, pitch, half, 1f, room, .06f, aspect); if (i < 4) continue; var x = OperatorBrain.Across(op.Position, op.Rotation, feet + Vector3.up * 1.5f, half, aspect); string at = room.At(op.Position);
                        if (at != null) { bad.Add($"{who} yaw {yaw}: the lens is in {at}"); break; } if (op.Shown && (Mathf.Abs(x.y) > 1f || Mathf.Abs(x.x) > .42f)) { bad.Add($"{who} yaw {yaw}, frame {i}: at {x.x:0.00}, his side at {x.y:0.00}, {op.Reach:0.0} m away"); break; }
                        if (i == 43) { shots++; if (!op.Shown) gone++; else if (Mathf.Abs(x.x) > .2f) third++; }
                    }
                }
            }
            System.Console.WriteLine($"{aspect:0.00}: {shots} day shots, {gone} without him, {third} at the third"); CollectionAssert.IsEmpty(bad); Assert.Greater(shots, 800); Assert.Less(gone, shots / 4);
        }
        static readonly string[] ways = "d_bellamys d_toys d_volt d_bell_toys d_toys_volt d_coffee d_main d_restrooms d_stairs_g d_stairs_f d_cinema d_playhouse d_arcade d_food d_home_arch d_chapel".Split(' ');
        /// <summary>Through every open door of chapter 1 and along both walls beside it, walking and running, with the camera behind him, beside him and before him, and with a hand that swings it round on the way.</summary>
        [Test] public void InDoorsAndAlongWallsHeIsWholeAndDoesNotFlicker([Values(16f / 9f, 21f / 9f)] float aspect)
        {
            var bad = new List<string>(); int walks = 0, frames = 0, gone = 0, swaps = 0, most = 0; foreach (var (name, l) in Malls.All)
            {
                var mall = HideEyeTests.Furnished(l); foreach (var id in ways)
                {
                    if (!l.Doors.TryGetValue(id, out var d)) continue; Vector3 n = d.AlongX ? Vector3.forward : Vector3.right, side = d.AlongX ? Vector3.right : Vector3.forward; var room = new Room(mall, d.Pos, 7f); float off = d.W / 2f + .45f;
                    foreach (var (from, to) in new[] { (d.Pos - n * 2.6f, d.Pos + n * 2.6f), (d.Pos + n * 2.6f, d.Pos - n * 2.6f), (d.Pos + n * .5f - side * 2.4f, d.Pos + n * .5f + side * 2.4f), (d.Pos - n * .5f + side * 2.4f, d.Pos - n * .5f - side * 2.4f), (d.Pos + n * .45f + side * off, d.Pos + n * .45f + side * off) })
                    foreach (float speed in new[] { 1.7f, 4.6f }) for (int turn = 0; turn < 4; turn++) foreach (float swing in new[] { 0f, 90f })
                    {
                        var way = to - from; float len = way.magnitude; if (len < .1f && speed > 2f) continue; var dir = len < .1f ? n : way / len; float yaw0 = Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg + turn * 90f, half = GazeMath.VerticalFov(75f) / 2f; bool free = true; for (float t = 0f; t <= len && free; t += .3f) free = room.Stands(from + dir * t); if (!free) continue;
                        var op = new OperatorBrain(); op.Cut(from, yaw0, 0f); const float dt = .05f; float at = 0f; for (int i = 0; i < 16; i++) op.Tick(from, Vector3.zero, yaw0, 0f, half, 1f, room, dt, aspect); bool shown = op.Shown; int changes = 0; walks++; string who = $"{name} {d.Id} {from}->{to} {speed} m/s, turned {turn * 90}, swing {swing}";
                        for (int i = 0; i < 80; i++)
                        {
                            float go = at < len ? speed : 0f; at = Mathf.Min(len, at + go * dt); var feet = from + dir * at; op.Tick(feet, dir * go, yaw0 + swing * Mathf.Clamp01((i - 8) / 18f), 0f, half, 1f, room, dt, aspect); frames++; if (!op.Shown) gone++; if (op.Shown != shown) { shown = op.Shown; changes++; swaps++; }
                            var x = OperatorBrain.Across(op.Position, op.Rotation, feet + Vector3.up * 1.5f, half, aspect); if (room.At(op.Position) is { } wall) { bad.Add($"{who}: the lens is in {wall} at frame {i}"); break; } if (op.Shown && Mathf.Abs(x.y) > 1.001f) { bad.Add($"{who}: his side at {x.y:0.00}, frame {i}"); break; }
                        }
                        most = Mathf.Max(most, changes); if (changes > 4) bad.Add($"{who}: he comes and goes {changes} times");
                    }
                }
            }
            System.Console.WriteLine($"{aspect:0.00}: {walks} walks, {gone * 100f / Mathf.Max(1, frames):0.0}% of {frames} frames without him, {swaps} changes, at most {most} in one walk"); CollectionAssert.IsEmpty(bad.Take(25), bad.Count + " faults"); Assert.Greater(walks, 500);
        }
        [Test] public void AShotOfTheStoryStandsInNoWallAndHasAllOfHim()
        {
            var bad = new List<string>(); int moved = 0, all = 0; foreach (var (who, feet, face, room) in Stands()) foreach (float far in new[] { 2.6f, 3.1f, 3.4f }) for (int n = 0; n < 8; n++)
            {
                float yaw = face + n * 45f; var (eye, look) = HeldShot.Place(feet, yaw, far, (from, dir, m) => room.Clear(from, dir, m, HeldShot.Radius)); all++; if ((eye - HeldShot.Wish(feet, yaw, far)).magnitude > .05f) moved++; if (room.At(eye) is { } wall) bad.Add($"{who} yaw {yaw}: in {wall}");
                var x = OperatorBrain.Across(eye, Ease.Rot(Ease.YawPitch(look - eye).y, Ease.YawPitch(look - eye).x, 0f), feet + Vector3.up * 1.5f, GazeMath.VerticalFov(75f) / 2f, 16f / 9f); if (Mathf.Abs(x.y) > 1f) bad.Add($"{who} yaw {yaw}: his side at {x.y:0.00} from {(eye - feet).magnitude:0.0} m");
            }
            System.Console.WriteLine($"{all} held shots, {moved} moved by a wall"); CollectionAssert.IsEmpty(bad);
        }
    }
}
