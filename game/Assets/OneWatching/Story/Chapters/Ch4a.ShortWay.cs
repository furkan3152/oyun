using System.Collections.Generic;
using UnityEngine;
namespace OneWatching
{
    // On the monitor the gallery was empty. Now everybody is going up.
    public sealed partial class Ch4a
    {
        const string Full = "upward_";
        /// <summary>The three short ways down from the gallery, and who stands in them: on both stopped escalators one behind the other, three abreast on the top steps of the west stairs, two before the lift, as people stand who have pressed the button. Nobody gets between two of them. All of them face him; the two at the lift face its doors.</summary>
        public static List<(Vector3 at, Vector3 faces)> ShortWays(Layout l)
        {
            var all = new List<(Vector3, Vector3)>(); if (l == null) return all;
            foreach (var (id, steps) in new[] { ("esc_up", new[] { .93f, .7f, .42f }), ("esc_down", new[] { .9f, .76f, .54f, .22f }) })
                if (l.Ramps.TryGetValue(id, out var r)) { bool up = r.YMin < r.YMax; foreach (float k in steps) { float x = Mathf.Lerp(r.XZ.xMin, r.XZ.xMax, up ? k : 1f - k), x2 = Mathf.Lerp(r.XZ.xMin, r.XZ.xMax, up ? 1f : 0f), y = Mathf.Lerp(r.YMin, r.YMax, up ? k : 1f - k); all.Add((new Vector3(x, y, r.XZ.center.y), new Vector3(x2 * 2f - x, y, r.XZ.center.y))); } }
            if (l.Ramps.TryGetValue("stair_gf", out var s)) { bool up = s.YMin < s.YMax; float z = up ? s.XZ.yMax - .5f : s.XZ.yMin + .5f, y = Mathf.Lerp(s.YMin, s.YMax, Mathf.InverseLerp(s.XZ.yMin, s.XZ.yMax, z)); for (int i = 0; i < 3; i++) { float x = Mathf.Lerp(s.XZ.xMin, s.XZ.xMax, (i + .5f) / 3f); all.Add((new Vector3(x, y, z), new Vector3(x, y, z + (up ? 3f : -3f)))); } }
            if (l.Doors.TryGetValue("d_lift_f", out var d)) foreach (float side in new[] { -.4f, .4f }) { var at = d.Pos + new Vector3(-.38f, 0f, side); all.Add((at, at + Vector3.right)); }
            return all;
        }
        static readonly string[] upwardPose = { "stand", "arms_crossed", "stand", "phone_look", "hand_on_hip", "stand", "look_over_shoulder" };
        /// <summary>Called in Setup of both scenes that lead through the cinema and the bedrooms: otherwise the way home is ten seconds of escalator.</summary>
        static void ShortWayIsFull(StoryContext c)
        {
            if (c.Speedrun || G.Enemies == null) return; var all = ShortWays(G.Layout); for (int i = 0; i < all.Count; i++) { var (at, faces) = all[i]; if (G.Enemies.Mannequin(Full + i) != null || !c.Loading && (!Unseen(at) || Flat(at, c.Me) < 1f && Mathf.Abs(at.y - c.Me.y) < 2f)) continue; Figure(Full + i, at, YawTo(at, faces), upwardPose[i % upwardPose.Length]); }
        }
        /// <summary>Whoever goes up to them understands at once, and hears what he has seen on the monitor. While he turns away they have all turned their heads to him.</summary>
        static async Awaitable AtTheShortWay(StoryContext c)
        {
            bool told = false; var all = ShortWays(G.Layout); while (true)
            {
                await c.Wait(.25f); ShortWayIsFull(c); for (int i = 0; i < all.Count; i++) { if (Flat(all[i].at, c.Me) > 4.5f || Mathf.Abs(all[i].at.y - c.Me.y) > 2.5f || G.Enemies?.Mannequin(Full + i) is not { } m || !m.Transform) continue; if (Unseen(all[i].at)) { m.TurnHeadTo(G.Player?.EyePos ?? c.Me); continue; } if (told || Flat(all[i].at, c.Me) > 3.2f) continue; told = true; c.Beside(async b => { await b.Wait(1.2f); G.UI?.Toast(StoryContext.T("c4_06_ui_02_hint"), 6f); }); }
            }
        }
        /// <summary>He is down. The chase of the last chapter needs these steps.</summary>
        public static void ShortWayIsFree() { if (G.Enemies == null) return; for (int i = 0; i < 16; i++) if (G.Enemies.Mannequin(Full + i) != null) G.Enemies.Despawn(Full + i); }
    }
}
