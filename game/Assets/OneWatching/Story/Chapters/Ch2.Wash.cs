using System;
using UnityEngine;
namespace OneWatching
{
    // c2.22. A small room with a light, water, a bolt. A frightened man runs to such a room and is right to. Somebody comes in and turns off the tap.
    public sealed partial class Ch2
    {
        const string Toilets = "restrooms wc_g_women wc_g_men wc_g_access janitor_g", Sensor = "sensor_wc_g", Room = "wc_g_women";
        static bool InToilets(StoryContext c) => Among(c.Room, Toilets);
        static Vector3 Tap => By("wc_w_basin", .86f, .1f, .98f); static Vector3 Basin => By("wc_w_basin", .7f, -.15f, .905f);
        /** before the basins, where whoever looks out under the door of the cubicle sees the floor */ static Vector3 InTheGap => By("wc_w_basin", .1f, 1.15f);
        static Vector3 Stall(float nearer = 0f) => By("wc_w_stall", -.35f + nearer, -.89f);

        /// <summary>The roll of gauze is not there before somebody has laid it out for him. Whoever has run past here finds it later on the charging bench.</summary>
        static void Gauze(StoryContext c)
        {
            if (G.Things?.Def("gauze") == null) return; var o = G.Things.Object("gauze"); if (o && !HasIt("gauze") && !c.Get("gauze_out", false)) { o.SetActive(false); c.OnLeave(() => { if (o) o.SetActive(true); }); }
            void Got(string id, string what) { if (id != "gauze" || what != "given" || c.Get(Hand, "") != "open") return; c.Set(Hand, "bandaged"); c.Sfx("cloth_move", null, .7f); c.S.Progress(); c.Beside(async b => { await b.Wait(.9f); b.Sfx("cloth_move", null, .5f, .9f); }); }
            Ev.ThingChanged += Got; c.OnLeave(() => Ev.ThingChanged -= Got);
        }
        static void GauzeLies(StoryContext c, Vector3 at, float yaw) { if (G.Things?.Def("gauze") == null || HasIt("gauze")) return; c.Set("gauze_out", true); var o = G.Things.Object("gauze"); if (o) o.SetActive(true); G.Things.Place("gauze", at, yaw); c.Spawn("plaster", at + new Vector3(.13f, 0f, .05f), yaw + 40f, "his_plaster", true); }

        static void WashSetup(StoryContext c) { Night(c, "wc_lobby"); if (G.Enemies?.Peeky is { } p && p.State != PeekyState.Dormant && !(p.Transform && InView(p.Transform.position + Vector3.up * 1.6f))) p.Vanish(); if (c.NG && !c.Get(Washed, false)) FoldedTowel(c); }
        static async Awaitable SmallRoom(StoryContext c)
        {
            if (G.Enemies?.Peeky is { Transform: { } } late && late.State != PeekyState.Dormant) c.Beside(async b => { await b.Until(() => !InView(late.Transform.position + Vector3.up * 1.6f) || InToilets(b)); if (!InToilets(b)) late.Vanish(); }); // he has gone back to his street
            if (c.Early) return; c.Objective("c2_22_ui_01", "wc_lobby", "c2_22_ui_01_hint");
            // Nobody is made to wash his hands. Whoever is upstairs already has gone past.
            using (c.Goal("goto", "wc_w_basin", StoryContext.Pos("wc_w_basin"), 1.4f)) await c.Until(() => InToilets(c) || Among(c.Room, "concourse_f playhouse arcade cinema_foyer food_court stairs_g stairs_f svc_f_n"));
            if (InToilets(c)) await Wash(c); c.Done(); await Quiet(c, 6f);
        }
        static void WashEnd(StoryContext c)
        {
            if (G.Enemies?.Peeky is { } p && p.State != PeekyState.Dormant && !InToilets(c)) p.Vanish(); GauzeWaits(c);
        }
        static void GauzeWaits(StoryContext c)
        {
            if (G.Things?.Def("gauze") == null || HasIt("gauze") || c.Get(Hand, "") == "bandaged") return; var o = G.Things.Object("gauze"); if (o) o.SetActive(true);
            var b = By("bench_charge", .42f, -.5f, .47f); c.Set("gauze_out", true); G.Things.Hook("gauze", "bench_charge"); G.Things.Place("gauze", b, StoryContext.At("bench_charge").Yaw); // he will sit there sooner or later
        }
        /// <summary>In the scenes after it: the first time he comes to these toilets, if he has not been here.</summary>
        static void WashLater(StoryContext c)
        {
            if (c.Get(Washed, false)) return; c.Beside(async b => { while (!b.Get(Washed, false)) { await b.Until(() => InToilets(b) && !watching && (G.Enemies == null || !G.Enemies.AnyoneHunting && G.Enemies.Peeky is not { State: not PeekyState.Dormant })); await Wash(b); await b.Until(() => !InToilets(b)); if (b.Get(Washed, false)) GauzeWaits(b); } });
        }
        static void FoldedTowel(StoryContext c) => Put(c, "towel_folded", "note_1", Basin, StoryContext.At("wc_w_stall").Yaw + 45f, "his_towel", true);

