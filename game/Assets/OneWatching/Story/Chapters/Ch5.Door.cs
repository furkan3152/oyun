using System;
using UnityEngine;
namespace OneWatching
{
    // c5.07. Ninety-eight turns with his back to the room. The first task of the night one last time, and now he knows what it costs. Then three centimetres, and a chain on the outside. After that we have to look at him, and he at us.
    public sealed partial class Ch5
    {
        /// <summary>He has been up here, and so far the shutter stood. Who stops for tonight does not ride up again and does not turn all of it a second time.</summary>
        const string DoorTurns = "door_turns"; const float Tired = 84f; static float Turned => G.World?.Shutter(NightWork.FrontDoor)?.Dial.Turns ?? ShutterDial.Full; static Vector3 Out5 => StoryContext.At("main_doors").Forward; static Vector3 Beside5 => Vector3.Cross(Vector3.up, Out5);

        static void DoorSetup(StoryContext c)
        {
            bool up = c.Loading && c.Get(DoorTurns, 0f) > 0f; Night(c, up ? "shutter_shaft" : "lift_b_door", LightPreset.Blackout, MusicState.None, Comes(c) ? 0 : 1); c.Light(LightPreset.Blackout, 1.2f); Hole(c); ChairsDown(); Stripped(c); PlaceIsEmpty(c); if (G.Enemies?.Peeky is { } he && (he.Transform == null || Unseen(he.Transform.position))) he.Vanish();
            c.Dial(up ? Mathf.Clamp(c.Get(DoorTurns, 0f), ShutterDial.FirstLight, ShutterDial.Full - 8f) : ShutterDial.FirstLight, false); HandleOnShaft(c); c.HasWith(Handle); Thing(c, "blood_grip", ShaftAt + Vector3.up * .04f, StoryContext.At("shutter_shaft").Yaw, "blood_on_handle"); G.World?.Despawn("door_red_hand"); PlanLamps.Set("gap_doors", 1f); PlanLamps.Set("gap_doors_2", 0f); if (G.World?.Door("d_main") is { Locked: false } front) front.Lock(); /* the leaves are held from outside: they give when he pushes, and only then */ if (!InView(StoryContext.Up("lift_b_door", 1.2f)) || c.Loading) G.World?.StandLift("B");
            // It has hung there since nine in the evening. The same contractor, the same chain as upstairs.
            Vector3 handle = StoryContext.Pos("main_doors") + Out5 * 1.12f + Vector3.up * 1.05f + Vector3.Cross(Vector3.up, Out5) * .12f; if (!G.World?.Prop("door_chain") && AssetCatalog.Has<GameObject>("door_chain")) c.Spawn("door_chain", handle, StoryContext.At("main_doors").Yaw, "door_chain", true); if (!G.World?.Prop("chain_tag") && AssetCatalog.Has<GameObject>("tag_hold")) c.Spawn("tag_hold", handle + Vector3.down * .22f, StoryContext.At("main_doors").Yaw + 180f, "chain_tag", true);
            if (Is("pose_doors") && G.World?.Prop("plinth_doors")) { var a = StoryContext.At("pose_doors"); Thing(c, "name_tag_8", a.Pos + a.Forward * .56f + Vector3.up * .3f, a.Yaw, "door_tag_8"); }
        }
        static void DoorEnd(StoryContext c) { c.Dial(ShutterDial.Full, false); c.Mute(0f, 1f); HandleOnShaft(c); PlanLamps.Set("gap_doors_2", 1f); PlanLamps.Set("lot_lamp", 0f); RedHand(c); c.Done(); }
        static void RedHand(StoryContext c) { if (G.World?.Prop("door_red_hand")) return; Vector3 glass = new(StoryContext.Pos("main_doors").x, 0f, (G.World?.Door("d_main")?.Position ?? StoryContext.Pos("main_doors") + Out5).z); Thing(c, "blood_hand_on_glass", glass + Beside5 * .5f - Out5 * .03f + Vector3.up * (StoryContext.Pos("main_doors").y + 1.3f), StoryContext.At("main_doors").Yaw + 180f, "door_red_hand"); }

