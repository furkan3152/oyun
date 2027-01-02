using System;
using UnityEngine;
namespace OneWatching
{
    // c3.09 and c3.11. He is good at this, and that is the worst part. Then forty seconds of lift music with a man who has nothing funny to say.
    public sealed partial class Ch3
    {
        static readonly string[] plinthIds = { "plinth_1", "plinth_2", "plinth_3", "plinth_4", "plinth_5", "plinth_6" }, inStudio = { "second_row", "stock_62", "plinth_1", "plinth_2", "plinth_3", "plinth_4", "plinth_5", "plinth_6" };
        static bool Upstairs(StoryContext c) => c.Me.y > StoryContext.Pos("studio_center").y + 3f;
        /// <summary>Six of the seven are taken now, in the attitudes of the six who lost. While the lamps were off somebody has put them back.</summary>
        static void OnTheirPlinths() { if (G.Layout == null || !G.Layout.Has("studio_plinth_6")) return; for (int i = 0; i < plinthIds.Length; i++) { string a = "studio_plinth_" + (i + 1); var at = OnTop(a); if (G.Enemies?.Mannequin(plinthIds[i]) == null && !InView(at + Vector3.up * 1.2f)) Figure(plinthIds[i], at, StoryContext.At(a).Yaw, rowPoses[i]); } }
        /// <summary>1996 has people in it and no figures.</summary>
        static void FiguresShow(bool on) { foreach (var id in inStudio) if (G.Enemies?.Mannequin(id) is { } m && m.Transform) m.Transform.gameObject.SetActive(on); }

        // ---- c3.09
        static void WindowSetup(StoryContext c)
        {
            Below(c, "studio_control", MusicState.None, LightPreset.Generator); if (c.Loading) { HallFigures(); Gather(c); } Loosened(c); Hum(c); No3(c); Crack(c); OnTheirPlinths();
        }
        static void WindowEnd(StoryContext c) { G.Enemies?.Peeky?.Vanish(); c.Mute(0f, 2f); c.Done(); }

        static async Awaitable NellsWindow(StoryContext c)
        {
            bool Here() => Among(c.Room, "studio_1996"); using (c.Goal("goto", "studio_center", StoryContext.Pos("studio_center"), 2f)) await c.Until(() => Here() || Upstairs(c), 75f); var he = G.Enemies?.Peeky; if (he == null || !Here()) return;
            if (!c.Speedrun) await c.Wait(2.2f); c.Mute(.35f, 2f); c.Music(MusicState.None, 1f);
            // Steps in the ring. Soft, and in no hurry at all.
            Vector3 far = By("studio_door", -8f, 2.6f), door = By("studio_door", .1f, 1.7f), seven = StoryContext.Pos("studio_plinth_7"); if (c.Speedrun) c.Objective("c3_09_obj", "studio_plinth_7"); for (int i = c.Speedrun ? 5 : 0; i < 7; i++) { c.Sfx("peeky_step_soft", Vector3.Lerp(far, door, i / 6f), .4f + i * .07f); await c.Wait(.82f); if (i == 3) c.Objective("c3_09_obj", "studio_plinth_7"); }
            if (InView(door + Vector3.up * 1.5f)) await c.Until(() => !InView(door + Vector3.up * 1.5f), 5f); he.Appear(door, 0f); he.EyesOn = true; he.Smile = .3f; bool posed = false; bool Posing() => G.Player != null && G.Player.IsPosing;
            c.Beside(async b => { await b.Until(Posing); posed = true; await b.Wait(.6f); if (b.First("c3_09_danny_01") && he.State != PeekyState.Inspect) await b.Say("c3_09_danny_01"); });

            // One to six. He touches none of them, he only looks whether they are straight.
            using (c.Goal("pose", "studio_plinth_7", seven, 1f))
            {
                for (int i = c.Speedrun ? plinthIds.Length : 0; i < plinthIds.Length; i++) { var stop = By("studio_plinth_" + (i + 1), i < 4 ? 1.55f : -1.55f, 0f); he.LookAt(null); he.LeadTo(stop); await c.Until(() => Flat(he.Transform.position, stop) < .4f || he.State != PeekyState.Display, 11f); if (G.Enemies?.Mannequin(plinthIds[i]) is { } f) he.LookAt(f.Transform); await c.Wait(i == 5 ? 1.1f : .35f); }
                var front = By("studio_plinth_7", -1.6f, 0f); he.LookAt(null); he.LeadTo(front); await c.Until(() => Flat(he.Transform.position, front) < .4f, 9f); he.LookAt(G.Player?.Transform); bool held = await AtTheEmptyOne(c, he, Posing); if (!held) { G.Run?.Mind.Note(Habit.OBEY, false, "c3.09.pose"); return; }
            }
            // Long after the steps have gone his body still does as it was told.
            G.Run?.Mind.Note(Habit.OBEY, true, "c3.09.pose"); if (c.Speedrun) { if (he.State != PeekyState.Display) he.State = PeekyState.Display; he.LookAt(null); he.SetPose("clap_once", .1f); c.Sfx("peeky_clap", he.Transform.position + Vector3.up * 1.5f); G.Player?.LeavePose(); he.LeadTo(door); await c.Until(() => Flat(he.Transform.position, door) < .5f || !Among(c.Room, "studio_1996"), 12f); return; }
            await Leaves(c, he, door); if (!posed || !Posing()) { G.Player?.LeavePose(); return; } await c.Wait(3.5f); await c.Say("c3_09_danny_02"); await c.Wait(.4f); G.Player?.LeavePose(); await c.Wait(2f);
        }

