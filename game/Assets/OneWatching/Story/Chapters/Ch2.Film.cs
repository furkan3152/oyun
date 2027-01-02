using System;
using System.Collections.Generic;
using UnityEngine;
namespace OneWatching
{
    // Four minutes in which nothing happens. Then three circuits hold, a mall that has been dead for hours is delighted, and he asks why the music is on. And in between, for whoever stays where he is: a pretzel.
    public sealed partial class Ch2
    {
        // ---- c2.09 : there is nobody in here. Nobody is added to this scene, by anyone, ever
        const string WrongSeat = "cinema_seat_wrong", Screen = "cinema_screen", RearDoor = "d_cin_rear";
        static void FilmSetup(StoryContext c)
        {
            Night(c, "cinema_box"); G.Enemies?.CalmAll(); if (G.Enemies?.Peeky is { } p && p.State != PeekyState.Dormant) p.Vanish(); if (G.Enemies?.Mannequin(Walker) is { } m) m.State = MannequinState.Prop; UshersGo();
            if (!c.Get("seat_down", false)) SeatIs(false); // folded up like all the others, until the film is over
            if (c.Get(Camp, "sofa") == "cinema") { G.World?.Despawn("his_bed"); var row = StoryContext.At("camp_row"); c.Spawn("folded_stack", By("camp_row", .35f), row.Yaw, "his_bed", true); } // somebody has folded his sleeping bag. He says nothing about it, and neither do we
        }
        static void SeatIs(bool down) { var s = G.World?.Prop(WrongSeat); if (s && s.activeSelf != down) s.SetActive(down); }
        static async Awaitable NothingHappens(StoryContext c)
        {
            bool In() => Among(c.Room, "cinema"); if (c.Early && !In()) { c.Question("c2_09_chat_01", 6f); return; } bool answered = false; void Said(string id) { if (id == "c2_09_chat_01") answered = true; } Ev.Answered += Said; c.OnLeave(() => Ev.Answered -= Said);
            c.Objective("c2_09_obj", NightPanels.C, "c2_09_obj_hint"); BesideTheRows(c); c.Beside(async b => { await b.Until(In); await b.Wait(1.1f); await Quiet(b); if (b.First("sold_out")) await b.Say("c2_09_danny_01"); });
            if (!c.Early) await c.Panel(NightPanels.C); c.Done(); await Ninety(c, In);

            // Now. It has to be now. ... It is not
            Vector3 seat = PropAt(WrongSeat, StoryContext.Pos("camp_row")) + Vector3.up * .5f; await c.Until(() => !InView(seat), 20f); if (!InView(seat)) { SeatIs(true); c.Set("seat_down", true); if (c.NG) { var two = By("camp_row", 1.35f, 1.25f); c.Spawn("cinema_seat_down", two, StoryContext.At("camp_row").Yaw + 180f, "seat_two", true); } }
            c.Beside(async b => { await b.Until(() => b.Get("seat_down", false) && InView(seat) && b.Looking(seat, 24f) && (Flat(seat, b.Me) < 9f || G.World != null && G.World.LightAt(seat) > .12f)); await b.Wait(.5f); await Quiet(b); if (b.First("not_asking")) await b.Say("c2_09_danny_03"); });
            await c.Wait(In() ? 6f : .5f); c.Question("c2_09_chat_01", 6f); using (c.Goal("answer", "c2_09_chat_01")) await c.Until(() => answered || !In() && !c.Answering, 24f);
            using (c.Goal("goto", "cinema_box", StoryContext.Pos("cinema_box"), 2f)) await c.Until(() => !In(), 60f); await c.Until(() => !c.Answering, 14f); await Quiet(c, 8f);
        }
        static void FilmEnd(StoryContext c) { if (G.World?.Door(RearDoor) is { Openness: > .01f } d) d.OpenBy(0f, .6f); }