        static async Awaitable TheDoor(StoryContext c)
        {
            var p = G.Player; if (p == null) return; var he = G.Enemies?.Peeky; c.Objective("c5_07_ui_01", "main_doors", "c5_07_ui_01_hint"); bool Up() => c.Me.y > StoryContext.Pos("lift_b_door").y + 3f; if (!Up()) await RidesUp(c, Up); if (c.Get(DoorTurns, 0f) < ShutterDial.FirstLight) c.Reached(DoorTurns, ShutterDial.FirstLight); c.Beside(async b => { while (true) { await b.Wait(1f); if (Turned >= b.Get(DoorTurns, 0f) + 12f) b.Reached(DoorTurns, Turned); } }); Away(row); Away("plinth_7"); he?.Vanish();
            c.Beside(b => HalfABeatLate(b, he)); if (he != null) c.Beside(b => LooksRound(b, he)); if (Is("pose_doors")) Prints.Put(c, ("c5_05_ui_02", StoryContext.At("pose_doors").Pos + StoryContext.At("pose_doors").Forward * .56f + Vector3.up * .3f, 3f)); if (Turned < ShutterDial.Full - .5f) await Cranks(c); await ThreeCentimetres(c); await WhoIsFilming(c, he);
        }

        // ---- the lift
        static async Awaitable RidesUp(StoryContext c, Func<bool> up)
        {
            G.World?.LiftTrip(c.Speedrun ? 6f : 16f); c.OnLeave(() => G.World?.LiftTrip(-1f)); Rect shaft = G.Layout != null && G.Layout.Lifts.TryGetValue("lift", out var def) ? def.Shaft : default; Vector3 floor = StoryContext.Pos("lift_b_door"), cabin = shaft.width > 0f ? new Vector3(shaft.center.x, floor.y, shaft.center.y) : floor + StoryContext.At("lift_b_door").Forward * 2.4f;
            bool In() => !up() && (shaft.width > 0f ? shaft.Contains(new Vector2(c.Me.x, c.Me.z)) : Flat(c.Me, cabin) < 1.1f); float Doors() => G.World?.Door("d_lift_b")?.Openness ?? 0f; bool Rides() => In() && Doors() < .04f; const string call = "d_lift_b" + "_call";
            c.Beside(async b => { while (!up()) { if (In()) using (b.Goal("interact", "lift_B_to_G", Button("lift_B_to_G")?.Focus ?? cabin + Vector3.up, 1.4f)) await b.Until(() => !In() || up(), 6f); else if (Doors() > .6f) using (b.Goal("goto", null, cabin, .7f)) await b.Until(() => In() || Doors() < .4f, 6f); else using (b.Goal("interact", call, Button(call)?.Focus ?? floor + Vector3.up, 1.4f)) await b.Until(() => Doors() > .6f || up(), 6f); } });
            // One person. The plate says so, and it was wrong the last time.
            c.Beside(async b => { await b.Until(Rides); await b.Wait(b.Speedrun ? .6f : 4.5f); b.Sfx("lift_ding", cabin + Vector3.up * 2f, .25f, .8f); G.UI?.Toast(StoryContext.T("c5_07_ui_03"), 4f); });
            c.Beside(async b => { while (!up()) { var rest = new Rest(); await b.Until(In); await b.Until(() => !In() || Rides() || rest.Tick(b, 15f)); if (In() && !Rides()) { b.Anim("desk_reach"); Button("lift_B_to_G")?.OnInteract(); await b.Wait(4f); } else await b.Until(() => !Rides()); } }); // he presses it himself in the end
            await c.Until(up);
        }

