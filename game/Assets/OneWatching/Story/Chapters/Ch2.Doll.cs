using System;
using UnityEngine;
namespace OneWatching
{
    // c2.04. The information desk, still in order. Then a voice behind a grille, and for two minutes somebody needs him. And the evening of June 13, 1996, on a tape under the counter.
    public sealed partial class Ch2
    {
        const string MapRead = "map_read", Sits = "echo_sits", Rung = "bell_rung";
        static bool InShop(StoryContext c) => c.Room == "toy_kingdom";

        // ---- the desk: a handle on its hook, a torch in its cradle, a walkie-talkie with its light on, a map, a bell. He may help himself whenever he comes by
        static void DeskKit(StoryContext c)
        {
            var old = G.World?.Prop("note_1"); if (old) old.SetActive(false); // the same map lies there as a thing one can take
            void Got(string id, string what)
            {
                if (what != "given" || c.Loading && c.S.BeatTime < 1f) return;
                switch (id)
                {
                    case "walt_map": if (c.First("kit_map")) c.Beside(ReadsMap); break;
                    case "gary_torch": if (c.First("kit_torch")) { Sign("c2_04_note_02", 3f); if (!HasIt("walt_map")) c.Beside(async b => { await b.Wait(.7f); if (HasIt("walt_map") || !b.Near("info_desk", 3.4f)) return; b.Sfx("paper_slide", b.Me + Vector3.up); G.Things?.Give("walt_map"); }); } break; // he leans on the glass for it, and out comes the map
                    case "walkie": if (c.First("kit_walkie")) c.Beside(async b => { b.Sfx("walkie_bubbles", b.Me + Vector3.up * 1.4f, .5f); b.Sfx("radio_chatter", b.Me + Vector3.up * 1.4f, .3f); b.Caption("c2_04_cap_01", null, 3f); await b.Wait(2.6f); await Quiet(b); await b.Say("c2_04_danny_08"); }); break;
                }
                c.S.Progress();
            }
            Ev.ThingChanged += Got; c.OnLeave(() => Ev.ThingChanged -= Got);

            // the bell, and the little card beside it
            var at = By("info_desk", .6f, -.3f, 1.06f); Put(c, "desk_bell", null, at, StoryContext.At("info_desk").Yaw, "desk_bell", true); c.Beside(async b => { if (b.Get("bell_card", false)) return; while (!b.Near(at + Vector3.down, 2.4f) || !b.Looking(at, 14f)) await b.Wait(.2f); b.Set("bell_card", true); Sign("c2_04_note_bell", 3f); });
            float rang = -20f; c.Spot("desk_bell", at, "c2_04_ui_bell", _ => { rang = c.Now; c.Beside(b => RingForService(b, at)); }, 0f, 1.5f, false, () => c.Now - rang > 6f);
            // whoever walks off with the map and has not rung is a man who does not ask
            c.Beside(async b => { if (b.Get("bell_told", false)) return; await b.Until(() => HasIt("walt_map") && !b.Near("info_desk", 8f) || b.Get(Rung, false)); b.Set("bell_told", true); G.Run?.Mind.Note(Habit.OBEY, b.Get(Rung, false), "c2.04.bell"); });

            // While it still stands there it talks to itself: somebody is about, or somebody is at home.
            c.Beside(async b =>
            {
                if (HasIt("walkie") || G.Things?.Def("walkie") == null) return; await b.Until(() => b.Near("info_desk", 4.2f) && !b.S.Speaking); if (HasIt("walkie") || G.Things?.Object("walkie") is not { } o) return; Vector3 w = o.transform.position; bool home = b.Get("walkie_passed", false); b.Set("walkie_passed", true);
                if (home) { b.Sfx("peeky_hum", w, .25f); b.Caption("c2_04_cap_02", w, 2.5f); } else { b.Sfx("walkie_bubbles", w, .4f); b.Sfx("radio_chatter", w, .3f); b.Caption("c2_04_cap_01", w, 3f); }
            });
        }
        static async Awaitable ReadsMap(StoryContext c)
        {
            G.UI?.Toast(StoryContext.T("c2_04_ui_map"), 2.2f); c.Sfx("paper_slide", G.Player?.EyePos, .8f); c.Set(MapRead, true); G.UI?.AddNote("note_01"); G.UI?.ShowNote("note_01"); await c.Wait(1.6f); await Quiet(c); await c.Say("c2_04_danny_01");
        }
        /// <summary>It goes through the whole dark building. It comes back from the far end, and that is all that comes.</summary>
        static async Awaitable RingForService(StoryContext c, Vector3 at)
        {
            c.Sfx("lap_bell", at, .9f); G.Enemies?.MakeNoise(at, .35f, "player"); bool first = !c.Get(Rung, false); c.Set(Rung, true); c.S.Progress(); if (!first) return; Vector3 east = StoryContext.Up("corridor_g_e", 3f), west = StoryContext.Up("corridor_g_w", 3f), up = StoryContext.Up("esc_top", 3f);
            c.Mute(.75f, .15f); await c.Wait(.42f); c.Sfx("lap_bell", east, .3f, .985f); await c.Wait(.36f); c.Sfx("lap_bell", west, .22f, .97f); await c.Wait(.6f); c.Sfx("lap_bell", up, .12f, .95f); await c.Wait(4.5f); c.Mute(0f, 3f);
        }

