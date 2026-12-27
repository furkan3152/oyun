using System;
using System.Collections.Generic;
using UnityEngine;
namespace OneWatching
{
    // The best five minutes of Danny's year, and the first wrong answer.
    public sealed partial class Ch1
    {
        static void Night(StoryContext c, string at, int viewers)
        {
            c.Stage(new Stage { At = at, View = ViewMode.Third, Light = LightPreset.ClosedNight, Music = MusicState.NightFun, Crowd = "none", Doors = DoorPlan.Night, Rec = true, Flashlight = false, Viewers = viewers }); c.Allow(); Mascot(false); if (c.NG) SecondSteps(c); if (G.Enemies?.Peeky != null) G.Enemies.Peeky.AsCameraHolder = c.NG;
            TurnStatue(true);
        }
        /// <summary>The statue faces the other way. Nobody mentions it, except one person in chat who thinks it is funny.</summary>
        static void TurnStatue(bool away) { var s = G.World?.Prop("peeky_statue"); if (s) s.transform.rotation = Quaternion.Euler(0, StoryContext.At("peeky_statue").Yaw + (away ? 180f : 0f), 0); }

        // ---- c1.09 : do whatever you want
        static async Awaitable Yours(StoryContext c)
        {
            int used = 0; float busy = 0f; c.Objective("c1_09_ui_01", null, "c1_09_ui_01_hint"); if (!c.Loading) await c.Wait(0.8f); c.ChatAt((1f, "c1_09_chat_01"), (7f, "c1_09_chat_02"), (10f, "c1_09_chat_03"), (24f, "c1_09_chat_06"), (52f, "c1_09_chat_18")); c.Viewers(9, 14f); await c.Say("c1_09_danny_01");
            void Did() { used++; busy = c.Now + 5f; if (used == 1) c.Viewers(43, 16f); else if (used == 2) c.Viewers(188, 20f); else if (used == 3) c.Viewers(306, 14f); c.S.Progress(); }
            Vector3 pop = StoryContext.Up("cinema_popcorn", 1.1f) - StoryContext.At("cinema_popcorn").Forward * -0.5f, pit = StoryContext.Up("play_ballpit", 0.8f), desk = StoryContext.Up("info_desk", 1.1f), glass = StoryContext.Up("atrium_glass", 0.6f); bool popped = false, jumped = false, slid = false; int spoke = 0;
            var toys = new List<StorySpot>
            {
                c.Spot("popcorn", pop, "story_ui_popcorn", s => { c.Anim("eat_popcorn"); c.Sfx("popcorn_scoop", pop); if (popped) return; popped = true; Did(); G.Game?.AddItem("popcorn"); c.Beside(b => b.Say("c1_09_danny_02")); c.ChatAt((2f, "c1_09_chat_05")); c.ChatLater("c1_09_chat_17", 30f); }, once: false),
                c.Spot("ballpit", pit, "story_ui_jump", s => { bool first = !jumped; jumped = true; c.Beside(b => Cannonball(b, first)); if (first) Did(); }, 0f, 3f, false),
                c.Spot("pa_mic", desk, "c1_09_ui_02", s => { int n = spoke++; if (n == 0) Did(); if (n < 2) c.Beside(b => Mic(b, n)); else c.Sfx("pa_feedback", desk); }, 0f, 2.4f, false),
                c.Spot("sock_slide", glass, "story_ui_slide", s => { bool first = !slid; slid = true; c.Beside(b => Slide(b, first)); if (first) Did(); }, 0f, 2.6f, false),
            };
            bool forty = false; c.Beside(async b => { await b.Until(() => b.S.Count.Shown >= 40 && !b.S.Speaking); forty = true; b.Chat("c1_09_chat_04"); await b.Say("c1_09_danny_07"); });
            var statue = StoryContext.Up("peeky_statue", 2f); c.Beside(async b => { await b.LookAt(statue, 1.2f, 16f); b.Chat("c1_09_chat_15"); });
            c.Beside(async b => { while (true) { await b.Idle(20f); if (popped) { b.Anim("eat_popcorn"); G.Player?.PlayAnim("smile_soft", 0.6f); } await b.Until(() => GameInput.IdleSeconds < 3f); } });
            while (used < 3)
            {
                int k = !popped ? 0 : !jumped ? 1 : spoke == 0 ? 2 : 3; using var g = c.Goal("interact", toys[k].Id, toys[k].Focus, toys[k].Range); int was = used; await c.Until(() => used > was); await c.Until(() => c.Now > busy && !c.S.Speaking, 14f);
            }
            await c.Until(() => c.S.Count.Shown >= 290 && forty && !c.S.Speaking, 40f); c.Chat("c1_09_chat_16", 1f); await c.Wait(3f); await c.Say("c1_09_danny_08"); c.Probe("all_of_it", used > 3); c.Done(); await c.Wait(2f);
        }
        static async Awaitable Cannonball(StoryContext c, bool first)
        {
            Vector3 pit = StoryContext.Pos("play_ballpit"); if (first) { await c.Until(() => !c.S.Speaking, 3f); c.SayOver("c1_09_danny_03"); await c.Wait(1.9f); }
            using (c.Freeze("ballpit", play: true)) { c.Anim("cannonball"); Vector3 d = pit + (pit - c.Me).normalized * 1.2f - c.Me; d.y = 0; for (float t = 0; t < 0.55f; t += c.Dt) { c.MoveBody(d * (c.Dt / 0.55f)); await c.Frame(); } c.Sfx("ballpit_splash", pit); G.Player?.Shake(0.4f, 0.3f); await c.Wait(1.4f); c.Anim("idle", 0.5f); }
            if (first) c.ChatAt((0.6f, "c1_09_chat_07"), (3f, "c1_09_chat_08"), (6f, "c1_09_chat_09"), (9f, "c1_09_chat_10"));
        }
        static async Awaitable Mic(StoryContext c, int n)
        {
            await c.Until(() => !c.S.Speaking, 4f); c.Sfx("pa_click", StoryContext.Up("info_desk", 1f)); string id = n == 0 ? "c1_09_danny_04" : "c1_09_danny_05"; if (c.NG) { c.Caption("c1_09_pa_01", null, 4f); c.Timeline((0.75f, () => c.Sfx("pa_answer", StoryContext.Up("gallery_n", 3f), 0.7f))); }
            await c.Say(id); if (n == 0) c.ChatLater("c1_09_chat_11", 0.8f); else c.ChatAt((1f, "c1_09_chat_12"), (2.6f, "c1_09_chat_13"));
        }
        static async Awaitable Slide(StoryContext c, bool first)
        {
            if (first) c.ChatLater("c1_09_chat_14", 0.4f); using (c.Freeze("slide", play: true))
            {
                Vector3 dir = StoryContext.Pos("chapel_glass_above") - c.Me; if (dir.sqrMagnitude < 1f) dir = G.Player?.LookDir ?? Vector3.forward; var body = SockSlide.Start(dir, 4.4f); if (G.Player?.Transform) G.Player.Transform.rotation = Quaternion.LookRotation(new Vector3(dir.x, 0, dir.z)); c.Anim("sock_slide"); int hiss = G.Audio?.Loop("sock_slide_loop", G.Player?.Transform, 0.8f) ?? -1;
                if (first) c.Timeline((0.7f, () => c.TrySay("c1_09_danny_06"))); while (body.Moving) { var want = body.Step(c.Dt); var got = c.MoveBody(want); got.y = 0; if (want.magnitude > 1e-4f && got.magnitude < want.magnitude * 0.3f) break; await c.Frame(); }
                G.Audio?.StopLoop(hiss, 0.2f); c.Anim("idle", 0.3f);
            }
        }

