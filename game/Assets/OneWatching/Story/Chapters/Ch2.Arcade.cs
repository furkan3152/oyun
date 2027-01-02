using System;
using UnityEngine;
using UnityEngine.AI;
namespace OneWatching
{
    // Upstairs: through tunnels made for eight-year-olds into a room that screams, then a minute at the rail in which nothing is wrong, then past the glass.
    public sealed partial class Ch2
    {
        // ---- c2.07 : nine percent
        const string Upstairs = "concourse_f playhouse arcade cinema_foyer cinema food_court svc_f_n"; static readonly string[] cabLamps = { "cab_a", "cab_b", "cab_c", "cab_d", "cab_e", "cab_f", "cab_g", "cab_h" }, arcadeIds = { "arc_1", "arc_2", "arc_3", "arc_4", "arc_5", "arc_6" };
        // Metres ahead and to the right of arcade_center: corners, and the ends of the rows
        static readonly Vector2[] arcadeSpots = { new(-2.8f, 5.6f), new(5.1f, -2.6f), new(-3.2f, -2.4f), new(1f, 6.4f), new(3.2f, -5.2f), new(-1.2f, -5.8f) };
        static void NoiseSetup(StoryContext c)
        {
            Night(c, "play_door"); G.Enemies?.CalmAll(); var p = G.Player; if (p != null) { p.ForceCrouch = false; if (!c.Early) p.Battery = Mathf.Min(p.Battery, 9f); } c.OnLeave(() => { if (G.Player != null) G.Player.ForceCrouch = false; }); if (c.Early) return;
            int n = Gaze.MaxActiveMannequins(c.Diff); for (int i = 0; i < n && i < arcadeSpots.Length; i++) { var at = Ground(By("arcade_center", arcadeSpots[i].x, arcadeSpots[i].y)); Figure(arcadeIds[i], at, YawTo(at, StoryContext.Pos("arcade_center")) + (i * 53 % 80 - 40), i % 3 == 0 ? "copy_stand" : i % 3 == 1 ? "hand_on_hip" : "present"); }
        }
        static Vector3 Ground(Vector3 p) => NavMesh.SamplePosition(p, out var h, 1.6f, NavMesh.AllAreas) ? h.position : p;
        static float Amps(int cab) { string s = StoryContext.T("c2_07_cab_" + (cab + 1).ToString("00")); int e = s.LastIndexOf(' '), b = s.LastIndexOf(' ', Mathf.Max(0, e - 1)); return e > b && int.TryParse(s.Substring(b + 1, e - b - 1), out int a) ? a : 10; }

