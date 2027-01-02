using System;
using System.Collections.Generic;
using UnityEngine;
namespace OneWatching
{
    // The phone, the doors, the booth.
    public sealed partial class Ch1
    {
        // ---- c1.07 : "Hey. It's ready."
        static void DinnerSetup(StoryContext c)
        {
            bool back = c.Get(SupperScene.Back, false); if (c.Loading && back && G.Game != null) G.Game.HoldBlack = true; Day(c, back ? "spawn_main" : "atrium_center"); Chain(c); Rabbit(c); AtTheDoors(c); if (back || c.Get("mom_called", false)) PlanLamps.Set("sun_doors", 0.15f);
        }
        static async Awaitable Dinner(StoryContext c)
        {
            if (c.Get(SupperScene.Back, false)) { G.Enemies?.SetCrowd("mall_closing"); await SupperScene.ForgetSomething(c); } else if (!c.Get("mom_called", false)) { if (c.Speedrun) CallBrief(c); else await Call(c); }
            G.Enemies?.SetCrowd("mall_closing"); c.Music(MusicState.MallClosing, 4f); c.Beside(async b => { await b.Wait(2f); await b.Say("c1_07_pa_01"); await b.Wait(5f); b.Chat("c1_07_chat_03"); await b.Wait(3.5f); b.Chat("c1_07_chat_04"); await b.Wait(6f); b.Chat("c1_07_chat_05"); b.ChatLater("c1_07_chat_06", 48f); });
            c.Objective("c1_07_ui_01", "photo_booth", "c1_07_ui_02"); c.Beside(async b => { await b.Wait(70f); G.Enemies?.SetCrowd("none"); await b.Wait(3f); b.Sfx("guard_whistle", StoryContext.Up("corridor_g_e", 1.6f), 0.35f); });
            // the booth is where he should end up, and any other place is a place as well: the man with the whistle looks into all of them
            float other = 0f; using (c.Goal("hide", Booth, StoryContext.Pos(Booth), 1.2f)) await c.Until(() => { var p = G.Player; if (p == null) return false; if (p.HidingIn == Booth) return true; other = p.HidingIn != null || p.Cover != null && p.IsCrouching ? other + c.Dt : 0f; return other > 6f; }); c.Done(); await c.Wait(0.8f);
        }
        const string Booth = "hide_photo_booth";

