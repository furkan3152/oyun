using System;
using System.Collections.Generic;
using UnityEngine;
namespace OneWatching
{
    /// <summary>Take His Hand. He carried the doll, lit the candle, stood the man up, brought the flower. So he knows who the message is for. Nobody is hunted here. It is the only one in which everybody may sit down, and we too.</summary>
    public sealed class EndTakeHisHand : Chapter
    {
        public override string Id => "end7"; public override int Order => 15;
        public override IEnumerable<Beat> Beats() { yield return new Beat { Id = Endings.TakeHisHand, Setup = Setup, Run = Run }; }
        /** seconds the hall laughed in 1996 when she said it (tape 6, c3.10) */ const float Laugh = 3f; static readonly string[] poses = { "stand", "hand_on_hip", "stand", "stand", "arms_crossed", "stand" };

        static void Setup(StoryContext c)
        {
            c.Stage(new Stage { At = "studio_center", View = ViewMode.First, Light = LightPreset.Flashback1996, Rec = true, Viewers = c.Get("night_text", RoofText.Fine) == RoofText.Come ? 0 : 1, Fade = 0.6f }); c.Allow(false, false, false, false, false, false); if (!Studio.Is) return; Ch1.Stars(c);
            // who loads here finds the room as the beat before it left it
            for (int i = 0; i < 7; i++) { string id = "plinth_" + (i + 1), a = "studio_" + id; if (G.Enemies == null || G.Enemies.Mannequin(id) != null) continue; var m = G.Enemies.SpawnMannequin(id, Studio.Top(a), StoryContext.At(a).Yaw, i == 6 ? "reach_low" : poses[i], i + 1); if (m != null) m.State = MannequinState.Prop; }
            if (c.Get(Ch5.Borrowed, "") != "") { var f = Flame(Kit.Thing(c, "candle_n", Studio.Candle, 0f, "candle_door", "candle", true)); if (f) f.SetActive(true); } if (c.Get(Ch3.Daffodil, "") == "laid") Kit.Thing(c, "daffodil_dry", Studio.Sill, 12f, "daffodil", null, true); PlanLamps.Set("st_front_l st_front_r st_house applause st_plinth_8", 0f);
        }
        static GameObject Flame(GameObject candle) { var t = candle ? DeathStage.Find(candle.transform, "emi_flame") : null; return t ? t.gameObject : null; }

        /// <summary>The studio, measured from her plinth: ahead of it, to the side of her left hand, up.</summary>
        static class Studio
        {
            const string Seven = "studio_plinth_7"; public static bool Is => G.Layout != null && G.Layout.Has(Seven) && G.Layout.Has("studio_center") && G.Layout.Has("studio_door"); static Layout.Anchor A => StoryContext.At(Seven);
            public static Vector3 F => A.Forward; public static Vector3 L => A.Rot * Vector3.left; public static float Yaw => A.Yaw; public static Vector3 V(float ahead, float left, float up = 0f) => A.Pos + F * ahead + L * left + Vector3.up * up;
            /** from the middle of the room, east and north */ public static Vector3 C(float east, float north, float up = 0f) => StoryContext.Pos("studio_center") + new Vector3(east, up, north); public static Vector3 House => StoryContext.Up("studio_audience", 1.3f) + Vector3.right * 2.3f;
            public static Vector3 Candle => StoryContext.Pos("studio_door") + new Vector3(1.05f, 0.02f, 0.35f); public static Vector3 Sill => Ch3.WindowSill();
            public static Vector3 Top(string anchor) { var p = StoryContext.Pos(anchor); return Physics.Raycast(p + Vector3.up * 1.5f, Vector3.down, out var h, 1.8f, ~0, QueryTriggerInteraction.Ignore) && h.point.y < p.y + 0.6f ? h.point : p + Vector3.up * 0.192f; }
        }

