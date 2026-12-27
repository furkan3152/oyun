using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
namespace OneWatching
{
    // Twelve televisions, and he is on one of them: from behind, a little too high, right now.
    public sealed partial class Ch4a
    {
        const int Mine = 5, OfficeTv = 6; const string Self = "feed_danny", OfficeCam = "office_1", Chair = "security_office_chair_1";
        static readonly string[] tvs = { "tv_1", "tv_2", "tv_3", "tv_4", "tv_5", "tv_6", "tv_7", "tv_8", "tv_9", "tv_10", "tv_11", "tv_12" };
        /// <summary>Three demo circuits of four. Their switches sit where they sit on every demo set: under the lower edge, on the left, so that customers do not find them.</summary>
        static readonly int[][] circuits = { new[] { 0, 1, 4, 5 }, new[] { 2, 3, 6, 7 }, new[] { 8, 9, 10, 11 } }; static readonly int[] switchAt = { 4, 6, 8 };
        /// <summary>The middle of a picture on the wall, as the shop has hung them.</summary>
        static Vector3 Tv(int i) => Off("volt_tvwall", (i % 4 - 1.5f) * 1.585f, 1.1f, 2.47f - i / 4 * .845f);
        static Vector3 ChairAt() { var p = G.World?.Prop(Chair); return p ? p.transform.position : Off("security_desk", 1.6f, -.5f); }

        static void WallSetup(StoryContext c) { Night(c, "info_desk", 23000); c.Dial(0f, true); Commuters(c.Loading); }
        static void WallEnd(StoryContext c)
        {
            foreach (var r in riders) G.Enemies?.Despawn(r); if (G.Enemies?.Mannequin("volt_extra") is { } m) m.State = MannequinState.Prop; if (G.World?.Door("d_volt") is { } d) d.OpenBy(1.7f, c.Loading ? 0f : 1.4f);
            for (int i = 0; i < tvs.Length; i++) if (i != OfficeTv) { G.World?.ShowCamera(tvs[i], null); G.World?.SetScreen(tvs[i], null); } G.World?.ShowCamera(tvs[OfficeTv], "cam_6"); // one goes on running: an empty room with a chair
        }

        /// <summary>The grille finishes the movement it began at closing time. A vacuum under the edge sends it up again, as the safety rail of every such grille does.</summary>
        static async Awaitable Grille(StoryContext c)
        {
            var d = G.World?.Door("d_volt"); if (d == null) return; var at = d.Position; if (!G.World.Prop("grille_vacuum")) c.Spawn("vacuum", at, StoryContext.At("volt_door").Yaw + 25f, "grille_vacuum", true);
            while (true)
            {
                d.OpenBy(1.75f, 2.6f); await c.Wait(2.6f); c.Sfx("shutter_stop", at, .5f); await c.Wait(2.2f); while (Flat(c.Me, at) < 1.1f) await c.Frame(); /* it never comes down on him */
                d.OpenBy(.16f, 3.4f); for (float t = 0f; t < 3.2f; t += c.Dt) { if (Flat(c.Me, at) < 1.1f) break; await c.Frame(); } c.Sfx("vacuum_bump", at, .7f); await c.Wait(.4f); c.Sfx("vacuum_chirp", at, .4f);
            }
        }