        // ---- whoever walks behind him
        /// <summary>From the lift on there are steps. They set in half a beat after his and stop half a beat after his. As long as he does not look they are always exactly as far away.</summary>
        static async Awaitable HalfABeatLate(StoryContext c, IPeeky he)
        {
            Vector3 was = c.Me; float walked = 0f, still = 1f; int owed = 0; while (true)
            {
                await c.Frame(); if (looksBack) { owed = 0; continue; } var me = c.Me; walked += Flat(me, was); bool moves = Flat(me, was) > .002f; was = me; still = moves ? 0f : still + c.Dt;
                if (walked < .78f && !(owed > 0 && still > .3f)) continue; if (walked >= .78f) owed = 1; else owed = 0; walked = 0f; Vector3 back = me - Flatten(G.Player.LookDir) * 3.6f; float v = Mathf.Lerp(.32f, .6f, Turned / ShutterDial.Full); c.Beside(async b => { await b.Wait(.34f); if (!looksBack) b.Sfx("peeky_step_soft", back, v, .92f); });
            }
        }
        static bool looksBack;
        /// <summary>It gets bored if you don't look. Whoever does look finds him there, and each time he has come a third of the way.</summary>
        static async Awaitable LooksRound(StoryContext c, IPeeky he)
        {
            looksBack = false; c.OnLeave(() => looksBack = false); int looks = 0; Vector3 shaft = StoryContext.Pos("shutter_shaft"); while (Turned < ShutterDial.Full - .5f)
            {
                await c.Wait(.1f); var p = G.Player; if (Turned < ShutterDial.FirstLight + 4f || !c.Near(shaft, 3.4f)) continue; Vector3 look = Flatten(p.LookDir), into = -Out5; if (Vector3.Dot(look, into) < .35f) continue;
                float far = Mathf.Max(1.35f, 8.2f - looks * 2.7f); Vector3 at = c.Me + into * far; at.x = Mathf.Lerp(at.x, StoryContext.Pos("main_doors").x, far / 9f); if (G.World != null && !G.World.CanSee(p.EyePos, at + Vector3.up * 1.6f)) at = c.Me + into * Mathf.Min(far, 2.4f); looks++; looksBack = true;
                he.Appear(at, YawTo(at, c.Me), PeekyState.Display); he.Lethal = false; he.EyesOn = true; he.SetPose("pinned"); he.SetPose("stand", 0f); he.LookAt(p.Transform); c.Mute(.8f, .1f); G.Game?.AddPanic(12f); if (looks == 1 && G.Enemies != null && G.Enemies.TryJumpscare()) c.Sfx("sting_wrong", null, .3f); if (far < 2f) c.Sfx("peeky_breath", at + Vector3.up * 1.9f, .8f);
                await c.Until(() => Vector3.Dot(Flatten(p.LookDir), into) < .1f && Unseen(he.Transform.position, 1.5f)); he.Vanish(); c.Mute(0f, 1.2f); looksBack = false; await c.Wait(1.2f);
            }
        }

        // ---- forty-two to a hundred and forty
        static async Awaitable Cranks(StoryContext c)
        {
            // The handle is on the shaft: he takes hold of it, and as long as he turns it is the one in his hands.
            c.Beside(async b => { var on = G.World?.Prop("handle_on_shaft"); while (on) { bool turns = G.Minigames is { Active: true }; if (on.activeSelf == turns) on.SetActive(!turns); await b.Frame(); } }); c.OnLeave(() => { if (G.World?.Prop("handle_on_shaft") is { } g && g) g.SetActive(true); });
            c.Beside(async b => { float shown = -1f; while (true) { float k = Mathf.InverseLerp(ShutterDial.FirstLight, ShutterDial.Full, Turned); if (Mathf.Abs(k - shown) > .004f) { shown = k; PlanLamps.Set("gap_doors_2", k); } await b.Frame(); } });
            c.Beside(async b => { await b.Until(() => Turned >= Tired); await Quiet(b); await b.Say("c5_07_danny_01"); });
            // His tune, on a music box, behind him and never nearer. It has all the time it needs.
            c.Beside(async b => { foreach (float turn in new[] { 58f, 97f, 122f }) { await b.Until(() => Turned >= turn); G.Audio?.Jingle("box", b.S.Point("tune", b.Me - Out5 * 6.5f + Vector3.up * 1.6f, Quaternion.identity), 1); } });
            // Yellow thread. What mended his smile holds the door: whoever has it ties the handle down when his arm is tired, and does not have to be told.
            c.Beside(async b => { if (!HasIt(Kit5)) return; await b.Until(() => Turned >= Tired); var rest = new HoldMeter(2.2f, 1f); while (!rest.Tick(G.Minigames is not { Active: true } && b.Near("shutter_shaft", 2f), b.Dt)) await b.Frame(); b.Set(Tied, true); b.Sfx("cloth_move", ShaftAt, .5f, 1.4f); b.Sfx("peeky_stitch", ShaftAt, .35f, 1.2f); Thing(b, "needle_thread", ShaftAt + Vector3.up * .05f, 20f, "thread_on_handle"); });
            await c.WindShutter(ShutterDial.Full); await c.ByHand(); G.Minigames?.Cancel(); c.SfxAt("shutter_stop", "main_doors", 1f, 2.4f); c.Beside(async b => { await b.Wait(3.5f); PlanLamps.Set("lot_lamp", 0f); b.Sfx("switch_click", StoryContext.Pos("main_doors") + Out5 * 12f + Vector3.up * 4f, .3f); }); await c.Wait(1.2f);
        }