        // ---- Little Echo. She stands on her shelf in every scene of this chapter until he takes her along
        static Vector3 EchoAt() { var o = G.World?.Prop(Sits); if (o) return o.transform.position + Vector3.up * .16f; var t = G.Things?.Object("little_echo"); return t ? t.transform.position + Vector3.up * .16f : StoryContext.Up("toys_echo_shelf", 1.15f); }
        static void LittleEcho(StoryContext c)
        {
            var twin = G.World?.Prop("echo_doll"); if (twin) twin.SetActive(false); if (G.Things?.Def("little_echo") == null) return;
            void Mine(string id, string what) { if (id != "little_echo" || what != "given" || c.SheIsWithHim) return; c.TakeHerAlong(); G.Run?.Mind.Note(Habit.CARE, true, "c2.04.doll"); c.Set(Squeezed, true); c.S.Progress(); c.Beside(async b => { await b.Wait(.5f); await Quiet(b); await b.Say("c2_04_danny_06"); }); }
            Ev.ThingChanged += Mine; c.OnLeave(() => Ev.ThingChanged -= Mine); var thing = G.Things.Object("little_echo"); if (HasIt("little_echo") || !thing || G.Things.Where("little_echo") != ThingAt.Hook) return;

            // She has two words to say before anybody can put her into a bag: first the hand on her back, then the question.
            var t = thing.transform; var sits = c.Spawn("echo_doll", t.position, t.eulerAngles.y, Sits); thing.SetActive(false); c.OnLeave(() => { if (thing && !HasIt("little_echo")) thing.SetActive(true); }); var at = t.position + Vector3.up * .16f;
            c.Spot("squeeze_doll", at, "c2_04_ui_doll", _ => c.Beside(SqueezeHer), 0f, 1.9f, true, () => !c.Get(Squeezed, false)); bool busy = false;
            c.Spot("take_doll", at, "c2_04_ui_take", _ => { busy = true; if (sits) sits.SetActive(false); thing.SetActive(true); c.Sfx("cloth_move", at, .7f); G.Things.Give("little_echo"); G.World?.Despawn(Sits); }, 0f, 1.9f, true, () => !busy && c.Get(Squeezed, false) && !squeezing);
            c.Beside(async b => { if (b.Get(Squeezed, false)) return; await b.Until(() => InShop(b) && b.Near(at + Vector3.down * 1.1f, 3.4f) && b.Looking(at, 22f)); if (!b.First("not_the_boy")) return; await Quiet(b); await b.Say("c2_04_danny_03"); });
            // he goes without her. She says it once more, to his back
            c.Beside(async b => { while (!HasIt("little_echo")) { await b.Until(() => InShop(b) && b.Get(Squeezed, false)); await b.Until(() => !InShop(b)); if (HasIt("little_echo") || !b.First("left_her")) return; G.Run?.Mind.Note(Habit.CARE, false, "c2.04.doll"); await b.Wait(.9f); await Quiet(b, 4f); Echo(b, "c2_04_doll_02"); } });
        }
        static bool squeezing;
        static async Awaitable SqueezeHer(StoryContext c)
        {
            squeezing = true; c.OnLeave(() => squeezing = false);
            try
            {
                var at = EchoAt(); if (c.S.Speaking) c.Hush(); c.Sfx("toy_squeak", at, .5f, .8f); await c.Wait(.25f); await c.Wait(Echo(c, c.NG ? "c2_04_ngp_doll" : "c2_04_doll_01")); await c.Wait(1f); await c.Say("c2_04_danny_04"); await c.Wait(.7f);
                // the third message: somebody else has spoken to her, a long time ago
                c.Sfx("toy_squeak", at, .4f, .7f); await c.Wait(.3f); c.Sfx("vhs_glitch", at, .35f, .7f); c.Sfx("radio_chatter", at, .5f, .62f); c.Caption("c2_04_cap_third", at, 2.2f); await c.Wait(2.3f); await c.Say("c2_04_danny_05"); c.Set(Squeezed, true); c.S.Progress();
            }
            finally { squeezing = false; }
        }

