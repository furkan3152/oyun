using System;
using UnityEngine;
namespace OneWatching
{
    // co2.06. One winds and feels it, one holds the brake and sees it. CARRIES ONE. Whoever has him at the end was given him by a hand on a wheel.
    public sealed partial class CoopNight2
    {
        static int crates;
        /// <summary>The crate stands again where it was, but not while somebody is at the wheel behind it: there is no other way out of that corner.</summary>
        static async void PutsBack(GameObject crate)
        {
            int mine = crates; while (crate && mine == crates) { bool near = false; for (int i = 0; i < 2; i++) near |= At(i) is { } p && Mathf.Abs(p.y - crate.transform.position.y) < 2f && Flat(p, crate.transform.position) < 3f; if (!near || G.Game is { InMenu: true }) { crate.SetActive(true); return; } await Awaitable.NextFrameAsync(); }
        }
        const string InTheWay1 = "loading_crate_2", InTheWay2 = "loading_crate_small_1", Winder = "two_winder"; const int /** said */ HowD = 1, HowZ = 2, HeavyD = 4, HeavyZ = 8, /** facts */ Loaded = 1, HeRides = 2, HeRode = 4, HeClimbs = 8, HeIsBelow = 16, TagUp = 32;
        static Beat Hoist() => new PairBeat
        {
            Id = "co2.06_how_heavy", Checkpoint = true, Building = Plan, Setup = HoistSetup,
            Steps = new[]
            {
                new PairStep { Danny = LoadIt, Zoe = LoadIt, Over = c => Is(c, Loaded) || c.S.BeatTime > 150f && Any(AtSill, 6f), Done = (c, night) => { night.Set(Facts, night.Num(Facts) | Loaded); G.Things?.Take(Crank); } },
                new PairStep { Danny = Winding, Zoe = Winding, Enter = RideAgain, Over = c => hoist.Done && !Is(c, HeIsBelow) },
                new PairStep { Danny = Upstairs, Zoe = Upstairs, Over = c => c.S.BeatTime - upAt > 8f, Done = (c, night) => { if (night.Num(Who) == 0) night.Set(Who, Upper() + 1); night.Put(TheDrum, new ThingPlace(DrumAbove)); Over(c, night); } }
            },
            End = c => Gone(Winder), Assume = c => { if (!c.Decides) return; c.Two.Put(TheDrum, new ThingPlace(DrumAbove)); if (c.Two.Num(Who) == 0) c.Two.Set(Who, 1); }
        };
        static readonly HandHoist hoist = new(); static float upAt; static readonly int[] wind = new int[2]; static readonly bool[] brake = new bool[2]; /** for whoever is alone the pin holds the lever */ static bool pinned; static bool Above(int who) => At(who) is { y: > 3f }; static int Upper() => Above(0) ? 0 : Above(1) ? 1 : 0;