        // ---- c1.10 : the way out of chapter 5, driven backwards and laughing
        static readonly string[] gates = { "scooter_start", "corridor_f_w", "food_center", "gallery_s", "gallery_e" };
        static async Awaitable Scooter(StoryContext c)
        {
            c.Objective("c1_10_ui_01", "scooter_start", "c1_10_ui_01_hint"); var start = StoryContext.At("scooter_start"); var bike = G.World?.Prop("scooter_1"); if (!bike) bike = c.Spawn("scooter", "scooter_start", "scooter_1", keep: true); if (bike) bike.transform.SetPositionAndRotation(start.Pos, Quaternion.Euler(0, start.Yaw, 0));
            await c.Interact("scooter", "scooter_start", "story_ui_ride", 0f, 2.8f); await c.Say("c1_10_danny_01"); c.Chat("c1_10_chat_01"); var route = new List<Vector3>(); foreach (var g in gates) route.Add(StoryContext.Pos(g)); var laps = new LapTracker(route, 5f); var cones = PutCones(c, route);
            using var ride = c.Freeze("scooter", play: true); if (G.Player != null) G.Player.Teleport(start.Pos, start.Yaw); c.Anim("ride_scooter", 0.4f); var body = new ScooterBody { Pos = start.Pos, Yaw = start.Yaw }; var cam = c.Shot(start.Pos + Quaternion.Euler(0, start.Yaw, 0) * new Vector3(0.6f, 2.7f, -3.6f), start.Pos + Vector3.up, 0.8f, 66f);
            c.Sfx("scooter_start", c.Me); int motor = c.Loop("scooter_motor_loop", G.Player?.Transform, 0.7f); int tune = c.Loop("scooter_jingle_loop", G.Player?.Transform, 0.3f); /* its only melody; it dies on him in chapter 2 */ c.ChatAt((7f, "c1_10_chat_02"), (13f, "c1_10_chat_06"), (19f, "c1_10_chat_07"), (25f, "c1_10_chat_03")); c.Viewers(640, 24f); c.Beside(b => b.Say("c1_10_danny_02")); G.Audio?.MusicParam("beat", 1f); c.OnLeave(() => G.Audio?.MusicParam("beat", 0f)); await c.Wait(1.6f);
            var ghost = c.NG ? new GhostRide(c, route, G.Game?.Meta("best_lap", 19f) ?? 19f) : null; var pilot = new AutoSteer(); int hits = 0; float quiet = 0f; bool counted = false; Vector3 back = Vector3.zero; float t0 = c.Now;
            using (c.Goal("wait", "laps"))
                while (laps.Laps < 2 && c.Now - t0 < 260f)
                {
                    await c.Frame(); float dt = c.Dt; if (dt <= 0f) continue; var input = GameInput.Move; if (G.Game?.Cmd != null && G.Game.Cmd.Autoplay) input = pilot.Steer(c.Me, body.Yaw, laps.NextGate, dt); var want = body.Step(input, dt); var got = c.MoveBody(want); got.y = 0;
                    if (want.magnitude > 0.002f && got.magnitude < want.magnitude * 0.45f) { if (Mathf.Abs(body.Speed) > 1.6f) { c.Sfx("scooter_bump", c.Me); G.Player?.Shake(0.35f, 0.2f); } body.Speed *= 0.25f; }
                    Vector3 me = c.Me; var turn = Quaternion.Euler(0, body.Yaw, 0); if (G.Player?.Transform) G.Player.Transform.rotation = turn * Quaternion.Euler(0, 0, body.Lean); if (bike) bike.transform.SetPositionAndRotation(me, turn * Quaternion.Euler(0, 0, body.Lean)); G.Audio?.LoopParam(motor, 0.35f + Mathf.Abs(body.Speed) * 0.075f, 0.8f + Mathf.Abs(body.Speed) * 0.085f);
                    // the camera is late, like every camera held by somebody who has to run
                    back = Vector3.Lerp(back == Vector3.zero ? body.Forward : back, body.Forward, 1f - Mathf.Exp(-2.6f * dt)); Vector3 eye = me - back.normalized * 3.5f + Vector3.up * 2.7f + Vector3.Cross(Vector3.up, back.normalized) * 0.55f; Vector3 head = me + Vector3.up * 1.5f; if (Physics.SphereCast(head, 0.2f, (eye - head).normalized, out var wall, (eye - head).magnitude, 1 << 8, QueryTriggerInteraction.Ignore)) eye = head + (eye - head).normalized * wall.distance;
                    cam.SetPositionAndRotation(Vector3.Lerp(cam.position, eye, 1f - Mathf.Exp(-7f * dt)), Quaternion.Slerp(cam.rotation, Quaternion.LookRotation(me + Vector3.up * 1.25f + body.Forward * 1.6f - cam.position), 1f - Mathf.Exp(-5.5f * dt))); ghost?.Tick(dt);
                    foreach (var k in cones) if (k.Touch(me, body)) { hits++; c.Sfx("cone_hit", k.At); if (hits == 1) { c.Beside(b => b.Say("c1_10_danny_03")); c.ChatLater("c1_10_chat_04", 1.4f); } } else if (laps.Laps == 1 && k.First && k.Down && (k.At - me).magnitude > 16f && !(G.Player?.Sees(k.At, 0.1f) ?? false)) k.PutBack(); // somebody kept the place tidy
                    if (laps.Tick(me, dt))
                    {
                        c.Sfx("lap_bell", me); G.UI?.Toast(StoryContext.T("c1_10_ui_03") + " " + laps.Laps + "\n" + StoryContext.T("c1_10_ui_02") + "  " + Clock(laps.Best), 4f);
                        if (laps.Laps == 1) { c.Viewers(960, 17f); c.Beside(b => b.Say("c1_10_danny_04")); c.ChatLater("c1_10_chat_05", 1f); c.ChatLater("c1_10_chat_10", 5f); }
                    }
                    if (!counted && c.S.Count.Shown >= 900) { counted = true; Nine(c); }
                    quiet = Mathf.Abs(body.Speed) < 0.2f ? quiet + dt : 0f; if (quiet > 14f) { quiet = -30f; c.TrySay("c1_10_pa_01"); }
                }
            float best = laps.Best < 9999f ? laps.Best : 0f; if (best > 0f && G.Game != null) { float old = G.Game.Meta("best_lap", 9999f); if (best < old) G.Game.SetMeta("best_lap", best); } if (!counted) { c.Viewers(960, 3f); await c.Until(() => c.S.Count.Shown >= 900, 6f); Nine(c); }
            G.Audio?.StopLoop(tune, 0.4f); G.Audio?.StopLoop(motor, 0.9f); c.Sfx("scooter_stop", c.Me); for (float t = 0; t < 1.2f; t += c.Dt) { var d = body.Step(Vector2.down, c.Dt); c.MoveBody(d); await c.Frame(); } await c.Until(() => c.S.Count.Shown >= 900 && !c.S.Speaking, 9f); await c.Wait(2.5f); c.Anim("idle", 0.5f); c.Done(); c.EndShot(1.2f);
        }
        static void Nine(StoryContext c) { c.ChatAt((0.8f, "c1_10_chat_08"), (2.6f, "c1_10_chat_09"), (4.6f, "c1_10_chat_11"), (7f, "c1_10_chat_12"), (9.5f, "c1_10_chat_13")); c.Anim("smile_soft"); c.Beside(async b => { await b.Wait(0.6f); await b.Say("c1_10_danny_05"); }); }
        public static string Clock(float s) => s >= 9999f ? "-:--.-" : FormattableString.Invariant($"{(int)s / 60}:{(int)s % 60:00}.{(int)(s * 10) % 10}");

