using System;
using System.Collections.Generic;
using UnityEngine;
namespace OneWatching
{
    // c4.09 and c4.10: a roof, a packet of crackers, everything he has taken along and not needed. Then one bar, and a number that is smaller than he thought and larger than he deserves.
    public sealed partial class Ch4b
    {
        const string Emptied = "bag_emptied"; static Vector3 Lap(float right, float ahead, float up = .06f) => Off("roof_seat", right, ahead, up);
        static bool sits;
        /// <summary>Over the low wall: the lot, the mast, the light of a town that is somewhere else. His eyes go there by themselves whenever his hands have nothing to do.</summary>
        static void FarAway(StoryContext c, float seconds = 4f, float strength = .4f) { var seat = StoryContext.At("roof_seat"); Vector3 far = seat.Pos + seat.Rot * new Vector3(6f, 0f, 60f); c.Glance(new Vector3(far.x, seat.Pos.y + 4.4f, far.z), strength, seconds); }
        /// <summary>The packet, in his hand whenever that hand is free. It gets lighter.</summary>
        static void Packet(bool on) { if (G.Player == null || G.Things?.Def("crackers") == null) return; if (on && G.Player.Held == null) G.Player.Hold("crackers"); else if (!on && G.Player.Held == "crackers") G.Player.Hold(null); }
        /// <summary>The telephone lies beside him with its face up. By the lamp a hand's breadth away everything on his lap was white.</summary>
        static void ByThePhone(StoryContext c) { if (G.Player != null) G.Player.Flashlight = false; if (G.World?.Lamp("phone_mom") is not { } l) return; l.Color = new Color(.72f, .82f, 1f); l.On = true; l.Intensity = .14f; c.OnLeave(() => { l.Intensity = 0f; l.On = false; }); }
        static void Sits(StoryContext c, bool on) { if (G.Player == null) return; bool was = sits; sits = G.Player.ForceCrouch = on; if (!on) return; c.OnLeave(() => { sits = false; if (G.Player != null) G.Player.ForceCrouch = false; }); if (!was) c.Beside(GetsUp); }
        /// <summary>Whoever walks away from what lies on his lap stands up for it: else he would creep through the whole building, and a creeping hand opens every door only a crack.</summary>
        static async Awaitable GetsUp(StoryContext c)
        {
            Vector3 seat = c.Me; while (sits) { if (G.Player != null) { float far = Vector3.Distance(c.Me, seat); if (far > 2.4f) G.Player.ForceCrouch = false; else if (far < 1.6f) G.Player.ForceCrouch = true; } await c.Wait(.15f); }
        }

        // ---- c4.09
        static void RoofSetup(StoryContext c) { Night(c, "roof_hatch", 1, MusicState.None); c.HasWith("crackers"); c.Allow(film: false); c.Signal = PhoneSignal.None; G.Enemies?.CalmAll(); He?.Vanish(); }
        static void RoofEnd(StoryContext c)
        {
            if (G.Player != null) G.Player.ForceCrouch = false; if (G.Things?.Def("crackers") != null) G.Things.Take("crackers"); foreach (var id in new[] { "lap_bag", "lap_bank", "lap_strip", "lap_gauze", "lap_rig" }) G.World?.Despawn(id); c.Set(Emptied, true); // what he chose himself stays out
        }

