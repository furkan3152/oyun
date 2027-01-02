using System;
using System.Collections.Generic;
using UnityEngine;
namespace OneWatching
{
    // Three tapes. In the first he claps because it is fun. In the second he claps although something is wrong. In the third he knows, and the button is still there.
    public sealed partial class Ch3
    {
        static readonly string[] openingPlaces = { "tv_cart_studio", "svc_n_mid", "svc_s_mid" }, ninePlaces = { "tv_cart_archive", "svc_s_mid" }, linePlaces = { "studio_control" };
        static bool Seen(StoryContext c, string tape) => c.Get("tape." + tape, false); static Vector3 House => By("studio_audience", 0f, 2.2f, 1.3f);

        // ---- the set on its cart
        /// <summary>Beside every scene below: whoever passes a television by finds it one door further on. Somebody has rolled it there, and it is the same one.</summary>
        static async Awaitable Carts(StoryContext c)
        {
            int opening = -1, nine = -1; while (true) { opening = Rolls(c, "studio_tv", openingPlaces, opening); nine = Rolls(c, "archive_tv", ninePlaces, nine); await c.Wait(.25f); }
        }
        static int Stands(StoryContext c, string id, string[] places) => Mathf.Clamp(c.Get("cart_" + id, 0), 0, places.Length - 1);
        static int Rolls(StoryContext c, string id, string[] places, int at)
        {
            int k = Stands(c, id, places); var home = G.World?.Prop(id); if (k == at || !home) return k; string rolled = "rolled_" + id; G.World.Despawn(rolled); home.SetActive(k == 0);
            // The furniture of a room belongs to its room. In the corridor stands its double.
            if (k > 0) { var p = Beside(places[k]); c.Spawn("av_cart", p, StoryContext.At(places[k]).Yaw + 180f, rolled, true); if (at >= 0) c.Sfx("trolley_roll", p, .35f); } return k;
        }
        static Vector3 Beside(string place) { var a = StoryContext.At(place); return a.Pos + a.Rot * new Vector3(1.1f, 0f, .75f); }
        static Vector3 Set(StoryContext c, string id, string[] places) { int k = Stands(c, id, places); return (k == 0 ? PropAt(id, StoryContext.Pos(places[0])) : Beside(places[k])) + Vector3.up * 1.05f; }
        /// <summary>A fuse, a socket, a picture. Whoever has no fuse sees that the set is not dead: it hums, its tube tries once and again, and before half a minute is over somebody has pushed a fuse in from behind, whom one only hears. False: he has gone on without it.</summary>
        static async Awaitable<bool> Socket(StoryContext c, string id, string[] places, string rooms, Func<bool> gone, float alone = Alone)
        {
            string place = null; bool itself = false, tries = false; if (alone < 1000f) c.Beside(b => Hums(b, id, places, rooms, () => place != null || itself || gone != null && gone()));
            async Awaitable Tries(StoryContext b, float seconds) { if (tries) return; tries = true; var at = Set(b, id, places); b.Sfx("elec_spark", at, .35f); Tube(b, id, at, true); await b.Wait(seconds * .4f); Tube(b, id, at, false); await b.Wait(.09f); Tube(b, id, at, true); await b.Wait(seconds * .6f); Tube(b, id, at, false); tries = false; }
            await c.Race(async b => { place = await b.Cart(id, places, gone, () => Set(c, id, places), () => b.Beside(q => Tries(q, .9f))); }, async b => { float t = 0f; int n = 0; while (t < alone) { if (Among(b.Room, rooms)) { t += b.Dt; if (n < Wakes.Length && t > alone * Wakes[n]) { float s = .7f + n * .5f; n++; b.Beside(q => Tries(q, s)); } } else if (t > 0f && alone < 1000f) { using var back = b.Goal("goto", places[0], StoryContext.Pos(places[0]), 1.5f); await b.Until(() => Among(b.Room, rooms)); } await b.Frame(); } itself = true; });
            if (place == null && !itself) return false; var set = Set(c, id, places); if (itself) { Vector3 back = set + (set - c.Me).normalized * .5f; c.Sfx("cloth_move", back, .6f); await c.Wait(.8f); c.Sfx("mg_fuse_in", back, .9f); await c.Wait(.35f); c.Sfx("elec_spark", set, .5f); await c.Wait(.4f); } Tube(c, id, set, false); c.Sfx("tv_on", set, .8f); c.Loop("crt_whine_loop", c.S.Point("tv", set, Quaternion.identity), .25f, 9f); await c.Wait(.6f); return true;
        }

