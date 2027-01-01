using System;
using UnityEngine;
namespace OneWatching
{
    // The first light he makes himself, with his back to a shop full of coats. And the last lamp of the street, and who stands under it.
    public sealed partial class Ch2
    {
        // ---- c2.05 : three wires
        const string Copy = "bell_copy";
        static Vector3 AtTheRack => By(NightPanels.A, -8.2f, -5f); static Vector3 TheRack => By(NightPanels.A, -8.9f, -4.4f, 1.35f);
        static void WiresSetup(StoryContext c)
        {
            Night(c, "bellamys_door"); G.Enemies?.CalmAll(); if (c.Early || c.NG && c.Loading && Fixed(NightPanels.A)) return;
            // Ten metres off, between him and the street, one hand on a hanger. A figure among coats; there are a good many of them in here.
            Figure(Copy, AtTheRack, YawTo(AtTheRack, TheRack), "reach"); var feet = StoryContext.At("fitting_2"); Figure("bell_fitting", feet.Pos, feet.Yaw, "stand");
        }
        static async Awaitable ThreeWires(StoryContext c)
        {
            bool Inside() => Among(c.Room, "bellamys fitting"); if (c.Early && !Inside()) { c.Keep(Learned, true); return; } // he did it long ago, on his way somewhere else
            c.Objective("c2_05_ui_01", NightPanels.A, "c2_05_ui_01_hint"); c.SideRoom("fitting"); c.SideRoom("svc_g_n"); c.SideRoom("home_stairs"); IMannequin it = null;
            if (!c.Early)
            {
                c.Beside(async b => { await b.Until(Inside); await b.Wait(.5f); await b.Until(() => !b.S.Watched, 8f); /* not into the one moment in which the shop is not empty */ await Quiet(b); if (b.First("open_grille")) await b.Say("c2_05_danny_07"); await b.Wait(1.6f); b.Sfx("cloth_move", TheRack, .5f); b.Caption("c2_05_cap_01", TheRack); });
                c.Beside(async b => { await b.Until(() => G.Enemies?.Mannequin(Copy) is { } m && b.Near(m.Transform.position, 5f) && b.Looking(Face(m, 1.4f), 26f)); if (!b.First("dont_get_up")) return; await b.Wait(.5f); await Quiet(b); await b.Say("c2_05_danny_01"); });
                using (c.BesideUntil(b => WhileHeWorks(b, m => it = m))) await c.Panel(NightPanels.A);
            }
            c.Done(); c.Mute(0f, .4f); it ??= Beside(c); if (it != null) await YouWereOverThere(c, it);
            // Three ways out: under the grille into the light he has just made, or through the stock doors, or down the shop's own stairs. All of them count.
            using (c.Goal("goto", "bellamys_door", StoryContext.Pos("bellamys_door"), 1.5f)) await c.Until(() => c.Room != "" && !Inside() && G.Player?.HidingIn == null); await Quiet(c, 6f);
            if (G.Enemies?.Mannequin(Copy) is { } left) left.State = MannequinState.Returned; // it does not come after him. It goes back to its coats when nobody looks
        }

        /// <summary>First wire: nothing. Second: one scrape, and nothing has changed. Third: no sound at all, not even the building.</summary>
        static async Awaitable WhileHeWorks(StoryContext c, Action<IMannequin> there)
        {
            int wires = 0; void Step(MinigameKind kind, int i, int of) { if (kind == MinigameKind.Wires) wires = i; } Ev.MinigameStep += Step;
            try
            {
                await c.Until(() => wires >= 1); if (c.NG) { await c.Wait(.6f); there(Beside(c)); await c.Until(() => wires >= 3); return; } // tonight it does not wait for the third
                await c.Say("c2_05_danny_02"); await c.Wait(1.1f); c.Sfx("mannequin_scrape", AtTheRack, .75f); c.Caption("cap_scrape", AtTheRack + Vector3.up); G.World?.Stir(AtTheRack, Copy); await c.Wait(1.3f); await Quiet(c, 5f); await c.Say("c2_05_danny_03");
                await c.Until(() => wires >= 2); await c.Say("c2_05_danny_04"); c.Mute(.9f, 1.4f);
            }
            finally { Ev.MinigameStep -= Step; }
        }

