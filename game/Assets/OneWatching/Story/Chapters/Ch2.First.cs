using System;
using System.Collections.Generic;
using UnityEngine;
namespace OneWatching
{
    // The first quarter of an hour in the dark: his phone, his bag, the only door that says no, and a kind voice in a long corridor.
    public sealed partial class Ch2
    {
        // ---- c2.01 : 900, and then one
        static void FloorSetup(StoryContext c)
        {
            Night(c, "atrium_center", early: true, live: false); c.Signal = PhoneSignal.None; var p = G.Player; if (p != null) { p.Flashlight = false; p.FlashlightAvailable = false; } c.Allow(phone: false, film: false);
            if (c.Loading && !c.NG && c.Get(DeadCamera, "") == "") c.Spawn("danny_camera", By("atrium_center", 2.1f), StoryContext.At("atrium_center").Yaw + 180f, "danny_camera", true);
            if (c.Loading) { G.UI?.Hud(true); PutBag(c); }
        }
        /// <summary>It lies where he can take it. Whoever spends the last seconds of the day at the rail of the gallery or beside a wall has it on the other side, or at his feet: behind the rail it would be out of reach for ever, and the night could not begin.</summary>
        public static Vector3 LiesBeside(Vector3 feet, Vector3 right, Vector3 ahead, Func<Vector3, bool> reaches)
        {
            foreach (var at in new[] { feet + right * 1.1f - ahead * .5f, feet - right * 1.1f - ahead * .5f, feet + ahead * 1.1f, feet - ahead * 1.1f }) if (reaches(at)) return at; return feet + ahead * .3f;
        }
        /// <summary>Nothing solid in between, neither at the height of a rail nor of a kerb, and floor under it.</summary>
        static bool Reaches(Vector3 feet, Vector3 at)
        {
            foreach (float y in new[] { .25f, .9f }) if (Physics.Linecast(feet + Vector3.up * y, at + (at - feet).normalized * .15f + Vector3.up * y, ~0, QueryTriggerInteraction.Ignore)) return false; return Physics.Raycast(at + Vector3.up * .4f, Vector3.down, .55f, ~0, QueryTriggerInteraction.Ignore);
        }
        static async Awaitable FirstPerson(StoryContext c)
        {
            var centre = StoryContext.Pos("atrium_center"); var set = c.Loading ? By("atrium_center", 1.5f, .9f) : G.Player?.Transform is { } he && he ? LiesBeside(c.Me, he.right, he.forward, at => Reaches(c.Me, at)) : c.Me + Vector3.right; Vector3 bench = set + Vector3.up * .06f; bool found = false, answered = false, asked = false; float start = c.Now;
            // A lamp cools down somewhere under the roof, slower and slower. Nothing else is there, and nothing comes.
            c.Beside(async b => { float gap = .8f; while (gap < 14f) { b.Sfx("roof_tick", StoryContext.Up("atrium_center", 8.5f) + new Vector3(b.Roll("scene", -3f, 3f), 0f, b.Roll("scene2", -2f, 2f)), .5f); await b.Wait(gap *= 1.22f); } });
            void Said(string id) { if (id == "c2_01_chat_01") answered = true; } Ev.Answered += Said; c.OnLeave(() => Ev.Answered -= Said);

            // it buzzes on the floor until he picks it up
            var phone = c.Spawn("smartphone", bench, 24f, "phone_on_floor"); var glow = phone ? phone.transform : c.S.Point("phone_on_floor", bench, Quaternion.identity); int buzz = c.Loop("phone_buzz_loop", glow, .8f, 22f); c.Beside(async b => { await b.Say("c2_01_danny_01"); await b.Wait(.5f); await b.Say("c2_01_danny_02"); });
            c.Beside(async b => { await b.Wait(6f); if (!found) b.ObjectiveAt("c2_01_obj", glow.position, "c2_01_obj_hint"); });
            c.Beside(async b => { await b.Until(() => b.Now - start > 60f); if (found || !phone) return; var from = phone.transform.position; var to = from + phone.transform.right * .34f; for (float t = 0f; t < .55f && phone; t += b.Dt) { phone.transform.position = Vector3.Lerp(from, to, t / .55f); phone.transform.Rotate(0f, 160f * b.Dt, 0f, Space.World); await b.Frame(); } b.Sfx("prop_drop", to, .8f); b.S.Progress(); });
            DeadCameraLies(c); if (G.World?.Lamp("vend_g") is { } drinks) c.LoopAt("vending_loop", drinks.Position, .32f, 15f); // the one machine that has something of its own to live on
            using (var pick = new StorySpot("phone_on_floor", () => glow.position + Vector3.up * .05f, () => StoryContext.T("ui_player_take")) { Range = 2.1f, Used = _ => found = true }.Add()) { c.OnLeave(pick.Dispose); await c.Use(pick); }
            G.Audio?.StopLoop(buzz, .05f); c.Sfx("pick_up", glow.position); G.World?.Despawn("phone_on_floor"); c.Done(); c.Allow(); var p = G.Player; if (p != null) { p.FlashlightAvailable = true; p.Battery = Mathf.Min(p.Battery, 62f); }

            // it has gone on without a camera
            c.Beside(async b => { G.UI?.Toast(StoryContext.T("c2_01_ui_lost"), 2.4f); await b.Wait(2.6f); b.Signal = PhoneSignal.Wifi; b.S.Count.Snap(900); b.Live(true); b.Rec(true); b.Sfx("phone_notify_live", null, .6f); G.UI?.Toast(StoryContext.T("c2_01_ui_back"), 3.4f); b.Viewers(1, 6.5f); await b.Wait(3.8f); G.UI?.Toast(StoryContext.T("c2_01_ui_noservice"), 2.6f); });
            if (c.Speedrun) { if (p != null && !p.Flashlight) { p.Flashlight = true; c.Sfx("flash_on", null, .7f); } c.Question("c2_01_chat_01"); await c.Say("c2_01_danny_03"); await c.Until(() => Flat(c.Me, centre) > 5f, 20f); return; }
            // his thumb finds the light by itself when he does not
            using (c.Goal("press", "Flashlight")) await c.Until(() => p == null || p.Flashlight, 5f); if (p != null && !p.Flashlight) { p.Flashlight = true; c.Sfx("flash_on", null, .7f); } await c.Wait(.35f); await c.Say("c2_01_danny_03"); c.S.Progress();
            c.Beside(async b =>
            {
                await b.Until(() => b.S.Live && b.S.Count.Shown <= 1, 14f); await b.Wait(1.4f); await Quiet(b); await b.Say("c2_01_danny_05"); await b.Wait(1.2f);
                if (b.NG) { b.Typing(3.4f); await b.Wait(6f); if (G.Game != null && G.Game.EndingSeen(Endings.Morning)) { b.Typing(6.4f, "c2_01_ngp_chat_01"); await b.Wait(8f); } } // she has begun something, and takes it back. After a morning she begins it twice
                b.Question("c2_01_chat_01"); asked = true;
                if (!await b.Until(() => answered, 23f)) { await Quiet(b); if (!answered) await b.Say("c2_01_danny_06"); await b.Wait(6f); } await b.Until(() => !b.Answering, 14f); b.Chat("c2_01_chat_02");
            });

            // breathing, learned while nothing is wrong
            await c.Wait(2.2f); G.UI?.Toast(GameInput.Expand(StoryContext.T("mg_hint_breath")), 9f); c.Beside(async b => { await b.Until(() => (G.Player?.GuidedBreath ?? 0f) != 0f); await Quiet(b); await b.Say("c2_01_danny_04"); });
            c.Beside(async b => { while (b.S.BreathSets == 0) { await b.Wait(24f); if (b.S.BreathSets == 0 && !b.S.Speaking) G.UI?.Toast(GameInput.Expand(StoryContext.T("mg_hint_breath")), 9f); } });
            await c.BreathSet(); c.S.Progress();
            // the hall is simply big. Whoever turns in circles has all the time he wants, and whoever walks off is let go
            await c.Until(() => c.Now - start > 40f && !c.S.Speaking || Flat(c.Me, centre) > 15f, 60f); await c.Until(() => asked, 40f); await c.Until(() => !c.Answering && c.S.Count.Shown <= 1, 20f); // her first question is the one thing of this scene that nobody misses
        }
        static void FloorEnd(StoryContext c)
        {
            var p = G.Player; if (p != null) { p.FlashlightAvailable = true; if (p.View != ViewMode.First) p.SetView(ViewMode.First); } c.Allow(); c.Signal = PhoneSignal.Wifi; c.S.Count.Snap(1); c.Live(true); c.Rec(true); c.S.ForgetObjective();
        }
        /// <summary>Its lens is fogged from the outside. He hangs it round his neck, or he leaves it, and then it is not there the next time.</summary>
        static void DeadCameraLies(StoryContext c)
        {
            if (c.Get(DeadCamera, "") != "") return; var go = G.World?.Prop("danny_camera"); if (!go) { if (!c.NG && !c.S.Beat.Id.StartsWith("c2.01", StringComparison.Ordinal)) c.Set(DeadCamera, "gone"); return; }
            Vector3 at = go.transform.position + Vector3.up * .12f; c.Spot("dead_camera", at, "ui_player_take", _ => { c.Sfx("pick_up", at); G.World?.Despawn("danny_camera"); c.Set(DeadCamera, "neck"); G.UI?.Toast(StoryContext.T("c2_01_ui_camera"), 3f); c.S.Progress(); c.Beside(async b => { await b.Wait(1.1f); await Quiet(b); await b.Say("c2_01_danny_07"); }); }, 0f, 2f);
            if (!c.S.Beat.Id.StartsWith("c2.01", StringComparison.Ordinal)) c.Beside(async b => { await b.Until(() => b.Get(DeadCamera, "") != "" || Flat(b.Me, at) > 11f && !InView(at, .1f)); if (b.Get(DeadCamera, "") != "") return; G.World?.Despawn("danny_camera"); b.Set(DeadCamera, "gone"); });
        }

