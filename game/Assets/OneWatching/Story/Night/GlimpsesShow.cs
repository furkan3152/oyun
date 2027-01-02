using System;
using System.Collections.Generic;
using UnityEngine;
namespace OneWatching
{
    /// <summary>
    /// Something looks at him in secret, a few times in a night (docs/tasarim/18-glimpses.md). Runs beside the scenes and never holds one up: a scene that wants Peeky takes him, and this lets go at once.
    /// The rules are in Glimpses.cs; here is what they do to the building, the body, the sound and her chat line.
    /// </summary>
    public sealed class Glimpses
    {
        const string Figure = "glimpse_figure", Plush = "glimpse_plush", Gift = "glimpse_gift", Quiet = "glimpse"; const float Look = .2f;
        readonly GlimpseBook book = new((k) => G.Game?.Get(k, 0f) ?? 0f, (k, v) => G.Game?.Set(k, v), k => G.Game?.Keep(k));
        readonly Dictionary<string, string> fits = new(StringComparer.Ordinal); Layout fitsIn; Beat beat, hooked; IGame game; float wait, ran, at, since; bool broken;
        /** he stands there and nobody can see the place yet */ GlimpsePlace waits; /** what is going on now */ GlimpsePlace now; GlimpseAct act; GlimpseStill still; bool ours, wrote, creaked, bare, leaving; float look; Vector3 last, going;
        /** what is left of the last one */ GlimpsePlace after; GlimpseEnd ended; float afterFor, stands; bool traced, settled, put; readonly List<GameObject> smears = new();
        /** the door that has been set for him */ string ready; float readyAt; /** for the log of a tester: what stood in the way, how often */ readonly Dictionary<string, int> no = new(StringComparer.Ordinal); readonly HashSet<string> tried = new(StringComparer.Ordinal);
        /// <summary>The place that is being looked from now, or null. For the bot and the tests.</summary>
        public string Now => now?.Id; public GlimpseBook Book => book;