        static void HoistSetup(StoryContext c, int step)
        {
            Begin(c, I == 0 ? "food_center" : "loading_center", MusicState.Dread); if (c.Loading && G.Player != null) { bool up = I == 0 && Two; G.Player.Teleport(up ? AtBrake + Vector3.forward * 1.6f : AtWheel + Vector3.forward * 1.8f, 180f); } wind[0] = wind[1] = 0; brake[0] = brake[1] = pinned = false; if (step == 0 && c.Decides) { c.Two.Set(Who, 0); if (CrankOf() < 0) G.Things?.Give(Crank); }
            foreach (var id in new[] { InTheWay1, InTheWay2 }) if (G.World?.Prop(id) is { } crate && crate) { crates++; crate.SetActive(false); c.OnLeave(() => PutsBack(crate)); }
            Voices(c, (HowD, L("co2_06_danny_01", "co2_06_zoe_02")), (HowZ, L("co2_06_zoe_01", "co2_06_danny_02")), (HeavyD, L("co2_06_danny_02")), (HeavyZ, L("co2_06_zoe_02")));
            Hears(c, (who, act) => { if (act == "tip") Set(c, Loaded); else if (act.StartsWith("w", StringComparison.Ordinal) && int.TryParse(act.Substring(1), out int w)) wind[who] = Math.Sign(w); else if (act.StartsWith("b", StringComparison.Ordinal)) brake[who] = act == "b1"; }); Cab(c);
        }
        /// <summary>The cab, on both machines, from one number. In it since 2008 a hand lamp burns.</summary>
        static void Cab(StoryContext c)
        {
            var root = c.S.Point("cab", CabFoot, Quaternion.identity); Block(c, "cab_floor", new Vector3(0f, .05f, 0f), new Vector3(1.6f, .08f, 1.1f), Wood, root); Block(c, "cab_top", new Vector3(0f, 1.95f, 0f), new Vector3(1.6f, .05f, 1.1f), Steel, root); Block(c, "cab_back", new Vector3(0f, 1f, -.54f), new Vector3(1.6f, 1.9f, .03f), Steel, root); foreach (float x in new[] { -.78f, .78f }) foreach (float z in new[] { -.53f, .53f }) Block(c, "cab_post", new Vector3(x, 1f, z), new Vector3(.05f, 1.9f, .05f), Steel, root);
            Block(c, "rope", new Vector3(0f, 7f, 0f), new Vector3(.03f, 5f, .03f), Dark, root, PrimitiveType.Cylinder); var wheel = Block(c, "wheel", AtWheel + new Vector3(-.1f, 1.1f, -.55f), new Vector3(.62f, .04f, .62f), Steel, null, PrimitiveType.Cylinder); wheel.rotation = Quaternion.Euler(90f, 0f, 0f); Block(c, "crank", new Vector3(.32f, 1.6f, 0f), new Vector3(.09f, 3.2f, .09f), Brass, wheel); var lever = Block(c, "brake", AtBrake + new Vector3(.25f, 1.05f, -.3f), new Vector3(.05f, .7f, .05f), Brass);
            var lamp = G.World?.AddLamp("vision_cab", CabFoot + Vector3.up * 1.7f, Vector3.down, new Color(1f, .8f, .5f), .8f, 6f); c.OnLeave(() => G.World?.RemoveLamp("vision_cab")); var g = Thing(c, "drum_winch", WayB[WayB.Length - 1], 0f, "drum"); float shown = -1f, rope = 0f;
            c.Beside(async b =>
            {
                while (root)
                {
                    float h = b.Two.Num(N) / 10f / HandHoist.Turns; if (shown < 0f) shown = h; float was = shown; shown = Mathf.MoveTowards(shown, h, b.Dt * .06f); var at = Vector3.Lerp(CabFoot, CabHead, shown); root.position = at; if (lamp != null) lamp.Position = at + Vector3.up * 1.75f; wheel.Rotate(0f, (shown - was) * HandHoist.Turns * 360f, 0f, Space.Self); lever.rotation = Quaternion.Euler(Is(b, Loaded) && Mathf.Abs(shown - was) > 1e-6f ? 35f : 0f, 0f, 0f);
                    if (g) { if (b.Two.Step >= 2) g.transform.position = b.S.BeatTime - upAt > 3.4f ? DrumAbove : at + new Vector3(-.4f, .1f, 0f); else g.transform.position = Is(b, Loaded) ? at + new Vector3(-.4f, .1f, 0f) : WayB[WayB.Length - 1]; g.transform.rotation = Is(b, TagUp) || b.Two.Step >= 2 ? Quaternion.Euler(180f, 0f, 0f) : Quaternion.identity; if (Is(b, TagUp) || b.Two.Step >= 2) g.transform.position += Vector3.up * .5f; }
                    if (b.Decides && He is { } he && Is(b, HeRides)) { rope = Is(b, HeClimbs) ? hoist.Climbed / HandHoist.RopeSeconds : 0f; var sit = Vector3.Lerp(at + new Vector3(.35f, .1f, -.05f), new Vector3(at.x + .35f, CabHead.y, at.z), rope); he.Teleport(sit, 0f); } await b.Frame();
                }
            });
        }
        static async Awaitable LoadIt(StoryContext c)
        {
            bool Low() => c.Me.y < -3f; c.ObjectiveAt(Low() ? "co2_06_ui_01" : "co2_06_ui_02", Low() ? AtSill : AtBrake, "co2_06_ui_01_hint"); c.Spot("two_tip", AtSill + new Vector3(.1f, 1f, -.4f), "co2_06_ui_04", _ => { Do(c, "tip"); Sound(c, "handle_ground", AtSill, .9f); c.Sfx("mg_ratchet", AtWheel + Vector3.up, .8f); }, 3f, 2.3f, once: false, when: () => !Is(c, Loaded));
            if (Auto) c.Beside(async b => { if (Two && I == 0) { await BotTo(b, AtBrake, .8f); return; } await BotTo(b, AtSill, .7f); using (b.Goal("interact", "two_tip", AtSill + new Vector3(.1f, 1f, -.4f), 2.2f)) await b.Until(() => Is(b, Loaded)); }); await Stay(c);
        }

