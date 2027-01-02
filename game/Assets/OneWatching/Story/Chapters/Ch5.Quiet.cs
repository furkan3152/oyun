using System;
using UnityEngine;
namespace OneWatching
{
    // c5.04. Three minutes after the loudest part of the night. A flame leans aside, as if somebody had sat down.
    public sealed partial class Ch5
    {
        static readonly Vector3 candleUp = Vector3.up * .24f; static Vector3 CandleAt => PropAt("candle_n", StoryContext.Up("chapel_candles", .7f)); static Vector3 NorthDoor => By("chapel_center", 0f, -8f, 1f); static GameObject CandleN => G.World?.Prop("candle_n");
        static bool InChapel(StoryContext c) => Among(c.Room, "chapel");

        static void QuietSetup(StoryContext c)
        {
            Night(c, "chapel_center", LightPreset.Blackout, MusicState.Chapel); Hole(c); ChairsDown(); Stripped(c); G.Enemies?.Peeky?.Vanish(); if (c.Loading) { c.Dial(ShutterDial.FirstLight, false, ShutterDial.FirstLight); HandleOnShaft(c); }
            c.Set(Borrowed, ""); if (CandleN is { } n && n) { n.SetActive(true); if (Flame(n) is { } f) f.SetActive(true); Lean(n, 0f, Vector3.forward); } if (c.NG && Flame(G.World?.Prop("candle_2")) is { } two) two.SetActive(true); if (c.Get(Ch3.AngelOpen, false)) Ch3.Angel(c);
            // Yellow fur on the stone. There is wax on it, old wax and new: it was not the first time that he has knelt here.
            Thing(c, "fur_tuft", By("chapel_candles", 1.05f, 1.2f, .01f), 40f, "fallen_fur"); Thing(c, "candle", By("chapel_candles", 1.2f, 1.35f, -.02f), 12f, "fallen_wax"); if (Flame(G.World?.Prop("fallen_wax")) is { } dead) dead.SetActive(false);
            Thing(c, "pew_broken", By("chapel_center", .4f, -7.1f), 76f, "fallen_pew"); Thing(c, "blood_palm", By("chapel_center", .35f, -.4f, .008f), 24f, "blood_got_up"); if (G.World?.Door("d_chapel_n") is { } north) north.Open(0f);
        }
        static void QuietEnd(StoryContext c) { c.Set(Ch3.AngelOpen, true); if (Comes(c)) c.Viewers(0); c.Mute(0f, 1f); c.Done(); }