        /// <summary>Once a frame, from the story runner. Whatever goes wrong here ends the glimpses of this scene and nothing else.</summary>
        public void Tick(StoryState s, float dt)
        {
            if (dt <= 0f || G.Game == null || G.Player == null || !G.Player.Transform || G.Enemies == null || G.World == null || G.Layout == null) return;
            // after a death the same beat begins again: its clock tells
            try { if (s.Beat != beat || game != G.Game || G.Game.RunTime < ran - 1f || s.BeatTime < at) Enter(s); ran = G.Game.RunTime; at = s.BeatTime; since += dt; Walks(dt); if (!broken) Step(s, dt); }
            catch (Exception e) { Debug.LogException(e); broken = true; try { Stop(); } catch (Exception) { now = waits = null; ours = false; } } s.Watched = now != null && act != null;
        }
        void Enter(StoryState s)
        {
            if (GameState.Args.Autoplay && no.Count > 0) { var t = new System.Text.StringBuilder(); foreach (var (k, n) in no) t.Append(' ').Append(k).Append('=').Append(n); Debug.Log($"GLIMPSE none in {Beats.Short(beat?.Id)}:{t}"); } no.Clear();
            bool loaded = s.Loading || game != G.Game || G.Game.RunTime < ran - 1f; if (loaded || waits != null) Stop(); else leaving = now != null; beat = s.Beat; hooked = null; game = G.Game; broken = false; ready = null; tried.Clear(); wait = 0f; if (!loaded) return;
            since = 0f; book.Reload(); after = null; foreach (var g in smears) if (g) UnityEngine.Object.Destroy(g); smears.Clear(); G.World.Despawn(Gift);
        }
        void Step(StoryState s, float dt)
        {
            var he = G.Enemies.Peeky; bool taken = he != null && he.State != PeekyState.Dormant && !ours; book.Note(G.Game.RunTime, taken && !he.Tame, G.Enemies.AnyoneHunting); // on a tape it is 1996: that is not tonight
            if (waits != null) { Waits(s, he, dt); return; } if (now != null) { if (now.Kind == GlimpseKind.He) He(s, he, dt); else Still(s, dt); return; }
            if (after != null) After(dt); if ((wait -= dt) > 0f || beat == null) return; wait = Look; var m = Moment(s, taken); m.Since = since; string id = Beats.Short(beat.Id);
            foreach (var p in GlimpsePlaces.Open(id, G.Game.NewGamePlus, h => G.Run?.Mind.On(h) ?? 0, m.Beat, q => !tried.Contains(q.Id) && Fits(q))) { if (!book.May(p, m, out var why)) No(p, why); else if (Begin(s, p)) { if (GameState.Args.Autoplay && no.Count > 0) { var t = new System.Text.StringBuilder(); foreach (var (k, n) in no) t.Append(' ').Append(k).Append('=').Append(n); Debug.Log($"GLIMPSE {p.Id} had to wait:{t}"); } no.Clear(); return; } else No(p, "the place" + Place(p)); }
        }
        void No(GlimpsePlace p, string why) { if (!GameState.Args.Autoplay || book.Used(p.Slot)) return; why = p.Id + ":" + why.Replace(' ', '_'); no[why] = no.TryGetValue(why, out int n) ? n + 1 : 1; }
        /// <summary>How the player goes, smoothed over a third of a second. A jump is not a way.</summary>
        void Walks(float dt) { var p = G.Player.Transform.position; var v = (p - last) / dt; last = p; if (v.sqrMagnitude > 100f) going = Vector3.zero; else going = Vector3.Lerp(going, v, 1f - Mathf.Exp(-dt / .35f)); }
        /// <summary>Metres a second towards that place.</summary>
        float Closing(GlimpsePlace p) { var e = G.Player.Transform.position; var to = new Vector2(p.Edge.x - e.x, p.Edge.y - e.z); return to.sqrMagnitude < .01f ? 0f : Vector2.Dot(new Vector2(going.x, going.z), to.normalized); }
        /// <summary>What the rules want to know about this moment.</summary>
        public static GlimpseMoment Moment(StoryState s, bool taken)
        {
            var p = G.Player; string goal = s.Goal.Kind; return new GlimpseMoment
            {
                Plays = G.Game.Mode == GameMode.Story && !(G.Modes?.SpeedrunActive ?? false) && !(G.Net?.Active ?? false) && !G.Game.InMenu && !G.Game.Paused && !G.Game.Busy, Now = G.Game.RunTime, Beat = s.BeatTime, Taken = taken, Speech = s.Speaking || (G.Audio?.Speaking ?? false),
                Scene = s.InCutscene || s.CutDepth > 0 || s.Frozen > 0 || s.Reel != null || s.CameraTaken || p.CameraTaken || p.Locked || p.Dead || p.Grabbed, Reads = G.UI != null && G.UI.PhoneOpen || GameInput.IdleSeconds > 15f, Hides = p.HidingIn != null, Hunt = G.Enemies.AnyoneHunting,
                Hands = p.Held == NightWork.Can || p.IsPosing || p.IsFilming || G.Minigames != null && G.Minigames.Active || p.InFocus is { Enabled: true, HoldSeconds: > 0f } && GameInput.Held(GameAction.Interact) || goal == "hold" && (s.Goal.Target - p.Transform.position).sqrMagnitude < 9f /* the way to the button is no work yet */ || goal is "answer" or "breathe" or "choose" or "crouch" or "hide" or "look" or "look_away" or "minigame" or "pose" or "press" or "write",
            };
        }
        /// <summary>Asked once for every place: is it there in this mall.</summary>
        bool Fits(GlimpsePlace p) { if (fitsIn != G.Layout) { fitsIn = G.Layout; fits.Clear(); } if (!fits.TryGetValue(p.Id, out var why)) fits[p.Id] = why = GlimpsePlaces.Fits(G.Layout, p, out var w) ? null : w; return why == null; }

