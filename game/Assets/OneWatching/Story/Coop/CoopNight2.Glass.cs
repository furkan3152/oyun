using System;
using UnityEngine;
namespace OneWatching
{
    // co2.05. One above the glass, one below it. Whoever is below sees four feet, and is the only one who knows. Here they learn that a look is also a way of taking him off somebody.
    public sealed partial class CoopNight2
    {
        const int /** said */ DropDanny = 1, DropZoe = 2, GotDanny = 4, GotZoe = 8, DoorDanny = 16, DoorZoe = 32, /** facts */ Falls = 1, Down = 2, Behind_ = 4, Drawn = 8, Guards = 16; const float ToeAfter = 90f, NobodyFetches = 200f, GuardsFor = 60f, FallSeconds = 1.1f, Warns = 1f, DrawnBy = 1.2f;
        static Beat FourFeet() => new PairBeat
        {
            Id = "co2.05_four_feet", Building = Plan, Setup = GlassSetup,
            Steps = new[]
            {
                new PairStep { Danny = FetchOrCatch, Zoe = FetchOrCatch, Over = c => CrankOf() is var who && who >= 0 && (Is(c, Down) || At(who) is { } p && p.y < -3f) },
                new PairStep { Enter = Begins, Danny = GotIt, Zoe = GotIt, Over = c => Since(c) > 8f && !Is(c, Guards) && !Is(c, Drawn) || Since(c) > 110f, Done = Over }
            },
            End = c => HeGoes()
        };
        /** who has the crank: 0, 1, or -1 */ static int CrankOf() => G.Things == null ? -1 : G.Things.Has(Crank) ? I : Two && G.Things.Where(Crank) == ThingAt.Other ? 1 - I : -1;
        static bool OnGlass(int who) => At(who) is { } p && p.y is > -1f and < 2f && Mathf.Abs(p.x) < 5f && Mathf.Abs(p.z) < 3.6f;

