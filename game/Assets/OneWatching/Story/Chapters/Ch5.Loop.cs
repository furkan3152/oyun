using System;
using System.Collections.Generic;
using UnityEngine;
namespace OneWatching
{
    // c5.02. One lap over both floors, the way he drove it laughing. Everything the night has taught him is needed once, and everything lies where he left it.
    public sealed partial class Ch5
    {
        static readonly string[] gates = { "esc_top", "gallery_e", "gallery_s", "food_center", "stairs_f_door", "stairs_g_door" }, openWay = { "d_stairs_f", "d_stairs_g", "d_exit_corr", "d_bell_rear", "d_toys_rear", "d_play_rear", "d_cin_rear" }, loopFigures = { "loop_1", "loop_2", "loop_3", "loop_4", "loop_5" };
        static readonly string[] heads = { "head_entrance_1", "head_entrance_2", "head_entrance_3", "head_concourse_g_1", "head_concourse_g_2", "head_concourse_g_3", "head_concourse_g_4", "head_concourse_g_5", "head_concourse_g_6", "head_concourse_g_7", "head_concourse_f_1", "head_concourse_f_2", "head_concourse_f_3", "head_concourse_f_4", "head_concourse_f_5", "head_concourse_f_6", "head_food_court_1", "head_food_court_2", "head_food_court_3", "head_exit_corridor_1", "head_exit_corridor_2", "head_stairs_f_1", "head_stairs_g_1", "head_stairs_g_2", "head_stairs_g_3" };

        // ---- the glass: it holds one
        static Vector3 GlassMiddle => StoryContext.Pos("chapel_glass_above"); const float GlassX = 3.7f, GlassZ = 2.7f;
        static bool OnGlass(Vector3 at, float more = 0f) { var d = at - GlassMiddle; return Mathf.Abs(d.x) < GlassX + more && Mathf.Abs(d.z) < GlassZ + more && Mathf.Abs(d.y) < 1.3f; }
        /// <summary>The nearest point beside the glass.</summary>
        static Vector3 Edge(Vector3 from, float beside = .45f)
        {
            var d = from - GlassMiddle; float x = Mathf.Clamp(d.x, -GlassX - .3f - beside, GlassX + .3f + beside), z = Mathf.Clamp(d.z, -GlassZ - .3f - beside, GlassZ + .3f + beside); if (OnGlass(from, .3f + beside - .01f)) { if (GlassX - Mathf.Abs(d.x) < GlassZ - Mathf.Abs(d.z)) x = Mathf.Sign(d.x) * (GlassX + .3f + beside); else z = Mathf.Sign(d.z) * (GlassZ + .3f + beside); } return GlassMiddle + new Vector3(x, 0f, z);
        }

        // ---- the scene
        static void LoopSetup(StoryContext c)
        {
            Vector3 at = By("main_doors", -1.2f, -2.4f), to = StoryContext.Pos("atrium_center"), steel = By("main_doors", -3.4f, -.2f); int gate = c.Loading ? c.Get(LapGate, 0) - 1 : -1; if (gate >= 0) FromGate(gate, out at, out to, out steel);
            Night(c, gate < 0 ? "main_doors" : gates[gate], LightPreset.Blackout, MusicState.Chase, 1, at, YawTo(at, to)); Stripped(c); var he = G.Enemies?.Peeky;
            if (c.Loading) { c.Dial(ShutterDial.FirstLight, false, ShutterDial.FirstLight); HandleOnShaft(c); Thing(c, "blood_grip", ShaftAt + Vector3.up * .04f, StoryContext.At("shutter_shaft").Yaw, "blood_on_handle"); Tidy(c); Packed(c); if (he != null) he.Appear(steel, YawTo(steel, at), PeekyState.Display); if (gate >= 0) for (int i = 0; i < heads.Length; i++) if (G.World?.Lamp(heads[i]) is { } gone && Flat(gone.Position, steel) < 9f && Mathf.Abs(gone.Position.y - 3f - steel.y) < 2.6f && Flat(gone.Position, at) > 6f) PlanLamps.Set(heads[i], 0f); /* what is behind him is dark already */ } else Chairs(c);
            if (he != null) { he.PermanentChase = false; he.SetPose("cover_tear"); } PlanLamps.Set("gap_doors", 1f); ComesTo(c); if ((G.World?.Hazards?.GlassCrack ?? 1f) < .12f) G.World.Hazards.CrackGlassFloor(.12f, GlassMiddle);
            foreach (var id in openWay) if (G.World?.Door(id) is { Locked: false } d) d.Open(c.Loading || Unseen(d.Position) ? 0f : 1.2f); Pointers(c);
            c.OnLeave(() => { G.World?.Hazards?.Vacuums(false); });
        }
        static void LoopEnd(StoryContext c) { c.Done(); Away(loopFigures); if (G.Enemies?.Peeky is { } he) he.PermanentChase = false; }

