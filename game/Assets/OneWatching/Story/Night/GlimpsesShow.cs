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
        readonly Dictionary<string, string> fits = new(StringComparer.Ordinal); Layout fitsIn; Beat beat; IGame game; float wait, ran; bool broken;
        /** what is going on now */ GlimpsePlace now; GlimpseAct act; GlimpseStill still; bool ours, wrote; GameObject turned; /** what is left of the last one */ GlimpsePlace after; GlimpseEnd ended; float afterFor, stands; bool traced, settled, put; readonly List<GameObject> smears = new();
        /** the door that has been set for him */ string ready; float readyAt; readonly HashSet<string> tried = new(StringComparer.Ordinal);
        /// <summary>The place that is being looked from now, or null. For the bot and the tests.</summary>
        public string Now => now?.Id; public GlimpseBook Book => book;

        /// <summary>Once a frame, from the story runner. Whatever goes wrong here ends the glimpses of this scene and nothing else.</summary>
        public void Tick(StoryState s, float dt)
        {
            if (dt <= 0f || G.Game == null || G.Player == null || !G.Player.Transform || G.Enemies == null || G.World == null || G.Layout == null) return;
            try { if (s.Beat != beat || game != G.Game || G.Game.RunTime < ran - 1f) Enter(s); ran = G.Game.RunTime; if (!broken) Step(s, dt); }
            catch (Exception e) { Debug.LogException(e); broken = true; try { Stop(); } catch (Exception) { now = null; ours = false; } }
        }
        void Enter(StoryState s)
        {
            if (now != null) Stop(); bool loaded = s.Loading || game != G.Game || G.Game.RunTime < ran - 1f; beat = s.Beat; game = G.Game; broken = false; ready = null; tried.Clear(); wait = 0f; if (!loaded) return;
            book.Reload(); after = null; foreach (var g in smears) if (g) UnityEngine.Object.Destroy(g); smears.Clear(); G.World.Despawn(Gift);
        }
        void Step(StoryState s, float dt)
        {
            var he = G.Enemies.Peeky; bool taken = he != null && he.State != PeekyState.Dormant && !ours; book.Note(G.Game.RunTime, taken && !he.Tame, G.Enemies.AnyoneHunting); // on a tape it is 1996: that is not tonight
            if (now != null) { if (now.Kind == GlimpseKind.He) He(s, he, dt); else Still(s, dt); return; }
            if (after != null) After(dt); if ((wait -= dt) > 0f || beat == null) return; wait = Look; var m = Moment(s, taken); string id = Beats.Short(beat.Id);
            foreach (var p in GlimpsePlaces.Open(id, G.Game.NewGamePlus, h => G.Run?.Mind.On(h) ?? 0, m.Beat, q => !tried.Contains(q.Id) && Fits(q))) if (book.May(p, m, out _) && Begin(s, p)) return;
        }
        /// <summary>What the rules want to know about this moment.</summary>
        public static GlimpseMoment Moment(StoryState s, bool taken)
        {
            var p = G.Player; string goal = s.Goal.Kind; return new GlimpseMoment
            {
                Plays = G.Game.Mode == GameMode.Story && !(G.Modes?.SpeedrunActive ?? false) && !(G.Net?.Active ?? false) && !G.Game.InMenu && !G.Game.Paused && !G.Game.Busy, Now = G.Game.RunTime, Beat = s.BeatTime, Taken = taken, Speech = s.Speaking || (G.Audio?.Speaking ?? false),
                Scene = s.InCutscene || s.CutDepth > 0 || s.Frozen > 0 || s.Reel != null || s.CameraTaken || p.CameraTaken || p.Locked || p.Dead || p.Grabbed, Reads = G.UI != null && G.UI.PhoneOpen || GameInput.IdleSeconds > 15f, Hides = p.HidingIn != null, Hunt = G.Enemies.AnyoneHunting,
                Hands = p.Held != null || p.IsPosing || p.IsFilming || G.Minigames != null && G.Minigames.Active || p.InFocus is { Enabled: true, HoldSeconds: > 0f } && GameInput.Held(GameAction.Interact) || goal is "answer" or "breathe" or "choose" or "crouch" or "hide" or "hold" or "look" or "look_away" or "minigame" or "pose" or "press" or "write",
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

        static bool InSight(GlimpsePlace p) { foreach (var q in p.Hidden(Floor(p))) if (Seen(q, .03f)) return true; return false; }

        bool Begin(StoryState s, GlimpsePlace p)
        {
            var pl = G.Player; float y = Floor(p), far = Flat(pl.EyePos, p.Edge); if (far < p.Near || far > p.Far || !Among(G.World.RoomAt(pl.Transform.position + Vector3.up * .3f), p.Seen)) return false; var face = p.Eyes(y);
            if (p.Kind != GlimpseKind.He) { if (Seen(face, .06f)) return false; return p.Kind == GlimpseKind.Figure ? Stand(s, p, y) : Turn(s, p); }
            var he = G.Enemies.Peeky; if (he == null || he.State != PeekyState.Dormant) return false; if (p.Door != null && !Ajar(p)) return false;
            float angle = pl.GazeAngle(face); if (p.Behind ? angle < 65f : angle < 7f || angle > 60f) return false; // not into a gaze that rests there already
            int shown = 0; foreach (var q in p.Shown(y)) if (Free(q)) shown++; if (shown < 2 || !Covered(p)) return false;
            var root = p.Root; he.Appear(new Vector3(root.x, y, root.y), p.Yaw, PeekyState.Display); he.Lethal = false; he.EyesOn = false; he.Attention = 0f; he.LookAt(pl.Cam ? pl.Cam.transform : pl.Transform); he.SetPose(PoseOf(p, false)); ours = true;
            act = new GlimpseAct(GlimpseAct.Stay(G.Game.Difficulty)); Started(s, p); G.Audio?.Mute(Quiet, .45f, 1.6f); return true;
        }
        void Started(StoryState s, GlimpsePlace p) { now = p; wrote = false; after = null; book.Begin(p.Slot, G.Game.RunTime); s.OnLeave(Stop); }
        static string PoseOf(GlimpsePlace p, bool back) => "glimpse_" + (p.Left ? "left" : "right") + (p.Low ? "_low" : "") + (back ? "_back" : "");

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
        void He(StoryState s, IPeeky he, float dt)
        {
            var p = now; var root = p.Root; if (he == null || he.State != PeekyState.Display || !he.Transform || Flat(he.Transform.position, root) > .6f || he.PoseName is not { } pose || !pose.StartsWith("glimpse_", StringComparison.Ordinal)) { ours = false; Over(GlimpseEnd.Broken); return; } // a scene has him now
            he.Attention = 0f; var pl = G.Player; var face = p.Eyes(Floor(p)); bool sees = Seen(face); var was = act.Now; var m = Moment(s, false); bool stop = !m.Free; float far = Flat(pl.EyePos, root);
            var t = act.Tick(dt, pl.GazeAngle(face), sees, far, pl.IsRunning, stop);
            if (!wrote && p.Line != null && t == GlimpseAct.Phase.Stays && act.T > .8f && act.Looked <= 0f && s.Live) { wrote = true; s.Post(p.Line, 3f); } // she has seen it, he has not
            if (t == GlimpseAct.Phase.Draws && was != t) he.SetPose(PoseOf(p, true), .4f);
            bool away = t == GlimpseAct.Phase.Gone || t == GlimpseAct.Phase.Draws && act.T > GlimpseAct.DrawsFor * (far < 5f ? .55f : .85f); if (!away || InSight(p) && act.Seconds < 60f) return; // he does not vanish before anybody's eyes; behind the wall he waits until nobody can see him there
            ours = false; he.Vanish(); Over(act.End);
        }
        void Over(GlimpseEnd how)
        {
            G.Audio?.Mute(Quiet, 0f, 3f); book.End(now.Slot, how, G.Game.RunTime); if (how != GlimpseEnd.Broken) { after = now; ended = how; afterFor = 0f; traced = settled = put = false; } now = null; act = null; still = null;
        }

        // ------------------------------------------------------------------ those that never move while he looks
        bool Stand(StoryState s, GlimpsePlace p, float y)
        {
            foreach (var x in G.Enemies.Mannequins) if (x != null && x.Transform && Flat(x.Transform.position, p.Edge) < 1.6f) return false; // one of the scene stands there itself
            var m = G.Enemies.SpawnMannequin(Figure, new Vector3(p.Edge.x, y, p.Edge.y), p.Yaw, p.Pose); if (m == null) return false; m.State = MannequinState.Prop; m.Lethal = false; still = new GlimpseStill(); Started(s, p); return true;
        }
        bool Turn(StoryState s, GlimpsePlace p)
        {
            var o = G.World.Prop(p.Thing); if (!o || !o.activeInHierarchy) return false; Layout.PropDef def = null; foreach (var t in G.Layout.Props) if (t.Id == p.Thing) def = t; if (def == null) return false;
            var at = o.transform.position; float to = Mathf.Atan2(G.Player.EyePos.x - at.x, G.Player.EyePos.z - at.z) * Mathf.Rad2Deg; if (G.Game.NewGamePlus) to = def.Yaw + 180f; else if (Mathf.Abs(Mathf.DeltaAngle(to, def.Yaw)) < 35f) return false; // it would look the same
            if (!G.World.SpawnProp(def.Type, at, to, Plush)) return false; o.SetActive(false); turned = o; still = new GlimpseStill(); Started(s, p); return true;
        }
        void Still(StoryState s, float dt)
        {
            var face = now.Eyes(Floor(now)); if (!still.Tick(dt, G.Player.GazeAngle(face), Seen(face, .04f), !Moment(s, false).Free)) return; var p = now; var how = still.End; Away();
            if (p.Kind == GlimpseKind.Figure && how != GlimpseEnd.Unseen && Flat(G.Player.EyePos, p.Edge) < 14f) { G.Audio?.Sfx("cloth_move", face, .4f); G.UI?.Caption("glimpse_cap_coats", face); } Over(how); after = null;
        }
        void Away() { G.Enemies?.Despawn(Figure); if (turned) { G.World?.Despawn(Plush); turned.SetActive(true); } turned = null; }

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

        /// <summary>The scene ends, or he died: whatever is going on is over, without a word.</summary>
        public void Stop()
        {
            var p = now; now = null; act = null; still = null; if (p == null) return; G.Audio?.Mute(Quiet, 0f, 1.5f); Away(); if (!ours) return; ours = false; var he = G.Enemies?.Peeky; if (he != null && he.State == PeekyState.Display && he.PoseName is { } pose && pose.StartsWith("glimpse_", StringComparison.Ordinal)) he.Vanish();
        }
    }
}