        const string Switched = "cabinets_switched"; sealed class Noise { public readonly bool[] On = { true, true, true, true, true, true, true, true }; public readonly float[] Amps = new float[8]; public bool Screams, Woken; public int Loop = -1; public int Count { get { int n = 0; foreach (var b in On) if (b) n++; return n; } } public float Load { get { float a = 0f; for (int i = 0; i < 8; i++) if (On[i]) a += Amps[i]; return a; } } }
        static async Awaitable GetYourPhoneBack(StoryContext c)
        {
            if (c.Early) { ArcadeOpens(c); c.Question("c2_07_chat_01", 3f); return; } var n = new Noise(); string found = c.Get(Switched, ""); for (int i = 0; i < 8; i++) { n.Amps[i] = Ch2.Amps(i); if (found.Length == 8) n.On[i] = found[i] != '0'; } /* what he has switched off is off, also after a death: nobody has to add it up twice */ if (NightWork.Now is { } work && found.Length == 8) work.Tune[NightPanels.B] = a => a.Code = found; bool answered = false; void Said(string id) { if (id == "c2_07_chat_01") answered = true; } Ev.Answered += Said; c.OnLeave(() => Ev.Answered -= Said);
            c.Objective("c2_07_ui_01", NightPanels.B, "c2_07_obj_hint"); c.SideRoom("svc_f_n"); if (c.First("nine_percent")) c.Beside(async b => { await b.Wait(1f); await Quiet(b); await b.Say("c2_07_danny_04"); });
            Tunnels(c); TinAndCard(c); c.Beside(b => Cabinets(b, n)); c.Beside(b => FromTheDark(b, n)); Filmed(c, "N04", "c2_07_n04_", () => StoryContext.Up("arcade_center", 1.4f) + StoryContext.At("arcade_center").Forward * 3f, 30f, 14f);
            await c.Panel(NightPanels.B); c.Done();

            // The main goes in. What he has left on stays on for the rest of the night.
            int stays = 5; for (int i = 0; i < 8; i++) if (n.On[i]) { stays = i; break; } c.Set(LeftOn, stays + 1); n.Screams = false; G.Audio?.StopLoop(n.Loop, .3f); for (int i = 0; i < 8; i++) if (i != stays) Lamp(cabLamps[i], false); var one = G.World?.Lamp(cabLamps[stays]); if (one != null) c.LoopAt("arcade_attract_loop", one.Position, .35f, 16f);
            ArcadeOpens(c); if (!c.Speedrun) await c.Wait(2.6f); c.Vote("tw_q_initials", new[] { "tw_o_dan", "tw_o_mom", "tw_o_aaa" }, (b, w) => G.UI?.Toast(StoryContext.T("c1_05_cab_table") + "\n8  " + StoryContext.T(new[] { "tw_o_dan", "tw_o_mom", "tw_o_aaa" }[w]), 4f)); c.Question("c2_07_chat_01"); using (c.Goal("answer", "c2_07_chat_01")) await c.Until(() => answered || !c.Answering && !Among(c.Room, "arcade") || c.Room != "arcade" && c.Room != "", 24f);
            using (c.Goal("goto", "arcade_door", StoryContext.Pos("arcade_door"), 1.8f)) await c.Until(() => c.Room != "arcade" && (answered || !c.Answering)); await c.Until(() => !c.Answering || !answered, 12f); await Quiet(c, 8f);
        }
        static void NoiseEnd(StoryContext c)
        {
            if (G.Player != null) G.Player.ForceCrouch = false; foreach (var id in arcadeIds) if (G.Enemies?.Mannequin(id) is { } m && m.State != MannequinState.Prop) m.State = MannequinState.Returned; if (c.Get(LeftOn, 0) == 0) c.Set(LeftOn, 6);
        }
        /// <summary>The grille has a motor of its own on this circuit. The short way out is new.</summary>
        static void ArcadeOpens(StoryContext c) { var d = G.World?.Door("d_arcade"); if (d == null || d.IsOpen) return; d.Open(4.5f); c.Sfx("shutter_up", d.Position + Vector3.up * 1.5f, .8f); c.Caption("cap_shutter", d.Position + Vector3.up); }

        // He fills the pipe so completely that he cannot see past himself
        static void Tunnels(StoryContext c)
        {
            c.Beside(async b => { var p = G.Player; bool inside = false; while (true) { bool now = b.Near("play_tunnel", 1.5f) && p?.HidingIn == null; if (now != inside && p != null) { inside = now; p.ForceCrouch = now; if (now) { b.Sfx("vent_crawl", b.Me, .5f); b.Sfx("bag_drop", b.Me, .3f, .8f); if (b.First("eight_last_time")) b.Beside(async q => { await q.Wait(.9f); await Quiet(q); await q.Say("c2_07_danny_05"); }); } } await b.Wait(.1f); } });
            // The balls settle. He has stopped. They settle a second time.
            c.Beside(async b => { while (true) { await b.Until(() => b.Near("play_ballpit", 2.7f)); var last = b.Me; float still = 0f; while (still < 1.6f && b.Near("play_ballpit", 3.2f)) { await b.Frame(); still = (b.Me - last).sqrMagnitude < 1e-5f ? still + b.Dt : 0f; last = b.Me; } if (still < 1.6f) continue; if (!b.First("still_moving")) return; b.Sfx("ballpit_ball", b.Me, .5f); await b.Wait(1.9f); var far = By("play_ballpit", 1.6f, 2.2f, .3f); b.Sfx("ballpit_move", far, .7f); await b.Wait(.5f); b.Sfx("ballpit_ball", far, .5f); await b.Wait(.7f); await Quiet(b); await b.Say("c2_07_danny_06"); return; } });
        }
        static void TinAndCard(StoryContext c)
        {
            void Got(string id, string what) { if (id != "coin_tin" || what != "given" || !c.First("claires_college")) return; Sign("c2_07_note_01", 3f); c.Beside(async b => { await b.Wait(1f); await Quiet(b); await b.Say("c2_07_danny_07"); }); } Ev.ThingChanged += Got; c.OnLeave(() => Ev.ThingChanged -= Got);
        }

