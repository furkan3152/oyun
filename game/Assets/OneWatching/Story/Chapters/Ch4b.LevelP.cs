using System;
using UnityEngine;
namespace OneWatching
{
    // c4.24: he has a car. It is washed, it is waxed, and in front of it is a wall. Down here a lamp comes on over whoever moves, and forgets whoever stands.
    public sealed partial class Ch4b
    {
        const string Park = "car_park", Bays = "sensor_park", LevelRooms = "car_park park_lobby svc_b_e"; static readonly string[] low = { "hide_tarp", "hide_p_locker", "hide_p_cage", "hide_booth_p" };
        /// <summary>The wagon, and which way it looks: at the ramp, away from its own boot.</summary>
        static Vector3 Wagon => PropAt("car_park_wagon_1", Off("park_wagon", 0f, 2f)); static Vector3 Nose => Flatten(Wagon - StoryContext.Pos("park_boot")); static Vector3 Drivers => Quaternion.Euler(0f, -90f, 0f) * Nose;
        static bool Level(StoryContext c, string anchor) => Mathf.Abs(c.Me.y - StoryContext.Pos(anchor).y) < 2.5f;

        static void LevelSetup(StoryContext c)
        {
            Night(c, "park_stairs", 1); c.HasWith("repair_kit car_key crackers"); Family(c); G.Enemies?.CalmAll(); if (!InLift(c)) { G.World?.StandLift("C"); G.World?.LiftTrip(14f); } if (G.World == null) return; float yaw = Quaternion.LookRotation(Nose).eulerAngles.y; Vector3 side = Wagon - Drivers * .4f + Nose * .05f;
            // the ticket behind the glass; and on the other seat, under its own belt, what she came in
            if (!G.World.Prop("wagon_ticket")) c.Spawn("parking_ticket", Wagon + Nose * .82f + Drivers * .36f + Vector3.up * 1f, yaw + 172f, "wagon_ticket", true); if (!G.World.Prop("her_clothes")) c.Spawn("folded_stack", side + Vector3.up * .52f, yaw + 90f, "her_clothes", true); for (int i = 0; i < 2; i++) if (!G.World.Prop("her_shoe_" + i)) c.Spawn("shoe_single", side + Nose * .42f + Drivers * (i * .13f - .06f) + Vector3.up * .2f, yaw + i * 9f, "her_shoe_" + i, true);
        }
        static void LevelEnd(StoryContext c) { G.Enemies?.CalmAll(); if (He is { } p) { p.EyesOn = true; p.SpeedScale = 1f; } GoesUnseen(); }