        // ---- three centimetres
        static async Awaitable ThreeCentimetres(StoryContext c)
        {
            var door = G.World?.Door("d_main"); Vector3 leaf = StoryContext.Pos("main_doors") + Vector3.up * 1.15f + Out5 * .45f; int pushes = 0; float busy = 0f; var push = c.Spot("push_doors", leaf, "c1_07_ui_05", _ =>
            {
                pushes++; busy = c.Now + 1.1f; c.Anim("push_door"); c.Sfx("door_push_bar", leaf, .9f); door?.OpenBy(.06f, .16f); /* three centimetres each */ G.Player?.Shake(.12f, .2f); c.Beside(async b => { await b.Wait(.17f); b.Sfx("keys_jingle", leaf + Out5 * .4f, .9f, .62f); b.Sfx("door_locked", leaf, .5f, .8f); await b.Wait(.3f); b.Sfx("keys_jingle", leaf + Out5 * .4f, .35f, .5f); await b.Wait(.25f); door?.Close(.35f); RedHand(b); });
            }, 0f, 2.4f, false, () => c.Now > busy); // it gives by the width of two fingers, every time
            using (c.Goal("interact", "push_doors", leaf, 1.6f)) await c.Until(() => pushes > 0); await c.Wait(1.5f); G.UI?.Toast(StoryContext.T("c1_07_note_01"), 4.5f); await c.Wait(1.3f); await c.Say("c5_07_danny_05"); if (c.Speedrun) return; await c.Until(() => pushes > 1, 4f); await c.Wait(1.2f); push.Dispose();
        }

        // ---- and now him, and us
        /// <summary>By the doors stands the dead camera, on nothing, at two metres seventy, and its light is on. The picture is hers now. He notices, and turns round.</summary>
        static async Awaitable WhoIsFilming(StoryContext c, IPeeky he)
        {
            var p = G.Player; he?.Vanish(); using var hold = c.Freeze("filming"); Vector3 stand = StoryContext.Pos("main_doors") - Out5 * .15f; float inwards = YawTo(Vector3.zero, -Out5); await c.Fade(1f, .06f); c.Sfx("cam_rec_on", stand - Out5 * 2.7f + Vector3.up * 2.7f, .9f); p.SetView(ViewMode.Third); p.Teleport(stand, inwards + 180f); c.Anim("idle", 0f); c.Held(stand, inwards, 0f, 2.7f); c.Rec(true); G.UI?.Hud(true); await c.Wait(.5f); await c.Fade(0f, .1f);
            bool dark = false; using var thumb = TouchOffers.Also(GameAction.Film); c.Beside(async b => { while (true) { await b.Frame(); if (dark || !GameInput.Down(GameAction.Film)) continue; dark = true; await b.Fade(1f, .05f); for (int i = 0; i < 2; i++) { b.Sfx("breath_in_slow", stand - Out5 * 2.6f + Vector3.up * 2.6f, .6f); await b.Wait(1f); b.Sfx("breath_out_slow", stand - Out5 * 2.6f + Vector3.up * 2.6f, .6f); await b.Wait(1f); } await b.Fade(0f, .25f); dark = false; } }); // whoever wants to stop filming gets four seconds
            await c.Wait(2.6f); if (c.NG) await c.Say("c5_07_danny_02"); await TurnsRound(c, inwards); if (!c.NG) { await c.Wait(.7f); await c.Say("c5_07_danny_02"); }
            // Nobody answers. That is not something one can press a key for.
            c.Anim("look_at_camera", .5f); await c.Wait(c.Speedrun ? 1f : 8f); await c.Say("c5_07_danny_03"); c.Sfx("breath_out_slow", stand + Vector3.up * 1.6f, .4f); G.World?.FogGlass(stand + Out5 * .55f + Vector3.up * 1.62f, .16f, .85f); await c.Wait(c.Speedrun ? .5f : 6f); await c.Until(() => !dark, 6f);
        }
        static async Awaitable TurnsRound(StoryContext c, float yaw)
        {
            var t = G.Player.Transform; float from = t.eulerAngles.y; c.Sfx("foot_shuffle", t.position, .5f); for (float s = 0f; s < 1.5f; s += c.Dt) { t.rotation = Quaternion.Euler(0f, Mathf.LerpAngle(from, yaw, Mathf.SmoothStep(0f, 1f, s / 1.5f)), 0f); await c.Frame(); } t.rotation = Quaternion.Euler(0f, yaw, 0f);
        }
    }
}