        // ------------------------------------------------------------------ the eye of the player
        static float Floor(GlimpsePlace p) => G.Layout.FloorY(p.Storey); static bool Free(Vector3 at) => G.World.CanSee(G.Player.EyePos, at); static bool Seen(Vector3 at, float margin = 0f) => G.Player.Sees(at, margin) && Free(at);
        static float Flat(Vector3 a, Vector2 b) { float x = a.x - b.x, z = a.z - b.y; return Mathf.Sqrt(x * x + z * z); }
        static bool Among(string room, string rooms) { if (string.IsNullOrEmpty(room)) return false; foreach (var r in rooms.Split(' ')) if (r == room) return true; return false; }
        /// <summary>Nothing of him sticks out while he stands behind the wall.</summary>
        static bool Covered(GlimpsePlace p) { foreach (var q in p.Hidden(Floor(p))) if (Free(q)) return false; return true; }
        /// <summary>Nothing of him can be seen while he stands at the edge: the player is round the corner.</summary>
        static bool Unmet(GlimpsePlace p) { float y = Floor(p); foreach (var q in p.Shown(y)) if (Free(q)) return false; foreach (var q in p.Body(y, GlimpsePlace.Show)) if (Free(q)) return false; return true; }
        static bool InSight(GlimpsePlace p) { foreach (var q in p.Hidden(Floor(p))) if (Seen(q, .03f)) return true; return false; }
        static bool There(GlimpsePlace p) => Among(G.World.RoomAt(G.Player.Transform.position + Vector3.up * .3f), p.Seen) && Flat(G.Player.EyePos, p.Edge) <= p.Far + 4f;

        /// <summary>For the log of a test: what is wrong with the place now.</summary>
        string Place(GlimpsePlace p)
        {
            if (!GameState.Args.Autoplay) return null; float y = Floor(p), d = Flat(G.Player.EyePos, p.Edge); if (d < p.Near) return " near"; if (d > p.Far) return " far"; if (!There(p)) return " room"; var face = p.Eyes(y); if (d < GlimpseAct.Room(p.Near, Closing(p))) return " fast"; float a = G.Player.GazeAngle(face); if (p.Behind ? a < 65f : a < 7f || a > 60f) return p.Behind ? " looks" : a < 7f ? " stares" : " away";
            int shown = 0; foreach (var q in p.Shown(y)) if (Free(q)) shown++; return shown < 2 ? " hidden" : !Covered(p) ? " bare" : G.Enemies?.Peeky is not { State: PeekyState.Dormant } ? " his" : " door";
        }
        bool Begin(StoryState s, GlimpsePlace p)
        {
            var pl = G.Player; float y = Floor(p), d = Flat(pl.EyePos, p.Edge); if (d < p.Near || d > p.Far || !There(p)) return false; var face = p.Eyes(y);
            if (p.Kind != GlimpseKind.He) { if (Seen(face, .06f)) return false; return p.Kind == GlimpseKind.Figure ? Stand(s, p, y) : Second(s, p); }
            var he = G.Enemies.Peeky; if (he == null || he.State != PeekyState.Dormant) return false; if (p.Door != null && !Ajar(p)) return false;
            if (p.There && Unmet(p)) { Comes(s, he, p, y, true); waits = p; look = 0f; return true; }
            if (d < GlimpseAct.Room(p.Near, Closing(p))) return false; float angle = pl.GazeAngle(face); if (p.Behind ? angle < 65f : angle < 7f || angle > 60f) return false; // not into a gaze that rests there already
            int shown = 0; foreach (var q in p.Shown(y)) if (Free(q)) shown++; if (shown < 2 || !Covered(p)) return false;
            Comes(s, he, p, y); act = new GlimpseAct(GlimpseAct.Stay(G.Game.Difficulty)); Started(s, p); G.Audio?.Mute(Quiet, .45f, 1.6f); return true;
        }
        /// <summary>He takes his place. Appear makes him as every scene expects him; that he does nothing here is in the pose, so nothing has to be put back when a scene takes him.</summary>
        void Comes(StoryState s, IPeeky he, GlimpsePlace p, float y, bool there = false) { var root = p.Root; var pl = G.Player; he.Appear(new Vector3(root.x, y, root.y), p.Yaw, PeekyState.Display); he.LookAt(pl.Cam ? pl.Cam.transform : pl.Transform); he.SetPose(PoseOf(p, there ? "_there" : "")); ours = true; Hook(s); }
        void Started(StoryState s, GlimpsePlace p) { now = p; wrote = creaked = bare = leaving = false; look = 0f; after = null; book.Begin(p.Slot, G.Game.RunTime); if (GameState.Args.Autoplay) Debug.Log(FormattableString.Invariant($"GLIMPSE {p.Id} begins in {Beats.Short(beat?.Id)} t={G.Game.RunTime:0.0} from {Flat(G.Player.EyePos, p.Edge):0.0} m")); Hook(s); }
        void Hook(StoryState s) { if (hooked == s.Beat) return; hooked = s.Beat; s.OnLeave(Leave); }
        static string PoseOf(GlimpsePlace p, string how) => "glimpse_" + (p.Left ? "left" : "right") + (p.Low ? "_low" : "") + how;
        /// <summary>Is he still where the glimpse has put him? A scene that wants him changes his state, his place or his pose, and then he is the scene's.</summary>
        static bool Holds(IPeeky he, GlimpsePlace p) => he != null && he.State == PeekyState.Display && he.Transform && Flat(he.Transform.position, p.Root) <= .6f && Peeps(he); static bool Peeps(IPeeky he) => he.PoseName is { } pose && pose.StartsWith("glimpse_", StringComparison.Ordinal);
        /// <summary>A scene has him now. Nothing of the glimpse stays on him.</summary>
        void Release(IPeeky he) { ours = false; if (he != null && he.State != PeekyState.Dormant && Peeps(he)) he.SetPose(null, .4f); }