        /// <summary>One reel: an advertisement of this place, and after it a good deal of white film. It runs whether he stays or not.</summary>
        static async Awaitable Ninety(StoryContext c, Func<bool> inside)
        {
            Vector3 machine = StoryContext.Up("cinema_projector", 1.3f), wall = StoryContext.Up(Screen, 2.6f); var film = new Advertisement(); c.OnLeave(film.Dispose); int run = c.LoopAt("projector_loop", machine, .7f, 26f); c.OnLeave(() => G.Audio?.StopLoop(run, .2f)); var beam = G.World?.Lamp("beam"); var screen = G.World?.Lamp("screen"); float b0 = beam?.Intensity ?? 1f, s0 = screen?.Intensity ?? 1f; void Back() { if (beam != null) beam.Intensity = b0; if (screen != null) screen.Intensity = s0; } c.OnLeave(Back);
            c.Sfx("projector_start", machine, .8f); if (inside() && !c.Speedrun) G.Player?.LookAt(wall, 2.2f); /* he comes from the box with his nose at a wall: what runs is behind him */  if (beam != null) beam.On = true; if (screen != null) screen.On = true; c.S.Place("pa", c.S.Point("film", wall, Quaternion.identity)); c.OnLeave(() => c.S.Place("pa", null)); G.UI?.Toast(StoryContext.T("c2_09_ui_ad"), 4f);
            using var voices = c.BesideUntil(async b => { await b.Wait(3.2f); await Quiet(b); if (inside() && b.First("ninety")) await b.Say("c2_09_danny_02"); await b.Until(() => film.Playing >= 1); await Quiet(b); await b.Say("c2_09_pa_01"); await b.Until(() => film.Playing >= 2); await Quiet(b); await b.Say("c2_09_pa_02"); });
            float all = c.Speedrun ? 24f : 90f, t = 0f, away = 0f; int[] told = { 90, 60, 30, 10 }; int say = 0; using var g = c.Goal("wait");
            while (t < all && away < 5f)
            {
                await c.Frame(); if (watching) continue; t += c.Dt; away = inside() ? 0f : away + c.Dt; film.Show(t); if (say < told.Length && all - t <= told[say]) { if (t > 5f && inside()) G.UI?.Toast(Fill("c2_09_ui_reel", "{seconds}", told[say]), 1.8f); say++; }
                float k = Mathf.Lerp(.35f, 1f, .5f + .5f * Mathf.Cos(t * Mathf.PI * 2f / 8f)); if (beam != null) beam.Intensity = b0 * k; if (screen != null) screen.Intensity = s0 * k; // the film goes dark and bright in waves of eight seconds, never faster
            }
            film.Dispose(); G.Audio?.StopLoop(run, .25f); c.Sfx("mg_film_slip", machine, .6f); c.Sfx("projector_stop", machine, .8f); Back(); if (beam != null) beam.On = false; if (screen != null) screen.On = false;
        }

        /// <summary>Under the seats and at the rear door: what one finds in a cinema. Nothing else.</summary>
        static void BesideTheRows(StoryContext c)
        {
            Vector3 shoe = By("cinema_seat", 1.9f, 1.35f, .02f), rear = By("cinema_rear", .72f, 0f, 1.05f); c.Spawn("shoe_single", shoe, 130f, "lost_shoe", true); var under = c.Spot("under_the_seats", shoe + Vector3.up * .12f, "ui_act_look", _ => { c.Sfx("cloth_move", shoe, .3f); G.Player?.LookAt(shoe, .5f); }, 0f, 1.7f, false); c.Extras("under_the_seats", under);
            var door = c.Spot("rear_door", rear, "ui_act_interact", _ => c.Beside(async b => { var d = G.World?.Door(RearDoor); if (d == null || d.Openness > .02f) return; b.Sfx("door_peek_metal", rear, .7f); d.OpenBy(.09f, .5f); await b.Wait(.45f); b.Sfx("bag_drop", rear + Vector3.down * .6f, .6f, .7f); await b.Wait(4f); await b.Until(() => !b.Near("cinema_rear", 1.6f), 20f); d.OpenBy(0f, .8f); }), 0f, 1.8f, false); c.Extras("rear_door", door); // rolls of carpet lean against it from outside. A hand's width, and dark
        }