        /// <summary>The other ladder leads down into the exit corridor, and its doors are shut from outside. The room says it itself: the lamps down there die, the hatch is the only light left, with the wind in it, and at the door somebody who is not him tries the handle.</summary>
        static async Awaitable WrongLadder(StoryContext c)
        {
            const string sky = "hatch_sky"; var leaf = G.World?.Door("d_exit_corr"); bool shut = false; void Free() { if (!shut) return; shut = false; if (leaf is { Locked: true }) leaf.Unlock(); } bool Down() => c.Room == "exit_corridor" && !OverTheCeiling(c); if (G.Layout == null || !G.Layout.Has("exit_corridor_start")) return; var mark = StoryContext.At("exit_corridor_start"); Vector3 foot = new(12f, mark.Pos.y, mark.Pos.z), hatch = foot + Vector3.up * 4.2f, door = mark.Pos + new Vector3(0f, 1.2f, 1.5f); c.OnLeave(() => { G.World?.RemoveLamp(sky); Free(); });
            while (true)
            {
                await c.Until(Down); if (c.Me.y < mark.Pos.y + 1f) { c.ObjectiveAt("c4_09_ui_01", hatch, "c4_09_ui_09_hint"); await c.Until(() => !Down()); continue; } // he came through the door, from the shops: only the way up
                if (leaf is { Locked: false, Openness: < .05f }) { shut = true; leaf.Lock(); } float main = G.World?.GetPower("exit_corridor", LightLayer.Main) ?? 1f, spare = G.World?.GetPower("exit_corridor", LightLayer.Emergency) ?? 0f; c.ObjectiveAt("c4_09_ui_01", hatch, "c4_09_ui_10_hint"); int wind = c.LoopAt("amb_outside", hatch, .8f, 22f); G.World?.AddLamp(sky, hatch, Vector3.down, new Color(.62f, .74f, 1f), 1.1f, 9f, 60f); await c.Wait(1.4f); c.Sfx("breaker_clunk", foot + Vector3.up * 3f, .6f); c.Power("exit_corridor", 0f, .5f); c.Power("exit_corridor", 0f, .5f, LightLayer.Emergency); bool tried = false; float t = 0f;
                while (Down()) { await c.Wait(.2f); t += .2f; if (!tried && (c.Near(door, 3.2f) || t > 6f)) { tried = true; c.Sfx("door_locked_exit", door, .9f); await c.Wait(1.3f); c.Sfx("knock", door, .8f, .8f); c.Caption("cap_knock", door); } if (t > 30f) { t = 6.2f; tried = false; } }
                Free(); G.Audio?.StopLoop(wind, .6f); G.World?.RemoveLamp(sky); c.Power("exit_corridor", main, 0f); c.Power("exit_corridor", spare, 0f, LightLayer.Emergency); c.Objective("c4_09_ui_01", "roof_seat", "c4_09_ui_09_hint");
            }
        }
        static async Awaitable Crackers(StoryContext c)
        {
            c.Beside(WrongLadder);
            c.Objective("c4_09_ui_01", "roof_seat", "c4_09_ui_09_hint"); Vector3 seat = StoryContext.Pos("roof_seat"); c.LoopAt("amb_outside", StoryContext.Up("roof_edge", 1f), .45f, 60f); bool down = false; c.FromHer("c4_09_chat_03", 5f);
            using (var here = c.Spot("roof_sit", seat + Vector3.up * .4f, "co3_04_ui_05", _ => down = true, 0f, 2.2f)) using (c.Goal("interact", "roof_sit", here.Focus, 1.6f)) { await c.Until(() => down || c.Near(seat, 6f) && Rests(c, 25f) || Rests(c, 60f)); }
            using (c.Freeze("sits_down", true)) { await c.Stroll(seat, 1f); Sits(c, true); c.Anim("sit_eat"); c.Sfx("cloth_move", seat + Vector3.up * .4f, .6f); await c.Wait(1.4f); ByThePhone(c); } FarAway(c, 6f, .5f); Packet(true); c.OnLeave(() => Packet(false)); c.S.Progress(); await c.Say("c4_09_danny_01"); await c.Wait(.6f); c.Sfx("shrink_wrap", Lap(.1f, .4f, .4f), .3f, 1.5f);
            c.Beside(async b => { for (int i = 0; i < 9; i++) { b.Sfx("eat_crunch", b.Me + Vector3.up, .45f, .97f + i % 3 * .03f); await b.Wait(11f + i * 2f); } }); c.Beside(AFigureOfSpeech); c.Beside(async b => { await b.Wait(4f); b.Question("c4_09_chat_01", 4f); });

            await c.Wait(5f); await OutOfTheBag(c); await HomeVideo(c); c.Done(); c.S.Progress();
            // For whoever goes on sitting there
            if (!c.Speedrun) using (c.Goal("wait", "roof")) { await c.Until(() => GameInput.Move.magnitude > .4f, 6f); if (GameInput.Move.magnitude <= .4f) { await Quiet(c); await c.Say("c4_09_danny_06"); await c.Wait(1.6f); await c.Say("c4_09_danny_07"); } }
            await c.Until(() => !c.Answering && c.Get("numbers_guy", false), 45f); await Quiet(c); Packet(false); Sits(c, false); c.Anim("get_up"); c.Sfx("cloth_move", c.Me + Vector3.up * .6f, .5f); await c.Wait(1.2f);
        }
        /// <summary>He says it once, whatever else happens: she keeps it.</summary>
        static async Awaitable AFigureOfSpeech(StoryContext c) { await c.Wait(9f); await c.Until(() => !c.Answering, 30f); await c.Wait(5f); await Quiet(c); await c.Say("c4_09_danny_05"); c.Set("numbers_guy", true); c.FromHer("c4_09_chat_02", 10f); }

