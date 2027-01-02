using System;
using UnityEngine;
namespace OneWatching
{
    // c4.05, before the fuse. Eight monitors, and for once it is the other way round: Danny watches, and he is the one who is seen. He does nothing bad. He makes a bed, he goes on, he makes the next, and then he goes into a closet and does not come out.
    public sealed partial class Ch4a
    {
        /** he saw him go into the closet of room 14; c4.21 knows it */ internal const string SawCloset = "saw_closet"; const int BedsAt = 2, FloorAt = 1, RoomAt = 4;
        /// <summary>The monitor his eyes are on, or -1.</summary>
        static int WatchedMonitor() { if (G.Player == null) return -1; int best = -1; float least = 15f; for (int i = 0; i < monitors.Length; i++) { float a = G.Player.GazeAngle(Monitor(i)); if (a < least) { least = a; best = i; } } return best; }
        /// <summary>A camera of his own for one picture: it can be turned to the wall, and the one in the plan stays as it is.</summary>
        sealed class Lens
        {
            public readonly int At; readonly string id; readonly Vector3 from; Vector3 look; readonly float fov; public readonly LensPatience Mind; readonly Transform eye; public bool Turned => Mind.Now == LensPatience.Mood.Turned; public float Seen; /** he stands in front of it now, and somebody looks */ public bool On { get; private set; }
            public Lens(StoryContext c, int at, string id, Vector3 from, Vector3 look, float fov) { At = at; this.id = id; this.from = from; this.look = look; this.fov = fov; Mind = new LensPatience(c.ByDiff(4.2f, 3.4f, 2.6f), c.ByDiff(2.6f, 2.1f, 1.7f)); eye = c.S.Point(id, from, Quaternion.identity); G.World?.AddCamera(id, from, look, fov); G.World?.ShowCamera(monitors[at], id); if (c.NG) c.Beside(Greets); } /** the second night he knows who sits there, and looks up into every one of them first */ async Awaitable Greets(StoryContext c) { await c.Wait(1.2f); if (Mind.Now != LensPatience.Mood.Calm || G.Enemies?.Peeky is not { } p) return; p.LookAt(eye); await c.Wait(1.6f); if (Mind.Now == LensPatience.Mood.Calm) p.LookAt(null); }
            bool Shows(Vector3 head) { var d = head - from; return d.magnitude < 34f && Vector3.Angle(look - from, d) < fov * .62f && (G.World?.CanSee(from, head) ?? true); }
            public bool Tick(IPeeky p, int watched, float dt) { bool there = p.Transform && p.State != PeekyState.Dormant && Shows(p.Transform.position + Vector3.up * 1.7f); On = there && watched == At; if (On) Seen += dt; return Mind.Tick(On, dt); }
            public void Feels(StoryContext c, IPeeky p) { p.LookAt(eye); p.SpeedScale = .3f; c.Sfx("lens", Monitor(At), .9f); } public static void Forgets(IPeeky p) { p.LookAt(null); p.SpeedScale = 1f; }
            /// <summary>Two soft jerks, a wall, and nothing more.</summary>
            public async Awaitable ToTheWall(StoryContext c)
            {
                c.Sfx("cloth_move", Monitor(At), .8f); var d = look - from; var wall = from + Quaternion.Euler(0f, 128f, 0f) * new Vector3(d.x, 0f, d.z).normalized * 3f + Vector3.down * .5f; var was = look; for (float t = 0f; t < 1.5f; t += c.Dt) { float k = t < .6f ? Mathf.SmoothStep(0f, .38f, t / .6f) : t < .85f ? .38f : Mathf.SmoothStep(.38f, 1f, (t - .85f) / .65f); look = from + Vector3.Slerp((was - from).normalized, (wall - from).normalized, k) * 4f; G.World?.AddCamera(id, from, look, fov); await c.Frame(); } c.Sfx("put_down", Monitor(At), .5f);
            }
        }