        // ---- c2.04
        static void DollSetup(StoryContext c)
        {
            Night(c, "exit_corridor_start", MusicState.Unease); DeadCameraLies(c); G.Enemies?.CalmAll(); var wall = By("toys_back", -.3f, 3.1f); Figure("toys_wall", wall, StoryContext.At("toys_back").Yaw + 180f, "stand"); // it stands with its face to the wall and never moves
        }
        static async Awaitable SomebodyInThere(StoryContext c)
        {
            c.Objective("c2_04_ui_01", "toys_door", "c2_04_ui_01_hint"); c.SideRoom("toys_stock"); Filmed(c, "N01", "c2_04_n01_", EchoAt, 20f, 9f);
            // Two steps overhead. Above this gallery is only the roof.
            c.Beside(async b => { if (Below(b, "exit_corridor_start")) return; await b.Until(() => b.Room == "concourse_f" || Below(b, "exit_corridor_start"), 60f); if (b.Room != "concourse_f" || !b.First("steps_overhead")) return; await b.Wait(1.8f); var over = b.Me + Vector3.up * 4.6f; b.Sfx("steps_above", over, .8f); b.Caption("cap_peeky_step", over); await b.Wait(4f); });
            c.Beside(AtTheGrille); bool quietly = c.Early;
            bool KnowsMap() => HasIt("walt_map") || c.Get(MapRead, false); /* he has read it and may hang it back */ bool Missing() => !KnowsMap() || !c.Get(Squeezed, false); var grille = G.World?.Door("d_toys"); bool Closed() => grille != null && !grille.Passable && !InShop(c) && c.Room != "toys_stock";

            await Steps(c, () => !c.Get(Squeezed, false) && Closed() && !HasIt("winding_handle") ? Take("winding_handle") : !KnowsMap() ? Take("walt_map") : default);
            while (!c.Get(Squeezed, false))
            {
                if (Closed()) await c.Race(async b => await b.Wind("d_toys"), async b => await b.Until(() => !Closed() || b.Get(Squeezed, false)));
                using var g = c.Goal("interact", "squeeze_doll", EchoAt(), 1.6f); await c.Until(() => c.Get(Squeezed, false) || Closed());
            }
            await c.Until(() => !Missing()); c.Done(); await c.Until(() => !squeezing, 14f); if (quietly) { await Quiet(c); return; }

            // The only thing left to do in here is to go, with her or without. Nobody says so.
            using (c.Goal("goto", "toys_door", StoryContext.Pos("toys_door"), 1.8f)) await c.Until(() => !InShop(c) && c.Room != "toys_stock"); await c.Wait(1.4f); await Quiet(c, 8f);
        }
        static void DollEnd(StoryContext c)
        {
            // Walt's big engine downstairs: one more word, squeezed in above the front door
            if (c.Get("list_engine", false)) return; c.Set("list_engine", true); c.Sfx("phone_type", null, .4f); ShowList(c); if (c.Diff != Difficulty.Lost) G.UI?.Toast(StoryContext.T("c2_04_ui_02"), 2f);
        }
        static async Awaitable AtTheGrille(StoryContext c)
        {
            if (c.Get(Squeezed, false)) return; var grille = G.World?.Door("d_toys");
            c.Beside(async b => { await b.Until(() => grille != null && grille.Openness > .1f && b.Near("toys_door", 3.6f)); if (!b.First("a_crank")) return; await Quiet(b); await b.Say("c2_04_danny_02"); });
            await c.Until(() => c.Near("toys_door", 7f) || InShop(c)); if (!c.Get(Squeezed, false) && c.First("echo_grille")) { await Quiet(c, 5f); float len = Echo(c, "c2_04_doll_01"); await c.Wait(len + .5f); if (!InShop(c)) await c.Say("c2_04_danny_07"); }
            for (int i = 0; i < 3 && !c.Get(Squeezed, false); i++) { await c.Idle(22f); if (!c.Get(Squeezed, false) && c.Near("toys_door", 12f) && !c.S.Speaking) Echo(c, "c2_04_doll_01"); await c.Wait(20f); }
        }