        /// <summary>One thing after the other. Nobody has to press anything: with his hands empty he goes on by himself.</summary>
        static async Awaitable OutOfTheBag(StoryContext c)
        {
            float yaw = StoryContext.At("roof_seat").Yaw; string kept = c.Get("keepsake", "photo"); GameObject Out(string type, Vector3 at, float turn, string id, bool stays = false) => AssetCatalog.Has<GameObject>(type) ? c.Spawn(type, at, yaw + turn, id, stays) : null; Out("backpack", Lap(-.62f, .3f, .02f), 20f, "lap_bag"); c.Sfx("bag_drop", Lap(-.62f, .3f), .5f); Vector3 bag = Lap(-.55f, .32f, .3f), hand = Lap(.05f, .55f, .35f);
            async Awaitable Next(string id, string prompt, Action does, float quiet = 1.5f)
            {
                bool now = false; using (var s = c.Spot(id, bag, prompt, _ => now = true, 0f, 2f)) using (c.Goal("interact", id, bag, 1.6f)) { float t0 = c.Now; await c.Until(() => now || c.Now - t0 > 3f && GameInput.IdleSeconds > 11f); } Packet(false); c.Sfx("bag_in", bag, .5f); c.Anim("desk_reach"); await c.Wait(.5f); does(); c.S.Progress(); await c.Wait(quiet); Packet(true); c.Anim("sit_eat"); FarAway(c); await Quiet(c);
            }
            await Next("lap_1", "c4_09_ui_03", () => { Out("power_bank", Lap(.3f, .5f), 12f, "lap_bank"); c.Sfx("put_down", Lap(.3f, .5f), .5f); G.UI?.Toast(StoryContext.T("c4_09_ui_03"), 4f); }, 4f);
            await Next("lap_2", "c4_09_ui_04", () => { Out("photo_strip", Lap(.1f, .62f), -8f, "lap_strip"); c.Sfx("paper_slide", hand, .6f); c.Anim("look_at_photo"); c.Glance(Lap(.1f, .62f), .3f, 2.5f); }, 1.6f); await c.Say("c4_09_danny_02"); await c.Wait(1.2f);
            if (!(G.Settings?.On(Cfg.ReduceSensitive) ?? false) && (Has("gauze") || c.Get("hand", "") != "")) await Next("lap_3", "c4_09_ui_06", () => { Out(AssetCatalog.Has<GameObject>("gauze") ? "gauze" : "bandage_roll", Lap(-.32f, .46f), 0f, "lap_gauze"); c.Beside(async b => { await b.Wait(1.1f); G.World?.Despawn("lap_gauze"); b.Sfx("bag_in", bag, .5f); }); }, 2.2f); // it goes to the very bottom, and he says nothing
            await Next("lap_4", "c4_09_ui_07", () => { Out("auto_follow_rig", Lap(.42f, .28f), 35f, "lap_rig"); if (c.NG) { c.Sfx("cloth_move", hand, .4f); return; } c.Sfx("shrink_wrap", hand, .7f); c.Beside(async b => { await b.Wait(1.5f); b.Sfx("shrink_wrap", hand, .5f, .92f); }); }, 3.2f);
            await Next("lap_5", "story_ui_take_doll", () => { string thing = kept switch { "cards" => "bedroom_cards", "plush" => "plush_bear", _ => "photo_mom" }; if (!G.World?.Prop("kept_thing")) Out(thing, Lap(-.2f, .75f), kept == "plush" ? 0f : 160f, "kept_thing", true); c.Sfx("put_down", Lap(-.2f, .75f), .4f); }, 2f); if (kept == "cards") await c.Say("c4_09_danny_08");

            // The clock on the telephone. It has said the same thing for a while.
            for (int look = 0; look < 2; look++) { await Next("lap_clock_" + look, "story_ui_open_phone", () => { c.Sfx("phone_unlock", hand, .5f); c.Anim("check_phone"); G.UI?.Toast(StoryContext.T("c4_09_ui_08"), 3f); }, 2.6f); if (look == 1) await c.Say("c4_09_danny_04"); }
        }