        static async Awaitable Run(StoryContext c)
        {
            var he = G.Enemies?.Peeky; var p = G.Player; using var hold = c.Freeze("ending"); if (p?.Transform == null || !Studio.Is) { await c.Say("e7_danny_11"); await c.Wait(2f); return; }
            if (c.Loading || !c.Near(Studio.V(1.6f, 0f), 4f)) p.Teleport(Studio.V(2.05f, -0.1f), Studio.Yaw + 180f); Kit.Loose(c); c.Mute(0f, 1.6f); /* the hall has just been cut off in the middle of a clap */ if (he?.Transform == null || !he.Visible || Vector3.Distance(he.Transform.position, c.Me) > 3f) he?.Appear(Studio.V(0.95f, 0f), Studio.Yaw); var row = new IMannequin[7]; for (int i = 0; i < 7; i++) row[i] = G.Enemies?.Mannequin("plinth_" + (i + 1));
            if (c.Speedrun) { await Brief(c, he, row); return; }
            var film = Kit.Blinks(c); var lead = new Lead(c, he, row[6]); await TheWay(c, he, lead); await HerPlace(c, he, lead); await NobodyMinds(c, he, lead, row); film.Dispose(); film = Kit.Blinks(c); await OurPlace(c, he, lead); film.Dispose();
        }
        /// <summary>For whoever looks at this room again later: as it was left.</summary>
        internal static bool AsLeft(StoryContext c)
        {
            if (!Studio.Is || G.Enemies == null) return false; for (int i = 0; i < 7; i++) { string id = "plinth_" + (i + 1), a = "studio_" + id; var m = G.Enemies.Mannequin(id) ?? G.Enemies.SpawnMannequin(id, Studio.Top(a), StoryContext.At(a).Yaw, "stand", i + 1); new Sitting(m, a, i == 6 ? 0.36f : 0f).To(1f); } if (G.Enemies.Peeky is { } he) { he.Appear(Studio.V(0.82f, -0.3f), Studio.Yaw); he.Lethal = false; he.EyesOn = false; he.SetPose("sit_down"); c.OnLeave(he.Vanish); } PlanLamps.Set("st_one st_window st_plinth_8 st_back st_front_l st_front_r st_house applause", 0f); return true;
        }
        /** where the picture stood, where he stood in it, and the way the light took */ internal static (Vector3 eye, Vector3 look, Vector3[] road) LastPicture => (Studio.V(1.95f, -1.15f, 2.74f), Studio.C(-1.2f, -2.2f, 1.1f), new[] { Studio.C(-3.2f, 1f), Studio.C(-3.2f, -2.4f), Studio.C(-0.3f, -3.5f), Studio.C(0f, -6.4f) });
        static async Awaitable Brief(StoryContext c, IPeeky he, IMannequin[] row) { for (int i = 0; i < 7; i++) new Sitting(row[i], "studio_plinth_" + (i + 1), i == 6 ? 0.36f : 0f).To(1f); he?.Teleport(Studio.V(0.82f, -0.3f), Studio.Yaw); he?.SetPose("sit_down"); G.Player.SetView(ViewMode.Third); G.Player.Transform.position = Studio.V(2.1f, 1.35f); new Eye(c).Cut(Studio.V(1.95f, -1.15f, 0.95f), Studio.V(1.6f, 1.3f, 1.35f)); await c.Wait(3f); await c.Fade(1f, 0f); }

        // ---- B : the way. A minute, eleven metres, eyes on the floor
        static async Awaitable TheWay(StoryContext c, IPeeky he, Lead lead)
        {
            // he hears her and does not know from where. He cannot see. He never could, except through what he was recording
            var gaze = c.S.Point("gaze", Studio.C(9.5f, -4f, 1.7f), Quaternion.identity); c.Beside(lead.Go); he?.LookAt(gaze); Kit.Sfx(c, "lens_hunts", "lens_focus", lead.Face, 0.6f); await c.Wait(1.5f); gaze.position = Studio.House + Vector3.left * 4f; Kit.Sfx(c, "lens_hunts", "lens_focus", lead.Face, 0.6f, 0.92f); await c.Wait(1.6f); he?.LookAt(p()); await c.Wait(0.9f); static Transform p() => G.Player.Cam ? G.Player.Cam.transform : G.Player.Transform;

            int hall = c.LoopAt("applause_loop", Studio.House, 0.02f, 40f); c.Beside(b => b.Say("e7_danny_01")); await c.Wait(1.3f); lead.Leads = true; using var goal = c.Goal("wait", "lead_him"); int said = 0; bool chair = false, told = false; float rests = 0f; c.OnLeave(() => { if (told) G.UI?.Prompt(null); }); var fallen = G.World?.Prop("studio_1996_director_chair_1");
            void At(float way, int n, string line) { if (said == n && lead.Road.Way > way) { said++; c.Beside(b => b.Say(line)); } }
            while (!lead.Road.There)
            {
                G.Audio?.LoopParam(hall, 0.03f + 0.62f * lead.Road.Pull, 1f); if (said == 0 && lead.Road.Pulls > 0 && lead.Road.Pull > 0.6f) { said++; c.Beside(b => b.Say("e7_danny_06")); } At(lead.At(3.75f), 1, "e7_danny_07"); At(lead.At(4.65f), 2, "e7_danny_08");
                bool leads = Kit.Bot || GameInput.Move.sqrMagnitude > 0.06f || GameInput.Held(GameAction.Interact); rests = leads ? 0f : rests + c.Dt; if (!told && rests > 3f) { told = true; G.UI?.Prompt(StoryContext.T("e7_ui_02")); } else if (told && leads) { told = false; G.UI?.Prompt(null); }
                // the second time his hip takes a chair along that he could not know about
                if (!chair && fallen && he?.Transform && lead.Road.Pulls > 1 && Flat(he.Transform.position, fallen.transform.position) < 0.95f) { chair = true; c.Beside(b => Tips(b, fallen.transform, lead.ToHim)); } await c.Frame();
            }
            if (told) { told = false; G.UI?.Prompt(null); } c.Beside(async b => { for (float t = 0f; t < 2f; t += b.Dt) { G.Audio?.LoopParam(hall, 0.03f * (1f - t / 2f), 1f); await b.Frame(); } G.Audio?.StopLoop(hall, 0.1f); });
        }
        static float Flat(Vector3 a, Vector3 b) => Vector3.ProjectOnPlane(a - b, Vector3.up).magnitude;
        static async Awaitable Tips(StoryContext c, Transform chair, Vector3 way) { Kit.Sfx(c, "chair_scrape", "mannequin_scrape", chair.position, 0.5f, 0.8f); var axis = Vector3.Cross(Vector3.up, way.sqrMagnitude > 0.01f ? way.normalized : Vector3.forward); Vector3 foot = chair.position + way.normalized * 0.24f; float done = 0f; for (float t = 0f; t < 0.62f && chair; t += c.Dt) { float a = 88f * Mathf.Pow(Mathf.Clamp01(t / 0.6f), 2.4f); chair.RotateAround(foot, axis, a - done); done = a; await c.Frame(); } if (chair) c.Sfx("prop_drop", chair.position, 0.9f); }