        /// <summary>A small old advertisement, drawn once: the front of the mall under a sun that goes up, the face, and then white film with a hair in it.</summary>
        sealed class Advertisement : IDisposable
        {
            const int W = 160, H = 90; readonly Texture2D[] f = new Texture2D[5]; int shown = -1; bool gone; /** 0 leader, 1 the mall, 2 the smile, 3 white */ public int Playing { get; private set; }
            public Advertisement()
            {
                var px = new Color[W * H]; for (int n = 0; n < f.Length; n++)
                {
                    for (int y = 0; y < H; y++) for (int x = 0; x < W; x++) px[y * W + x] = n switch { 0 => Leader(x, y), 1 => Front(x, y), 2 => Smile(x, y), _ => new Color(.93f, .9f, .82f) }; var rng = Rng.For(1996, "c2.09", "grain", n);
                    if (n >= 3) { int hx = n == 3 ? 96 : 101; for (int i = 0; i < 26; i++) { int x = hx + (int)(5f * Mathf.Sin(i * .21f)), y = 20 + i; px[y * W + x] = new Color(.25f, .2f, .16f); } }
                    for (int i = 0; i < px.Length; i++) { float u = i % W / (float)W - .5f, v = i / W / (float)H - .5f, k = 1.05f - 1.1f * (u * u + v * v) + (float)(rng.Value - .5) * .07f; px[i] = new Color(px[i].r * k * 1.02f, px[i].g * k * .95f, px[i].b * k * .82f, 1f); }
                    f[n] = new Texture2D(W, H, TextureFormat.RGBA32, false) { name = "advertisement " + n, wrapMode = TextureWrapMode.Clamp }; f[n].SetPixels(px); f[n].Apply(false, true);
                }
            }
            static Color Leader(int x, int y) { float d = Mathf.Sqrt((x - W / 2f) * (x - W / 2f) + (y - H / 2f) * (y - H / 2f)); return Mathf.Abs(d - 32f) < 1.2f || Mathf.Abs(d - 26f) < .8f || x == W / 2 || y == H / 2 ? new Color(.2f, .19f, .17f) : new Color(.72f, .7f, .64f); }
            static Color Front(int x, int y)
            {
                float d = Mathf.Sqrt((x - 118f) * (x - 118f) + (y - 66f) * (y - 66f)); var sky = Color.Lerp(new Color(.98f, .82f, .56f), new Color(.5f, .7f, .84f), y / (float)H); if (d < 10f) sky = new Color(1f, .95f, .74f); else if (d < 26f && Mathf.Repeat(Mathf.Atan2(y - 66f, x - 118f) * 16f / (Mathf.PI * 2f), 1f) < .4f) sky = Color.Lerp(sky, new Color(1f, .93f, .7f), .6f);
                if (y < 14) return new Color(.42f, .4f, .38f); if (x > 18 && x < 142 && y < 46) { if (x > 62 && x < 98 && y < 36) return x % 9 == 0 ? new Color(.35f, .3f, .27f) : new Color(1f, .88f, .6f); if (y > 38 && y < 43) return new Color(.8f, .24f, .2f); return (x / 8 + y / 6) % 7 == 0 ? new Color(.78f, .66f, .54f) : new Color(.84f, .73f, .6f); } return sky;
            }
            static Color Smile(int x, int y)
            {
                float dx = (x - W / 2f) / 30f, dy = (y - 47f) / 34f, r = dx * dx + dy * dy; if (r > 1f) return Mathf.Repeat(Mathf.Atan2(y - 47f, x - W / 2f) * 18f / (Mathf.PI * 2f), 1f) < .5f ? new Color(.93f, .84f, .66f) : new Color(.86f, .38f, .3f);
                float l = Mathf.Sqrt((x - 69f) * (x - 69f) + (y - 57f) * (y - 57f)), q = Mathf.Sqrt((x - 91f) * (x - 91f) + (y - 57f) * (y - 57f)), eye = Mathf.Min(l, q); if (eye < 2.4f) return new Color(.96f, .94f, .86f); if (eye < 6f) return new Color(.1f, .09f, .09f); if (eye < 7.4f) return new Color(.5f, .4f, .2f);
                float m = 35f + (x - W / 2f) * (x - W / 2f) / 24f; return Mathf.Abs(x - W / 2f) < 17f && Mathf.Abs(y - m) < 1.6f ? new Color(.24f, .12f, .08f) : Color.Lerp(new Color(.95f, .74f, .2f), new Color(.8f, .56f, .12f), r);
            }
            public void Show(float t)
            {
                if (gone) return; Playing = t < 7f ? 0 : t < 13f ? 1 : t < 21f ? 2 : 3; int n = Playing < 3 ? Playing : 3 + (int)(t / 2.5f) % 2; if (n == shown) return; shown = n; G.World?.SetScreen(Screen, f[n]);
            }
            public void Dispose() { if (gone) return; gone = true; G.World?.SetScreen(Screen, null); foreach (var x in f) if (x) UnityEngine.Object.Destroy(x); }
        }

