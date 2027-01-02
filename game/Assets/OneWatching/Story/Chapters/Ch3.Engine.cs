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
            if (EngineOn) return; c.Objective("c3_07_obj", "generator_fuel", "c3_07_ui_01_hint"); int awake = 0; float loud = -99f; bool warned = false, asked = false, teaching = false; float speed = c.ByDiff(.85f, 1.05f, 1.15f);
            // Whoever has died at it once meets fewer of them, and on Viewer the first one of every attempt only comes and stands there.
            bool again = G.Game is { DeathsHere: > 0 }; float far = c.ByDiff(6.5f, 5f, 3f); /* so near none of them starts to walk: he hears it come */ int most = again ? c.ByDiff(1, 2, Hall) : Hall; /* before the valve holds, one at a time, and none at all once he has died at it twice (not on Lost): his eyes are on his hands there */ int early = c.Diff == Difficulty.Lost ? 2 : G.Game is { DeathsHere: > 1 } ? 0 : 1; if (again && c.Diff == Difficulty.Viewer) c.Keep("engine_taught", false);
            var plate = Plate(c, "sign_starter", "plate_starter", "generator_main", .75f, 1.35f); c.Beside(async b => { await b.Until(() => b.Near("generator_main", 2.4f) || Flat(plate, b.Me) < 2.2f); if (b.First("c3_07_sign")) G.UI?.Toast(StoryContext.T("c3_07_sign"), 6f); });
            void Tells(string what)
            {
                loud = c.Now; switch (what)
                {
                    case "engine_fuel": awake = Mathf.Max(awake, Airy > 0f ? 1 : early); Once("c3_07_danny_01", .9f); c.Objective("c3_07_obj", Airy > 0f ? "hide_gen_block" : "generator_valve", "c3_07_ui_01_hint"); break;
                    case "engine_bleed": loud = -99f; /* the pump is still: whoever came for the knocking has lost him, until the valve hisses */ awake = Mathf.Max(awake, early); c.Keep("engine_bled", true); c.Objective("c3_07_obj", "generator_valve", "c3_07_ui_01_hint"); break;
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
                    await b.Wait(.3f); bool quiet = b.Now - loud > 12f; if (teaching) continue; bool taught = b.Get("engine_taught", false); int want = quiet ? 0 : taught ? Mathf.Min(awake, most) : Mathf.Min(awake, 1), hunting = 0; for (int i = 0; i < Hall; i++) if (InHall(i) is { State: MannequinState.Hunting }) hunting++;
                    if (quiet) { for (int i = 0; i < Hall; i++) if (InHall(i) is { State: MannequinState.Hunting } m && !Shown(m.Transform.position)) { m.State = MannequinState.Prop; break; } continue; }
                    if (hunting >= want) continue; int best = -1; float d = float.MaxValue; for (int i = 0; i < Hall; i++) if (InHall(i) is { State: MannequinState.Prop } m) { float q = Flat(m.Transform.position, b.Me); if (q < d && q > far && !Shown(m.Transform.position)) { d = q; best = i; } }
                    if (best >= 0) { var go = InHall(best); go.Speed = speed; go.Lethal = taught; go.State = MannequinState.Hunting; b.Sfx("mannequin_scrape", go.Transform.position, .9f); if (!taught) { teaching = true; b.Beside(async t => { try { await StandsBehindHim(t, go); } finally { teaching = false; } }); } }
                }
            });
            c.Beside(async b => { await b.Until(() => Fuelled); await b.Wait(8f); if (!asked) { asked = true; b.Question("c3_07_chat_01"); } });
            if (!c.Speedrun && !c.Get("engine_bled", false)) { await c.Wait(.2f); NightWork.Now?.RanDry(); c.Beside(Bubbles); }
            await c.StartEngine(Tells); c.Done();
        }
        static float Airy => NightWork.Now?.Engine.Air ?? 0f;
        /// <summary>Whoever bleeds a line looks into a glass as wide as a thumb and at nothing else. While there is air in it one sees bubbles. When it runs clear it is a small dark mirror.</summary>
        static async Awaitable Bubbles(StoryContext c)
        {
            await c.Until(() => EngineOn || Fuelled && Airy is > 0f and < .93f); if (EngineOn) return; c.Caption("c3_07_cap_01", NightWork.Now.Bleeds, 2.2f); c.TrySay("c3_07_danny_05"); await c.Until(() => EngineOn || Airy < .45f); if (EngineOn) return; c.Caption("c3_07_cap_02", NightWork.Now.Bleeds, 2f); await c.Until(() => EngineOn || Airy <= .12f); if (EngineOn) return; c.Caption("c3_07_cap_03", StoryContext.Up("hide_gen_block", 1f), 2f);
            bool behind = false; for (int i = 0; i < Hall; i++) if (InHall(i) is { State: MannequinState.Hunting } m && Flat(m.Transform.position, c.Me) < 4.5f && !Shown(m.Transform.position)) behind = true; if (!behind) return; await Quiet(c, 2f); if (c.First("c3_07_danny_06")) c.TrySay("c3_07_danny_06");
        }
        /// <summary>Once in a night, before any of them may touch him: one comes, he hears every step of it, and it stops two metres behind his back and waits there. Whoever turns round has understood the room. Whoever goes on working has been told, and from then on they take hold.</summary>
        static async Awaitable StandsBehindHim(StoryContext c, IMannequin m)
        {
            bool There() => m.Transform && Flat(m.Transform.position, c.Me) < 2.7f; bool came = await c.Until(() => EngineOn || !m.Transform || There(), 22f); if (EngineOn || !m.Transform) return;
            if (!came) { await c.Until(() => EngineOn || !m.Transform || !Shown(m.Transform.position), 20f); if (!EngineOn && m.Transform) m.State = MannequinState.Prop; return; } // nobody came near, and nobody has been told anything: the next one is the first
            Vector3 at = m.Transform.position + Vector3.up * 1.2f; c.Sfx("mannequin_hand", at, 1f, .85f); c.Caption("bark_cap_scrape_near", at, 3f); await c.Wait(.5f); if (!c.S.Speaking && !Shown(m.Transform.position)) c.TrySay("bark_moved_06");
            c.Keep("engine_taught", true); // he sees it, or he has had the time of two breaths to look
            bool saw = await c.Until(() => EngineOn || !m.Transform || Shown(m.Transform.position), 6f); if (EngineOn || !m.Transform) return; if (saw) { c.S.Progress(); await c.Wait(.6f); if (!c.S.Speaking && c.First("engine_saw")) c.TrySay("bark_moved_04"); await c.Until(() => EngineOn || !m.Transform || !Shown(m.Transform.position), 20f); await c.Wait(2f); }
            else { c.Sfx("mannequin_hand", at, 1f, 1.1f); await c.Wait(2f); }
            if (Airy > 0f) { await c.Until(() => EngineOn || !m.Transform || Airy <= 0f, 30f); if (m.Transform && m.State == MannequinState.Hunting) m.State = MannequinState.Prop; } // with both hands on the pump nobody is taken: that is where he is being told. Then it is one of the hall again, and stands where it stands
            if (m.Transform) m.Lethal = true;
        }
        /// <summary>Lost: somebody has turned the valve back a quarter, and goes away along the pipes.</summary>
        static async Awaitable Whirs(StoryContext c) { Vector3 from = StoryContext.Up("generator_valve", 1.7f), to = By("generator_fuel", -1f, -1f, 2.6f); c.Sfx("valve_squeak", from, .7f); for (int i = 0; i < 4; i++) { await c.Wait(1.1f); c.Sfx("lens_focus", Vector3.Lerp(from, to, i / 3f), .5f - i * .1f); } }

        // ---- c3.08
        static void LightsSetup(StoryContext c)
        {
            // The first seconds are still dark: the engine has caught, and nothing hangs on it yet. Whoever loads here has them behind him.
            Below(c, "generator_main", MusicState.None, c.Loading || c.Early ? LightPreset.Generator : LightPreset.Blackout); Candle(c); Angel(c); Crack(c); Hum(c); Loosened(c); HallFigures(); No3(c); if (c.Loading || c.Early) Gather(c);
            if (c.Loading && !c.Speedrun && c.Version("10") != "obey-" && G.Layout?.Doors.TryGetValue("d_studio_gen", out var d) == true) for (int i = 0; i < 2; i++) if (InHall(Hall - 1 - i) is { } m) { var at = d.Pos + inFrame[i]; m.Teleport(at, YawTo(at, at + Vector3.right)); m.SetPose(i == 0 ? "stand" : "look_over_shoulder"); } // whoever comes back here finds the door barred as he left it
        }
        static bool Fits(Vector3 at) => !Physics.CheckCapsule(at + Vector3.up * .5f, at + Vector3.up * 1.6f, .24f, ~0, QueryTriggerInteraction.Ignore);
        /// <summary>They have come as far as they came, and that is an arm's length. The engine is in front of him, so they are behind him; if he has walked off, behind him all the same.</summary>
        static void Gather(StoryContext c)
        {
            if (c.Version("10") == "obey+") { Reserved(c); return; }
            Vector3 main = StoryContext.Pos("generator_main"), me = c.Me, look = G.Player?.LookDir ?? Vector3.forward; bool there = Flat(me, main) < 1.3f; Vector3 centre = there || !Among(c.Room, "generator") ? main : me, f = there || !Among(c.Room, "generator") ? StoryContext.At("generator_main").Forward : Flatten(look), r = Vector3.Cross(Vector3.up, f); int holds = c.NG ? 4 : -1;
            for (int i = 0; i < Hall; i++)
            {
                var m = InHall(i); if (m == null) continue; var at = centre + r * ring[i].x - f * ring[i].y; m.State = MannequinState.Prop; if (Shown(m.Transform.position) || Flat(at, me) < .95f || !Fits(at)) { if (Flat(m.Transform.position, me) < 5f) { m.TurnHeadTo(G.Player?.EyePos ?? me); m.SetPose("wave_low"); } continue; }
                m.Teleport(at, YawTo(at, me)); m.SetPose(i % 3 == 1 ? "reach" : "wave_low"); m.TurnHeadTo(G.Player?.EyePos ?? me); if (i == holds) c.Spawn("fuel_can", at + m.Transform.right * .3f + m.Transform.forward * .12f + Vector3.up * .5f, YawTo(at, me), "their_can", true);
            }
        }
        // ---- slot 10, for somebody who does as he is told: they have kept a place for him
        /// <summary>The middle of the ring, on the short way to the studio. Two stand between it and the engine and show him where to, eight stand round it, two wait behind those. Open are the side he comes from, the side to the studio, and one more.</summary>
        static Vector3 KeptPlace => StoryContext.Pos("generator_main") + new Vector3(-3.8f, 0f, 1.4f); const float KeptRing = 1.55f, KeptClose = 1.12f; static readonly float[] kept = { 33f, 66f, 99f, 131f, 197f, 229f, 295f, 327f };
        static Vector3 Kept(int i, float radius) { var way = Flatten(No3Door - KeptPlace); if (i < kept.Length) return KeptPlace + Quaternion.Euler(0f, kept[i], 0f) * way * radius; Vector3 main = StoryContext.Pos("generator_main"), to = Flatten(KeptPlace - main); int k = i - kept.Length; return k switch { 0 => main + to * 2.2f + Vector3.Cross(Vector3.up, to) * .95f, 1 => main + to * 1.2f - Vector3.Cross(Vector3.up, to) * .95f, _ => KeptPlace + Quaternion.Euler(0f, k == 2 ? 240f : 284f, 0f) * way * 2.7f }; }
        /// <summary>He turns round, and they do not look at him. All of them look at a square of tape on the floor, the one he stood on this morning.</summary>
        static void Reserved(StoryContext c)
        {
            var middle = KeptPlace; Ch1.TapeSquare(c, middle, YawTo(middle, No3Door), true); int holds = c.NG ? 4 : -1; for (int i = 0; i < Hall; i++)
            {
                var m = InHall(i); if (m == null) continue; var at = Kept(i, KeptRing); m.State = MannequinState.Prop; if (Shown(m.Transform.position) || Shown(at) || Flat(at, c.Me) < .95f || !Fits(at)) { m.TurnHeadTo(middle); continue; } bool shows = i - kept.Length is 0 or 1;
                m.Teleport(at, shows ? YawTo(StoryContext.Pos("generator_main"), middle) + (i % 2 == 0 ? -70f : 70f) : YawTo(at, middle)); m.SetPose(shows ? "present" : "stand"); m.TurnHeadTo(middle + Vector3.up * .05f); if (i == holds) c.Spawn("fuel_can", at + m.Transform.right * .3f + m.Transform.forward * .12f + Vector3.up * .5f, YawTo(at, middle), "their_can", true);
            }
        }
        /// <summary>Whoever goes round it goes round it, and they go on looking at the floor. Whoever stands on it for one second has been waited for: every head he does not see turns to him, and each comes the one step. The way he came is shut then; two ways out are left, and he has to squeeze.</summary>
        static async Awaitable StandsOnIt(StoryContext c)
        {
            var middle = KeptPlace; Prints.Put(c, ("c1_02_note_02", middle, 3.5f)); float t = 0f; while (t < 1f) { await c.Frame(); t = Flat(c.Me, middle) < .52f ? t + c.Dt : 0f; }
            int shuts = -1; var came = Kept(3, 1f) + Kept(4, 1f) - middle * 2f; var stepped = new bool[Hall]; float until = c.Now + 14f; Vector3 eye = Vector3.zero;
            while (c.Now < until && Flat(c.Me, middle) < KeptRing + .4f)
            {
                eye = G.Player?.EyePos ?? c.Me; for (int i = 0; i < Hall; i++)
                {
                    if (stepped[i] || InHall(i) is not { } m || Shown(m.Transform.position)) continue; Vector3 at; if (Flat(m.Transform.position, middle) > 3f) { m.TurnHeadTo(eye); continue; } if (i < kept.Length) at = Kept(i, KeptClose); else if (shuts < 0) at = middle + Flatten(came) * KeptClose; else { m.TurnHeadTo(eye); continue; }
                    if (Shown(at) || Flat(at, c.Me) < .5f || !Fits(at)) { m.TurnHeadTo(eye); continue; } if (i >= kept.Length) shuts = i; stepped[i] = true; m.Teleport(at, YawTo(at, c.Me)); m.SetPose(i % 3 == 1 ? "reach_low" : "wave_low"); m.TurnHeadTo(eye); c.Sfx("mannequin_hand", at + Vector3.up, .35f, .9f + i * .015f); await c.Wait(.09f);
                }
                await c.Wait(.2f);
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
                if (c.Speedrun) Gather(c); else if (!calm) { c.Power("generator", .12f, .15f); await c.Wait(.5f); c.Power("generator", 0f, .1f); await c.Wait(.5f); Gather(c); await c.Wait(1.2f); c.Power("generator", .18f, .2f); c.Sfx("generator_pull", Lever, .6f); await c.Wait(.6f); c.Power("generator", 0f, .1f); await c.Wait(1.6f); } else { Gather(c); await c.Wait(2.4f); }
                c.Sfx("breaker_clunk", StoryContext.Up("generator_panel", 1.4f)); c.Light(LightPreset.Generator, c.Speedrun ? .6f : 2.4f); if (!c.Speedrun) { foreach (var id in work) if (Lamp(id) is { } l) l.On = false; c.Beside(OneByOne); if (version != "obey-") c.Beside(b => TwoAtTheDoor(b, calm, Out)); await c.Wait(.4f); } c.Sfx("power_up", Lever, .8f);
            }
            else if (c.Loading && !c.Speedrun && version != "obey-") c.Beside(b => TwoAtTheDoor(b, calm, Out));
            if (c.First("c3_08_danny_01")) { c.Music(MusicState.MallDay, .4f); c.Beside(async b => { await b.Wait(4.2f); b.Music(MusicState.None, .05f); }); if (!c.Speedrun) await c.Wait(1.3f); await c.Say("c3_08_danny_01"); }
            c.Beside(SomebodyComes); if (version is not ("obey+" or "obey-")) c.Beside(b => HoldsHim(b, Out)); c.Aside("mind_mom_20"); if (version == "obey+") c.Beside(StandsOnIt); if (version == "obey-") Clear(c); else if (version == "care-" && !c.Get(FallenUp, false) && InHall(1) is { } near)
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
        static readonly string[] work = { "gen_work_3", "gen_work_4", "gen_work_2", "gen_work_1" };
        /// <summary>The work lamps take the current one after the other, the far one first. Each shows a place where one of them stood, and nobody stands there. The last one hangs over him.</summary>
        static async Awaitable OneByOne(StoryContext c)
        {
            await c.Wait(.5f); for (int i = 0; i < work.Length; i++) { if (Lamp(work[i]) is { } l) { l.On = true; c.Sfx("breaker_clunk", l.Position, .45f + i * .15f, 1f - i * .04f); } await c.Wait(i == work.Length - 2 ? 1.5f : 1.05f); }
        }
        static readonly Vector3[] inFrame = { new(.75f, 0f, -.36f), new(.75f, 0f, .36f) }, aside = { new(1.5f, 0f, -1.5f), new(1.5f, 0f, 1.5f), new(.6f, 0f, -1.6f), new(.6f, 0f, 1.5f), new(2.5f, 0f, -.9f), new(2.5f, 0f, .9f) };
        /// <summary>The door to the studio, and two of them in it, side by side, as if they had been told to. It is light and nobody can move, so he has to lift them out of the way himself. But the engine carries more than it likes: each time he lets go of one it coughs, and a breath later the light is gone for a moment. Whoever has his eyes on the one he has put away keeps it there; whoever looks at the next one already has the first back in its place. After the second he can also just go. Twice each, then they have had enough. The other door of the hall stands open all the time.</summary>
        static async Awaitable TwoAtTheDoor(StoryContext c, bool calm, Func<bool> gone)
        {
            if (G.Layout?.Doors.TryGetValue("d_studio_gen", out var d) != true) return; Vector3 door = d.Pos; var who = new[] { InHall(Hall - 1), InHall(Hall - 2) }; if (who[0] == null || who[1] == null) return; var stands = new bool[2]; var back = new int[2]; float from = c.Now;
            bool Free(Vector3 at) => !InView(at + Vector3.up) && Flat(at, c.Me) > .75f;
            void Put(int i, Vector3 at, string pose) { who[i].SetPose(pose); who[i].Teleport(at, YawTo(at, at + Vector3.right)); who[i].TurnHeadTo(G.Player?.EyePos ?? c.Me); }
            // to his own side, and never where Danny himself stands or the other one
            Vector3 Aside(int i) { for (int k = i; k < aside.Length; k += 2) if (Flat(door + aside[k], c.Me) > .8f && Flat(door + aside[k], who[1 - i].Transform.position) > .6f && Fits(door + aside[k])) return door + aside[k]; return door + aside[i + 4]; }
            while (!(stands[0] && stands[1])) { for (int i = 0; i < 2; i++) { var at = door + inFrame[i]; if (!stands[i] && Flat(who[i].Transform.position, at) < .2f) stands[i] = true; if (stands[i] || InView(who[i].Transform.position + Vector3.up) && Shown(who[i].Transform.position) || !Free(at) && Shown(at) || Flat(at, c.Me) < 1.5f) continue; stands[i] = true; Put(i, at, i == 0 ? "stand" : "look_over_shoulder"); } if (gone() || c.Now - from > 12f) break; await c.Frame(); }
            if (!stands[0] && !stands[1]) return; int moved = -1; float cough = 0f; bool talked = false;
            for (int k = 0; k < 2; k++) { int i = k; if (!stands[i]) continue; c.Spot("door_figure_" + (i + 1), door + inFrame[i] + Vector3.up * 1.2f, "c3_08_ui_03", _ => { stands[i] = false; moved = i; cough = .5f; c.Sfx("mannequin_scrape", door + inFrame[i] + Vector3.up * .3f, .8f); Put(i, Aside(i), "stand"); c.S.Progress(); }, 1.1f, 2f, false, () => stands[i]); }
            c.Beside(async b => { await b.Until(() => gone() || Flat(door, b.Me) < 3.2f); for (float t = 0f; !gone() && t < 34f; t += b.Dt) await b.Frame(); if (!gone() && (stands[0] || stands[1])) G.UI?.Toast(StoryContext.T("c3_08_ui_03_hint"), 7f); });
            c.Beside(async b =>
            {
                while (!gone())
                {
                    await b.Frame(); if (Flat(door, b.Me) > 4.5f) continue; if (cough > 0f && moved >= 0 && (stands[0] || stands[1])) { using var look = b.Goal("look", "door_figure_aside", who[moved].Transform.position + Vector3.up * 1.3f); await b.Until(() => gone() || cough <= 0f, 8f); continue; }
                    int next = stands[0] ? 0 : stands[1] ? 1 : -1; if (next < 0 || cough > 0f) continue; using var use = b.Goal("interact", "door_figure_" + (next + 1), who[next].Transform.position + Vector3.up * 1.2f, 1.6f); await b.Until(() => gone() || !stands[next], 20f);
                }
            });
            while (!gone())
            {
                await c.Frame(); if (cough <= 0f) continue; await c.Wait(cough); c.Sfx("generator_pull", Lever, .8f); await c.Wait(1.25f); c.Power("generator", calm ? .35f : 0f, calm ? .35f : .08f); await c.Wait(calm ? .5f : .3f);
                for (int i = 0; i < 2; i++) { var at = door + inFrame[i]; if (stands[i] || back[i] >= 2 || InView(who[i].Transform.position + Vector3.up * 1.3f) || Flat(at, c.Me) < .7f || gone()) continue; back[i]++; stands[i] = true; Put(i, at, "reach"); c.Sfx("mannequin_hand", at + Vector3.up, .9f); if (!talked) { talked = true; c.Beside(async b => { await b.Wait(.7f); await Quiet(b, 4f); if (!gone() && b.First("c3_08_danny_06")) await b.Say("c3_08_danny_06"); }); } }
                await c.Wait(.15f); c.Power("generator", 1f, .2f); cough = 0f;
            }
        }
        /// <summary>What the current is good for as well. Somebody has stood in the cabin upstairs since the chapel, and now it moves.</summary>
        static async Awaitable SomebodyComes(StoryContext c)
        {
            if (!c.Get(LiftWaits, false) || c.Speedrun) return; await c.Wait(2.5f); var top = Shaft(4.5f); int runs = c.LoopAt("lift_move_loop", top, .6f, 34f); c.Caption("c3_08_cap_02", Shaft(2f), 3.2f); c.Set(LiftWaits, false); await c.Wait(5f); G.Audio?.StopLoop(runs, .5f); c.Sfx("lift_stop", Shaft(1f), .8f); await c.Wait(.8f); c.Sfx("lift_ding", Shaft(2f), .7f);
        }
        /// <summary>He wants to go, and he is held: a hand has hooked itself into the strap of his bag, as a coat gets caught on a door handle. It does not pull, he does. Whoever steps back towards it is free at once. They cannot move, it is light; it is only where the hand was when it became light.</summary>
        static async Awaitable HoldsHim(StoryContext c, Func<bool> gone)
        {
            if (c.Speedrun || c.Get("strap_slipped", false)) return; await c.Wait(.6f); IMannequin hand = null; float d = 1.9f;
            // one he does not see: as soon as he turns to go, that is one of those behind him
            Vector3 stood = c.Me; while (hand == null) { for (int i = 0; i < Hall - 2; i++) if (InHall(i) is { } m && Flat(m.Transform.position, c.Me) < d && !Shown(m.Transform.position)) { d = Flat(m.Transform.position, c.Me); hand = m; } if (gone() || hand == null && Flat(stood, c.Me) > 3f) return; if (hand == null) await c.Frame(); }
            hand.SetPose("reach"); Vector3 at = hand.Transform.position, strap = at + Vector3.up * 1.25f; float rope = Mathf.Max(1.3f, d + .25f), taut = 0f, slack = 0f, next = 0f, all = 0f; bool said = false, told = false; System.IDisposable way = null; bool pushed = false;
            try
            {
                while (!gone())
                {
                    await c.Frame(); var p = G.Player; if (p == null) return; float now = Flat(at, c.Me); all += c.Dt; if (now > rope + 1.6f) return; // something else has moved him: a stumble, a menu
                    if (now > rope - .12f)
                    {
                        if (taut == 0f) { p.AllowAbilities(run: false); c.Sfx("strap_creak", strap, 1f); c.Caption("c3_08_cap_01", strap, 2.6f); } taut += c.Dt; slack = 0f; if (now > rope) p.Pull((at - c.Me).normalized * Mathf.Min(3f, 2.7f + (now - rope) * 4f));
                        if ((next -= c.Dt) <= 0f) { next = 1.3f; if (taut > .4f) c.Sfx("strap_creak", strap, .8f); }
                    }
                    else if (taut > 0f && now < Mathf.Max(1f, rope - .5f)) slack += c.Dt;
                    if (taut > 1f && !said) { said = true; if (c.First("c3_08_danny_05")) c.Beside(async b => { await Quiet(b, 5f); await b.Say("c3_08_danny_05"); }); } if (taut > 1.4f && !pushed) { pushed = true; way = c.Goal("goto", "strap", at, 1.3f); } if (taut > 5f && !told) { told = true; G.UI?.Toast(StoryContext.T("c3_08_ui_02_hint"), 5f); }
                    if (slack > .25f || taut > 20f) { c.Sfx("cloth_move", strap, .9f); c.Sfx("mannequin_hand", strap, .6f, 1.1f); c.Keep("strap_slipped", true); c.S.Progress(); return; }
                }
            }
            finally { way?.Dispose(); G.Player?.AllowAbilities(); }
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