        static async Awaitable LevelP(StoryContext c)
        {
            c.Objective("c4_24_ui_01", "park_wagon", "c4_24_ui_01_hint"); bool wagon = false, ramp = false, outside = false; float inside = 0f; var lamp = new OwnLamp(c); Vector3 wall = StoryContext.Up("park_ramp", 1.4f) + StoryContext.At("park_ramp").Forward * 1.6f, coins = StoryContext.Up("park_vending", 1.25f) + StoryContext.At("park_vending").Forward * .72f;
            bool Up() => c.Me.y > StoryContext.Pos("park_mid").y + 3f; /** the cabin is his, until he has got out of it */ bool taken = false, came = false, lift = false; bool Reached() => outside && (InLift(c) && !taken || Up()); c.Beside(async b => { await b.Until(() => !InLift(b)); outside = true; }); c.Beside(async b => { while (true) { await b.Frame(); if (In(b, Park)) inside += b.Dt; } });

            c.Beside(async b => { await Noticed(b, Wagon + Vector3.up * .8f, 4.2f, .7f, 26f); wagon = true; b.S.Progress(); await Quiet(b); if (b.First("he_washes_it")) await b.Say("c4_24_danny_01"); }); c.Beside(async b => { await Noticed(b, wall, 4.5f, .6f, 26f); ramp = true; b.S.Progress(); await Quiet(b); if (b.First("a_wall")) await b.Say("c4_24_danny_02"); });
            c.Beside(async b => { await b.Until(() => lamp.Times >= 2 && !lamp.Company && !b.S.Speaking); if (b.First("a_light")) await b.Say("c4_24_danny_03"); });
            Prints.Put(c, ("c4_24_note_01", Wagon + Nose * .82f + Drivers * .36f + Vector3.up * 1f, 3f), ("c4_24_ui_02", PropAt("park_lobby_pay_machine_1", StoryContext.Pos("park_pay")) + Vector3.up * 1.3f, 2.4f), ("c4_09_note_01", coins + Vector3.up * .35f, 2.2f)); Machine(c, coins); HeadLamps(c);

            c.Beside(async b => { await b.Until(() => came || In(b, Park) && inside > b.ByDiff(95f, 75f, 50f) + (wagon && ramp ? 25f : 0f)); if (came) return; came = true; await Quiet(b); await HisCar(b, lamp, () => Up() || InLift(b) && outside); });
            // Whoever is quicker than he is calls the lift, and it comes from where it always waits: from him. First one hears who hums in it.
            c.Beside(async b =>
            {
                bool called = false; void Call(string id) { if (id == "d_lift_b_e_call") called = true; } Ev.Interacted += Call; b.OnLeave(() => Ev.Interacted -= Call); await b.Until(() => called || came); if (came) return; float since = b.Now; var shaft = Shaft; Vector3 cabin = new(shaft.center.x, StoryContext.Pos("lift_b_e_door").y, shaft.center.y); float Doors() => G.World?.Door("d_lift_b_e")?.Openness ?? 1f;
                if (await b.Until(() => came || Doors() > .05f, 4.5f) || came) return; came = taken = lift = true; b.OnLeave(() => taken = false); G.Audio?.Sfx("peeky_hum", cabin + Vector3.up * 9f, .8f); b.Caption("c4_24_cap_03", cabin + Vector3.up * 3f, 3.2f); b.Objective("c4_24_ui_03"); b.S.Progress(); b.Music(MusicState.Dread, 3f);
                await b.Until(() => Doors() > .05f || b.Now - since > 10f); if (Doors() < .05f) b.Sfx("peeky_hum", cabin + Vector3.up * 4f, .9f); await b.Until(() => Doors() > .02f, 20f);
                await HisCar(b, lamp, () => Up() || InLift(b) && outside && !taken, cabin, () => { taken = false; if (wagon && ramp) b.Objective("c4_25_ui_01", "lift_b_e_door", "c4_25_ui_01_hint"); else b.Objective("c4_24_ui_01", "park_wagon", "c4_24_ui_01_hint"); });
            });
            foreach (var stop in new[] { "park_wagon", "park_ramp" }) using (c.Goal("goto", stop, StoryContext.Pos(stop), 1.4f)) await c.Until(() => Reached() || c.Near(stop, 1.9f) || (stop == "park_wagon" ? wagon : ramp)); if (!Reached()) c.Objective("c4_25_ui_01", "lift_b_e_door", "c4_25_ui_01_hint"); // the car goes nowhere. Then where does he go?
            Ride(c, "lift_b_e_door", "d_lift_b_e", null, Reached, () => taken || came && lift && He is { State: PeekyState.Display, Transform: { } t } && t && Flat(t.position, StoryContext.Pos("lift_b_e_door")) < 24f, StoryContext.Pos("park_door") + new Vector3(2.9f, 0f, 9f)); await c.Until(Reached); c.Done(); await c.Wait(1.2f); if (HeHunts) { G.Enemies?.CalmAll(); c.Music(MusicState.Unease, 4f); } await c.Wait(1.2f);
        }