        /// <summary>The last door of the lap he has passed, counted from one. Whoever is caught, or stops for tonight, goes on from there and does not run the whole way again.</summary>
        const string LapGate = "loop_gate", LapGates = "loop_passed";
        /// <summary>He stands at that door and looks along the way; the other one stands at the last corner of it that is far enough behind.</summary>
        static void FromGate(int gate, out Vector3 at, out Vector3 to, out Vector3 behind)
        {
            at = StoryContext.Pos(gates[gate]); var way = Way(); int near = LapWalk.Nearest(way, at); to = LapWalk.Corner(way, near, at, 1, 3f); behind = LapWalk.Corner(way, near, at, -1, 9f);
        }

        /// <summary>How far he has come. Nobody has to take this way: the back corridors, the same stairs twice and a minute in the booth count as well.</summary>
        sealed class Lap
        {
            public const float Metres = 165f, Longest = 150f; int passed; Vector3 last; public float Run { get; private set; } public float Seconds { get; private set; }
            public Lap(StoryContext c) { last = c.Me; if (!c.Loading) return; passed = c.Get(LapGates, 0); float share = LapWalk.Share(passed, gates.Length); Run = Metres * share; Seconds = Longest * share; }
            public bool Passed(int gate) => (passed & 1 << gate) != 0; public bool Done => passed == (1 << gates.Length) - 1 || Run > Metres && Seconds > 40f || Seconds > Longest;
            /** aside from the way: neither metres nor seconds of it */ public bool Rests; public void Tick(StoryContext c) { var me = c.Me; float d = (me - last).magnitude; last = me; if (!Rests) { if (d < 2f) Run += d; Seconds += c.Dt; } for (int i = 0; i < gates.Length; i++) if (!Passed(i) && c.Near(gates[i], i == 3 ? 8f : 6f)) { passed |= 1 << i; c.Keep(LapGates, passed); c.Reached(LapGate, i + 1); } }
        }
        static List<Vector3> Way()
        {
            if (G.Layout != null) foreach (var s in G.Layout.Steps) if (s.Id == "c5.02" && s.Chase is { Count: > 5 }) return s.Chase; var l = new List<Vector3> { StoryContext.Pos("main_doors"), StoryContext.Pos("esc_bottom") }; foreach (var g in gates) l.Add(StoryContext.Pos(g)); return l;
        }

