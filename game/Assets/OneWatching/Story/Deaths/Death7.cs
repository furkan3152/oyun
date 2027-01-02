using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;
namespace OneWatching
{
    /// <summary>7, the cinema: the front row. Everybody turns round to him once. Then he is helped to look where one looks in a cinema, and what is on is the last thing he saw. He may shut his eyes. Somebody opens them.</summary>
    public sealed class Death7 : DeathScene
    {
        public override string Id => "7"; public override float Seconds => 10f; const string House = "cinema", Screen = "cinema_screen"; const float Sits = 1.17f;
        public override async Awaitable Play(StoryContext c, DeathShot d)
        {
            if (!DeathStage.Ready) return; var s = new DeathStage(c, d, true, Sits); if (s.He == null) return; var he = s.He; s.NoArms(); Vector3 screen = s.Eye + s.Front * 9f + Vector3.up * 1.1f; if (G.Layout != null && G.Layout.TryGet(Screen, out var wall)) { screen = wall.Pos + Vector3.up * 2.3f; s.Front = DeathStage.Flat(screen - s.Floor); }
            s.Eye = s.P(0f, Sits, 0f); s.On = screen; s.Jump(); s.Stand(s.P(.04f, 0f, -1.42f), DeathStage.Yaw(s.Front), "crouch"); Full(s); G.Enemies.SeatedWatch(House, s.Cam); c.OnLeave(() => { if (G.Enemies != null) G.Enemies.DarkFrame = false; });
            // the frame he died in, kept before it is written over
            var last = G.Player.DeathFrame; Texture2D still = null; if (last && SystemInfo.graphicsDeviceType != UnityEngine.Rendering.GraphicsDeviceType.Null) { still = new Texture2D(last.width, last.height, last.format, false) { name = "last frame" }; Graphics.CopyTexture(last, still); } c.OnLeave(() => { G.World?.SetScreen(Screen, null); if (still) Object.Destroy(still); });
            var lids = new Lids(s.Cam); c.OnLeave(lids.Dispose); s.Hands.After = lids.Draw; Trickle a = null, b2 = null; if (!Blood.Reduced) { a = s.Bleed("runs", s.Cam, new Vector3(-.0250f, -.004f, .0512f), Quaternion.Euler(0f, 180f, 4f), 0f, .085f); b2 = s.Bleed("runs", s.Cam, new Vector3(.0262f, -.0055f, .0512f), Quaternion.Euler(0f, 180f, -5f), 0f, .092f); }
            bool brief = d.Brief; float from = brief ? 5.0f : 0f;
            void Each(float t0)
            {
                float t = t0 + from, take = DeathStage.S(2.75f, 3.2f, t), turn = DeathStage.S(3.15f, 3.7f, t), shut = DeathStage.S(4.25f, 4.5f, t), fingers = DeathStage.S(4.95f, 5.35f, t), open = DeathStage.S(5.45f, 6.15f, t), stare = DeathStage.S(6.2f, 9.2f, t);
                // to one side, to the other: they all have the same face
                float look = -46f * DeathStage.S(1.15f, 1.7f, t) + 88f * DeathStage.S(2.0f, 2.7f, t); look = Mathf.Lerp(look, 0f, turn); Vector3 to = screen - s.Eye, side = Quaternion.AngleAxis(look, Vector3.up) * DeathStage.Flat(to); s.Eye = s.P(0f, Sits + .012f * take, -.03f * take); s.On = Mathf.Abs(look) > .01f ? s.Eye + side + Vector3.up * Mathf.Lerp(.02f, to.y / DeathStage.Flat(to, true).magnitude, 1f - Mathf.Abs(look) / 60f) : screen; s.Roll = 7f * take * (1f - turn) - 1.5f * open; s.Lag = t is > 3.1f and < 3.8f ? .09f : .2f; s.Fov = Mathf.Lerp(47f, 37f, stare);
                // two hands from the row behind, warm, on both cheeks; later one finger for each lid
                float twitch = Mathf.Sin(t * 37f) * .0016f * open; for (int k = 0; k < 2; k++) { float x = k == 0 ? 1f : -1f; var hand = k == 0 ? s.R : s.L; Vector3 cheek = s.P(x * .125f, Sits - .055f, -.105f), wait = s.P(x * .34f, Sits - .02f, -.42f), lid = s.E(x * .030f, Mathf.Lerp(.004f, .0235f, open) + twitch, .070f) - hand.Reach, on = Vector3.Lerp(Vector3.Lerp(wait, cheek, take), lid, fingers); hand.At(on, Vector3.Slerp(s.V(-x * .38f, .10f, 1f), s.W(-x * .55f, -.28f, .75f), fingers), Vector3.Slerp(s.V(x, .15f, .25f), s.W(x * .5f, .85f, .2f), fingers), Mathf.Lerp(.16f, .30f, fingers)); hand.Folded = .75f * fingers; hand.Lag = .06f; hand.Tremor = .04f; hand.Pole = s.V(x, -.2f, -.2f); }
                float eye = 1f - shut; // held open, they are never as wide as when he did it himself
                float fight = open > .9f ? .06f * Mathf.Max(0f, Mathf.Sin(t * 9f)) * Mathf.Max(0f, Mathf.Sin(t * 1.7f)) : 0f; lids.Upper = Mathf.Clamp01(eye + .40f * open - fight); lids.Lower = Mathf.Clamp01(eye + .30f * open - fight * .5f); if (a != null) { a.Down = DeathStage.S(6.5f, 8.8f, t); b2.Down = DeathStage.S(6.9f, 9f, t); }
            }
            void Dark() { c.Sfx("projector_stop", s.Eye - s.Front * 6f, .9f); G.World?.SetScreen(Screen, Texture2D.blackTexture); G.Enemies.DarkFrame = true; } void Film() { if (still) G.World?.SetScreen(Screen, still); c.Sfx("projector_start", s.Eye - s.Front * 6f, .8f); }
            if (brief) { Dark(); Film(); await s.Short(Each, (.35f, () => Heard.Play("kill_lids", s.Eye)), (.6f, () => c.Sfx("danny_gasp", s.Eye))); return; }
            await s.Open(.4f, .4f); c.Beside(async b => { await b.Wait(1.55f); s.Photo(); });
            await s.Run(Blood.Reduced ? 7.4f : 9.4f, Each, (.1f, () => c.Sfx("danny_breath", s.Eye, .8f)), (.75f, Dark), (2.7f, () => c.Sfx("peeky_fur", s.P(0f, 1.2f, -.4f))), (3.1f, () => { Heard.Play("kill_grip", s.Eye); c.Sfx("danny_gasp", s.Eye); G.Player.Shake(.12f, .3f); }), (3.75f, Film), (4.3f, () => c.Sfx("danny_breath_hold", s.Eye)), (4.6f, () => c.Mute(.6f, .4f)), (4.8f, () => c.Sfx("peeky_breath", s.P(0f, 1.3f, -.25f))),
                (5.45f, () => Heard.Play("kill_lids", s.Eye)), (5.85f, () => Heard.Play("kill_lids", s.Eye, .8f, 1.15f)), (6.1f, () => c.Sfx("danny_gasp", s.Eye, 1f, 1.05f)), (6.7f, () => c.Sfx("peeky_hum", s.P(0f, 1.3f, -.25f), .7f)), (7.0f, () => { c.Mute(0f, .5f); c.Sfx("applause_small", s.P(0f, 1f, 4f), .8f); }), (8.6f, () => c.Sfx("danny_shiver", s.Eye)));
            s.Photo(); await c.Frame();
        }
        /// <summary>Every seat of the house but his own and the one behind it.</summary>
        static void Full(DeathStage s)
        {
            if (G.Layout == null) return; var list = new List<Layout.Anchor>(64); Vector3 behind = s.P(0f, 0f, -1.35f); foreach (var p in G.Layout.Props)
            {
                if (p.Type != "cinema_seats" || G.Layout.RoomAt(p.Pos + Vector3.up * .5f) != House) continue; int n = Mathf.Max(1, Mathf.RoundToInt(p.Size.x / .6f)); var q = Quaternion.Euler(0f, p.Yaw, 0f); for (int i = 0; i < n; i++) { var at = p.Pos + q * new Vector3((i - (n - 1) * .5f) * .6f, 0f, .08f); if (DeathStage.Flat(at - s.Floor, true).magnitude < .5f || DeathStage.Flat(at - behind, true).magnitude < .62f) continue; list.Add(new Layout.Anchor { Id = "seat_" + list.Count, Room = House, Pos = at, Yaw = p.Yaw }); }
            }
            G.Enemies.SeatFigures(House, null); if (list.Count > 0) G.Enemies.SeatFigures(House, list);
        }
    }
}