        static void GlassSetup(StoryContext c, int step)
        {
            Begin(c, I == 0 ? "stairs_g_door" : "chapel_center", MusicState.Dread); if (c.Loading && G.Player != null) G.Player.Teleport(I == 0 && step == 0 ? AtDesk + Vector3.forward * 1.2f : UnderVent + Vector3.right * 1.4f, I == 0 && step == 0 ? 180f : 270f); G.World?.Door("d_chapel")?.Open(.1f);
            if (c.Decides && step == 0 && CrankOf() < 0) { if (Is(c, Falls)) { G.Things?.Place(Crank, Lies2, 60f); Set(c, Down); } else G.Things?.Place(Crank); } // it hangs at the desk again. He puts things back
            Voices(c, (DropDanny, L("co2_05_danny_01")), (DropZoe, L("co2_05_zoe_01")), (GotDanny, L("co2_05_danny_02")), (GotZoe, L("co2_05_zoe_02")), (DoorDanny, L("co2_05_danny_03")), (DoorZoe, L("co2_05_zoe_03")));
            var ring = Block(c, "vent", Vent + Vector3.up * .015f, new Vector3(.62f, .02f, .62f), Brass); for (int i = -2; i <= 2; i++) Block(c, "slot", new Vector3(i * .17f, .6f, 0f), new Vector3(.08f, .4f, .8f), Dark, ring); Block(c, "vent_below", new Vector3(Vent.x, -.42f, Vent.z), new Vector3(.62f, .02f, .62f), Brass);
            Hears(c, (who, act) => { if (act == "drop") Set(c, Falls); else if (act == "caught") Set(c, Down); }); Behind2(c); Falling(c); if (step == 0) StaysBelow(c);
        }
        /// <summary>Three metres behind whoever walks up there. He goes when that one goes, and waits when that one waits. Seen from below for a moment and a half, he comes away from him.</summary>
        static void Behind2(StoryContext c) => c.Beside(async b =>
        {
            float drawn = 0f, next = 0f, went = -1f, guards = 0f, spotted = 0f; float idle = 0f;
            while (true)
            {
                if (!b.Decides || He == null) { await b.Frame(); continue; } int up = OnGlass(0) ? 0 : OnGlass(1) ? 1 : -1, low = up < 0 ? -1 : 1 - up;
                if (went >= 0f) { if ((went += b.Dt) > 3f && !Is(b, Guards) && He.Visible && (went > 9f || !Seen(He.Transform.position))) HeGoes(); if (went > 40f && !Is(b, Guards)) { bool there = false; for (int i = 0; i < 2; i++) there |= InRoom(i); if (there && HeStands(b, HeGuards, 180f, PeekyState.Display)) { Set(b, Guards); Set(b, Drawn, false); Set(b, Behind_, false); } else if (went > 70f) { Set(b, Drawn, false); went = -1f; } } }
                if (Is(b, Guards)) { guards += b.Dt; bool stamps = false; for (int i = 0; i < 2; i++) stamps |= OnGlass(i) && Noise(i) > .6f; if (stamps || guards > GuardsFor) { if (guards > GuardsFor + 8f || !Seen(HeGuards)) { HeGoes(); Set(b, Guards, false); went = -1f; guards = 0f; } } await b.Frame(); continue; }
                if (went >= 0f) { await b.Frame(); continue; }
                if (up < 0) { if (Is(b, Behind_) && (idle += b.Dt) > 6f && !(He.Visible && Seen(He.Transform.position))) { HeGoes(); Set(b, Behind_, false); } await b.Frame(); continue; } idle = 0f;
                var a = At(up).Value; var back = a - Vent; back.y = 0f; var want = a + (back.sqrMagnitude > .3f ? back.normalized : Vector3.right) * 3f; want.y = 0f; if (Flat(a, Vent) < 1.8f) want = new Vector3(a.x + 3f, 0f, a.z);
                if (!Is(b, Behind_)) { if (HeStands(b, want, Yaw(want, a), PeekyState.Display)) Set(b, Behind_); await b.Frame(); continue; }
                var h = He.Transform ? He.Transform.position : want; if (Angle(up, h + Vector3.up * 1.7f) < 14f) { if ((spotted += b.Dt) > .7f) { Set(b, Behind_, false); Set(b, Drawn); went = 0f; await b.Frame(); continue; } } else spotted = 0f; // turned round after all: he bows out, and goes to look after the other one
                if ((next -= b.Dt) <= 0f && Flat(h, want) > .9f && Flat(h, a) > 2.4f) { next = .55f; var to = Vector3.MoveTowards(h, want, .75f); He.Teleport(to, Yaw(to, a)); b.Sfx("peeky_step_soft", to, .6f); }
                bool looks = low >= 0 && Plays(low) && At(low) is { y: < -3f } l && Flat(l, h) < 9f && Angle(low, h) < 10f; drawn = looks ? drawn + b.Dt : Mathf.Max(0f, drawn - b.Dt); if (drawn > DrawnBy) { drawn = 0f; went = 0f; Set(b, Drawn); He.SetPose("reach_low", .3f); } await b.Frame();
            }
        });
        /// <summary>It slips, it hangs for a second, it falls. Whoever holds his hand out below has it, on his own machine; else it lies there, and everybody has heard it.</summary>
        static void Falling(StoryContext c) => c.Beside(async b =>
        {
            await b.Until(() => Is(b, Falls)); if (Is(b, Down)) return; var g = Thing(b, "winding_handle", Vent + Vector3.up * .06f, 90f, "crank_falls"); Sound(b, "chain_link", Vent, .9f, "cap_crank_slip"); await b.Wait(Warns); b.Sfx("prop_drop", Vent, .6f); float t = 0f, floor = UnderVent.y; var from = Vent; bool mine = false; var end = new Vector3(Vent.x, floor + .05f, Vent.z);
            while (t < FallSeconds) { t += b.Dt; float k = Mathf.Clamp01(t / FallSeconds); if (g) { g.transform.position = Vector3.Lerp(from, end, k * k); g.transform.Rotate(260f * b.Dt, 90f * b.Dt, 0f); } if (k > .72f && catching?.Gripped == true) { mine = true; break; } await b.Frame(); } if (g) g.SetActive(false);
            if (mine) { G.Things?.Give(Crank); b.Sfx("item_pick", b.Me + Vector3.up * 1.3f, 1f); G.Player?.Shake(.05f, .2f); Do(b, "caught"); Say(b, I == 0 ? GotDanny : GotZoe); return; }
            if (!b.Decides) return; await b.Until(() => CrankOf() >= 0, Two ? 1f : .05f); if (CrankOf() >= 0) { Set(b, Down); return; } G.Things?.Place(Crank, Lies2, 60f); Sound(b, "handle_drop", UnderVent, 1f, "cap_handle"); Loud(b, UnderVent, .7f, I); Set(b, Down);
        });
        static StorySpot catching;

