using System;
using System.Collections.Generic;
using UnityEngine;
namespace OneWatching
{
    // One man's thirty-two years on a desk, and a chair that is still warm.
    public sealed partial class Ch4a
    {
        static readonly string[] monitors = { "monitor_1", "monitor_2", "monitor_3", "monitor_4", "monitor_5", "monitor_6", "monitor_7", "monitor_8" }; static readonly int[] middle = { 1, 2, 5, 6 };
        static Vector3 Monitor(int i) => Off("security_monitors", (i % 4 - 1.5f) * 1.24f, .45f, 2.2f - i / 4 * .88f);
        static void Watch(params string[] cams) { for (int i = 0; i < monitors.Length && i < cams.Length; i++) G.World?.ShowCamera(monitors[i], cams[i]); }
        static readonly string[] rounds = { "cam_6", "cam_8", "cam_10", "cam_3", "cam_16", "cam_1", "cam_8", "cam_17" };
        /// <summary>Things on the desk and the shelf, side by side as he left them.</summary>
        static Vector3 OnDesk(float right, float ahead) => Off("security_desk", right, ahead, .762f);
        static Vector3 PropAt(string id, Vector3 other) { if (G.Layout != null) foreach (var p in G.Layout.Props) if (p.Id == id) return p.Pos; return other; }
        static Vector3 Card => OnDesk(-.6f, .835f); static Vector3 Bill => OnDesk(-.15f, .445f); static Vector3 Book => OnDesk(.28f, .435f); static Vector3 Cup => OnDesk(.78f, 1f); // the switches take up the middle of it: paper lies in front of them
        /// <summary>LOST & FOUND: the carton on the third board of his shelf, in the shelf's own frame.</summary>
        static Vector3 OnShelf(float along, float up, float out_ = 0f) { if (G.Layout != null) foreach (var p in G.Layout.Props) if (p.Id == "security_shelf_metal_1") return p.Pos + Quaternion.Euler(0f, p.Yaw, 0f) * new Vector3(along, up, out_); return Off("security_monitors", -5.4f, 0f, up); }

        static void OfficeSetup(StoryContext c)
        {
            Night(c, "gallery_s", 30000); if (c.Me.y > 3f || c.Loading) { G.World?.Hazards?.Vacuums(false); G.World?.Hazards?.Toys(false); } Watch(rounds); Desk(c);
        }
        /// <summary>What lies on his desk. Nobody clears it away tonight.</summary>
        internal static void Desk(StoryContext c)
        {
            float yaw = StoryContext.At("security_desk").Yaw; void Put(string type, string id, Vector3 at, float turn = 0f) { if (G.World != null && !G.World.Prop(id) && AssetCatalog.Has<GameObject>(type)) c.Spawn(type, at, yaw + turn, id, true); }
            Put("desk_phone", "gary_phone", OnDesk(-.66f, 1.01f), 172f); Put("postit", "gary_card", Card + Vector3.up * .001f, 176f); Put("note_phonebill", "gary_bill", Bill, 168f); Put("security_logbook", "gary_log", Book, 182f); Put("pen", "gary_pen", Book + Vector3.up * .02f, 214f);
            Put("glasses", "gary_glasses", OnDesk(-.4f, .44f), 12f); Put("kettle", "gary_kettle", OnDesk(1.17f, .49f), 214f); // he has put them down with the lenses away from him, as he would pick them up again
            bool eaten = c.Get("yogurt", "") == "eaten"; if (eaten && G.World?.Prop("gary_yogurt")) G.World.Despawn("gary_yogurt"); Put(eaten ? "yogurt_eaten" : "yogurt", eaten ? "gary_yogurt_eaten" : "gary_yogurt", Cup, 202f); // his name is on it and looks at the chair, and the spoon is his too
            if (c.Get("rabbit", "") == "box") Put("plush_bunny", "lost_rabbit", OnShelf(.42f, 1.946f), 90f); // somebody has set it upright
            float shelf = 90f; Put("umbrella", "lost_umbrella", OnShelf(.42f, 1.946f, -.17f), shelf + 90f); Put("glove", "lost_glove", OnShelf(.63f, 1.946f, .05f), shelf - 24f); // years old, both of them, and it sits between them
        }