        /** without a fuse, in the same room: so long until it runs by itself */ internal const float Alone = 26f; /** and when it tries, in parts of that */ static readonly float[] Wakes = { .16f, .5f, .78f };
        /// <summary>The tube glows for a moment, and lights whoever stands before it.</summary>
        static void Tube(StoryContext c, string id, Vector3 at, bool on)
        {
            string glow = "glow_" + id; if (G.World == null) return; if (on) { var to = Flatten(c.Me - at); G.World.AddLamp(glow, at + to * .45f, to, new Color(.6f, .75f, 1f), .55f, 4.5f); c.OnLeave(() => G.World?.RemoveLamp(glow)); c.Sfx("crt_on", at, .5f); } else if (G.World.Lamp(glow) != null) { G.World.RemoveLamp(glow); c.Sfx("crt_off", at, .5f); }
        }
        /// <summary>A transformer that is waiting: quiet, but one can walk after it. It gets louder as he comes near with nothing in his hands.</summary>
        static async Awaitable Hums(StoryContext c, string id, string[] places, string rooms, Func<bool> over)
        {
            await c.Until(() => over() || Among(c.Room, rooms)); if (over()) return; int hum = c.LoopAt("mg_hum", Set(c, id, places), .22f, 12f); while (!over() && Among(c.Room, rooms)) { G.Audio?.LoopParam(hum, Mathf.Lerp(.38f, .16f, Flat(Set(c, id, places), c.Me) / 8f), 1f); await c.Wait(.2f); } G.Audio?.StopLoop(hum, .3f);
        }

        // ---- the people of 1996
        static readonly string[] rowKinds = { "man", "young_woman", "old_man", "woman", "worker", "old_woman" }, rowPoses = { "stand", "hand_on_hip", "stand", "stand", "arms_crossed", "stand" };
        static readonly string[] cast = { "tape_nell", "tape_ricky", "tape_guard", "tape_man", "tape_wife", "tape_girl", "tape_1", "tape_2", "tape_3", "tape_4", "tape_5", "tape_6" };
        /// <summary>The top of a plinth.</summary>
        static Vector3 OnTop(string anchor) { var p = StoryContext.Pos(anchor); return Physics.Raycast(p + Vector3.up * 1.5f, Vector3.down, out var h, 1.8f, ~0, QueryTriggerInteraction.Ignore) && h.point.y < p.y + 1.1f ? h.point : p; }
        /// <summary>Seven on their plinths, one plinth empty, the man with the microphone, and her brother in the yellow suit.</summary>
        internal static ICharacter Contest(StoryContext c, bool brother, bool host = true)
        {
            FiguresShow(false); c.OnLeave(() => FiguresShow(true));
            for (int i = 0; i < rowKinds.Length; i++) { string a = "studio_plinth_" + (i + 1); c.Person(rowKinds[i], "tape_" + (i + 1), OnTop(a), StoryContext.At(a).Yaw)?.SetPose(rowPoses[i]); }
            var nell = c.Person("nell", "tape_nell", OnTop("studio_plinth_7"), StoryContext.At("studio_plinth_7").Yaw); nell?.SetPose("stand"); if (nell?.Transform) c.S.Place("nell", nell.Transform);
            if (host) { var at = By("studio_window", -2.4f, 1.4f); var r = c.Person("ricky", "tape_ricky", at, YawTo(at, StoryContext.Pos("studio_audience"))); if (r?.Transform) c.S.Place("ricky", r.Transform); }
            if (brother && G.Enemies?.Peeky is { } p) { var at = By("studio_plinth_8", -1.5f, -.6f); p.Appear(at, YawTo(at, StoryContext.Pos("studio_audience"))); p.Tame = true; }
            return nell;
        }
        /// <summary>1996 is over. Nobody of them stays in the room.</summary>
        internal static void Strike(StoryContext c) { FiguresShow(true); foreach (var id in cast) G.Enemies?.Despawn(id); G.Enemies?.Peeky?.Vanish(); c.S.Place("nell", null); c.S.Place("ricky", null); var l = Lamp("applause"); if (l != null) l.On = false; c.Allow(); }
        static async Awaitable Speak(StoryContext c, string id, string who, float cut = 0f) { var p = G.Enemies?.Character(who); p?.Talk(true); try { await c.Say(id, cut); } finally { p?.Talk(false); } }
        /// <summary>His hands, and the room answers at once. That is what is so nice about it.</summary>
        static StorySpot Hands(StoryContext c, Action clapped, Func<bool> when = null, string prompt = "t_prompt_clap") { var hands = c.Verb("tape_clap", prompt, _ =>
        {
            c.Anim("clap"); c.Sfx("clap_one", G.Player?.EyePos, .9f); G.Enemies?.CrowdReact("clap", null, .85f); c.Sfx("applause_small", House, .75f); clapped?.Invoke();
        }, false, when); hands.Yields = true; return hands; }

