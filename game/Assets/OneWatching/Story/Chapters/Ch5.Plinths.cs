using System;
using System.Collections.Generic;
using UnityEngine;
namespace OneWatching
{
    // c5.05. There is a place with his name on it. While the hall claps the man in yellow looks at the hall; when it is quiet he looks at the row. And when all danger is over, whoever still stands up there stands there because it is easier.
    public sealed partial class Ch5
    {
        const string Eight = "studio_plinth_8", Woke = "woke_on_plinth"; static readonly string[] row = { "plinth_1", "plinth_2", "plinth_3", "plinth_4", "plinth_5", "plinth_6" }, rowPoses = { "stand", "hand_on_hip", "stand", "stand", "arms_crossed", "stand" };
        static Vector3 House => StoryContext.Up("studio_audience", 1.3f); static Vector3 BeforeSeven => By("studio_plinth_7", -.95f, 0f); static Vector3 TagAt => By(Eight, -.62f, 0f, .36f); static bool InStudio(StoryContext c) => Among(c.Room, "studio_1996");
        static Vector3 WayOut => G.World?.Door("d_studio_gen")?.Position ?? By("studio_center", 11f, -1f); static bool Leaves5(StoryContext c) { var d = c.Me - WayOut; return c.Near("lift_b_door", 4f) || c.Me.y > WayOut.y + 3f || Mathf.Abs(d.y) < 2f && (d.x > .5f || new Vector2(d.x, d.z).magnitude < 1.1f); }

        // ---- the room, for c5.05 and c5.06
        /// <summary>Six on their plinths, the seventh with a painted smile and one hand half raised, and somebody who stands so close in front of it that it looks like his.</summary>
        static void Contest(StoryContext c)
        {
            Hole(c); ChairsDown(); Stripped(c); PlaceIsEmpty(c); if (c.Loading) { c.Dial(ShutterDial.FirstLight, false, ShutterDial.FirstLight); HandleOnShaft(c); } if (!Is(Eight)) return; for (int i = 0; i < row.Length; i++) { string a = "studio_plinth_" + (i + 1); Figure(row[i], OnTop(a), StoryContext.At(a).Yaw, rowPoses[i], MannequinState.Prop, i + 1); } Figure("plinth_7", OnTop("studio_plinth_7"), StoryContext.At("studio_plinth_7").Yaw, "reach_low", MannequinState.Prop, 7);
            Thing(c, "name_tag_8", TagAt, YawTo(TagAt, By(Eight, -3f, 0f)), "tag_8"); if (c.NG && AssetCatalog.Has<GameObject>("pen")) Thing(c, "pen", By(Eight, -.5f, .34f, .34f), 70f, "tag_pen"); if (c.Get(Borrowed, "") == "door") CandleByTheDoor(c); if (c.Get(Ch3.Daffodil, "") is "held" or "laid") Ch3.DryDaffodil(c);
        }
        static void CandleByTheDoor(StoryContext c) { G.World?.Despawn("borrowed_candle"); var g = Thing(c, "candle_n", By("studio_door", 1.05f, -.35f, .02f), 0f, "candle_door"); if (Flame(g) is { } f) f.SetActive(true); }
        static void HeStandsBeforeHer(StoryContext c, IPeeky he) { he.Appear(BeforeSeven, StoryContext.At("studio_plinth_7").Yaw, PeekyState.Display); he.EyesOn = false; he.Smile = .3f; he.SetPose("pinned"); he.SetPose("stand_statue"); }

        static void PlinthsSetup(StoryContext c)
        {
            bool woke = c.Get(Woke, false); if (woke && Is(Eight)) Night(c, Eight, LightPreset.Flashback1996, MusicState.None, Comes(c) ? 0 : 1, OnTop(Eight), StoryContext.At(Eight).Yaw); else Night(c, "studio_door", LightPreset.Flashback1996, MusicState.None, Comes(c) ? 0 : 1);
            Contest(c); if (woke && c.Get(Borrowed, "") == "hand") { c.Set(Borrowed, "door"); CandleByTheDoor(c); } else if (c.Loading && c.Get(Borrowed, "") == "hand") Carries(c); if (G.Enemies?.Peeky is { } he) HeStandsBeforeHer(c, he); ComesTo(c); PlanLamps.Set("st_plinth_8", 0f); if (!NightPanelOn()) c.PanelsAre(NightPanels.StageLights); c.Signal = PhoneSignal.WifiCalling;
        }
        static bool NightPanelOn() => G.Run == null || G.Run.Panels.On(NightPanels.StageLights);
        static void PlinthsEnd(StoryContext c) { c.Done(); c.Mute(0f, 1f); if (G.Player is { IsPosing: true } p && c.Get("plinth_seconds", 0) < 30) p.LeavePose(); }