        const string WagonLit = "wagon_lit";
        /// <summary>The key on his tag turns something after all. Two lamps look down the hall, and between every pair of pillars somebody stands who was not there in the dark. It shows him too; and whoever comes home to a car with its lamps on puts them out.</summary>
        static void HeadLamps(StoryContext c)
        {
            if (G.World?.Lamp("wagon_head") is null) return; var lens = G.World.Prop("car_park_wagon_1") is { } wagon && wagon ? new CarLenses(c, wagon.transform) : null; void Put(bool on) { PlanLamps.Set("wagon_head", on ? 1f : 0f); lens?.Head(on ? 1f : 0f); lens?.Tail(on ? 0.35f : 0f); c.S.Progress(); } c.OnLeave(() => { PlanLamps.Set("wagon_head", 0f); for (int i = 0; i < 4; i++) G.Enemies?.Despawn("in_the_beam_" + i); }); var at = Wagon + Drivers * .95f + Vector3.up * .95f; var shapes = new (float far, float side)[] { (7.2f, -2.1f), (9.6f, 1.9f), (11.4f, -2.8f), (13.4f, .7f) };
            void Shapes() { for (int i = 0; i < shapes.Length; i++) { var p = Wagon + Nose * shapes[i].far + Drivers * shapes[i].side; if (Flat(p, c.Me) > 7f && Unseen(p) && G.World.RoomAt(p + Vector3.up * .3f) == Park && G.World.CanSee(Wagon + Nose * 2.6f + Vector3.up * .7f, p + Vector3.up * .9f)) Figure("in_the_beam_" + i, p, YawTo(p, Wagon), i % 2 == 0 ? "stand" : "hand_on_hip"); } }
            void Gone() { for (int i = 0; i < shapes.Length; i++) if (G.Enemies?.Mannequin("in_the_beam_" + i) is { } m && Unseen(m.Transform.position)) G.Enemies.Despawn("in_the_beam_" + i); } if (c.Get(WagonLit, false)) { Shapes(); Put(true); }
            c.Beside(async b => { while (true) { await b.Wait(.5f); if (b.Get(WagonLit, false)) continue; Gone(); lens?.Head(0f); lens?.Tail(0f); } });
            c.Spot("wagon_lamps", at, "ui_world_light_button", _ => { bool on = !c.Get(WagonLit, false); c.Set(WagonLit, on); c.Sfx("switch_click", at, .7f); if (on) Shapes(); Put(on); if (on && c.First("wagon_lit")) { G.Run?.Mind.Note(Habit.PROBE, true, "c4.24.lamps"); G.Enemies?.MakeNoise(at, .35f); } }, 0f, 1.8f, false, () => Has("car_key"));
        }
        /// <summary>B4, a dollar and a quarter. Out of the tin with the arcade coins, or the money for the bus.</summary>
        static void Machine(StoryContext c, Vector3 at)
        {
            if (c.Get("crackers_bought", false)) return; int hum = c.LoopAt("vending_loop", at, .35f, 9f);
            c.Spot("vend_b4", at, "c4_09_ui_02", _ => c.Beside(async b =>
            {
                bool tin = Has("coin_tin"); for (int i = 0; i < 5; i++) { if (tin) b.Sfx("arcade_coin", at, .5f, 1f + i % 2 * .06f); else if (i == 0) b.Sfx("paper_slide", at, .7f); await b.Wait(tin ? .38f : .3f); } b.Sfx("arcade_button", at, .6f); await b.Wait(1.3f); b.Sfx("prop_drop", at + Vector3.down * .7f, .7f); await b.Wait(.8f); b.Sfx("bag_in", b.Me + Vector3.up, .6f); b.HasWith("crackers"); b.Set("crackers_bought", true);
            }), 0f, 1.8f);
        }

        /// <summary>The way for a tester, step by step: call it, step in, press.</summary>
        static void Ride(StoryContext c, string anchor, string door, Func<string> press, Func<bool> there, Func<bool> waits = null, Vector3 aside = default) => c.Beside(async b =>
        {
            Vector3 floor = StoryContext.Pos(anchor); var shaft = Shaft; var cabin = shaft.width > 0f ? new Vector3(shaft.center.x, floor.y, shaft.center.y) : floor + StoryContext.At(anchor).Forward * 2.4f; string call = door + "_call"; float Doors() => G.World?.Door(door)?.Openness ?? 1f;
            while (!there())
            {
                if (waits != null && HeHunts && Nearest(b, low) is { } hole) { using (b.Goal("hide", hole, StoryContext.Pos(hole), 1.2f)) await b.Until(() => !HeHunts || there(), 40f); await b.Frame(); continue; } // nobody goes to the lift across somebody who looks for him
                if (waits != null && waits()) { using (b.Goal("goto", null, aside, .5f)) await b.Until(() => !waits() || Flat(aside, b.Me) < .6f, 20f); using (b.Goal("wait", "he_gets_out")) await b.Until(() => !waits()); await b.Frame(); continue; } // in the hall, beside his way, without a lamp, and still
                if (press != null && InLift(b)) { string id = press(); using (b.Goal("interact", id, Button(id)?.Focus ?? cabin + Vector3.up, 1.4f)) await b.Until(() => !InLift(b) || there(), 6f); }
                else if (Doors() > .6f) using (b.Goal("goto", null, cabin, .7f)) await b.Until(() => InLift(b) || Doors() < .4f || there(), 6f); else using (b.Goal("interact", call, Button(call)?.Focus ?? floor + Vector3.up, 1.4f)) await b.Until(() => Doors() > .6f || there() || waits != null && waits(), 6f); await b.Frame();
            }
        });