        /// <summary>Eight machines at full tilt. They light the room and bury every scrape in it: each one he kills makes it safer to hear and harder to see.</summary>
        static async Awaitable Cabinets(StoryContext c, Noise n)
        {
            string how = c.Version("5"); var middle = StoryContext.Up("arcade_center", 1.5f); void Lights() { for (int i = 0; i < 8; i++) Lamp(cabLamps[i], n.On[i] && n.Screams); } if (!Fixed(NightPanels.A)) return; Lights();
            await c.Until(() => c.Room == "arcade" || how == "hide-" && c.Near("play_ballpit", 4.5f)); if (how != "hide-") await c.Wait(1.3f); n.Screams = true; c.Sfx("power_up", middle, .7f); c.Sfx("arcade_wake", middle); n.Loop = c.LoopAt("cabinets_scream_loop", middle, 1f, 34f); void Loud() => G.Audio?.LoopParam(n.Loop, Mathf.Lerp(.16f, 1f, n.Count / 8f), Mathf.Lerp(.94f, 1f, n.Count / 8f)); if (n.Count < 8) Loud(); Lights(); // for a man who hides they start before he is in the room
            int off = 0; void Flip(MinigameKind kind, int i, bool on) { if (kind != MinigameKind.Breakers || i < 0 || i >= 8 || n.On[i] == on) return; n.On[i] = on; if (!on) off++; var all = new char[8]; for (int k = 0; k < 8; k++) all[k] = n.On[k] ? '1' : '0'; c.Reached(Switched, new string(all)); Lights(); var l = G.World?.Lamp(cabLamps[i]); c.Sfx(on ? "arcade_wake" : "arcade_gameover", l?.Position ?? middle, .8f); Loud(); } Ev.MinigameSwitch += Flip; c.OnLeave(() => Ev.MinigameSwitch -= Flip);
            c.Beside(b => CabinetSays(b, how)); await c.Wait(1.6f); await Quiet(c); if (c.First("very_loud")) await c.Say("c2_07_danny_01");
            await c.Until(() => off > 0); await c.Wait(.6f); await Quiet(c); if (c.First("sorry_sam")) await c.Say("c2_07_danny_02"); await c.Until(() => n.Load <= 40f); await Quiet(c); if (c.First("you_are_up")) await c.Say("c2_07_danny_03");
        }
        /// <summary>On the way to the board one cabinet has something for him in particular. The same one on every run.</summary>
        static async Awaitable CabinetSays(StoryContext c, string how)
        {
            const string screen = "arcade_cabinet"; Vector3 at = By(screen, .9f, 0f, 1.45f); var frame = c.NG ? G.Player?.DeathFrame : null; if (frame) { G.World?.SetScreen(screen, frame); c.OnLeave(() => G.World?.SetScreen(screen, null)); return; } // the end of the last run, as an attract picture
            if (how == "show+") { G.World?.AddCamera("cab_eye", at, StoryContext.Up("arcade_center", 1.4f), 62f); G.World?.ShowCamera(screen, "cab_eye"); c.OnLeave(() => G.World?.ShowCamera(screen, null)); await c.Until(() => c.Near(screen, 4f) && c.Looking(at, 22f)); c.Sfx("applause_small", at, .7f); return; }
            if (how == "probe+") { LineEightOfTheTable(c, screen); return; }
            await c.Until(() => c.Near(screen, 5f)); int name = c.LoopAt("whispers_name_loop", at, .8f, 9f); await c.Wait(3.4f); G.Audio?.StopLoop(name, .3f); // neutral: it calls the next player by his name
        }
        static void LineEightOfTheTable(StoryContext c, string screen)
        {
            var game = new HoldStillGame(1996, c.NG); game.Insert(); for (int i = 0; i < 40000 && game.State != HoldStillGame.Phase.Table; i++) game.Tick(game.Warning || game.Watching ? 0f : 1f, 1f / 30f); var px = new Color32[HoldStillGame.W * HoldStillGame.H]; game.Draw(px, StoryContext.T);
            string[] de = { "110111", "101100", "101110", "101100", "110111" }; for (int y = 0; y < 5; y++) for (int x = 0; x < 6; x++) { int i = (9 - y) * HoldStillGame.W + 28 + x + (x > 2 ? 1 : 0); px[i] = de[y][x] == '1' ? new Color32(238, 226, 190, 255) : new Color32(16, 14, 22, 255); }
            var tex = new Texture2D(HoldStillGame.W, HoldStillGame.H, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp, name = "LineEight" }; tex.SetPixels32(px); tex.Apply(false); G.World?.SetScreen(screen, tex); c.OnLeave(() => { G.World?.SetScreen(screen, null); UnityEngine.Object.Destroy(tex); });
        }
        /// <summary>After the first death: the seat of the racing machine is lit from inside, somebody breathes in there and holds it, and in front of it lies one shoe. It goes on until he has sat in a hiding place once, and there is nobody in it.</summary>
        static async Awaitable SomebodySatHere(StoryContext c)
        {
            const string id = "hide_sim", glow = "sim_glow"; if (G.Layout == null || !G.Layout.Hide.TryGetValue(id, out var h) || G.World == null) return; Vector3 seat = h.Pos + Vector3.up * .95f, front = h.Pos + Quaternion.Euler(0f, h.Yaw, 0f) * Vector3.forward * .9f; bool sat = G.Player?.HidingIn != null; void In(string what) { if (what != null) sat = true; } Ev.HideChanged += In; c.OnLeave(() => Ev.HideChanged -= In); if (sat) return;
            var lamp = G.World.AddLamp(glow, seat, Vector3.down, new Color(.45f, .8f, 1f), .7f, 4.5f); c.OnLeave(() => G.World?.RemoveLamp(glow)); if (AssetCatalog.Has<GameObject>("shoe_single")) c.Spawn("shoe_single", front, h.Yaw + 24f, "sim_shoe"); bool told = false;
            while (!sat)
            {
                c.Sfx("breath_in_slow", seat, .8f); if (!told && c.Near(h.Pos, 9f)) { told = true; c.Caption("cap_breath_close", seat, 2.5f); } if (lamp != null) lamp.Intensity = .85f; await c.Wait(1.7f); c.Sfx("breath_out_slow", seat, .7f); if (lamp != null) lamp.Intensity = .5f; await c.Until(() => sat, 3.4f);
            }
            if (lamp != null) lamp.On = false; c.Sfx("light_switch_far", seat, .4f); // now it is dark in there, and that is what he wants
        }
        /// <summary>They stand between the machines like everything else in here. The first who kill.</summary>
        static async Awaitable FromTheDark(StoryContext c, Noise n)
        {
            await c.Until(() => n.Screams && c.Room == "arcade"); if (G.Game is { DeathsHere: > 0 }) c.Beside(SomebodySatHere); await c.Wait(G.Game is { DeathsHere: > 0 } ? 15f : 9f); await c.Until(() => !c.S.Speaking && c.Room == "arcade" && !watching); n.Woken = true;
            c.Beside(AtHisBack); foreach (var id in arcadeIds) { if (G.Enemies?.Mannequin(id) is not { } m) continue; m.Patience = c.ByDiff(4f, 3f, 1.4f); await c.Until(() => !m.Transform || !m.SeenNow && Flat(m.Transform.position, c.Me) > 4f, 30f); if (m.Transform) m.State = MannequinState.Hunting; await c.Wait(5f, 9f); }
        }