        static async Awaitable HerPlace(StoryContext c, IPeeky he, Lead lead)
        {
            // his shoes come to stand in front of her plinth. The picture is fogged from inside
            lead.Leads = false; lead.Stand(Studio.V(0.98f, 1.06f), Studio.V(0.98f, 0.1f), Studio.V(0.66f, 0.18f, 0f)); await c.Wait(1.9f); var fog = new Breath(c); fog.Want = 1f; /* who says "you" looks up at him, and then at her whose place it is */ lead.Aim = lead.Face + Vector3.down * 0.12f; await c.Say("e7_danny_02", 0f, 1.6f); lead.Aim = Studio.V(0.1f, 0.06f, 1.55f);
            var bag = c.S.Point("bag", lead.Me + Vector3.up * 0.92f + Studio.L * 0.12f, Quaternion.identity); c.S.Place("nell", bag); c.OnLeave(() => c.S.Place("nell", null)); bool squeezed = await Kit.Press(c, "c2_04_ui_doll", 13f); if (squeezed) c.Sfx("toy_squeak", bag.position, 0.4f, 0.7f); c.S.Progress();
            // the one who does not press her hears her all the same. She has said it for thirty years without being asked
            await c.Say(squeezed ? "e7_doll_01" : "e7_nell_01"); c.Mute(0.85f, 0.1f); await c.Wait(Laugh); c.Mute(0f, 0.8f); await c.Say("e7_danny_03", 0f, 0.4f);
            lead.Rattle = 1f; c.Beside(async b => { while (lead.Rattle > 0f) { b.Sfx("mannequin_hand", lead.Hands, 0.2f + 0.12f * lead.Rattle, 1.25f + 0.1f * Mathf.Sin(b.Now * 7f)); await b.Wait(0.13f); } }); await c.Wait(3.2f);
            await Kit.Press(c, "e7_ui_01", 14f); c.S.Progress(); lead.Aim = Studio.V(0f, 0.05f, 1.86f); await c.Wait(1.1f); await c.Say("e7_danny_09", 0f, 0.9f); lead.Aim = lead.Joined + Studio.F * 0.05f; lead.Give = true; await c.Wait(0.5f); await c.Say("e7_danny_10", 0f, 0f); await c.Until(() => lead.Given, 3f);
            Kit.Sfx(c, "tock", "clap_single_1", lead.Joined, 0.85f, 0.7f); c.Caption("cap_tock", lead.Joined, 3f); lead.Rattle = 0f; lead.Give = false; if (he != null) he.EyesOn = false; await c.Wait(1.1f); fog.Want = 0f; c.Sfx("peeky_breath", lead.Face, 0.5f);
        }

        // ---- C : nobody minds. 100 s
        static async Awaitable NobodyMinds(StoryContext c, IPeeky he, Lead lead, IMannequin[] row)
        {
            // now one may look at him as long as one likes, and nothing happens
            lead.Free = true; lead.Aim = Studio.V(0.98f, 0.1f, 1.5f); lead.Step(Studio.V(2.35f, 1.3f), 2.6f); await c.Wait(7f);
            // he turns round and does not let go: the other hand comes, and then the first may leave
            Vector3 place = Studio.V(0.82f, -0.3f); he?.LeadTo(place); await c.Until(() => he?.Transform == null || Flat(he.Transform.position, place) < 0.16f, 2.5f); var ahead = c.S.Point("ahead", place + Studio.F * 6f + Vector3.up * 1.2f, Quaternion.identity); he?.LookAt(ahead); await c.Until(() => he?.Transform == null || Vector3.Angle(he.Transform.forward, Studio.F) < 95f, 4f); lead.Other = true; await c.Until(() => he?.Transform == null || Vector3.Angle(he.Transform.forward, Studio.F) < 12f, 4f); await c.Wait(0.9f);
            c.Sfx("cloth_move", place + Vector3.up, 0.8f); he?.SetPose("sit_down", 1.4f); lead.Aim = Studio.V(1f, 0.05f, 1.05f); await c.Wait(0.8f); Kit.Sfx(c, "sit_down_heavy", "peeky_step_soft", place, 0.7f, 0.8f); c.Mute(-1f, 2f); /* he sits. What he took away all night comes back, for the first time with him in the room */ await c.Wait(3.4f);

            // along the row, one scrape each
            for (int i = 5; i >= 0; i--) { string a = "studio_plinth_" + (i + 1); lead.Aim = Vector3.Lerp(lead.Aim, StoryContext.Up(a, 1f), i == 5 ? 0.75f : 0.9f); await c.Wait(i == 5 ? 0.7f : 0.45f); await new Sitting(row[i], a, 0f).Down(c, 0.62f, 0.7f); await c.Wait(0.4f); }
            // she is the only one who stays up, smiling, as she was told
            await c.Wait(0.8f); lead.Aim = Studio.V(0.1f, 0.1f, 1.8f); await c.Wait(2.6f); await c.Say("e7_danny_11", 0f, 4.2f); lead.Aim = Studio.V(0.4f, 0.2f, 1.2f); lead.SheSits = true; await new Sitting(row[6], "studio_plinth_7", 0.36f).Down(c, 0.95f, 0.34f, lead.Hers); await c.Wait(3.6f);
        }