        // ---- c4.04
        static async Awaitable Office(StoryContext c)
        {
            c.Objective("c4_04_ui_05", "security_desk", "c4_04_ui_05_hint"); var above = StoryContext.Up("security_desk", 4.3f); bool sat = false; int watched = 0;
            using (c.Goal("goto", "security_desk", StoryContext.Pos("security_desk"), 1.8f)) await c.Until(() => c.Room == "security"); if (c.Speedrun) { c.Done(); return; } // the door stood ajar, and the desk is his
            var chair = G.World?.Prop(Chair); c.Beside(async b => { if (!chair) return; float v = 46f; b.Sfx("steps_above", above, .8f); while (v > 0f) { chair.transform.Rotate(0f, v * b.Dt, 0f, Space.World); v -= 17f * b.Dt; await b.Frame(); } b.Sfx("switch_click", chair.transform.position + Vector3.up * .4f, .25f); for (int i = 1; i <= 3; i++) { await b.Wait(1.5f); b.Sfx("steps_above", above + (StoryContext.Pos("gallery_e") - StoryContext.Pos("gallery_w")).normalized * (i * 4f), .8f - i * .2f); } });
            await c.Until(() => c.Near(ChairAt(), 2.3f), 9f); await c.Say("c4_04_danny_09");

            // the desk
            bool roster = false; var list = PropAt("note_9", OnDesk(.65f, .57f)); var paper = c.Spot("roster", list + Vector3.up * .05f, "ui_player_take", s => { roster = true; Read("note_09"); c.Beside(async b => { await b.Until(() => G.UI == null || !G.UI.PhoneOpen, 25f); await b.Wait(.5f); await b.Say("c4_04_danny_02"); await b.Wait(.4f); await b.Say("c4_04_danny_03"); }); }, 0f, 1.9f);
            var ring = c.Spot("gary_card", Card + Vector3.up * .05f, "ui_player_take", s => Read("c4_04_note_01"), 0f, 1.7f); var due = c.Spot("gary_bill", Bill, "ui_player_take", s => Read("c4_04_note_03"), 0f, 1.7f); var log = c.Spot("gary_log", Book, "ui_player_take", s => Read("c4_04_note_02"), 0f, 1.7f);
            var meal = c.Spot("gary_yogurt", Cup + Vector3.up * .05f, "c4_04_ui_04", s => { c.Keep("yogurt", "eaten"); c.Sfx("eat_crunch", c.InFront(), .3f, .7f); Desk(c); c.Beside(async b => { await b.Until(() => !b.S.Speaking, 8f); await b.Say("c4_04_danny_08"); }); }, .8f, 1.7f);
            if (c.Get("yogurt", "") == "") c.Beside(async b => { await b.LookAt(Cup, 1f, 9f); if (b.Get("yogurt", "") == "") b.Keep("yogurt", "seen"); });
            c.Extras("desk", ring, due, log, meal); c.Beside(async b => { await b.LookAt(OnShelf(.38f, 1.66f), .5f, 14f); G.UI?.Toast(StoryContext.T("c4_04_ui_02"), 3f); });
            void Read(string id) { c.Sfx("paper_slide", c.InFront(), .7f); G.UI?.AddNote(id); G.UI?.ShowNote(id); }

            // The recordings of this night. Whoever does nothing gets them all the same.
            float quiet = c.Now; string[] labels = StoryContext.T("c4_04_ui_03").Split('\n'); bool next = false; var recorder = new StorySpot("recorder", () => Off("security_monitors", 0f, .1f, 1.0f), () => StoryContext.T("story_ui_play") + ": " + labels[Mathf.Min(watched, labels.Length - 1)].Trim()) { Once = false, Range = 2.6f, Used = _ => next = true, When = () => !sat && watched < 2 }.Add(); c.OnLeave(recorder.Dispose);
            c.Clip("N09", () => Monitor(5) + Vector3.up * .4f, 26f, 8f); using var film = new Filmed(c, 0f, false); // no camera of this house has Danny on it tonight
            if (!roster) { using var g = c.Goal("interact", "roster", paper.Focus, 1.9f); await c.Until(() => roster || next, 25f); await c.Until(() => !c.S.Speaking && (G.UI == null || !G.UI.PhoneOpen), 20f); }
            while (watched < 2)
            {
                quiet = c.Now; using (c.Goal("interact", "recorder", recorder.Focus, 2.4f)) await c.Until(() => next || c.Room == "security" && c.Now - quiet > (watched == 0 ? 40f : 14f)); next = false; sat = true; if (labels.Length > watched) G.UI?.Toast(labels[watched].Trim(), 5f);
                if (watched == 0) { c.Viewers(33000, 40f); c.ChatAt((6f, "c4_04_chat_01"), (10f, "c4_04_chat_02"), (13f, "c4_04_chat_07"), (17f, "c4_04_chat_08"), (20f, "c4_04_chat_09")); } else c.ChatAt((3f, "c4_04_chat_06"), (9f, "c4_04_chat_03"), (24f, "c4_04_chat_10"));
                await Recording(c, watched); watched++; sat = false;
            }
            Watch("cam_8", "cam_8", "cam_8", "cam_8", "cam_8", "cam_8", "cam_8", "cam_8"); await c.Wait(1f); await c.Say("c4_04_danny_10"); if ((G.Game?.Sanity ?? 100f) < 45f) { c.Chat("c4_04_chat_04"); c.Beside(async b => { await b.Until(() => !b.S.Speaking); await b.Wait(2f); await b.Say("c4_04_danny_07"); }); } c.FromHer("c4_04_chat_05", 4f); c.Done(); await c.Wait(3f);
        }