        // ---- c3.03 : opening day
        static void OpeningSetup(StoryContext c) { Below(c, "studio_door", MusicState.None); ArchiveClaps(c); }
        static void Charged(StoryContext c) { if (G.Player != null && Seen(c, "T1") && G.Player.Battery < 30f) G.Player.Battery = 30f; }
        static async Awaitable OpeningDay(StoryContext c)
        {
            if (!c.Get(HoldFound, false)) c.Beside(SecondRow); if (Seen(c, "T1")) return; c.Objective("c3_03_ui_01", "tv_cart_studio", "c3_03_ui_01_hint");
            c.Beside(async b => { await Noticed(b, () => Set(c, "studio_tv", openingPlaces), 13f, .5f, 22f); await Quiet(b); if (G.Player != null && G.Player.Battery > 6f) G.Player.Battery = 6f; b.Sfx("phone_battery_low", null, .5f); if (b.First("c3_03_danny_03")) await b.Say("c3_03_danny_03"); });
            using var g = c.Goal("interact", "use_studio_tv", Set(c, "studio_tv", openingPlaces), 2f); bool here = await Opening(c, () => Among(c.Room, "loading archive trailer boiler chapel") || HasDiesel(c)); c.Done(); if (here) await c.Wait(1f);
        }
        /// <summary>The same tape at another machine, later in the night: "T1", "T2" or "T6". What he does in it counts as it would have counted down here.</summary>
        internal static async Awaitable Again(StoryContext c, string tape)
        {
            await (tape == "T1" ? c.Tape(tape, "studio_audience", OpeningTape) : tape == "T2" ? c.Tape(tape, "studio_audience", NineTape, "none") : c.Tape(tape, "studio_audience", LineTape)); Strike(c); if (tape == "T6") DryDaffodil(c); await c.Wait(1.2f); if (tape != "T6") await c.Say(tape == "T1" ? "c3_03_danny_02" : "c3_04_danny_02");
        }
        /// <summary>For the scenes after it: the first tape is still waiting, one door further on.</summary>
        static void OpeningWaits(StoryContext c) { if (!Seen(c, "T1")) c.Beside(async b => { await Opening(b, () => false, float.MaxValue); }); }
        static async Awaitable<bool> Opening(StoryContext c, Func<bool> gone, float alone = Alone)
        {
            if (!await Socket(c, "studio_tv", openingPlaces, "studio_1996", gone, alone)) return false; var set = Set(c, "studio_tv", openingPlaces);
            c.Sfx("phone_charge", set, .7f); G.UI?.Toast(StoryContext.T("c3_03_ui_charge"), 3f); if (c.First("c3_03_danny_01")) await c.Say("c3_03_danny_01");
            using (var play = c.Spot("play_t1", set, "c3_03_ui_vcr", null, 0f, 2.6f)) using (c.Goal("interact", "play_t1", set, 2f)) await c.Until(() => play.Uses > 0, 25f);
            c.Sfx("vhs_play", set); await c.Tape("T1", "studio_audience", OpeningTape); Strike(c); Charged(c); await c.Wait(1.4f); await c.Say("c3_03_danny_02"); return true;
        }
        static async Awaitable OpeningTape(StoryContext c)
        {
            if (c.Speedrun) { await OpeningBrief(c); return; }
            int claps = 0; var nell = Contest(c, true); var bro = G.Enemies?.Peeky; bro?.SetPose("wave"); G.UI?.Toast(StoryContext.T("t1_label") + "\n" + StoryContext.T("t1_osd_01"), 4.5f); bool open = false; c.Sfx("applause_big", House, .9f);
            using var hands = Hands(c, () => { claps++; if (G.Player != null && G.Player.Battery < 30f) G.Player.Battery = Mathf.Min(30f, G.Player.Battery + 2f); }, () => open);
            if (c.NG) await Speak(c, "t1_ngp_ricky", "tape_ricky"); await Speak(c, "t1_ricky_01", "tape_ricky"); c.Sfx("crowd_cheer", House); open = true; await c.Wait(1f); await Speak(c, "t1_ricky_02", "tape_ricky"); c.Sfx("crowd_cheer", House, .8f); await c.Wait(.6f); await Speak(c, "t1_ricky_03", "tape_ricky");
            // asked as one asks where the coats go
            await Speak(c, "t1_nell_02", "tape_nell"); if (nell != null) G.Enemies?.CrowdReact("look", nell.Transform.position, .5f); await Speak(c, "t1_ricky_08", "tape_ricky"); c.Sfx("crowd_laugh", House, .8f); await c.Wait(.9f);
            await Speak(c, "t1_ricky_04", "tape_ricky"); if (bro != null) nell?.LookAt(bro.Transform); nell?.SetPose("wave", .3f); await Speak(c, "t1_nell_01", "tape_nell"); bro?.SetPose("wave", .2f); nell?.SetPose("stand", .4f); nell?.LookAt(null); await Speak(c, "t1_ricky_05", "tape_ricky"); await c.Say("t1_doll_01"); c.Sfx("crowd_aww", House, .8f); await c.Wait(.5f); await Speak(c, "t1_ricky_06", "tape_ricky"); c.Sfx("crowd_laugh", House, .6f);
            // The sign lights up. That is all it does, and everybody knows what to do.
            await Speak(c, "t1_ricky_07", "tape_ricky"); int before = claps; var sign = Lamp("applause"); if (sign != null) sign.On = true; c.Sfx("lamp_on", PropAt("applause_sign", House) + Vector3.up * 1.6f); G.Enemies?.CrowdReact("clap", null, .9f); int roar = c.Loop("applause_loop", c.S.Point("house", House, Quaternion.identity), .8f, 40f);
            using (c.Goal("interact", "tape_clap", c.Me + Vector3.up, 60f)) { if (!await c.Until(() => claps > before, 6f)) { await c.Say("t1_crowd_01"); await c.Until(() => claps > before, 6f); } } if (claps > before) { G.Run?.Mind.Note(Habit.OBEY, true, "c3.03.applause"); await c.Wait(3f); } else { c.Refuse("c3.03"); G.Enemies?.CrowdReact("stare_one", By("studio_audience", -.4f, -2.2f)); }
            open = false; if (sign != null) sign.On = false; G.Audio?.StopLoop(roar, .5f); c.Sfx("vhs_glitch", null, .6f); await c.Wait(.5f);
        }
        /// <summary>He never found the sixty-first. It has found the studio, and a free chair in the second row.</summary>
        static async Awaitable SecondRow(StoryContext c)
        {
            var seat = By("studio_audience", 2.3f, 1.08f); if (G.Enemies?.Mannequin("second_row") != null) return; float t = 0f; while (t < 60f || InView(seat + Vector3.up) || Flat(seat, c.Me) < 4f) { if (Among(c.Room, "studio_1996")) t += c.Dt; await c.Frame(); }
            if (G.Enemies?.Mannequin(OddId) != null) G.Enemies.Despawn(OddId); c.Sfx("mannequin_scrape", seat, .45f); Figure("second_row", seat, 0f, "sit", MannequinState.Prop, 61);
        }