        // ------------------------------------------------------------------ doors
        /// <summary>The door stands as he needs it. It is set while nobody sees it, a second before he comes, and only once: whoever shuts it again is right.</summary>
        bool Ajar(GlimpsePlace p)
        {
            var d = G.World.Door(p.Door); if (d == null || d.Locked) { tried.Add(p.Id); return false; } var at = d.Position + Vector3.up * 1.2f;
            if (ready != p.Door) { if (Seen(at, .08f)) return false; ready = p.Door; readyAt = G.Game.RunTime; d.OpenBy(p.Gap, 0f); stands = p.Gap; G.UI?.Caption("glimpse_cap_door", at); return false; }
            if (G.Game.RunTime - readyAt < 1f) return false; if (LeafAt(d, p)) return true; tried.Add(p.Id); return false;
        }
        /// <summary>The body of the door decides: its leaf has to stand where he will hold it. A door that swings the other way, or that somebody has moved, is no hiding place.</summary>
        static bool LeafAt(IDoor d, GlimpsePlace p)
        {
            if (d is not Component body || !body || !G.Layout.Doors.TryGetValue(d.Id, out var def)) return false; float w = def.W > 1.5f ? def.W / 2 : def.W; int right = 0, all = 0;
            foreach (Transform t in body.transform) if (t.name == "leaf") { all++; var edge = t.TransformPoint(new Vector3(w, 0, 0)); foreach (var e in GlimpsePlaces.LeafEdges(def, p.Gap, p.Pushed)) if (Flat(edge, e) < .12f) { right++; break; } } return all > 0 && right == all;
        }