        /// <summary>The house has filmed him all night. There is a hallway, and a flashlight that goes through it at the height of a chest, and stops where he stopped.</summary>
        static async Awaitable Recording(StoryContext c, int n)
        {
            string cam = n == 0 ? "cam_2" : "cam_5"; Vector3 from, stop, to; if (n == 0) { stop = Off("panel_bellamys", .15f, -.55f); from = Off("panel_bellamys", .3f, -5.6f); to = Off("panel_bellamys", 2.2f, -3.4f); } else { stop = Off("volt_tvwall", -.6f, -1.6f); from = Off("volt_center", -3.4f, -2.2f); to = Off("volt_tvwall", 5.6f, -2.6f); }
            if (G.Layout != null && G.Layout.Cameras.TryGetValue(cam, out var k)) { cam = "taped_" + (n + 1); G.World?.AddCamera(cam, k.Pos, k.Look, 66f); } // a tape needs no lens that has current now
            c.Sfx("vhs_button", Off("security_monitors", 0f, .2f, 1f), .8f); await c.Wait(.5f); c.Sfx("vhs_play", Monitor(5), .8f); int hiss = c.LoopAt("vhs_noise_loop", Monitor(5), .4f, 9f); foreach (int m in middle) G.World?.ShowCamera(monitors[m], cam);
            const string id = "taped_flashlight"; var body = c.Spawn("flashlight", from + Vector3.up * 1.2f, YawTo(from, stop), id); // its light is a lamp of the plan that follows this prop, not a lamp of this scene
            async Awaitable Leg(Vector3 a, Vector3 b)
            {
                if (body) body.transform.rotation = Quaternion.Euler(6f, YawTo(a, b), 0f); float len = Flat(a, b), t = 0f; while (t < len) { t += 1.15f * c.Dt; var p = Vector3.Lerp(a, b, t / len) + Vector3.up * (1.2f + .025f * Mathf.Sin(t * 8.4f)); if (body) body.transform.position = p; await c.Frame(); }
            }
            if (n == 0) { c.Beside(async b => { await b.Wait(1.6f); await b.Say("c4_04_danny_04"); }); await Leg(from, stop); await c.Wait(3.2f); await Leg(stop, to); }
            else
            {
                c.Beside(async b => { await b.Wait(1.4f); await b.Say("c4_04_danny_05"); }); await Leg(from, stop); if (c.NG) for (float t = 0f; t < 2.2f; t += c.Dt) { var p = stop + Vector3.up * (1.45f + .1f * Mathf.Sin(t * 3f)) + StoryContext.At("volt_tvwall").Rot * Vector3.right * (.28f * Mathf.Sin(t * 8f)); if (body) body.transform.position = p; await c.Frame(); } // it waves
                await c.Wait(1.2f); await c.Until(() => !c.S.Speaking, 5f); await c.Say("c4_04_danny_06"); await c.Wait(.8f); await Leg(stop, to);
            }
            G.World?.Despawn(id); G.Audio?.StopLoop(hiss, .2f); c.Sfx("vhs_button", Off("security_monitors", 0f, .2f, 1f), .7f); foreach (int m in middle) G.World?.ShowCamera(monitors[m], rounds[m]); await c.Wait(.8f);
        }