        // ---- c3.04 : nine hours in
        static void HourNineSetup(StoryContext c)
        {
            Below(c, "loading_center", MusicState.Unease); if (c.Loading) WithCan(c); OpeningWaits(c); ArchiveClaps(c);
        }
        /// <summary>Behind the archive door somebody is clapping. It is a television, and it goes on until there is something louder.</summary>
        static void ArchiveClaps(StoryContext c)
        {
            if (Seen(c, "T2") || EngineOn) return; var at = Set(c, "archive_tv", ninePlaces); int h = c.LoopAt("applause_loop", at, .3f, 26f); c.Beside(async b => { while (!Seen(b, "T2") && !EngineOn) await b.Wait(.5f); G.Audio?.StopLoop(h, .3f); });
        }
        static async Awaitable HourNine(StoryContext c)
        {
            if (Seen(c, "T2")) return; c.Objective("c3_04_ui_01", "tv_cart_archive", "c3_04_ui_01_hint"); var one = EngineOn ? null : Figure("archive_one", By("archive_center", -3.4f, 2.6f), 180f, "look_over_shoulder", MannequinState.Stalker); if (one != null) one.Speed = .8f;
            using var g = c.Goal("interact", "use_archive_tv", Set(c, "archive_tv", ninePlaces), 2f); float prays = 0f; c.Beside(async b => { while (true) { await b.Frame(); prays = Among(b.Room, "chapel") ? prays + b.Dt : 0f; } }); /* the short way to the applause leads through the chapel: whoever only crosses it is still looking for the people */ await Nine(c, () => Among(c.Room, "generator") || prays > 12f || EngineOn, Alone); c.Done();
        }
        /// <summary>For the scenes after it: the applause has been rolled into the corridor, and it goes on until the engine runs.</summary>
        static void NineWaits(StoryContext c) { ArchiveClaps(c); if (!Seen(c, "T2") && !EngineOn) c.Beside(async b => { await Nine(b, () => EngineOn, float.MaxValue); }); }
        static async Awaitable Nine(StoryContext c, Func<bool> gone, float alone)
        {
            if (!await Socket(c, "archive_tv", ninePlaces, "archive", gone, alone)) return; if (G.Enemies?.Mannequin("archive_one") is { } one) one.State = MannequinState.Prop;
            string at = ninePlaces[Stands(c, "archive_tv", ninePlaces)]; var set = Set(c, "archive_tv", ninePlaces); int noise = c.LoopAt("tv_static_loop", set, .5f, 14f); G.UI?.Toast(StoryContext.T("c3_04_ui_tracking"), 3f);
            // Turned long enough by somebody who has no patience, a picture comes back by itself.
            await c.Race(async b => { await b.Fix(MinigameKind.Signal, at, b.ByDiff(1, 2, 3), "c3_04_ui_tracking"); }, async b => { await b.Wait(60f); b.Sfx("locker_bump", set, .5f); }); G.Audio?.StopLoop(noise, .2f); c.Sfx("vhs_play", set);
            await c.Tape("T2", "studio_audience", NineTape, "none"); Strike(c); await c.Wait(1.6f); await c.Say("c3_04_danny_02"); await c.Wait(1.2f); c.FromHer("c3_04_chat_01"); await c.Wait(2f);
        }
        static async Awaitable NineTape(StoryContext c)
        {
            if (c.Speedrun) { await NineBrief(c); return; }
            // 4:06 AM. One lamp, nobody in the chairs, and she sways like somebody on a boat.
            c.Power("studio_1996", .18f); c.Music(MusicState.None, .5f); var nell = Contest(c, false, false); G.UI?.Toast(StoryContext.T("t2_label") + "\n" + StoryContext.T("t2_osd_01"), 4.5f); c.LoopAt("clock_loop", House, .3f, 20f); bool night = true;
            c.Beside(async b => { float t = 0f; while (nell?.Transform) { t += b.Dt; var a = StoryContext.At("studio_plinth_7"); float k = night ? 2.6f : 1.6f; nell.Transform.rotation = Quaternion.Euler(Mathf.Sin(t * .9f) * k, a.Yaw, Mathf.Sin(t * .63f + 1f) * k * .7f); await b.Frame(); } });
            await c.Wait(3.4f); var from = By("studio_door", -.4f, -.6f); var guard = c.Person("guard", "tape_guard", from, 0f); await c.Walk(guard, By("studio_plinth_7", -1.7f, .3f), 1.05f); if (nell != null) guard?.LookAt(nell.Transform); await c.Wait(.7f);
            await Speak(c, "t2_crowd_06", "tape_guard"); await c.Wait(1.1f); await c.Say("t2_nell_01"); await c.Wait(1.5f); guard?.LookAt(null); await Speak(c, "t2_crowd_07", "tape_guard"); guard?.MoveTo(from, 1f); await c.Wait(3.2f); c.Sfx("guard_whistle", from + Vector3.up * 1.5f, .3f); await c.Wait(1.6f);
            // the same day, a full house
            await c.Fade(1f, .12f); c.Sfx("vhs_glitch"); night = false; G.Enemies?.Despawn("tape_guard"); G.Enemies?.SetCrowd("audience_1996"); c.Power("studio_1996", 1.15f); c.Music(MusicState.Flashback, .3f); Contest(c, true); G.Enemies?.Peeky?.SetPose("dance_1996"); var man = c.Person("man", "tape_man", By("studio_audience", -1f, -.5f), 0f); c.Person("woman", "tape_wife", By("studio_audience", 1f, -.45f), 0f); G.UI?.Toast(StoryContext.T("t2_osd_02"), 4f); await c.Fade(0f, .3f);
            int applause = c.Loop("applause_loop", c.S.Point("house", House, Quaternion.identity), 1f, 40f), claps = 0; bool asked = false, tapped = false, said1 = false, said2 = false; using var hands = Hands(c, () => claps++);
            using var tap = c.Spot("tape_tap", By("studio_audience", -.85f, -.3f, 1.4f), "t_prompt_tap", _ => { c.Refuse("c3.04"); tapped = true; c.Anim("desk_reach"); c.Sfx("cloth_move", G.Player?.EyePos, .5f); if (man?.Transform && G.Player != null) man.LookAt(G.Player.Transform); }, 0f, 2f);
            using var ask = c.Spot("tape_ask", By("studio_audience", .85f, -.25f, 1.5f), "t_prompt_ask", _ => { c.Refuse("c3.04"); asked = true; }, 0f, 2f);
            async Awaitable Asking(StoryContext b) { said1 = true; b.Hush(); await b.Say("t2_crowd_01", .15f); await b.Say("t2_crowd_02"); } async Awaitable Tapping(StoryContext b) { said2 = true; b.Hush(); await b.Say("t2_crowd_03"); man?.LookAt(null); G.Enemies?.CrowdReact("clap", null, 1f); }
            async Awaitable Answered(StoryContext b, float seconds) { for (float t = 0f; t < seconds; t += b.Dt) { if (asked && !said1) await Asking(b); if (tapped && !said2) await Tapping(b); await b.Frame(); } }
            await Speak(c, "t2_ricky_01", "tape_ricky"); await Answered(c, 5f); await c.Say("t2_crowd_05"); await Answered(c, 6f); await c.Say("t2_crowd_04"); await Answered(c, 5f);
            if (nell != null) c.Caption("t2_cap_doll", nell.Transform.position + Vector3.up * 1.1f, 2.4f); await c.Wait(1.1f); c.Sfx("crowd_laugh", House, 1f); c.Caption("t2_cap_roar", House, 2.4f); G.Enemies?.CrowdReact("laugh", null, 1f); await Speak(c, "t2_ricky_02", "tape_ricky"); await Answered(c, 3f);
            if (asked && !said1) await Asking(c); if (tapped && !said2) await Tapping(c); G.Run?.Mind.Note(Habit.PROBE, asked, "c3.04.ask"); G.Run?.Mind.Note(Habit.PROBE, tapped, "c3.04.tap"); if (claps > 0 && !asked && !tapped) G.Run?.Mind.Note(Habit.OBEY, true, "c3.04.clap");
            // One face has turned round. The hands go on.
            G.Enemies?.CrowdReact("stare_one", By("studio_audience", .4f, -2.2f)); if (c.NG) { await c.Wait(1.2f); G.Enemies?.CrowdReact("stare_one", By("studio_audience", -1.6f, -2.2f)); } G.Audio?.LoopParam(applause, .45f, 1f); await c.Wait(4.2f); G.Audio?.StopLoop(applause, .1f); c.Sfx("applause_cut", House);
        }