        /// <summary>Our picture. He is small down there among all who sit, and only he still stands. And we.</summary>
        static async Awaitable OurPlace(StoryContext c, IPeeky he, Lead lead)
        {
            var p = G.Player; var t = p.Transform; Vector3 stands = Studio.V(2.35f, 1.3f); lead.Stop(); t.SetPositionAndRotation(DeathStage.Ground(stands), Quaternion.LookRotation(-Studio.F)); p.SetView(ViewMode.Third); c.Anim("idle", 0f); he?.LookAt(null); Vector3 Head() { var h = Kit.Bone(t, HumanBodyBones.Head); return h ? h.position : t.position + Vector3.up * 1.6f; }
            var eye = new Eye(c).Cut(Studio.V(1.95f, -1.15f, 2.7f), stands - Studio.F * 0.75f + Vector3.up * 1.05f); await c.Wait(2.6f); await eye.Sink(c, StoryContext.Pos("studio_center").y + 0.95f, () => Head() - Studio.F * 0.75f - Vector3.up * 0.3f, 2.4f); await c.Wait(1.4f);

            // it rings once. The call pushes us off his screen: the number is not zero, it is gone
            bool asked = c.Get("night_text", RoofText.Fine) != RoofText.Fine; var phone = c.S.Point("phone_ear", Head() + Vector3.up * -0.05f, Quaternion.identity); c.S.Place("mom", phone); c.OnLeave(() => c.S.Place("mom", null)); PlanLamps.Set("danny_phone", 0.8f); int rings = c.LoopAt("phone_ringtone_loop", t.position + Vector3.up, 0.6f, 20f); c.Anim("check_phone", 0.35f); await c.Wait(0.5f); c.Live(false); await c.Wait(0.75f); G.Audio?.StopLoop(rings, 0.03f);
            c.Anim("phone_ear", 0.4f); PlanLamps.Set("danny_phone", 0.25f); await c.Wait(0.5f); await c.Say("e7_mom_02", 0f, 0.7f); if (asked) { await c.Say("e7_mom_06", 0f, 0.3f); await c.Say("e7_danny_16", 0f, 1.6f); } else { await c.Say("e7_danny_13", 0f, 0.5f); await c.Say("e7_mom_03", 0f, 0.8f); await c.Say("e7_danny_14", 0f, 1.6f); }
            c.Sfx("phone_hangup", phone.position, 0.4f); PlanLamps.Set("danny_phone", 0f); c.Anim("idle", 0.5f); await c.Wait(1.2f);

            // first the lamps, one after another. Then there is only what he carries
            c.Beside(async b => { foreach (var id in new[] { "st_window", "st_plinth_8", "st_back", "st_one" }) { b.Sfx("lamp_off", Studio.C(0f, 3f, 2.8f), 0.5f); PlanLamps.Set(id, 0f); await b.Wait(2f); } }); var follow = c.BesideUntil(b => eye.Follow(b, () => Head() - Vector3.up * 0.35f, 1.6f)); bool brought = c.Get(Ch5.Borrowed, "") != ""; var candle = G.World?.Prop("candle_door");
            await Goes(c, t, 1.15f, Studio.Candle + new Vector3(0.1f, 0f, 0.55f)); await Kit.Turn(c, t, Studio.Candle, 200f, 1f);
            if (brought) { Kit.Act(c, "pick_up", "crouch_idle", 0.3f); await c.Wait(0.7f); if (candle) p.Carry(candle); c.Sfx("item_pick", Studio.Candle, 0.4f); PlanLamps.Set("candle_hand", 1f); await c.Wait(0.8f); c.Anim("idle", 0.4f); await c.Say("e7_danny_17", 0f, 0.8f); } else { p.FlashlightAvailable = true; p.Flashlight = true; await c.Wait(1.6f); }
            // it passes over seven faces. Whoever stands at the window with a flower in his pocket puts it down there
            string flower = c.Get(Ch3.Daffodil, ""); Vector3 window = Studio.C(0.35f, 4.15f); await Goes(c, t, 1.05f, Studio.C(2.7f, -3f), Studio.C(3.05f, -0.9f), Studio.C(2.75f, 1.2f), Studio.C(1.9f, 3.3f), window);
            if (flower == "held") { await Kit.Turn(c, t, Studio.Sill, 200f, 1f); Kit.Act(c, "pick_up_low", "pick_up", 0.3f); await c.Wait(0.8f); c.Set(Ch3.Daffodil, "laid"); Kit.Thing(c, "daffodil_dry", Studio.Sill, 12f, "daffodil"); c.Sfx("put_down", Studio.Sill, 0.3f); await c.Wait(0.9f); } else if (flower == "laid") { await Kit.Turn(c, t, Studio.Sill, 200f, 1f); await c.Wait(1.4f); }
            await Goes(c, t, 1.05f, Studio.C(-2.4f, 3.7f), Studio.C(-3.2f, 2.4f), Studio.C(-3.2f, -2.4f)); G.World?.Door("d_studio")?.Open(1.2f); Vector3 door = StoryContext.Pos("studio_door"); c.Beside(b => Kit.Notes(b, door + Vector3.up * 1.5f, 3, "box", null, 0.3f)); await Goes(c, t, 1.05f, door + new Vector3(-0.15f, 0f, 1f), door + new Vector3(0f, 0f, -1.4f), door + new Vector3(-0.6f, 0f, -3.2f));
            PlanLamps.Sink(c, "candle_hand", 1f, 0f, 1.6f); if (!brought) p.Flashlight = false; follow.Dispose(); Kit.Unseen(c); if (candle) G.World?.Despawn("candle_door"); await c.Wait(3.4f);
            // somebody makes himself comfortable. It is where we are
            c.Sfx("mannequin_scrape", eye.At + eye.T.right * 0.5f + Vector3.down * 0.5f, 0.5f, 0.9f); await c.Wait(2.1f); c.Sfx("jingle_box_4", Studio.C(-4f, -2f, 1.8f), 0.55f); await c.Wait(4.2f); await c.Fade(1f, 1.8f);

            // under the names: a hall nobody sits in, and from far up the shaft what a stubborn mother says who has broken a door. So he got out
            c.Hush(); Kit.Under("amb_studio", 0.45f); var shaft = G.Layout != null && G.Layout.Has("lift_b_door") ? StoryContext.Up("lift_b_door", 9f) : door; if (StoryContext.Has("e7_mom_07")) Kit.Later(6f, () => { var up = new GameObject("shaft"); up.transform.position = shaft; float s = G.Audio?.Say("e7_mom_07", up.transform) ?? 0f; if (s <= 0f && G.Lines != null) G.UI?.Subtitle(G.Lines.Get("e7_mom_07").Speaker, StoryContext.T("e7_mom_07"), 2f); /* whoever speaks brings his own subtitle */ UnityEngine.Object.Destroy(up, 6f); }); Kit.Later(18f, () => { Kit.Hush(6f); G.Audio?.Music(MusicState.EndingWarm, 6f); });
        }
        /// <summary>Through several points without stopping at any of them: who carries a flame does not turn on his heel.</summary>
        static async Awaitable Goes(StoryContext c, Transform body, float speed, params Vector3[] road)
        {
            c.Anim("walk", 0.3f); float v = 0f, step = 0f; int i = 0; for (float t = 0f; i < road.Length && t < 40f; t += c.Dt)
            {
                var d = Vector3.ProjectOnPlane(road[i] - body.position, Vector3.up); bool last = i == road.Length - 1; if (d.magnitude < (last ? 0.07f : 0.5f)) { i++; continue; } v = Mathf.MoveTowards(v, last ? Mathf.Min(speed, Mathf.Sqrt(2f * 1.8f * d.magnitude) + 0.1f) : speed, c.Dt * 2.4f); body.rotation = Quaternion.RotateTowards(body.rotation, Quaternion.LookRotation(d), 170f * c.Dt);
                var at = body.position + (last && d.magnitude < 0.6f ? d.normalized : Vector3.Slerp(body.forward, d.normalized, 0.4f)) * Mathf.Min(d.magnitude, v * c.Dt); at.y = Mathf.MoveTowards(body.position.y, DeathStage.Ground(at).y, c.Dt * 0.8f); body.position = at; if ((step += v * c.Dt) > 0.68f) { step = 0f; c.Sfx("foot_wood", at, 0.4f); } await c.Frame();
            }
            c.Anim("idle", 0.35f);
        }