        // ---- c4.02
        static async Awaitable TvWall(StoryContext c) => await c.Race(OnTheWall, async b => await b.Until(() => In(b, "security"))); // he may go and look for himself. Then he sees the chair before the picture of it
        static async Awaitable OnTheWall(StoryContext c)
        {
            c.Beside(Grille); c.Objective("c4_02_ui_03", "volt_door", "c4_02_ui_03_hint");
            var ad = Poster(); var poster = c.Spot("volt_poster", ad, "ui_world_peek", s => { G.UI?.ShowNote("c4_02_note_01"); G.UI?.AddNote("c4_02_note_01"); }, 0f, 2f); var ride = Ride(c); c.Extras("poster_or_ride", poster, ride);
            using (c.Goal("goto", "volt_center", StoryContext.Pos("volt_center"), 2f)) await c.Until(() => c.Room == "volthouse");
            c.Beside(b => b.Say("c4_02_danny_01")); var extra = Figure("volt_extra", Off("volt_center", 4.6f, 2.2f), StoryContext.At("volt_center").Yaw + 200f, "present");
            using (c.Goal("goto", "volt_tvwall", StoryContext.Pos("volt_tvwall"), 2.4f)) await c.Until(() => c.Near("volt_tvwall", 6.5f), 16f);

            string version = c.Version("11"); var film = new Filmed(c, c.NG ? -1f : .5f); c.OnLeave(film.Dispose); c.Beside(film.Run); var wall = new Wall(c, version); c.OnLeave(wall.Leave); c.Beside(wall.Run); c.Beside(wall.Shuts); c.Clip("N08", () => Tv(Mine), 24f, 9f); c.Sfx("tv_on", Tv(Mine), .8f); c.LoopAt("tv_wall_loop", Tv(6), .5f, 16f);
            bool shoved = false; void Hit(Vector3 _) { if (shoved) return; shoved = true; c.Beside(async b => { await b.Wait(1.3f); await b.Until(() => !b.S.Speaking, 6f); await b.Say("c4_02_danny_07"); }); } Ev.VacuumHit += Hit; c.OnLeave(() => Ev.VacuumHit -= Hit);
            var off = new StorySpot[3]; for (int k = 0; k < 3; k++) { int n = k; var at = Tv(switchAt[k]) + StoryContext.At("volt_tvwall").Rot * new Vector3(-.5f, -.4f, -.05f); off[k] = c.Spot("tv_switch_" + (k + 1), at, "ui_off", s => { c.Sfx("vhs_button", at, .8f); wall.SwitchOff(n); }, 0f, 1.9f); }
            c.Beside(async b => { await b.Until(() => wall.Dark >= 1); await b.Wait(1.6f); await Wheels(b); }); c.Beside(async b => { await b.Until(() => wall.Dark >= 2); if (extra == null) return; extra.TurnHeadTo(G.Player?.EyePos ?? b.Me); if (b.Diff == Difficulty.Viewer) return; await b.Wait(4f); extra.State = MannequinState.Stalker; });
            c.Beside(async b => { await b.Until(() => wall.HeIsOn && b.Looking(wall.HisPicture, 14f)); if (!await b.Until(() => !b.S.Speaking, 6f)) return; await b.Say("c4_02_danny_06"); });

            // He finds himself, says so, and only then understands what he has said.
            await c.LookAt(Tv(Mine), .35f, 14f, 14f); if (c.Speedrun) { G.World?.AddCamera(OfficeCam, Off("security_monitors", 0f, .45f, 2.5f), ChairAt() + Vector3.up * .5f, 62f); wall.Only(OfficeTv, OfficeCam); G.UI?.Toast(StoryContext.T("c4_02_ui_04"), 4f); await c.LookAt(Tv(OfficeTv), .5f, 13f, 6f); c.Done(); return; } // himself, and the room he has to go to
            if (wall.Dark == 0)
            {
                c.Viewers(26000, 30f); c.ChatAt((.4f, "c4_02_chat_01"), (3.4f, "c4_02_chat_08"), (6f, "c4_02_chat_09"), (9.5f, "c4_02_chat_07"), (13f, "c4_02_chat_02"), (18f, "c4_02_chat_04")); await c.Say("c4_02_danny_02"); await c.Wait(.5f); await c.Say("c4_02_danny_03"); await c.Wait(.7f);
                if (c.NG) { film.Raise(3.2f); await c.Wait(1f); } else film.Arm(c.Now, 2.3f); c.Anim("wave", .15f); await c.Say("c4_02_danny_04"); await c.Wait(.6f); c.ChatLater("c4_02_chat_03", .4f); var lens = film.Eye;
                using (c.Goal("look", null, lens, 30f)) await c.Until(() => G.Player == null || G.Player.GazeAngle(Tv(Mine)) > 95f, 8f); await c.Wait(.5f); await c.Say("c4_02_danny_05"); // nobody. A ceiling, a row of boxes, and what he has just seen came from there
            }
            if ((G.Game?.Sanity ?? 100f) < 45f) c.ChatLater("c4_02_chat_05", 3f); wall.He = true;
            while (wall.Dark < 3) { int k = !wall.IsDark(1) ? 1 : !wall.IsDark(2) ? 2 : 0; using var g = c.Goal("interact", off[k].Id, off[k].Focus, 1.9f); int was = wall.Dark; await c.Until(() => wall.Dark > was, 20f); }

            // What is left is the picture he came for.
            await c.Wait(1.1f); var seat = ChairAt(); G.World?.AddCamera(OfficeCam, Off("security_monitors", 0f, .45f, 2.5f), seat + Vector3.up * .5f, 62f); using var turning = c.BesideUntil(TurnTheChair); wall.Only(OfficeTv, OfficeCam); G.UI?.Toast(StoryContext.T("c4_02_ui_04"), 4f);
            await c.LookAt(Tv(OfficeTv), 1f, 13f); await c.Say("c4_02_danny_10"); c.Done(); await c.Wait(1.2f); bool loud = await c.Until(() => G.Enemies == null || G.Enemies.TryJumpscare(), 6f);
            // Every television shows him at once. Then they are off, one after another, and on the last one his arm goes up. He has not moved it.
            film.Zoom = 1f; wall.All(Self); c.Sfx(loud ? "sting_reveal" : "crt_on", Tv(Mine), loud ? 1f : .6f); if (loud) G.Player?.Shake(.35f, .5f); c.Chat("c4_02_chat_10"); await c.Wait(1.7f);
            for (int i = 0; i < tvs.Length; i++) { int k = (i * 5 + 3) % 12; if (k == Mine) continue; wall.Kill(k); await c.Wait(.09f); }
            film.Raise(1.3f); await c.Wait(1.35f); wall.Kill(Mine); c.Mute(.85f, .2f); await c.Wait(3.2f); await c.Say("c4_02_danny_09"); c.Mute(0f, 3f); c.FromHer("c4_02_chat_06", 1.5f); wall.Only(OfficeTv, "cam_6"); await c.Wait(2f);
        }