        // ---- c2.10 : three circuits, two and a half minutes of a mall that wants to open
        readonly struct InWindow { public readonly string Id, At, Street, Pose; public readonly float Side; public readonly int Number; public InWindow(string id, string at, float side, string street, string pose, int number = 0) { Id = id; At = at; Side = side; Street = street; Pose = pose; Number = number; } }
        static readonly InWindow[] windows = { new("win_play", "pose_play", 1.4f, "play_door", "wave"), new("win_cinema", "pose_cinema", 1.4f, "gallery_w", "present"), new("window_1", "pedestal_1", 0f, "corridor_g_w", "hand_on_hip", 1), new("window_2", "pedestal_2", 0f, "bellamys_door", "present", 2), new("window_4", "pedestal_4", 0f, "bellamys_door", "wave", 4), new("window_5", "pedestal_5", 0f, "bellamys_door", "clap_open", 5), new("window_7", "bellamys_window_r", 0f, "bellamys_door", "wave_low", 7), new("win_toy", "pose_toys", 1.4f, "toys_door", "arms_crossed") };
        /// <summary>Six of them stand where the contest left them, on their numbers; the seventh is the one with the hand half up.</summary>
        static Vector3 Stands(in InWindow w) { var block = G.World?.Prop(w.At); return block ? block.transform.position + Vector3.up * .35f : By(w.At, 0f, w.Side); } static float Faces(in InWindow w) => StoryContext.At(G.Layout != null && G.Layout.Has(w.At) ? w.At : "pose_bell_r").Yaw;
        static bool Down(StoryContext c) => Among(c.Room, "svc_west stairs_b") || c.Me.y < StoryContext.Pos("corridor_g_w").y - 1.6f;
        static void MusicSetup(StoryContext c)
        {
            if (c.Diff == Difficulty.Lost && !c.Get("a_went_out", false)) { c.Set("a_went_out", true); if (G.Run != null && G.Run.Panels.On(NightPanels.A)) c.SwitchOff(NightPanels.A); } bool dead = G.Run != null && !G.Run.Panels.On(NightPanels.A);
            Night(c, "cinema_box", dead ? MusicState.None : MusicState.MallDay, dead ? LightPreset.Blackout : LightPreset.ClosedNight); G.Enemies?.CalmAll(); if (!dead) G.Audio?.MusicParam("detune", -12f); c.OnLeave(() => { G.Audio?.MusicParam("detune", 0f); G.Audio?.MusicParam("drag", 0f); }); Lamp("hoist_hand", true); // somebody hung it there so that nobody falls
            UshersGo(); string how = c.Version("6"); Vector3 way = StoryContext.Pos("stairs_g_door"); foreach (var w in windows)
            {
                Vector3 at = Stands(w); string pose = c.NG && w.Id == "window_1" ? "danny" : how == "obey+" ? "point_forward" : how == "show+" ? "copy_film" : w.Pose; var m = Figure(w.Id, at, how == "obey+" ? YawTo(at, way) : Faces(w), pose, MannequinState.Prop, w.Number); if (m == null) continue; if (!m.SeenNow) { m.Teleport(at, how == "obey+" ? YawTo(at, way) : Faces(w)); m.SetPose(pose); } if (how == "show+") m.TurnHeadTo(StoryContext.Up(w.Street, 1.6f));
            }
        }
        static async Awaitable WhyIsTheMusicOn(StoryContext c)
        {
            c.Objective("c2_10_obj", "stairs_b_door", "c2_10_ui_01_hint"); if (G.Run != null && !G.Run.Panels.On(NightPanels.A)) { if (c.Get(WireFrom, "") == Steel) c.Beside(ItWasTheHanger); await c.Race(async b => await b.Panel(NightPanels.A), async b => await b.Until(() => Down(b))); if (Down(c)) { c.Done(); return; } c.Light(LightPreset.ClosedNight, 1.5f); c.Music(MusicState.MallDay, 1f); G.Audio?.MusicParam("detune", -12f); }
            string how = c.Version("6"); var gone = new List<Vector3>(); bool dark = false; c.Sfx("power_up", c.Me + Vector3.up * 5f, .8f); G.UI?.Toast(StoryContext.T("c2_10_ui_power"), 3.5f); if (c.First("why_the_music")) c.Beside(async b => { await b.Wait(1.3f); await Quiet(b); await b.Say("c2_10_danny_01"); });
            passing = true; c.Beside(HeComesUp); c.Beside(b => OutOfTheWindows(b, gone, () => dark)); c.Beside(b => PastTheWindows(b, gone, how)); c.Beside(Coughs); c.Beside(HandLamp); c.Beside(BoothFlash); if (how == "look+") c.Beside(OneOfThem); if (how == "obey+") c.Beside(async b => { await b.Until(() => b.Near("stairs_f_door", 13f) || b.Near("corridor_g_w", 13f)); Sign("mind_note_01", 4.5f); });

            // Two percent every ten seconds, and then the dark, from the east. Whoever is quick meets it on the stairs
            float all = c.Speedrun ? 15f : 150f, t = 0f, stairs = 0f, sink = 30f, tell = 5f; var lit = new List<(ILamp lamp, float full)>(); foreach (var id in new[] { "win_toys", "play_night", "win_bell_r", "starlite", "win_bell_l" }) if (G.World?.Lamp(id) is { } l) lit.Add((l, l.Intensity)); c.OnLeave(() => { foreach (var (l, full) in lit) l.Intensity = full; }); bool warned = false;
            // A coat hanger is no wire. It carries the lamps of one circuit for hours, and the whole street for as long as it takes him to walk to the stairs
            bool hanger = c.Get(WireFrom, "") == Steel && c.Diff != Difficulty.Lost && !c.Speedrun && !c.Get("a_went_out", false); bool Gives() => hanger && c.Me.y < (passing ? 1.2f : 4.2f);
            var g = c.Goal("goto", "stairs_b_door", StoryContext.Pos("stairs_b_door"), 1.6f); c.OnLeave(() => g.Dispose()); while ((!Down(c) || hanger) && !dark)
            {
                await c.Frame(); if (watching) continue; t += c.Dt; if (Among(c.Room, "stairs_f stairs_g")) stairs += c.Dt; if (t > sink) { sink += 10f; float k = Mathf.Max(.5f, 1f - (sink - 30f) / 10f * .02f); foreach (var (l, full) in lit) l.Intensity = full * k; }
                if (t > tell) { tell += 30f; int s = Mathf.Max(0, Mathf.CeilToInt(all - t)); G.UI?.Toast(StoryContext.T("c2_10_ui_battery").Replace("{time}", s / 60 + ":" + (s % 60).ToString("00")), 2.2f); } if (!warned && t > all - 14f) { warned = true; c.Chat("c2_10_chat_01"); }
                if (t < all && !Gives() && (t < 12f || stairs < 1.4f || hanger)) continue; dark = true; if (hanger) { c.Set("a_went_out", true); c.Sfx("elec_spark", StoryContext.Up(NightPanels.A, 1.3f), 1f); c.Sfx("mg_trip", c.Me + Vector3.down * 3f, .5f); c.SwitchOff(NightPanels.A); } bool caught = stairs > 0f && Among(c.Room, "stairs_f stairs_g"); if (!warned) c.Chat("c2_10_chat_01"); await Sinks(c, lit, caught, how == "care+");
            }
            if (hanger) // the engine below wants all three switched in. So back to the box, through the dark he has made himself, with those at his back who have left their windows
            {
                g.Dispose(); c.Objective("c2_10_ui_02", NightPanels.A, "c2_10_ui_02_hint"); c.Beside(ItWasTheHanger); await c.Panel(NightPanels.A); c.Objective("c2_10_obj", "stairs_b_door", "c2_10_ui_01_hint"); g = c.Goal("goto", "stairs_b_door", StoryContext.Pos("stairs_b_door"), 1.6f);
            }
            // In the dark: whoever stands still hears them stop where they are. Down is open
            if (!Down(c)) c.Beside(async b => { await b.Idle(6f); foreach (var w in windows) if (G.Enemies?.Mannequin(w.Id) is { State: MannequinState.Hunting } m) { m.State = MannequinState.Prop; b.Sfx("mannequin_scrape", m.Transform.position, .6f); b.Caption("cap_scrape", m.Transform.position + Vector3.up); await b.Wait(.9f); } });
            await c.Until(() => Down(c) && !watching); c.Done(); if (!dark) { G.Audio?.MusicParam("drag", 1f); c.Sfx("power_down", c.Me + Vector3.up * 6f, .6f); c.Caption("cap_lamps_off", c.Me + Vector3.up * 4f); await c.Wait(2.6f); } await Quiet(c, 5f); // he is below before it is over: then he hears it die above him
        }
        static async Awaitable ItWasTheHanger(StoryContext c)
        {
            await c.Until(() => c.Near(NightPanels.A, 3.2f)); var box = StoryContext.Up(NightPanels.A, 1.3f); c.Sfx("roof_tick", box, .6f, 1.5f); c.Caption("c2_05_cap_02", box, 2.5f); await Quiet(c); if (c.First("the_hanger")) await c.Say("c2_10_danny_06");
        }
        static void MusicEnd(StoryContext c)
        {
            c.Music(MusicState.None, 1.5f); c.Light(LightPreset.Blackout, .6f); G.Audio?.MusicParam("detune", 0f); G.Audio?.MusicParam("drag", 0f); foreach (var id in new[] { "win_toys", "win_bell_r", "win_bell_l" }) Lamp(id, false); if (G.Enemies?.Peeky is { } p && p.State != PeekyState.Dormant) { p.Vanish(); p.EyesOn = true; }
            foreach (var w in windows) if (G.Enemies?.Mannequin(w.Id) is { } m) { m.State = MannequinState.Prop; if (Flat(m.Transform.position, Stands(w)) > 1f && !InView(Face(m))) G.Enemies.Despawn(w.Id); } // gaps in the windows. Where they are now, nobody has written down
        }