        sealed class Cone
        {
            public GameObject Go; public Vector3 At; public bool Down, First; Quaternion up;
            public bool Touch(Vector3 me, in ScooterBody b) { if (Down || Mathf.Abs(b.Speed) < 0.8f) return false; var d = At - me; d.y = 0; if (d.sqrMagnitude > 0.5f) return false; Down = true; if (Go) { up = Go.transform.rotation; Go.transform.rotation = Quaternion.LookRotation(b.Forward) * Quaternion.Euler(84f, 0, 20f); At += b.Forward * 1.1f; Go.transform.position = At + Vector3.up * 0.16f; } return true; }
            public void PutBack() { First = false; Down = false; if (Go) Go.transform.SetPositionAndRotation(At, up); }
        }
        /// <summary>Seven cones along the lap, never in a straight line. The first one you hit is the one that will be standing again.</summary>
        static List<Cone> PutCones(StoryContext c, List<Vector3> route)
        {
            var l = new List<Cone>(); var path = new List<Vector3>(); for (int i = 0; i < route.Count; i++) { var leg = new List<Vector3>(); Vector3 a = route[i], b = route[(i + 1) % route.Count]; if (G.World == null || !G.World.TryPath(a, b, leg) || leg.Count < 2) { leg.Clear(); leg.Add(a); leg.Add(b); } path.AddRange(leg); }
            float len = 0f; for (int i = 1; i < path.Count; i++) len += Vector3.Distance(path[i - 1], path[i]); float[] at = { 0.09f, 0.17f, 0.34f, 0.41f, 0.6f, 0.71f, 0.9f }, off = { 0.3f, -0.7f, 0.5f, -0.2f, 0.8f, -0.5f, 0.2f };
            for (int n = 0; n < at.Length; n++) { float want = at[n] * len; for (int i = 1; i < path.Count; i++) { float d = Vector3.Distance(path[i - 1], path[i]); if (want > d) { want -= d; continue; } if (d < 0.01f) continue; Vector3 dir = (path[i] - path[i - 1]) / d, p = path[i - 1] + dir * want + Vector3.Cross(Vector3.up, dir) * off[n]; l.Add(new Cone { At = p, First = true, Go = c.Spawn("traffic_cone", p, n * 47f, "lap_cone_" + n) }); break; } }
            return l;
        }
        /// <summary>Second playthrough: somebody else is riding your lap.</summary>
        sealed class GhostRide
        {
            readonly List<Vector3> way = new(); readonly GameObject go; readonly float speed; int i = 1; float gone;
            public GhostRide(StoryContext c, List<Vector3> route, float lap) { foreach (var p in route) way.Add(p); way.Add(route[0]); float len = 0; for (int k = 1; k < way.Count; k++) len += Vector3.Distance(way[k - 1], way[k]); speed = len / Mathf.Clamp(lap, 12f, 90f); go = c.Spawn("scooter_ghost", route[0], 0f, "scooter_ghost"); }
            public void Tick(float dt) { if (!go) return; float d = Vector3.Distance(way[i - 1], way[i]); gone += speed * dt; if (gone > d) { gone -= d; i = i + 1 < way.Count ? i + 1 : 1; } Vector3 a = way[i - 1], b = way[i]; go.transform.SetPositionAndRotation(Vector3.MoveTowards(a, b, gone), Quaternion.Slerp(go.transform.rotation, Quaternion.LookRotation(b - a), 4f * dt)); }
        }