        /// <summary>The hall, and what it does to him.</summary>
        sealed class Show { public float K; /** 1 while they clap */ public bool Dark, Over; public float Danger, Open; public int Hand = -1; public bool Loud => !Dark && !Over && K > .5f; }

        static async Awaitable EightPlinths(StoryContext c)
        {
            var he = G.Enemies?.Peeky; var p = G.Player; if (he == null || p == null || !Is(Eight)) return; var show = new Show(); bool woke = c.Get(Woke, false), away = false; c.S.Place("peeky", he.Transform); c.S.Place("nell", c.S.Point("bag", p.EyePos, Quaternion.identity)); c.OnLeave(() => c.S.Place("nell", null));
            c.Objective("c5_05_ui_01", null, "c5_05_ui_01_hint"); c.Clip("N10", () => StoryContext.Up(Eight, 1.1f), 18f, 12f); Posts(c); c.Beside(b => Applause(b, show)); Tag8(c); c.Beside(b => Fuse8(b, he, show)); c.Beside(b => Spot8(b, show));
            if (c.Get(Borrowed, "") == "hand") ByItsLight(c); if (c.Get(Borrowed, "") == "hand") c.Beside(async b => { await b.Until(() => InStudio(b) && b.Near("studio_door", 3.2f)); await b.Wait(1.1f); if (!p.Carried || p.Carried.name != "borrowed_candle") return; b.Set(Borrowed, "door"); p.Drop(); CandleByTheDoor(b); b.Sfx("put_down", StoryContext.Pos("studio_door"), .4f); });
            if (woke) { p.EnterPose(Eight, true); await c.Wait(1.8f); await c.Say("c5_05_danny_04"); await c.Wait(.6f); }

            // Until he stands on it, is through the door, or has been looked over.
            Vector3 eight = StoryContext.Pos(Eight); using (c.Goal("pose", Eight, eight, 1f))
                while (true)
                {
                    await c.Frame(); if (Leaves5(c) || he.State == PeekyState.Display && !p.IsPosing && Flat(c.Me, WayOut) < 3.2f && Mathf.Abs(c.Me.y - WayOut.y) < 2f) { away = true; break; } /* across, between two waves: what happens behind him he can still turn round for */ if (p.IsPosing && InStudio(c)) { if (await LooksHimOver(c, he, show)) break; show.Danger = 0f; continue; }
                    if (he.State is PeekyState.Chase or PeekyState.Search or PeekyState.Approach or PeekyState.Caring or PeekyState.Inspect) continue; if (he.State != PeekyState.Display) { he.State = PeekyState.Display; Returns(he); } Watches(c, he, show);
                }
            show.Over = true; if (away) { c.Done(); return; }

            // The red light is out. He has turned round. A door stands open, and there is light behind it. Everything says: go.
            he.LookAt(null); he.EyesOn = false; c.Sfx("cam_rec_off", he.Transform.position + Vector3.up * 2f, .9f); he.Lethal = false; if (he.State != PeekyState.Display) he.State = PeekyState.Display; Returns(he); await c.Wait(1.1f); if (G.World?.Door("d_studio_gen") is { } way) way.Open(1.6f); c.Sfx("far_creak", WayOut + Vector3.up, .5f); if (c.Get("missedher", false) && c.First("sorry_mom")) { await c.Say("c5_05_danny_02"); }
            if (!p.IsPosing) { await c.Wait(.6f); c.Done(); return; }
            string how = await c.Plinth(n => Cue(c, he, show, n), () => c.Sfx("foot_shuffle", c.Me, .25f)); if (how == "stays") { c.Done(); await c.ByHand(); await c.Wait(1.2f); return; }
            c.Done(); c.Sfx("foot_carpet", c.Me, .6f); await c.Wait(.5f);
            switch (how)
            {
                case "come": await c.Say("c5_05_danny_05"); break; // a grown man, aloud, and no shame in it
                case "doll": c.S.Place("nell", c.S.Point("bag", c.Me + Vector3.up * .9f - Flatten(p.LookDir) * .25f, Quaternion.identity)); await c.Say("c5_05_doll_01"); break;
                case "no": await c.Say("c5_05_danny_03"); break;
                case "gone": he.Teleport(By(Eight, -1.1f, .7f), YawTo(By(Eight, -1.1f, .7f), eight)); he.SetPose("stand", 0f); break; // whoever has left the room finds him beside it, with his head on one side
            }
            await c.Wait(.6f);
        }
        static void Returns(IPeeky he) { he.LookAt(null); he.SetPose("stand", .4f); he.LeadTo(BeforeSeven); }