        /// <summary>First person, backwards, a hand in the hand. Everything he does is half a beat late.</summary>
        sealed class Lead
        {
            const float Tall = 1.66f, Arm = 1.02f; readonly StoryContext c; readonly IPeeky he; readonly IPlayer p = G.Player; readonly List<Vector3> way = new(); readonly List<float> sum = new(); readonly DeathHands rack; readonly Limb mine, his, hisOther; public readonly Limb Hers; readonly Transform eye; readonly float start, floor; float yaw, pitch, side, up, bob, given, sits, other, tellIn, steps, stepFor; Vector3 me, from, to, held, gaze, lag; bool own; IDisposable runs;
            public readonly LeadingHim Road; public bool Leads, Free, Give, Other, SheSits; public float Rattle; public Vector3 Aim; Vector3? stand, him;
            public bool Given => given > 0.985f; public Vector3 Me => me; public Vector3 Face => he?.Transform ? he.Transform.position + Vector3.up * 2.1f : me + Vector3.up * 2f; public Vector3 ToHim { get { var d = Vector3.ProjectOnPlane((he?.Transform ? he.Transform.position : me + p.Transform.forward) - me, Vector3.up); return d.sqrMagnitude > 0.01f ? d.normalized : p.Transform.forward; } } public Vector3 Hands => held; /** metres of the way as it was measured, wherever he stood when it began: the cable is the first thing that lies where it lies */ public float At(float metres) => metres + sum[2] - start - 1.36f;
            /** where her hand waits */ static Vector3 Up => Studio.V(0.42f, 0.2f, 1.13f); static Vector3 Low => Studio.V(0.66f, 0.2f, 0.64f); public Vector3 Joined => Vector3.Lerp(Up, Low, Mathf.SmoothStep(0f, 1f, sits));
            public Lead(StoryContext c, IPeeky he, IMannequin she)
            {
                this.c = c; this.he = he; me = p.Transform.position; floor = StoryContext.Pos("studio_center").y; var h = he?.Transform ? he.Transform.position : Studio.V(0.95f, 0f); foreach (var q in new[] { h, me, Studio.C(1.55f, 0.7f), Studio.C(-0.3f, 1.3f), Studio.C(-1.9f, 0.6f), Studio.C(-2.2f, -0.9f), Studio.C(-0.9f, -1.1f), Studio.C(0.6f, -0.65f), Studio.C(2.2f, -0.5f), Studio.V(1.55f, 1.1f) }) { sum.Add(way.Count == 0 ? 0f : sum[^1] + Flat(way[^1], q)); way.Add(new Vector3(q.x, floor, q.z)); }
                start = sum[1]; Road = new LeadingHim(sum[^1] - start, At(2.2f), At(8.3f)); Platform();
                rack = Kit.Rack(c); var arms = p.Cam ? p.Cam.transform.Find("Arms") : null; mine = arms ? rack.Add(arms, false, DeathStage.Asset("Danny_FP")) : new Limb(null, false, null, false); var b = he?.Transform; his = b ? rack.Add(b, true, DeathStage.Asset("Peeky")) : new Limb(null, true, null, false); hisOther = b ? rack.Add(b, false, DeathStage.Asset("Peeky")) : new Limb(null, false, null, false); Hers = she?.Transform ? rack.Add(she.Transform, false, DeathStage.Asset("Contestant_7"), true) : new Limb(null, false, null, false); his.Lag = 0.14f; hisOther.Lag = 0.3f; Hers.Tremor = 0f; Hers.Lag = 0.05f; mine.Lag = 0.06f;
                var cam = p.Cam ? p.Cam.transform : p.Transform; gaze = cam.position + cam.forward; eye = c.Shot(cam.position, gaze, 0.5f, 0f); yaw = 0f; if (he != null) { he.State = PeekyState.Display; he.Lethal = false; he.EyesOn = true; he.Attention = 0.15f; he.SetPose("hold_hand_walk", 0.4f); he.LeadTo(h); } Kit.Act(c, "walk_back_hand", "hold_hand_walk");
            }
            /// <summary>Somebody stood here with a camera, a hand higher than the rest. Two edges with white tape.</summary>
            void Platform()
            {
                Vector3 at = Studio.C(-2.05f, -0.15f); const float H = 0.13f, W = 1.75f, D = 1.1f; Kit.Plank(c, "camera_riser", at + Vector3.up * H * 0.5f, new Vector3(W, H, D), new Color(0.045f, 0.043f, 0.045f), 0.12f); for (int i = -1; i <= 1; i += 2) Kit.Plank(c, "riser_tape", at + new Vector3(0f, H + 0.0015f, i * (D * 0.5f - 0.03f)), new Vector3(W, 0.003f, 0.05f), new Color(0.62f, 0.6f, 0.55f), 0.15f); Kit.Floor(c, at + Vector3.up * H, new Vector3(W, H, D));
            }
            Vector3 Along(float s) { s = Mathf.Clamp(s, 0f, sum[^1]); int i = 1; while (i < sum.Count - 1 && sum[i] < s) i++; float k = Mathf.InverseLerp(sum[i - 1], sum[i], s); Vector3 a = way[i - 1], b = way[i], p0 = way[Mathf.Max(0, i - 2)], p1 = way[Mathf.Min(way.Count - 1, i + 1)]; float k2 = k * k, k3 = k2 * k; return i == 1 ? Vector3.Lerp(a, b, k) : 0.5f * (2f * a + (b - p0) * k + (2f * p0 - 5f * a + 4f * b - p1) * k2 + (3f * a - p0 - 3f * b + p1) * k3); }
            /// <summary>The end of the way: he beside her plinth, the other in front of it, and what one sees of that with the eyes down.</summary>
            public void Stand(Vector3 mineAt, Vector3 hisAt, Vector3 look) { stand = mineAt; him = hisAt; from = me; to = mineAt; stepFor = 1.5f; steps = 0f; Aim = look; own = true; c.Anim("idle", 0.6f); }
            public void Step(Vector3 there, float seconds) { from = me; to = there; steps = 0f; stepFor = seconds; stand = there; }
            public void Stop() { runs?.Dispose(); runs = null; }
            public async Awaitable Go(StoryContext b) { runs?.Dispose(); runs = b.BesideUntil(async x => { while (true) { Frame(x); await x.Frame(); } }); await b.Frame(); }