        /// <summary>With both hands in the box he hears nothing but eight machines. What has come up to him in the meantime says so itself, once, before it does anything: porcelain on porcelain, as near as his own collar.</summary>
        static async Awaitable AtHisBack(StoryContext c)
        {
            string told = null; while (true)
            {
                await c.Wait(.1f); string near = null; Vector3 at = default; foreach (var id in arcadeIds) if (G.Enemies?.Mannequin(id) is { State: MannequinState.Hunting, SeenNow: false, Transform: { } } m && Flat(m.Transform.position, c.Me) < 1.5f) { near = id; at = Face(m); break; }
                if (near == null) { told = null; continue; } if (told == near) continue; told = near; c.Sfx("mannequin_hand", at, 1f); c.Caption("bark_cap_scrape_near", at, 2f); G.Player?.Shake(.1f, .25f);
            }
        }

        // ---- c2.23 : look what I did. Nothing comes. It really does not
        static void RailSetup(StoryContext c)
        {
            Night(c, "arcade_door"); G.Enemies?.CalmAll(); if (!c.Loading) return; foreach (var id in cabLamps) Lamp(id, Array.IndexOf(cabLamps, id) == c.Get(LeftOn, 6) - 1);
        }
        static async Awaitable IDidThat(StoryContext c)
        {
            bool Rail() => c.Near("gallery_rail", 2.7f); bool Bench() => c.Near("bench_charge", 2.3f); bool plugged = false, posted = false; float here = 0f, t0 = c.Now; int films = c.S.FilmPresses; var post = By("bench_charge", 1f, 1f, .98f); ConeStands(c); // from the evening. Somebody has set it up again, square to the tiles; whoever looked at the floor in c2.06 knows who
            if (G.World?.Lamp("vend_f") is { } drinks) c.LoopAt("vending_loop", drinks.Position, .3f, 14f); if (c.NG) c.Spawn("smartphone", By("bench_charge", .45f, .35f, .47f), StoryContext.At("bench_charge").Yaw + 80f, "second_phone");
            c.Beside(async b => { await b.Until(Rail); await b.Wait(1.4f); b.Sfx("doll_note", b.Me + Vector3.up * 6f, .18f); await Quiet(b); if (!b.First("eleven_lights")) return; await b.Say("c2_23_danny_02"); await b.Wait(1.8f); await b.Say("c2_23_danny_01"); });
            c.Spot("charge", post, "ui_act_interact", _ => { plugged = true; c.Sfx("phone_charge", post, .8f); c.Beside(async b => { while (G.Player != null && G.Player.Battery < 40f && b.Near(post, 4f)) { G.Player.Battery = Mathf.Min(40f, G.Player.Battery + 3.4f * b.Dt); await b.Frame(); } }); }, 0f, 2f, true, () => Fixed(NightPanels.B));
            c.Beside(async b => // a picture over the rail, and the two sentences after it. Whoever takes none says them all the same
            {
                await b.Until(() => Rail() && b.S.FilmPresses > films || plugged || here > 17f); if (Rail() && b.S.FilmPresses > films) { await b.Wait(.2f); b.Sfx("phone_photo", null, .8f); await b.Fade(.75f, 0f); await b.Fade(0f, .3f); b.Set(Picture, true); G.UI?.UnlockAlbum("posted_lights"); posted = true; }
                await b.Wait(1.2f); await b.Until(() => here > 9f || !Rail(), 12f); await Quiet(b); await b.Say("c2_23_danny_03"); await b.Wait(1f); G.UI?.Toast(StoryContext.T("c2_01_ui_noservice"), 2.4f); await b.Wait(3f); await Quiet(b); await b.Say("c2_23_danny_04"); posted = true;
            });
            c.Beside(async b => { await b.Until(() => here > 40f); b.Chat("c2_23_chat_01"); });
            // Whoever goes out the way he came in, through the playhouse, has not walked past the rail yet: only from the gallery on can he leave it behind
            float outside = c.Room == "concourse_f" ? c.Now : -1f; using var g = c.Goal("goto", "gallery_rail", StoryContext.Pos("gallery_rail"), 2f); while (true) { await c.Frame(); if (watching) continue; if (Rail() || Bench()) here += c.Dt; if (outside < 0f && c.Room == "concourse_f") outside = c.Now; bool away = !Rail() && !Bench() && !c.Near("gallery_rail", 11f); if (away && (outside < 0f ? c.Now - t0 > 45f : c.Now - outside > 6f || c.Room != "concourse_f") || here > 25f && (posted && !c.S.Speaking && !Rail() && !Bench() || here > 56f) || c.Now - t0 > 120f) break; if (c.Speedrun && here > .2f) break; } await Quiet(c, 8f);
        }
        static void RailEnd(StoryContext c) { G.World?.Despawn("second_phone"); }

