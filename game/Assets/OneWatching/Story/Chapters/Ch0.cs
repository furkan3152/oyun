using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
namespace OneWatching
{
    /// <summary>Chapter 0, "11 Views". Fifty seconds of being adored, then a room with a line of warm light under the door.</summary>
    public sealed class Ch0 : Chapter
    {
        public override string Id => "ch0"; public override int Order => 0;
        public override IEnumerable<Beat> Beats()
        {
            yield return new Beat { Id = "c0.01_cold_open", Setup = ColdOpenSetup, Run = ColdOpen, End = c => { G.UI?.Objective(null, "", null); c.S.ForgetObjective(); } };
            yield return new Beat { Id = "c0.02_refresh", Checkpoint = true, Setup = c => Room(c), Run = Refresh };
            yield return new Beat { Id = "c0.03_go_live", Setup = c => Room(c), Run = GoLive, End = Packed, Assume = Packed };
        }

        // ---- c0.01 : they are playing, and obeying, before there is a menu
        static void ColdOpenSetup(StoryContext c)
        {
            c.Stage(new Stage { At = "studio_pedestal", View = ViewMode.First, Light = LightPreset.Flashback1996, Music = MusicState.Flashback, Crowd = "audience_1996", Era = Era.Y1996, Live = false, Flashlight = false, Viewers = 1 });
            c.Allow(false, true, false, false, false, true); c.Cage(StoryContext.Pos("studio_pedestal"), 0.34f); c.S.Place("ricky", c.S.Point("host", StoryContext.Up("studio_window", 1.6f) + Vector3.left * 2.4f, Quaternion.identity));
        }
        static async Awaitable ColdOpen(StoryContext c)
        {
            var stand = StoryContext.At("studio_pedestal"); Vector3 glass = stand.Pos + stand.Forward * 0.62f; bool rows = false; float claps = 1f; Transform house = c.S.Point("house", StoryContext.Up("studio_audience", 1.4f), Quaternion.identity);
            var tag = c.Spawn(c.NG ? "name_tag_8" : "name_tag_7", stand.Pos + Vector3.up * 1.22f + stand.Forward * 0.2f, stand.Yaw, "cold_name_tag"); c.OnLeave(() => c.S.Place("ricky", null));
            int applause = c.Loop("applause_loop", house, 1f, 40f); c.Objective("c0_01_ui_01"); using var wait = c.Goal("wait", "hold_still");

            // the crowd answers every flinch, and every five seconds of obedience
            c.Beside(async b =>
            {
                var still = StillMeter.For(b.Diff); float cheer = 5f, sorry = -9f, away = 0f; bool first = true, told = false;
                while (!rows)
                {
                    if (still.Tick(b.Me, G.Player?.LookDir ?? Vector3.forward, b.Dt)) { cheer = 5f; if (b.Now - sorry > 2.6f) { sorry = b.Now; told = true; b.Sfx("crowd_aww", house.position); b.Caption("c0_01_crowd_01", house.position); if (first && b.S.BeatTime > 7f) { first = false; b.TrySay("c0_01_ricky_02"); } } }
                    else if (still.StillSeconds > cheer) { cheer += 7f; b.Sfx("crowd_cheer", house.position); b.Caption("c0_01_crowd_02", house.position); }
                    // looking away counts only when it is clear that it matters
                    float was = away; away = told && Vector3.Angle(G.Player?.LookDir ?? stand.Forward, stand.Forward) > 40f ? away + b.Dt : 0f; if (was < 2f && away >= 2f) b.Refuse();
                    await b.Frame();
                }
            });
            c.Timeline((1.8f, () => c.SayOver("c0_01_ricky_01")), (9f, () => G.UI?.Toast(StoryContext.T("c0_01_ui_02"), 4f)), (17f, () => G.UI?.Toast(StoryContext.T("c0_01_ui_03"), 4f)), (28f, () => { c.Hush(); c.SayOver("c0_01_ricky_03"); }));
            await c.Wait(35f);

            // rows go dark from the back, and the love goes with them
            rows = true; c.Music(MusicState.None, 1.2f); G.World?.AddLamp("cold_spot", stand.Pos + Vector3.up * 3.7f, Vector3.down, new Color(1f, 0.84f, 0.5f), 1.3f, 6f, 34f); c.OnLeave(() => G.World?.RemoveLamp("cold_spot")); G.World?.ShutRows(stand.Pos, 5f, 0f, null);
            for (float t = 0; t < 4f; t += c.Dt) { claps = 1f - t / 4f; G.Audio?.LoopParam(applause, claps * claps, 1f); await c.Frame(); }
            G.Audio?.LoopParam(applause, 0f, 1f); G.Enemies?.SetCrowd("none"); c.Caption("c0_01_crowd_03", house.position, 4f);
            for (int i = 0; i < 6; i++) { c.Sfx("clap_single", Vector3.Lerp(house.position, glass, i / 7f), 0.85f, 1f - i * 0.012f); await c.Wait(0.62f + i * 0.09f); }

            // a hand, a red dot, a number, a breath
            Vector3 palm = glass + Vector3.up * 1.52f + Quaternion.Euler(0, stand.Yaw, 0) * Vector3.right * 0.24f; var hand = c.Spawn("porcelain_hand", palm + stand.Forward * 0.5f, stand.Yaw + 180f, "cold_hand");
            for (float t = 0; t < 0.9f; t += c.Dt) { if (hand) hand.transform.position = Vector3.Lerp(palm + stand.Forward * 0.5f, palm, Mathf.SmoothStep(0f, 1f, t / 0.9f)); await c.Frame(); }
            if (hand) hand.transform.position = palm; c.Sfx("glass_tap", palm, 0.7f); await c.Wait(1.5f);
            G.World?.AddLamp("cold_rec", glass + Vector3.up * 1.95f + stand.Forward * 0.35f, -stand.Forward, new Color(1f, 0.05f, 0.03f), 0.5f, 1.1f); c.OnLeave(() => G.World?.RemoveLamp("cold_rec")); c.Sfx("lens", glass + Vector3.up * 1.95f); await c.Wait(1.3f);
            c.S.Count.Snap(1); c.Live(true); await c.Wait(2.6f); c.Sfx("breath_in_close", glass + Vector3.up * 2f); await c.Wait(1.7f);
            c.Live(false); await c.Fade(1f, 0f); G.Audio?.StopLoop(applause, 0f); await c.Wait(1.1f);
        }