        static async Awaitable Speak(StoryContext c, string id, ICharacter p, float cut = 0f) { p?.Talk(true); try { await c.Say(id, cut); } finally { p?.Talk(false); } }
        static ICharacter Tapes(StoryContext c, string kind, string id, Vector3 at, float yaw, string who = null, string pose = "stand") { var p = c.Person(kind, id, at, yaw); p?.SetPose(pose); if (who != null && p?.Transform) { c.S.Place(who, p.Transform); c.OnLeave(() => c.S.Place(who, null)); } return p; }
        static void TapeCard(string label, string osd, string task) => G.UI?.Toast(StoryContext.T(label) + "\n" + StoryContext.T(osd) + "\n\n" + StoryContext.T(task), 5f);

        // ---- c2.90 : line eight. A girl went home for dinner, and nothing else happened to her
        internal static async Awaitable SignUps(StoryContext c)
        {
            G.Enemies?.CalmAll(); var shutter = G.World?.Shutter(NightWork.FrontDoor); var dial = shutter?.Dial; float turns = dial?.Turns ?? 0f;
            try { shutter?.Set(ShutterDial.Full, false); await c.Tape("T3", "atrium_center", LineEight, "mall_day", true); }
            finally { shutter?.Set(turns, true); foreach (var id in new[] { "t3_nell", "t3_ricky", "signup_lady", "signup_1", "signup_2", "signup_3", "signup_4", "signup_5", "signup_6" }) G.Enemies?.Despawn(id); foreach (var id in new[] { "signup_table", "signup_paper", "signup_rope_1", "signup_rope_2" }) G.World?.Despawn(id); }
        }
        static async Awaitable LineEight(StoryContext c)
        {
            const string gate = "main_doors"; float toDoors = StoryContext.At(gate).Yaw, toHall = toDoors + 180f; Vector3 table = By(gate, -12.2f, 1.9f), sheet = table + Vector3.up * .78f, line = By(gate, -10.6f, 1.2f), outside = By(gate, -.4f, 0f);
            c.Spawn("party_table", table, toHall, "signup_table"); c.Spawn("note_contestants", sheet, toHall + 6f, "signup_paper"); c.Spawn("stanchion_rope", By(gate, -9.6f, 2.1f), toDoors + 90f, "signup_rope_1"); c.Spawn("stanchion_rope", By(gate, -7.6f, 2.1f), toDoors + 90f, "signup_rope_2");
            var ricky = Tapes(c, "ricky", "t3_ricky", By(gate, -11.9f, 3.4f), toHall, "ricky", "present"); var lady = Tapes(c, "woman", "signup_lady", By(gate, -11.5f, 1.9f), toHall, null, "stand"); var nell = Tapes(c, "nell", "t3_nell", By(gate, -9.7f, 1.2f), toDoors, "nell", "hand_on_hip");
            for (int i = 1; i <= 6; i++) Tapes(c, i % 2 == 0 ? "man" : "young_woman", "signup_" + i, By(gate, -9.7f + i * 1.05f, 1.2f + (i % 3 - 1) * .12f), toDoors, null, i % 3 == 0 ? "arms_crossed" : "stand");
            TapeCard("t3_label", "t3_osd_01", "t3_obj"); G.Player?.LookAt(By(gate, -11.3f, 2.5f, 1.5f), 1.2f); /* faces first, then the list */ c.LoopAt("crowd_walla_loop", StoryContext.Up(gate, 2f), .5f, 45f); await c.Wait(1.6f); c.Beside(async b => { await Speak(b, "t3_ricky_01", ricky); if (!b.Near(outside, 4f)) G.Player?.LookAt(sheet, 1.2f); });
            bool signed = false, waits = false, left = false; float t0 = c.Now; bool AtDoors() => c.Near(outside, 2.6f);
            c.Spot("signup_sign", sheet, "t3_prompt_sign", _ => signed = true, 0f, 2.2f);
            using (c.Goal("interact", "signup_sign", sheet, 1.6f)) await c.Until(() => signed || AtDoors() || c.Now - t0 > 60f);
            if (signed)
            {
                using (c.Freeze("sign", true)) { G.Player?.LookAt(sheet, .5f); await c.Until(() => !c.S.Speaking, 6f); await Speak(c, "t3_crowd_01", lady); c.Sfx("pen_write", sheet); G.UI?.Toast("8.  " + StoryContext.T("t3_written") + "\u2014", 4f); await c.Wait(1.1f); c.Sfx("knock_soft", table + Vector3.up * .7f, .7f); G.Player?.Shake(.25f, .2f); await c.Wait(.5f); }
                await Speak(c, "t3_ricky_02", ricky); // and with that nothing more is asked of her
            }
            c.Spot("signup_wait", line + Vector3.up, "t3_prompt_wait", _ => waits = true, 0f, 2.4f, true, () => signed);
            c.Beside(async b => { await b.Until(() => signed && (waits || b.Near(line, 2f)), 40f); if (nell?.Transform) { nell.LookAt(G.Player?.Transform); await b.Wait(.8f); await b.Until(() => !b.S.Speaking, 6f); await Speak(b, "t3_nell_01", nell); await b.Wait(2f); nell.LookAt(null); } });
            c.Beside(async b => { await b.Until(() => signed, 60f); await b.Wait(11f); b.Sfx("horn_short", outside + Vector3.up, .6f); await b.Wait(.9f); await b.Until(() => !b.S.Speaking, 8f); b.S.StartLine("t3_crowd_02", b.S.Point("signup_car", By(gate, 3f, 0f, 1.4f), Quaternion.identity)); });
            // The line moves up by one, and by one. Two minutes, and the tape is over whether he goes or stays.
            c.Beside(async b => { while (true) { await b.Wait(16f); for (int i = 1; i <= 6; i++) if (G.Enemies?.Character("signup_" + i) is { Transform: { } t } p) p.MoveTo(t.position + StoryContext.At(gate).Forward * .5f, .7f); } });
            using (c.Goal("goto", gate, outside, 2f)) left = await c.Until(AtDoors, Mathf.Max(20f, 118f - (c.Now - t0)));
            if (left && signed) { await c.Until(() => !c.S.Speaking, 4f); ricky?.LookAt(G.Player?.Transform); await Speak(c, "t3_ricky_03", ricky); await c.Wait(1f); }
            if (!left) return;
            // It goes on without her: seven people and a gap.
            c.Shot(By(gate, -13.6f, -2.2f, 1.7f), By(gate, -8f, 1.2f, 1.1f), 0f, 48f); await c.Wait(5.5f);
        }
    }
}
