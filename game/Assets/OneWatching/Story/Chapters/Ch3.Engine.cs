using System;
using UnityEngine;
namespace OneWatching
{
    // c3.07 and c3.08. The work needs his back turned. Then there is light, and light only shows how close it was.
    public sealed partial class Ch3
    {
        const int Hall = 12; static readonly string[] hallIds = Hands12("hall_"), hallPose = { "stand", "look_over_shoulder", "arms_crossed", "stand", "hand_on_hip", "stand", "present", "stand", "arms_crossed", "stand", "look_over_shoulder", "stand" };
        static string[] Hands12(string name) { var a = new string[Hall]; for (int i = 0; i < a.Length; i++) a[i] = name + (i + 1).ToString("00"); return a; }
        /// <summary>Where they stand between the pallets at first, metres east and south of the engine: none in his way, none nearer than a room's width.</summary>
        static readonly Vector2[] hallAt = { new(-.9f, 9.6f), new(5.7f, 9.6f), new(8.4f, 8f), new(-2.7f, 6.8f), new(3.9f, 6.8f), new(-9f, 4f), new(8.7f, 2.8f), new(-8.4f, -2.4f), new(8.1f, -3.6f), new(6.6f, -6.8f), new(-5.4f, -7.6f), new(3f, -7.6f) };
        /// <summary>Where they stand when the lamps come on: three at arm's length behind him, four, five. x to his right, y behind him.</summary>
        static readonly Vector2[] ring = { new(-1.19f, .63f), new(-.09f, 1.35f), new(1.12f, .75f), new(-2.35f, -.08f), new(-1.38f, 1.9f), new(.96f, 2.15f), new(2.34f, .25f), new(-3.11f, 1.38f), new(-1.16f, 3.19f), new(.71f, 3.33f), new(2.36f, 2.45f), new(3.27f, .94f) };
        static IMannequin InHall(int i) => G.Enemies?.Mannequin(hallIds[i]);
        static void HallFigures() { for (int i = 0; i < Hall; i++) { var at = By("generator_main", hallAt[i].x, hallAt[i].y); Figure(hallIds[i], at, i * 47 % 360, hallPose[i]); } }
        static void ClearHall() { foreach (var id in hallIds) if (G.Enemies?.Mannequin(id) != null) G.Enemies.Despawn(id); }
        /// <summary>For Setup of every scene after the engine: it can be heard through two walls.</summary>
        public static void Hum(StoryContext c) { if (EngineOn) c.LoopAt("generator_loop", PropAt("generator", StoryContext.Pos("generator_main")) + Vector3.up * .8f, .5f, 26f); }
        static Vector3 Lever { get { var g = G.World?.Prop("generator"); var t = g ? Part(g.transform, "pull") : null; return t ? t.position : StoryContext.Up("generator_main", .95f) + StoryContext.At("generator_main").Forward * .5f; } }