        // ---- Danny's room
        static void Room(StoryContext c)
        {
            c.Stage(new Stage { Set = "bedroom", Pos = Bedroom.Chair, Yaw = 180f, View = ViewMode.Webcam, Light = LightPreset.Open, Music = MusicState.None, Live = false, Flashlight = false }); c.Allow(false, false, false, false, false, false); Bedroom.Enter(c);
            c.LoopAt("amb_pc_fan", Bedroom.Lens, 0.35f, 6f); c.LoopAt("amb_kitchen_far", Bedroom.Hall, 0.5f, 14f);
        }

        // ---- c0.02 : three refreshes, one comment
        static async Awaitable Refresh(StoryContext c)
        {
            if (!c.Loading) { if (G.UI != null) await G.UI.Title("", StoryContext.T("story_ui_ch0"), 3f, c.Token); await c.Fade(0f, 1.6f); }
            await c.Wait(2.4f); c.Sfx("knock_soft", Bedroom.Door + Vector3.up * 1.3f); await c.Wait(0.9f); await c.Say("c0_02_mom_01"); await c.Say("c0_02_danny_01", 0.1f); await c.Say("c0_02_mom_02"); await c.Wait(0.8f);
            int refreshed = 0; bool landed = false, opened = false; var news = new Queue<string>(); await c.Say("c0_02_danny_02", 0.5f);
            var args = new PageArgs { Item = c.Runs, MayComment = () => refreshed >= 3 && c.S.Mom.UntilChat(c.Now) <= 0f, Event = news.Enqueue };
            async Awaitable Listen(StoryContext b)
            {
                bool hovered = false, alone = false; float landedAt = 0f;
                while (!opened || refreshed < 3)
                {
                    if (news.Count == 0) { if (landed && b.Now - landedAt > 45f) news.Enqueue("comment_open"); await b.Frame(); continue; } // he reads it either way
                    string e = news.Dequeue(); if (e.StartsWith("refresh", StringComparison.Ordinal)) refreshed++;
                    if (e.StartsWith("refresh", StringComparison.Ordinal) && refreshed <= 3) { b.Sfx("mouse_click", Bedroom.Lens, 0.5f); await b.Wait(0.8f); await b.Say(refreshed == 1 ? b.NG ? "c0_02_danny_11" : "c0_02_danny_03" : refreshed == 2 ? "c0_02_danny_04" : "c0_02_danny_05"); }
                    else if (e == "subs" && !hovered) { hovered = true; await b.Say("c0_02_danny_06"); }
                    else if (e == "idle_refresh" && !alone) { alone = true; await b.Say("c0_02_danny_07"); await b.Say("c0_02_danny_08"); }
                    else if (e == "comment" && !landed) { landed = true; landedAt = b.Now; b.S.Mom.Chat(b.Now); }
                    else if (e == "comment_open") { if (!landed) b.S.Mom.Chat(b.Now); landed = opened = true; await b.Wait(1.6f); await b.Say("c0_02_danny_09"); await b.Say("c0_02_danny_10"); }
                }
                await b.Wait(0.9f);
            }
            await c.Race(b => Channel(b, args, () => landed, news), Listen);
        }
        /// <summary>His channel page. When the interface has no such page, the monitor itself can be clicked.</summary>
        static async Awaitable Channel(StoryContext c, PageArgs args, Func<bool> landed, Queue<string> news)
        {
            using (c.Goal("choose", "channel"))
                while (G.UI != null)
                {
                    try { await G.UI.Page("channel", args, c.Token); } catch (NotSupportedException) { break; }
                    await c.Frame();
                }
            int n = 0; var button = c.Spot("refresh", Bedroom.Lens + Vector3.down * 0.3f, "c0_02_ui_07", _ => news.Enqueue("refresh:" + ++n), once: false);
            c.Beside(async b => { await b.Until(args.MayComment); if (landed()) return; var l = G.Lines.Get("c0_02_chat_01"); G.UI?.Toast(l.User + "\n" + l.Text, 8f); news.Enqueue("comment"); await b.Wait(4f); news.Enqueue("comment_open"); });
            await c.Desk(new[] { button }, () => false);
        }