        static async Awaitable TheLoop(StoryContext c)
        {
            var he = G.Enemies?.Peeky; var h = G.World?.Hazards; if (he == null || h == null || G.Player == null) return; var lap = new Lap(c); bool over = false; c.OnLeave(() => over = true); string gift = c.Version("14"); bool hunting = false; var turn = new TurnState(); if (!c.Loading) c.Keep(Turned5, false); float strain = Mathf.Max(.12f, h.GlassCrack);
            void Hunt() { if (over || he.Transform == null) return; hunting = true; he.Lethal = true; he.SpeedScale = 1f; he.LookAt(null); he.PermanentChase = true; he.State = PeekyState.Chase; }
            c.S.Place("peeky", he.Transform); c.Objective("c5_02_ui_01"); c.Beside(b => OutBehindHim(b)); c.Beside(b => TurnTheirArms(b)); c.Beside(b => Bot5(b, lap, he, turn)); c.Beside(b => Turn5(b, he, lap, turn, gift, Hunt)); Versions(c, he, lap, gift, Hunt); Voice(c, he, lap); Behind(c, he, lap); c.Beside(b => CleansUp(b, he, Hunt, () => hunting));

            // He needs three seconds to put himself in order: one hand on the tear, and he turns round as somebody turns round at a door. A grille on his way costs him two more.
            float head = (c.Loading ? 3.2f : c.ByDiff(3.2f, 2.9f, 2.2f)) + (c.Get(Barred, false) ? 2f : 0f); c.Beside(async b => { await b.Wait(head * .55f); if (he.Transform) he.LookAt(G.Player?.Transform); }); await c.Wait(head); c.Beside(async b => { await b.Wait(.7f); await b.Say("c5_02_danny_01"); }); Hunt();

            bool stops = false; float lost = 0f, crossed = 0f; Vector3 was = c.Me;
            while (true)
            {
                await c.Frame(); lap.Tick(c); Vector3 me = c.Me, him = he.Transform ? he.Transform.position : me + Vector3.one * 99f; bool on = OnGlass(me);
                // The crack of twenty to four grows under every step, and by itself under somebody who stays.
                if (on) { crossed += Flat(me, was); strain += c.Dt * .035f; if (crossed > 1.4f) { crossed = 0f; strain += .02f; } } was = me; if (strain > h.GlassCrack + .035f) h.CrackGlassFloor(Mathf.Min(.97f, strain), on ? me : GlassMiddle);
                if (on && (lap.Done || strain > .95f)) return; if (lap.Done && c.Near(GlassMiddle, 8.5f)) return; // it has been the way back all the time
                // It holds a mannequin. He knows that: as long as Danny is on it he stands at its rim and lets it speak.
                bool rim = on && OnGlass(him, 2.4f); if (rim && !stops && he.State == PeekyState.Chase) { stops = true; he.State = PeekyState.Display; he.LookAt(G.Player.Transform); he.SetPose("lean", .3f); c.Sfx("glass_stress", GlassMiddle, .8f); }
                if (stops) { if (rim) continue; stops = false; he.SetPose("stand", .2f); Hunt(); }
                if (hunting && !turn.On && he.State is PeekyState.Lurk or PeekyState.Dormant && G.Player.HidingIn == null) { lost += c.Dt; if (lost > 1.5f) { lost = 0f; if (he.State == PeekyState.Dormant) { var at = StoryContext.Pos(gates[NearestGate(me, 12f)]); if (Unseen(at)) he.Appear(at, YawTo(at, me), PeekyState.Display); } Hunt(); } } else lost = 0f;
            }
        }
        static int NearestGate(Vector3 me, float notCloser) { int best = 0; float d = float.MaxValue; for (int i = 0; i < gates.Length; i++) { float q = (StoryContext.Pos(gates[i]) - me).magnitude; if (q > notCloser && q < d) { d = q; best = i; } } return best; }
        /// <summary>The way for a tester: the lap, point by point, then the glass.</summary>
        static async Awaitable Bot5(StoryContext c, Lap lap, IPeeky he, TurnState turn)
        {
            var way = Way(); for (int i = c.Loading ? LapWalk.Nearest(way, c.Me) : 0; i < way.Count; i++) { var p = way[i]; if (lap.Done) break; bool step = Flat(p, StoryContext.Pos("esc_bottom")) < 1.5f && Mathf.Abs(p.y - StoryContext.Pos("esc_bottom").y) < 1f; if (step) p = By("esc_bottom", 1.5f, .35f); /* the first step of the nearer stairs: behind it two signs stand in the way */ if (Flat(p, GlassMiddle) < 7f && Mathf.Abs(p.y - GlassMiddle.y) < 1f && !lap.Passed(0) && OnGlass(p, .5f)) continue; using (c.Goal("goto", null, p, step ? .8f : 2f)) await c.Until(() => c.Near(p, step ? 1.3f : 2.4f) || lap.Done || turn.On, 25f); if (turn.On) { await Bot5Turn(c, he, turn); i--; } } while (true) { using (c.Goal("goto", "atrium_glass", StoryContext.Pos("atrium_glass"), 1f)) await c.Until(() => OnGlass(c.Me), 8f); await c.Wait(.5f); }
        }