        /// <summary>First a banner that he swipes away. Then his mother, who says three things that will matter at five in the morning, and he does not listen to any of them.</summary>
        static async Awaitable Call(StoryContext c)
        {
            await c.Until(() => !c.S.Speaking); await c.Wait(c.Loading ? 2.4f : 1f); G.UI?.AddMessage(StoryContext.T("who_zoe"), "c1_07_zoe_01"); c.Sfx("phone_notify"); c.Anim("check_phone", 0.3f); await c.Wait(3.4f); c.Anim("idle", 0.4f); await c.Wait(2.2f); c.Music(MusicState.Mom, 3f); PlanLamps.Sink(c, "sun_doors", 1f, 0.15f, 70f);
            bool took = await c.Ring("c1_07_ui_03", "c1_07_ui_04", 45f); c.Set("mom_called", true); G.Run?.Mind.Note(Habit.TALK, took, "c1.07.picked_up"); c.Sfx("phone_unlock"); c.Anim("phone_ear"); await c.Wait(0.5f); // if he lets it ring, it answers itself in his pocket: he would never not pick up
            bool hung = false; using (var end = c.Verb("end_call", "c1_07_ui_06", _ => hung = true, true)) { end.HoldSeconds = 0.9f; await c.Race(Talk, async b => { await b.Until(() => hung); }); }
            if (hung) c.Hush(); if (hung) G.Run?.Mind.Note(Habit.TALK, false, "c1.07.answer"); else { if (took) c.LetIn(); await c.Wait(0.7f); } c.Sfx("phone_hangup"); c.Anim("idle", 0.4f);
            c.Beside(async b => { await b.Wait(40f); b.Text("c1_07_mom_06"); }); await c.Wait(1.5f); c.Anim("smile_on", 0.3f); await c.Wait(0.5f); await c.Say("c1_07_danny_05"); c.ChatAt((1f, "c1_07_chat_01"), (4.5f, "c1_07_chat_02")); // the face for the camera comes back a moment too late
        }
        static async Awaitable Talk(StoryContext c)
        {
            await c.Say("c1_07_mom_01"); await c.Say("c1_07_danny_01", 0.15f); await c.Say("c1_07_mom_02"); await c.Say("c1_07_danny_02"); await c.Say("c1_07_mom_03"); await c.Say("c1_07_danny_03"); await c.Wait(0.9f); await c.Say("c1_07_mom_04"); await c.Wait(0.5f); await c.Say("c1_07_mom_07");
            c.Beside(ToTheWall); await c.Wait(0.8f); await c.Say("c1_07_danny_04"); await c.Say("c1_07_mom_05");
        }
        /// <summary>This part is not for the stream: he turns away from the lens. Whoever walks on with him walks on.</summary>
        static async Awaitable ToTheWall(StoryContext c)
        {
            var me = G.Player?.Transform; var cam = G.Player?.Cam; if (!me || !cam) return; var away = Vector3.ProjectOnPlane(cam.transform.forward + cam.transform.right * 0.5f, Vector3.up); if (away.sqrMagnitude < 0.01f) return; var to = Quaternion.LookRotation(away);
            for (float t = 0; t < 0.8f && me && GameInput.Move.sqrMagnitude < 0.02f; t += c.Dt) { me.rotation = Quaternion.RotateTowards(me.rotation, to, 240f * c.Dt); await c.Frame(); }
        }
        /// <summary>An open chain on the handle outside, with the tag of the man who takes over tomorrow.</summary>
        static void Chain(StoryContext c)
        {
            var sill = StoryContext.At("main_doors"); Vector3 handle = sill.Pos + sill.Forward * 1.12f + Vector3.up * 1.05f + Right(sill) * 0.12f; if (AssetCatalog.Has<GameObject>("door_chain")) c.Spawn("door_chain", handle, sill.Yaw, "door_chain", keep: true); if (c.Spawn("tag_hold", handle + Vector3.down * 0.22f, sill.Yaw + 180f, "chain_tag", keep: true) is { } tag && tag) Sit(tag);
            Prints.Put(c, _ => c.Beside(async b => { await b.Wait(1.6f); await b.Until(() => !b.S.Speaking, 20f); if (b.First("cozy")) await b.Say("c1_07_danny_08"); }), ("c1_07_note_01", handle, 3f));
        }
        /// <summary>Somebody small has forgotten a rabbit at the edge of the glass. Whoever puts it into the box finds it sitting up at four in the morning.</summary>
        static void Rabbit(StoryContext c)
        {
            if (c.Get("rabbit", "") is "hand") { RabbitInHand(c); return; } if (c.Get("rabbit", "") != "") return; var edge = StoryContext.At("atrium_glass"); Vector3 at = edge.Pos + Right(edge) * -1.7f; if (c.Spawn("plush_bunny", at, edge.Yaw + 200f, "rabbit_edge") is { } go && go) Sit(go);
            c.Spot("rabbit", at + Vector3.up * 0.3f, "c1_02_ui_07", _ => { G.World?.Despawn("rabbit_edge"); c.Set("rabbit", "hand"); c.Sfx("toy_squeak", at, 0.35f, 0.9f); RabbitInHand(c); });
            c.Beside(async b => { float seen = 0f; while (seen < 1f && b.Get("rabbit", "") == "") { await b.Wait(0.25f); seen = b.Near(at, 9f) && b.Looking(at + Vector3.up * 0.25f, 16f) ? seen + 0.25f : 0f; } if (b.Get("rabbit", "") == "") b.Set("rabbit_seen", true); });
        }
        static void RabbitInHand(StoryContext c) { var hand = Bone(G.Player?.Transform, HumanBodyBones.LeftHand); if (!hand) return; var go = c.Spawn("plush_bunny", hand.position, 0f, "rabbit_hand"); if (go) Pin(go, hand, hand.position + Vector3.down * 0.42f, G.Player.Transform.rotation); }
        /// <summary>The mascot stands near the doors and waves at the people going home.</summary>
        static void AtTheDoors(StoryContext c)
        {
            var p = G.Enemies?.Peeky; if (p?.Transform == null) return; Vector3 post = StoryContext.Pos("spawn_main") + new Vector3(-3.1f, 0f, 2.6f); p.State = PeekyState.Perform; p.LookAt(null); if (c.Loading) p.Teleport(post, 0f); else p.LeadTo(post);
            c.Beside(async b => { await b.Until(() => p.Transform == null || (p.Transform.position - post).magnitude < 0.8f, 50f); while (p.Transform != null && p.Visible) { p.LookAt(b.Near(p.Transform.position, 9f) ? G.Player?.Transform : null); p.SetPose("wave", 0.6f); await b.Wait(3f, 4.5f); p.SetPose("idle", 0.7f); await b.Wait(5f, 9f); } });
        }