        // ---- the lamps
        /// <summary>Which lamp is his, and how long it remembers him. It forgets whoever stands still: sooner in a bad night, and that is a mercy.</summary>
        sealed class OwnLamp
        {
            readonly StoryContext c; string mine; public int Times { get; private set; } public float Still { get; private set; } /** somebody else is down here */ public bool Company; float quiet;
            public OwnLamp(StoryContext c) { this.c = c; Ev.SwitchChanged += Changed; c.OnLeave(() => Ev.SwitchChanged -= Changed); c.Beside(Watch); }
            public bool On => mine != null && G.World?.Switch(mine) is { On: true };
            /// <summary>There is light on him: the lamp of the bay, or the one in his own hand.</summary>
            public bool Lit => On || G.Player is { Flashlight: true } || G.UI is { PhoneOpen: true };
            void Changed(string id, bool on, string who)
            {
                if (!on || !id.StartsWith(Bays, StringComparison.Ordinal) && id != "sensor_svc_b_e") return; if (who == "player") { if (id != mine || Still > 1f) Times++; mine = id; return; }
                if (who != "peeky" || c.Now < quiet) return; quiet = c.Now + 3.2f; Vector3 at = He?.Transform is { } t && t ? t.position + Vector3.up * 3f : StoryContext.Up("park_mid", 3f); c.Sfx("light_switch_far", at, .7f); G.UI?.Caption(StoryContext.T("c4_24_cap_01").Replace(", {direction}", ""), at, 2.6f);
            }
            async Awaitable Watch(StoryContext b)
            {
                Vector3 was = b.Me; float keeps = b.ByDiff(8f, 6f, 4f); while (true) { await b.Frame(); var now = b.Me; float speed = b.Dt > 0f ? (now - was).magnitude / b.Dt : 0f; was = now; Still = speed < .18f ? Still + b.Dt : 0f; if (Still > keeps && On) G.World.Switch(mine).Off(); }
            }
        }