        // ---- figures that show the way
        static readonly bool[] turned = new bool[5];
        /// <summary>They stand along the lap in yesterday's attitudes. By the time he is close one arm is up. The second night they send him round the other side of the opening.</summary>
        static void Pointers(StoryContext c)
        {
            Array.Clear(turned, 0, turned.Length); void Stand(int n, Vector3 at, Vector3 to) { if (Unseen(at) || c.Loading) Figure(loopFigures[n - 1], at, YawTo(at, to), display[n % display.Length], MannequinState.Prop); }
            if (c.NG) Stand(1, By("esc_top", 1.6f, -2.4f), StoryContext.Pos("gallery_n")); else Stand(1, By("gallery_e", 3.2f, -3f), By("gallery_e", 0f, 8f));
            Stand(2, By("gallery_s", -1f, 2.8f), By("gallery_s", -8f, 2f)); Stand(3, By("food_center", -5.6f, 3.3f), By("food_center", -9f, -4f)); Stand(4, By("stairs_f_door", 1.4f, 2.4f), By("stairs_f_door", -3f, 0f)); Stand(5, By("stairs_g_door", 2.6f, 2.6f), StoryContext.Pos("atrium_glass"));
        }
        static async Awaitable TurnTheirArms(StoryContext c)
        {
            var window = new bool[6]; Vector3 glass = GlassMiddle; while (true)
            {
                await c.Wait(.3f); for (int i = 0; i < loopFigures.Length; i++) if (!turned[i] && G.Enemies?.Mannequin(loopFigures[i]) is { } m && m.Transform) Turn(m, ref turned[i], 19f, null); for (int n = 0; n < window.Length; n++) if (!window[n] && G.Enemies?.Mannequin(windows[n]) is { } w && w.Transform) Turn(w, ref window[n], 16f, glass);
            }
            void Turn(IMannequin m, ref bool done, float range, Vector3? to) { var at = m.Transform.position; if ((at - c.Me).sqrMagnitude > range * range || InView(at + Vector3.up * 1.2f)) return; done = true; if (to is Vector3 t) m.Teleport(at, YawTo(at, t)); m.SetPose("point", 0f); c.Sfx("mannequin_turn", at + Vector3.up * 1.3f, .5f); }
        }
        static readonly string[] windows = { "window_1", "window_2", "window_3", "window_4", "window_5", "window_6" };