        // ---- c3.10 : the same minute with clean sound
        static void LineSetup(StoryContext c)
        {
            Below(c, "studio_center", MusicState.None, LightPreset.Generator); if (c.Loading) { HallFigures(); Gather(c); } if (G.Player != null) { G.Player.RefuseFilm = true; c.OnLeave(() => { if (G.Player != null) G.Player.RefuseFilm = false; }); }
            Loosened(c); Hum(c); No3(c); Crack(c); OnTheirPlinths(); OpeningWaits(c); Candle(c); Angel(c); if (Seen(c, "T6")) DryDaffodil(c); else if (c.NG) c.Beside(async b => { await b.Wait(2f); await b.Say("c3_10_ngp_danny"); });
        }
        static async Awaitable TheLine(StoryContext c)
        {
            if (!Seen(c, "T6"))
            {
                if (Upstairs(c) && c.Speedrun) return; /* whoever has run up the stairs from the one who counts has not heard her yet: the last tape lies where it lay, and without it the lift, the flower and the rest of the night have no reason */
                again: await Quiet(c, 8f); c.Objective("c3_10_obj", "studio_control", "c3_10_obj_hint"); var desk = PropAt("tape_6", StoryContext.Up("studio_control", .8f)); bool behind = false;
                using (var cassette = c.Spot("tape_6", desk + Vector3.up * .05f, "t6_label", _ => { c.Sfx("vhs_insert", desk); c.S.Progress(); }, 0f, 2f))
                    await c.Race(async b => { await b.Use(cassette); using var g = b.Goal("interact", "use_control_desk", desk, 2f); await b.Cart("control_desk", linePlaces, null, () => desk); },
                        // Whoever leaves it lying hears it start behind his back, and it is her voice.
                        async b => { float t = 0f; int n = 0, hum = c.LoopAt("mg_hum", desk, .25f, 10f); c.Beside(async q => { await q.Until(() => behind || Seen(q, "T6")); G.Audio?.StopLoop(hum, .3f); }); while (t < Alone + 6f && !Upstairs(b)) { await b.Frame(); if (Among(b.Room, "studio_1996")) { t += b.Dt; if (n < Wakes.Length && t > (Alone + 6f) * Wakes[n]) { n++; b.Beside(async q => { b.Sfx("elec_spark", desk, .35f); Tube(q, "control_desk", desk + Vector3.up * .3f, true); await q.Wait(.8f); Tube(q, "control_desk", desk + Vector3.up * .3f, false); }); } } if (t > 4f && (!Among(b.Room, "studio_1996") || b.Near("studio_door", 3f))) break; } behind = true; });
                if (Upstairs(c)) { if (c.Speedrun) return; using (c.Goal("goto", "studio_center", StoryContext.Pos("studio_center"), 2f)) await c.Until(() => !Upstairs(c)); goto again; }
                c.Sfx("vhs_play", desk); if (behind) { c.S.Place("nell", c.S.Point("desk", desk, Quaternion.identity)); await c.Wait(1.2f); await c.Say("t6_doll_01"); await c.Wait(.6f); }
                await c.Tape("T6", "studio_audience", LineTape); Strike(c); c.Done(); c.Set(Daffodil, c.Get(Daffodil, "")); DryDaffodil(c);
            }
            // Thirty seconds. No music, no comment, and he has nothing to say.
            c.Mute(.92f, .4f); c.Music(MusicState.None, .1f); if (!c.Speedrun) await c.Until(() => !Among(c.Room, "studio_1996"), 30f); else await c.Wait(2f); c.Mute(0f, 5f); if (!c.Speedrun) await c.Wait(2f);
        }
        static async Awaitable LineTape(StoryContext c)
        {
            if (c.Speedrun) { await LineBrief(c); return; }
            var nell = Contest(c, true); var bro = G.Enemies?.Peeky; bro?.SetPose("dance_1996"); var girl = c.Person("girl", "tape_girl", By("studio_audience", -1.9f, 1.3f), 0f); c.Person("woman", "tape_wife", By("studio_audience", -1f, .9f), 0f); G.UI?.Toast(StoryContext.T("t6_label") + "\n" + StoryContext.T("t6_osd_01"), 4.5f); bool wave = false; int pressed = 0, after = 0;
            using var hands = c.Verb("tape_hands", "t_prompt_clap", _ => { pressed++; if (wave) { after++; c.Anim("wave"); G.Enemies?.CrowdReact("cheer", null, .6f); } else { c.Anim("clap"); c.Sfx("clap_one", G.Player?.EyePos, .9f); c.Sfx("applause_small", House, .6f); } }); hands.Text = () => StoryContext.T(wave ? "t6_ui_01" : "t_prompt_clap");
            int roar = c.Loop("applause_loop", c.S.Point("house", House, Quaternion.identity), .55f, 40f); await c.Wait(4f); G.Audio?.LoopParam(roar, .12f, 1f); await c.Wait(1.2f);
            nell?.Expression("pain"); await c.Say("t6_doll_01", 0f, .5f); c.Sfx("crowd_laugh", House, 1f); c.Caption("t6_cap_laugh", House, 3f); G.Enemies?.CrowdReact("laugh", null, 1f); await c.Wait(.7f); await Speak(c, "t6_ricky_02", "tape_ricky"); if (nell != null) girl?.LookAt(nell.Transform); await Speak(c, "t6_crowd_01", "tape_girl"); await Speak(c, "t6_crowd_02", "tape_wife"); girl?.LookAt(null); girl?.MoveTo(By("studio_door", .3f, -.4f), .9f); await c.Wait(1.6f);
            // to the shoulder, palm out: as in the rules
            nell?.SetPose("wave_low", 1.4f); nell?.Expression("tears"); await c.Wait(1.7f); wave = true; if (G.Run != null) c.S.Progress(); G.Audio?.LoopParam(roar, .7f, 1f); await Speak(c, "t6_ricky_03", "tape_ricky"); G.Enemies?.CrowdReact("cheer", null, 1f); float t = c.Now; await c.Wait(3.4f); await Speak(c, "t6_ricky_01", "tape_ricky"); await c.Say("t6_crowd_03", .1f); c.Sfx("crowd_cheer", House, 1f);
            await c.Until(() => c.Now - t >= 12f, 12f); if (after == 0) c.Refuse("c3.10"); else G.Run?.Mind.Note(Habit.OBEY, true, "c3.10.wave");
            // the flower, and then the applause, and then nothing
            var pin = nell?.Transform ? nell.Transform.position + Vector3.up * 1.32f + nell.Transform.forward * .16f : By("studio_plinth_7", -.4f, 0f, 1.6f); var foot = DaffodilAt; var flower = c.Spawn("daffodil_dry", pin, 40f, "tape_daffodil"); for (float k = 0f; k < 1f; k += c.Dt / .62f) { if (flower) flower.transform.position = Vector3.Lerp(pin, foot, k) + Vector3.up * ((1f - k) * k * .25f); await c.Frame(); }
            c.Caption("t6_cap_applause", House, 2.5f); G.Audio?.LoopParam(roar, 1f, 1f); await c.Wait(1.6f); G.Audio?.StopLoop(roar, .02f); G.World?.Despawn("tape_daffodil");
        }

