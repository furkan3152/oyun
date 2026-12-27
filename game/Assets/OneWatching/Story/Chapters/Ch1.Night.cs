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
            G.World?.Despawn("danny_camera"); TurnStatue(true); Window(c); LostBox(c); DannysStar(c); if (Handle && G.Things.Where("winding_handle") == ThingAt.Gone) G.Things.Place("winding_handle"); if (c.Get(Camp, "") is { Length: > 0 } bed) MakeCamp(c, bed); else BagOnHisBack(c); LapCones.Lie(c);
        }
        /// <summary>The statue faces the other way. Nobody mentions it, except one person in chat who thinks it is funny.</summary>
        static void TurnStatue(bool away) { var s = G.World?.Prop("peeky_statue"); if (s) s.transform.rotation = Quaternion.Euler(0, StoryContext.At("peeky_statue").Yaw + (away ? 180f : 0f), 0); }

        // ---- c1.10 : the way out of chapter 5, driven backwards and laughing
        static readonly string[] gates = { "scooter_start", "corridor_f_w", "food_center", "gallery_s", "gallery_e" };
        static async Awaitable Scooter(StoryContext c)
        {
            c.Objective("c1_10_ui_01", "scooter_start", "c1_10_ui_01_hint"); var start = StoryContext.At("scooter_start"); var bike = G.World?.Prop("scooter_1"); if (!bike) bike = c.Spawn("scooter", "scooter_start", "scooter_1", keep: true); if (bike) bike.transform.SetPositionAndRotation(start.Pos, Quaternion.Euler(0, start.Yaw, 0));
            Prints.Put(c, ("c1_10_note_01", start.Pos + Vector3.up * 0.8f, 3f)); var waits = c.BesideUntil(async b => { await b.Until(() => b.Near(start.Pos, 5f)); await b.Idle(16f); b.Sfx("scooter_bell", start.Pos + Vector3.up, 0.5f); if (b.First("demo_voice")) await b.Say("c1_10_pa_01"); });
            c.Vote("tw_q_speakers", new[] { "tw_o_box", "tw_o_chime", "tw_o_toy" }, (b, w) => { int air = G.Audio?.Jingle(new[] { "box", "chime", "toy" }[w], null, 4, 5f) ?? -1; b.OnLeave(() => G.Audio?.StopLoop(air, .6f)); });
            await c.Interact("scooter", "scooter_start", "story_ui_ride", 0f, 2.8f); waits.Dispose(); await c.Until(() => !c.S.Speaking, 4f); await c.Say("c1_10_danny_01"); c.Chat("c1_10_chat_01"); var route = new List<Vector3>(); foreach (var g in gates) route.Add(StoryContext.Pos(g)); var laps = new LapTracker(route, 5f); var cones = LapCones.Take(c);
            using var ride = c.Freeze("scooter", play: true); if (bike) { LapCones.Solid(bike, false); c.OnLeave(() => { if (bike) LapCones.Solid(bike, true); }); } if (G.Player != null) G.Player.Teleport(start.Pos, start.Yaw); c.Anim("ride_scooter", 0.4f); var body = new ScooterBody { Pos = start.Pos, Yaw = start.Yaw }; var cam = c.Shot(start.Pos + Quaternion.Euler(0, start.Yaw, 0) * new Vector3(0.6f, 2.7f, -3.6f), start.Pos + Vector3.up, 0.8f, 66f);
            c.Sfx("scooter_start", c.Me); int motor = c.Loop("scooter_motor_loop", G.Player?.Transform, 0.7f); int tune = c.Loop("scooter_jingle_loop", G.Player?.Transform, 0.3f); /* its only melody; it dies on him in chapter 2 */ c.ChatAt((7f, "c1_10_chat_02"), (13f, "c1_10_chat_06"), (19f, "c1_10_chat_07"), (25f, "c1_10_chat_03")); c.Viewers(640, 24f); c.Beside(b => b.Say("c1_10_danny_02")); G.Audio?.MusicParam("beat", 1f); c.OnLeave(() => G.Audio?.MusicParam("beat", 0f)); await c.Wait(1.6f);
            var ghost = c.NG ? new GhostRide(c, route, G.Game?.Meta("best_lap", 19f) ?? 19f) : null; var pilot = new AutoSteer(); bool bot = G.Game?.Cmd != null && G.Game.Cmd.Autoplay, counted = false, tidy = false, raced = false; int hits = 0; float quiet = 0f, coast = 0f, t0 = c.Now; Vector3 back = Vector3.zero; LapCones.Cone first = null; string version = c.Version("1");
            using (c.Goal("wait", "laps"))
                // two laps are what he came for. Whoever keeps his hand on the throttle gets a third one, and gets off where he lets it roll out
                while ((laps.Laps < (c.Speedrun ? 1 : 2) || !bot && !c.Speedrun && laps.Laps == 2 && coast < 0.8f) && c.Now - t0 < 260f)
                {
                    await c.Frame(); float dt = c.Dt; if (dt <= 0f) continue; var input = bot ? pilot.Steer(c.Me, body.Yaw, laps.NextGate, dt) : GameInput.Move; coast = input.y > 0.1f ? 0f : coast + dt; var want = body.Step(input, dt); var got = c.MoveBody(want); got.y = 0;
                    if (want.magnitude > 0.002f && got.magnitude < want.magnitude * 0.45f) { if (Mathf.Abs(body.Speed) > 1.6f) { c.Sfx("scooter_bump", c.Me); G.Player?.Shake(0.35f, 0.2f); } body.Speed *= 0.25f; }
                    Vector3 me = c.Me; var turn = Quaternion.Euler(0, body.Yaw, 0); if (G.Player?.Transform) G.Player.Transform.rotation = turn * Quaternion.Euler(0, 0, body.Lean); if (bike) bike.transform.SetPositionAndRotation(me, turn * Quaternion.Euler(0, 0, body.Lean)); G.Audio?.LoopParam(motor, 0.35f + Mathf.Abs(body.Speed) * 0.075f, 0.8f + Mathf.Abs(body.Speed) * 0.085f);
                    // the camera is late, like every camera held by somebody who has to run
                    back = Vector3.Lerp(back == Vector3.zero ? body.Forward : back, body.Forward, 1f - Mathf.Exp(-2.6f * dt)); Vector3 eye = me - back.normalized * 3.5f + Vector3.up * 2.7f + Vector3.Cross(Vector3.up, back.normalized) * 0.55f; Vector3 head = me + Vector3.up * 1.5f; if (Physics.SphereCast(head, 0.2f, (eye - head).normalized, out var wall, (eye - head).magnitude, 1 << 8, QueryTriggerInteraction.Ignore)) eye = head + (eye - head).normalized * wall.distance;
                    cam.SetPositionAndRotation(Vector3.Lerp(cam.position, eye, 1f - Mathf.Exp(-7f * dt)), Quaternion.Slerp(cam.rotation, Quaternion.LookRotation(me + Vector3.up * 1.25f + body.Forward * 1.6f - cam.position), 1f - Mathf.Exp(-5.5f * dt))); ghost?.Tick(dt);
                    for (int i = 0; i < cones.Count; i++) if (cones[i].Touch(me, body)) { var k = cones[i]; hits++; first ??= k; c.Sfx("cone_hit", k.At); LapCones.Save(c, cones); if (hits == 1) { c.Beside(b => b.Say("c1_10_danny_03")); c.ChatLater("c1_10_chat_04", 1.8f); } }
                    if (!tidy && laps.Laps >= 1 && first is { Down: true } && (first.At - me).magnitude > 14f && !(G.Player?.Sees(first.At, 0.1f) ?? false)) { tidy = true; StandsAgain(c, first, version); LapCones.Save(c, cones); }
                    if (!raced && LapCones.Clean(cones)) { raced = true; c.Sfx("lap_bell", me, 0.7f, 1.2f); c.Anim("smile_soft"); c.Viewers(Mathf.Min(890, c.S.Count.Shown + 60), 5f); } // nobody has asked him to. It counts all the same
                    if (laps.Tick(me, dt))
                    {
                        LapCones.Again(cones); c.Sfx("lap_bell", me); G.UI?.Toast(StoryContext.T("c1_10_ui_03") + " " + laps.Laps + "\n" + StoryContext.T("c1_10_ui_02") + "  " + Clock(laps.Best), 4f); if (laps.Laps == 2) { c.Done(); if (!counted) c.Viewers(960, 5f); }
                        if (laps.Laps == 1) { c.Viewers(960, 17f); c.Beside(b => b.Say("c1_10_danny_04")); c.ChatLater("c1_10_chat_05", 1f); c.ChatLater("c1_10_chat_10", 5f); }
                    }
                    if (!counted && c.S.Count.Shown >= 900) { counted = true; Nine(c); }
                    quiet = Mathf.Abs(body.Speed) < 0.2f ? quiet + dt : 0f; if (quiet > 14f) { quiet = -30f; if (c.First("demo_voice")) c.TrySay("c1_10_pa_01"); }
                }
            float best = laps.Best < 9999f ? laps.Best : 0f; if (best > 0f && G.Game != null) { float old = G.Game.Meta("best_lap", 9999f); if (best < old) G.Game.SetMeta("best_lap", best); } if (c.Speedrun) c.Viewers(960); else if (!counted) { c.Viewers(960, 3f); await c.Until(() => c.S.Count.Shown >= 900, 6f); Nine(c); }
            G.Audio?.StopLoop(tune, 0.4f); G.Audio?.StopLoop(motor, 0.9f); c.Sfx("scooter_stop", c.Me); for (float t = 0; t < 1.2f; t += c.Dt) { var d = body.Step(Vector2.down, c.Dt); c.MoveBody(d); if (bike) bike.transform.SetPositionAndRotation(c.Me, Quaternion.Euler(0, body.Yaw, 0)); await c.Frame(); }
            if (G.Player?.Transform) G.Player.Transform.rotation = Quaternion.Euler(0, body.Yaw, 0); LapCones.Save(c, cones); if (!c.Speedrun) { await c.Until(() => c.S.Count.Shown >= 900 && !c.S.Speaking, 9f); await c.Wait(2.5f); } c.Anim("idle", 0.5f); if (bike && G.Player != null) { var side = Quaternion.Euler(0, body.Yaw, 0) * Vector3.left; for (float t = 0; t < 0.5f; t += c.Dt) { c.MoveBody(side * (1.4f * c.Dt)); await c.Frame(); } } c.Done(); c.EndShot(1.2f);
        }
        static void Nine(StoryContext c) { c.ChatAt((0.8f, "c1_10_chat_08"), (2.6f, "c1_10_chat_09"), (4.6f, "c1_10_chat_11"), (7f, "c1_10_chat_12"), (9.5f, "c1_10_chat_13")); c.Anim("smile_soft"); c.Beside(async b => { await b.Wait(0.6f); await b.Say("c1_10_danny_05"); }); }
        public static string Clock(float s) => s >= 9999f ? "-:--.-" : FormattableString.Invariant($"{(int)s / 60}:{(int)s % 60:00}.{(int)(s * 10) % 10}");

        /// <summary>Slot 1. One cone stands upright again. That is all, and in every version it is somebody being kind.</summary>
        static void StandsAgain(StoryContext c, LapCones.Cone cone, string version)
        {
            var arcade = G.World?.Door("d_arcade"); if (version == "probe+" && arcade != null && !(G.Player?.Sees(arcade.Position + Vector3.up, 0.1f) ?? false)) { cone.PutBack(StoryContext.Pos("arcade_door") + new Vector3(0.7f, 0f, -0.4f)); arcade.OpenBy(0.12f, 0.1f); return; } // he has poked about in there this afternoon: before the grille, and the grille is up by a hand
            cone.PutBack(); if (version == "care+" && c.Get("gold_star", false) && cone.Go) { G.World?.Despawn("star_danny"); c.Set("gold_star", false); var tip = cone.At + Vector3.up * 0.5f; Star(c, "star_cone", cone.Go.transform, tip, (StoryContext.Pos("gallery_s") - cone.At).normalized); }
            if (version == "show+") G.Enemies?.Mannequin("window_3")?.SetPose("phone_look"); // he will meet it in an hour, with one hand up as if it held a phone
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
            if (c.Speedrun) { await WhosFilmingBrief(c); return; }
            c.Record("c1.11"); var win = StoryContext.At("bellamys_window_l"); Vector3 stand = win.Pos + win.Forward * 2.6f; float face = win.Yaw + 180f; Vector3 along = Quaternion.Euler(0, win.Yaw, 0) * Vector3.left; if (Vector3.Dot(along, -win.Pos) < 0f) along = -along; // towards the open side of the corridor
            G.Enemies?.Mannequin("window_2")?.TurnHeadTo(stand + along * 1.4f + Vector3.up * 1.7f); var seven = Seven; seven?.SetPose("wave_low"); var sevensWindow = StoryContext.At("bellamys_window_r"); Vector3 raised = sevensWindow.Pos + Vector3.up * 1.35f; if (seven?.Transform) seven.TurnHeadTo(sevensWindow.Pos + sevensWindow.Forward * 4f + Vector3.up * 1.6f);
            G.Audio?.MusicParam("detune", 0.25f); c.OnLeave(() => G.Audio?.MusicParam("detune", 0f)); c.Objective("c1_11_ui_01", "bellamys_window_l", "c1_11_ui_02"); if (c.Get(Camp, "sofa") == "ballpit") c.ChatLater("c1_11_chat_01", 5f); c.ChatLater("c1_11_chat_02", 16f); c.Beside(b => b.Say(b.Get(Camp, "sofa") switch { "ballpit" => "c1_11_danny_01", "cinema" => "c1_11_danny_09", _ => "c1_11_danny_08" }));

            // No. 7 has a hand half raised, palm out. He waves back, because that is what one does
            bool met = false; async Awaitable Hi(StoryContext b) { if (met || b.S.Speaking) return; met = true; await b.Say("c1_11_danny_07"); } c.Beside(async b => { float t = 0f; while (t < 0.8f) { await b.Wait(0.2f); t = b.Near(sevensWindow.Pos, 8f) && b.Looking(raised, 20f) && !b.S.Speaking && G.Player is { Locked: false } ? t + 0.2f : 0f; } await Hi(b); });
            using var wave = c.Spot("wave_seven", raised + sevensWindow.Forward * 0.9f, "t6_ui_01", _ => { c.Anim("wave"); c.Beside(Hi); }, 0f, 3.4f, true, () => G.Player is { Locked: false });

            await c.Go(stand, 1.6f); await c.Until(() => !c.S.Speaking, 8f); using var hold = c.Freeze("window"); wave.Dispose(); await c.Stroll(stand); if (G.Player?.Transform) G.Player.Transform.rotation = Quaternion.Euler(0, face, 0);
            Vector3 eye = stand + win.Forward * 3.1f + along * 1.1f + Vector3.up * 2.7f; var cam = c.Shot(eye, stand + Vector3.up * 1.3f + along * 0.35f, 1.3f); await c.Wait(1.6f); c.Chat("c1_11_chat_03"); await c.Wait(2.6f); c.Chat("c1_11_chat_04"); c.Anim("tap_glass"); c.Sfx("glass_knuckles", win.Pos + win.Forward * 1.4f + Vector3.up * 1.5f); await c.Say("c1_11_danny_02"); await c.Wait(0.9f);

            // the best question anyone asks in this game, and an answer good enough to drop it. The rig is in his bag, in its shrink-wrap
            c.Chat("c1_11_chat_05"); await c.Wait(2.2f); c.Chat("c1_11_chat_06"); await c.Wait(1.2f); c.Chat("c1_11_chat_07"); await c.Wait(1.5f); c.Chat("c1_11_chat_08"); await c.Wait(1.7f); c.Chat("c1_11_chat_09"); await c.Wait(1.5f); c.Anim("look_at_camera"); await c.Say("c1_11_danny_03"); c.Chat("c1_11_chat_10"); c.Timeline((1.3f, () => c.Chat("c1_11_chat_11")));
            Vector3 there = stand + along * 4.6f; await c.Wait(0.4f); c.Beside(b => b.Stroll(there, 1.15f)); await c.Wait(3f); // for three seconds the shot stays where a tripod would stay

            // then it follows him. No sound, no comment
            for (float t = 0; t < 2.6f; t += c.Dt) { var to = Quaternion.LookRotation(c.Me + Vector3.up * 1.3f + along * 0.3f - cam.position); cam.rotation = Quaternion.Slerp(cam.rotation, to, 1f - Mathf.Exp(-1.9f * c.Dt)); await c.Frame(); }
            if (G.Player?.Transform) { var d = cam.position - c.Me; d.y = 0; G.Player.Transform.rotation = Quaternion.LookRotation(d); } var drift = c.BesideUntil(b => Drift(b, cam)); c.ChatAt((1.6f, "c1_11_chat_14"), (3f, "c1_11_chat_15"), (4.6f, "c1_11_chat_16"), (6f, "c1_11_chat_17"), (8f, "c1_11_chat_13")); await c.Say("c1_11_danny_04"); await c.Wait(0.8f); await c.Say("c1_11_danny_06");
            await Press(c, 9f, 22f); drift.Dispose(); c.Sfx("cam_beep"); await c.Wait(2.2f); await c.Say("c1_11_danny_05"); await Timer(c, win.Pos, cam); c.ChatLater("c1_11_chat_18", 1.2f); c.Done(); await c.Wait(2.6f); c.EndShot(1.4f); // REC never went off
        }
        /// <summary>Half past eleven: the timer of the left window clicks, and it is off. When it is on again two seconds later, seven people look into the lens. Danny has his back to them.</summary>
        static async Awaitable Timer(StoryContext c, Vector3 at, Transform cam)
        {
            var lamp = G.World?.Lamp("win_bell_l"); if (lamp == null) return; c.OnLeave(() => { lamp.On = true; lamp.Intensity = 1f; }); await c.Wait(0.8f); c.Sfx("light_switch_far", at + Vector3.up * 2f, 0.7f); lamp.On = false; await c.Wait(0.4f); for (int n = 1; n <= 7; n++) G.Enemies?.Mannequin("window_" + n)?.TurnHeadTo(cam.position); await c.Wait(1.6f); c.Sfx("light_switch_far", at + Vector3.up * 2f, 0.7f); lamp.On = true; await c.Wait(1.4f);
        }
        /// <summary>While he waits for the cut, the shot comes closer by itself. Slowly enough to be a mistake.</summary>
        static async Awaitable Drift(StoryContext c, Transform cam) { while (true) { var to = c.Me + Vector3.up * 1.45f - cam.position; if (to.magnitude > 2.1f) cam.position += to.normalized * (0.085f * c.Dt); cam.rotation = Quaternion.Slerp(cam.rotation, Quaternion.LookRotation(c.Me + Vector3.up * 1.35f - cam.position), 1f - Mathf.Exp(-1.2f * c.Dt)); await c.Frame(); } }

        // ---- c1.12 : 84%
        static async Awaitable EightyFour(StoryContext c)
        {
            if (c.Speedrun) { await EightyFourBrief(c); return; }
            G.Audio?.MusicParam("detune", 0.5f); c.OnLeave(() => G.Audio?.MusicParam("detune", 0f)); c.S.ForgetObjective(); var centre = StoryContext.Pos("atrium_center"); await c.Go(centre, 5f, 70f); await c.Until(() => !c.S.Speaking, 6f); await c.Wait(1.2f);
            c.Chat("c1_12_chat_01", 1f); await c.Wait(2.2f); c.Beside(b => b.Say("c1_12_danny_01")); await c.Wait(1.4f); c.Music(MusicState.None, 5f); int note = G.Audio?.Jingle("chime", null, 1) ?? 0; c.OnLeave(() => G.Audio?.StopLoop(note, 0f));
            // the rows go out one by one, from the far ends towards him, both floors together. The world gives every row its own relay and place, and the drinks machines fall silent as it reaches them: that is how one learns that they were humming
            G.World?.ShutRows(c.Me, 6.3f, 0f, null); c.ChatAt((1.8f, "c1_12_chat_02"), (3.6f, "c1_12_chat_03"), (4.8f, "c1_12_chat_04"), (6.2f, "c1_12_chat_05"), (7.6f, "c1_12_chat_06"), (8.7f, "c1_12_chat_07")); await c.Wait(6.3f);
            await c.Wait(1.4f); PlanLamps.Set("win_bell_l win_bell_r win_toys win_play", 0f); c.Sfx("light_switch_far", StoryContext.Up("bellamys_window_l", 2f), 0.6f); c.Sfx("light_switch_far", StoryContext.Up("toys_door", 2f), 0.7f); await c.Wait(1.3f); c.Light(LightPreset.Blackout, 0.2f); // three timers at once, then the moon
            await c.Wait(1.2f); c.Anim("tap_camera"); G.UI?.Toast(StoryContext.T("c1_12_ui_01"), 3f); c.Sfx("cam_beep"); await c.Wait(0.8f); await c.Until(() => !c.S.Speaking, 4f); float len = c.SayOver("c1_12_danny_02"); await c.Wait(Mathf.Max(0.4f, len - 0.35f));
            c.Hush(); c.Sfx("cam_battery_die"); G.Audio?.StopLoop(note, 0f); c.Rec(false); c.Live(false); G.UI?.Hud(false); await c.Fade(1f, 0f); await c.Wait(3f); c.Sfx("breath_in", null, 0.7f); await c.Wait(1.5f); c.Sfx("breath_out", null, 0.7f); await c.Wait(1.5f); await c.Say("c1_12_danny_03"); await c.Wait(2.4f);

            // nothing comes. We have only moved into his head
            AfterTheLights(c); var p = G.Player; Vector3 ahead = p?.Transform ? p.Transform.forward : Vector3.forward; p?.LookAt(c.Me + ahead * 2.1f + Vector3.up * 0.1f, 0.01f); await c.Wait(0.4f); c.Sfx("cloth_move", null, 0.5f); await c.Fade(0f, 3.2f); await c.Wait(3.5f); G.UI?.Hud(true);
        }
        /// <summary>What the night starts with. Also when nobody has seen this scene: the camera on the floor, facing him. It is laid down once: when the scene ends he may have turned round, and it must not follow him.</summary>
        static void AfterTheLights(StoryContext c)
        {
            c.Rec(false); c.Live(false); c.Music(MusicState.None, 0.2f); c.Light(LightPreset.Blackout, 0f); WindowAway(); G.World?.Despawn("his_bed"); G.World?.Despawn("his_water"); /* made up again by somebody else when he comes back to it */ var p = G.Player; if (p == null) return; p.SetView(ViewMode.First); p.ReleaseCamera(0f); if (G.Enemies?.Peeky != null) G.Enemies.Peeky.AsCameraHolder = false;
            if (!c.NG && p.Transform && !G.World?.Prop("danny_camera")) { Vector3 at = c.Me + p.Transform.forward * 2.1f; c.Spawn("danny_camera", at, p.Transform.eulerAngles.y + 180f, "danny_camera", keep: true); }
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