        // ---- c3.07
        static void EngineSetup(StoryContext c)
        {
            Below(c, "generator_door", MusicState.Dread); if (c.Loading) WithCan(c); OpeningWaits(c); NineWaits(c); Candle(c); Angel(c); Crack(c); HallFigures(); Loosened(c);
        }
        /// <summary>The bar has pulled the gauze off his palm. A print, wet, and the roll under it. With blood reduced it is brown and dry, and it is there all the same.</summary>
        static void Loosened(StoryContext c)
        {
            if (!c.Get("starter_print", false)) return; var at = Lever; float yaw = StoryContext.At("generator_main").Yaw + 180f; c.Spawn("bandage_roll", new Vector3(at.x + .22f, StoryContext.Pos("generator_main").y + .005f, at.z - .12f), 35f, "gauze_starter", true); c.Spawn("blood_grip", at, yaw, "blood_starter", true);
        }
        static async Awaitable StartIt(StoryContext c)
        {
            if (EngineOn) return; c.Objective("c3_07_obj", "generator_fuel", "c3_07_ui_01_hint"); int awake = 0; float loud = -99f; bool warned = false, asked = false; float speed = c.ByDiff(.85f, 1.05f, 1.25f);
            var plate = Plate(c, "sign_starter", "plate_starter", "generator_main", .75f, 1.35f); c.Beside(async b => { await b.Until(() => b.Near("generator_main", 2.4f) || Flat(plate, b.Me) < 2.2f); if (b.First("c3_07_sign")) G.UI?.Toast(StoryContext.T("c3_07_sign"), 6f); });
            void Tells(string what)
            {
                loud = c.Now; switch (what)
                {
                    case "engine_fuel": awake = Mathf.Max(awake, 2); Once("c3_07_danny_01", .9f); c.Objective("c3_07_obj", "generator_valve", "c3_07_ui_01_hint"); break;
                    case "engine_valve": awake = Mathf.Max(awake, 4); c.Objective("c3_07_obj", "generator_main", "c3_07_ui_01_hint"); break;
                    case "engine_cranks": awake = Hall; if (!c.Get("starter_print", false)) { c.Set("starter_print", true); c.Sfx("cloth_move", Lever, .5f); Loosened(c); } Once("c3_07_danny_02", 1.6f); break;
                    case "engine_let_go": Once("c3_07_danny_03", .3f); if (c.Diff == Difficulty.Lost && !warned) { warned = true; c.Beside(Whirs); } break;
                    case "engine_wedge": Once("c3_07_danny_04", .7f); break;
                }
            }
            void Once(string line, float after) { if (c.First(line)) c.Beside(async b => { await b.Wait(after); if (!b.S.Speaking) await b.Say(line); }); }
            // Whoever can be heard is visited. Whoever is quiet for a while is forgotten, one after the other and only where he does not look.
            c.Beside(async b =>
            {
                while (!EngineOn)
                {
                    await b.Wait(.3f); bool quiet = b.Now - loud > 12f; int want = quiet ? 0 : awake, hunting = 0; for (int i = 0; i < Hall; i++) if (InHall(i) is { State: MannequinState.Hunting }) hunting++;
                    if (quiet) { for (int i = 0; i < Hall; i++) if (InHall(i) is { State: MannequinState.Hunting } m && !Shown(m.Transform.position)) { m.State = MannequinState.Prop; break; } continue; }
                    if (hunting >= want) continue; int best = -1; float d = float.MaxValue; for (int i = 0; i < Hall; i++) if (InHall(i) is { State: MannequinState.Prop } m) { float q = Flat(m.Transform.position, b.Me); if (q < d && q > 3f && !Shown(m.Transform.position)) { d = q; best = i; } }
                    if (best >= 0) { var go = InHall(best); go.Speed = speed; go.State = MannequinState.Hunting; }
                }
            });
            c.Beside(async b => { await b.Until(() => Fuelled); await b.Wait(8f); if (!asked) { asked = true; b.Question("c3_07_chat_01"); } });
            await c.StartEngine(Tells); c.Done();
        }
        /// <summary>Lost: somebody has turned the valve back a quarter, and goes away along the pipes.</summary>
        static async Awaitable Whirs(StoryContext c) { Vector3 from = StoryContext.Up("generator_valve", 1.7f), to = By("generator_fuel", -1f, -1f, 2.6f); c.Sfx("valve_squeak", from, .7f); for (int i = 0; i < 4; i++) { await c.Wait(1.1f); c.Sfx("lens_focus", Vector3.Lerp(from, to, i / 3f), .5f - i * .1f); } }