        // ---- c2.08 : both rules together. And one thing shown plainly, once: he was not threatening. He was dressing the window
        const string Walker = "walkway_figure", ArmUp = "taught_arm"; static Vector3 BehindGlass => By("play_door", 2.75f, -7.2f); static Vector3 Pane => By("play_door", 1.52f, -7.1f, 1.72f); static Vector3 OnTheWalkway => By("play_door", -2.6f, -7.6f);
        static void GlassSetup(StoryContext c)
        {
            Night(c, "arcade_door", MusicState.Dread); UshersStand(c); if (Among(c.Room, "cinema_foyer cinema")) return; var way = StoryContext.At("play_door").Yaw + 180f; var p = G.Enemies?.Peeky; if (p != null && p.State == PeekyState.Dormant) { p.Appear(BehindGlass, way, PeekyState.Display); p.Lethal = false; }
            bool arm = c.Get(ArmUp, false); Figure(Walker, Ground(OnTheWalkway), way + 90f, arm ? "wave" : "stand"); if (c.NG) G.World?.FogGlass(Pane, .3f, .5f, 1f); // tonight the smile is there already, on this side of the glass
        }
        static async Awaitable CornerOfYourEye(StoryContext c)
        {
            c.Objective("c2_08_obj", "cinema_box", "c2_08_obj_hint"); var p = G.Enemies?.Peeky; var m = G.Enemies?.Mannequin(Walker);
            if (p is { Visible: true, Transform: { } } && m is { Transform: { } } && !Among(c.Room, "cinema_foyer cinema")) c.Beside(b => DressesTheWindow(b, p, m));
            using (c.Goal("goto", "cinema_box", StoryContext.Pos("cinema_box"), 2f)) await c.Until(() => Among(c.Room, "cinema_foyer cinema") && !watching); if (!c.Speedrun) await Ushers(c); await c.Until(() => !watching); c.Done(); await Quiet(c, 5f);
        }
        static void GlassEnd(StoryContext c)
        {
            UshersGo(); if (G.Enemies?.Peeky is { } p && p.State != PeekyState.Dormant) { if (!(p.Transform && InView(p.Transform.position + Vector3.up * 1.7f))) p.Vanish(); p.LookAt(null); } if (G.Enemies?.Mannequin(Walker) is { } m) m.State = MannequinState.Prop;
        }
        static async Awaitable DressesTheWindow(StoryContext c, IPeeky p, IMannequin m)
        {
            Vector3 Lens() => p.Transform ? p.Transform.position + Vector3.up * 2f : Pane; bool Close() => Flat(c.Me, Pane) < 15f && c.Room == "concourse_f"; await c.Until(Close);
            c.Beside(async b => { await b.Until(() => InView(Lens()) || Flat(b.Me, Pane) < 8f); await b.Wait(.8f); await Quiet(b); if (b.First("corner_of_your_eye")) await b.Say("c2_08_danny_01"); }); m.State = MannequinState.Hunting; if (c.Diff == Difficulty.Viewer) m.Speed *= .7f;
            c.Beside(async b => { await b.Until(() => { float d = Flat(b.Me, Pane); return d < (G.Player is { IsRunning: true } ? 8f : 5.5f) && (G.Player is { IsRunning: true } || !b.Looking(Pane, 30f)); }); b.Sfx("glass_knuckles", Pane, .8f); b.Caption("cap_glass_tap", Pane); }); c.Beside(async b => { while (true) { await b.Idle(16f); if (Close()) { b.Sfx("glass_tap", Pane, .6f); b.Caption("cap_glass_tap", Pane); } await b.Wait(14f); } });

            // The lens goes from him to the figure. A whir. An arm goes up, slowly, the way one shows somebody
            await c.Until(() => Flat(c.Me, Pane) < 11f || c.Get(ArmUp, false)); var stood = c.Me; await c.Wait(.6f); bool passes = Flat(stood, c.Me) > .6f; if (!passes) { await c.Wait(1.6f); await Quiet(c, 6f); } /* whoever walks straight on does not get a second look: it happens while he passes */ m.State = MannequinState.Prop; p.LookAt(m.Transform); c.Sfx("lens", Lens(), .9f); c.Caption("cap_lens", Lens()); await c.Wait(.9f); if (Flat(c.Me, Pane) < 14f) c.Glance(Lens(), .28f, 1.6f);
            int servo = c.LoopAt("peeky_servo_loop", Lens(), .4f, 14f); p.SetPose("wave", 2.2f); await c.Wait(2.6f); G.Audio?.StopLoop(servo, .3f);
            if (!c.Get(ArmUp, false)) { await c.Until(() => !m.Transform || !m.SeenNow, 25f); if (!m.Transform || m.SeenNow) return; m.SetPose("wave", 0f); c.Set(ArmUp, true); c.Sfx("mannequin_scrape", m.Transform.position, .8f); c.Caption("cap_scrape", m.Transform.position + Vector3.up); G.Enemies?.MakeNoise(m.Transform.position, .1f, Walker); }
            await c.Until(() => !m.Transform || c.Looking(Face(m), 20f) || !Close(), 30f); if (m.Transform && c.Looking(Face(m), 24f)) { await c.Wait(.6f); if (c.First("with_brides")) await c.Say("c2_08_danny_03"); } if (!Close()) return;

            // And because it has turned out so well
            await c.Wait(1.2f); p.LookAt(null); p.SetPose("tap", .4f); if (!c.NG) { for (float t = 0f; t < 1f; t += c.Dt / 2.4f) { G.World?.FogGlass(Pane, .3f, .45f, t); await c.Frame(); } c.Sfx("glass_tap", Pane, .3f, 1.3f); } p.SetPose(null, .6f);
            await c.Until(() => c.Looking(Pane, 20f) || !Close(), 14f); if (Close()) { await c.Wait(.5f); await Quiet(c); if (c.First("proud_of_that")) await c.Say("c2_08_danny_02"); } await c.Wait(1.5f); c.Chat("c2_08_chat_01"); await c.Wait(4f); if (m.Transform && !m.SeenNow) m.State = MannequinState.Hunting;
        }