        // ---- c1.11 : "tripods dont walk lol"
        static async Awaitable WhosFilming(StoryContext c)
        {
            c.Record("c1.11"); var win = StoryContext.At("bellamys_window_l"); Vector3 stand = win.Pos + win.Forward * 2.6f; float face = win.Yaw + 180f; Vector3 along = Quaternion.Euler(0, win.Yaw, 0) * Vector3.left; if (Vector3.Dot(along, -win.Pos) < 0f) along = -along; // towards the open side of the corridor
            var man = G.Enemies?.Mannequin("window_l") ?? G.Enemies?.SpawnMannequin("window_l", win.Pos, win.Yaw, "display_coat", 2); if (man != null) { man.State = MannequinState.Prop; man.TurnHeadTo(stand + along * 1.4f + Vector3.up * 1.7f); } c.OnLeave(() => G.Enemies?.Despawn("window_l"));
            G.Audio?.MusicParam("detune", 0.25f); c.OnLeave(() => G.Audio?.MusicParam("detune", 0f)); c.Objective("c1_11_ui_01", "bellamys_window_l", "c1_11_ui_02"); c.ChatAt((5f, "c1_11_chat_01"), (16f, "c1_11_chat_02")); c.Beside(b => b.Say("c1_11_danny_01"));
            await c.Go(stand, 1.6f); await c.Until(() => !c.S.Speaking, 8f); using var hold = c.Freeze("window"); await c.Stroll(stand); if (G.Player?.Transform) G.Player.Transform.rotation = Quaternion.Euler(0, face, 0);
            Vector3 eye = stand + win.Forward * 3.1f + along * 1.1f + Vector3.up * 2.7f; var cam = c.Shot(eye, stand + Vector3.up * 1.3f + along * 0.35f, 1.3f); await c.Wait(1.6f); c.Chat("c1_11_chat_03"); await c.Wait(2.6f); c.Chat("c1_11_chat_04"); c.Anim("tap_glass"); c.Sfx("glass_knuckles", win.Pos + win.Forward * 1.4f + Vector3.up * 1.5f); await c.Say("c1_11_danny_02"); await c.Wait(0.9f);

            // the best question anyone asks in this game, and an answer good enough to drop it
            c.Chat("c1_11_chat_05"); await c.Wait(2.4f); c.Chat("c1_11_chat_06"); await c.Wait(2.6f); c.Chat("c1_11_chat_07"); await c.Wait(1.5f); c.Chat("c1_11_chat_08"); await c.Wait(1.7f); c.Chat("c1_11_chat_09"); await c.Wait(1.5f); c.Anim("look_at_camera"); await c.Say("c1_11_danny_03"); c.Chat("c1_11_chat_10"); c.Timeline((1.3f, () => c.Chat("c1_11_chat_11")));
            Vector3 there = stand + along * 4.6f; await c.Wait(0.4f); c.Beside(b => b.Stroll(there, 1.15f)); await c.Wait(3f); // for three seconds the shot stays where a tripod would stay

            // then it follows him. No sound, no comment
            for (float t = 0; t < 2.6f; t += c.Dt) { var to = Quaternion.LookRotation(c.Me + Vector3.up * 1.3f + along * 0.3f - cam.position); cam.rotation = Quaternion.Slerp(cam.rotation, to, 1f - Mathf.Exp(-1.9f * c.Dt)); await c.Frame(); }
            if (G.Player?.Transform) { var d = cam.position - c.Me; d.y = 0; G.Player.Transform.rotation = Quaternion.LookRotation(d); } var drift = c.BesideUntil(b => Drift(b, cam)); c.ChatAt((1.6f, "c1_11_chat_14"), (3f, "c1_11_chat_15"), (4.6f, "c1_11_chat_16"), (6f, "c1_11_chat_17"), (8f, "c1_11_chat_13")); await c.Say("c1_11_danny_04"); await c.Wait(0.8f); await c.Say("c1_11_danny_06");
            await Press(c, 9f, 22f); drift.Dispose(); c.Sfx("cam_beep"); await c.Wait(2.2f); await c.Say("c1_11_danny_05"); c.ChatLater("c1_11_chat_18", 1.2f); c.Done(); await c.Wait(2.6f); c.EndShot(1.4f); // REC never went off
        }
        /// <summary>While he waits for the cut, the shot comes closer by itself. Slowly enough to be a mistake.</summary>
        static async Awaitable Drift(StoryContext c, Transform cam) { while (true) { var to = c.Me + Vector3.up * 1.45f - cam.position; if (to.magnitude > 2.1f) cam.position += to.normalized * (0.085f * c.Dt); cam.rotation = Quaternion.Slerp(cam.rotation, Quaternion.LookRotation(c.Me + Vector3.up * 1.35f - cam.position), 1f - Mathf.Exp(-1.2f * c.Dt)); await c.Frame(); } }

