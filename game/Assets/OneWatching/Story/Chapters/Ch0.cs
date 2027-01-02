using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
namespace OneWatching
{
    /// <summary>Chapter 0, "11 Views". Fifty seconds of being adored, then a room with a line of warm light under the door.</summary>
    public sealed partial class Ch0 : Chapter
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
            var stand = StoryContext.At("studio_pedestal"); Vector3 glass = stand.Pos + stand.Forward * 0.62f; bool rows = false, refused = false; float claps = 1f, full = 1f; Transform house = c.S.Point("house", StoryContext.Up("studio_audience", 1.4f), Quaternion.identity);
            c.Spawn(c.NG ? "name_tag_8" : "name_tag_7", stand.Pos + Vector3.up * 1.22f + stand.Forward * 0.2f, stand.Yaw, "cold_name_tag"); c.OnLeave(() => c.S.Place("ricky", null)); c.OnLeave(() => PlanLamps.Set("st_front_l st_front_r st_top st_side_l st_side_r st_house applause", 1f)); c.OnLeave(() => PlanLamps.Set("st_window", 0f));
            int applause = c.Loop("applause_loop", house, 1f, 40f); c.Objective("c0_01_ui_01"); using var wait = c.Goal("wait", "hold_still"); Hands(c, stand);

            // the crowd answers every flinch, and every five seconds of obedience
            c.Beside(async b =>
            {
                var still = StillMeter.For(b.Diff); float cheer = 5f, sorry = -9f, away = 0f, held = 0f; bool first = true, told = false; int moved = 0;
                while (!rows)
                {
                    if (still.Tick(b.Me, G.Player?.LookDir ?? Vector3.forward, b.Dt)) { cheer = 5f; if (b.Now - sorry > 2.6f) { sorry = b.Now; told = true; if (++moved == 2) G.UI?.Toast(StoryContext.T("c0_01_ui_02"), 3f); b.Sfx("crowd_aww", house.position); b.Caption("c0_01_crowd_01", house.position); if (first && b.S.BeatTime > 7f) { first = false; b.TrySay("c0_01_ricky_02"); } } }
                    else if (still.StillSeconds > cheer) { cheer += 7f; b.Sfx("crowd_cheer", house.position); b.Caption("c0_01_crowd_02", house.position); }
                    // they hold it with him: the hall goes thin while he does, and is glad when he lets go
                    if (G.Player is { HoldingBreath: true }) held += b.Dt; else { if (held > 1.2f && b.Now - sorry > 2.6f) { b.Sfx("crowd_cheer", house.position); b.Caption("c0_01_crowd_02", house.position); } held = 0f; }
                    full = Mathf.MoveTowards(full, held > 0f ? 0.18f : 1f, b.Dt * (held > 0f ? 0.9f : 2.2f)); G.Audio?.LoopParam(applause, full, 1f);
                    // looking away counts only when it is clear that it matters
                    float was = away; away = told && Vector3.Angle(G.Player?.LookDir ?? stand.Forward, stand.Forward) > 40f ? away + b.Dt : 0f; if (was < 2f && away >= 2f) { refused = true; b.Refuse(); }
                    await b.Frame();
                }
            });
            c.Timeline((1.8f, () => c.SayOver("c0_01_ricky_01")), (17f, () => G.UI?.Toast("[" + GameInput.Label(GameAction.HoldBreath) + "] " + StoryContext.T("c0_01_ui_03"), 5f)), (28f, () => { c.Hush(); c.SayOver("c0_01_ricky_03"); }));
            await c.Wait(35f);

            // rows go dark from the back, and the love goes with them
            rows = true; if (!refused) G.Run?.Mind.Note(Habit.OBEY, true, "c0.01.still"); c.Music(MusicState.None, 1.2f); G.World?.ShutRows(stand.Pos, 5f, 0f, null);
            c.Timeline((0.7f, () => PlanLamps.Set("st_house", 0f)), (1.4f, () => PlanLamps.Set("applause", 0f)), (2.1f, () => PlanLamps.Set("st_side_l", 0f)), (2.8f, () => PlanLamps.Set("st_side_r", 0f)), (3.5f, () => PlanLamps.Set("st_top", 0f)), (4.2f, () => PlanLamps.Set("st_front_r", 0f)), (4.9f, () => { PlanLamps.Set("st_front_l", 0f); PlanLamps.Set("st_window", 1f); }));
            for (float t = 0; t < 4f; t += c.Dt) { claps = 1f - t / 4f; G.Audio?.LoopParam(applause, full * claps * claps, 1f); await c.Frame(); }
            G.Audio?.LoopParam(applause, 0f, 1f); G.Enemies?.SetCrowd("none"); c.Caption("c0_01_crowd_03", house.position, 4f);
            for (int i = 0; i < 6; i++) { c.Sfx("clap_single", Vector3.Lerp(house.position, glass, i / 7f), 0.85f, 1f - i * 0.012f); await c.Wait(0.62f + i * 0.09f); }