        static async Awaitable Wash(StoryContext c)
        {
            var sensor = G.World?.Switch(Sensor); bool In() => c.Room == Room || G.Player?.HidingIn == "hide_stall_w"; Vector3 door = By("wc_w_basin", -1.5f, -1f, 1.1f), tap = Tap; int water = -1; bool runs = false, washed = false, heard = false;
            c.OnLeave(() => { if (sensor != null) sensor.Works = true; }); void Water(bool on) { if (runs == on) return; runs = on; if (on) { water = c.LoopAt(Sound("tap_loop", "fountain_loop"), tap, .45f, 14f); } else G.Audio?.StopLoop(water, .15f); }
            c.Beside(async b => { await b.Wait(.7f); if (b.First("sensor_card")) Sign("c2_22_note_01", 3.5f); });
            using (c.Goal("goto", "wc_w_basin", StoryContext.Pos("wc_w_basin"), 1.4f)) await c.Until(() => In() || !InToilets(c)); if (!In()) return; await c.Wait(1.2f); await Quiet(c, 5f); if (c.First("small_room")) await c.Say("c2_22_danny_01");
            if (c.NG && G.World?.Prop("his_towel")) c.Beside(async b => { var t = Basin; await b.Until(() => b.Looking(t, 16f) && b.Near(t + Vector3.down * .9f, 2.4f)); await Quiet(b); if (b.First("already_folded")) await b.Say("c2_22_danny_05"); });

            // 1. Cold water over the open palm. The bag stands beside him, and the mirror is a mirror.
            float t0 = c.Now; StorySpot wash = null; wash = c.Spot("tap", tap, "ui_act_interact", _ =>
            {
                if (washed) { c.Sfx("valve_squeak", tap, .5f); Water(!runs); return; } washed = true; c.Beside(async b =>
                {
                    using (b.Freeze("wash", true)) { b.Spawn("backpack", By("wc_w_basin", .1f, -.75f), StoryContext.At("wc_w_basin").Yaw + 25f, "bag_at_basin"); b.Sfx("bag_drop", b.Me, .5f); G.Player?.LookAt(tap + Vector3.down * .1f, .6f); await b.Wait(.6f); b.Sfx("valve_squeak", tap, .6f); Water(true); b.Anim("reach"); await b.Wait(.8f); b.Sfx("danny_shiver", null, .7f); if (b.Get(Hand, "") == "open") b.Anim("pain_on"); if (b.Get(Hand, "") == "open") b.Spawn("blood_basin_run", tap + Vector3.down * .12f, StoryContext.At("wc_w_basin").Yaw + 180f, "basin_run"); await b.Wait(2.6f); G.Player?.LookAt(tap + StoryContext.At("wc_w_basin").Forward * .3f + Vector3.up * .55f, .9f); await b.Wait(2.4f); b.Anim("idle", .4f); }
                });
            }, 0f, 1.7f, false, () => c.Room == Room); using (c.Goal("interact", "tap", tap, 1.5f)) await c.Until(() => washed || !In() || c.Now - t0 > 50f); if (!In() && !washed) return; await c.Until(() => !In() && !c.S.Speaking || c.Now - t0 > (c.Speedrun ? 6f : 38f), 60f);

            // 2. One scrape in the lobby
            if (In()) { var lobby = StoryContext.Pos("wc_lobby"); c.Sfx("mannequin_scrape", lobby, .7f); c.Caption("cap_scrape", lobby + Vector3.up); heard = true; using (c.Goal("hide", "hide_stall_w", StoryContext.Pos("hide_stall_w"), 1.2f)) await c.Until(() => G.Player?.HidingIn != null || !In(), 26f); }
            c.Set(Washed, true); if (!heard || !InToilets(c)) { Water(false); WipeMarks(c, at => !InView(at)); return; }
            if (G.Player?.HidingIn == "hide_stall_w") { guest = true; string free = c.Get("occupied_at", ""); try { await Visitor(c, sensor, door, () => runs, Water); await c.Until(() => G.Player?.HidingIn != "hide_stall_w"); } finally { guest = false; if (free == "" && c.Get("occupied_at", "") == "hide_stall_w") { c.Set("done.c2.95_occupied", false); c.Set("occupied_at", ""); HidePlaces.Mark("hide_stall_w", false); } } } else await DoorAjar(c, door); // the 75 seconds of c2.95 are not counted while somebody stands in front of the cubicle
            if (!InView(tap)) G.World?.Despawn("basin_run"); WipeMarks(c, at => !InView(at)); var bar = PropAt("exit_bar", By("exit_door", 1.03f, 0f, .98f)); if (c.Get(Hand, "") != "") Mark(c, "blood_wiped_print", bar + Vector3.up * .04f, StoryContext.At("exit_door").Yaw + 180f); // all but one, up there, where the cloth has only smeared it
            if (In() && c.Get("gauze_out", false) && !HasIt("gauze")) { using var g = c.Goal("interact", "gauze", G.Things?.Object("gauze") is { } o && o ? o.transform.position : Basin, 1.5f); await c.Until(() => HasIt("gauze") || !InToilets(c), 60f); }
            using (c.Goal("goto", "wc_lobby", StoryContext.Pos("wc_lobby"), 1.5f)) await c.Until(() => c.Room != Room); Water(false); G.World?.Despawn("bag_at_basin");
        }