        // ---- the hall claps, and stops
        static async Awaitable Applause(StoryContext c, Show s)
        {
            int roar = c.LoopAt("applause_loop", House, 0f, 40f), low = c.LoopAt("applause_loop", House + Vector3.up * 2f, .1f, 40f); float t = 0f, period = c.ByDiff(10f, 9f, 8f), quiet = c.ByDiff(3.2f, 3.8f, 4.4f);
            while (!s.Over || s.Hand == -1) { t += c.Dt; float at = t % period, k = s.Dark ? 0f : s.Over ? .8f : Mathf.Clamp01(at / .9f) * Mathf.Clamp01((period - quiet - at) / .7f); s.K = Mathf.MoveTowards(s.K, k, c.Dt * 1.6f); G.Audio?.LoopParam(roar, s.K * .75f, 1f); G.Audio?.LoopParam(low, s.Dark ? 0f : .1f, .8f); if (s.Hand >= 0) break; await c.Frame(); }
            // One pair of hands goes on. Then not even that.
            float v = s.K * .75f; for (float f = 0f; f < 2.2f; f += c.Dt) { G.Audio?.LoopParam(roar, v * (1f - f / 2.2f), 1f); await c.Frame(); } G.Audio?.StopLoop(roar, .1f); G.Audio?.StopLoop(low, .4f); Vector3 one = House + new Vector3(1.4f, 0f, .5f); if (s.Hand == 0) c.Caption("cap_hands_one_pair", one, 4f); while (s.Hand == 0) { c.Sfx("clap_one", one, .55f, c.Roll("scene", .94f, 1.05f)); await c.Wait(.62f, .8f); }
        }
        /// <summary>While they clap he belongs to them. When it is quiet he looks down the row, and whoever walks then is the one who walks.</summary>
        static void Watches(StoryContext c, IPeeky he, Show s)
        {
            var p = G.Player; if (s.Dark || !InStudio(c) || p.IsPosing) { s.Danger = Mathf.MoveTowards(s.Danger, 0f, c.Dt * .3f); return; } if (s.Loud) { s.Danger = Mathf.MoveTowards(s.Danger, 0f, c.Dt * .22f); if (looks) { looks = false; he.EyesOn = false; he.LookAt(null); he.SetPose("clap", .4f); } return; }
            if (s.K > .15f) return; Vector3 eye = he.Transform.position + Vector3.up * 1.9f; if (!looks) { looks = true; he.EyesOn = true; he.SetPose("stand", .35f); he.LookAt(p.Transform); c.Sfx("mannequin_turn", eye, .5f); c.Sfx("lens_focus", eye, .6f); stood = c.Me; } if (!p.VisibleFrom(eye)) { s.Danger = Mathf.MoveTowards(s.Danger, 0f, c.Dt * .25f); stood = c.Me; return; }
            float moved = c.Dt > 0f ? Flat(c.Me, stood) / c.Dt : 0f; stood = c.Me; float was = s.Danger; s.Danger += c.Dt * (moved > .3f ? 1f / c.ByDiff(2.2f, 1.7f, 1.3f) : 1f / 16f); s.Open += c.Dt;
            if (was < .45f && s.Danger >= .45f) { he.SetPose("offer_hand", .5f); c.Sfx("peeky_breath", eye, .7f); if (c.SheIsWithHim && c.First("doll_calls")) c.Beside(b => SheCalls(b, he, s)); } if (s.Danger < 1f) return;
            s.Danger = 0f; looks = false; he.LookAt(null); he.EyesOn = true; he.State = PeekyState.Chase; c.Sfx("applause_cut", House, .5f);
        }
        static bool looks; static Vector3 stood; [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetStatics() { looks = looksBack = false; stood = default; putAway.Clear(); }
        /// <summary>From the far side of the room, small and clear. He turns round at once; he would know it anywhere.</summary>
        static async Awaitable SheCalls(StoryContext c, IPeeky he, Show s) { var far = c.S.Point("bag", StoryContext.Up("studio_dressing", 1f), Quaternion.identity); c.S.Place("nell", far); c.Caption("cap_toy_whisper", far.position, 2f); await c.Say("c5_05_doll_01"); he.SetPose("stand", .3f); he.LookAt(far); for (float t = 0f; t < 5.5f; t += c.Dt) { s.Danger = 0f; await c.Frame(); } he.LookAt(null); looks = false; }

        // ---- the inspection
        /// <summary>He leans in, one last time. In the middle of it her name lights up in Danny's hand. True: it is over and he has not moved, or not when it mattered.</summary>
        static async Awaitable<bool> LooksHimOver(StoryContext c, IPeeky he, Show s)
        {
            var p = G.Player; looks = false; var front = c.Me + Flatten(p.Transform.forward) * 1.35f; front.y = StoryContext.Pos("studio_center").y; if (he.State != PeekyState.Display) he.State = PeekyState.Display; he.Lethal = true; he.EyesOn = true; he.LookAt(null); he.SetPose("stand", .4f); he.LeadTo(front); await c.Until(() => Flat(he.Transform.position, front) < .35f || !p.IsPosing, 12f); if (!p.IsPosing) return false; he.LookAt(p.Transform);
            bool done = false; int slips = 0; void Did(string what) { if (what == "inspect_done") done = true; else if (what == "tell") he.Touch(++slips == 1 ? "shoulder" : "chin", 1.8f); } Ev.PeekyDid += Did; c.OnLeave(() => Ev.PeekyDid -= Did); he.InspectSeconds = c.Speedrun ? 12f : 24f; he.State = PeekyState.Inspect; float t = 0f; string call = null; bool rang = false, looking = false; float since = 0f; bool Moved() => call is "answered" or "declined";
            async Awaitable Rings(StoryContext b)
            {
                b.Signal = PhoneSignal.WifiCalling; string r = G.UI == null ? "missed" : await G.UI.Page("call", new PageArgs { Thread = new[] { "mom" }, Seconds = 13f }, b.Token); call = r; if (r == "missed") { b.Set("missedher", true); await b.Wait(.6f); G.UI?.Toast(StoryContext.T("c5_05_ui_05"), 4f); return; } if (r != "answered") return;
                await b.Say("c5_05_mom_01"); b.EndCall();
            }
            while (!done && he.State == PeekyState.Inspect)
            {
                await c.Frame(); t += c.Dt; if (!rang && t > (c.Speedrun ? 3f : 7.5f)) { rang = true; since = 0f; c.Beside(Rings); }
                if (!rang || call == "nosignal") continue; since += c.Dt; // The light of the phone moves over the suit. He leans towards it, and for that long he looks at nothing else.
                if (!looking && since > 1.6f && call == null) { looking = true; he.LookAt(c.S.Point("phone", c.Me + Vector3.up * 1.15f + Flatten(p.Transform.forward) * .35f, Quaternion.identity)); c.Sfx("lens", he.Transform.position + Vector3.up * 1.8f, .8f); }
                if (Moved()) break;
                if (looking && call != null && since > 4f) { looking = false; he.LookAt(p.Transform); }
            }
            Ev.PeekyDid -= Did; if (!done && rang && call == null) for (int i = 0; i < 3 && call == null; i++) await c.Frame();
            if (!done && Moved() && looking) // his thumb has moved, and it is forgiven: the light was more interesting than the thumb. He listens to her too
            {
                he.State = PeekyState.Display; he.SetPose("lean", .4f); if (!p.IsPosing) p.EnterPose(Nearest8(c), true); c.Sfx("cloth_move", c.Me + Vector3.up * 1.2f, .4f); await c.Wait(.4f); await Quiet(c, 9f); await c.Wait(call == "answered" ? 6.5f : 2.5f); done = true;
            }
            else if (!done && Moved()) { he.LookAt(null); he.State = PeekyState.Chase; } he.LookAt(null); if (!done) return false; if (call == "answered") c.EndCall(); s.Danger = 0f; if (p.IsPosing) p.EnterPose(Nearest8(c), true); return true;
        }
        static string Nearest8(StoryContext c) { string best = Eight; float d = Flat(StoryContext.Pos(Eight), c.Me); for (int i = 1; i <= 7; i++) { string id = "studio_plinth_" + i; if (!Is(id)) continue; float q = Flat(StoryContext.Pos(id), c.Me); if (q < d) { d = q; best = id; } } if (Is("studio_pedestal") && Flat(StoryContext.Pos("studio_pedestal"), c.Me) < d) best = "studio_pedestal"; return best; }

        // ---- thirty seconds
        /// <summary>He is let stay. Nothing happens to him. That is what it is made of.</summary>
        static void Cue(StoryContext c, IPeeky he, Show s, int n)
        {
            var p = G.Player; switch (n)
            {
                case 0: c.SayOver("e3_danny_03"); break;
                case 1: if (Wrote(c) == RoofText.Stage) c.Beside(async b => { int ring = b.Loop("phone_ringtone_loop", p.Transform, .55f, 8f); await b.Wait(6.5f); G.Audio?.StopLoop(ring, .05f); }); else c.Chat("e3_chat_02", 8f); G.UI?.Toast(StoryContext.T("c5_05_ui_03"), 5f); break;
                case 2: s.Hand = 0; break;
                case 3: s.Hand = 1; G.World?.ShutRows(StoryContext.Pos(Eight), 2.4f); c.Beside(async b => { foreach (var id in new[] { "st_house", "st_front_l", "st_front_r", "st_one", "st_plinth_8" }) { PlanLamps.Set(id, 0f); b.Sfx("light_row_off", House, .7f); await b.Wait(.45f); } b.Sfx("mannequin_scrape", b.Me - Flatten(p.LookDir) * .7f + Vector3.up * .2f, .9f); b.Caption("cap_scrape_you", null, 3f); }); break;
            }
        }

        // ---- beside the way
        /// <summary>The tag. He has expected another name, or a misspelt one. The second night there is nothing on it, and a pen lies next to it.</summary>
        static void Tag8(StoryContext c)
        {
            Vector3 at = TagAt; if (c.NG) { c.Beside(async b => { await Noticed(b, () => at, 3f, .8f, 15f); b.Set(TagRead, true); }); return; } Prints.Put(c, _ => { c.Set(TagRead, true); c.Beside(async b => { await b.Wait(.9f); await Quiet(b); if (b.First("c5_05_danny_01")) await b.Say("c5_05_danny_01"); }); }, ("c5_05_ui_02", at, 3f));
        }
        /// <summary>The lamp over number eight comes up slowly when he is near, and the follow spot goes with him.</summary>
        static async Awaitable Spot8(StoryContext c, Show s) { float k = 0f; await c.Until(() => InStudio(c)); while (!s.Over && !s.Dark) { k = Mathf.MoveTowards(k, 1f, c.Dt / 6f); PlanLamps.Set("st_plinth_8", k); if (k >= 1f) return; await c.Frame(); } }
        /// <summary>The fuse of the stage lamps. Dark for him, and for them: nobody claps for something nobody sees. After a while somebody puts it back.</summary>
        static async Awaitable Fuse8(StoryContext c, IPeeky he, Show s)
        {
            if (!Is("studio_control") || !NightPanelOn()) return; var spot = c.Spot(NightPanels.StageLights, "studio_control", "th_fuse_pull", null, .8f); await c.Until(() => spot.Uses > 0 || s.Over); spot.Dispose(); if (s.Over) return; const string lamps = "st_one st_plinth_8 st_front_l st_front_r st_house applause";
            c.SfxAt("fuse_out", "studio_control"); G.Run?.Panels.Undo(NightPanels.StageLights, c.S.Acting, "player"); s.Dark = true; s.Danger = 0f; PlanLamps.Set(lamps, 0f); c.Light(LightPreset.Blackout, .1f); c.Sfx("applause_cut", House, .8f); c.Sfx("power_down", House, .6f); c.S.Progress(); if (he.State == PeekyState.Display) { he.EyesOn = false; he.LookAt(null); he.SetPose("idle_peek", .6f); }
            await c.Until(() => s.Over || Leaves5(c), 26f); if (s.Over || Leaves5(c)) return; c.SfxAt("fuse_in", "studio_control"); c.PanelsAre(NightPanels.StageLights); PlanLamps.Set(lamps, 1f); c.Light(LightPreset.Flashback1996, .4f); s.Dark = false; looks = false;
        }
        /// <summary>What they write who were there. The last of them writes something else, if she is there.</summary>
        static void Posts(StoryContext c)
        {
            bool sent = false; void Done(string id) { if (id != "N10" || sent) return; sent = true; c.ChatAt((.3f, "c5_05_chat_01"), (1.1f, "c5_05_chat_02"), (2.2f, "c5_05_chat_03"), (3.4f, "c5_05_chat_04"), (4.8f, "c5_05_chat_06"), (6.2f, "c5_05_chat_07"), (7.6f, "c5_05_chat_08"), (9f, "c5_05_chat_09"), (10f, "c5_05_chat_10")); if (!Comes(c)) c.Timeline((13f, () => c.Chat("c5_05_chat_05", 20f))); } Ev.FilmSpotDone += Done; c.OnLeave(() => Ev.FilmSpotDone -= Done);
        }
    }
}