        /// <summary>The advertisement in the window. If the shop has none, the glass beside the door.</summary>
        static Vector3 Poster() { if (G.Layout != null) foreach (var p in G.Layout.Props) if (p.Type == "poster_volthouse" && Flat(p.Pos, StoryContext.Pos("volt_door")) < 9f) return p.Pos + Vector3.up * .3f; return Off("volt_door", -3.3f, 1.2f, 1.5f); }

        /// <summary>One lens turns, and it does not turn to him. Then the chargers let go of what was hanging on them.</summary>
        static async Awaitable Wheels(StoryContext c)
        {
            var at = Tv(3); c.Sfx("lens", at, .9f); c.Caption("bark_cap_lens_away", at, 2.4f); await c.Wait(1.4f); for (int i = 0; i < 3; i++) { c.Sfx("vacuum_chirp", Off("volt_vacuums", (i - 1) * .9f, -.4f, .2f), .7f); await c.Wait(.5f); } G.World?.Hazards?.Vacuums(true);
        }

        /// <summary>One of them carries a grown man for two and a half metres. It is the best thing that has happened since midnight.</summary>
        static StorySpot Ride(StoryContext c)
        {
            var dock = Off("volt_vacuums", 1.9f, -.6f); if (G.World != null && !G.World.Prop("ride_vacuum")) c.Spawn("vacuum", dock, StoryContext.At("volt_vacuums").Yaw + 180f, "ride_vacuum", true);
            return c.Spot("ride_vacuum", dock + Vector3.up * .3f, "story_ui_ride", s => c.Beside(async b =>
            {
                var body = G.World?.Prop("ride_vacuum"); var way = StoryContext.At("volt_vacuums").Rot * Vector3.back; using (b.Freeze("vacuum", play: true)) { int hum = b.Loop("vacuum_loop", G.Player?.Transform, .7f); for (float t = 0f; t < 2.8f; t += b.Dt) { b.MoveBody(way * (.9f * Mathf.SmoothStep(0f, 1f, t) * b.Dt)); if (body) body.transform.position = b.Me; await b.Frame(); } G.Audio?.StopLoop(hum, .3f); b.Sfx("vacuum_bump", b.Me, .6f); }
                if (!b.HasDoll(10)) b.TakeDoll(10, b.Me + Vector3.up);
            }), 0f, 1.8f, true, () => G.World?.Prop("ride_vacuum"));
        }

        /// <summary>It turns as a chair turns after somebody has got up: slower and slower, and as long as he looks it does not quite stop.</summary>
        static async Awaitable TurnTheChair(StoryContext c) { var p = G.World?.Prop(Chair); if (!p) return; float speed = 95f; while (p) { speed = Mathf.Max(7f, speed - c.Dt * 9f); p.transform.Rotate(0f, speed * c.Dt, 0f, Space.World); await c.Frame(); } }