        // ---- c1.08 : the guard is kind. The booth isn't
        static void ClosingSetup(StoryContext c)
        {
            c.Stage(new Stage { At = "photo_booth", View = ViewMode.Third, Light = LightPreset.Open, Music = MusicState.MallClosing, Crowd = "none", Doors = DoorPlan.Day, Rec = true, Flashlight = false, Viewers = 3 }); Mascot(false); Window(c); DannysStar(c); LostBox(c); Chain(c); c.Allow(pose: false); PlanLamps.Set("sun_doors", 0.15f);
            CapLeft(c); G.World?.Despawn("tape_square"); if (c.Get("rabbit", "") == "" && c.Get("rabbit_seen", false)) G.Run?.Mind.Note(Habit.CARE, false, "c1.07.rabbit"); if (c.Get("rabbit", "") == "") c.Set("rabbit", "left");
            if (c.Loading && G.Player != null && G.Player.HidingIn != Booth) G.Player.HideIn(Booth); c.Spawn("booth_sign", "photo_booth_inside", "booth_sign", height: 1.5f, forward: 0.3f); Prints.Put(c, ("c1_08_note_01", StoryContext.Up("photo_booth_inside", 1.5f), 3.4f));
        }
        static async Awaitable Closing(StoryContext c)
        {
            if (c.Speedrun) { await ClosingBrief(c); return; }
            c.Objective("c1_08_ui_01", null, "c1_08_ui_01_hint"); Vector3 booth = StoryContext.Pos("photo_booth"); await c.Wait(1.2f); c.Beside(async b => { await b.Say("c1_08_pa_01"); await b.Wait(0.7f); await b.Say("c1_08_pa_02"); await b.Wait(0.8f); await b.Say("c1_08_danny_01"); });
            var truck = GarysTruck(c); c.ChatAt((3f, "c1_08_chat_01"), (12f, "c1_08_chat_04"), (19f, "c1_08_chat_02"), (26f, "c1_08_chat_03")); c.Beside(FarShops); if (Handle) G.Things.Take("winding_handle");
            bool refused = await Gary(c, booth); if (!refused) G.Run?.Mind.Note(Habit.OBEY, true, "c1.08.refuse"); c.Done(); await Outside(c, truck); await Flashes(c, booth);
        }
        static bool On(string cfg) => G.Settings != null && G.Settings.On(cfg); static bool Handle => G.Things?.Def("winding_handle") != null;
        /// <summary>What the building is after he has gone, however the scene ended: the handle on its hook, the steel down, the dial at nought.</summary>
        static void Shut(StoryContext c) { if (Handle) G.Things.Place("winding_handle"); G.World?.Shutter("d_main")?.Set(0f, false); c.S.Place("crowd", null); G.Audio?.MusicParam("detune", 0f); }