        /// <summary>One moment, five versions, and the answer is the same for the whole night. Nobody has seen it move, because it does not move while it is seen.</summary>
        static IMannequin Beside(StoryContext c)
        {
            var p = G.Player; if (G.Enemies == null || p == null || !p.Transform) return null; string how = c.Version("3"); var old = G.Enemies.Mannequin(Copy); if (old != null && InView(Face(old, 1.2f), .02f)) return old; // he is looking at it over his shoulder: then it stays where it is
            G.Enemies.Despawn(Copy); if (how == "hide+" && G.Enemies.FillHide("hide_rack_2") is { } inside) { inside.SetPose("peek_fingers"); return inside; }
            Vector3 me = c.Me, back = -new Vector3(p.LookDir.x, 0f, p.LookDir.z).normalized, side = Vector3.Cross(Vector3.up, back); Vector3 near = me + back * .75f + side * .95f; if (Physics.Raycast(me + Vector3.up, near - me, 1.5f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)) near = me + back * 1.05f - side * .8f;
            var at = how == "hide-" ? By("bellamys_door", .7f) : near; var it = Figure(Copy, at, YawTo(at, me), how switch { "look+" => "head_turn", "hide-" => "copy_run", "show+" => "copy_film", _ => "copy_crouch" }); if (it != null) it.Lethal = false; return it;
        }
        static async Awaitable YouWereOverThere(StoryContext c, IMannequin it)
        {
            float h = it.PoseName is "copy_crouch" or "peek_fingers" ? 1.05f : 1.55f; Vector3 At() => Face(it, h); Filmed(c, "N02", "c2_05_n02_", At, 24f, 12f); await c.LookAt(At(), .3f, 25f, 14f); if (!it.Transform) return;
            c.Mute(.8f, .1f); await c.Wait(.5f); await c.Say("c2_05_danny_05"); c.Keep(Learned, true); c.Mute(0f, 2f); c.Chat("c2_05_chat_01"); await c.Wait(.6f); await c.Say("c2_05_danny_06"); if (it.Id == Copy && it.Transform) { it.Lethal = false; it.State = MannequinState.Hunting; }
        }

        // ---- c2.06 : under the last lamp. I look, it stops: that is what he has just learned, and here it is wrong
        const string LastLight = "last_lamp";
        static bool OffTheStreet(StoryContext c) => c.Near("esc_bottom", 2.4f) || c.Room != "" && !Among(c.Room, "concourse_g bellamys fitting svc_g_n toy_kingdom toys_stock home_stairs entrance");
        static void LampSetup(StoryContext c) { Night(c, "bellamys_door", MusicState.Unease); if (G.Enemies?.Peeky is { } p && p.State != PeekyState.Dormant) p.Vanish(); if (c.Loading && c.Get("lamp_burst", false)) Lamp(LastLight, false); }
        static async Awaitable LastLamp(StoryContext c)
        {
            c.Objective("c2_06_obj", "esc_bottom", "c2_06_obj_hint"); c.SideRoom("svc_g_n"); var p = G.Enemies?.Peeky; using (c.Goal("goto", "esc_bottom", StoryContext.Pos("esc_bottom"), 1.8f)) await c.Race(async b => { if (p != null && !b.Get("lamp_burst", false)) await ManInASuit(b, p); await b.Until(() => false); }, async b => { bool came = false; float since = b.Now; /* and whoever stands at the escalator already, or runs to it, is left alone with the man in the suit for a moment; whoever was looking round upstairs when it began has not been on the street yet: it waits for him */ await b.Until(() => { came |= b.Near("esc_bottom", 2.4f) || !OffTheStreet(b); return came && (b.Speedrun || b.Now - since > 9f) && OffTheStreet(b) && !watching && !blinks; }); });
            c.Done(); await Quiet(c, 5f);
        }
        static void LampEnd(StoryContext c) { G.Audio?.MusicParam("detune", 0f); var p = G.Enemies?.Peeky; if (p != null && p.State != PeekyState.Dormant && (p.Transform == null || !InView(p.Transform.position + Vector3.up * 1.6f))) p.Vanish(); }