        // ---- c1.12 : 84%
        static async Awaitable EightyFour(StoryContext c)
        {
            G.Audio?.MusicParam("detune", 0.5f); c.OnLeave(() => G.Audio?.MusicParam("detune", 0f)); c.S.ForgetObjective(); var centre = StoryContext.Pos("atrium_center"); await c.Go(centre, 5f, 70f); await c.Until(() => !c.S.Speaking, 6f); await c.Wait(1.2f);
            c.Chat("c1_12_chat_01", 1f); await c.Wait(2.2f); c.Beside(b => b.Say("c1_12_danny_01")); await c.Wait(1.4f); c.Music(MusicState.None, 5f); int note = G.Audio?.Jingle("chime", null, 1) ?? 0;
            G.World?.ShutRows(c.Me, 9f, 0f, null); c.ChatAt((1.8f, "c1_12_chat_02"), (3.6f, "c1_12_chat_03"), (4.8f, "c1_12_chat_04"), (6.2f, "c1_12_chat_05"), (7.8f, "c1_12_chat_06"), (9.2f, "c1_12_chat_07")); await c.Wait(9f); // the rows go out one by one; the world module gives every row its own sound and place
            await c.Wait(1.2f); c.Anim("tap_camera"); G.UI?.Toast(StoryContext.T("c1_12_ui_01"), 3f); c.Sfx("cam_beep"); await c.Wait(0.8f); await c.Until(() => !c.S.Speaking, 4f); float len = c.SayOver("c1_12_danny_02"); await c.Wait(Mathf.Max(0.4f, len - 0.35f));
            c.Hush(); c.Sfx("cam_battery_die"); G.Audio?.StopLoop(note, 0f); c.Rec(false); c.Live(false); G.UI?.Hud(false); await c.Fade(1f, 0f); await c.Wait(3f); c.Sfx("breath_in", null, 0.7f); await c.Wait(1.5f); c.Sfx("breath_out", null, 0.7f); await c.Wait(1.5f); await c.Say("c1_12_danny_03"); await c.Wait(2.4f);

            // nothing comes. We have only moved into his head
            AfterTheLights(c); var p = G.Player; Vector3 ahead = p?.Transform ? p.Transform.forward : Vector3.forward; p?.LookAt(c.Me + ahead * 2.1f + Vector3.up * 0.1f, 0.01f); await c.Wait(0.4f); c.Sfx("cloth_move", null, 0.5f); await c.Fade(0f, 3.2f); await c.Wait(3.5f); G.UI?.Hud(true);
        }
        static void AfterTheLights(StoryContext c)
        {
            c.Rec(false); c.Live(false); c.Music(MusicState.None, 0.2f); c.Light(LightPreset.Blackout, 0f); var p = G.Player; if (p == null) return; p.SetView(ViewMode.First); p.ReleaseCamera(0f); if (G.Enemies?.Peeky != null) G.Enemies.Peeky.AsCameraHolder = false;
            if (!c.NG && p.Transform) { Vector3 at = c.Me + p.Transform.forward * 2.1f; c.Spawn("danny_camera", at, p.Transform.eulerAngles.y + 180f, "danny_camera", keep: true); }
        }
    }

