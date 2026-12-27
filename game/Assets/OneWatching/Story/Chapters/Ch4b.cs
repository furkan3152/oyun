using System;
using System.Collections.Generic;
using UnityEngine;
namespace OneWatching
{
    // Chapter 4, second half. Help comes and looks him in the face. The way out opens and is a film of a way out. After that he stops looking for a door and starts looking for whoever closes them, and ends on a roof, with one bar.
    public sealed partial class Ch4b : Chapter
    {
        public override string Id => "ch4b"; public override int Order => 5;
        public override IEnumerable<Beat> Beats() => new[]
        {
            new Beat { Id = "c4.07_help_arrives", Checkpoint = true, Setup = HelpSetup, Run = Help, End = HelpEnd, Assume = c => { c.PanelsAre(NightPanels.A); HelpEnd(c); } },
            new Beat { Id = "c4.08_credits", Checkpoint = true, Setup = CreditsSetup, Run = Credits, End = CreditsEnd, Assume = CreditsEnd },
            new Beat { Id = "c4.22_eight_plates", Checkpoint = true, Setup = PlatesSetup, Run = Plates, End = PlatesEnd },
            new Beat { Id = "c4.23_he_lives_here", Checkpoint = true, Setup = HouseSetup, Run = HeLivesHere, End = HouseEnd, Assume = c => c.HasWith("repair_kit car_key crackers") },
            new Beat { Id = "c4.24_level_p", Checkpoint = true, Setup = LevelSetup, Run = LevelP, End = LevelEnd },
            new Beat { Id = "c4.25_above", Checkpoint = true, Setup = AboveSetup, Run = Above, End = AboveEnd },
            new Beat { Id = "c4.09_crackers", Checkpoint = true, Setup = RoofSetup, Run = Crackers, End = RoofEnd },
            new Beat { Id = "c4.10_unique_viewers", Checkpoint = true, Setup = SignalSetup, Run = UniqueViewers, End = SignalEnd, Assume = c => { if (c.Get("night_text", "") == "") c.Keep("night_text", RoofText.Fine); } },
            // beside the way: played from inside whatever scene is running (Reels), and by name from "From where?"
            new Beat { Id = "c4.90_tape_inside", Setup = c => Night(c, "costume_center", 1), Run = Reels.PeekyCam },
            new Beat { Id = "c4.91_tape_little_echo", Setup = c => Night(c, "toys_castle", 1), Run = Reels.LittleEcho },
        };