        // ------------------------------------------------------------------ he
        /// <summary>He stands at the edge and the player has not come round the corner yet. Until then nothing has happened, and it can be taken back.</summary>
        void Waits(StoryState s, IPeeky he, float dt)
        {
            var p = waits; if (!Holds(he, p)) { waits = null; Release(he); return; } if ((look -= dt) > 0f) return; look = .1f; var m = Moment(s, false);
            if (Unmet(p)) { if (m.Free && There(p) && m.Beat <= p.Until) return; waits = null; ours = false; he.Vanish(); wait = .6f; return; }
            waits = null; act = new GlimpseAct(GlimpseAct.Stay(G.Game.Difficulty), true); Started(s, p); G.Audio?.Mute(Quiet, .45f, 1.6f);
        }
        void He(StoryState s, IPeeky he, float dt)
        {
            var p = now; if (!Holds(he, p)) { Release(he); Over(GlimpseEnd.Broken); return; } // a scene has him now
            var pl = G.Player; var face = p.Eyes(Floor(p)); bool sees = Seen(face); var was = act.Now; bool quick = act.Quick; var m = Moment(s, false); if (leaving && m.Scene) { Stop(); return; }
            if ((look -= dt) <= 0f) { look = .1f; bare = !Covered(p); } var t = act.Tick(dt, pl.GazeAngle(face), sees, Flat(pl.EyePos, p.Edge), Closing(p), bare, leaving || !m.Free);
            if (t == GlimpseAct.Phase.Stays && !creaked && p.Creak && act.T > .2f) { creaked = true; G.Audio?.Sfx("door_creak_slow", face, .3f); G.UI?.Caption("glimpse_cap_settle", face); }
            if (!wrote && p.Line != null && t == GlimpseAct.Phase.Stays && act.T > .8f && act.Looked <= 0f && s.Live) { wrote = true; s.Post(p.Line, 3f); } // she has seen it, he has not
            if (t == GlimpseAct.Phase.Draws && (was != t || quick != act.Quick)) he.SetPose(PoseOf(p, act.Quick ? "_back_quick" : "_back"), .4f);
            bool away = t == GlimpseAct.Phase.Gone || t == GlimpseAct.Phase.Draws && act.T > act.DrawFor * .8f; if (!away || InSight(p) && act.Seconds < 40f) return; // he does not vanish before anybody's eyes; behind the wall he waits until nobody can see him there
            ours = false; he.Vanish(); Over(act.End);
        }
        void Over(GlimpseEnd how)
        {
            G.Audio?.Mute(Quiet, 0f, 3f); book.End(now.Slot, how, G.Game.RunTime); if (GameState.Args.Autoplay) Debug.Log($"GLIMPSE {now.Id} ends: {how}"); if (how != GlimpseEnd.Broken) { after = now; ended = how; afterFor = 0f; traced = settled = put = false; } now = null; act = null; still = null; leaving = false;
        }

        // ------------------------------------------------------------------ those that never move while he looks
        bool Stand(StoryState s, GlimpsePlace p, float y)
        {
            foreach (var x in G.Enemies.Mannequins) if (x != null && x.Transform && Flat(x.Transform.position, p.Edge) < 1.6f) return false; // one of the scene stands there itself
            var m = G.Enemies.SpawnMannequin(Figure, new Vector3(p.Edge.x, y, p.Edge.y), p.Yaw, p.Pose); if (m == null) return false; m.State = MannequinState.Prop; m.Lethal = false; still = new GlimpseStill(); Started(s, p); return true;
        }
        /// <summary>There is one more of them than there was, and it faces him.</summary>
        bool Second(StoryState s, GlimpsePlace p)
        {
            string type = null; foreach (var t in G.Layout.Props) if (t.Id == p.Thing) type = t.Type; if (type == null) return false; var at = new Vector3(p.Edge.x, Floor(p), p.Edge.y);
            if (!G.World.SpawnProp(type, at, Mathf.Atan2(G.Player.EyePos.x - at.x, G.Player.EyePos.z - at.z) * Mathf.Rad2Deg, Plush)) return false; still = new GlimpseStill(); Started(s, p); return true;
        }
        void Still(StoryState s, float dt)
        {
            var face = now.Eyes(Floor(now)); var m = Moment(s, false); if (leaving && m.Scene) { Stop(); return; } if (!still.Tick(dt, G.Player.GazeAngle(face), Seen(face, .04f), leaving || m.Scene || m.Hunt || !m.Plays)) return; var p = now; var how = still.End; Away();
            if (p.Kind == GlimpseKind.Figure && how != GlimpseEnd.Unseen && Flat(G.Player.EyePos, p.Edge) < 16f) { G.Audio?.Sfx("cloth_move", face, .4f); G.UI?.Caption("glimpse_cap_coats", face); } Over(how); after = null;
        }
        static void Away() { G.Enemies?.Despawn(Figure); G.World?.Despawn(Plush); }