        // ---- c2.21 : bag, bus, home
        static Layout.Anchor Bed(StoryContext c) => G.Layout != null && G.Layout.Camps.TryGetValue(c.Get(Camp, "sofa"), out var a) ? a : StoryContext.At("camp_sofa");
        /// <summary>Where he slept tonight stands his bag. The plan only knows the sofa.</summary>
        static void PutBag(StoryContext c) { if (G.Things == null || c.Get(Camp, "sofa") == "sofa" || HasIt("backpack") || G.Things.Where("backpack") != ThingAt.Hook) return; var b = Bed(c); G.Things.Place("backpack", b.Pos + b.Rot * new Vector3(.75f, 0f, .1f), b.Yaw + 20f); }
        static void BagSetup(StoryContext c)
        {
            Night(c, "atrium_center", early: true); PutBag(c); DeadCameraLies(c); var b = Bed(c); Vector3 lies = b.Pos + b.Rot * new Vector3(0f, .02f, .35f);
            Put(c, "sleeping_bag", "folded_stack", lies, b.Yaw + 90f, "his_bed", true); Put(c, "water_bottle", "cup_soda", lies + b.Rot * new Vector3(c.NG ? .55f : -.55f, 0f, .3f), b.Yaw, "his_water", true);
        }
        static async Awaitable BagBusHome(StoryContext c)
        {
            c.Objective("c2_21_ui_01", c.Get(Camp, "sofa") switch { "ballpit" => "camp_pit", "cinema" => "camp_row", _ => "camp_sofa" }, "c2_21_ui_01_hint"); if (c.First("bag_bus_home")) c.Beside(async b => { await b.Wait(.8f); await Quiet(b); await b.Say("c2_21_danny_01"); });
            var bed = PropAt("his_bed", Bed(c).Pos) + Vector3.up * .2f;
            // The corner is folded back, the way hotels do it. He explains it, and that is the end of it.
            c.Beside(async b => { await b.Until(() => b.Near(bed + Vector3.down * .2f, 4.2f) && b.Looking(bed, 24f)); await b.Wait(.5f); await Quiet(b); await b.Say("c2_21_danny_02"); await b.Wait(4f); await Quiet(b); await b.Say(b.NG ? "c2_21_danny_06" : "c2_21_danny_03"); });
            // one drinks machine at the end of the street. Now and then its light thinks about it
            c.Beside(async b => { while (true) { await b.Wait(14f, 24f); var l = G.World?.Lamp("vend_g"); if (l == null || GameInput.IdleSeconds < 8f) continue; l.On = false; b.Sfx("light_switch_far", l.Position, .5f); await b.Wait(1.1f); l.On = true; b.Sfx("light_switch_far", l.Position, .5f); } });
            await Steps(c, () => !HasIt("backpack") ? Take("backpack") : !c.Get(UpPressed, false) ? new Step("interact", "shutter_up", StoryContext.Up(NightPanels.Motor, 1.2f)) : default); if (c.Get(DeadCamera, "") == "neck") c.Set(DeadCamera, "bag");
            c.Done(); if (!c.Early && !c.Speedrun) await c.Wait(1.4f); await Quiet(c, 8f);
        }
        static void BagEnd(StoryContext c) { c.HasWith("backpack"); c.Set(UpPressed, true); if (c.Get(DeadCamera, "") == "neck") c.Set(DeadCamera, "bag"); }