        // ---- he cannot leave a mess
        sealed class Trap { public string Kind, Deed; public float Seconds = 2.6f, Reach = 1.9f; public Func<Vector3?> At; /** when how long it takes depends on what lies there */ public Func<float> Takes; public Action After; public bool Used; }
        /// <summary>Everything Danny has learned works on the same weakness: he straightens a cone, he stacks a tray, he winds up a toy that has run down. Once for each kind. Then he comes again, and has lost what that took.</summary>
        static async Awaitable CleansUp(StoryContext c, IPeeky he, Action hunt, Func<bool> hunting)
        {
            var p = G.Player; var traps = new List<Trap>(); var cones = new List<(GameObject go, bool down)>(); int caught = c.Get("catches", 0); bool thrown = false, wound = false, own = false, fell = false, trays = false;
            for (int n = 1; n <= 24; n++) if (G.World?.Prop(n <= 20 ? "cone_" + n : "race_cone_" + (n - 21)) is { } g && g) cones.Add((g, g.transform.up.y < .7f)); for (int i = 0; i < cones.Count; i++) if (cones[i].down) { own = true; Lies(cones[i].go); }
            // One is quickly put right. Where the lap of yesterday evening has left a whole row lying he cannot go on before the row is one again: every cone Danny laughed about is half a second now.
            List<GameObject> Row(GameObject g) { var row = new List<GameObject>(); if (g) foreach (var k in cones) if (k.down && k.go && k.go.transform.up.y < .7f && Flat(k.go.transform.position, g.transform.position) < 6f && Mathf.Abs(k.go.transform.position.y - g.transform.position.y) < 1f) row.Add(k.go); return row; }
            void Lies(GameObject g) { var t = new Trap { Kind = "cone", Deed = "cone", At = () => g ? g.transform.position : null }; t.Takes = () => 2.6f + .5f * Mathf.Clamp(Row(g).Count - 1, 0, 5); t.After = () => { foreach (var k in Row(g)) { k.transform.rotation = Quaternion.Euler(0f, k.transform.eulerAngles.y, 0f); LapCones.Now(c, k); c.Sfx("put_down", k.transform.position, .5f); } }; traps.Add(t); }
            void Topples(int i, Vector3 along) { var g = cones[i].go; if (!g || cones[i].down) return; cones[i] = (g, true); Vector3 at = g.transform.position + along * .7f; LapCones.Topple(g, at, YawTo(Vector3.zero, along)); LapCones.Now(c, g, YawTo(Vector3.zero, along)); c.Sfx("cone_hit", at, .9f); Lies(g); }
            // the tin, thrown or put down; the mouse, wound up and let run: wherever they are now
            traps.Add(new Trap { Kind = "tin", Deed = "stack", Seconds = 3.2f, Reach = 2.6f, At = () => thrown && G.Things.Object(Tin) is { } o && o ? o.transform.position : null }); traps.Add(new Trap { Kind = "mouse", Deed = "wind", Seconds = 3f, Reach = 2.4f, At = () => wound && G.Things.Object(Mouse) is { } o && o ? o.transform.position : null });
            void Changed(string id, string what) { if (what == "laid" || HasIt(id)) return; if (id == Tin) thrown = true; else if (id == Mouse) wound = true; } Ev.ThingChanged += Changed; c.OnLeave(() => Ev.ThingChanged -= Changed);
            Vector3 stack = PropAt("food_court_food_table_9", StoryContext.Pos("food_center")) + new Vector3(0f, .76f, .3f), floor = stack + new Vector3(0f, -.75f, 1.2f); var pile = AssetCatalog.Has<GameObject>("tray_stack") ? Thing(c, "tray_stack", stack, 0f, "lap_trays", false) : null; if (pile) traps.Add(new Trap { Kind = "trays", Deed = "stack", Reach = 2.2f, At = () => trays ? floor : null, After = () => G.World?.Despawn("lap_mess") });
            if (own) c.Beside(async b => { while (true) { await b.Wait(.25f); if (b.S.Speaking || he.State != PeekyState.Caring) continue; if (he.Transform && NearFallen(he.Transform.position)) { await b.Wait(.4f); if (b.First("c5_02_danny_02")) await b.Say("c5_02_danny_02"); return; } } }); bool NearFallen(Vector3 at) { foreach (var k in cones) if (k.down && k.go && Flat(k.go.transform.position, at) < 3f) return true; return false; }

            Vector3 last = c.Me;
            while (true)
            {
                await c.Frame(); if (he.Transform == null) continue; Vector3 me = c.Me, step = me - last, him = he.Transform.position; last = me; float speed = c.Dt > 0f ? new Vector2(step.x, step.z).magnitude / c.Dt : 0f;
                if (speed > 2.6f && speed < 12f) { var along = Flatten(step); for (int i = 0; i < cones.Count; i++) if (!cones[i].down && cones[i].go && c.Near(cones[i].go.transform.position, .85f)) { Topples(i, along); break; } if (pile && !trays && c.Near(new Vector3(stack.x, me.y, stack.z), 1.5f)) { trays = true; G.World?.Despawn("lap_trays"); pile = null; c.Sfx("tray_down", floor + Vector3.up * .3f, 1f); Thing(c, "tray_mess", floor, 30f, "lap_mess", false); p.NudgeView(0f, 1.5f, .1f); } }
                // Whoever has been caught twice gets the first one for nothing.
                if (caught >= 2 && !fell && hunting()) for (int i = 0; i < cones.Count; i++) if (!cones[i].down && cones[i].go && c.Near(cones[i].go.transform.position, 3.4f)) { fell = true; Topples(i, Flatten(me - him)); break; }
                if (he.State != PeekyState.Chase || !hunting()) continue; Trap hit = null; foreach (var t in traps) if (!t.Used && t.At() is Vector3 at && Flat(at, him) < t.Reach && Mathf.Abs(at.y - him.y) < 1.7f) { hit = t; break; } if (hit == null || Flat(me, him) < 1.8f) continue;
                foreach (var t in traps) if (t.Kind == hit.Kind) t.Used = true; bool done = false; void Did(string what) { if (what == "cared") done = true; } Ev.PeekyDid += Did; c.OnLeave(() => Ev.PeekyDid -= Did); he.PermanentChase = false; float takes = hit.Takes?.Invoke() ?? hit.Seconds; he.Care(hit.Deed, hit.At() ?? him, takes); await c.Wait(.2f); await c.Until(() => done || he.State is not (PeekyState.Caring or PeekyState.Display), takes + 4f); Ev.PeekyDid -= Did; hit.After?.Invoke(); hunt();
            }
        }