        // ---- c2.91 : inside the head. It smells like soup, he cannot see his feet, and she laughs
        internal static async Awaitable Tryout(StoryContext c)
        {
            G.Enemies?.CalmAll(); try { await c.Tape("T4", "play_stage", MakeHerLaugh, "none"); } finally { G.Enemies?.Despawn("tryout_nell"); G.Enemies?.Despawn("tryout_boss"); G.World?.Despawn("tryout_chair"); }
        }
        static async Awaitable MakeHerLaugh(StoryContext c)
        {
            var stage = StoryContext.At("play_stage"); float hall = stage.Yaw + 180f; G.Player?.Teleport(stage.Pos, hall); c.Allow(run: false, pose: false, hide: false, film: false, phone: false); Vector3 seat = By("play_stage", -3.4f, .35f), door = By("play_stage", -3.1f, -2.4f);
            var nell = Tapes(c, "nell", "tryout_nell", seat, stage.Yaw, "nell", "hand_on_hip"); var boss = Tapes(c, "worker", "tryout_boss", door, YawTo(door, stage.Pos), null, "arms_crossed"); c.S.Place("sam", G.Player?.Transform); c.OnLeave(() => c.S.Place("sam", null)); TapeCard("t4_label", "t4_osd_01", "t4_obj");
            c.Shot(stage.Pos + Vector3.up * 2.05f, seat + Vector3.up * 1.35f, 0f, 38f); int air = c.Loop("peeky_breath_loop", G.Player?.Transform, .45f, 3f); int steps = 0; float last = c.Now; bool talked = false, holds = false;
            await c.Wait(1.6f); await c.Say("t4_sam_01"); await c.Wait(.6f); await Speak(c, "t4_nell_01", nell);
            // Every step comes half a beat late, because he cannot see his feet. That is where it comes from
            c.Verb("tryout_dance", "t_prompt_dance", _ => { if (c.Now - last < .45f) return; last = c.Now; steps++; int side = steps % 2 == 0 ? 1 : -1; c.Beside(async b => { await b.Wait(.34f); b.Sfx("peeky_step_soft", stage.Pos, .8f); G.Player?.Shake(.35f, .3f); b.Shot(stage.Pos + Vector3.up * 2.05f + Quaternion.Euler(0f, hall, 0f) * new Vector3(side * .22f, side * .03f, 0f), seat + Vector3.up * 1.3f, .4f, 38f); await b.Wait(.3f); b.Sfx("crowd_laugh", seat + Vector3.up * 1.5f, Mathf.Min(.5f, .1f * steps), 1.25f); }); }, false, () => !talked || holds);
            c.Beside(async b => { while (steps == 0) { await b.Wait(9f); if (steps > 0) break; nell?.SetPose(b.Now % 2f < 1f ? "peek_fingers" : "cover_eyes"); await b.Wait(2f); nell?.SetPose("hand_on_hip"); } }); // she makes faces at him until he moves
            using (c.Goal("interact", "tryout_dance", c.InFront(), 60f))
            {
                await c.Until(() => steps >= 3, 45f); nell?.SetPose("laugh"); await c.Say("t4_sam_02"); await c.Until(() => steps >= 6, 20f); await c.Say("t4_sam_03"); await c.Wait(.4f); await Speak(c, "t4_nell_03", nell); talked = true; boss?.LookAt(G.Player?.Transform); await c.Wait(.5f); await Speak(c, "t4_crowd_01", boss);
            }
            // Peeky does not talk. He holds his breath and dances
            G.UI?.Toast(StoryContext.T("ui_act_holdbreath"), 4f); using (c.Goal("press", "HoldBreath")) await c.Until(() => G.Player is { HoldingBreath: true }, 9f); G.Audio?.LoopParam(air, .1f, 1f); holds = true; int from = steps; using (c.Goal("interact", "tryout_dance", c.InFront(), 60f)) await c.Until(() => steps >= from + 3, 14f);
            nell?.SetPose("laugh"); c.Sfx("crowd_laugh", seat + Vector3.up * 1.5f, .6f, 1.3f); await Speak(c, "t4_nell_02", nell); await c.Wait(1.2f); await Speak(c, "t4_crowd_02", boss); await c.Wait(1.6f); c.EndShot(0f);
        }
    }
}