        /// <summary>What the twelve sets show, and which of them are off by now. Few pictures, each on several sets: a house camera is slow.</summary>
        sealed class Wall
        {
            readonly StoryContext c; readonly string version; readonly string[] shows = new string[12]; readonly bool[] dead = new bool[12], circuit = new bool[3]; readonly List<string> places = new(); readonly float every; int step = -1, his = -1; bool frozen; Transform lens; string fed, shuts;
            public bool He; public int Dark { get; private set; } public bool HeIsOn => his >= 0 && !dead[his]; public Vector3 HisPicture => his >= 0 ? Tv(his) : Vector3.zero; public bool IsDark(int k) => circuit[k];
            public Wall(StoryContext c, string version) { this.c = c; this.version = version; every = c.ByDiff(10f, 8f, 5f); Places(); Stills(); }
            /** what the night has taken of him, one set each, in the order in which it happened. Where there is none, a place that is empty now */ readonly Texture2D[] taken = new Texture2D[12];
            void Stills()
            {
                if (G.Game == null || c.Speedrun) return; var free = new List<int>(); for (int i = 0; i < 12; i++) if (i != Mine && i != OfficeTv && !(version == "show+" && i % 4 == 1)) free.Add(i);
                var l = NightAlbum.Pick(G.Game.Get(NightAlbum.Flag, ""), free.Count, version switch { "hide+" => "hide", "hide-" => "run", "care+" => "care", "show+" => "clip", "probe+" => "room", _ => null }); int n = 0; foreach (var s in l) if (NightAlbum.Load(s.Beat) is { } t) { taken[free[n]] = t; G.World?.SetScreen(tvs[free[n++]], t); }
            }
            void Places()
            {
                switch (version)
                {
                    case "hide+": Hidden(); break; // every place he has lain in tonight, live and empty
                    case "hide-": places.AddRange(new[] { "cam_15", "cam_3", "cam_24" }); break; // the hall he has run down, again and again
                    case "probe+": places.AddRange(new[] { "cam_9", "cam_22", "cam_17", "cam_13" }); break; // rooms he has not been in, with the light on
                    case "care+": G.World?.AddCamera("kept", Off("info_desk", 1.7f, -1.9f, 2.3f), Off("info_desk", 0f, .3f, 1f), 46f); places.AddRange(new[] { "kept", "cam_3", "cam_1" }); break; // what he has put right, still right
                }
                if (places.Count == 0) places.AddRange(new[] { "cam_3", "cam_8", "cam_10", "cam_1" });
            }
            void Hidden()
            {
                var m = G.Run?.Hides; if (m == null || G.Layout == null || G.World == null) return; var kinds = new HashSet<string>();
                bool Show(Layout.Anchor h) { if (places.Count >= 4 || !NightStills.Before(h, out var from, out var low)) return false; string id = "hid_" + places.Count; G.World.AddCamera(id, from, low, 58f); places.Add(id); kinds.Add(h.Family ?? HideKinds.Family(h.Kind)); shuts ??= h.Id; return true; }
                foreach (var id in m.Places) if (G.Layout.TryGet(id, out var h)) Show(h);
                if (m.Places.Count == 0) foreach (var h in G.Layout.Hide.Values) { string f = h.Family ?? HideKinds.Family(h.Kind); if (f != null && m.Uses(f) > 0 && !kinds.Contains(f)) Show(h); } // a night from before he kept the places
            }
            /// <summary>The place he used last: when he finds it on one of the sets, its door is just being closed.</summary>
            public async Awaitable Shuts(StoryContext b)
            {
                if (shuts == null || G.World?.Door(shuts) is not { } d || d.Openness > .05f || Flat(d.Position, b.Me) < 12f) return; d.OpenBy(.45f, 0f); c.OnLeave(() => d.Close(.1f));
                bool Found() { for (int i = 0; i < 12; i++) if (shows[i] == "hid_0" && !dead[i] && b.Looking(Tv(i), 9f)) return true; return false; } await b.Until(Found); await b.Wait(.6f); d.OpenBy(0f, 2.4f);
            }
            public async Awaitable Run(StoryContext b) { while (!frozen) { Next(); await b.Wait(every); } }
            void Next()
            {
                step++; if (fed != null) { G.Enemies?.PeekyScreen(fed, null); fed = null; } his = -1;
                for (int i = 0; i < 12; i++) Put(i, i == Mine || version == "show+" && i % 4 == 1 ? Self : taken[i] ? null : places[(i * 3 + step + i / 4) % places.Count]);
                if (!He) return; int at = -1; if (version == "look+") { float best = 40f; for (int i = 0; i < 12; i++) if (i != Mine && !dead[i] && G.Player != null && G.Player.GazeAngle(Tv(i)) is var a && a < best) { best = a; at = i; } } // where the eye rests, there he stands
                if (at < 0) for (int k = 0; k < 12 && at < 0; k++) { int i = (step * 7 + k * 5 + 3) % 12; if (i != Mine && !dead[i]) at = i; } if (at < 0) return; if (Him() is not { } cam) return; his = at; Put(at, cam); fed = tvs[at]; lens = c.S.Point("his_picture", Tv(at), Quaternion.identity); G.Enemies?.PeekyScreen(fed, lens);
            }
            /// <summary>He stands before a camera of the upper floor, or, for whoever puts things back, at the desk with the lost things.</summary>
            string Him()
            {
                var p = G.Enemies?.Peeky; if (p == null || G.Layout == null || p.State is PeekyState.Chase or PeekyState.Search or PeekyState.Approach) return null; if (version == "care+") { var at = Off("info_desk", .4f, .45f, 1f); if (p.State == PeekyState.Dormant) p.Care("put_back", at, 9f); return "kept"; }
                if (!G.Layout.Cameras.TryGetValue("cam_9", out var cam)) return null; if (p.State == PeekyState.Dormant) { var d = cam.Look - cam.Pos; d.y = 0; var at = cam.Pos + d.normalized * 5.2f; at.y = G.Layout.FloorY(cam.Storey); p.Appear(at, YawTo(at, cam.Pos), PeekyState.Display); } return "cam_9";
            }
            void Put(int i, string cam) { if (dead[i] || shows[i] == cam) return; shows[i] = cam; G.World?.ShowCamera(tvs[i], cam); }
            public void SwitchOff(int k) { if (circuit[k]) return; circuit[k] = true; Dark++; foreach (int i in circuits[k]) Kill(i); }
            public void Kill(int i) { if (dead[i] && shows[i] == null) return; dead[i] = true; shows[i] = null; if (fed == tvs[i]) { G.Enemies?.PeekyScreen(fed, null); fed = null; } G.World?.ShowCamera(tvs[i], null); G.World?.SetScreen(tvs[i], null); }
            void Stop() { frozen = true; He = false; if (fed != null) G.Enemies?.PeekyScreen(fed, null); fed = null; if (G.Enemies?.Peeky is { State: PeekyState.Display or PeekyState.Caring or PeekyState.Lurk } p && (p.Transform == null || Unseen(p.Transform.position))) p.Vanish(); }
            public void Only(int i, string cam) { Stop(); for (int k = 0; k < 12; k++) if (k != i) Kill(k); dead[i] = false; Put(i, cam); }
            public void All(string cam) { Stop(); for (int i = 0; i < 12; i++) { dead[i] = false; Put(i, cam); } }
            public void Leave() { Stop(); for (int i = 0; i < 12; i++) if (taken[i]) { if (shows[i] == null) G.World?.SetScreen(tvs[i], null); UnityEngine.Object.Destroy(taken[i]); taken[i] = null; } }
        }