        /// <summary>The trick from 2004. A palm over the lens, and a boy who is very busy, and a man on the gravel who knows every sound of it.</summary>
        static async Awaitable HomeVideo(StoryContext c)
        {
            Packet(false); var phone = c.S.Point("home_video", Lap(.05f, .5f, .45f), Quaternion.identity); c.Glance(phone.position, .35f, 5f); c.Sfx("vhs_play", phone.position, .4f); int tape = c.LoopAt("vhs_run_loop", phone.position, .22f, 6f); await c.Wait(1f); async Awaitable Line(string id) { float len = c.S.StartLine(id, phone); await c.Wait(Mathf.Max(len, .8f)); }
            await Quiet(c); await Line("c4_92_danny_04"); await Line("c4_92_danny_05"); await c.Wait(.3f); c.Sfx("cloth_move", phone.position, .5f, .8f); await Line("c4_92_crowd_05"); string[] busy = { "prop_drop", "cloth_move", "coin_land", "put_down", "toy_rattle", "cloth_move" }; for (int i = 0; i < busy.Length; i++) { c.Sfx(busy[i], phone.position, .28f, 1.1f); await c.Wait(1.1f + i % 3 * .5f); }
            G.Audio?.StopLoop(tape, .1f); c.Sfx("vhs_rewind_stop", phone.position, .3f); c.Set("palm_seen", true); Packet(true); FarAway(c, 5f); await c.Wait(2.5f);
        }

        // ---- c4.10
        static void SignalSetup(StoryContext c) { Night(c, "roof_seat", 1, MusicState.None); c.Allow(film: false); c.Signal = PhoneSignal.None; He?.Vanish(); }
        /// <summary>The phone lights his face: cold, and warm as long as it is she.</summary>
        static async Awaitable HisFace(StoryContext c, Func<bool> she)
        {
            if (G.World?.Lamp("phone_mom") is not { } l) return; Color cold = new(.65f, .79f, 1f), warm = l.Color; float k = 0f, was = -1f;
            while (true) { k = Mathf.MoveTowards(k, she() ? 1f : 0f, c.Dt / 1.5f); if (k != was) l.Color = Color.Lerp(cold, warm, was = k); await c.Frame(); }
        }
        static void SignalEnd(StoryContext c) { G.UI?.ClosePhone(); if (G.Player != null) G.Player.ForceCrouch = false; c.Signal = PhoneSignal.WifiCalling; if (c.Diff != Difficulty.Lost) c.HandList("c4_10_ui_19"); }