        /// <summary>The seventh is empty, or somebody stands on it. True: he was looked at for twenty seconds and has not moved.</summary>
        static async Awaitable<bool> AtTheEmptyOne(StoryContext c, IPeeky he, Func<bool> posing)
        {
            var rest = new Rest(); float open = 0f, waits = 0f, chased = 0f, limit = c.ByDiff(12f, 9f, 7f); bool invited = false, came = false, turned = false, gaveUp = false; void Did(string what) { if (what == "gave_up") gaveUp = true; } Ev.PeekyDid += Did; c.OnLeave(() => Ev.PeekyDid -= Did);
            while (true)
            {
                await c.Frame(); if (Upstairs(c) || gaveUp) return false; if (posing()) { if (await Looks(c, he)) return true; continue; }
                bool idle = rest.Tick(c, 8f), seen = G.Player != null && G.Player.VisibleFrom(he.Transform.position + Vector3.up * 1.9f) && Among(c.Room, "studio_1996");
                if (he.State is PeekyState.Chase or PeekyState.Search or PeekyState.Approach) { chased += c.Dt; if (chased > 75f) return false; continue; }
                if (!seen || idle)
                {
                    // He has all night. He even turns his back, as one does for somebody who is getting dressed.
                    waits += c.Dt; if (waits > 25f && !turned) { turned = true; he.LookAt(null); he.SetPose("stand", .5f); he.LeadTo(By("studio_window", 1.1f, .2f)); } if (waits > 70f) { await Leaves(c, he, By("studio_door", .1f, 1.7f)); return false; } continue;
                }
                open += c.Dt; if (!invited) { invited = true; he.LookAt(G.Player.Transform); he.SetPose("offer_hand", .7f); c.Sfx("lens_focus", he.Transform.position + Vector3.up * 2f, .7f); }
                else if (!came && open > limit * .5f) { came = true; he.SetPose("stand", .4f); var to = c.Me - Flatten(c.Me - he.Transform.position) * 2.1f; he.LeadTo(to); c.Sfx("peeky_breath", he.Transform.position + Vector3.up * 1.8f, .7f); }
                else if (open > limit) { he.LookAt(null); he.State = PeekyState.Chase; }
            }
        }