        // ---- c4.05 : the only fuse he takes out tonight
        static readonly string[] feeds = { "cam_6", "cam_17", "cam_18", "hand_cam", "cam_21", "cam_22", "cam_25", "cam_8" }; const int HandAt = 3, StoreAt = 6;
        /** the beds are sold with the lamp burning, panel or no panel: otherwise nobody could put them out */ static void HouseLit(bool on) { G.World?.OwnPower("lamp_home_", on); for (int i = 1; i <= 20; i++) G.World?.SetLamps("home_" + i, on, "peeky"); }
        static void HandCam(float fov) { if (G.Layout == null || !G.Layout.Cameras.TryGetValue("cam_2", out var k)) return; G.World?.AddCamera("hand_cam", k.Pos, Off("panel_bellamys", 0f, .5f, 1.25f), fov); } // camera 2 hangs on the breaker it looks at, not on a section: it sees whatever he chooses
        static void FeedsSetup(StoryContext c) { Night(c, "security_desk", 34000, MusicState.None); HouseLit(true); HandCam(62f); Watch(feeds); }
        static void FeedsAssume(StoryContext c) { c.ConsoleFuseIsOut(); TwoSections(true); c.SwitchOff(NightPanels.A, "peeky"); }
        /// <summary>WEST and UPPER, the two that Gary used to need.</summary>
        static void TwoSections(bool lit) { if (NightWork.Now?.Sections is not { } s) return; foreach (var n in new[] { "WEST", "UPPER" }) if (s.Chosen.Count < ConsoleSections.Carries && !s.On(n)) s.Press(n); if (lit) s.Finish(); }

        static async Awaitable FourFeeds(StoryContext c)
        {
            if (c.Speedrun) c.Clip("N09", () => Monitor(5) + Vector3.up * .4f, 26f, 8f); using var film = new Filmed(c, 0f, false); c.Beside(EmptyChair); var print = Off("panel_bellamys", .02f, .47f, 1.3f); if (G.World != null && !G.World.Prop("panel_print")) c.Spawn("blood_finger_tips", print, StoryContext.At("panel_bellamys").Yaw + 180f, "panel_print");
            c.Beside(async b => { await b.LookAt(Monitor(StoreAt), .7f, 9f); await b.Until(() => !b.S.Speaking); await b.Say("c4_05_danny_06"); });
            float told = 0f; bool Gone() { bool away = c.Room != "security" && !c.Near("security_desk", 11f); if (!away) told += c.Dt; return away && told > 6f; } /* whoever was out when it began has refused nothing */ await c.Race(Work, async b => await b.Until(Gone)); // nobody stops him if he leaves it in
            async Awaitable Work(StoryContext b)
            {
                bool had = Pulled; if (!had) await b.Race(Follow, async d => await d.Until(() => Pulled)); /* he may have had the fuse in his hand meanwhile */ had |= b.Early; b.Objective("c4_05_ui_04", "console_fuse"); await b.PullConsoleFuse(); if (!had) { await b.Wait(.6f); await b.Say("c4_05_danny_05"); }
                b.Beside(async d => { await d.Until(() => Chosen > 0 && (NightWork.Now?.Sections?.Percent ?? 0) >= 40); await d.Until(() => !d.S.Speaking); await d.Say("c4_05_danny_01"); });
                await b.Race(d => d.ChooseSections(), async d => { while (true) { await d.Idle(45f); if (Chosen >= ConsoleSections.Carries) return; TwoSections(false); await d.Wait(1f); } }); await b.Wait(b.Early ? 1.5f : 7f); await b.Until(() => !b.S.Speaking, 8f); await Hand(b);
            }
            if (Pulled) TwoSections(false); HandCam(62f); if (G.Run != null && G.Run.Panels.On(NightPanels.A)) c.SwitchOff(NightPanels.A, "peeky"); G.World?.Despawn("panel_print"); G.Enemies?.Peeky?.Vanish(); c.Done(); await c.Wait(1.2f);
        }