        static bool blinks;
        static async Awaitable ManInASuit(StoryContext c, IPeeky p)
        {
            blinks = false; string how = c.NG ? "ng" : c.Version("4"); var lamp = G.World?.Lamp(LastLight); Vector3 under = lamp != null ? new Vector3(lamp.Position.x, StoryContext.Pos("corridor_g_e").y, lamp.Position.z) : StoryContext.Pos("corridor_g_e");
            Vector3 spot = how switch { "ng" => By("esc_bottom", -1.1f, 2.1f), "look+" => StoryContext.Pos("corridor_g_e"), "look-" => By("toys_door", 2.7f, -6f), _ => under }; bool glass = how == "look-";
            if (how == "obey-") { c.Aside("c2_06_chat_01", 12f); await c.Wait(5f); } // her advice comes before there is anything one could look at
            if (InView(spot + Vector3.up * 1.6f) && lamp != null) { Blinks(c, lamp, .5f); await c.Wait(.12f); } p.Appear(spot, YawTo(spot, c.Me), PeekyState.Display); p.Lethal = false; p.SetPose(how == "ng" ? "wave" : "stand_statue");
            var tune = G.Audio?.Jingle("chime", p.Transform, -1, 5f, .45f) ?? -1; G.Audio?.MusicParam("detune", .45f); c.OnLeave(() => { G.Audio?.StopLoop(tune, .3f); G.Audio?.MusicParam("detune", 0f); });
            Vector3 Head() => p.Transform ? p.Transform.position + Vector3.up * 2f : spot; bool arm = false, back = false, done = false, stared = false;
            void Did(string what) { if (what == "arms_length") arm = true; else if (what == "step_back") back = true; else if (what.StartsWith("perform", StringComparison.Ordinal)) done = true; } Ev.PeekyDid += Did; c.OnLeave(() => Ev.PeekyDid -= Did);
            string warning = StoryContext.T("c2_06_chat_01"); void Read(string user, string text) { if (text == warning) c.Beside(async b => { await b.Wait(1.8f); await Quiet(b); if (b.First("numbers_guy")) await b.Say("c2_06_danny_05"); }); } Ev.ChatMessage += Read; c.OnLeave(() => Ev.ChatMessage -= Read);
            Filmed(c, "N03", "c2_06_n03_", Head, 20f, 26f);

            // relieved: somebody he knows
            c.Beside(async b => { await b.Until(() => b.Looking(Head(), 14f) && InView(Head())); await b.Wait(.7f); await Quiet(b); if (b.First("big_man")) await b.Say("c2_06_danny_01"); });
            c.Beside(async b => { await b.Until(() => back); await Quiet(b); await b.Wait(.5f); if (b.First("make_up_your_mind")) await b.Say("c2_06_danny_03"); });
            c.Beside(async b => { float since = 0f; bool was = false; while (!stared) { bool on = b.Looking(Head(), Gaze.PeekyHalfAngle); if (!on && was) since = b.Now; if (!on && since > 0f && b.Now - since > 2.4f && Flat(p.Transform.position, b.Me) < 30f && !glass) { since = 0f; b.Sfx("peeky_step_back", p.Transform.position, .7f); b.Caption("cap_peeky_back", p.Transform.position); if (!InView(Head(), 0f)) p.Teleport(p.Transform.position + (p.Transform.position - b.Me).normalized * .75f, p.Transform.eulerAngles.y); back = true; } was = on; await b.Frame(); } });

            // Whoever walks straight on and never looks: the tune is suddenly behind him, close, and one soft step. It is up to him to turn round.
            c.Beside(async b =>
            {
                await b.Wait(2.5f); await b.Until(() => stared || arm || done || b.Near("esc_bottom", 15f)); if (stared || arm || done || !p.Transform || p.State != PeekyState.Display || b.Near("esc_bottom", 3.5f)) return; Vector3 look = G.Player?.LookDir ?? Vector3.forward; look.y = 0f; if (look.sqrMagnitude < .01f) return; look.Normalize();
                Vector3? to = null; foreach (float far in new[] { 5.5f, 4.2f }) { var at = Ground(b.Me - look * far); if (Flat(at, b.Me) > 3.4f && Mathf.Abs(at.y - b.Me.y) < .4f && !InView(at + Vector3.up * 1.6f) && !Physics.Linecast(b.Me + Vector3.up * 1.2f, at + Vector3.up * 1.2f, 1 << 8, QueryTriggerInteraction.Ignore)) { to = at; break; } } if (to is not { } behind || InView(Head())) return;
                stared = true; glass = false; Blinks(b, lamp, .45f); await b.Wait(.16f); if (InView(behind + Vector3.up * 1.6f) || !p.Transform) return; p.SetPose(null); p.Teleport(behind, YawTo(behind, b.Me)); b.Sfx("peeky_step_soft", behind, .9f); b.Caption("cap_peeky_step", behind);
            });

            // Far away he does not walk. The lamp thinks about it for a moment, and he stands at half the distance.
            while (!done && p.Transform && Flat(p.Transform.position, c.Me) > 9f)
            {
                float dwell = Gaze.PeekyDwell(c.Diff) + .5f, m = 0f; await c.Until(() => done || (m = c.Looking(Head(), Gaze.PeekyHalfAngle) ? m + c.Dt : Mathf.Max(0f, m - c.Dt * 2f)) >= dwell || Flat(p.Transform.position, c.Me) <= 9f); if (done || m < dwell) break;
                var half = Vector3.Lerp(p.Transform.position, c.Me, .5f); half.y = c.Me.y; if (glass) { c.Sfx("lens_focus", Head(), .5f); await c.Until(() => !InView(Head(), -.05f)); glass = false; } else { Blinks(c, lamp, .45f); await c.Wait(.16f); }
                p.SetPose(null); p.Teleport(half, YawTo(half, c.Me)); c.Sfx("peeky_step_soft", half, .5f); stared = true; if (how != "obey-") c.Aside("c2_06_chat_01", 20f); await c.Wait(1.1f); await Quiet(c, 4f); if (c.First("got_closer")) await c.Say("c2_06_danny_02");
            }
            // Near, he comes for as long as he is looked at, and shuffles back when he is not. Nobody is touched.
            if (p.Transform && p.State == PeekyState.Display) { p.SetPose(null); p.State = PeekyState.Lurk; p.Lethal = false; }
            await c.Until(() => arm || done || !p.Transform || p.State == PeekyState.Dormant);
            if (arm)
            {
                c.Sfx("lens_focus", Head(), .9f); c.Caption("cap_lens", Head()); await c.Wait(.7f); if (lamp != null) { lamp.On = false; c.Set("lamp_burst", true); c.Sfx("lamp_burst", lamp.Position, .8f); } // he flinches, like anybody
                G.Player?.Shake(.3f, .2f); blinks = true; await c.Fade(1f, .05f); G.Audio?.StopLoop(tune, .02f); p.Vanish(); await c.Wait(.16f); await c.Fade(0f, .2f); blinks = false; c.Mute(.6f, .1f); await c.Wait(2.4f); c.Mute(0f, 2.5f);
                await c.Wait(3f); await Quiet(c); if (c.First("hold_his_breath")) await c.Say("c2_06_danny_06"); return;
            }
            // He has done his little dance for somebody who would not look. Then he has other things to do.
            await c.Until(() => p.State != PeekyState.Perform, 14f); await c.Until(() => !p.Transform || !InView(Head(), 0f), 40f); G.Audio?.StopLoop(tune, 1.5f); p.Vanish();
        }
        static void Blinks(StoryContext c, ILamp lamp, float seconds) { if (lamp == null || !lamp.On) return; c.Beside(async b => { lamp.On = false; b.Sfx("light_switch_far", lamp.Position, .5f); await b.Wait(seconds); if (!b.Get("lamp_burst", false)) { lamp.On = true; b.Sfx("light_switch_far", lamp.Position, .4f); } }); }
    }
}