            void Frame(StoryContext b)
            {
                float dt = b.Dt; bool holds = Kit.Bot || GameInput.Move.sqrMagnitude > 0.06f || GameInput.Held(GameAction.Interact); if (Leads) Road.Tick(holds, dt); float pull = Road.Pull; Vector3 seats = Vector3.ProjectOnPlane(Studio.House - me, Vector3.up).normalized;
                // the body
                Vector3 was = me; if (stand != null) { steps += dt; me = Vector3.Lerp(from, to, Mathf.SmoothStep(0f, 1f, steps / stepFor)); } else me = Along(start + Road.Way) + seats * (0.35f * pull); float moved = Flat(me, was); me.y = Mathf.Lerp(was.y, DeathStage.Ground(new Vector3(me.x, was.y, me.z)).y, 1f - Mathf.Exp(-dt * 11f)); var face = ToHim; p.Transform.SetPositionAndRotation(me, Quaternion.RotateTowards(p.Transform.rotation, Quaternion.LookRotation(face), 150f * dt));
                float beat = bob; bob += moved / 0.54f; if (Mathf.Floor(bob) != Mathf.Floor(beat)) b.Sfx("foot_wood", me, 0.3f);
                // he comes after, half a beat late, exactly where Danny has gone. Only when they clap he wants to go somewhere else
                if ((tellIn -= dt) <= 0f && he?.Transform && !Free) { tellIn = 0.16f; Vector3 goal = him ?? Along(start + Road.Way - Arm - 0.2f) + seats * (0.85f * pull); float far = Flat(he.Transform.position, goal); if (far > 0.13f) { he.SpeedScale = far > 0.7f ? 1f : 0.62f; he.LeadTo(goal); } else if (him != null && Give == false && !Given) { var her = b.S.Point("her", Studio.V(0f, 0.1f, 1.5f), Quaternion.identity); he.LookAt(her); } }
                // eyes on the floor. Whoever turns his head turns it a little; later as far as he likes
                Vector2 d = GameInput.LookDelta(Mathf.Min(Time.unscaledDeltaTime, 0.05f)) * (Free ? 1f : 0.5f); side = Mathf.Clamp(side + d.x, Free ? -95f : -24f, Free ? 95f : 24f); up = Mathf.Clamp(up + d.y, Free ? -48f : -10f, Free ? 40f : 15f); if (Free && d.sqrMagnitude < 1e-5f && Mathf.Abs(side) < 7f && Mathf.Abs(up) < 7f) { side = Mathf.MoveTowards(side, 0f, dt * 3f); up = Mathf.MoveTowards(up, 0f, dt * 3f); }
                float sway = Mathf.Sin(bob * Mathf.PI) * 0.012f, dip = -Mathf.Abs(Mathf.Sin(bob * Mathf.PI)) * 0.02f; Vector3 at = me + Vector3.up * (Tall + dip) + face * 0.07f + Vector3.Cross(Vector3.up, face) * sway, want = own ? Aim : at + face * 0.72f + Vector3.down * 0.86f + seats * (0.14f * pull); gaze = Vector3.Lerp(gaze, want, 1f - Mathf.Exp(-dt * (!own ? 3.2f : Free && Mathf.Abs(side) + Mathf.Abs(up) > 10f ? 0.2f : 1.7f))); var q = Quaternion.LookRotation(gaze - at).eulerAngles; float py = Mathf.DeltaAngle(0f, q.x); eye.SetPositionAndRotation(at, Quaternion.Euler(Mathf.Clamp(py - up, -70f, 78f), q.y + side, 0f));
                // the hands: his chipped fingers close round Danny's and leave the bandage alone
                Vector3 middle = at + face * 0.5f + Vector3.down * 0.62f + seats * (0.12f * pull) - Vector3.Cross(Vector3.up, face) * 0.05f; if (Rattle > 0f) { float n = b.Now; middle += new Vector3(Mathf.Sin(n * 81f), Mathf.Sin(n * 97f + 1f), Mathf.Sin(n * 73f + 2f)) * (0.0045f * Rattle); }
                given = Mathf.MoveTowards(given, Give ? 1f : given, dt / 1.7f); float k = Mathf.SmoothStep(0f, 1f, given); held = Vector3.Lerp(middle, Joined, k); sits = Mathf.MoveTowards(sits, SheSits ? 1f : 0f, dt / 0.95f); other = Mathf.MoveTowards(other, Other ? 1f : 0f, dt / 0.8f);
                Vector3 toMe = Vector3.Slerp(-face, -Studio.F, k), out1 = held - toMe * 0.13f; /* his arm may be too short by a hand when he lags: then Danny reaches to where it really is, they never let go of each other */ Vector3 late = his.Ok && other < 0.01f && k < 0.02f ? Vector3.ClampMagnitude(his.Hand.position - (out1 + Vector3.up * 0.035f), 0.24f) : Vector3.zero; lag = Vector3.Lerp(lag, late, 1f - Mathf.Exp(-dt * 14f)); if (Given) mine.Let(); else mine.At(held + lag - face * 0.115f + Vector3.down * 0.012f, face + Vector3.up * 0.1f, Vector3.down - face * 0.15f, 0.34f);
                if (other < 0.99f) his.At(out1 + Vector3.up * 0.035f, toMe + Vector3.down * 0.15f, Vector3.up, 0.42f); else his.Let(); if (other > 0.01f) hisOther.At(Joined + Studio.F * 0.13f + Vector3.up * 0.03f, -Studio.F + Vector3.down * 0.05f, Vector3.up, 0.4f);
                if (k > 0.02f) { Vector3 w = Joined - Studio.F * 0.12f + Vector3.up * -0.02f; Hers.At(Vector3.Lerp(w - Studio.F * 0.14f + Vector3.up * 0.05f, w, k), Studio.F + Vector3.down * 0.1f, Vector3.down + Studio.L * 0.3f, 0.18f); }
            }
        }