        static async Awaitable UniqueViewers(StoryContext c)
        {
            c.Objective("c4_10_ui_01", "roof_signal", "c4_10_ui_01_hint"); c.LoopAt("amb_outside", StoryContext.Up("roof_edge", 1f), .45f, 60f);
            if (!c.Speedrun)
            {
                using (c.Goal("goto", "roof_signal", StoryContext.Pos("roof_signal"), 1.6f)) await c.Until(() => c.Near("roof_signal", 3f) || Rests(c, 60f)); bool found = false;
                if (c.Near("roof_signal", 4f)) await c.Race(async b => { while (!(await b.PlayOnce(MinigameKind.Signal, "roof_signal", more: a => a.Code = "phone")).Ok) await b.Wait(.6f); found = true; }, async b => await b.Until(() => Rests(c, 60f))); if (!found) c.Sfx("phone_notify", null, .4f); // then it comes to him
            }
            c.Signal = PhoneSignal.OneBar; c.Done(); c.S.Progress(); await Quiet(c); await c.Say("c4_10_danny_01"); await c.Wait(.8f); c.Sfx("phone_message_in", null, .7f); G.UI?.AddMessage(StoryContext.T("who_zoe"), "c4_10_zoe_01"); G.UI?.Toast(StoryContext.T("c4_10_zoe_01"), 4f); await c.Wait(c.Speedrun ? .6f : 3.4f);

            bool she = !c.Speedrun; c.Beside(b => HisFace(b, () => she)); G.UI?.Toast(StoryContext.T("c4_10_ui_02"), 3f); if (c.Speedrun) await c.Voicemail(5, play: false); else { await c.Voicemail(5); she = false; await c.Wait(2f); }
            // The page he has refreshed since April. Eleven, and one
            G.UI?.OpenPhone(PhonePage.Analytics); float t0 = c.Now; using (c.Goal("wait", "numbers")) await c.Until(() => G.UI == null || !G.UI.PhoneOpen || c.Now - t0 > (c.Speedrun ? 3f : 16f) && GameInput.IdleSeconds > 5f || c.Now - t0 > 60f); G.UI?.ClosePhone(); await c.Wait(c.Speedrun ? .2f : 2.4f); c.S.Progress();

            if (c.Speedrun) await c.LateWhileWalking(); she = true; await c.NightText("c4_10_mom_01", "me:c4_10_danny_02", "c4_10_mom_02", "me:c4_10_danny_03", "c4_10_mom_03", "c4_10_mom_04"); she = false; G.UI?.ClosePhone();
            // It stands there. The bar goes, and in its place there is a small handset
            await c.Wait(c.Speedrun ? .3f : 3f); c.Signal = PhoneSignal.WifiCalling; c.Sfx("phone_line_noise", null, .25f); G.UI?.Toast(StoryContext.T("c4_10_ui_18"), 5f); await c.Wait(c.Speedrun ? .3f : 5f); if (!c.Speedrun && !c.Counted(NightCounters.Answers, "c4.09")) { await Quiet(c); await c.Say("c4_10_danny_04"); }
            if (c.Diff != Difficulty.Lost) c.HandList("c4_10_ui_19"); if (c.Speedrun) return;

            // He sits until the sky turns grey
            using (c.Freeze("until_grey")) { Sits(c, true); c.Anim("sit"); c.Sfx("cloth_move", c.Me + Vector3.up * .4f, .5f); FarAway(c, 7f, .5f); await c.Wait(5f); await c.Fade(1f, 3f); if (G.World?.Lamp("sky") is { } sky) sky.Intensity = 1f; /* an hour: the town has gone out of the clouds, and the edge is grey */ await c.Wait(2.2f); FarAway(c, 7f, .6f); await c.Fade(0f, 3f); await c.Wait(2.5f); Sits(c, false); c.Anim("get_up"); await c.Wait(1.2f); }
        }
    }
}