        // ---- c0.03 : three things in a bag, one of them still in its shrink-wrap
        static readonly string[] titles = { "c0_03_ui_17", "c0_03_ui_18", "c0_03_ui_19" };
        static async Awaitable GoLive(StoryContext c)
        {
            if (c.Loading) await c.Wait(1f);
            c.Beside(MomsLight); int have = 0; var line = new Queue<string>();
            StorySpot Thing(string item, string prop, Vector3 at, string prompt, Action also) => c.Spot(item, at, prompt, _ => { have++; G.Game?.AddItem(item); c.Sfx("bag_in", at); var go = G.World?.Prop(prop); if (go) { go.SetActive(false); c.OnLeave(() => { if (go) go.SetActive(true); }); } G.Player?.PlayAnim("desk_reach"); also(); c.S.Progress(); });
            var things = new List<StorySpot>
            {
                Thing("camera", "bedroom_camera", Bedroom.Camera, "story_ui_take_camera", () => line.Enqueue("c0_03_danny_03")), Thing("power_bank", "bedroom_powerbank", Bedroom.PowerBank, "story_ui_take_bank", () => line.Enqueue("c0_03_danny_04")),
                // nobody mentions the shrink-wrap. The box is legible for as long as it takes to put it in a bag
                Thing("auto_follow_rig", "bedroom_rig", Bedroom.Rig, "story_ui_take_rig", () => { c.Sfx("shrink_wrap", Bedroom.Rig); G.UI?.Toast(StoryContext.T("c0_03_note_01"), 3.2f); }),
                c.Spot("bedroom_phone", Bedroom.Phone, "story_ui_open_phone", _ => G.UI?.OpenPhone(PhonePage.Gallery), once: false),
            };
            bool tapped = false; Action<string> album = id => { if (id == "album_normal" && !tapped) { tapped = true; line.Enqueue("c0_03_danny_05"); } }; Ev.Interacted += album; c.OnLeave(() => Ev.Interacted -= album); c.Allow(false, false, false, false, true, false);
            c.Beside(async b => { while (true) { if (line.Count > 0) await b.Say(line.Dequeue()); else await b.Frame(); } });
            c.Beside(async b => { await b.Wait(1.2f); G.UI?.Toast(StoryContext.T("c0_03_ui_03") + "\n" + StoryContext.T("c0_03_ui_04"), 7f); await b.Say("c0_03_crowd_01"); await b.Say("c0_03_danny_01"); await b.Say("c0_03_danny_02"); await b.Until(() => have >= 2); await b.MomMaySpeak(); await b.Say("c0_03_mom_01"); });

            c.Objective("c0_03_ui_01", hint: "c0_03_ui_02"); await c.Desk(things, () => have >= 3); c.Done(); if (G.UI != null && G.UI.PhoneOpen) G.UI.ClosePhone(); await c.Until(() => line.Count == 0 && !c.S.Speaking);
            c.Probe("album", tapped); await c.Say("c0_03_danny_07"); await c.MomMaySpeak(); await c.Say("c0_03_mom_03"); await c.Say("c0_03_danny_08"); await c.Wait(0.6f);

            var options = new List<string>(titles); int last = G.Game?.Meta("ending_last", 0) ?? 0; if (last > 0) options.Add("c0_03_ui_" + (19 + last)); // one title he has earned
            G.UI?.Toast(StoryContext.T("c0_03_ui_16"), 6f); c.Timeline((4f, () => { if (!c.S.Speaking) c.SayOver("c0_03_mom_02"); }));
            int pick = await c.Choose(options.ToArray()); c.Set("title", options[pick]); c.Remember("title", options[pick]); await c.Say("c0_03_danny_06"); await c.Say("c0_03_danny_09");
            await c.Choose(new[] { "c0_03_ui_28" }); c.Sfx("ui_go"); await c.Fade(1f, 0.9f);
        }
        /// <summary>After a minute and a half of nothing the light under the door goes out. Then somebody thinks better of it.</summary>
        static async Awaitable MomsLight(StoryContext c)
        {
            while (true) { await c.Idle(90f); c.Sfx("light_switch_far", Bedroom.Hall, 0.6f); Bedroom.DoorLight(0f); await c.Wait(9f); c.Sfx("light_switch_far", Bedroom.Hall, 0.6f); Bedroom.DoorLight(1f); await c.Until(() => GameInput.IdleSeconds < 5f); }
        }
        static void Packed(StoryContext c)
        {
            foreach (var i in new[] { "camera", "power_bank", "auto_follow_rig" }) if (G.Game != null && G.Game.ItemCount(i) == 0) G.Game.AddItem(i);
            c.Set("rig_in_bag", true); if (c.Get("title", "") == "") c.Set("title", titles[0]);
        }
    }
}