        // ---- a mall is closed properly: shop by shop, light, grille, key
        static void Dark(StoryContext c, string rooms, float value, float fade, string at, float volume) { foreach (var r in rooms.Split(' ')) if (G.Layout != null && G.Layout.Rooms.ContainsKey(r)) c.Power(r, value, fade); c.Sfx("light_switch_far", StoryContext.Up(at, 2f), volume); }
        static async Awaitable FarShops(StoryContext c)
        {
            await c.Wait(5f); Dark(c, "arcade", 0f, 2f, "arcade_center", 0.5f); await c.Wait(2f); c.Sfx("shutter_down", StoryContext.Up("arcade_door", 1.5f), 0.35f); await c.Wait(8f); Dark(c, "cinema cinema_foyer", 0f, 2f, "cinema_box", 0.6f); await c.Wait(5f); c.Sfx("escalator_stop", StoryContext.Up("atrium_center", 2f), 0.8f);
            await c.Wait(5f); Dark(c, "volthouse", 0f, 2f, "corridor_g_ne", 0.6f); await c.Wait(1.6f); c.Sfx("shutter_down", StoryContext.Up("corridor_g_ne", 1.5f), 0.45f); G.World?.Door("d_volt")?.Close(3f);
        }

        /// <summary>He comes round twice, not half a minute apart, and it always ends at the booth.</summary>
        /// <returns>whether Danny walked up to him</returns>
        static async Awaitable<bool> Gary(StoryContext c, Vector3 booth)
        {
            var far = StoryContext.Pos(G.Layout != null && G.Layout.Has("wc_lobby") ? "wc_lobby" : "corridor_g_se"); var guard = c.Person("guard", "guard", far, 0f); if (!Here(guard)) { await c.Wait(24f); return false; }
            c.S.Place("crowd", guard.Transform); float whistle = 6f, stride = c.ByDiff(1.6f, 1.45f, 1.35f); int caught = 0; bool refused = false, said = false, told = false, looked = false; Vector3 seat = StoryContext.Pos("photo_booth_inside"), front = booth + StoryContext.At("photo_booth_inside").Forward * 0.15f + Vector3.right * 0.5f; /* before the open half of the curtain: further to the side the machine is between him and the eyes of whoever hides */ bool Free() => caught >= 3 || G.Player == null;
            bool Behind() => G.Player != null && (G.Player.HidingIn != null || G.Player.Cover != null && G.Player.IsCrouching);
            bool Seen()
            {
                if (Free()) return false; var p = G.Player; bool hidden = p.HidingIn != null; Vector3 g = guard.Transform.position, eye = g + Vector3.up * 1.6f; if (p.HidingIn == Booth && c.Near(g, 9f) && ((G.UI?.PhoneOpen ?? false) || p.View == ViewMode.First && p.IsFilming /* by day the camera always runs: that alone is no light */ || p.Flashlight)) return true; // whispering to the chat: the phone lights the cloth from inside
                return GuardSense.Notices(g, guard.Transform.forward, c.Me, hidden, p.HoldingBreath, p.IsCrouching, !hidden && p.VisibleFrom(eye) && (G.World?.CanSee(eye, p.EyePos) ?? true), p.NoiseLevel);
            }
            async Awaitable Take()
            {
                // walking up to him is meant; being found is not
                if (G.Player is { HidingIn: null } p && p.Cover == null && c.Near(guard.Transform.position, 4.5f) && p.GazeAngle(guard.Transform.position + Vector3.up * 1.5f) < 30f) { c.Refuse(); refused = true; }
                await Caught(c, guard, caught++);
            }
            async Awaitable<bool> Leg(Vector3 to, float speed)
            {
                guard.MoveTo(to, speed); float limit = Vector3.Distance(to, guard.Transform.position) * 2f / speed + 4f;
                for (float t = 0; t < limit; t += c.Dt)
                {
                    await c.Frame(); if ((whistle -= c.Dt) <= 0f) { whistle = 14f; c.Sfx("guard_whistle", guard.Transform.position + Vector3.up * 1.6f, 0.7f); if (!said) { said = true; c.Beside(async b => { await b.Wait(2f); b.TrySay("c1_08_danny_02"); }); } }
                    if (Seen()) { await Take(); return false; } var d = to - guard.Transform.position; d.y = 0; if (d.magnitude < 0.5f || t > 1f && !guard.Moving) return true;
                }
                return true;
            }

            c.Beside(async b => { while (Here(guard)) { await b.Until(() => !Here(guard) || b.Near(guard.Transform.position, 4.5f)); if (!Here(guard)) return; using (b.Goal("hide", Booth, StoryContext.Pos(Booth), 1.2f)) await b.Until(() => !Here(guard) || !b.Near(guard.Transform.position, 5f)); } }); // when the steps are near one holds one's breath
            if (c.Speedrun) { guard.Teleport(StoryContext.Pos("corridor_g_sw"), 90f); await Leg(front + Vector3.right * 1.6f, stride); } // one round: straight to the last part of it
            else
            {
            // far off: a lamp that has forgotten him
            await c.Wait(5f); await c.Until(() => !c.S.Speaking, 8f); guard.Play("wave"); await c.Say("c1_08_crowd_03"); await c.Wait(1f);
            // Toy Kingdom by hand. The motor died in spring
            var toys = G.World?.Door("d_toys"); await Leg(StoryContext.Pos("toys_door") + Vector3.right * 2.7f, 1.7f); Dark(c, "toy_kingdom", 0f, 1.5f, "toys_door", 0.7f); guard.Play("repair"); c.Beside(b => b.Say("c1_08_crowd_04")); toys?.MoveTo(0f, 8f); Vector3 crank = guard.Transform.position + Vector3.up; for (float t = 0; t < 8f; t += 0.9f) { c.Sfx("mg_crank_turn", crank, 0.65f, 0.95f); if ((int)(t / 0.9f) % 4 == 3) c.Sfx("shutter_rattle", crank, 0.4f); await c.Wait(0.9f); if (Seen()) { await Take(); break; } } toys?.Close(0.4f); c.Sfx("shutter_slam", crank, 0.4f);
            guard.Play("idle"); c.Beside(async b => { await b.Wait(6f); await b.Until(() => !b.S.Speaking, 3f); b.TrySay("c1_08_crowd_05"); }); /* he talks to himself on the way, with the handle in his hand */ await Leg(StoryContext.Pos("info_desk") + new Vector3(1.4f, 0f, 1.1f), 1.6f); c.Sfx("keys_jingle", StoryContext.Up("info_desk", 1.2f), 0.5f); if (Handle) G.Things.Place("winding_handle");

            // first round: the coffee corner, and past the booth without looking. Whoever sits behind the sofa is found here
            foreach (var stop in c.ByDiff(new[] { "corridor_g_sw" }, new[] { "corridor_g_sw", "coffee_counter" }, new[] { "corridor_g_se", "corridor_g_sw", "coffee_counter" })) { if (stop == "coffee_counter" && G.Player?.HidingIn == Booth) continue; /* nobody there to be found: the light of the corner goes out from here */ if (stop == "coffee_counter" && G.Player?.Cover == "hide_coffee_sofa") { await Leg(c.Me + Vector3.forward * 1.2f, stride); await Take(); } else if (!await Leg(StoryContext.Pos(stop) + (stop == "coffee_counter" ? Vector3.forward * 3f : Vector3.zero), stride) && caught < 3) await Leg(StoryContext.Pos("corridor_g_sw"), stride); }
            if (G.Player is { Cover: "hide_coffee_sofa" }) await Take(); Dark(c, "coffee", 0f, 1.2f, "coffee_counter", 0.7f); if (!Free()) G.Run?.Mind.Note(Habit.HIDE, Behind(), "c1.08.round_1"); Breath(c, ref told); bool by = await Leg(front + Vector3.right * 1.6f, stride); float first = c.Now;
            // and there the shoes stop. No lamp, no word: somebody has heard something, or has forgotten something. Then they go on
            if (by && Behind()) { whistle = Mathf.Max(whistle, 9f); c.Caption("c1_08_cap_01", guard.Transform.position); for (float t = 0; t < 2.4f; t += c.Dt) { await c.Frame(); if (Seen()) { await Take(); break; } } }
            // Bellamy's: a metre is left. Thirty-two years' habit
            await Leg(Door + new Vector3(3.1f, 0f, -0.7f), stride); Dark(c, "bellamys", 0f, 1.5f, "bellamys_door", 0.8f); var bell = G.World?.Door("d_bellamys"); bell?.OpenBy(1.1f, 4f); c.Sfx("shutter_down", Door + Vector3.up * 1.5f, 0.6f); await c.Wait(4.2f);
            // then the street itself, section by section, from the far end towards him, like the first minute of the game. The music runs down with the power
            G.World?.ShutRows(booth, 12f, 0.12f, LightPreset.ClosedNight); c.Beside(async b => { for (float t = 0; t < 12f; t += b.Dt) { G.Audio?.MusicParam("detune", t / 12f); await b.Frame(); } b.Music(MusicState.None, 2f); G.Audio?.MusicParam("detune", 0f); }); await Leg(StoryContext.Pos("corridor_g_nw"), stride); await c.Until(() => c.Now - first > 19f, 21f);
            }

            // second round
            if (!Free()) G.Run?.Mind.Note(Habit.HIDE, Behind(), "c1.08.round_2");
            if (G.Player != null && G.Player.HidingIn != Booth) { for (float t = 0; t < 26f && !c.Near(guard.Transform.position, 2.2f); t += 1f) { guard.MoveTo(c.Me, 1.9f); await c.Wait(1f); } await Take(); } // he has looked everywhere else, and he knows this building
            for (int tries = 0; tries < 4 && !looked; tries++)
            {
                Breath(c, ref told); if (!await Leg(front, 1.1f)) continue; c.Chat("c1_08_chat_05"); if (caught >= 3) { looked = true; break; }
                // the light goes under the cloth and rests on two shoes. For one second there is nothing else in this building
                c.Mute(0.8f, 0.4f); guard.LookAt(c.S.Point("shoes", seat + Vector3.up * 0.12f, Quaternion.identity)); await c.Wait(0.8f); if (Seen()) { G.Audio?.WorldMute(0f, 0.6f); await Take(); continue; } await c.Wait(1f); looked = true;
            }
            guard.LookAt(c.S.Point("curtain", booth + Vector3.up * 1.4f, Quaternion.identity)); await c.Wait(0.5f); guard.Play("fix_curtain"); c.Sfx("curtain_soft", front + Vector3.up * 1.4f); await c.Wait(2.2f); G.Audio?.WorldMute(0f, 1.5f); c.Chat("c1_08_chat_06"); if (c.Speedrun) { c.Beside(async b => { guard.LookAt(null); guard.MoveTo(StoryContext.Pos("spawn_main"), 1.6f); await b.Until(() => !Here(guard) || !guard.Moving, 24f); }); return refused; }
            guard.LookAt(null); Vector3 doors = StoryContext.Pos("spawn_main"); guard.MoveTo(doors, 1.55f); c.ChatLater("c1_08_chat_07", 7f); await c.Wait(2.6f); await c.Until(() => !c.S.Speaking); guard.Talk(true); await c.Say("c1_08_crowd_02"); guard.Talk(false); c.ChatLater("c1_08_chat_08", 1.2f); // to nobody, or to everybody who ever worked here
            float gone = 0f; await c.Until(() => !Here(guard) || (guard.Transform.position - doors).magnitude < 1.5f || !guard.Moving || (gone = !c.Near(guard.Transform.position, 17f) && G.Player?.Sees(guard.Transform.position + Vector3.up * 1.3f, .04f) != true ? gone + c.Dt : 0f) > .6f, 24f); /* round the corner: the rest of his way is only heard */ c.S.Place("crowd", null); G.Enemies?.Despawn("guard"); return refused;
        }
        static void Breath(StoryContext c, ref bool told) { if (told || G.Player?.HidingIn == null) return; told = true; G.UI?.Toast("[" + GameInput.Label(GameAction.HoldBreath) + "] " + StoryContext.T("c1_08_ui_02"), 5f); }