        /// <summary>The ride. Hands on both machines, the wheel and the brake in one place.</summary>
        static async Awaitable Winding(StoryContext c)
        {
            StorySpot Grip(string id, Vector3 at, string text, float range) { var s = new StorySpot(id, () => at, () => StoryContext.T(text)) { Range = range, Once = false }.Add(); c.OnLeave(s.Dispose); return s; }
            var up = Grip("two_wind", AtWheel + new Vector3(-.1f, 1.25f, -.5f), "th_wind_up", 1.6f); var back = Grip("two_wind_back", AtWheel + new Vector3(-.1f, .75f, -.5f), "th_wind_down", 1.6f); var hold = Grip("two_brake", AtBrake + new Vector3(.25f, 1.2f, -.3f), "co2_06_ui_02", 1.7f); if (Auto) c.Beside(HoistBot);
            bool low = c.Me.y < -3f; c.ObjectiveAt(low ? "co2_06_ui_01" : "co2_06_ui_02", low ? AtWheel : AtBrake, "co2_06_ui_01_hint"); int said = 0; bool held = false, asked = false, heavy = false, read = false; float click = 0f, hands = 0f; int wheel = -1; string loop = null; bool hauls = false; c.OnLeave(() => G.Audio?.StopLoop(wheel, .3f)); var noBrake = new OnePatience(); var noWind = new OnePatience(); int last = c.Two.Num(N); float still = 1f;
            c.Verb("two_ask", "co2_06_ui_03", _ => { asked = true; Say(c, I == 0 ? HowD : HowZ); }, false, () => !asked && !CoopTalk.On && Two && Above(I) && Is(c, HeRides) && !Told(c, HowD | HowZ));
            while (true)
            {
                int w = up.Gripped ? 1 : back.Gripped ? -1 : 0; if (w != said) { said = w; Do(c, "w" + w); } bool b1 = hold.Gripped; if (b1 != held) { held = b1; Do(c, b1 ? "b1" : "b0"); c.Sfx(b1 ? Kit.Sound("hoist_brake_off", "mg_ratchet") : Kit.Sound("hoist_brake_click", "handle_ground"), AtBrake + Vector3.up, .8f); } // off the drum while he holds it, and it drops in by itself when he lets go
                if (c.Decides) Ride(c, noBrake, noWind); int n = c.Two.Num(N); bool moves = n != last; last = n; still = moves ? 0f : still + c.Dt; bool rides = Is(c, HeRides), climbs = rides && Is(c, HeClimbs);
                // one turns and hears it in the wheel, long before the other one sees why
                string turns = still < .6f && !climbs ? rides ? "hoist_wheel_heavy_loop" : "hoist_wheel_loop" : null; if (turns != null && !Kit.Recorded(turns)) turns = null; if (turns != loop) { G.Audio?.StopLoop(wheel, .18f); loop = turns; wheel = turns != null ? c.LoopAt(turns, AtWheel + Vector3.up, .8f, 24f) : -1; }
                if (!climbs) hands = 0f; else if ((hands -= c.Dt) <= 0f) { hands = HandHoist.RopeSeconds / 11f; var rope = He?.Transform ? He.Transform.position + Vector3.up * 1.6f : Vector3.Lerp(CabFoot, CabHead, n / 300f) + Vector3.up * 2f; c.Sfx("hoist_rope_hand", rope, .9f); if (!hauls) { hauls = true; c.Caption("co_cap_rope", rope, 3f); } }
                if (still < .6f && (click -= c.Dt) <= 0f) { click = rides ? 1.1f : .55f; if (loop == null) c.Sfx("mg_ratchet", AtWheel + Vector3.up, .7f, rides ? .7f : 1f); c.Sfx("chain_drag", Vector3.Lerp(CabFoot, CabHead, n / 300f), .35f); }
                if (!heavy && Is(c, HeRides)) { heavy = true; Sound(c, "knock", Vector3.Lerp(CabFoot, CabHead, n / 300f), 1f, "cap_knock"); if (w != 0) { G.Player?.Shake(.12f, .4f); c.Caption("co_cap_heavier", AtWheel + Vector3.up, 2.6f); } }
                if (!read && Is(c, TagUp) && Above(I) && c.Looking(Vector3.Lerp(CabFoot, CabHead, n / 300f) + Vector3.up * .7f, 25f)) { read = true; G.UI?.Toast(StoryContext.T("co2_03_sign_01"), 3.5f); }
                await c.Frame();
            }
        }
        /** also after a way back into the middle of it: what the state says is put up again, what only this machine knew is over */ static void RideAgain(StoryContext c)
        {
            hoist.Set(c.Two.Num(N) / 10f, Is(c, HeRides), Is(c, HeRode)); if (!c.Decides) return; Set(c, HeIsBelow | HeClimbs, false); if (Is(c, HeRides) && He is { } he && (he.State != PeekyState.Occupies || !he.Visible)) { he.Appear(Vector3.Lerp(CabFoot, CabHead, hoist.Height), 0f, PeekyState.Occupies); he.Lethal = false; he.SetPose("sit"); }
        }
        static void Ride(StoryContext c, OnePatience noBrake, OnePatience noWind)
        {
            for (int i = 0; i < 2; i++) if (!Plays(i)) { wind[i] = 0; brake[i] = false; } int w = wind[0] != 0 ? wind[0] : wind[1]; bool b = brake[0] || brake[1], pin = false, helps = false; int refused = c.Two.Refusals;
            // nobody above: the pin holds the lever. Nobody below: somebody in porcelain stands at the wheel
            bool oneOnly = !Two || G.Coop is { } o && (o.Away(CoopRole.Danny) || o.Away(CoopRole.Zoe)); // whoever lets go and tries again has waited all the same: only the real hand on the lever sets the clock back
            if (w != 0 && !b) { noBrake.Tick(c.Dt, true, oneOnly, refused); pin = noBrake.Over; } if (b) noBrake.Clear(); if (pin != pinned) { pinned = pin; c.Sfx(Kit.Sound(pin ? "hoist_brake_off" : "hoist_brake_click", "mg_ratchet"), AtBrake + Vector3.up, .7f); } if (!b || w != 0) { if (w != 0) noWind.Clear(); } else { noWind.Tick(c.Dt, !hoist.Him, oneOnly, refused); if (noWind.Over) { if (G.Enemies?.Mannequin(Winder) == null && !Seen(AtWheel)) Figure(c, Winder, AtWheel, 180f, "reach"); helps = G.Enemies?.Mannequin(Winder) != null; } }
            if (w != 0 && !Seen(AtWheel)) Gone(Winder); var cue = hoist.Tick(c.Dt, w != 0 ? w : helps ? 1 : 0, b || pin, helps); Num(c, N, Mathf.RoundToInt(hoist.Turn * 10f));
            if ((cue & HoistCue.Boards) != 0) { Set(c, HeRides | HeRode); if (He != null) { He.Appear(Vector3.Lerp(CabFoot, CabHead, hoist.Height), 0f, PeekyState.Occupies); He.Lethal = false; He.SetPose("sit"); } c.Timeline((9f, () => { if (Is(c, HeRides)) { He?.SetPose("point", .3f); Set(c, TagUp); } })); }
            if ((cue & HoistCue.LooksUp) != 0) He?.SetPose("look_up", .4f); if ((cue & HoistCue.Climbs) != 0) { Set(c, HeClimbs); He?.SetPose("reach", .3f); }
            if ((cue & HoistCue.Above) != 0) { Set(c, HeRides | HeClimbs, false); Num(c, Who, Upper() + 1); if (He != null) { He.State = PeekyState.Display; He.Teleport(GetsOffAbove, 0f); He.SetPose("stand", .2f); } }
            if ((cue & HoistCue.Below) != 0) { Set(c, HeRides | HeClimbs, false); int who = Above(0) && !Above(1) ? 1 : Above(1) && !Above(0) ? 0 : I; Num(c, Who, who + 1); Set(c, HeIsBelow); c.Beside(b => Searches(b)); }
        }
        /// <summary>Wound back on purpose. He gets out down there, looks for whoever did it, tidies a glove and goes. The drum can go up then; he does not ride twice.</summary>
        static async Awaitable Searches(StoryContext c)
        {
            if (He != null) { He.State = PeekyState.Display; He.Teleport(GetsOffBelow, 0f); He.SetPose("stand", .2f); He.Lethal = false; } await c.Wait(Two ? 6f : 3f); if (He != null && Two) { He.State = PeekyState.Search; He.Lethal = true; } float t = 0f; await c.Until(() => (t += c.Dt) > 26f && (He?.Transform is not { } h || !Seen(h.position)) || t > 45f); HeGoes(); Set(c, HeIsBelow, false);
        }
        /// <summary>He gets out, lifts the drum over the sill, puts it down gently, tag up, and straightens up. Those are the eight seconds they have.</summary>
        static async Awaitable Upstairs(StoryContext c)
        {
            upAt = c.S.BeatTime; if (Auto && Above(I)) c.Beside(b => BotStays(b, AcrossUp, 2f)); bool him = c.Two.Num(Who) == Upper() + 1 && He is { Visible: true }; if (c.Decides && him) { He.SetPose("reach_low", .4f); } c.Sfx("cloth_move", GetsOffAbove, .8f); await c.Wait(3.4f); Sound(c, "put_down", DrumAbove, .9f); await c.Wait(1.6f); if (Above(I)) G.UI?.Toast(StoryContext.T("co2_03_sign_01"), 3f); if (c.Decides && him) { He.SetPose("stand", .4f); if (Body(Upper()) is { } t) He.LookAt(t); }
        }
        static async Awaitable HoistBot(StoryContext c)
        {
            if (Two && I == 0) { await BotTo(c, AtBrake, .7f); using (c.Goal("hold", "two_brake", AtBrake + new Vector3(.25f, 1.2f, -.3f), 1.6f)) await Stay(c); }
            await BotTo(c, AtWheel, .6f); while (true) { using (c.Goal("hold", "two_wind", AtWheel + new Vector3(-.1f, 1.25f, -.5f), 1.6f)) await c.Wait(30f); await c.Frame(); }
        }
    }
}