        // ---- the lamps go out behind him
        /// <summary>Every lamp on the wall goes out a second after he has passed it. The way ahead is always lit, the way back never.</summary>
        static async Awaitable OutBehindHim(StoryContext c)
        {
            var near = new float[heads.Length]; var after = new float[heads.Length]; for (int i = 0; i < near.Length; i++) near[i] = 99f; const float Every = .15f;
            while (true)
            {
                await c.Wait(Every); for (int i = 0; i < heads.Length; i++)
                {
                    if (after[i] < 0f) continue; if (after[i] > 0f) { if ((after[i] -= Every) > 0f) continue; after[i] = -1f; PlanLamps.Set(heads[i], 0f); if (G.World?.Lamp(heads[i]) is { } gone) c.Sfx("lamp_off", gone.Position, .6f); continue; }
                    if (G.World?.Lamp(heads[i]) is not { } l || Mathf.Abs(l.Position.y - 3f - c.Me.y) > 2.6f) continue; float d = Flat(l.Position, c.Me); if (d < near[i]) near[i] = d; else if (near[i] < 11f && d > near[i] + 2.5f) after[i] = 1.2f;
                }
            }
        }
        /// <summary>He looks into the upper toilets in passing, as he looks into every door. The lamp in there answers anybody, and shows how far behind he is.</summary>
        static void Behind(StoryContext c, IPeeky he, Lap lap)
        {
            c.Beside(async b => { Vector3 corner = By("gallery_e", -.4f, 8.4f); await b.Until(() => lap.Passed(1) && he.Transform && Flat(he.Transform.position, corner) < 4f && Mathf.Abs(he.Transform.position.y - corner.y) < 1.5f); if (G.World?.Door("d_wc_f") is { IsOpen: false } d) d.OpenBy(.7f, .3f); G.World?.Stir(StoryContext.Pos("wc_f_lobby"), "peeky"); });
            // Two of the vacuum cleaners have begun with the ground floor.
            c.Beside(async b => { await b.Until(() => lap.Passed(4) && b.Me.y < StoryContext.Pos("stairs_f_door").y - 2f || lap.Passed(5)); G.World?.Hazards?.SpawnVacuum("bellamys_door"); await b.Wait(.8f); G.World?.Hazards?.SpawnVacuum("photo_booth"); });
        }
        /// <summary>His voice, from in front. He has practised.</summary>
        static void Voice(StoryContext c, IPeeky he, Lap lap) => c.Beside(async b =>
        {
            await b.Until(() => b.Room == "food_court" || lap.Seconds > 55f && !b.S.Speaking); await Quiet(b, 4f); Vector3 ahead = b.Room == "food_court" ? StoryContext.Up("stairs_f_door", 1.8f) : b.Me + Flatten(G.Player.LookDir) * 14f + Vector3.up * 1.8f; b.S.Place("peeky", b.S.Point("ahead", ahead, Quaternion.identity)); b.OnLeave(() => c.S.Place("peeky", null)); await b.Say("c5_02_peeky_01", 0f, .35f); b.S.Place("peeky", he.Transform); await b.Say("c5_02_danny_03");
        });