        static async Awaitable Quietly(StoryContext c)
        {
            var p = G.Player; if (p == null) return; Vector3 up = c.Me + Vector3.up * 5.4f + Vector3.back * .6f; bool sat = false, took = false, leaning = false, before = false, may = false; var flameAt = CandleAt + candleUp; c.OnLeave(() => { if (G.Player != null) G.Player.ForceCrouch = false; }); int ringing = c.Loop("tinnitus_loop", p.Transform, .5f, 5f); c.Mute(.75f, 0f);
            if (c.Speedrun) { G.Audio?.StopLoop(ringing, 3f); c.Beside(b => b.Fade(0f, .6f)); await c.Say("c5_04_danny_01"); } // he is on his feet before he knows that he fell
            else using (c.Freeze("lying"))
            {
                const string hole = "hole_light"; G.World?.AddLamp(hole, up + Vector3.down * 1.1f, Vector3.down, new Color(.55f, .68f, 1f), .3f, 5.5f); void Dark() => G.World?.RemoveLamp(hole); c.OnLeave(Dark); c.Beside(async b => { await b.Wait(13f); for (float k = 1f; k > 0f; k -= b.Dt / 6f) { if (G.World?.Lamp(hole) is { } l) l.Intensity = .3f * k; await b.Frame(); } Dark(); }); // the moon comes through the hole he fell through, and goes
                p.ForceCrouch = true; p.LookAt(up, .01f); c.Beside(b => b.Fade(0f, 3.2f)); await c.Wait(2.2f); c.Sfx("glass_break_small", c.Me + new Vector3(.8f, .4f, .6f), .5f); await c.Wait(1.6f); c.Sfx("danny_breath", p.EyePos, .7f); await c.Wait(1.2f); c.Mute(.3f, 4f); c.Beside(async b => { for (float t = 0f; t < 9f; t += b.Dt) { G.Audio?.LoopParam(ringing, .5f * (1f - t / 9f), 1f); await b.Frame(); } G.Audio?.StopLoop(ringing, .4f); });
                await c.Say("c5_04_danny_01"); c.Sfx("cloth_move", c.Me + Vector3.up * .4f, .6f); p.LookAt(CandleAt, 1.6f); p.ForceCrouch = false; await c.Wait(1.3f);
            }
            c.Mute(0f, 6f); c.Objective("c5_04_ui_01", null, "c5_04_ui_02_hint"); if (!c.Get(Ch3.AngelOpen, false)) c.Beside(HerHands);
            // Is anybody there? Either a number says no, and the reason is a car that is being started; or it says one, and he tells her once more that all is well.
            c.Beside(async b =>
            {
                await b.Wait(2.5f); if (Comes(b)) { b.Viewers(0, 1.2f); await b.Wait(3.2f); await b.Say("c5_04_danny_02"); return; }
                b.FromHer("c5_04_chat_01"); await b.Wait(5f); await Quiet(b); await b.Say("c5_04_danny_03");
            });

            // The flame: it stands, it lies down for somebody, it stands. Then air comes from the north.
            Vector3 beside = By("chapel_candles", -1.6f, .4f); async Awaitable Bend(StoryContext b, float k, Vector3 to, float seconds) { for (float t = 0f; t < seconds && !took; t += b.Dt) { float s = t / seconds; Lean(CandleN, k * Mathf.Sin(s * Mathf.PI) * (1f + .12f * Mathf.Sin(s * 31f)), to); await b.Frame(); } if (!took) Lean(CandleN, 0f, to); }
            c.Beside(async b =>
            {
                // his hand is on its way already, and somebody is quicker: cloth, low, on the other side of the candles, and the flame lies down for a breath as it does when one sits down beside it. Only then it is free
                await b.Until(() => sat || (before = Flat(flameAt, b.Me) < 2.5f && InView(flameAt)) || b.S.BeatTime > 45f); if (sat || before) { if (sat) await b.Wait(1.6f); else { b.Mute(.5f, .6f); await b.Wait(.7f); } b.Sfx("cloth_move", beside + Vector3.up * .5f, .14f); await Bend(b, .55f, flameAt - beside, before ? 3.4f : 2.4f); if (before) b.Mute(0f, 3f); await b.Wait(before ? 1.1f : 2f); } may = leaning = true;
                while (!took) { b.Sfx("far_creak", NorthDoor, .16f); await Bend(b, .72f, NorthDoor - flameAt, 4.2f); await b.Until(() => took || GameInput.IdleSeconds > 58f, 7f); }
            });
            c.Beside(async b => { await b.Until(() => sat || leaning); var see = new HoldMeter(.8f, 1f); while (!see.Tick(b.Looking(flameAt, 17f) && Flat(flameAt, b.Me) < 7f && InView(flameAt), b.Dt)) { if (took) return; await b.Frame(); } await Quiet(b); if (b.First("c5_04_danny_04")) await b.Say("c5_04_danny_04"); });
            var pew = By("chapel_center", -1.05f, .85f); var sit = c.Spot("sit_again", pew + Vector3.up * .5f, "c3_05_choice_sit", _ => c.Beside(async b => { await SitsDown(b, pew, () => sat = true); }), 0f, 1.8f); c.Beside(async b => { while (!await b.Idle(34f, 5f)) if (sat || took) return; if (sat || took || !InChapel(b) || Bot) return; sit.Dispose(); await SitsDown(b, pew, () => sat = true); }); // whoever does nothing sits down where he sat before
            var take = c.Spot("take_candle", flameAt, "c3_10_ui_01", _ => c.Beside(async b => { took = true; await b.Say("c5_04_danny_05"); }), 0f, 2.1f, true, () => may); await c.Frame(); using (c.Goal("goto", "chapel_candles", flameAt, 2f)) await c.Until(() => may || Out(c), 75f);

            using (c.Goal("interact", "take_candle", flameAt, 1.5f)) await c.Until(() => took || Out(c), 75f); if (took) { c.Sfx("item_pick", flameAt, .4f); InHisHand(c); c.S.Progress(); }
            // He may also leave without it. Somebody who has taken nothing owes nothing.
            while (!Out(c)) { using (c.Goal("goto", "studio_door", StoryContext.Pos("studio_door"), 2f)) await c.Until(() => Out(c) || took && c.Get(Borrowed, "") == "", 6f); if (took && c.Get(Borrowed, "") == "") { c.Sfx("item_pick", flameAt, .4f); InHisHand(c); } } c.Done();
        }
        static bool Out(StoryContext c) => c.Me.y < GlassMiddle.y - 3f && (Among(c.Room, "svc_n studio_1996") || c.Near("studio_door", 3f));
        /// <summary>Her hands come down slowly, as one lowers them for somebody who has stopped crying. Under them the stone is smooth.</summary>
        static async Awaitable HerHands(StoryContext c)
        {
            var stone = G.World?.Prop("angel"); if (!stone) return; Vector3 face = stone.transform.position + Vector3.up * 1.7f; var p = G.Player; await c.Wait(3f); await c.Until(() => InChapel(c) && !InView(face) && (p.LookDir.y > .3f || c.S.BeatTime > 20f)); c.Set(Ch3.AngelOpen, true); Ch3.Angel(c); c.Sfx("stone_slide", face, .16f, .7f);
        }
        static async Awaitable SitsDown(StoryContext c, Vector3 pew, Action sits)
        {
            var p = G.Player; using (c.Freeze("pew", true)) { await c.Stroll(pew, 1f); c.Sfx("cloth_move", c.Me + Vector3.up * .6f, .6f); p.ForceCrouch = true; c.Anim("sit_desk"); p.LookAt(CandleAt + candleUp, 1.4f); await c.Wait(1.6f); sits(); await c.Wait(c.Speedrun ? .5f : 6f); G.Game?.AddPanic(-45f); G.Game?.AddSanity(6f, "story:c5.04"); }
            await c.Until(() => GameInput.Move.sqrMagnitude > .04f || Bot, 90f); p.ForceCrouch = false; c.Anim("idle"); c.Sfx("cloth_move", c.Me + Vector3.up * .8f, .5f);
        }
        /// <summary>The candle leaves its place and goes with him.</summary>
        static void InHisHand(StoryContext c)
        {
            c.Set(Borrowed, "hand"); PlaceIsEmpty(c); Carries(c);
        }
        /// <summary>Where the N burned stands nothing now, and it is a little darker there.</summary>
        static void PlaceIsEmpty(StoryContext c) { if (c.Get(Borrowed, "") == "") return; PlanLamps.Set("candle_n", 0f); if (CandleN is not { } n || !n) return; n.SetActive(false); c.OnLeave(() => { if (n) n.SetActive(true); }); }
        static void Carries(StoryContext c) { var g = G.World?.Prop("borrowed_candle"); if (!g && AssetCatalog.Has<GameObject>("candle_n")) g = Thing(c, "candle_n", c.Me + Vector3.up, 0f, "borrowed_candle"); if (!g) return; if (Flame(g) is { } f) f.SetActive(true); G.Player?.Carry(g); if (G.Player != null) G.Player.Flashlight = false; ByItsLight(c); }
        /// <summary>As long as he carries the flame it is his lamp: a small warm room that goes with him, and no beam. The torch can still be lit by hand.</summary>
        static void ByItsLight(StoryContext c) => c.Beside(async b => { bool on = false; b.OnLeave(() => PlanLamps.Set("candle_hand", 0f)); while (true) { bool has = G.Player?.Carried is { } g && g && g.name == "borrowed_candle"; if (has || on) PlanLamps.Set("candle_hand", has ? 1f + .1f * Mathf.Sin(b.Now * 11f) * Mathf.Sin(b.Now * 3.7f) : 0f); on = has; await b.Frame(); } });
    }
}