        // ---- he comes to sit in his car, as every night
        /// <param name="cabin">he comes down in the lift, with his face to the wrong door</param> <param name="passed">he is out, and it is free</param>
        static async Awaitable HisCar(StoryContext c, OwnLamp lamp, Func<bool> away, Vector3? cabin = null, Action passed = null)
        {
            var p = He; if (p == null || away()) return; Vector3 west = StoryContext.Pos("park_door"), east = StoryContext.Pos("park_stairs"); Vector3 Far() => Flat(west, c.Me) > Flat(east, c.Me) ? west : east; if (cabin == null) await c.Until(() => away() || Unseen(Far()), 30f); if (away()) return;
            var from = cabin ?? Far(); float yaw = Quaternion.LookRotation(Nose).eulerAngles.y; Vector3 door = Wagon + Drivers * 1.55f + Nose * .1f, seat = Wagon + Drivers * .4f; c.Music(MusicState.Dread, 3f); lamp.Company = true; c.OnLeave(() => lamp.Company = false); p.Appear(from, cabin != null ? 270f : YawTo(from, Wagon), PeekyState.Display); p.Lethal = false; p.EyesOn = false; c.OnLeave(() => { if (He is { } h) { h.EyesOn = true; h.SpeedScale = 1f; } });
            if (cabin is { } box && G.World?.Door("d_lift_b_e") is { } slides) c.Beside(async b => { while (He == p && p.Transform && p.State != PeekyState.Dormant && Flat(p.Transform.position, box) < 2.6f) { if (slides.Openness < .7f) slides.Open(1f); await b.Wait(.3f); } slides.Close(1.4f); }); // it does not shut on somebody who stands in it: otherwise he would be locked in with his evening
            using var dark = cabin != null ? (IDisposable)null : c.Goal("hide", Nearest(c, low), StoryContext.Pos(Nearest(c, low) ?? "park_mid"), 1.2f); int step = cabin != null ? -1 : 0; if (passed != null) c.Beside(async b => { await b.Until(() => p.Transform == null || Flat(p.Transform.position, from) > 11.5f); await b.Until(() => p.Transform == null || Flat(p.Transform.position, b.Me) > 10f, 22f); /* his way to the car leads past whoever stands aside: nobody is sent back to the lift across it */ passed(); }); bool sits = false; string[] round = { "park_mid", "park_ramp", "park_booth", "park_door", "park_mid", "park_boot" };

            bool Sees() => !sits && step >= 0 /* his back: whoever steps up to the lift to look gets away again */ && LooksAt(p, 24f, 78f) && (lamp.Lit || p.Transform && Flat(p.Transform.position, c.Me) < 2.4f && lamp.Still < .8f); bool Gone() => G.Player?.HidingIn != null || !lamp.Lit && lamp.Still > 1.1f;
            async Awaitable Out(StoryContext b) { if (!sits) return; sits = false; Sound(b, "car_door", "door_latch_metal", door + Vector3.up, .7f); Sound(b, "car_springs", "mattress_dip", seat + Vector3.up * .4f, .6f, .85f); await b.Wait(.5f); p.Teleport(door, yaw - 90f); p.SetPose("stand", .2f); }
            async Awaitable Evening(StoryContext b)
            {
                await Out(b); p.SpeedScale = cabin != null && step < 1 ? 1.15f : .86f;
                if (step == -1) { await b.Wait(b.ByDiff(3f, 2.3f, 1.6f)); await b.Until(() => !In(b, "svc_lift svc_b_e park_lobby") && lamp.Still > .6f, b.ByDiff(13f, 10f, 7f)); /* twenty metres of corridor, and every lamp in it comes on: who has started to go gets there */ b.Sfx("peeky_fur", p.Transform.position + Vector3.up * 1.5f, .6f); step = 0; } // it is the other door that has opened. He has to turn round first
                if (step == 0)
                {
                    p.LeadTo(door); await Arrives(b, p, door, 60f, null, .8f); Sound(b, "car_door", "door_latch_metal", door + Vector3.up, .7f); await b.Wait(.7f); if (!Unseen(door, 1.4f)) for (int i = 1; i <= 24; i++) if (G.World?.Switch(Bays + "_" + i) is { On: true } s && !lamp.On) s.Off(); // he sits so still that the lamp over his car goes out
                    await b.Until(() => Unseen(door, 1.4f), 2.5f); p.LeadTo(p.Transform ? p.Transform.position : door); p.Teleport(seat, yaw); p.SetPose("sit_down"); sits = true; Sound(b, "car_springs", "mattress_dip", seat + Vector3.up * .4f, .9f, .85f); b.Caption("c4_24_cap_02", seat + Vector3.up, 3f); if (b.Get(WagonLit, false)) { await b.Wait(1.2f); b.Set(WagonLit, false); b.Sfx("switch_click", seat + Vector3.up, .8f); PlanLamps.Set("wagon_head", 0f); } await b.Wait(1.5f); Sound(b, "seat_belt", "door_latch_metal", seat + Vector3.up * .8f, .6f, 1.4f); step = 1;
                }
                if (step == 1) { sits = true; float t0 = b.Now; int seen = lamp.Times; b.Beside(async x => { await x.Wait(4.5f); x.Sfx("peeky_hum", seat + Vector3.up, .6f); }); await b.Until(() => lamp.Times > seen || b.Now - t0 > (b.Speedrun ? 6f : 15f)); step = 2; }
                if (step == 2) { p.SetPose("inspect_face", .4f); b.Sfx("lens_focus", seat + Vector3.up * 1.2f, .6f); await b.Wait(1.6f); await Out(b); step = 3; } // a finger mark on the wax
                for (; step - 3 < round.Length; step++) { var to = StoryContext.Pos(round[step - 3]); p.LeadTo(to); await Arrives(b, p, to, 35f, null, 1.6f); await b.Wait(1.1f); }
                var end = Far(); p.LeadTo(end); await Arrives(b, p, end, 45f, null, 1f); await b.Until(() => p.Transform == null || Unseen(p.Transform.position, 1.6f), 10f); p.Vanish();
            }
            await HisEvening(c, p, Evening, Sees, Gone, away, c.ByDiff(3f, 2.6f, 2.2f)); /* a hall with two places to crawl into: the first look has to leave time to reach one, and every later one is shorter */ c.Music(MusicState.Unease, 5f);
        }
    }
}