        /// <summary>He leans in. A slip is put right by a white hand, twice. The third time it does not let go: that is his own rule, not this scene's.</summary>
        static async Awaitable<bool> Looks(StoryContext c, IPeeky he)
        {
            // Wherever the player has stepped up: he comes round to the front of it, and he comes before he inspects.
            var p = G.Player; var front = c.Me + Flatten(p.Transform.forward) * 1.35f; front.y = StoryContext.Pos("studio_center").y; if (he.State != PeekyState.Display) he.State = PeekyState.Display; he.SetPose("stand", .4f); he.LeadTo(front); he.LookAt(p.Transform);
            await c.Until(() => Flat(he.Transform.position, front) < .35f || !p.IsPosing, 12f); if (!p.IsPosing) return false; int slips = 0; bool done = false, chin = false;
            void Did(string what) { if (what == "inspect_done") done = true; else if (what == "tell") { slips++; he.Touch(slips == 1 ? "shoulder" : "chin", 1.8f); } } Ev.PeekyDid += Did; c.OnLeave(() => Ev.PeekyDid -= Did); /* whoever has been taken down from here again and again is looked at more briefly, and at last let stand however he stands */ int again = G.Game?.DeathsHere ?? 0; he.InspectSeconds = again >= 6 ? 8f : again >= 3 ? 13f : 20f; if (again >= 6) { he.Lethal = false; c.OnLeave(() => he.Lethal = true); } he.State = PeekyState.Inspect; float t = 0f; int roar = -1; G.Audio?.Mute("peeky", 0f);
            while (!done && he.State == PeekyState.Inspect)
            {
                await c.Frame(); t += c.Dt; if (!chin && t > 6f) { chin = true; if (G.Enemies != null && G.Enemies.TryJumpscare()) c.Sfx("sting_wrong", null, .35f); he.Touch(c.NG ? "hair" : "chin", 2.6f); c.Sfx("peeky_stitch", he.Transform.position + Vector3.up * 1.4f, .5f); }
                // Applause from nowhere, and behind him the empty chairs.
                if (roar < 0 && t > 12f) roar = c.LoopAt("applause_far", House, .16f, 30f);
            }
            if (roar >= 0) G.Audio?.StopLoop(roar, .2f); if (!done) return false; if (!c.Speedrun && p.IsPosing) p.EnterPose(NearestPlinth(c), true); return true;
        }
        static string NearestPlinth(StoryContext c) { string best = "studio_plinth_7"; float d = Flat(StoryContext.Pos(best), c.Me); foreach (var id in new[] { "studio_plinth_8", "studio_pedestal", "studio_plinth_1", "studio_plinth_2", "studio_plinth_3", "studio_plinth_4", "studio_plinth_5", "studio_plinth_6" }) { if (G.Layout == null || !G.Layout.Has(id)) continue; float q = Flat(StoryContext.Pos(id), c.Me); if (q < d) { d = q; best = id; } } return best; }
        /// <summary>One clap, and he goes out by the door he came in.</summary>
        static async Awaitable Leaves(StoryContext c, IPeeky he, Vector3 door)
        {
            if (he.State != PeekyState.Display) he.State = PeekyState.Display; he.LookAt(null); await c.Wait(.6f); he.SetPose("clap_once", .1f); await c.Wait(.35f); c.Sfx("peeky_clap", he.Transform.position + Vector3.up * 1.5f); await c.Wait(1.6f); he.SetPose("stand", .5f); he.LeadTo(door); await c.Until(() => Flat(he.Transform.position, door) < .5f, 16f); await c.Until(() => !InView(he.Transform.position + Vector3.up * 1.5f), 6f); he.Vanish();
            Vector3 far = By("studio_door", 7f, 2.6f); for (int i = 0; i < 5; i++) { c.Sfx("peeky_step_soft", Vector3.Lerp(door, far, i / 4f), .4f - i * .07f); await c.Wait(.85f); }
        }