    /// <summary>Drives the scooter for the autoplay bot: along the walking path to the next gate, off the gas in corners.</summary>
    public sealed class AutoSteer
    {
        readonly List<Vector3> way = new(); float plan, stuck; Vector3 goal, last; int at;
        public Vector2 Steer(Vector3 me, float yaw, Vector3 gate, float dt)
        {
            if ((plan -= dt) <= 0f || gate != goal) { plan = 1.5f; goal = gate; at = 1; if (G.World == null || !G.World.TryPath(me, gate, way) || way.Count < 2) { way.Clear(); way.Add(me); way.Add(gate); } }
            while (at < way.Count - 1 && Flat(way[at] - me).magnitude < 1.6f) at++;
            stuck = (me - last).magnitude < 0.25f * dt ? stuck + dt : 0f; last = me; if (stuck > 1f) { if (stuck > 2.2f) stuck = 0f; return new Vector2(0.8f, -1f); }
            var to = Flat(way[Mathf.Min(at, way.Count - 1)] - me); float off = Mathf.DeltaAngle(yaw, Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg); return new Vector2(Mathf.Clamp(off / 25f, -1f, 1f), Mathf.Abs(off) > 60f ? 0.35f : 1f);
        }
        static Vector3 Flat(Vector3 v) { v.y = 0; return v; }
    }
}