        // ---- the only no of the whole building, and it gives its reason. The door works in every scene of this chapter, whenever he comes to it
        static void ExitDoor(StoryContext c)
        {
            if (G.Layout == null || !G.Layout.Has("exit_door")) return; Vector3 bar = PropAt("exit_bar", By("exit_door", 1.03f, 0f, .98f)), pane = By("exit_door", 1.15f, .46f, 1.6f), box = By("exit_door", 1.14f, -1.3f, 1.35f); float into = StoryContext.At("exit_door").Yaw; bool pushing = false; int throws = 0;
            void Try() { if (pushing) return; pushing = true; c.Beside(async b => { try { await Push(b, bar); } finally { pushing = false; } }); }
            void Door(string id) { if (id == "d_exit") Try(); } Ev.Interacted += Door; c.OnLeave(() => Ev.Interacted -= Door);
            c.Spot("push_bar", bar, "c1_07_ui_05", _ => Try(), 0f, 2.1f, false, () => !pushing);
            c.Spot("exit_sheet", pane, "ui_act_look", _ => { Sign("c2_02_note_01", 6.5f); c.Set(SheetRead, true); c.S.Progress(); }, 0f, 2.3f, false);
            Put(c, "pull_station_bagged", "timer_light", box, into + 180f, "exit_alarm", true); c.Spot("exit_alarm", box, "ui_act_look", _ => Sign("c2_02_note_02", 4.5f), 0f, 1.9f, false);
            var chair = c.Spawn("folding_chair", By("exit_door", -1.5f, 2.6f), into + 70f, "exit_chair", true); if (!chair) return;
            StorySpot s = null; bool flying = false; s = new StorySpot("exit_chair", () => chair ? chair.transform.position + Vector3.up * .6f : bar, () => StoryContext.T("ui_act_throw")) { Range = 1.9f, Once = false, NeedsHands = true, When = () => !flying && throws < 2 && chair && c.Room == "exit_lobby", Used = _ => { throws++; flying = true; c.Beside(async b => { try { await ThrowChair(b, chair, pane); } finally { flying = false; } }); } }.Add(); c.OnLeave(s.Dispose);
        }
        /// <summary>It gives five centimetres and meets a chain. He reaches through for the lock, and the door falls back. Nothing heroic: he makes a fist and goes on.</summary>
        static async Awaitable Push(StoryContext c, Vector3 bar)
        {
            var door = G.World?.Door("d_exit"); var gap = By("exit_door", 1.2f, -.86f, 1.02f); c.Sfx("door_push_bar", bar); door?.OpenBy(.05f, .2f); G.Player?.Shake(.22f, .18f); await c.Wait(.2f); c.Sfx("shutter_rattle", gap, .4f, 1.6f); c.Caption("cap_chain", gap);
            if (!c.First("exit_bar")) { await c.Wait(.8f); door?.MoveTo(0f, .3f); c.Sfx("door_latch_exit", bar, .8f); c.Set(BarPushed, true); return; }
            using (c.Freeze("chain", play: true))
            {
                float len = c.S.Speaking ? 0f : c.SayOver("c2_02_danny_02"); await c.Wait(1.3f); G.Player?.LookAt(gap, .5f); c.Anim("reach"); c.Sfx("cloth_move", gap, .6f); await c.Wait(1.5f); c.Sfx("shutter_rattle", gap, .3f, 1.9f); await c.Wait(.55f);
                door?.MoveTo(0f, .12f); c.Sfx("door_close_exit", gap, .9f); c.Hush();
                if (c.Get(Hand, "") == "") { c.Set(Hand, "open"); c.Sfx("danny_gasp", null, .9f); c.Anim("pain_on"); G.Player?.Shake(.55f, .3f); await c.Wait(.25f); Print(c, "blood_finger_tips", gap); await c.Wait(.5f); Print(c, "blood_grip", bar); Mark(c, Blood.Reduced ? "blood_drop_a" : "blood_drops_c", By("exit_door", .62f, -.5f, .004f), 40f); }
                await c.Wait(.9f); c.Anim("idle", .4f); _ = len;
            }
            c.Set(BarPushed, true); c.S.Progress();
        }
        /// <summary>Tempered glass. The chair comes back.</summary>
        static async Awaitable ThrowChair(StoryContext c, GameObject chair, Vector3 pane)
        {
            var t = chair.transform; var solid = chair.GetComponentsInChildren<Collider>(); foreach (var k in solid) k.enabled = false; Quaternion q0 = t.rotation; Vector3 from = t.position, hold = G.Player != null ? G.Player.EyePos + G.Player.LookDir * .55f + Vector3.down * .55f : from + Vector3.up; float into = StoryContext.At("exit_door").Yaw;
            c.Sfx("pick_up", from, .8f); for (float u = 0f; u < 1f && chair; u += c.Dt / .4f) { t.position = Vector3.Lerp(from, hold, u * u * (3f - 2f * u)); t.rotation = Quaternion.Slerp(q0, Quaternion.Euler(-70f, into, 0f), u); await c.Frame(); } c.Sfx("cloth_move", hold, .8f); Vector3 a = t.position, hit = pane + Vector3.down * .5f - StoryContext.At("exit_door").Forward * .35f;
            for (float u = 0f; u < 1f && chair; u += c.Dt / .24f) { t.position = Vector3.Lerp(a, hit, u) + Vector3.up * (.18f * 4f * u * (1f - u)); t.Rotate(430f * c.Dt, 0f, 0f, Space.Self); await c.Frame(); }
            c.Sfx("glass_stress", hit, .7f); c.Sfx("throw_land", hit); G.Player?.Shake(.3f, .2f); G.Enemies?.MakeNoise(hit, .7f, "player"); var down = By("exit_door", -.35f, .9f); Quaternion q1 = t.rotation, flat = Quaternion.Euler(88f, into + 35f, 0f);
            for (float u = 0f; u < 1f && chair; u += c.Dt / .5f) { t.position = Vector3.Lerp(hit, down + Vector3.up * .08f, u) + Vector3.up * (.35f * 4f * u * (1f - u)); t.rotation = Quaternion.Slerp(q1, flat, u); await c.Frame(); } if (!chair) return; t.SetPositionAndRotation(down + Vector3.up * .08f, flat); c.Sfx("prop_drop", down); foreach (var k in solid) if (k) k.enabled = true;
            if (c.First("tempered")) { await c.Wait(.5f); await Quiet(c, 5f); await c.Say("c2_02_danny_03"); }
        }