        // ---- c3.11
        static void LiftSetup(StoryContext c)
        {
            Below(c, "studio_door", MusicState.None, LightPreset.Generator); if (c.Loading) { HallFigures(); Gather(c); } Loosened(c); Hum(c); No3(c); Crack(c); OnTheirPlinths(); if (Seen(c, "T6")) DryDaffodil(c); OpeningWaits(c); Candle(c); Angel(c); Ch2.Papers(c); if (!InView(StoryContext.Up("lift_b_door", 1.2f))) G.World?.StandLift("B");
        }
        const string Call = "d_lift_b" + "_call"; static IInteractable Button(string id) { foreach (var i in Interactables.All) if (i.Id == id) return i; return null; }
        static async Awaitable GoingUp(StoryContext c)
        {
            c.Objective("c3_11_obj", "lift_b_door", "c3_11_ui_01_hint"); G.World?.LiftTrip(c.Speedrun ? 2f : 40f); Rect shaft = default; if (G.Layout != null && G.Layout.Lifts.TryGetValue("lift", out var def)) shaft = def.Shaft; Vector3 floor = StoryContext.Pos("lift_b_door"), cabin = shaft.width > 0f ? new Vector3(shaft.center.x, floor.y, shaft.center.y) : floor + StoryContext.At("lift_b_door").Forward * 2.4f;
            bool Up() => c.Me.y > floor.y + 3f; bool In() => !Up() && (shaft.width > 0f ? shaft.Contains(new Vector2(c.Me.x, c.Me.z)) : Flat(c.Me, cabin) < 1.1f); float Doors() => G.World?.Door("d_lift_b")?.Openness ?? 0f; bool Rides() => In() && Doors() < .04f;
            c.Beside(async b =>
            {
                // The way for a tester, step by step: call it, step in, press.
                while (!Up()) { if (In()) using (b.Goal("interact", "lift_B_to_G", Button("lift_B_to_G")?.Focus ?? cabin + Vector3.up, 1.4f)) await b.Until(() => !In() || Up(), 6f); else if (Doors() > .6f) using (b.Goal("goto", null, cabin, .7f)) await b.Until(() => In() || Doors() < .4f, 6f); else using (b.Goal("interact", Call, Button(Call)?.Focus ?? floor + Vector3.up, 1.4f)) await b.Until(() => Doors() > .6f || Up(), 6f); }
            });
            c.Beside(async b => { await b.Until(In); await b.Wait(.8f); G.UI?.Toast(StoryContext.T("c3_11_ui_plate"), 3.5f); });
            // The one without a letter is the most worn of all.
            c.Beside(async b => { await b.Until(In); var blank = Button("lift_B_to_C"); if (blank == null) return; await Noticed(b, () => blank.Focus, 1.9f, .6f, 9f); await Quiet(b); if (!Rides() && b.First("c3_11_danny_02")) await b.Say("c3_11_danny_02"); });
            c.Beside(async b => { while (!Up()) { var rest = new Rest(); await b.Until(In); await b.Until(() => !In() || Rides() || rest.Tick(b, 15f)); if (In() && !Rides()) { b.Anim("desk_reach"); Button("lift_B_to_G")?.OnInteract(); await b.Wait(4f); } else await b.Until(() => !Rides()); } });
            c.Beside(async b =>
            {
                await b.Until(In); var roof = b.S.Point("cabin", cabin + Vector3.up * 2.2f, Quaternion.identity); int tune = -1; bool off = false; b.Vote("tw_q_lift", new[] { "tw_o_yes", "tw_o_no", "tw_o_louder" }, (v, w) => { if (w == 1) { off = true; G.Audio?.StopLoop(tune, .8f); } else if (w == 2) { int more = G.Audio?.Jingle("chime", roof, -1, 2f) ?? -1; v.OnLeave(() => G.Audio?.StopLoop(more, .8f)); } });
                await b.Until(Rides); await b.Wait(1.2f); if (!off) tune = G.Audio?.Jingle("box", roof, -1, 5f) ?? -1; b.OnLeave(() => G.Audio?.StopLoop(tune, .8f)); await b.Wait(b.Speedrun ? 1f : 6.5f); if (!Rides()) return;
                // The number changes once. The cabin does not get any fuller.
                b.Sfx("lift_ding", cabin + Vector3.up * 2f, .25f, .8f); G.UI?.Toast(StoryContext.T(b.NG ? "c3_11_ngp_load" : "c3_11_ui_load"), 5f); await b.Wait(b.Speedrun ? .5f : 8f); b.Question("c3_11_chat_01");
            });
            await c.Until(Up); await c.Until(() => c.Near("lift_g_door", 4.5f) && (G.World?.Door("d_lift_g")?.Openness ?? 1f) > .6f || !shaft.Contains(new Vector2(c.Me.x, c.Me.z)), 60f); c.Done(); await c.Until(() => !c.Answering, 20f);
        }
        /// <summary>What stood below stands there for nobody. No. 3 stays, and so does whatever he has left on a sill, in a rack, on a lever.</summary>
        static void LiftEnd(StoryContext c)
        {
            ClearStock(); ClearHall(); foreach (var id in inStudio) if (G.Enemies?.Mannequin(id) != null) G.Enemies.Despawn(id); foreach (var id in new[] { "bulb_one", "dock_one", "archive_one", "hall_door" }) if (G.Enemies?.Mannequin(id) != null) G.Enemies.Despawn(id); G.Enemies?.Peeky?.Vanish(); G.World?.LiftTrip(-1f);
        }
    }
}