        /// <summary>Whoever is up there fetches it and lets it fall; whoever is below holds his hand out.</summary>
        static async Awaitable FetchOrCatch(StoryContext c)
        {
            bool Has() => G.Things != null && G.Things.Has(Crank); if (Auto) c.Beside(GlassBot); string goal = null; float near = 0f, all = 0f; bool heard = false, asked = false;
            c.Spot("two_drop", Vent + Vector3.up * .25f, "co2_05_ui_04", _ => Drops(c), .8f, 2.2f, once: false, when: () => Has() && !Is(c, Falls)); catching = c.Spot("two_catch", new Vector3(Vent.x, -3.4f, Vent.z), "co2_05_ui_05", null, 0f, 2.6f, once: false, when: () => c.Me.y < -3f && !Is(c, Down) && !Has()); c.OnLeave(() => catching = null);
            while (true)
            {
                bool below = c.Me.y < -3f && (CrankOf() == 1 - I || Two && At(1 - I) is { y: > -3f }); string now = Is(c, Down) ? "co2_05_ui_06" : below ? "co2_05_ui_02" : "co2_05_ui_01"; if (now != goal) { goal = now; if (now == "co2_05_ui_01") c.ObjectiveAt(now, G.Things?.HookPos(Crank) ?? AtDesk, "co2_05_ui_01_hint"); else c.ObjectiveAt(now, UnderVent); }
                if (below && !asked && At(1 - I) is { } o && Flat(o, Vent) < 3f && c.Near(UnderVent, 4f)) { asked = true; Say(c, I == 0 ? DropDanny : DropZoe); }
                if (c.Me.y < -3f && Is(c, Behind_) && OnGlass(1 - I) && !heard) { heard = true; c.Timeline((.1f, () => c.Sfx("foot_glass", At(1 - I) ?? Vent, .9f)), (1.2f, () => { c.Sfx("steps_above", He?.Transform ? He.Transform.position : Vent, 1f); c.Caption("co_cap_feet_two", (He?.Transform ? He.Transform.position : Vent) + Vector3.down * .5f, 3f); })); }
                // nobody drops it: something in a yellow shoe pushes it through
                near = Has() && c.Near(AtVent, 3f) ? near + c.Dt : 0f; if (near > ToeAfter && !Is(c, Falls)) Drops(c); all += c.Dt; if (c.Decides && !Is(c, Falls) && CrankOf() < 0 && all > NobodyFetches) { G.Things?.Take(Crank); Set(c, Falls); } await c.Frame();
            }
        }
        static void Drops(StoryContext c) { if (G.Things == null || !G.Things.Has(Crank)) return; G.Things.Take(Crank); Do(c, "drop"); }
        /** where it lies when nobody has caught it */ static Vector3 Lies2 => UnderVent + new Vector3(.4f, .03f, .2f);
        /// <summary>It has gone through the hole and nobody has it: the one who caught it has dropped out or was carried off, or the night went on from the disk. It lies below, where everybody is told to look, and not on its hook upstairs.</summary>
        static void StaysBelow(StoryContext c) => c.Beside(async b =>
        {
            float lost = 0f; while (true)
            {
                await b.Wait(.5f); if (!b.Decides || b.Two.Step > 0 || !Is(b, Falls) || G.Things == null || G.Coop is { Link: CoopLink.Reconnecting } || CrankOf() >= 0 || G.Things.Where(Crank) == ThingAt.Lies) { lost = 0f; continue; }
                if ((lost += .5f) < 4f) continue; lost = 0f; G.Things.Place(Crank, Lies2, 60f); Set(b, Down);
            }
        });
        static async Awaitable GlassBot(StoryContext c)
        {
            bool Has() => G.Things != null && G.Things.Has(Crank); while (true) // who is above and who is below can change in the middle
            {
                await c.Frame(); bool up = I == 0 || Alone; if (Is(c, Down) && CrankOf() >= 0) continue;
                if (up && !Is(c, Falls))
                {
                    if (!Has()) { if (CrankOf() >= 0) continue; var hook = G.Things?.Object(Crank) is { } o && o ? o.transform.position : AtDesk; using (c.Goal("interact", Crank, hook, 2f)) await c.Until(() => Has() || Is(c, Falls) || CrankOf() >= 0, 30f); continue; }
                    await BotTo(c, AtVent, .7f); await c.Wait(4f); using (c.Goal("interact", "two_drop", Vent + Vector3.up * .25f, 2.2f)) await c.Until(() => Is(c, Falls) || !Has(), 20f); continue;
                }
                if (up && !Alone) continue; await BotTo(c, UnderVent, .9f); if (!Is(c, Down)) using (c.Goal("hold", "two_catch", new Vector3(Vent.x, -3.4f, Vent.z), 2.4f)) await c.Until(() => Is(c, Down) || Alone && !Is(c, Falls));
                if (Is(c, Down) && CrankOf() < 0) { var at = G.Things?.Object(Crank) is { } o && o ? o.transform.position + Vector3.up * .07f : Lies2; using (c.Goal("interact", Crank, at, 2f)) await c.Until(() => CrankOf() >= 0, 30f); }
            }
        }
        static async Awaitable GotIt(StoryContext c)
        {
            bool told = false, steps = false; c.ObjectiveAt("co2_06_ui_01", I == CrankOf() ? AtWheel : AtBrake, "co2_06_ui_01_hint"); if (Auto && Two && I == 0) c.Beside(b => BotTo(b, AtBrake + Vector3.forward * 1.5f, 1.5f));
            while (true) { if (!steps && Is(c, Guards)) { steps = true; Sound(c, "peeky_step", HeGuards, .9f, "cap_peeky_step"); } if (!told && c.Room == "chapel" && Is(c, Guards) && (c.Looking(HeGuards + Vector3.up * 1.6f, 20f) || Since(c) > 60f)) { told = true; Say(c, I == 0 ? DoorDanny : DoorZoe); } await c.Frame(); }
        }
    }
}