        // ---- c3.08
        static void LightsSetup(StoryContext c)
        {
            // The first seconds are still dark: the engine has caught, and nothing hangs on it yet. Whoever loads here has them behind him.
            Below(c, "generator_main", MusicState.None, c.Loading || c.Early ? LightPreset.Generator : LightPreset.Blackout); Candle(c); Angel(c); Crack(c); Hum(c); Loosened(c); HallFigures(); No3(c); if (c.Loading || c.Early) Gather(c);
        }
        static bool Fits(Vector3 at) => !Physics.CheckCapsule(at + Vector3.up * .5f, at + Vector3.up * 1.6f, .24f, ~0, QueryTriggerInteraction.Ignore);
        /// <summary>They have come as far as they came, and that is an arm's length. The engine is in front of him, so they are behind him; if he has walked off, behind him all the same.</summary>
        static void Gather(StoryContext c)
        {
            Vector3 main = StoryContext.Pos("generator_main"), me = c.Me, look = G.Player?.LookDir ?? Vector3.forward; bool there = Flat(me, main) < 1.3f; Vector3 centre = there || !Among(c.Room, "generator") ? main : me, f = there || !Among(c.Room, "generator") ? StoryContext.At("generator_main").Forward : Flatten(look), r = Vector3.Cross(Vector3.up, f); int holds = c.NG ? 4 : -1;
            for (int i = 0; i < Hall; i++)
            {
                var m = InHall(i); if (m == null) continue; var at = centre + r * ring[i].x - f * ring[i].y; m.State = MannequinState.Prop; if (Shown(m.Transform.position) || Flat(at, me) < .95f || !Fits(at)) { if (Flat(m.Transform.position, me) < 5f) { m.TurnHeadTo(G.Player?.EyePos ?? me); m.SetPose("wave_low"); } continue; }
                m.Teleport(at, YawTo(at, me)); m.SetPose(i % 3 == 1 ? "reach" : "wave_low"); m.TurnHeadTo(G.Player?.EyePos ?? me); if (i == holds) c.Spawn("fuel_can", at + m.Transform.right * .3f + m.Transform.forward * .12f + Vector3.up * .5f, YawTo(at, me), "their_can", true);
            }
        }
        static async Awaitable LightsOn(StoryContext c)
        {
            string version = c.Version("10"); bool calm = On(Cfg.ReduceFlicker); c.Objective("c3_08_obj", "studio_door", "c3_08_obj_hint"); c.Clip("N07", () => (InHall(1)?.Transform.position ?? StoryContext.Pos("generator_main")) + Vector3.up * 1.4f, 32f, 9f); bool Out() => !Among(c.Room, "generator");
            WhenFilmed(c, "N07", (.3f, "c3_08_n07_01"), (1.2f, "c3_08_n07_02"), (2.2f, "c3_08_n07_03"), (3.6f, "c3_08_n07_04"), (5f, "c3_08_n07_05"), (6.4f, "c3_08_n07_06"), (8.2f, "c3_08_n07_07"), (10f, "c3_08_n07_08"), (12f, "c3_08_n07_09"), (14f, "c3_08_n07_10"));
            if (!c.Loading && !c.Early)
            {
                // It coughs twice. In between it is as dark as before, and that is when they take the last step.
                foreach (var id in hallIds) if (G.Enemies?.Mannequin(id) is { } m) m.State = MannequinState.Prop;
                if (!calm) { c.Power("generator", .12f, .15f); await c.Wait(.5f); c.Power("generator", 0f, .1f); await c.Wait(.5f); Gather(c); await c.Wait(1.2f); c.Power("generator", .18f, .2f); c.Sfx("generator_pull", Lever, .6f); await c.Wait(.6f); c.Power("generator", 0f, .1f); await c.Wait(1.6f); } else { Gather(c); await c.Wait(2.4f); }
                c.Sfx("breaker_clunk", StoryContext.Up("generator_panel", 1.4f)); c.Light(LightPreset.Generator, 2.4f); await c.Wait(.4f); c.Sfx("power_up", Lever, .8f);
            }
            if (c.First("c3_08_danny_01")) { c.Music(MusicState.MallDay, .4f); c.Beside(async b => { await b.Wait(4.2f); b.Music(MusicState.None, .05f); }); await c.Wait(1.3f); await c.Say("c3_08_danny_01"); }
            c.Aside("mind_mom_20"); if (version == "obey-") Clear(c); else if (version == "care-" && !c.Get(FallenUp, false) && InHall(1) is { } near)
            {
                // The one he stepped over in the store has got up by itself. It stands nearest, and the paper tag is still on its foot.
                if (Stock(Fallen) != null) G.Enemies.Despawn(stockIds[Fallen]); near.SetPose("reach_low"); c.Spawn("tag_foot", near.Transform.position + near.Transform.right * .12f + near.Transform.forward * .1f + Vector3.up * .06f, near.Transform.eulerAngles.y, "tag_risen", true);
            }
            c.Beside(async b => { await b.Wait(5.5f); if (version == "care+") return; var at = By("generator_fuel", -1.35f, 4.35f); if (!Shown(at)) Figure("hall_door", at, 90f, "peek_fingers"); });
            // Then he turns round.
            c.Beside(async b => { await b.Until(() => { for (int i = 0; i < Hall; i++) if (InHall(i) is { } m && Flat(m.Transform.position, b.Me) < 5f && Shown(m.Transform.position) && b.Looking(m.Transform.position + Vector3.up * 1.4f, 20f)) return true; return false; }); await b.Wait(1.1f); await Quiet(b); if (b.First("c3_08_danny_02")) await b.Say("c3_08_danny_02"); await b.Idle(20f); if (!Out() && b.First("c3_08_danny_03")) await b.Say("c3_08_danny_03"); });
            c.Beside(async b => { await b.Until(() => { for (int i = 0; i < Hall; i++) if (InHall(i) is { } m && Flat(m.Transform.position, b.Me) < .75f) return true; return false; }); await Quiet(b); if (b.First("c3_08_danny_03")) await b.Say("c3_08_danny_03"); });
            // Whoever goes from one to the next and looks at each is somebody who wants to know.
            int near4 = 0; ulong met = 0; c.Beside(async b => { while (true) { await b.Wait(.25f); for (int i = 0; i < Hall; i++) if ((met >> i & 1) == 0 && InHall(i) is { } m && Flat(m.Transform.position, b.Me) < 1.5f && b.Looking(m.Transform.position + Vector3.up * 1.4f, 18f)) { met |= 1ul << i; near4++; } } });
            using var g = c.Goal("goto", "studio_center", StoryContext.Pos("studio_center"), 3f); await c.Until(Out); c.Probe("round_them", near4 >= 5); c.Done();
        }
        /// <summary>For somebody who does not do as he is told: the short way stands open. They have made room for him.</summary>
        static void Clear(StoryContext c)
        {
            Vector3 from = StoryContext.Pos("generator_main"), to = No3Door; for (int i = 0; i < Hall; i++) if (InHall(i) is { } m) { var p = m.Transform.position; var way = Flatten(to - from); float along = Vector3.Dot(p - from, way); var off = p - from - way * along; off.y = 0f; if (along < .4f || off.magnitude > 1.1f || Shown(p)) continue; var at = p + (off.sqrMagnitude > .01f ? off.normalized : Vector3.Cross(Vector3.up, way)) * 1.3f; if (Fits(at)) m.Teleport(at, YawTo(at, c.Me)); }
        }
        static void LightsEnd(StoryContext c) => c.Light(LightPreset.Generator);

