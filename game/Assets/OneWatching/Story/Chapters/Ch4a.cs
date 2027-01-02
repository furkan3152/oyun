using System;
using System.Collections.Generic;
using UnityEngine;
namespace OneWatching
{
    // Chapter 4, first half. The way out works, and somebody keeps closing it. So he goes to find out who, and finds himself on twelve televisions.
    public sealed partial class Ch4a : Chapter
    {
        public override string Id => "ch4a"; public override int Order => 4;
        public override IEnumerable<Beat> Beats() => new[]
        {
            new Beat { Id = "c4.01_night_lock", Checkpoint = true, Setup = LockSetup, Run = NightLock, Assume = c => c.Dial(0f, true) },
            new Beat { Id = "c4.02_tv_wall", Checkpoint = true, Setup = WallSetup, Run = TvWall, End = WallEnd },
            new Beat { Id = "c4.03_toy_alarm", Setup = ToysSetup, Run = ToyAlarm, End = ToysEnd },
            new Beat { Id = "c4.04_security_office", Checkpoint = true, Setup = OfficeSetup, Run = Office },
            new Beat { Id = "c4.05_four_feeds", Setup = FeedsSetup, Run = FourFeeds, Assume = FeedsAssume, Already = c => Pulled && Chosen >= ConsoleSections.Carries },
            new Beat { Id = "c4.06_walk_it_from_memory", Checkpoint = true, Setup = MemorySetup, Run = FromMemory },
            new Beat { Id = "c4.21_good_night", Checkpoint = true, Setup = BedtimeSetup, Run = GoodNight, End = BedtimeEnd },
        };

        // ---- what all of them need
        static void Night(StoryContext c, string at, int viewers, MusicState music = MusicState.Unease)
        {
            c.Stage(new Stage { At = at, View = ViewMode.First, Light = LightPreset.Generator, Music = music, Crowd = "none", Rec = true, Viewers = viewers }); c.Allow(); Ch3.Keeps(c); if (c.Loading && c.S.Beat.Prefix is "c4.05" or "c4.06" or "c4.21") Desk(c); Reels.Offer(c);
        }
        /// <summary>A point in the space of an anchor: to its right, ahead of it, above its floor.</summary>
        static Vector3 Off(string anchor, float right, float ahead, float up = 0f) { var a = StoryContext.At(anchor); return a.Pos + a.Rot * new Vector3(right, up, ahead); }
        static bool Unseen(Vector3 at, float up = 1.3f) => G.Player == null || !G.Player.Sees(at + Vector3.up * up, .08f);
        static float YawTo(Vector3 from, Vector3 to) { var d = to - from; d.y = 0; return d.sqrMagnitude < 1e-4f ? 0f : Quaternion.LookRotation(d).eulerAngles.y; }
        static float Flat(Vector3 a, Vector3 b) { a.y = b.y; return (a - b).magnitude; }
        /// <summary>A figure that belongs to the building, not to one scene: it stays when the scene is over.</summary>
        static IMannequin Figure(string id, Vector3 at, float yaw, string pose, MannequinState state = MannequinState.Prop) { var m = G.Enemies?.Mannequin(id) ?? G.Enemies?.SpawnMannequin(id, at, yaw, pose); if (m != null) m.State = state; return m; }
        static bool Pulled => G.Run != null && !G.Run.Panels.On(NightPanels.ConsoleFuse); static int Chosen => NightWork.Now?.Sections?.Chosen.Count ?? 0;
        /// <summary>Three notes. The fourth belongs to moments in which nothing can happen.</summary>
        static void Hum(StoryContext c, Vector3 at, float volume = .8f) => c.Sfx("peeky_hum", at, volume);
        /// <summary>The nearest loudspeaker of the building, or a place above his head.</summary>
        static Vector3 Speaker(StoryContext c) { Vector3 best = c.Me + Vector3.up * 3.4f; float d = float.MaxValue; if (G.Layout != null) foreach (var s in G.Layout.Speakers) { float q = (s.Pos - c.Me).sqrMagnitude; if (q < d) { d = q; best = s.Pos; } } return best; }
        /// <summary>He has left what this scene is about and is somewhere else already. Nobody calls him back.</summary>
        static bool In(StoryContext c, string rooms) => Among(c.Room, rooms);
        /** asked every frame: makes no garbage */ static bool Among(string room, string rooms) { if (string.IsNullOrEmpty(room)) return false; for (int at = 0; (at = rooms.IndexOf(room, at, StringComparison.Ordinal)) >= 0; at += room.Length) { int end = at + room.Length; if ((at == 0 || rooms[at - 1] == ' ') && (end == rooms.Length || rooms[end] == ' ')) return true; } return false; }