        /// <summary>He sighs, and it is worse than shouting. He walks him to the doors and turns round for his keys. When the picture comes back, Danny is in the booth, and twenty seconds are taken back.</summary>
        static async Awaitable Caught(StoryContext c, ICharacter guard, int times)
        {
            c.Set("gary_saw_him", true); using var hold = c.Freeze("caught"); if (G.Player?.HidingIn != null) G.Player.LeaveHiding(); guard.LookAt(G.Player?.Transform); guard.MoveTo(guard.Transform.position, 1f); await c.Until(() => !c.S.Speaking, 3f); c.Hush(); c.Sfx("breath_out", guard.Transform.position + Vector3.up * 1.6f, 0.9f, 0.8f); await c.Wait(0.9f); await c.Say("c1_08_crowd_01"); if (times == 0) await c.Say("c1_08_danny_03");
            c.Beside(b => b.Stroll(b.Me + (StoryContext.Pos("spawn_main") - b.Me).normalized * 2.2f)); guard.MoveTo(StoryContext.Pos("spawn_main"), 1.2f); await c.Wait(1.2f); await c.Fade(1f, 0.6f); Vector3 doors = StoryContext.Up("spawn_main", 1f); c.Sfx("door_push_bar", doors, 0.6f); await c.Wait(0.9f); c.Sfx("keys_jingle", doors, 0.7f); await c.Wait(1.1f);
            if (G.Player != null && G.Player.HidingIn != Booth) G.Player.HideIn(Booth); c.Sfx("curtain_close", StoryContext.Up(Booth, 1.2f), 0.5f); guard.LookAt(null); guard.Teleport(StoryContext.Pos("corridor_g_sw"), 90f); await c.Wait(0.8f); await c.Fade(0f, 0.6f);
        }