        // ---- what all of them need
        static void Night(StoryContext c, string at, int viewers, MusicState music = MusicState.Unease, LightPreset light = LightPreset.Generator)
        {
            c.Stage(new Stage { At = at, View = ViewMode.First, Light = light, Music = music, Crowd = "none", Rec = true, Viewers = viewers }); c.Allow(); c.Viewers(viewers); Ch3.Keeps(c); if (c.Loading) Ch4a.Desk(c); Reels.Offer(c);
        }
        /// <summary>A point in the space of an anchor: to its right, ahead of it, above its floor.</summary>
        static Vector3 Off(string anchor, float right, float ahead, float up = 0f) { var a = StoryContext.At(anchor); return a.Pos + a.Rot * new Vector3(right, up, ahead); }
        static bool Unseen(Vector3 at, float up = 1.3f) => G.Player == null || !G.Player.Sees(at + Vector3.up * up, .08f);
        static float YawTo(Vector3 from, Vector3 to) { var d = to - from; d.y = 0; return d.sqrMagnitude < 1e-4f ? 0f : Quaternion.LookRotation(d).eulerAngles.y; }
        static float Flat(Vector3 a, Vector3 b) { a.y = b.y; return (a - b).magnitude; }
        static Vector3 PropAt(string id, Vector3 other) { if (G.Layout != null) foreach (var p in G.Layout.Props) if (p.Id == id) return p.Pos; return other; }
        /// <summary>A figure that belongs to the building, not to one scene: it stays when the scene is over.</summary>
        static IMannequin Figure(string id, Vector3 at, float yaw, string pose, int number = 0) { var m = G.Enemies?.Mannequin(id) ?? G.Enemies?.SpawnMannequin(id, at, yaw, pose, number); if (m != null) m.State = MannequinState.Prop; return m; }
        /// <summary>He is in one of these rooms. Asked every frame, so it makes no garbage.</summary>
        static bool In(StoryContext c, string rooms) => Among(c.Room, rooms);
        static bool Among(string room, string rooms) { if (string.IsNullOrEmpty(room)) return false; for (int at = 0; (at = rooms.IndexOf(room, at, StringComparison.Ordinal)) >= 0; at += room.Length) if ((at == 0 || rooms[at - 1] == ' ') && (at + room.Length == rooms.Length || rooms[at + room.Length] == ' ')) return true; return false; }
        /// <summary>Nobody has touched anything for so long, counted from the start of this scene.</summary>
        static bool Rests(StoryContext c, float seconds) => Mathf.Min(GameInput.IdleSeconds, c.S.BeatTime) > seconds;
        static bool Has(string thing) => G.Things != null && G.Things.Has(thing);
        static Awaitable<bool> Quiet(StoryContext c, float most = 8f) => c.Until(() => !c.S.Speaking, most);
        /// <summary>He has come up to it and looks at it for a moment: only then does he say what he sees.</summary>
        static async Awaitable Noticed(StoryContext c, Vector3 at, float range, float seconds = .5f, float half = 22f) { var m = new HoldMeter(seconds, 1f); while (!m.Tick(c.Near(new Vector3(at.x, c.Me.y, at.z), range) && c.Looking(at, half), c.Dt)) await c.Frame(); }
        /// <summary>Says it once, when nobody else speaks.</summary>
        static async Awaitable Remark(StoryContext c, string id, Vector3 at, float range, float seconds = .5f, float half = 22f) { await Noticed(c, at, range, seconds, half); await Quiet(c); await c.Say(id); }
        /// <summary>The sound the scene asks for, and until that one is recorded the nearest there is.</summary>
        static void Sound(StoryContext c, string name, string until, Vector3 at, float volume = 1f, float pitch = 1f) { bool there = AssetCatalog.Has<AudioClip>(name); c.Sfx(there ? name : until, at, volume, there ? 1f : pitch); }
        static IPeeky He => G.Enemies?.Peeky; static bool HeHunts => He?.State is PeekyState.Chase or PeekyState.Search or PeekyState.Approach or PeekyState.Inspect;
        static Vector3 HisEye(IPeeky p) => p.Transform.position + Vector3.up * 1.9f;
        /// <summary>He is there and nobody sees him go.</summary>
        static void GoesUnseen() { if (He is { } p && p.State != PeekyState.Dormant && (p.Transform == null || Unseen(p.Transform.position, 1.6f))) p.Vanish(); }
        static async Awaitable Arrives(StoryContext c, IPeeky p, Vector3 at, float most, Func<bool> or = null, float near = .6f) => await c.Until(() => p.Transform == null || Flat(p.Transform.position, at) < near || or != null && or(), most);
        /// <summary>One small kind thing of his, waited for until it is done.</summary>
        static async Awaitable Deed(StoryContext c, IPeeky p, string deed, Vector3 at, float seconds, Func<bool> or = null)
        {
            bool done = false; void Did(string what) { if (what == "cared") done = true; } Ev.PeekyDid += Did; c.OnLeave(() => Ev.PeekyDid -= Did); p.Care(deed, at, seconds); await c.Until(() => done || p.State != PeekyState.Caring && p.State != PeekyState.Display || or != null && or(), seconds + 9f); Ev.PeekyDid -= Did;
        }
        static bool Reduced => Blood.Reduced; static Vector3 Flatten(Vector3 v) { v.y = 0f; return v.sqrMagnitude < 1e-4f ? Vector3.forward : v.normalized; }
        /// <summary>The free hiding place that is nearest to him on his storey, out of these.</summary>
        static string Nearest(StoryContext c, string[] places) { string best = null; float d = float.MaxValue; foreach (var id in places) { if (!HidePlaces.IsFree(id) || HidePlaces.Marked(id)) continue; var at = StoryContext.Pos(id); if (Mathf.Abs(at.y - c.Me.y) > 2f) continue; float f = Flat(at, c.Me); if (f < d) { d = f; best = id; } } return best; }

