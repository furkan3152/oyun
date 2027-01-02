using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace OneWatching
{
    /// <summary>Chapter 1, "Recording". The last day of a mall, and a man talking to three people. Every toy here is a rule of the night, taught in daylight.</summary>
    public sealed partial class Ch1 : Chapter
    {
        public override string Id => "ch1"; public override int Order => 1;
        const string Bits = "bits"; const float OpenFor = 14f * 60f, LastCall = 32f;
        public override IEnumerable<Beat> Beats()
        {
            yield return new Beat { Id = "c1.01_intro_takes", Checkpoint = true, Setup = c => Day(c, "spawn_main"), Run = Intro };
            yield return new Beat { Id = "c1.02_mascot_selfie", Setup = c => Day(c, "peeky_selfie"), Run = Selfie, End = c => c.Set("peeky_star", true), Assume = c => c.Set("peeky_star", true) };
            yield return new Beat { Id = "c1.21_ready_or_not", Checkpoint = true, Setup = ReadySetup, Run = Ready, End = c => { FamilyGone(); c.Next ??= FirstOpenBit(c); } };
            yield return new Beat { Id = "c1.03_giant_burger", Checkpoint = true, Setup = c => Day(c, "food_counter"), Run = Burger, End = c => BitDone(c, 0) };
            yield return new Beat { Id = "c1.04_mannequin_contest", Checkpoint = true, Setup = c => Day(c, "bellamys_door"), Run = Contest, End = c => BitDone(c, 1) };
            yield return new Beat { Id = "c1.05_free_play", Checkpoint = true, Setup = c => Day(c, "arcade_center"), Run = FreePlay, End = c => BitDone(c, 2) };
            yield return new Beat { Id = "c1.06_glass_floor", Checkpoint = true, Setup = c => Day(c, "atrium_center"), Run = GlassFloor, End = c => BitDone(c, 3) };
            yield return new Beat { Id = "c1.07_dinners_ready", Checkpoint = true, Setup = DinnerSetup, Run = Dinner, End = c => c.Set("mom_called", true), Assume = c => c.Set("mom_called", true) }; yield return SupperScene.Beat;
            yield return new Beat { Id = "c1.08_closing_time", Checkpoint = true, Setup = ClosingSetup, Run = Closing, End = c => { G.Enemies?.SetCrowd("none"); G.Enemies?.Despawn("guard"); Shut(c); }, Assume = c => { if (G.Game != null && G.Game.ItemCount("photo_strip") == 0) G.Game.AddItem("photo_strip"); } };
            yield return new Beat { Id = "c1.09_mall_is_yours", Checkpoint = true, Setup = c => Night(c, "photo_booth", 3), Run = Yours, End = c => { if (c.Get(Camp, "") == "") MakeCamp(c, "sofa"); }, Assume = c => { if (c.Get(Camp, "") == "") c.Set(Camp, "sofa"); } };
            yield return new Beat { Id = "c1.10_scooter_run", Setup = c => Night(c, "scooter_start", 300), Run = Scooter, End = c => c.Viewers(912) };
            yield return new Beat { Id = "c1.11_whos_filming", Checkpoint = true, Setup = c => Night(c, "gallery_s", 912), Run = WhosFilming };
            yield return new Beat { Id = "c1.12_eighty_four_percent", Setup = c => Night(c, "atrium_center", 940), Run = EightyFour, End = c => { AfterTheLights(c); G.UI?.Hud(true); } };
        }

        // ---- the open mall
        static void Day(StoryContext c, string at, string crowd = "mall_day", MusicState music = MusicState.MallDay)
        {
            c.Stage(new Stage { At = at, View = ViewMode.Third, Light = LightPreset.Open, Music = music, Crowd = crowd, Doors = DoorPlan.Day, Rec = true, Flashlight = false, Viewers = 3 }); string beat = c.S.Beat.Prefix; c.Allow(hide: beat is "c1.07" or "c1.21");
            TurnStatue(false); BagOnHisBack(c); LapCones.Lie(c); if (beat != "c1.07") { G.World?.Despawn("door_chain"); G.World?.Despawn("chain_tag"); }
            Mascot(true); Window(c); PeekysStar(c); DannysStar(c); TheCap(c); LostAndFound(c); if (beat is not ("c1.01" or "c1.02" or "c1.07")) { Waddle(c); TapeSquare(c, SquareAt, 0f); } if (beat is not ("c1.01" or "c1.02")) { Passing(c); if (beat != "c1.21") Upstairs(c); }
            SupperScene.MainDoors(c); if (c.NG) SecondSteps(c); if (!c.Get("opened", false)) { c.Set("opened", true); c.Set("closes_at", (G.Game?.RunTime ?? 0f) + OpenFor); }
        }
        /// <summary>He spends the day next to his own statue.</summary>
        static void Mascot(bool day)
        {
            var p = G.Enemies?.Peeky; if (p == null) return; if (!day) { G.World?.Despawn("star_peeky"); if (p.Visible) p.Vanish(); return; }
            if (p.Visible) return; p.Appear(PeekysPost, StoryContext.At("peeky_statue").Yaw, PeekyState.Perform); p.Tame = true; p.EyesOn = false; p.Smile = 0.2f; // jaw closed, light off
        }

        /// <summary>Second playthrough: somebody walks half a step behind him, all day.</summary>
        static void SecondSteps(StoryContext c) => c.Beside(async b =>
        {
            Vector3 last = b.Me; float gone = 0f; while (true) { await b.Frame(); var d = b.Me - last; last = b.Me; d.y = 0; if (d.magnitude > 1f) continue; gone += d.magnitude; if (gone < 0.78f) continue; gone = 0f; Vector3 back = b.Me - d.normalized * 2.4f; await b.Wait(0.23f); b.Sfx("foot_terrazzo", back, 0.3f, 0.86f); }
        });

        // ---- choosing what to film next
        static readonly (string beat, string anchor, string prompt, string objective)[] bits =
        {
            ("c1.03_giant_burger", "food_counter", "story_ui_order", "c1_03_ui_01"), ("c1.04_mannequin_contest", "bellamys_window_r", "story_ui_stare", "c1_04_ui_01"), ("c1.05_free_play", "arcade_cabinet", "story_ui_cabinet", "c1_05_ui_01"), ("c1.06_glass_floor", "atrium_glass", "story_ui_glass", "c1_06_ui_01"),
        };
        static int Count(int mask) { int n = 0; for (int i = 0; i < 4; i++) n += mask >> i & 1; return n; }
        static void BitDone(StoryContext c, int bit) { c.Set(Bits, c.Get(Bits, 0) | 1 << bit); c.Next ??= Count(c.Get(Bits, 0)) >= 2 ? "c1.07_dinners_ready" : FirstOpenBit(c); }
        static string FirstOpenBit(StoryContext c) { int m = c.Get(Bits, 0); if (Count(m) < 2) for (int i = 0; i < bits.Length; i++) if ((m >> i & 1) == 0) return bits[i].beat; return "c1.07_dinners_ready"; }
        static float TimeLeft(StoryContext c) => c.Get("closes_at", float.MaxValue) - (G.Game?.RunTime ?? 0f);

        /// <summary>The end of every daytime scene: he looks for the next thing. Two are enough, a third and fourth are there for whoever wants them.</summary>
        static async Awaitable PickNext(StoryContext c, int justDone = -1)
        {
            int mask = c.Get(Bits, 0); if (justDone >= 0) c.Set(Bits, mask |= 1 << justDone); int have = Count(mask); if (have == 4 || c.Speedrun && have >= 2) { c.Next = "c1.07_dinners_ready"; return; }
            int chosen = -1; bool free = have >= 2; float wait = free ? LastCall : Mathf.Max(20f, TimeLeft(c)); string head = have == 0 ? "c1_bits_ui_01" : "c1_bits_ui_02";
            if (!free) { c.Objective(head); c.Tasks(Enumerable.Range(0, 4).Where(i => (mask >> i & 1) == 0).Select(i => ("bit" + i, bits[i].objective, false)).ToArray()); }
            int first = -1; for (int i = 0; i < 4; i++) { if ((mask >> i & 1) != 0) continue; int k = i; if (first < 0) first = i; c.Spot("bit" + i, Point(i), bits[i].prompt, _ => chosen = k, 0f, 2.6f); }
            if (have == 1) { var two = Enumerable.Range(0, 4).Where(i => (mask >> i & 1) == 0).OrderBy(i => (i * 5 + justDone) % 7).Take(2).ToArray(); c.Vote("tw_q_dare", two.Select(i => bits[i].objective).ToArray(), (b, w) => { if (chosen < 0) b.Objective(head, bits[two[w]].anchor); }); } // the mark goes there. He goes where he likes
            using (free ? c.Goal("wait", "last_call") : c.Goal("interact", "bit" + first, Point(first), 2.6f)) { float open = c.Now, still = 0f; Vector3 stood = c.Me; await c.Until(() => { if ((c.Me - stood).sqrMagnitude > .09f) { stood = c.Me; still = 0f; } else still += c.Dt; return chosen >= 0 || free && c.Now - open > 12f && still > 6f; }, wait); } // whoever stands about has had enough of the afternoon; whoever is on his way to something has time
            if (chosen < 0 && !free) await c.Say("c1_bits_danny_01"); if (!free) c.Done(); c.Next = chosen >= 0 ? bits[chosen].beat : "c1.07_dinners_ready";
        }
        /// <summary>Where a hand would go: the counter, the shop window from outside, the cabinet, the plaque.</summary>
        static Vector3 Point(int i) { var a = StoryContext.At(bits[i].anchor); return i == 1 ? a.Pos + a.Forward * 1.9f + Vector3.up * 1.2f : i == 3 ? a.Pos + a.Forward * 0.2f + Vector3.up * 0.7f : a.Pos + Vector3.up * 1.05f + a.Forward * -0.35f; }

        /// <summary>Waits for [Film]. He stage-whispers once, and in the end he does it himself.</summary>
        /// <returns>whether the player started it without being told</returns>
        static async Awaitable<bool> Press(StoryContext c, float cueAfter = 11f, float giveUp = 26f)
        {
            G.UI?.Prompt("[" + GameInput.Label(GameAction.Film) + "] " + StoryContext.T("c1_01_ui_03"));
            try { if (await c.FilmPress(cueAfter)) return true; if (!c.S.Speaking) c.SayOver("c1_01_danny_15"); await c.FilmPress(giveUp); return false; }
            finally { G.UI?.Prompt(null); }
        }

        // ---- c1.01 : three takes and four seconds of black
        static async Awaitable Intro(StoryContext c)
        {
            if (c.Speedrun) { await IntroBrief(c); return; }
            if (!c.Loading) { await c.Fade(1f, 0f); if (G.UI != null) await G.UI.Title("", StoryContext.T("story_ui_ch1"), 3f, c.Token); await c.Fade(0f, 1.4f); }
            c.Record("c1.01"); c.Objective("c1_01_ui_01", "atrium_center", "c1_01_ui_02"); c.ChatAt((3f, "c1_01_chat_01"), (8.5f, "c1_01_chat_02")); c.Glance(StoryContext.Up("peeky_statue", 2f), 0.25f, 2.2f); Signs(c);
            await c.Go("atrium_center", 2f); c.Chat("c1_01_chat_03"); await c.Wait(0.6f);
            var mark = StoryContext.At("atrium_center"); float yaw = mark.Yaw + 180f; Quaternion facing = Quaternion.Euler(0, yaw, 0); Vector3 lens = mark.Pos + facing * new Vector3(0.35f, 0f, 1.7f); bool eager = true;
            using (c.Freeze("intro"))
            {
                await c.Stroll(mark.Pos); G.Player?.Teleport(mark.Pos, yaw); c.Held(mark.Pos, yaw, 1.1f); c.Rec(false); await c.Wait(1.2f);

                // take one: the audience. It looks him up and down, and goes
                eager &= await Press(c); Take(c, "c1_01_ui_04"); await c.Wait(0.5f); var boy = Boy(c, lens + facing * new Vector3(-6.5f, 0, 0.4f), yaw + 90f); c.Beside(b => b.Walk(boy, lens, 1.9f));
                await c.Say("c1_01_danny_01", 0.25f); boy?.LookAt(G.Player?.Transform); await c.Say("c1_01_crowd_01"); c.Anim("shrug"); await c.Say("c1_01_danny_02"); await c.Wait(0.9f); await c.Say("c1_01_crowd_03"); await c.Wait(0.5f); c.Anim("smile_soft", 0.5f); await c.Say("c1_01_danny_19"); await c.Wait(0.7f); await c.Say("c1_01_crowd_02", 0.2f); boy?.LookAt(null);
                c.Beside(b => b.Walk(boy, lens + facing * new Vector3(7f, 0, 0.6f), 1.5f)); c.ChatLater("c1_01_chat_06", 2f); await c.Say("c1_01_danny_03"); c.Rec(false); await Burp(c, mark.Pos);

                // take two: the word
                eager &= await Press(c); Take(c, "c1_01_ui_05"); await c.Wait(0.4f);
                if (c.NG) { await c.Say("c1_01_danny_16"); await c.Wait(0.7f); c.Anim("look_at_camera"); await c.Say("c1_01_danny_07"); await c.Wait(1.1f); }
                else { await c.Say("c1_01_danny_04", 0.1f); c.Timeline((2.1f, () => c.Chat("c1_01_chat_04"))); await c.Say("c1_01_danny_05"); await c.Say("c1_01_danny_06"); c.ChatLater("c1_01_chat_07", 1.4f); }
                c.Rec(false); await c.Wait(0.5f);

                // take three: the one we remember
                await c.Say("c1_01_danny_17"); eager &= await Press(c); Take(c, "c1_01_ui_06"); await c.Wait(0.5f); c.Anim("talk_big"); await c.Say("c1_01_danny_08"); await c.Say("c1_01_danny_09"); await c.Say("c1_01_danny_10"); c.ChatLater("c1_01_chat_08", 0.8f); await c.Wait(0.4f); await c.Say("c1_01_danny_11");
                await Press(c); // this is what [Film] does: it stops the picture
                c.Sfx("cam_rec_off"); c.Rec(false); G.UI?.Hud(false); c.OnLeave(() => G.UI?.Hud(true)); await c.Fade(1f, 0f); await c.Wait(1.1f); await c.Say("c1_01_danny_12"); await c.Until(() => c.S.Speaking == false); await c.Wait(0.9f);
                c.Sfx("cam_rec_on"); c.Rec(true); G.UI?.Hud(true); c.Anim("smile_on"); await c.Fade(0f, 0f); c.ChatAt((3.4f, "c1_01_chat_09"), (5f, "c1_01_chat_05")); await c.Say("c1_01_danny_13");
                await c.Wait(2.6f); c.Anim("check_phone"); await c.Say("c1_01_danny_14"); c.Done(); c.EndShot(1.2f); await c.Wait(0.4f);
            }
            G.Run?.Mind.Note(Habit.SHOW, eager, "c1.01.takes"); await OneMore(c, mark.Pos, yaw);
        }
        /// <summary>The weekly test of an engine in the basement: five seconds, as if a truck stood under the floor. Tonight he will need it.</summary>
        static async Awaitable Burp(StoryContext c, Vector3 here)
        {
            Vector3 below = here + Vector3.down * 4.5f; c.Sfx("generator_start", below, 0.3f, 0.7f); int hum = c.LoopAt("generator_loop", below, 0.55f, 40f); await c.Wait(1.2f); G.Player?.Shake(0.05f, 3.4f); await c.Wait(1.4f); c.Anim("look_around", 0.4f); await c.Wait(2.4f);
            G.Audio?.StopLoop(hum, 0.5f); c.Sfx("generator_stop", below, 0.3f, 0.7f); await c.Wait(0.8f); await c.Say("c1_01_danny_18"); await c.Wait(0.4f);
        }
        /// <summary>He has what he needs, and the lens is still there. Whoever asks for a fourth take gets one; it has no words left in it.</summary>
        static async Awaitable OneMore(StoryContext c, Vector3 mark, float yaw)
        {
            G.UI?.Prompt("[" + GameInput.Label(GameAction.Film) + "] " + StoryContext.T("c1_01_ui_03")); bool more = false; int before = c.S.FilmPresses; float t = 0f;
            try { while (t < 9f && c.Near(mark, 4.5f) && !more) { await c.Frame(); t += c.Dt; more = c.S.FilmPresses > before; } } finally { G.UI?.Prompt(null); }
            if (more || GameInput.IdleSeconds < 8f) G.Run?.Mind.Note(Habit.SHOW, more, "c1.01.fourth"); if (!more) return;
            using (c.Freeze("fourth")) { G.Player?.Teleport(c.Me, yaw); c.Held(c.Me, yaw, 0.7f); c.Sfx("cam_rec_on"); c.Rec(true); await c.Wait(0.7f); c.Anim("pose_finger_guns"); await c.Wait(1.9f); c.Anim("smile_soft", 0.6f); await c.Wait(1.2f); c.Sfx("cam_beep"); c.Anim("idle", 0.4f); c.EndShot(0.9f); }
        }
        /// <summary>What stands about at the entrance and wants to be read by nobody.</summary>
        static void Signs(StoryContext c)
        {
            var l = new List<(string, Vector3, float)> { ("c1_01_note_01", (G.World?.Prop("banner_3") is { } b && b ? b.transform.position : StoryContext.Up("spawn_main", 2.4f) + StoryContext.At("spawn_main").Forward * 6f) + Vector3.up * 0.3f, 9f) }; if (G.World?.Prop("ticket_machine") is { } m && m) l.Add(("c1_01_note_02", m.transform.position + Vector3.up * 1.3f, 3f));
            if (G.Layout != null && G.Layout.Has("ew_site")) l.Add(("c1_01_note_03", StoryContext.Up("corridor_g_e", 1.8f) + Vector3.right * 2.9f, 12f)); Prints.Put(c, l.ToArray());
        }
        static void Take(StoryContext c, string id) { c.Sfx("cam_rec_on"); c.Rec(true); G.UI?.Toast(StoryContext.T(id), 1.8f); }

        // ---- c1.03 : sign the card, eat the burger
        static async Awaitable Burger(StoryContext c)
        {
            c.Objective("c1_03_ui_01", "food_counter", "c1_03_ui_01_hint"); var till = StoryContext.At("food_counter"); var guy = c.Person("food_worker", "counter_guy", till.Pos + till.Forward * 1.3f, till.Yaw + 180f); guy?.LookAt(G.Player?.Transform); // the anchor stands where the customers stand
            Vector3 card = till.Pos + till.Forward * 0.62f + Vector3.up * 1.06f + Right(till) * -0.35f; c.Spawn("card_linda", card, till.Yaw + 180f, "card_linda"); Prints.Put(c, ("c1_03_note_01", till.Pos + till.Forward * 1.9f + Vector3.up * 2.5f, 5f), ("c1_03_note_02", card + Vector3.up * 0.1f, 2.4f));
            await c.Go("food_counter", 2.4f); if (c.NG && c.Recall("burger") != "") { await c.Say("c1_03_danny_07"); await c.Wait(0.6f); }
            guy?.Talk(true); await c.Say("c1_03_crowd_01"); guy?.Talk(false); await c.Say("c1_03_danny_01"); await c.Say("c1_03_crowd_02"); await c.Say("c1_03_danny_02"); await c.Say("c1_03_crowd_03"); c.Chat("c1_03_chat_04");
            await c.Interact("sign_card", "food_counter", "story_ui_sign", 0.9f, 2.8f); c.Sfx("pen_write"); G.UI?.Toast(StoryContext.T("c1_03_note_03"), 5f); c.Set("signed_linda", true); if (!c.Speedrun) await c.Wait(1.4f);

            var table = StoryContext.At("food_table"); c.Spawn("merryfield_monster", table.Pos + Vector3.up * 0.76f + table.Forward * 0.55f, table.Yaw, "burger"); c.Sfx("tray_down", table.Pos); await c.Interact("sit_burger", "food_table", "story_ui_sit", 0f, 2.6f);
            bool ok; using (var hold = c.Freeze("burger"))
            {
                G.Player?.Teleport(table.Pos, table.Yaw); c.Anim("sit_eat"); c.Held(table.Pos, table.Yaw, 0.8f, 2.6f); await c.Say("c1_03_danny_03"); c.ChatAt((2f, "c1_03_chat_05"), (6f, "c1_03_chat_01"), (10f, "c1_03_chat_03"), (13f, "c1_03_chat_06"), (24f, "c1_03_chat_08"), (30f, "c1_03_chat_02"));
                G.UI?.Toast(StoryContext.T("c1_03_ui_02"), 4f); bool half = false; using var eat = c.BesideUntil(async b => { float t = 0; while (!half) { t += b.Dt; if ((G.Minigames?.Progress ?? 0f) >= 0.5f || t > 20f) { half = true; int claps = b.LoopAt("clap_table_loop", table.Pos + Vector3.right * 3f, 0.6f); await b.Say("c1_03_danny_04"); } await b.Frame(); } });
                var r = await c.PlayOnce(MinigameKind.Rhythm, null, 1, 0, false); ok = r.Ok; if (!half) { half = true; await c.Say("c1_03_danny_04"); }
                await c.Wait(0.5f); if (ok) c.Sfx("crowd_cheer", table.Pos, 0.6f); if (!ok) c.Anim("pain_on"); await c.Say(ok ? "c1_03_danny_05" : "c1_03_danny_06"); if (ok) c.Chat("c1_03_chat_09"); c.ChatLater("c1_03_chat_07", 4f); c.Anim("idle", 0.6f); c.EndShot(1f);
            }
            c.Set("burger_won", ok); c.Remember("burger", ok ? "won" : "lost"); c.Done(); await PickNext(c, 0);
        }

        // ---- c1.04 : fifteen seconds against a professional
        static async Awaitable Contest(StoryContext c)
        {
            var win = StoryContext.At("bellamys_window_r"); if (c.NG && Seven is { } man) { man.SetPose(G.Game?.Meta("last_death", "reach") ?? "reach"); c.OnLeave(() => Seven?.SetPose("hand_on_hip")); } // it stands the way he died last
            Tags(c);
            Vector3 stand = win.Pos + win.Forward * 2.7f, eyes = win.Pos + Vector3.up * 1.72f; c.Objective("c1_04_ui_01", "bellamys_window_r", "c1_04_ui_01_hint"); await c.Go(stand, 1.1f); await c.LookAt(eyes, 0.3f, 24f, 8f); await c.Say("c1_04_danny_01"); c.Chat("c1_04_chat_01"); c.ChatLater("c1_04_chat_02", 2.4f);
            bool won = false; for (int attempt = 0; attempt < (c.Speedrun ? 1 : 2) && !won; attempt++)
            {
                G.UI?.Toast(StoryContext.T("c1_04_ui_02"), 2.6f); await c.Wait(1.1f); var still = StillMeter.For(c.Diff); float t = 0; int cue = 0; bool moved = false; using var g = c.Goal("wait", "stare");
                while (t < 15f)
                {
                    await c.Frame(); t += c.Dt; if (still.Tick(c.Me, G.Player?.LookDir ?? Vector3.forward, c.Dt) && t > 0.7f) { moved = true; break; } G.Audio?.WorldMute(Mathf.Clamp01(t / 15f) * 0.75f, 0.3f); // the mall shrinks to one speaker
                    if (cue == 0 && t > 5f) { cue++; c.TrySay("c1_04_danny_02"); c.ChatLater("c1_04_chat_06", 1f); } else if (cue == 1 && t > 8f) { cue++; c.Chat("c1_04_chat_03"); } else if (cue == 2 && t > 12f) { cue++; c.Chat("c1_04_chat_04"); } else if (cue == 3 && t > 13f) { cue++; c.TrySay("c1_04_danny_03"); }
                }
                G.Audio?.WorldMute(0f, 1.2f); if (!moved) { won = true; if (cue >= 4) { await c.Until(() => !c.S.Speaking); c.Chat("c1_04_chat_05"); await c.Wait(1.5f); await c.Say("c1_04_danny_04"); } await c.Say("c1_04_danny_06"); c.ChatLater("c1_04_chat_08", 1f); }
                else if (attempt == 0) { c.Chat("c1_04_chat_09"); await c.Say("c1_04_danny_05"); await c.Wait(0.8f); } else await c.Say("c1_04_danny_08");
            }
            if (won) c.Glance(win.Pos + Vector3.up * 0.3f, 0.3f, 1.6f); c.Remember("contest", won ? "won" : "lost"); c.ChatLater("c1_04_chat_07", 5f); var eight = StoryContext.Up("pedestal_8", 0.6f); c.Glance(eight, 0.3f, 1.8f); if (!c.Speedrun) await c.LookAt(eight, 0.5f, 22f, 7f); await c.Say("c1_04_danny_07"); c.Done(); await PickNext(c, 1);
        }

        /// <summary>A tag at every foot, one to seven. The eighth plinth has a tag as well, and nobody on it.</summary>
        static void Tags(StoryContext c)
        {
            for (int n = 1; n <= 8; n++) { Vector3 at; if (n == 7) at = StoryContext.Pos("bellamys_window_r"); else if (G.World?.Prop("pedestal_" + n) is { } p && p) at = p.transform.position + Vector3.up * Top(p); else continue; var a = StoryContext.At("bellamys_window_r"); string tag = n is 7 or 8 ? "name_tag_" + n : "tag_foot"; if (n > 6 && !AssetCatalog.Has<GameObject>(tag)) tag = "tag_foot"; if (c.Spawn(tag, at + a.Forward * 0.24f + Right(a) * 0.12f, a.Yaw, "contest_tag_" + n) is { } go && go) Sit(go); }
        }

        // ---- c1.05 : it can't run everything at once
        static async Awaitable FreePlay(StoryContext c)
        {
            c.Objective("c1_05_ui_01", "panel_arcade", "c1_05_ui_01_hint"); Vector3 cab = StoryContext.Up("arcade_cabinet", 1.35f); var screen = new CabinetScreen(c); screen.Show(false); await c.Go("panel_arcade", 2.2f); c.Chat("c1_05_chat_07"); c.Beside(b => b.Say("c1_05_danny_01"));
            G.UI?.Toast(StoryContext.T("c1_05_ui_02"), 4f); c.ChatAt((7f, "c1_05_chat_01")); await c.Fix(MinigameKind.Breakers, "panel_arcade"); c.Sfx("arcade_wake", cab); screen.Show(true); c.Glance(cab, 0.4f, 1.5f); if (c.Speedrun) { c.Done(); Claw(c); await PickNext(c, 2); return; }
            await c.Say("c1_05_danny_02"); await c.Wait(1.2f); await c.Say("c1_05_danny_03"); c.ChatLater("c1_05_chat_08", 1f); c.Beside(async b => { await b.Wait(5f); await b.Until(() => !b.S.Speaking); b.Text("c1_05_mom_01"); await b.Wait(6f); G.UI?.AddMessage(StoryContext.T("who_danny"), "c1_05_danny_05"); });
            await c.Interact("play_hold_still", "arcade_cabinet", "story_ui_play", 0f, 2.4f); using (c.Freeze("arcade", play: true)) await screen.Play();
            await c.Say("c1_05_danny_04"); c.ChatAt((0.6f, "c1_05_chat_02"), (4f, "c1_05_chat_03"), (7f, "c1_05_chat_04"), (10f, "c1_05_chat_05"), (13.5f, "c1_05_chat_06")); c.Done(); Claw(c); await PickNext(c, 2);
        }
        /// <summary>The claw is loose like all claws. The third try is always the good one.</summary>
        static void Claw(StoryContext c)
        {
            if (c.HasDoll(2)) return; Vector3 at = StoryContext.Up("arcade_claw", 1.1f); bool busy = false; StorySpot s = null;
            s = c.Spot("claw", at, "story_ui_claw", _ => { if (busy || c.HasDoll(2)) return; busy = true; c.Beside(async b => { int n = b.Get("claw_tries", 0) + 1; b.Set("claw_tries", n); b.Sfx("claw_run", at); await b.Wait(2.6f); if (n >= 3) { b.Sfx("claw_drop", at); await b.Wait(0.6f); b.TakeDoll(2, at); s.Dispose(); } else b.Sfx("claw_miss", at); busy = false; }); }, once: false); c.Extras("claw", s);
        }

        // ---- c1.06 : there is a church under the mall
        static async Awaitable GlassFloor(StoryContext c)
        {
            c.Objective("c1_06_ui_01", "atrium_glass", "c1_06_ui_01_hint"); var edge = StoryContext.At("atrium_glass"); Vector3 candle = StoryContext.Up("chapel_candles", 1f), pane = StoryContext.Pos("chapel_glass_above"), plaque = edge.Pos + Vector3.up * 0.02f + Right(edge) * 1.1f; bool lit = !c.NG; if (!lit) PlanLamps.Set("candle_n candles_l candles_r candles_altar candles_wall", 0f); // second playthrough: nobody has lit one
            Prints.Put(c, ("c1_06_note_01", plaque, 3.4f), ("c1_06_note_02", plaque + Right(edge) * 0.35f, 2.2f));
            await c.Go("atrium_glass", 1.6f); G.UI?.Toast(StoryContext.T("c1_06_ui_02"), 4f); c.ChatAt((1f, "c1_06_chat_01"), (4f, "c1_06_chat_02"), (16f, "c1_06_chat_07")); bool Lying() => G.Player != null && G.Player.IsCrouching && c.Near(pane, 4.8f);
            c.Beside(async b => { await b.Until(() => !Lying() && GameInput.IdleSeconds > 14f || Lying() && b.S.BeatTime > 40f); var kid = b.Person("girl", "glass_kid", b.Me + new Vector3(-5f, 0, 1f), 90f); await b.Walk(kid, b.Me + new Vector3(-1f, 0, 0.1f), 1.4f); kid?.Play("lie_front"); await b.Wait(1.2f); await b.Say("c1_06_crowd_01"); await b.Say("c1_06_danny_05"); });
            using (c.Goal("crouch", "glass", edge.Pos)) await c.Until(Lying);
            c.Anim("lie_front", 0.5f); c.Mute(0.55f, 2f); Vector3 at = c.Me; c.Shot(at + new Vector3(0.7f, 2.9f, -1.6f), Vector3.Lerp(at, candle, 0.35f), 1.4f, 52f); c.ChatAt((2f, "c1_06_chat_03"), (6f, "c1_06_chat_04"), (7.4f, "c1_06_chat_05"), (8.3f, "c1_06_chat_06")); c.Beside(async b => { await b.Say("c1_06_danny_01"); Coin(b, at); await b.Say("c1_06_danny_02"); });
            using (c.Goal("crouch", "glass_frame", at)) await c.Sustain(() => G.Player == null || G.Player.IsCrouching || GameInput.Held(GameAction.Crouch), 4f); await c.Until(() => !c.S.Speaking); if (lit) { await c.Say("c1_06_danny_03"); c.ChatLater("c1_06_chat_08", 1f); } await c.Say("c1_06_danny_04"); Coin(c, at); c.Done(); c.Anim("idle", 0.6f); c.EndShot(1f); G.Audio?.WorldMute(0f, 1.5f); await PickNext(c, 3);
        }
        /// <summary>One falls out of his own shirt pocket while he lies there. It is on the glass when the glass breaks.</summary>
        static void Coin(StoryContext c, Vector3 at) { if (c.Get("coin_on_glass", false)) return; c.Set("coin_on_glass", true); Vector3 p = at + new Vector3(0.42f, 0.01f, 0.5f); var coin = c.Spawn("coin", p, 0f, "danny_coin", keep: true); if (coin) Sit(coin); c.Sfx("coin_land", p, 0.6f); }
    }
}