        /// <summary>Danny as the cameras of the house see him. His own body has no head in the first person, so a second one walks in his steps, half a second late, and only the lenses of the house see it. In a second night it is a second early.</summary>
        sealed class Filmed : IDisposable
        {
            struct Sample { public float T, Yaw; public Vector3 At; public bool Phone, Low; }
            readonly StoryContext c; readonly float late; readonly ICharacter body; readonly Renderer[] his, own; readonly bool[] was; readonly Sample[] ring = new Sample[160]; int n; readonly Action<ScriptableRenderContext, Camera> begin, end; Camera house; bool gone, swapped; string plays; float armFrom = -1f, armTo = -1f, fov = 62f, still; Vector3 eye, look;
            /// <summary>Where the picture is taken from: behind him, over his head. It moves only while he does not look there.</summary>
            public Vector3 Eye => eye; /** 1: as close as it gets */ public float Zoom;
            public Filmed(StoryContext c, float late, bool shown = true)
            {
                this.c = c; this.late = late; var p = G.Player; own = p != null && p.Transform ? p.Transform.GetComponentsInChildren<Renderer>(true) : Array.Empty<Renderer>(); was = new bool[own.Length]; if (shown && p?.Transform) body = c.Person("danny", "danny_filmed", c.Me, p.Transform.eulerAngles.y); his = body?.Transform ? body.Transform.GetComponentsInChildren<Renderer>(true) : Array.Empty<Renderer>(); foreach (var r in his) r.forceRenderingOff = true;
                begin = Begin; end = End; RenderPipelineManager.beginCameraRendering += begin; RenderPipelineManager.endCameraRendering += end; if (p?.Transform) { eye = Want(p.Transform.eulerAngles.y); look = c.Me + Vector3.up * 1.2f; }
            }
            bool House(Camera cam) { if (house) return cam == house; if (!cam || cam.enabled || cam.name != "Second camera") return false; house = cam; return true; }
            void Begin(ScriptableRenderContext _, Camera cam) { if (gone || swapped || !House(cam)) return; swapped = true; for (int i = 0; i < own.Length; i++) if (own[i]) { was[i] = own[i].forceRenderingOff; own[i].forceRenderingOff = true; } foreach (var r in his) if (r) r.forceRenderingOff = false; }
            void End(ScriptableRenderContext _, Camera cam) { if (!swapped || !House(cam)) return; Back(); }
            void Back() { if (!swapped) return; swapped = false; for (int i = 0; i < own.Length; i++) if (own[i]) own[i].forceRenderingOff = was[i]; foreach (var r in his) if (r) r.forceRenderingOff = true; }
            /// <summary>He raises an arm at this moment; the picture follows when its time has come.</summary>
            public void Arm(float now, float seconds) { armFrom = now + late; armTo = armFrom + seconds; }
            /// <summary>The picture does it first.</summary>
            public void Raise(float seconds) { armFrom = c.Now; armTo = armFrom + seconds; }
            Vector3 Want(float yaw)
            {
                var me = c.Me; var back = Quaternion.Euler(0f, yaw, 0f) * Vector3.back; for (float d = 3.1f; d > 1.2f; d -= .6f) { var p = me + back * d + Vector3.up * 2.75f; if (G.World == null || G.World.CanSee(p, me + Vector3.up * 1.6f)) return p; } return me + back * 1.1f + Vector3.up * 2.75f;
            }
            public async Awaitable Run(StoryContext b) { while (!gone) { if (G.Player?.Transform) Tick(b.Dt); await b.Frame(); } }
            void Tick(float dt)
            {
                var p = G.Player; float now = c.Now, yaw = p.Transform.eulerAngles.y; ring[n++ % ring.Length] = new Sample { T = now, At = c.Me, Yaw = yaw, Phone = p.IsFilming, Low = p.IsCrouching }; Sample s = Then(now - Mathf.Max(0f, late)), before = Then(now - Mathf.Max(0f, late) - .15f); var go = s.At - before.At; go.y = 0f; float speed = s.T > before.T ? go.magnitude / (s.T - before.T) : 0f;
                if (body?.Transform) { var at = s.At; if (late < 0f && speed > .3f) at += go / (s.T - before.T) * -late; body.Teleport(at, s.Yaw); Play(now >= armFrom && now < armTo ? "wave" : speed > 3f ? "run" : speed > .35f ? "walk" : s.Low ? "crouch" : s.Phone ? "film" : "idle"); }
                // the lens: patient, never where he looks
                still = speed > .2f ? 0f : still + dt; if (!p.InGaze(eye, 48f)) { var want = Want(yaw); eye = (want - eye).sqrMagnitude > 36f ? want : Vector3.MoveTowards(eye, want, dt * 1.5f); } look = Vector3.MoveTowards(look, s.At + Vector3.up * 1.25f, dt * 3f); fov = Mathf.MoveTowards(fov, Mathf.Lerp(62f, 24f, Mathf.Max(Zoom, Mathf.Clamp01((still - 14f) / 50f))), dt * (Zoom > 0f ? 90f : 2f));
                G.World?.AddCamera(Self, eye, look, fov);
            }
            Sample Then(float t) { int have = Mathf.Min(n, ring.Length); for (int i = 1; i <= have; i++) { var s = ring[(n - i) % ring.Length]; if (s.T <= t || i == have) return s; } return ring[0]; }
            void Play(string clip) { if (plays == clip) return; plays = clip; if (clip is "walk" or "run" or "idle") { body.SetPose("idle", .2f); if (clip != "idle") body.Play(clip, .2f); } else body.SetPose(clip == "wave" ? "wave" : clip == "film" ? "copy_film" : "copy_crouch", .22f); }
            public void Dispose() { if (gone) return; gone = true; Back(); RenderPipelineManager.beginCameraRendering -= begin; RenderPipelineManager.endCameraRendering -= end; }
        }
    }
}