        // ------------------------------------------------------------------ what is left
        void After(float dt)
        {
            var p = after; float y = Floor(p); if ((afterFor += dt) > 150f) { after = null; return; } var edge = new Vector3(p.Edge.x, y + 1.1f, p.Edge.y);
            if (!put) { put = true; if (p.Gift != null && !book.Given) { var q = p.Beside(.32f, .1f); var at = new Vector3(q.x, y, q.y); if (!Seen(at + Vector3.up * .1f, .05f) && G.World.SpawnProp(p.Gift, at, p.Yaw + 24f, Gift)) { book.Give(); G.Audio?.Sfx("put_down", at, .35f); G.UI?.Caption("glimpse_cap_gift", at); } } }
            if (!traced && ended == GlimpseEnd.Unseen)
            {
                if (p.Door != null) { if (!Seen(edge, .06f)) { traced = true; stands = p.Leaves; G.World.Door(p.Door)?.OpenBy(stands, 0f); } }
                else { traced = true; if (p.Smear >= 0f) Smear(p, y); }
            }
            if (settled || p.Door == null || Flat(G.Player.EyePos, p.Edge) > 4.5f || Mathf.Abs(G.Player.Transform.position.y - y) > 2f) return;
            settled = true; bool ajar = stands > 0f; if (ajar) G.World.Door(p.Door)?.OpenBy(stands + .04f, 1.8f); G.Audio?.Sfx(ajar ? "door_creak_slow" : "door_latch_metal", edge, .3f); G.UI?.Caption(ajar ? "glimpse_cap_settle" : "glimpse_cap_latch", edge); // nobody is there. The door has not come to rest yet
        }
        /// <summary>Four fingers of a dusty glove on the wall, higher than anybody reaches.</summary>
        void Smear(GlimpsePlace p, float y)
        {
            if (SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null) return; var mat = Blood.Plain("glimpse_smear", new Color(.13f, .11f, .085f), .12f); if (!mat) return;
            var v = new List<Vector3>(); var n = new List<Vector3>(); var t = new List<int>(); for (int i = 0; i < 4; i++) { float x = i * .027f, top = .02f * (i == 0 || i == 3 ? -1f : i == 1 ? .4f : .6f), len = .085f + .02f * (i % 3), w = .0075f; int k = v.Count; v.Add(new(x - w, top, 0)); v.Add(new(x + w, top + .004f, 0)); v.Add(new(x + w * .5f - .006f, top - len, 0)); v.Add(new(x - w * .3f - .006f, top - len * .93f, 0)); for (int j = 0; j < 4; j++) n.Add(Vector3.forward); t.AddRange(new[] { k, k + 2, k + 1, k, k + 3, k + 2 }); }
            var mesh = new Mesh { name = "glimpse smear" }; mesh.SetVertices(v); mesh.SetNormals(n); mesh.SetTriangles(t, 0); mesh.RecalculateBounds(); var g = new GameObject("glimpse smear") { layer = 12 }; var q = p.Edge + p.Right * (p.Left ? .05f : -.13f) + p.Face * (p.Smear + .003f);
            g.transform.SetPositionAndRotation(new Vector3(q.x, y + 2.1f, q.y), Quaternion.Euler(0, p.Yaw, 0)); g.AddComponent<MeshFilter>().sharedMesh = mesh; var r = g.AddComponent<MeshRenderer>(); r.sharedMaterial = mat; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; Blood.Room(r, g.transform.position + g.transform.forward * .2f); smears.Add(g);
        }

        /// <summary>The scene ends. If the player sees him at this moment he draws back as always, unless the next scene wants him; if not, he is gone before it is set up. After a death, and before a tape or a cut, it is over at once.</summary>
        void Leave() { hooked = null; if (now == null || G.Player == null || G.Player.Dead || !Met(now)) Stop(); else leaving = true; }
        /// <summary>Some of it is in the picture now.</summary>
        static bool Met(GlimpsePlace p) { foreach (var q in p.Shown(Floor(p))) if (Seen(q, .03f)) return true; return InSight(p); }
        /// <summary>Whatever is going on is over, without a word.</summary>
        public void Stop()
        {
            var p = now; bool any = p != null || waits != null; now = waits = null; act = null; still = null; leaving = false; if (!any) return; G.Audio?.Mute(Quiet, 0f, 1.5f); if (p != null && p.Kind != GlimpseKind.He) Away(); if (!ours) return; ours = false; var he = G.Enemies?.Peeky; if (he != null && he.State == PeekyState.Display && Peeps(he)) he.Vanish();
        }
    }
}