        static async Awaitable Sinks(StoryContext c, List<(ILamp lamp, float full)> lit, bool onTheStairs, bool longer)
        {
            float over = onTheStairs ? 4.5f : 20f; G.World?.ShutRows(StoryContext.Pos("stairs_g_door"), over, 0f, LightPreset.Blackout); c.Caption("cap_lamps_off", c.Me + Vector3.up * 3f + Vector3.right * 6f); G.Audio?.MusicParam("drag", 1f);
            if (onTheStairs) c.Beside(async b => { await b.Wait(1.1f); await Quiet(b, 3f); if (b.First("not_on_the_stairs")) await b.Say("c2_10_danny_03"); });
            foreach (var (l, _) in lit) { await c.Wait(over / (lit.Count + 1)); if (longer && l.Id == "win_bell_r") { c.Beside(async b => { await b.Wait(3f); l.On = false; }); continue; } l.On = false; c.Sfx("light_switch_far", l.Position, .5f); } // No. 7 keeps her lamp three seconds longer than anybody
            await c.Wait(over / (lit.Count + 1)); c.Music(MusicState.None, .6f); c.Sfx("power_down", c.Me + Vector3.up * 5f, .7f);
        }
        /// <summary>He walks the street behind the glass and sets them out: always in the next window, the lens turned away, one scrape. One figure less in each.</summary>
        static async Awaitable OutOfTheWindows(StoryContext c, List<Vector3> gone, Func<bool> dark)
        {
            int leave = c.ByDiff(2, 3, 5); string last = null, moved = null; void Moved(string id, string to) => moved = id; Ev.ShopMoved += Moved; c.OnLeave(() => Ev.ShopMoved -= Moved); await c.Wait(8f); await c.Until(() => !passing || Down(c)); await c.Wait(5f);
            for (int n = 0; n < leave && !dark();)
            {
                bool any = false; float after = 0f; for (int k = 0; k < windows.Length; k++) // the nearest one that he does not see
                {
                    int best = -1; float near = float.MaxValue; for (int i = 0; i < windows.Length; i++) { float d = Flat(Stands(windows[i]), c.Me); if (d > after && d < near) { near = d; best = i; } } if (best < 0) break; after = near; var w = windows[best]; if (w.At == last || G.Enemies?.Mannequin(w.Id) is not { State: MannequinState.Prop } m || !m.Transform || Mathf.Abs(m.Transform.position.y - c.Me.y) > 2f || Flat(StoryContext.Pos(w.Street), c.Me) < 6f || !G.Enemies.MoveTheShop(w.Id, w.Street)) continue;
                    any = true; Vector3 from = m.Transform.position; moved = null; if (!await c.Until(() => moved == w.Id, 16f)) break; last = w.At; n++; gone.Add(from); c.Caption("cap_scrape", StoryContext.Up(w.Street, 1f)); m.SetPose("copy_stand"); m.State = MannequinState.Hunting; break;
                }
                await c.Wait(any ? c.ByDiff(17f, 12f, 8f) : 1.2f);
            }
        }
        static async Awaitable PastTheWindows(StoryContext c, List<Vector3> gone, string how)
        {
            IMannequin At(float near) { foreach (var w in windows) if (G.Enemies?.Mannequin(w.Id) is { State: MannequinState.Prop } m && m.Transform && c.Near(m.Transform.position, near) && c.Looking(Face(m), 22f)) return m; return null; }
            if (c.NG) c.Beside(async b => { await b.Until(() => G.Enemies?.Mannequin("window_1") is { State: MannequinState.Prop } m && m.Transform && b.Near(m.Transform.position, 10f) && b.Looking(Face(m, 1.1f), 18f)); await b.Wait(.9f); await Quiet(b); if (b.First("my_shoes")) await b.Say("c2_10_ngp_danny"); });
            c.Beside(async b => { bool Empty() { if (gone.Count < 2) return false; foreach (var p in gone) if (b.Near(p, 22f) && InView(p + Vector3.up * 1.4f) && b.Looking(p + Vector3.up * 1.4f, 16f)) return true; return false; } await b.Until(Empty); await b.Wait(.4f); await Quiet(b); if (b.First("guy_in_that_window")) await b.Say("c2_10_danny_04"); });
            if (how == "show+") c.Beside(async b => { while (true) { await b.Until(() => G.Player is { IsFilming: true }); Pose("present", "wave"); await b.Until(() => G.Player is not { IsFilming: true }); Pose("stand", "stand"); await b.Wait(1f); } void Pose(string one, string two) { int i = 0; foreach (var w in windows) if (G.Enemies?.Mannequin(w.Id) is { State: MannequinState.Prop, SeenNow: false } m) m.SetPose(i++ % 2 == 0 ? one : two); } }); // they pose for the phone, and stop when it sinks. Nobody has seen how
            await c.Until(() => At(10f) != null); await c.Wait(.7f); await Quiet(c); if (c.First("dressed_up")) await c.Say("c2_10_danny_02");
        }
        /// <summary>Under the floor an engine that tries, nearly catches, and gives up.</summary>
        static async Awaitable Coughs(StoryContext c) { var under = StoryContext.Up("stairs_b_door", 1f); await c.Wait(24f); while (true) { await c.Until(() => !c.S.Speaking); c.Sfx("generator_fail", under, .6f); c.Caption("cap_generator", under); G.Player?.Shake(.08f, .5f); await c.Wait(31f, 44f); } }
        static async Awaitable HandLamp(StoryContext c) { var l = G.World?.Lamp("hoist_hand"); if (l == null) return; await c.Until(() => Flat(l.Position, c.Me) < 5f && Mathf.Abs(l.Position.y - c.Me.y) < 3f && c.Looking(l.Position, 20f)); await c.Wait(.9f); await Quiet(c); if (c.First("left_a_light_on")) await c.Say("c2_10_danny_05"); }
        static async Awaitable BoothFlash(StoryContext c) { var at = StoryContext.Up("photo_booth", 1.4f); await c.Until(() => c.Near("photo_booth", 7f)); if (!c.First("booth_wakes")) return; c.Sfx("booth_flash", at, .8f); const string flash = "booth_flash"; c.OnLeave(() => PlanLamps.Set(flash, 0f)); float most = On(Cfg.ReduceFlicker) ? .25f : 1f; for (float t = 0f; t < .5f; t += c.Dt) { PlanLamps.Set(flash, most * (1f - t / .5f) * (1f - t / .5f)); await c.Frame(); } PlanLamps.Set(flash, 0f); await c.Wait(2.1f); /* one flash, dying: through the gap of the curtain it lays its folds on the floor */ c.Sfx("booth_print", at + Vector3.down * .5f, .6f); }
        /// <summary>For whoever looks at everything: in one of the windows it is he who poses. When one looks again, the place is free.</summary>
        static async Awaitable OneOfThem(StoryContext c)
        {
            var p = G.Enemies?.Peeky; Vector3 at = By("pose_toys", 0f, -1.6f); if (p == null) return; await c.Until(() => p.State == PeekyState.Dormant && !InView(at + Vector3.up * 1.8f)); p.Appear(at, StoryContext.At("pose_toys").Yaw, PeekyState.Display); p.Lethal = false; p.EyesOn = false; p.SetPose("wave"); c.OnLeave(() => { p.EyesOn = true; });
            await c.Until(() => c.Looking(at + Vector3.up * 1.9f, 14f) && InView(at + Vector3.up * 1.9f)); await c.Wait(1.2f); await c.Until(() => !InView(at + Vector3.up * 1.8f, 0f)); p.Vanish(); p.EyesOn = true;
        }