        // ---- c2.02
        static void ExitSetup(StoryContext c) { Night(c, "esc_bottom", MusicState.Unease, early: true); DeadCameraLies(c); }
        static async Awaitable ItSaysExit(StoryContext c)
        {
            c.Objective("c2_02_obj", "exit_door", "c2_02_obj_hint"); bool called = false, idleCall = false; int buzz = c.LoopAt("lamp_buzz_loop", StoryContext.Up("exit_door", 2.35f), .28f, 12f);
            // Somebody small and polite behind the grille of the toy shop. He runs on.
            c.Beside(async b => { await b.Until(() => b.Near("toys_door", 8.5f)); if (b.First("doll_calls")) Echo(b, "c2_04_doll_01"); });
            c.Beside(async b => { await b.Until(() => (G.Player?.IsRunning ?? false) || Among(b.Room, "exit_corridor exit_lobby") || !Below(b, "exit_door"), 30f); await b.Wait(.6f); await Quiet(b); if (b.First("its_an_emergency")) await b.Say("c2_02_danny_01"); });
            c.Beside(FirstSound); c.Beside(async b => { await b.Until(() => b.Room == "exit_lobby"); var l = G.World?.Lamp("exit_glow"); while (l != null) { await b.Idle(20f); float full = l.Intensity; l.Intensity = full * .45f; G.Audio?.LoopParam(buzz, .12f, .9f); await b.Until(() => GameInput.IdleSeconds < 1f); l.Intensity = full; G.Audio?.LoopParam(buzz, .28f, 1f); } });
            Dials(c, () => called = true, () => idleCall); if (c.Early) c.Set(BarPushed, true);

            Vector3 bar = PropAt("exit_bar", By("exit_door", 1.03f, 0f, .98f)), pane = By("exit_door", 1.15f, .46f, 1.6f);
            await Steps(c, () => !c.Get(BarPushed, false) ? new Step("interact", "push_bar", bar) : !c.Get(SheetRead, false) ? new Step("interact", "exit_sheet", pane) : default);
            await c.Wait(1.2f); await Quiet(c); if (c.First("chained_doors")) await c.Say("c2_02_danny_08");

            // Whom does one call. Whoever only stands there calls after a minute; whoever walks off has somebody else do it for him.
            using (c.Goal("interact", "dial", c.InFront(), 60f)) await c.Until(() => called || GameInput.IdleSeconds > 45f || !Among(c.Room, "exit_lobby exit_corridor"), 60f);
            if (!called && Among(c.Room, "exit_lobby exit_corridor")) { idleCall = true; await c.Until(() => called, 4f); } await c.Until(() => !dialling, 75f);
            if (!called)
            {
                bool wrote = false; string text = StoryContext.T("c2_02_chat_01"); void Line(string user, string said) { if (said == text) wrote = true; } Ev.ChatMessage += Line; c.OnLeave(() => Ev.ChatMessage -= Line); c.FromHer("c2_02_chat_01", 2f);
                if (await c.Until(() => wrote, 70f)) { await c.Wait(1.6f); await Quiet(c); await c.Say("c2_02_danny_07"); await c.Wait(1f); }
            }
            c.Beside(async b => { await b.Wait(1f); ShowList(b); if (b.Diff != Difficulty.Lost) { b.Sfx("phone_type", null, .5f); G.UI?.OpenPhone(PhonePage.Tasks); await b.Wait(5.5f); if (G.UI != null && G.UI.PhoneOpen) G.UI.ClosePhone(); } }); await Quiet(c); await c.Say("c2_02_danny_09"); c.Done(); await c.Wait(1.2f);
        }
        static void ExitEnd(StoryContext c) { c.Set(BarPushed, true); c.Set(SheetRead, true); if (c.Get(Hand, "") == "") c.Set(Hand, "open"); ShowList(c); }