        /// <summary>The breath of somebody who stands behind the glass he looks through.</summary>
        sealed class Breath
        {
            public float Want; float now;
            public Breath(StoryContext c)
            {
                var s = new Slate(c, "breath"); var mist = Slate.Drawn(s.Root, 0f, 0f, 0f, 0f, (p, w, h) =>
                {
                    for (int n = 0; n < 32; n++) { float g = n / 31f, i = g * 8f; p.fillColor = new Color(0.60f, 0.62f, 0.60f, 0.031f); p.BeginPath(); p.MoveTo(Vector2.zero); p.LineTo(new Vector2(w, 0f)); p.LineTo(new Vector2(w, h)); p.LineTo(new Vector2(0f, h)); p.ClosePath(); Slate.Oval(p, w * (0.5f + 0.03f * Mathf.Sin(i * 1.7f)), h * (0.56f - 0.02f * i), w * Mathf.Lerp(0.6f, 0.16f, g), h * Mathf.Lerp(0.66f, 0.2f, g), 0.06f * Mathf.Sin(i * 2.3f)); p.Fill(UnityEngine.UIElements.FillRule.OddEven); }
                    p.strokeColor = new Color(0.04f, 0.045f, 0.045f, 0.16f); p.lineCap = UnityEngine.UIElements.LineCap.Round; for (int i = 0; i < 5; i++) { float x = w * (0.09f + 0.21f * i + 0.04f * Mathf.Sin(i * 5f)), y = h * (0.12f + 0.09f * (i * 3 % 4)); p.lineWidth = 5f + i % 3 * 3f; p.BeginPath(); p.MoveTo(new Vector2(x, y)); p.BezierCurveTo(new Vector2(x + 7f, y + 60f), new Vector2(x - 8f, y + 130f), new Vector2(x + 3f, y + 170f + 40f * (i % 3))); p.Stroke(); } // where it has run together
                }); mist.style.opacity = 0f; c.Beside(async b => { while (true) { now = Mathf.MoveTowards(now, Want, b.Dt / (Want > now ? 3.2f : 2.4f)); mist.style.opacity = now * (0.86f + 0.14f * Mathf.Sin(b.Now * 1.45f)); await b.Frame(); } });
            }
        }