        // ---- c2.95 : I'll just stay here. It plays inside whatever scene is running; the clock of the runner starts it after 20 seconds and counts to 75
        const string Doorman = "no_3_doorman", Pretzel = "warm_pretzel"; /** somebody is with him in the cubicle (c2.22): then this is not the evening for pretzels */ static bool guest;
        static void ClosetSetup(StoryContext c) { }
        static bool Closet(out Vector3 inside, out Vector3 ahead, out string id)
        {
            id = G.Player?.HidingIn; inside = Vector3.zero; ahead = Vector3.forward; if (id == null || G.Layout == null || !G.Layout.Hide.TryGetValue(id, out var a)) return false; inside = HidePlaces.At(a); var d = G.World?.Door(id); ahead = d != null ? d.Position - inside : a.Forward; ahead.y = 0f; ahead = ahead.sqrMagnitude > .01f ? ahead.normalized : a.Forward; return true;
        }
        static async Awaitable Occupied(StoryContext c)
        {
            if (guest) { await c.Until(() => !guest); return; } if (!Closet(out var me, out var ahead, out string hide)) return; float t0 = c.Now; async Awaitable At(float s) { while (c.Now - t0 < s) await c.Frame(); } Vector3 gap = me + ahead * .34f, outside = me + ahead * 1.15f; bool shut = false; var leaf = G.World?.Door(hide);
            try
            {
                await c.Say("e2_danny_01"); await At(5f); c.Chat("e2_chat_01"); await At(12f); await c.Say("e2_danny_02");
                await At(24f); c.Sfx("paper_slide", gap, .6f); G.World?.Despawn(Pretzel); c.Spawn("pretzel", gap + Vector3.up * .02f, YawTo(me, outside), Pretzel, true); await c.Wait(1f); if (c.NG) c.Spawn("pretzel", gap + new Vector3(.12f, .02f, .05f), 40f, Pretzel + "_2", true); await c.Say(c.NG ? "e2_danny_05" : "e2_danny_03");
                await At(31f); c.Sfx("eat_crunch", me + Vector3.up, .5f); G.World?.Despawn(Pretzel); G.World?.Despawn(Pretzel + "_2"); await c.Wait(.9f); await c.Say("e2_danny_04"); await At(38f); c.Chat("e2_chat_02"); await At(44f); c.Chat("e2_chat_03"); await At(50f); c.Chat("e2_chat_04");

                // He has no harm in him. He only wanted to know whether it was free
                await At(53.4f); c.Sfx("mannequin_scrape", outside, .5f); var him = Figure(Doorman, outside, YawTo(outside, me), "door", MannequinState.Prop, 3); if (him != null) him.Lethal = false; await At(55f); leaf?.Open(1.4f); c.Sfx("door_creak_slow", gap + Vector3.up, .5f); c.Caption("e2_crowd_01", gap + Vector3.up); if (him != null) c.Glance(Face(him), .6f, 2.4f); await c.Wait(c.NG ? 3.4f : 2.5f);
                leaf?.Close(2f); c.Sfx("door_close_wood", gap + Vector3.up, .3f); c.Caption("e2_crowd_02", gap + Vector3.up); shut = true; await c.Wait(1.2f); await c.Say("e2_danny_06"); await c.Wait(.8f); c.Sfx("paper_slide", outside + Vector3.up * 1.3f, .4f); OccupiedCard(c, hide); await c.Wait(1.5f); await c.Until(() => !(G.Enemies?.Mannequin(Doorman) is { } m && m.Transform && InView(Face(m))), 30f); G.Enemies?.Despawn(Doorman);
            }
            finally { if (!shut && G.Enemies?.Mannequin(Doorman) is { } m) m.State = MannequinState.Returned; }
        }
        static void ClosetEnd(StoryContext c) { }
        /// <summary>From now on this place is his. For the Setup of every later scene of the night: OccupiedCard(c).</summary>
        public static void OccupiedCard(StoryContext c, string hide = null)
        {
            hide ??= c.Get("occupied_at", ""); if (string.IsNullOrEmpty(hide) || G.Layout == null || !G.Layout.Hide.TryGetValue(hide, out var a)) return; HidePlaces.Mark(hide); var inside = HidePlaces.At(a); var d = G.World?.Door(hide); var ahead = d != null ? d.Position - inside : a.Forward; ahead.y = 0f; ahead = ahead.sqrMagnitude > .01f ? ahead.normalized : a.Forward; Vector3 at = inside + ahead * .62f + Vector3.up * 1.2f;
            Put(c, "card_occupied", null, at, Quaternion.LookRotation(ahead).eulerAngles.y, "occupied_card", true); c.Spot("occupied_card", at, "ui_act_look", _ => Sign("c2_95_note_01", 3f), 0f, 1.8f, false);
        }
    }
}