        // ---- he goes about his evening. He hunts nobody, until somebody stands in his way
        /// <param name="scene">what he does. It is begun again after every interruption, so it has to know how far it was</param> <param name="hid">that is enough to be nobody</param> <param name="away">the player has left: the evening is over</param>
        static async Awaitable HisEvening(StoryContext c, IPeeky p, Func<StoryContext, Awaitable> scene, Func<bool> sees, Func<bool> hid, Func<bool> away, float grace)
        {
            while (true)
            {
                if (await c.Race(scene, async b => { var m = new HoldMeter(.35f, 1f); while (!m.Tick(sees(), b.Dt)) await b.Frame(); }) == 0) return; if (p.Transform == null) return;
                // For as long as it takes to understand it they look at each other.
                var me = G.Player; p.LeadTo(p.Transform.position); p.LookAt(me?.Transform); p.EyesOn = true; c.Hush(); c.Sfx("peeky_fur", p.Transform.position + Vector3.up * 1.4f, .8f); c.Sfx("lens_focus", HisEye(p), .5f); c.Mute(.6f, .4f); float gone = 0f; bool lost = false;
                for (float t = 0f; t < grace && !lost; t += c.Dt) { await c.Frame(); gone = sees() ? 0f : gone + c.Dt; lost = hid() || gone > 1.4f; }
                c.Mute(0f, 1.5f); if (lost) { if (me != null) me.SeenHiding = false; await c.Wait(1.3f); p.LookAt(null); p.EyesOn = false; await c.Wait(.6f); grace *= .7f; continue; } // it was nobody. He goes on
                p.LookAt(null); p.Lethal = true; p.SpeedScale = 1f; p.State = PeekyState.Chase; var calm = new HoldMeter(3f, 1f); float from = c.Now; await c.Until(() => away() || !HeHunts || calm.Tick(hid() && me is { SeenHiding: false } && p.Transform && Flat(p.Transform.position, c.Me) > 4f, c.Dt) || c.Now - from > 100f);
                if (HeHunts) G.Enemies?.CalmAll(); if (away() || p.Transform == null || p.State == PeekyState.Dormant) { GoesUnseen(); return; } p.Lethal = false; p.EyesOn = false; c.Music(MusicState.Dread, 3f); await c.Wait(2f);
            }
        }
        static bool LooksAt(IPeeky p, float far, float half)
        {
            var me = G.Player; if (me == null || me.Dead || p.Transform == null) return false; Vector3 eye = HisEye(p), d = me.EyePos - eye; float dist = d.magnitude; if (dist > far || dist > 2.2f && Vector3.Angle(p.Transform.forward, Flatten(d)) > half) return false;
            if (me.IsPosing && me.PoseStillness > .85f && dist > 1.2f) return false; return me.VisibleFrom(eye) && (G.World == null || G.World.CanSee(eye, me.EyePos)); // the seven at the table do it better, but he does it well enough
        }

        static IInteractable Button(string id) { foreach (var i in Interactables.All) if (i.Id == id) return i; return null; }
        /// <summary>Where the lift is, as ground plan. Empty in a mall without one.</summary>
        static Rect Shaft => G.Layout != null && G.Layout.Lifts.TryGetValue("lift", out var l) ? l.Shaft : default;
        static bool InLift(StoryContext c) { var s = Shaft; return s.width > 0f && s.Contains(new Vector2(c.Me.x, c.Me.z)); }
    }
}