        // ---- No. 3
        /// <summary>The door from the engine to the studio.</summary>
        static Vector3 No3Door => By("generator_fuel", -1.1f, 3f);
        /// <summary>Menswear, bottle-green, on his face in the doorway. He can be stood up as long as the engine runs, and then he has his back to the wall for the rest of the night. For every scene after the engine, also in chapters 4 and 5.</summary>
        public static void No3(StoryContext c)
        {
            if (!EngineOn || G.Layout == null || !G.Layout.Has("generator_fuel")) return; bool up = c.Get(No3Up, false); var at = No3Door; var wall = By("generator_fuel", -1.45f, 1.65f); if (up) { StandsAt(c, wall, 90f); return; }
            var he = Figure("no_3", at, 90f, "lie_front", MannequinState.Prop, 3); if (he == null) return; var s = c.Spot("no_3", at + Vector3.up * .35f, "c3_08_ui_01", _ =>
            {
                c.Set(No3Up, true); c.Return("c3.08"); c.S.Progress(); c.Sfx("cloth_move", at + Vector3.up * .5f, .8f); c.Sfx("mannequin_hand", at + Vector3.up, .45f); he.SetPose("stand", .7f); he.Teleport(at, YawTo(at, c.Me)); c.Beside(async b => { await b.Wait(1f); b.Sfx("cloth_move", at + Vector3.up * 1.7f, .4f); await Quiet(b, 4f); await b.Say("c3_08_danny_04"); b.Chat("mind_chat_10", 20f); await b.Until(() => !InView(at + Vector3.up) && !InView(wall + Vector3.up) && Flat(at, b.Me) > 3f); he.Teleport(wall, 90f); });
            }, 4f, 1.9f); s.NeedsHands = true;
            c.Beside(async b => { await Noticed(b, () => at + Vector3.up * .3f, 5f, 1f, 24f); await b.Until(() => s.Uses > 0 || Flat(at, b.Me) > 9f || !Among(b.Room, "generator studio_1996")); if (s.Uses == 0 && b.First("no_3_left")) G.Run?.Mind.Note(Habit.CARE, false, "c3.08.return"); });
        }
        /// <summary>For other places: No. 3 stands there, back to the wall, if he was stood up. Call it in Setup, before the player can see the place. Nobody ever sees him move.</summary>
        public static IMannequin StandsAt(StoryContext c, Vector3 at, float yaw) { if (!c.Get(No3Up, false)) return null; var m = Figure("no_3", at, yaw, "stand", MannequinState.Prop, 3); if (m != null && Flat(m.Transform.position, at) > .3f && !Shown(m.Transform.position) && !Shown(at)) { m.SetPose("stand"); m.Teleport(at, yaw); } return m; }
    }
}