        /// <summary>See where he goes. Nobody has to: whoever pulls the fuse is done with it, and has not seen it.</summary>
        static async Awaitable Follow(StoryContext c)
        {
            if (c.Speedrun || c.Early || Pulled || G.Layout == null || !G.Layout.Has("hide_bed_14") || G.Enemies?.Peeky is not { State: PeekyState.Dormant } p) return;
            Lens lens = null; int lost = 0; bool over = false; Vector3 room = StoryContext.Pos("home_14"), cross = StoryContext.Pos("home_cross"), bed = StoryContext.Pos("hide_bed_14"), landing = StoryContext.Pos("home_landing"), shelf = StoryContext.Pos("home_room_20"); var closet = G.World?.Door("d_closet_14"); Vector3 front = closet != null ? closet.Position + Vector3.right * 1.1f : room + Vector3.left * 1.4f; front.y = room.y; bool went = false;
            Lens Opens(int at, string id, string cam) { G.Layout.Cameras.TryGetValue(cam, out var k); return lens = new Lens(c, at, id, k.Pos, k.Look, 62f); }
            async Awaitable To(StoryContext b, Vector3 at, float most, float near = .7f) { p.LeadTo(at); await b.Until(() => p.Transform == null || Flat(p.Transform.position, at) < near, most); }
            async Awaitable Does(StoryContext b, string deed, Vector3 at, float seconds) { bool done = false; void Did(string what) { if (what == "cared") done = true; } Ev.PeekyDid += Did; try { p.Care(deed, at, seconds); await b.Until(() => done, 9f + seconds); } finally { Ev.PeekyDid -= Did; } }
            void Here(Vector3 at, Vector3 to) { p.Appear(at, YawTo(at, to), PeekyState.Lurk); p.Lethal = false; p.EyesOn = false; p.SpeedScale = 1f; }

            async Awaitable Round(StoryContext b)
            {
                // the bedding department, one children's room after the other, for as long as nobody has found him
                Opens(BedsAt, "round_beds", "cam_18"); Here(shelf, cross); int[] rooms = { 11, 12, 16 }; for (int i = 0; i < 6 && (i == 0 || !lens.Mind.Found && !lens.Turned); i++) { var lamp = LampPos(rooms[i % rooms.Length]); var aisle = new Vector3(lamp.x, cross.y, cross.z); await To(b, aisle, 12f, 1.2f); if (i > 0) b.Sfx("lens", Monitor(BedsAt), .7f); await Does(b, "bed", lamp, 2f); await To(b, aisle, 8f, 1.2f); } await To(b, new Vector3(cross.x + 4f, cross.y, cross.z), 14f, 1f);
                // towards the lens of the long aisle, and in at a door
                while (lens.Mind.Now == LensPatience.Mood.Feels) await b.Frame(); Lens.Forgets(p); Opens(FloorAt, "round_floor", "cam_17"); b.Sfx("lens", Monitor(FloorAt), .8f); await To(b, cross, 10f, 1f); await To(b, room + new Vector3(3.5f, 0f, -1.4f), 12f, .9f);
                // a grey picture since 2019. Somebody has mended it, and it hangs over a bed
                while (lens.Mind.Now == LensPatience.Mood.Feels) await b.Frame(); Lens.Forgets(p); lens = new Lens(b, RoomAt, "round_14", room + new Vector3(2.3f, 2.3f, -2.8f), room + new Vector3(-.9f, .6f, .5f), 68f); b.Sfx("crt_on", Monitor(RoomAt), 1f); b.Caption("c4_05_cap_01", Monitor(RoomAt), 2.4f); await Does(b, "bed", bed, 3f); await Does(b, "tuck", bed, 1.6f); await To(b, front, 8f, .5f);
                float seen = lens.Seen; closet?.Open(1.1f); b.Sfx("door_latch_metal", Monitor(RoomAt), .3f, .8f); await b.Wait(.9f); await To(b, landing, 7f, .9f); closet?.Close(.9f); await b.Wait(1f); went = lens.Seen - seen > .6f; p.Vanish(); over = true;
            }
            async Awaitable Eyes(StoryContext b)
            {
                IDisposable goal = null; int of = -1; string kind = null; try
                {
                    float since = b.Now; while (!over && b.Now - since < 170f)
                    {
                        await b.Frame(); var l = lens; if (l == null || p.Transform == null) continue; if (l.Tick(p, WatchedMonitor(), b.Dt))
                            switch (l.Mind.Now)
                            {
                                case LensPatience.Mood.Feels: l.Feels(b, p); break; case LensPatience.Mood.Calm: Lens.Forgets(p); break;
                                case LensPatience.Mood.Turned: lost++; b.S.Progress(); await l.ToTheWall(b); Lens.Forgets(p); if (lost == 1) b.Beside(async d => { await d.Until(() => !d.S.Speaking, 6f); await d.Say("c4_05_danny_08"); }); break;
                            }
                        string want = l.Turned ? "wait" : l.Mind.Now == LensPatience.Mood.Feels ? "look_away" : "look"; if (want == kind && of == l.At) continue; goal?.Dispose(); goal = null; kind = want; of = l.At; goal = want == "wait" ? b.Goal("wait", "feeds") : b.Goal(want, null, Monitor(l.At), want == "look" ? 9f : 30f);
                    }
                }
                finally { goal?.Dispose(); }
            }
            try
            {
                c.Objective("c4_05_ui_08", "security_monitors", "c4_05_ui_08_hint"); c.Beside(async b => { await b.Until(() => lens is { Mind: { Found: true } }); b.S.Progress(); await b.Until(() => !b.S.Speaking, 6f); await b.Say("c4_05_danny_07"); await b.Until(() => lens is { At: RoomAt } && lens.Seen > .5f); await b.Until(() => !b.S.Speaking, 6f); await b.Say("c4_05_danny_09"); });
                c.Beside(Round); await Eyes(c); if (went) c.Keep(SawCloset, true); await c.Wait(2.6f); await c.Until(() => !c.S.Speaking, 6f); await c.Say(went ? "c4_05_danny_10" : "c4_05_danny_11"); await c.Wait(.5f);
            }
            finally { p.LookAt(null); p.SpeedScale = 1f; if (!over) { closet?.Close(.4f); p.Vanish(); } Watch(feeds); }
        }
    }
}