        /// <summary>One who has stood for thirty years sits down on the edge of his plinth. Made of the pose for a chair: he is let down to the height of the edge, the soles stay on the floor, the hands lie on the knees.</summary>
        sealed class Sitting
        {
            readonly Transform root; readonly Transform[] bones; readonly Vector3[] p0, p1; readonly Quaternion[] r0, r1; readonly Vector3 at0, at1; readonly Quaternion q0, q1; readonly Vector3 seat;
            /// <param name="left">so far from the middle of the edge, to the side of the left hand</param>
            public Sitting(IMannequin m, string plinth, float left)
            {
                root = m?.Transform; if (!root) return; m.State = MannequinState.Prop; var a = StoryContext.At(plinth); Vector3 front = a.Forward, side = a.Rot * Vector3.left; float floor = a.Pos.y; bones = root.GetComponentsInChildren<Transform>(true); int n = bones.Length; p0 = new Vector3[n]; p1 = new Vector3[n]; r0 = new Quaternion[n]; r1 = new Quaternion[n]; Keep(p0, r0); at0 = root.position; q0 = root.rotation; seat = Studio.Top(plinth) + front * 0.33f + side * left;
                m.SetPose("sit"); root.rotation = Quaternion.LookRotation(front); if (DeathStage.Find(root, "Hips") is { } hips) { var d = seat + Vector3.up * 0.105f - hips.position; root.position += d; Limb2("Left", -1f); Limb2("Right", 1f); } at1 = root.position; q1 = root.rotation; Keep(p1, r1); To(0f);
                void Limb2(string s, float o)
                {
                    Transform B(string x) => DeathStage.Find(root, s + x); var right = Vector3.Cross(Vector3.up, front); if (!(B("UpperLeg") is { } u && B("LowerLeg") is { } l && B("Foot") is { } f)) return; Fold(u, l, f, new Vector3(u.position.x, floor + 0.092f, u.position.z) + front * 0.53f + right * (o * 0.035f), front * 0.5f + Vector3.up);
                    if (B("UpperArm") is { } ua && B("LowerArm") is { } la && B("Hand") is { } ha) Fold(ua, la, ha, l.position + Vector3.up * 0.085f - front * 0.09f - right * (o * 0.03f), right * o - Vector3.up * 0.5f - front * 0.4f);
                }
            }
            static void Fold(Transform a, Transform b, Transform c, Vector3 to, Vector3 pole)
            {
                var keep = c.rotation; float x = Vector3.Distance(a.position, b.position), y = Vector3.Distance(b.position, c.position); var d = to - a.position; float r = Mathf.Clamp(d.magnitude, Mathf.Abs(x - y) + 0.01f, (x + y) * 0.998f); var n = d.normalized; to = a.position + n * r; float along = (x * x - y * y + r * r) / (2f * r), h = Mathf.Sqrt(Mathf.Max(0f, x * x - along * along)); var knee = a.position + n * along + Vector3.ProjectOnPlane(pole, n).normalized * h;
                a.rotation = Quaternion.FromToRotation(b.position - a.position, knee - a.position) * a.rotation; b.rotation = Quaternion.FromToRotation(c.position - b.position, to - b.position) * b.rotation; c.rotation = keep;
            }
            void Keep(Vector3[] p, Quaternion[] r) { for (int i = 1; i < bones.Length; i++) { p[i] = bones[i].localPosition; r[i] = bones[i].localRotation; } }
            public void To(float k) { if (!root) return; root.SetPositionAndRotation(Vector3.Lerp(at0, at1, k), Quaternion.Slerp(q0, q1, k)); for (int i = 1; i < bones.Length; i++) if (bones[i]) { bones[i].localPosition = Vector3.Lerp(p0[i], p1[i], k); bones[i].localRotation = Quaternion.Slerp(r0[i], r1[i], k); } }
            /// <summary>Not like a person: in small pieces, as something moves that was never meant to bend there.</summary>
            public async Awaitable Down(StoryContext c, float seconds, float loud, Limb arm = null)
            {
                if (!root) return; c.Sfx("mannequin_scrape", seat, loud, loud < 0.5f ? 1.2f : 1f); for (float t = 0f; t < seconds; t += c.Dt) { float k = t / seconds, s = Mathf.Floor(k * 9f) / 9f; To(Mathf.SmoothStep(0f, 1f, Mathf.Lerp(k, s, 0.7f))); arm?.Learn(); await c.Frame(); } To(1f); arm?.Learn(); c.Sfx("mannequin_hand", seat, loud * 0.6f);
            }
        }
    }
}