            // a hand from outside, flat on the glass with the fingers up; a red dot; a number; a breath
            Vector3 palm = glass + Vector3.up * 1.42f + Quaternion.Euler(0, stand.Yaw, 0) * Vector3.right * 0.24f, from = palm + stand.Forward * 0.5f; var hand = c.Spawn("porcelain_hand", from, stand.Yaw, "cold_hand"); if (hand) hand.transform.rotation = Quaternion.LookRotation(Vector3.up, stand.Forward);
            for (float t = 0; t < 0.9f; t += c.Dt) { if (hand) hand.transform.position = Vector3.Lerp(from, palm, Mathf.SmoothStep(0f, 1f, t / 0.9f)); await c.Frame(); }
            if (hand) hand.transform.position = palm; c.Sfx("glass_tap", palm, 0.7f); await c.Wait(1.5f);
            c.Sfx("lens", glass + Vector3.up * 1.95f); await c.Wait(.7f); var dot = Kit.Dot(c, "red_dot", .009f, new Color(1f, .07f, .05f)).at; dot.SetPositionAndRotation(glass + Vector3.up * 1.95f + stand.Forward * .3f, Quaternion.LookRotation(stand.Forward)); const string glow = "glass_red"; PlanLamps.Set(glow, 1f); c.OnLeave(() => PlanLamps.Set(glow, 0f)); await c.Wait(.6f);
            c.S.Count.Snap(1); c.Live(true); await c.Wait(2.6f); c.Sfx("breath_in_close", glass + Vector3.up * 2f); await c.Wait(1.7f);
            c.Live(false); await c.Fade(1f, 0f); G.Audio?.StopLoop(applause, 0f); await c.Wait(1.1f);
        }
        /// <summary>Two white, careful hands on the shoulders. Twice they put him straight, by a finger's breadth. Whoever turns round finds them gone, and nobody there; they are back when he is good again.</summary>
        static void Hands(StoryContext c, Layout.Anchor stand) => c.Beside(async b =>
        {
            Transform One(string id, bool left) { var g = b.Spawn("porcelain_hand", stand.Pos, stand.Yaw, id); if (!g) return null; if (left) g.transform.localScale = Vector3.Scale(g.transform.localScale, new Vector3(-1f, 1f, 1f)); return g.transform; }
            var l = One("cold_shoulder_l", true); var r = One("cold_shoulder_r", false); if (!l || !r) return; var face = Quaternion.Euler(0f, stand.Yaw, 0f); var lie = face * Quaternion.Euler(24f, 0f, 0f); float on = 1f, press = 0f; int put = 0; bool shown = true;
            while (true)
            {
                var p = G.Player; if (p == null) return; bool good = Vector3.Angle(Vector3.ProjectOnPlane(p.LookDir, Vector3.up), stand.Forward) < 58f; on = Mathf.MoveTowards(on, good ? 1f : 0f, b.Dt * (good ? 0.9f : 3.2f)); press = Mathf.MoveTowards(press, 0f, b.Dt * 1.1f);
                if (put < 2 && on >= 1f && b.S.BeatTime > (put == 0 ? 12.5f : 22f)) { put++; press = 1f; p.NudgeView(put == 1 ? 1.5f : -1.1f, 0.5f, 0.5f); b.Sfx("cloth_move", p.EyePos + Vector3.down * 0.25f, 0.45f); }
                bool show = on > 0.02f; if (show != shown) { shown = show; l.gameObject.SetActive(show); r.gameObject.SetActive(show); }
                if (show)
                {
                    float k = Mathf.SmoothStep(0f, 1f, on), turn = put == 1 ? press : -press; Vector3 at = new Vector3(p.EyePos.x, p.EyePos.y - 0.235f, p.EyePos.z) + stand.Forward * Mathf.Lerp(-0.4f, 0.09f, k) + Vector3.down * ((1f - k) * 0.12f + press * 0.008f); Vector3 side = face * Vector3.right;
                    l.SetPositionAndRotation(at - side * 0.215f + stand.Forward * (turn * 0.018f), lie * Quaternion.Euler(0f, 9f, 6f)); r.SetPositionAndRotation(at + side * 0.215f - stand.Forward * (turn * 0.018f), lie * Quaternion.Euler(0f, -9f, -6f));
                }
                await b.Frame();
            }
        });

        // ---- c0.02 : three refreshes, one comment
        static async Awaitable Refresh(StoryContext c)
        {
            if (!c.Loading) { if (G.UI != null) await G.UI.Title("", StoryContext.T("story_ui_ch0"), 3f, c.Token); await c.Fade(0f, 1.6f); }
            var room = new Around(c); bool said = false, open = false;
            c.Beside(async b => { await b.Wait(2.4f); Shade(b, true); b.Sfx("knock_soft", Bedroom.Door + Vector3.up * 1.3f); await b.Wait(0.9f); await b.Say("c0_02_mom_01"); await b.Say("c0_02_danny_01", 0.1f); await b.Say("c0_02_mom_02"); Shade(b, false); await b.Wait(0.8f); said = true; room.Last = Mathf.Max(room.Last, b.Now - 3f); });
            // his hands are on the keys, so that is where his work is. Everything else in the room can wait, and is worth a look
            var things = new List<StorySpot> { c.Spot("monitor", Around.Seen(0f, 0.92f, 0.6f), "c0_02_ui_07", _ => { open = true; c.Sfx("mouse_click", Bedroom.Lens, 0.5f); }, once: false) }; things.AddRange(room.Things()); await c.Desk(things, () => said && (open || c.Now - room.Last > 7f));
            c.Probe("room", room.Touched);

            int refreshed = 0; bool landed = false, opened = false, away = false; float again = 0f; var news = new Queue<string>(); await c.Say("c0_02_danny_02", 0.5f);
            var args = new PageArgs { Item = c.Runs, MayComment = () => refreshed >= 3 && c.Now >= again && c.S.Mom.UntilChat(c.Now) <= 0f, Event = news.Enqueue };
            async Awaitable Listen(StoryContext b)
            {
                bool hovered = false, alone = false; float landedAt = 0f;
                while (!opened || refreshed < 3)
                {
                    if (news.Count == 0) { if (landed && b.Now - landedAt > 45f) news.Enqueue("comment_open"); await b.Frame(); continue; } // he reads it either way
                    string e = news.Dequeue(); if (e.StartsWith("refresh", StringComparison.Ordinal)) refreshed++;
                    if (e.StartsWith("refresh", StringComparison.Ordinal) && refreshed <= 3) { b.Sfx("mouse_click", Bedroom.Lens, 0.5f); await b.Wait(0.8f); await b.Say(refreshed == 1 ? b.NG ? "c0_02_danny_11" : "c0_02_danny_03" : refreshed == 2 ? "c0_02_danny_04" : "c0_02_danny_05"); if (refreshed == 3 && !landed && b.S.Mom.UntilChat(b.Now) > 6f) { away = alone = true; b.Beside(async x => { await x.Wait(2.5f); await x.Say("c0_02_danny_07"); await x.Say("c0_02_danny_08"); }); } }
                    else if (e == "subs" && !hovered) { hovered = true; await b.Say("c0_02_danny_06"); }
                    else if (e == "idle_refresh" && !alone) { alone = true; await b.Say("c0_02_danny_07"); await b.Say("c0_02_danny_08"); }
                    else if (e == "comment" && !landed) { landed = true; landedAt = b.Now; b.S.Mom.Chat(b.Now); }
                    else if (e == "comment_open") { if (!landed) b.S.Mom.Chat(b.Now); landed = opened = true; await b.Wait(1.6f); await b.Say("c0_02_danny_09"); await b.Say("c0_02_danny_10"); }
                }
                await b.Wait(0.9f);
            }
            await c.Race(b => Channel(b, args, () => landed, news, () => away, Meanwhile), Listen);

            // nothing comes, so he pushes the keyboard away and has his room again, until the machine makes its small sound or he cannot leave it alone
            async Awaitable Meanwhile(StoryContext b)
            {
                away = open = false; await b.Desk(things, () => open || b.S.Mom.UntilChat(b.Now) <= 0f && !b.S.Speaking); args.Refreshed = 3; again = b.Now + 1.4f;
            }
        }
        /// <summary>His channel page. When the interface has no such page, the monitor itself can be clicked.</summary>
        static async Awaitable Channel(StoryContext c, PageArgs args, Func<bool> landed, Queue<string> news, Func<bool> away, Func<StoryContext, Awaitable> room)
        {
            while (G.UI != null)
            {
                bool none = false; using (c.Goal("choose", "channel")) await c.Race(async b => { try { await G.UI.Page("channel", args, b.Token); } catch (NotSupportedException) { none = true; } }, async b => await b.Until(() => away()));
                if (none) break; if (away()) await room(c); else await c.Frame();
            }
            int n = 0; var button = c.Spot("refresh", Bedroom.Lens + Vector3.down * 0.3f, "c0_02_ui_07", _ => news.Enqueue("refresh:" + ++n), once: false);
            c.Beside(async b => { await b.Until(args.MayComment); if (landed()) return; var l = G.Lines.Get("c0_02_chat_01"); G.UI?.Toast(l.User + "\n" + l.Text, 8f); news.Enqueue("comment"); await b.Wait(4f); news.Enqueue("comment_open"); });
            await c.Desk(new[] { button }, () => false);
        }
    }
}