        static bool dialling;
        /// <summary>The emergency number, then his mother, then a text to Zoe, because one does not call Zoe. The prompt is there when nothing else is under his eyes. asked: he has stood there for a minute, and calls by himself.</summary>
        static void Dials(StoryContext c, Action called, Func<bool> asked)
        {
            dialling = false; c.OnLeave(() => dialling = false); int stage = 0; bool mom = false, zoe = false; bool Here() => c.Get(BarPushed, false) && Among(c.Room, "exit_lobby exit_corridor"); bool HerTurn() => !mom && c.S.Mom.UntilVoice(c.Now) <= 1f;
            StorySpot s = null; s = new StorySpot("dial", c.InFront, () => StoryContext.T(stage == 0 ? "c2_02_ui_dial_911" : HerTurn() ? "c2_02_ui_dial_mom" : "who_zoe")) { Range = 60f, Once = false };
            s.When = () => !dialling && !c.S.Speaking && Here() && (stage == 0 || HerTurn() || !zoe) && NothingElse(s); s.Used = _ => { dialling = true; c.Beside(One); }; s.Add(); c.OnLeave(s.Dispose);
            c.Beside(async b => { await b.Until(() => asked()); if (stage == 0 && !dialling) { dialling = true; await One(b); } });
            async Awaitable One(StoryContext b)
            {
                try
                {
                    int who = stage == 0 ? 0 : HerTurn() ? 1 : 2; if (who == 0) { stage = 1; called(); } else if (who == 1) mom = true; else zoe = true; b.S.Progress();
                    if (who == 2)
                    {
                        G.Player?.LowerLight(2.4f); b.Sfx("phone_type", null, .5f); await b.Wait(1.2f); G.UI?.AddMessage("danny", "c2_02_ui_text_zoe"); await b.Wait(1.1f); b.Sfx("phone_buzz", null, .35f); G.UI?.Toast(StoryContext.T("c2_02_ui_text_failed"), 3.6f); await b.Wait(2.6f); return; // he looks at that one a second longer
                    }
                    int tone = b.Loop("phone_call_tone_loop", G.Player?.Transform, .5f, 6f); await b.Wait(who == 0 ? 2.6f : 3.4f); G.Audio?.StopLoop(tone, .05f);
                    if (who == 0) { await b.Say("c2_02_dispatch_01"); await b.Say("c2_02_danny_05"); if (b.NG) { await b.Wait(.7f); await b.Say("c2_02_ngp_dispatch"); await b.Wait(.9f); } await b.Say("c2_02_dispatch_02", .3f); await b.Say("c2_02_danny_06"); }
                    else await b.Say("mom_greet_mom_01", .25f);
                    b.Sfx("phone_hangup", null, .7f); G.UI?.Toast(StoryContext.T("c2_02_ui_call_failed"), 2.6f); await b.Wait(1.4f);
                }
                finally { dialling = false; }
            }
        }
        /// <summary>Nothing within his reach that he is looking at.</summary>
        static bool NothingElse(StorySpot mine)
        {
            var p = G.Player; if (p == null) return true; var all = Interactables.All; for (int i = 0; i < all.Count; i++) { var x = all[i]; if (ReferenceEquals(x, mine) || x.Range > 20f) continue; var d = x.Focus - p.EyePos; float m = d.magnitude; if (m < x.Range + .4f && Vector3.Angle(p.LookDir, d) < 34f && x.Enabled) return false; } return true;
        }