        // ---- slot 14: what the building has noticed about him
        static void Versions(StoryContext c, IPeeky he, Lap lap, string gift, Action hunt)
        {
            switch (gift)
            {
                case "care+": // Number three gets in his way. One hand up, like a doorman. Three seconds.
                    c.Beside(async b =>
                    {
                        Vector3 at = By("gallery_s", 0f, .4f); await b.Until(() => lap.Passed(2) && Flat(b.Me, at) > 5f && Unseen(at) && he.Transform && Flat(he.Transform.position, at) > 3.5f); var three = Figure("no_3", at, YawTo(at, StoryContext.Pos("gallery_e")), "wave", MannequinState.Prop, 3); if (three == null) return; three.Teleport(at, YawTo(at, StoryContext.Pos("gallery_e"))); three.SetPose("wave", 0f);
                        await b.Until(() => he.Transform && he.State == PeekyState.Chase && Flat(he.Transform.position, at) < 2.6f, 40f); if (!he.Transform || Flat(he.Transform.position, at) > 3f) return; he.PermanentChase = false; he.State = PeekyState.Display; he.LookAt(three.Transform); b.Sfx("mannequin_hand", at + Vector3.up * 1.4f, .9f); await b.Wait(3f); three.SetPose("stand", .8f); hunt();
                    }); break;
                case "hide-": // Doors are held for him by people who have never held one before. They let go when he is through.
                    foreach (var (door, inside) in new[] { ("d_stairs_f", By("stairs_f_door", -2.2f, 1.1f)), ("d_stairs_g", By("stairs_g_door", -2.2f, -1.1f)) }) if (G.World?.Door(door) is { } d) { var id = "loop_" + door; Figure(id, inside, YawTo(inside, d.Position), "door"); c.OnLeave(() => Away(id)); c.Beside(async b => { await b.Until(() => b.Near(new Vector3(d.Position.x, b.Me.y, d.Position.z), 1.6f) && Mathf.Abs(b.Me.y - inside.y) < 1.5f); await b.Until(() => Flat(b.Me, d.Position) > 2.4f); if (he.Transform == null || Flat(he.Transform.position, d.Position) > 2.5f) d.Close(.5f); }); } break;
                case "hide+": // Halfway, one door stands open. OCCUPIED. He knocks, and waits, as one does.
                    if (G.World?.Door("d_wc_f") is { } wc) { wc.OpenBy(.8f, 0f); c.Beside(async b => { Vector3 mat = wc.Position + Vector3.forward * 1.6f; await b.Until(() => b.Room == "wc_f" && he.Transform && Flat(he.Transform.position, wc.Position) < 4f); he.PermanentChase = false; he.State = PeekyState.Display; he.LeadTo(mat); await b.Wait(1.2f); b.Sfx("knock_soft", wc.Position + Vector3.up * 1.3f, .8f); await b.Wait(8f); he.LeadTo(By("gallery_e", 0f, -4f)); await b.Until(() => b.Room != "wc_f" && Flat(b.Me, wc.Position) > 2.5f, 12f); hunt(); }); } break;
                case "probe+": if (G.World?.Lamp("rail_gap") is { } low) { Thing(c, "flashlight", low.Position + Vector3.down * .4f, 25f, "rail_lamp", false); PlanLamps.Set("rail_gap", 1f); } break; // somebody has put a hand lamp down behind the clothes rail in Bellamy's, for a man who looks behind things
                case "look+": // In the windows ahead he comes towards him, while he is behind him.
                    if (AssetCatalog.Has<GameObject>("Peeky")) { c.Beside(b => Mirrored(b, "toys_door", 4.5f, -2.8f)); c.Beside(async b => { await b.Until(() => lap.Passed(4)); await Mirrored(b, "bellamys_window_r", 0f, -2.6f); }); } break;
                case "show+": // The sets in the window show the run from the front. The house loves it, and one hears nothing else.
                    {
                        G.World?.AddCamera("run_eye", StoryContext.Up("esc_bottom", 3.1f), StoryContext.Up("main_doors", 1.2f), 58f); for (int i = 1; i <= 12; i++) G.World?.ShowCamera("tv_" + i, "run_eye"); c.OnLeave(() => { for (int i = 1; i <= 12; i++) G.World?.ShowCamera("tv_" + i, null); }); int roar = c.Loop("applause_loop", G.Player.Transform, .6f, 60f);
                        c.Beside(async b => { while (true) { await b.Wait(.3f); G.Audio?.LoopParam(roar, b.Me.y < GlassMiddle.y + 3f ? .6f : .14f, 1f); } });
                    } break;
            }
        }
        /// <summary>One pane, one time: he walks up to the glass from inside, and when Danny is level with it there is only the shop.</summary>
        static async Awaitable Mirrored(StoryContext c, string pane, float east, float inside)
        {
            Vector3 deep = By(pane, east, inside - 2.6f), close = By(pane, east, inside); await c.Until(() => Flat(c.Me, close) < 15f && Mathf.Abs(c.Me.y - close.y) < 1.5f && Unseen(deep)); var twin = c.Person("Peeky", "in_the_pane_" + pane, deep, YawTo(deep, close)); if (twin == null) return; twin.MoveTo(close, 1.5f); await c.Until(() => Flat(c.Me, close) < 4f || Flat(c.Me, close) > 19f, 8f); await c.Until(() => Unseen(close, 1.5f), 1.6f); twin.Visible = false;
        }
    }

    /// <summary>The lap as a row of points.</summary>
    public static class LapWalk
    {
        public static int Nearest(IReadOnlyList<Vector3> way, Vector3 at) { int near = 0; float d = float.MaxValue; for (int i = 0; i < way.Count; i++) { float q = (way[i] - at).sqrMagnitude; if (q < d) { d = q; near = i; } } return near; }
        /// <summary>The first point of the way, on from here (1) or back (-1), to which it is at least so far to walk. Always one of the points: between two of them there may be a staircase.</summary>
        public static Vector3 Corner(IReadOnlyList<Vector3> way, int near, Vector3 at, int step, float metres) { float far = 0f; var last = at; for (int i = near; i >= 0 && i < way.Count; i += step) { far += (way[i] - last).magnitude; last = way[i]; if (far >= metres) return last; } return last; }
        /// <summary>How much of it is behind him when these doors are.</summary>
        public static float Share(int passed, int of) { int n = 0; for (int i = 0; i < of; i++) if ((passed & 1 << i) != 0) n++; return of > 0 ? (float)n / of : 0f; }
    }
}