        /// <summary>It stands at the kerb left of the doors, where it always stands. Through the glass one sees it until the steel is down.</summary>
        static RoadCar GarysTruck(StoryContext c) { var a = StoryContext.At("main_doors"); return new RoadCar(c, "truck", a.Pos + a.Forward * 9.2f + Vector3.left * 7.2f, Vector3.right); }
        /// <summary>Inside the glass: a thumb on DOWN for a quarter of a minute. Then a car, and it is quiet for as long as it takes to notice.</summary>
        static async Awaitable Outside(StoryContext c, RoadCar truck)
        {
            Vector3 doors = StoryContext.Up("main_doors", 1.8f); c.Light(LightPreset.ClosedNight, 1f); G.World?.Door("d_main")?.Close(0.6f); c.Sfx("door_lock", doors, 0.8f); await c.Wait(1.4f); c.Sfx("shutter_down", doors, 0.8f); int steel = c.LoopAt("elec_hum_loop", doors, 0.6f, 45f); for (int i = 0; i < 5; i++) { c.Sfx("shutter_rattle", doors + Vector3.down * (i * 0.18f), 0.55f, 0.9f); await c.Wait(2.05f); }
            G.Audio?.StopLoop(steel, 0.2f); c.Sfx("shutter_slam", doors, 0.6f); await c.Wait(1.2f); if (AssetCatalog.Has<AudioClip>("car_leaves")) c.Sfx("car_leaves", doors + StoryContext.At("main_doors").Forward * 14f, 0.6f); c.Beside(b => UnderTheSteel(b, truck)); await c.Wait(3.6f);
        }
        /// <summary>All one sees of it is under the steel: the light of its lamps goes along the gap, from one side to the other, and is gone.</summary>
        static async Awaitable UnderTheSteel(StoryContext c, RoadCar truck)
        {
            if (G.World?.Lamp("gap_doors") is not { } l) return; var at = l.Position; var cold = l.Color; c.OnLeave(() => { l.Position = at; l.Color = cold; PlanLamps.Set("gap_doors", 0f); }); l.Color = new Color(1f, .84f, .62f); Vector3 stood = truck.At.position; truck.Lit = 1f; c.Beside(async b => { await truck.Drive(b, stood + new Vector3(34f, 0f, -9f), 5.2f, 0f, 1f, new[] { stood + Vector3.right * 9f, stood + new Vector3(20f, 0f, -1f) }, leaves: true); truck.Lit = 0f; });
            for (float t = 0f; t < 3.4f; t += c.Dt) { float k = t / 3.4f; l.Position = at + Vector3.right * Mathf.Lerp(-2.4f, 3.2f, k * k); PlanLamps.Set("gap_doors", Mathf.Sin(k * Mathf.PI) * .9f); await c.Frame(); } PlanLamps.Set("gap_doors", 0f);
        }
        static async Awaitable Flashes(StoryContext c, Vector3 booth)
        {
            // four times, and nobody has put a coin in. Whoever strikes a pose for it is somebody who strikes poses
            c.Allow(); bool posed = false; var thumb = TouchOffers.Also(GameAction.Pose); c.OnLeave(thumb.Dispose); for (int i = 0; i < 4; i++) { c.Sfx("booth_flash", booth + Vector3.up * 1.4f); if (On(Cfg.ReduceFlicker)) await c.Fade(0.15f, 0.2f); else if (G.UI != null) await G.UI.Fade(0.8f, 0f, c.Token, Color.white); await c.Fade(0f, 0.45f); if (await c.Until(() => GameInput.Down(GameAction.Pose), 0.75f) && !posed) { posed = true; c.Anim(i == 1 ? "pose_shocked" : "pose_finger_guns"); G.Run?.Mind.Note(Habit.SHOW, true, "c1.08.strip"); } }
            thumb.Dispose(); if (posed) c.Anim("idle", 0.4f); c.Sfx("booth_print", booth + Vector3.up); await c.Wait(1.6f); c.Chat("c1_08_chat_09"); if (G.Player?.HidingIn != null) G.Player.LeaveHiding(); await c.Say("c1_08_danny_04"); var a = StoryContext.At("photo_booth");
            Vector3 slot = booth + Quaternion.Euler(0, a.Yaw, 0) * new Vector3(0.75f, 0.95f, -0.9f); c.Spawn("photo_strip", slot, a.Yaw, "photo_strip"); using (var strip = c.Spot("photo_strip", slot, "story_ui_strip", null, 0f, 3f)) await c.Use(strip); G.World?.Despawn("photo_strip"); G.Game?.AddItem("photo_strip"); await Strip(c);
        }
        /// <summary>Four pictures side by side, across the whole picture. In the last one he is not looking at the lens.</summary>
        static async Awaitable Strip(StoryContext c)
        {
            using var hold = c.Freeze("strip"); c.Anim("look_at_photo"); var area = G.UI?.OpenMinigame("", "");
            try
            {
                if (area != null) { area.style.flexDirection = UnityEngine.UIElements.FlexDirection.Row; area.style.alignItems = UnityEngine.UIElements.Align.Center; area.style.justifyContent = UnityEngine.UIElements.Justify.Center; }
                for (int i = 1; i <= 4; i++)
                {
                    var tex = AssetCatalog.Get<Texture2D>(i == 4 && c.NG ? "photo_strip_4_empty" : "photo_strip_" + i); if (area != null && tex) { var img = new UnityEngine.UIElements.Image { image = tex, scaleMode = ScaleMode.ScaleToFit }; img.style.width = UnityEngine.UIElements.Length.Percent(23.5f); img.style.height = UnityEngine.UIElements.Length.Percent(86f); img.style.marginRight = img.style.marginLeft = 6; area.Add(img); }
                    c.Sfx("paper_slide", null, 0.5f); await c.Wait(i == 4 ? 1.3f : 0.7f);
                }
                await c.Say("c1_08_danny_05"); await c.Wait(1.4f);
            }
            finally { if (area != null) G.UI?.CloseMinigame(); c.Anim("idle", 0.4f); }
        }
    }
}