        /// <summary>She says it from where she sits, behind the grille or on her shelf.</summary>
        static float Echo(StoryContext c, string line)
        {
            var o = G.World?.Prop(Sits); if (!o) o = G.Things?.Object("little_echo"); var at = HasIt("little_echo") ? G.Player?.Transform : o ? o.transform : c.S.Point("echo", StoryContext.Up("toys_echo_shelf", 1.1f), Quaternion.identity); return c.S.StartLine(line, at);
        }

        /// <summary>The first sound that is not his. One moment, five versions, and all of them are far away.</summary>
        static async Awaitable FirstSound(StoryContext c)
        {
            string how = c.Version("2"); await c.Until(() => !Below(c, "exit_corridor_start")); await c.Wait(2.5f); if (!c.First("first_sound")) return; Vector3 Behind(float m) => G.Player != null ? G.Player.EyePos - new Vector3(G.Player.LookDir.x, 0f, G.Player.LookDir.z).normalized * m : c.Me;
            switch (how)
            {
                case "hide+": c.Sfx("curtain_soft", StoryContext.Up("play_stage", 2.2f), .6f); c.Caption("cap_rings", StoryContext.Up("play_stage", 2.2f)); break;
                case "hide-": await c.Until(() => G.Player != null && G.Player.IsRunning, 25f); await c.Until(() => G.Player == null || !G.Player.IsRunning, 40f); var b = Behind(11f); await c.Wait(.18f); c.Sfx("foot_echo", b, .7f); await c.Wait(.34f); c.Sfx("foot_echo", b, .55f, .96f); c.Caption("cap_step_half", b); break;
                case "look-": var h = Behind(13f); c.Sfx("peeky_hum", h, .4f); c.Caption("cap_hum_three", h); break;
                case "talk+": var d = StoryContext.Up("info_desk", 1.1f); int ring = c.LoopAt("phone_ringtone_loop", d, .5f, 60f); c.Caption("cap_phone_once", d); await c.Until(() => c.S.Speaking, 2.2f); G.Audio?.StopLoop(ring, .03f); break;
                default: var up = StoryContext.Up("food_center", .2f); up = c.Me + Vector3.ClampMagnitude(up - c.Me, 14f); c.Sfx("mannequin_scrape", up, .95f); /* from the real place nobody heard it */ c.Caption("cap_scrape", up); break;
            }
            // What he does with it is only read: behind something within six seconds, or off at a run. Whoever ran before, or simply walks on, has said nothing
            var p = G.Player; if (p == null || p.IsRunning) return; float ran = 0f; for (float t = 0f; t < 6f; t += c.Dt) { if (p.HidingIn != null || p.Cover != null) { G.Run?.Mind.Note(Habit.HIDE, true, "c2.02.first_sound"); return; } if (p.IsRunning) ran += c.Dt; await c.Frame(); } if (ran > 1.2f) G.Run?.Mind.Note(Habit.HIDE, false, "c2.02.first_sound");
        }