        // ---- the flower
        static Vector3 DaffodilAt => By("studio_plinth_7", -.95f, .3f, .015f);
        /// <summary>The place under her window where a flower can lie and be seen. The painted wall stands before it: what lies behind that is as good as thrown away, and nobody can reach it. So it comes forward to where the eye of whoever stands there finds it.</summary>
        internal static Vector3 WindowSill()
        {
            const int Hard = 1 << 8 | 1 << 12 | 1 << 14; // the building, what stands in it and what blocks the eye, not whoever walks by
            Vector3 eye = By("studio_window", .35f, 1.9f, 1.6f), from = By("studio_window", .35f, -.35f, .02f), at = from; // first the low wall under the glass, where a hand can lay something down; only without one the floor behind it
            for (int i = 0; i < 24; i++, at += Vector3.back * .12f)
            {
                if (i == 12) at = from;
                var top = Physics.Raycast(at + Vector3.up * 1.2f, Vector3.down, out var h, 1.6f, Hard, QueryTriggerInteraction.Ignore) ? h.point + Vector3.up * .01f : at; if (i < 12 && top.y < from.y + .2f) continue; if (!Physics.Linecast(eye, top + Vector3.up * .12f, Hard, QueryTriggerInteraction.Ignore)) return top;
            }
            return By("studio_window", .35f, .8f, .02f);
        }
        /// <summary>It lies at the foot of the seventh plinth and can be laid at her window. For this chapter, and for c5.05: whoever carries it may still do it there.</summary>
        public static void DryDaffodil(StoryContext c)
        {
            string s = c.Get(Daffodil, ""); var sill = WindowSill(); if (s == "laid") { c.Spawn("daffodil_dry", sill, 12f, "daffodil", true); return; }
            void Lay() { c.Spot("daffodil_lay", sill + Vector3.up * .3f, "c3_10_ui_02", _ => { c.Set(Daffodil, "laid"); c.Sfx("put_down", sill, .25f); c.Spawn("daffodil_dry", sill, 12f, "daffodil", true); c.Return("c3.10"); c.S.Progress(); }, 0f, 2.2f); }
            if (s == "held") { Lay(); return; } c.Spawn("daffodil_dry", DaffodilAt, 64f, "daffodil", true); var up = c.Spot("daffodil_take", DaffodilAt + Vector3.up * .05f, "c3_10_ui_01", _ => { c.Set(Daffodil, "held"); c.Sfx("item_pick", DaffodilAt, .35f); G.World?.Despawn("daffodil"); Lay(); }, 0f, 2f);
            c.Beside(async b => { await Noticed(b, () => DaffodilAt, 5f, 1f, 20f); await b.Until(() => up.Uses > 0 || !Among(b.Room, "studio_1996")); if (up.Uses == 0) G.Run?.Mind.Note(Habit.CARE, false, "c3.10.return"); });
        }
    }
}