        /// <summary>He is in the cubicle, his feet are up, the water runs. Steps three to seven.</summary>
        static async Awaitable Visitor(StoryContext c, ISwitch lamp, Vector3 door, Func<bool> runs, Action<bool> water)
        {
            var p = G.Enemies?.Peeky; var leaf = G.World?.Door("d_wc_w"); bool Hid() => G.Player?.HidingIn != null; bool mine = false; void Lit(string id, bool on, string who) { if (id == Sensor && on && who == "player") mine = true; } Ev.SwitchChanged += Lit; c.OnLeave(() => Ev.SwitchChanged -= Lit); int cared = 0; void Did(string what) { if (what == "cared") cared++; } Ev.PeekyDid += Did; c.OnLeave(() => Ev.PeekyDid -= Did);
            // 3. Nobody is moving, says the lamp. He looks under the door: that gap is the whole scene, and the door itself is a black board
            c.Beside(async b => { await b.Wait(2.6f); if (Hid() && G.Player != null) { G.Player.LeanOut = true; await b.Wait(.7f); /* from down there, not from where his eyes were */ if (Hid()) G.Player.LookAt(InTheGap + Vector3.up * .16f, .9f); } }); await c.Until(() => lamp is not { On: true } || !Hid(), c.Speedrun ? 6f : 24f); if (lamp is { On: true }) lamp.Off(); c.Caption("c2_22_cap_01", StoryContext.Up("wc_w_basin", 2.6f)); await c.Wait(1.4f); if (!Hid()) { await DoorAjar(c, door); return; } await c.Say("c2_22_danny_02"); await c.Until(() => !Hid(), 7f); if (!Hid() || p == null) { await DoorAjar(c, door); return; }

            // 4. The lamp comes on. He has not moved
            var from = StoryContext.Pos("wc_lobby"); p.Appear(from, YawTo(from, door), PeekyState.Display); p.Lethal = false; p.EyesOn = false; p.SpeedScale = .62f; leaf?.Open(1.2f); c.Sfx("door_creak_slow", door, .3f); p.LeadTo(InTheGap); mine = false;
            await c.Until(() => lamp is not { Works: true } || lamp.On, 5f); G.World?.Stir(p.Transform ? p.Transform.position : door, "peeky"); c.Caption("c2_22_cap_02", StoryContext.Up("wc_w_basin", 2.6f)); await c.Wait(.8f); c.TrySay("c2_22_danny_03");
            // 5. Two worn dark shoes. The tap, all the way. A paper towel, folded once, folded twice
            string steps = StoryContext.T("c2_22_cap_03").Replace(", {direction}", ""); G.UI?.Caption(steps, door, 3f); await c.Until(() => !p.Transform || Flat(p.Transform.position, InTheGap) < .3f || !Hid(), 17f); leaf?.Close(3f); bool gone = false; /* two worn shoes in the gap under the door, and nothing happens */ if (Hid()) await c.Until(() => !Hid(), 2.6f);
            if (runs()) { int n = cared; p.Care("tap", Tap, 3.8f); bool shut = await c.Until(() => cared > n || !Hid(), 12f); if (shut && !Hid()) gone = true; water(false); c.Sfx("valve_squeak", Tap, .35f, .8f); c.Caption("c2_22_cap_04", Tap); await c.Wait(1.6f); }
            if (!gone) { int n = cared; c.Sfx("mg_paper", By("wc_w_basin", -2.25f, 1.2f, 1.3f), .7f); await c.Wait(1f); p.Care("towel", Basin, 4.2f); c.Caption("c2_22_cap_05", Basin, 3.4f); await c.Wait(1.5f); c.Sfx("paper_slide", Basin, .7f); await c.Wait(1.3f); c.Sfx("paper_slide", Basin, .6f, .9f); await c.Until(() => cared > n || !Hid(), 9f); gone = !Hid(); } FoldedTowel(c);

            // 6. The shoes turn round. They stand in front of the cubicle and do nothing at all. Whoever moves first switches on the light
            float need = c.ByDiff(8f, 8f, 12f), still = 0f; int nearer = 0; bool peeked = false;
            if (!gone)
            {
                p.LeadTo(Stall()); await c.Until(() => !p.Transform || Flat(p.Transform.position, Stall()) < .5f || !Hid(), 7f); G.Player?.LookAt(Stall() + Vector3.up * .12f, .8f); p.LookAt(c.S.Point("stall", StoryContext.Up("hide_stall_w", 1f), Quaternion.identity)); mine = false;
                await c.Until(() => lamp is not { On: true } || !Hid() || mine, c.Speedrun ? 2.5f : 21f); if (!mine && Hid()) { if (lamp is { On: true }) lamp.Off(); c.Caption("c2_22_cap_01", StoryContext.Up("wc_w_basin", 2.6f)); await c.Wait(.6f); } mine = false; using var g = c.Goal("wait");
                while (still < need && Hid() && nearer < 3)
                {
                    await c.Frame(); still += c.Dt * (G.Player is { HoldingBreath: true } ? 1.6f : 1f); if (!peeked && G.Player is { IsFilming: true } && InView(p.Transform ? p.Transform.position + Vector3.up * 1.9f : door)) { peeked = true; c.Sfx("peeky_servo_loop", p.Transform.position, .15f); c.Sfx("lens_focus", p.Transform.position + Vector3.up * 2f, .35f); mine = true; }
                    if (!mine) continue; mine = false; still = 0f; nearer++; c.Caption("c2_22_cap_02", StoryContext.Up("wc_w_basin", 2.6f)); if (nearer < 3) { p.LeadTo(Stall(nearer * .28f)); c.Sfx("peeky_step_soft", Stall(), .7f); G.UI?.Caption(steps, Stall(), 2f); await c.Wait(1.6f); await c.Until(() => lamp is not { On: true } || !Hid(), 21f); mine = false; }
                }
            }
            // 7. Steps that are leaving. Or, for whoever has drawn the bolt too early: the light drops out, the air moves, and the room is empty
            if (Hid() && nearer < 3) { p.LookAt(null); leaf?.Open(1.1f); p.LeadTo(StoryContext.Pos("wc_lobby")); G.World?.Stir(p.Transform ? p.Transform.position : door, "peeky"); c.Caption("c2_22_cap_02", StoryContext.Up("wc_w_basin", 2.6f)); await c.Wait(1f); G.UI?.Caption(steps, door, 2.5f); await c.Until(() => !p.Transform || c.Room == "restrooms" || Flat(p.Transform.position, StoryContext.Pos("wc_lobby")) < 1f || !Hid(), 9f); }
            if (p.State != PeekyState.Dormant && p.Transform && InView(p.Transform.position + Vector3.up * 1.2f, .05f) || nearer >= 3) { var me = G.Player; if (lamp != null) { lamp.Works = false; lamp.Off(); } if (me != null) { me.Flashlight = false; me.FlashlightAvailable = false; } c.Sfx("light_switch_far", StoryContext.Up("wc_w_basin", 2.6f), .8f); c.Sfx("cloth_move", Stall(), .6f); await c.Wait(1.5f); p.Vanish(); if (me != null) me.FlashlightAvailable = true; if (lamp != null) lamp.Works = true; G.World?.Stir(c.Me); }
            p.Vanish(); p.EyesOn = true; p.SpeedScale = 1f; leaf?.Close(2.8f); c.Sfx("door_close_wood", door, .35f); c.Caption("c2_22_cap_06", door);
            GauzeLies(c, By("wc_w_basin", .74f, -.72f, .9f), StoryContext.At("wc_w_basin").Yaw); await c.Wait(1.2f); using var out_ = c.Goal("goto", "wc_w_basin", StoryContext.Pos("wc_w_basin"), 1f); // nobody opens the bolt for him: he comes out when he likes
            await c.Until(() => !Hid()); await c.Until(() => c.Near(Basin + Vector3.down * .9f, 2.2f) || !InToilets(c), 40f); if (InToilets(c)) { await c.Wait(.8f); await Quiet(c); await c.Say("c2_22_danny_04"); }
        }

        /// <summary>He stays in the open. Then nobody comes in: the door gives a hand's width, waits, and eases shut again. What was meant for him lies outside.</summary>
        static async Awaitable DoorAjar(StoryContext c, Vector3 door)
        {
            var leaf = G.World?.Door("d_wc_w"); leaf?.OpenBy(.12f, 1.6f); c.Sfx("door_creak_slow", door, .4f); await c.Until(() => !InToilets(c), 4.5f); leaf?.Close(3f); c.Sfx("door_close_wood", door, .35f); c.Caption("c2_22_cap_06", door); GauzeLies(c, By("wc_lobby", .2f, -1.3f, .01f), StoryContext.At("wc_lobby").Yaw); FoldedTowel(c); await c.Wait(2f);
        }
    }
}