        // ---- c2.03 : he looks at the end of the corridor for two minutes, and is spoken to kindly meanwhile
        static void CorridorSetup(StoryContext c) { Night(c, "exit_corridor_mid", early: true); DeadCameraLies(c); G.Enemies?.CalmAll(); }
        static async Awaitable SpokenToKindly(StoryContext c)
        {
            if (c.Speedrun) { await c.Voicemail(1); await c.Until(() => !c.Near("exit_corridor_mid", 4f), 12f); c.Done(); return; } // she talks while he walks
            c.Objective("c2_03_ui_01", "info_desk", "c2_03_ui_01_hint"); bool skip = false; if (c.NG) c.Verb("skip_message", "c2_03_ngp_skip", _ => skip = true, false, () => !skip && G.UI != null && G.UI.PhoneOpen);
            // the door behind him eases shut, as fire doors do. It opens again at a touch
            c.Beside(async b => { await b.Until(() => b.Me.y > StoryContext.Pos("exit_corridor_mid").y - 1f && b.Near("exit_corridor_mid", 9f), 40f); await b.Wait(9f); var d = G.World?.Door("d_exit_lobby"); if (d != null && d.IsOpen) { d.Close(2.6f); b.Sfx("door_latch_exit", d.Position + Vector3.up, .35f); } });
            using var walk = c.Goal("goto", "info_desk", StoryContext.Pos("info_desk"), 3f);
            for (int n = 1; n <= 2; n++)
            {
                int k = n; bool heard = false; await c.Race(async b => heard = await b.Voicemail(k), async b => await b.Until(() => skip)); skip = false; await c.Wait(.8f); if (heard) await c.Say(n == 1 ? "c2_03_danny_01" : "c2_03_danny_02"); if (n == 1) await c.Wait(2.2f);
            }
            c.Done();
        }
    }
}