        // ---- the four on the stopped escalator
        static readonly string[] riders = { "rider_1", "rider_2", "rider_3", "rider_4" }, riderPose = { "phone_look", "stand", "arms_crossed", "hand_on_hip" };
        static readonly float[] riderAt = { .17f, .36f, .52f, .74f };
        /// <summary>They face down, one behind the other, as people do who are on their way to work.</summary>
        static void Commuters(bool force)
        {
            if (G.Layout == null || G.Enemies == null || !G.Layout.Ramps.TryGetValue("esc_up", out var r)) return;
            for (int i = 0; i < riders.Length; i++)
            {
                if (G.Enemies.Mannequin(riders[i]) != null) continue; float k = r.YMin < r.YMax ? riderAt[i] : 1f - riderAt[i]; var at = r.AlongX ? new Vector3(Mathf.Lerp(r.XZ.xMin, r.XZ.xMax, k), 0, r.XZ.center.y) : new Vector3(r.XZ.center.x, 0, Mathf.Lerp(r.XZ.yMin, r.XZ.yMax, k)); at.y = Mathf.Lerp(r.YMin, r.YMax, k);
                if (!force && !Unseen(at)) continue; float down = r.YMin < r.YMax ? -1f : 1f; Figure(riders[i], at, YawTo(Vector3.zero, r.AlongX ? new Vector3(down, 0, 0) : new Vector3(0, 0, down)), riderPose[i]);
            }
        }

        // ---- c4.01 : somebody has a thumb on the other button
        static void LockSetup(StoryContext c) { Night(c, "shutter_panel", 21000); c.Dial(0f, true); Commuters(c.Loading); }
        static async Awaitable NightLock(StoryContext c)
        {
            c.Beside(async b => { while (G.Enemies != null && G.Enemies.Mannequin(riders[^1]) == null) { Commuters(false); await b.Wait(1f); } });
            bool lamp = false, note = false, window = false, first = false; Vector3 panel = StoryContext.Up("shutter_panel", 1.3f), office = StoryContext.Up("security_desk", 1.7f); if (G.World?.Door("d_security") is { } door) office = door.Position + Vector3.up * 1.8f;
            c.Objective("c4_01_ui_04", "shutter_panel"); var paper = Off("info_desk", -.55f, .55f, 1.06f); if (G.World != null && !G.World.Prop("gary_note")) c.Spawn("note_dale", paper, StoryContext.At("info_desk").Yaw + 14f, "gary_note", true);
            using var read = c.Spot("gary_note", paper, "ui_player_take", s => { note = true; c.Sfx("paper_slide", paper, .7f); G.World?.Despawn("gary_note"); G.UI?.AddNote("c4_01_note_02"); G.UI?.ShowNote("c4_01_note_02"); });
            // what he says belongs to what the steel does, whatever he does with the button
            c.Beside(async b =>
            {
                while (true)
                {
                    var m = NightWork.Now?.Motor; if (m == null) return; if (m.Running && !m.Falling && m.Turns > 42f && !first) { first = true; await b.Say("c4_01_danny_08"); }
                    if (m.Falls > 0 || m.Falling && first) break; await b.Frame();
                }
                b.Objective("c4_01_ui_04", "shutter_panel", "c4_01_ui_04_hint"); await b.Until(() => !b.S.Speaking); await b.Say("c4_01_danny_09"); b.FromHer("c4_01_chat_01", 3f);
            });
            // The window over the doors is lit. Whoever looks up there sees it; nobody has to.
            c.Beside(async b => { await b.Until(() => (NightWork.Now?.Motor.Falls ?? 1) > 0); var m = new HoldMeter(.6f, 1f); while (!m.Tick(G.Player != null && b.Looking(office, 11f) && G.World != null && G.World.CanSee(G.Player.EyePos, office), b.Dt)) await b.Frame(); await b.Until(() => !b.S.Speaking); window = true; await b.Say("c4_01_danny_10"); if (await b.Until(() => !b.Looking(office, 16f), 1.4f)) return; await b.Say("c4_01_danny_11"); });
            await c.Race(b => b.HoldUp(2), async b => await b.Until(() => Elsewhere(b))); bool stayed = !Elsewhere(c) && (NightWork.Now?.Motor.Falls ?? 2) > 0; float since = c.Now;
            if (stayed)
            {
                await c.Until(() => !c.S.Speaking, 6f); if (c.Near(panel, 4f)) { c.Glance(panel, .3f, 1.4f); lamp = true; await c.Wait(.5f); await c.Say("c3_11_danny_01"); }
                // Ten seconds of nothing. Then the speakers click, and somebody up there is in a good mood.
                c.Beside(async b => { await b.Wait(window ? 3f : 9f); await b.Until(() => !b.S.Speaking); var at = Speaker(b); b.Sfx("pa_click", at, .8f); await b.Wait(.7f); Hum(b, at); b.Caption("c4_01_cap_01", at, 3.4f); await b.Wait(3.6f); b.Sfx("pa_click", at, .5f); if (!window && b.TrySay("c4_01_danny_10")) window = true; });
            }
            if (!note) { using var g = c.Goal("interact", "gary_note", paper, 1.6f); await c.Until(() => note || Elsewhere(c) || lamp && c.Now - since > 90f, 240f); }
            if (note) { await c.Until(() => G.UI == null || !G.UI.PhoneOpen, 25f); await c.Wait(.4f); await c.Say("c4_01_danny_12"); }
            // Her fourth message. It is short, and she has done the only sensible thing there was to do.
            await c.MomMaySpeak(); bool heard = await c.Voicemail(4, counts: true); await c.Wait(.6f); if (heard) await c.Say("c4_01_danny_07"); c.Done(); await c.Wait(1f);
        }
        static bool Elsewhere(StoryContext c) => c.Near("volt_door", 4f) || In(c, "volthouse security toy_kingdom");
    }
}