        /// <summary>On monitor 1 stands the room he is in. The chair is empty, and it turns when he turns.</summary>
        static async Awaitable EmptyChair(StoryContext c) { var chair = G.World?.Prop(Chair); if (!chair) return; float last = G.Player?.Transform ? G.Player.Transform.eulerAngles.y : 0f; while (chair) { float y = G.Player?.Transform ? G.Player.Transform.eulerAngles.y : last; if (c.Near(chair.transform.position, 3.2f) && !(G.Player?.Sees(chair.transform.position + Vector3.up * .5f, 0f) ?? false)) chair.transform.Rotate(0f, Mathf.DeltaAngle(last, y), 0f, Space.World); last = y; await c.Frame(); } }

        /// <summary>A lens turns, and not to him. A white hand comes into the picture, wipes his print off the switch, puts the switch down and pats it, as one pats a child that is asleep.</summary>
        static async Awaitable Hand(StoryContext c)
        {
            var p = G.Enemies?.Peeky; var sw = Off("panel_bellamys", .02f, .5f, 1.28f); c.Sfx("lens", Monitor(HandAt), 1f); c.Caption("bark_cap_lens_away", Monitor(HandAt), 2.6f); foreach (int m in new[] { HandAt, 2, 6, 7 }) G.World?.ShowCamera(monitors[m], "hand_cam"); for (float t = 0f; t < 1.1f; t += c.Dt) { HandCam(Mathf.SmoothStep(62f, 11f, t / 1.1f)); await c.Frame(); } HandCam(11f);
            string did = null; void Did(string what) => did = what; Ev.PeekyDid += Did; c.OnLeave(() => Ev.PeekyDid -= Did); async Awaitable Deed(string deed, float seconds) { did = null; string mark = "care_" + deed; p?.Care(deed, sw, seconds); await c.Until(() => did == mark, 7f); } // he takes his time; if something holds him up, the switch falls all the same
            await c.LookAt(Monitor(HandAt), .4f, 22f, 10f); if (p != null) { var side = Off("panel_bellamys", 2.1f, -.5f); p.Appear(side, YawTo(side, sw), PeekyState.Lurk); p.Lethal = false; }
            if (c.NG) await Deed("sleeve", 1.6f); // the watch first. It is late
            c.Beside(async b => { await b.Wait(1.2f); await b.Say("c4_05_danny_02"); await b.Wait(.4f); await b.Say("c4_05_danny_03"); }); await Deed("towel", 2.4f); G.World?.Despawn("panel_print"); c.Sfx("cloth_move", Monitor(HandAt), .3f); c.Spawn("blood_wiped_print", Off("panel_bellamys", .02f, .47f, 1.3f), StoryContext.At("panel_bellamys").Yaw + 180f, "panel_wiped"); await c.Wait(1.6f);
            await c.Until(() => !c.S.Speaking, 6f); await Deed("button", 1.2f); G.World?.Despawn("panel_wiped"); c.SwitchOff(NightPanels.A, "peeky"); c.Sfx("breaker_clunk", Monitor(HandAt), .5f); await c.Wait(1.1f); await Deed("pat", 1.8f); await c.Wait(1.2f); await c.Say("c4_05_danny_04"); await c.Wait(.6f);
        }
    }
}
