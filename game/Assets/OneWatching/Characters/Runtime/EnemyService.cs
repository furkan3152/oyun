using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;
namespace OneWatching.Chars
{
    interface IPuppet : ICharacter { void Tick(float dt); void Animate(float dt); void Destroy(); }

    /// <summary>Everybody who is not Danny. Brains run in Update after the player has moved, bodies in LateUpdate.</summary>
    [ServiceProvider(-50), DefaultExecutionOrder(100), DisallowMultipleComponent]
    public sealed class EnemyService : MonoBehaviour, IEnemies
    {
        const string SeenKey = "director_peeky_seen", ScareKey = "director_scares"; const float MaxStep = .1f; /** decisions fall in steps of one length on every machine, or the same night would end differently at 144 pictures a second */ public const float Think = .02f; float thinks;
        readonly List<MannequinActor> mannequins = new(); readonly List<IMannequin> shown = new(); readonly Dictionary<string, MannequinActor> byId = new(); readonly Dictionary<string, IPuppet> people = new(); readonly List<IPuppet> cast = new(); readonly Dictionary<string, Transform> screens = new(); readonly List<string> deadScreens = new();
        readonly Director director = new(); readonly HashSet<string> poses = new(); PeekyActor peeky; CrowdStage crowd; KillCam kill; Vector3[] spots = new Vector3[16]; float[] distance = new float[16]; bool[] wants = new bool[16], token = new bool[16]; float doorsIn, spike, threat; Vector3 lastPlayer; bool hadPlayer, hunting;
        readonly HideWatch mine = new(), theirs = new(); HideMemory partnerHides = new(); readonly LookTally looks = new(); LetGoRule letGo; SeatedStage seats; readonly List<ShopRun> moves = new();

        internal Transform Root => transform; internal DoorMap Doors { get; } = new(); internal Vector3 PlayerVelocity { get; private set; } internal float PlayerNoise { get; private set; } internal bool Grace => director.Grace > 0; internal MannequinActor Killer; internal PeekyActor Hugger => peeky; internal Director Director => director;
        /// <summary>By day, and in 1996, he is the mascot everybody loves.</summary>
        internal bool TameTime { get { var w = G.World; return w != null && (w.Era == Era.Y1996 || w.Preset == LightPreset.Open && Env.Chapter <= 1); } }

        // ------------------------------------------------------------------ life
        void Awake()
        {
            if (G.Enemies is Object o && o && o != this) { Destroy(this); return; } G.Enemies = this; peeky = new PeekyActor(this); crowd = new CrowdStage(this); kill = new KillCam(this); seats = new SeatedStage(this);
        }
        void OnEnable() { Ev.Checkpoint += OnCheckpoint; Ev.PlayerDied += OnDied; Ev.PlayerRevived += OnRevived; Ev.RunStarted += OnRun; Ev.MenuEntered += OnMenu; Ev.Noise += OnNoise; Ev.PoseTell += OnTell; Ev.LightsRow += OnRow; Ev.Caption += OnCaption; Ev.BeatStarted += OnBeat; }
        void OnDisable() { Ev.Checkpoint -= OnCheckpoint; Ev.PlayerDied -= OnDied; Ev.PlayerRevived -= OnRevived; Ev.RunStarted -= OnRun; Ev.MenuEntered -= OnMenu; Ev.Noise -= OnNoise; Ev.PoseTell -= OnTell; Ev.LightsRow -= OnRow; Ev.Caption -= OnCaption; Ev.BeatStarted -= OnBeat; }
        void OnDestroy()
        {
            if (kill == null) return; kill.Destroy(); peeky.Destroy(); foreach (var m in mannequins) m.Destroy(); foreach (var c in cast) c.Destroy(); crowd.Destroy(); seats.Destroy(); mannequins.Clear(); cast.Clear(); Bodies.Release(); Dress.Release(); if (ReferenceEquals(G.Enemies, this)) G.Enemies = null;
        }
        void OnCheckpoint(string id) { director.Checkpoint(id); Store(); }
        void Store() { var g = G.Game; if (g == null) return; g.Set(SeenKey, director.PeekyVisible); g.Set(ScareKey, director.Scares); g.Keep(SeenKey); g.Keep(ScareKey); }
        void OnDied(string cause) { director.Died(); Store(); }
        void OnRevived() { mine.Reset(); director.Revived(); kill.Release(); }
        /// <summary>A hunt that the plan of the night puts into this beat begins, whatever breath is left.</summary>
        void OnBeat(string id) { var b = Beats.Short(id); bool hunts = false; if (G.Layout != null) foreach (var s in G.Layout.Steps) if (s.Id == b) hunts = s.Chase.Count > 0 || s.Hunt is { Length: > 0 }; director.Beat(b, hunts); Reseed(); }
        /// <summary>What they decide in this scene hangs on the seed of the night and on nothing that happened before.</summary>
        void Reseed() { peeky.Reseed(OneWatching.Rng.Tonight("peeky").Seed); foreach (var m in mannequins) m.Reseed(); thinks = 0f; }
        void OnRun() { mine.Reset(); theirs.Reset(); partnerHides = new HideMemory(); kill.Release(); peeky.Forget(); Doors.Refresh(true); director.PeekyVisible = G.Game?.Get<float>(SeenKey) ?? 0; director.Scares = G.Game?.Get<int>(ScareKey) ?? 0; }
        void OnMenu() { DespawnAll(); SetCrowd("none"); }
        int rehearsed = -1;
        /// <summary>Once in every chapter, because each has light of its own. They are drawn where the camera looks, but smaller than a point of the picture: even a scene that opens at once shows nothing of it.</summary>
        public void Rehearse() { int c = Env.Chapter; if (c == rehearsed || !Application.isPlaying) return; var cam = G.Player?.Cam; if (!cam || !cam.isActiveAndEnabled) cam = Camera.main; if (!cam) return; rehearsed = c; StartCoroutine(Rehearsal(cam.transform)); }
        System.Collections.IEnumerator Rehearsal(Transform eye)
        {
            var all = new GameObject("Rehearsal"); all.transform.SetParent(eye, false); all.transform.localPosition = Vector3.forward; all.transform.localScale = Vector3.one * .0002f;
            try { Bodies.Peeky(all.transform, false, out _); Bodies.Mannequin(all.transform, 0); foreach (var l in all.GetComponentsInChildren<LODGroup>(true)) l.enabled = false; foreach (var a in all.GetComponentsInChildren<Animator>(true)) a.enabled = false; } catch (Exception x) { Debug.LogException(x); }
            for (int i = 0; i < 3; i++) yield return null; if (all) Destroy(all);
        }
        void OnTell(string kind) => peeky.Slip();
        void OnRow(Vector3 at, float left) => crowd.Row(left);
        void OnCaption(string id, Vector3? at, float seconds) { if (id == "cap_crowd" && crowd.Preset == "audience_1996") crowd.React("look", null, .5f); }

        // ------------------------------------------------------------------ frame
        void Update()
        {
            float all = Time.deltaTime; if (all <= 0) return; doorsIn -= all; if (doorsIn <= 0) { doorsIn = 5f; Doors.Refresh(); } Player(all); Hiding(all); kill.Tick(all); peeky.Reverse(all);
            bool auth = G.Authority; int chapter = Env.Chapter; float ease = G.Game?.EnemyEase ?? 1f, pace = director.Pace * ease; int steps = Mathf.Clamp(Mathf.CeilToInt(all / MaxStep), 1, 8); float dt = all / steps;
            for (int s = 0; s < steps; s++)
            {
                if (!kill.Holding && !Still) peeky.Tick(dt); for (int i = 0; i < cast.Count; i++) cast[i].Tick(dt);
            }
            thinks = Mathf.Min(thinks + all, 1f); if (auth && !kill.Holding && !Still) Tokens(); for (; thinks >= Think; thinks -= Think) if (auth && !kill.Holding && !Still) for (int i = 0; i < mannequins.Count; i++) mannequins[i].Tick(Think, pace, chapter);
            for (int i = 0; i < mannequins.Count; i++) mannequins[i].LateTick(); crowd.Tick(all); seats.Tick(all); if (auth) Moves(all); Feel(all);
        }
        void LateUpdate() { float dt = Time.deltaTime; if (dt > 0) { peeky.Animate(dt); for (int i = 0; i < cast.Count; i++) cast[i].Animate(dt); } crowd.Draw(); seats.Draw(); }

        void Player(float dt)
        {
            var p = G.Player; spike = Mathf.Max(0, spike - dt * 1.6f); if (p == null || !p.Transform) { hadPlayer = false; PlayerVelocity = Vector3.zero; PlayerNoise = 0; return; }
            var at = p.Transform.position; var d = at - lastPlayer; lastPlayer = at; if (!hadPlayer || d.sqrMagnitude > 4f) { hadPlayer = true; PlayerVelocity = Vector3.zero; } else PlayerVelocity = Vector3.Lerp(PlayerVelocity, d / dt, Qx.K(9f, dt)); PlayerNoise = Mathf.Max(p.NoiseLevel, spike);
        }
        /// <summary>He learns from hiding only while somebody hunts, once for every time, and OCCUPIED never counts.</summary>
        void Hiding(float dt)
        {
            var p = G.Player; if (p == null || !p.Transform) return; var at = p.Transform.position; var f = p.HideFamily ?? (p.HidingIn != null ? "box" : null); mine.Tick(dt, f == HideKinds.Cover ? p.Cover : p.HidingIn ?? f, f, p.SeenHiding, HidePlaces.Marked(p.HidingIn), HunterNear(at), G.Run?.Hides);
            var c = G.Coop; if (c == null || !c.PartnerConnected || c.Solo || !G.Authority) { theirs.Tick(dt, null, null, false, false, false, partnerHides); return; } var i = c.PartnerInfo; var id = string.IsNullOrEmpty(i.HidingIn) ? null : i.HidingIn; theirs.Tick(dt, id, id == null ? null : G.Layout != null && G.Layout.Hide.TryGetValue(id, out var h) ? h.Family ?? "box" : "box", false, HidePlaces.Marked(id), HunterNear(i.Position), partnerHides);
        }
        bool HunterNear(Vector3 at)
        {
            if (peeky.Present && !peeky.Tame && peeky.State is PeekyState.Lurk or PeekyState.Approach or PeekyState.Search or PeekyState.Chase or PeekyState.Perform or PeekyState.Caring && Mathf.Abs(peeky.Transform.position.y - at.y) < 2.5f && Vector3.Distance(peeky.Transform.position, at) < HideWatch.Near) return true;
            for (int i = 0; i < mannequins.Count; i++) if (mannequins[i].Visible && mannequins[i].Token && mannequins[i].State == MannequinState.Hunting && mannequins[i].PathDistance < 14f) return true; return false;
        }
        internal HideWatch Watch(bool partner) => partner ? theirs : mine; internal HideMemory Hides(bool partner) => partner ? partnerHides : G.Run?.Hides;
        void Tokens()
        {
            int n = mannequins.Count; if (n == 0) return; if (distance.Length < n) { int size = Mathf.NextPowerOfTwo(n); Array.Resize(ref distance, size); Array.Resize(ref wants, size); Array.Resize(ref token, size); }
            for (int i = 0; i < n; i++) { var m = mannequins[i]; m.Sent.Tick(director.Relieving); distance[i] = m.PathDistance; wants[i] = m.Wants && (m.Meant || !director.Relieving); token[i] = m.Token; } HuntTokens.Assign(distance, wants, token, n, G.Coop is { PartnerConnected: true } ? Mathf.Min(PairTuning.Movers(Env.Difficulty), Gaze.MaxActiveMannequins(Env.Difficulty)) : Gaze.MaxActiveMannequins(G.Coop is { Solo: true } ? Difficulty.Viewer : Env.Difficulty)); for (int i = 0; i < n; i++) mannequins[i].Token = token[i];
        }
        void Feel(float dt)
        {
            var me = G.Player; if (me == null || !me.Transform) { threat = 0; hunting = false; return; } var at = me.Transform.position; float t = 0; hunting = false; bool loud = false, on = peeky.Present && !peeky.Tame;
            if (on)
            {
                float d = Vector3.Distance(peeky.Transform.position, at); switch (peeky.State)
                {
                    case PeekyState.Chase: t = Mathf.Lerp(1f, .7f, Mathf.InverseLerp(4f, 22f, d)); hunting = loud = true; break; case PeekyState.Search: t = Mathf.Lerp(.85f, .4f, Mathf.InverseLerp(3f, 18f, d)); hunting = true; break; case PeekyState.Inspect: t = .8f; break; case PeekyState.Approach: t = Mathf.Lerp(.7f, .2f, Mathf.InverseLerp(1.5f, 14f, d)); break;
                    case PeekyState.Lurk: case PeekyState.Perform: case PeekyState.Caring: t = Mathf.Lerp(.4f, .08f, Mathf.InverseLerp(2f, 14f, d)); break;
                }
            }
            for (int i = 0; i < mannequins.Count; i++) { var m = mannequins[i]; if (!m.Visible || m.State is not (MannequinState.Hunting or MannequinState.Stalker)) continue; if (m.State == MannequinState.Hunting && !m.Token) continue; float d = m.PathDistance; if (d > 20f) continue; float w = Mathf.Lerp(.8f, .1f, Mathf.InverseLerp(1.2f, 14f, d)) * (m.State == MannequinState.Hunting ? 1f : .55f); if (m.State == MannequinState.Hunting && d < 14f) hunting = true; t = Mathf.Max(t, w); }
            for (int i = 0; i < cast.Count; i++) if (cast[i] is PersonActor { Guarding: true } g && g.Visible) t = Mathf.Max(t, g.CanSeePlayer ? .75f : Mathf.Lerp(.35f, 0, Vector3.Distance(g.Transform.position, at) / 14f));
            threat = Mathf.MoveTowards(threat, t, dt * (t > threat ? 2.5f : .6f)); bool view = peeky.Here && me.Sees(peeky.Eye); var mind = G.Run?.Mind; director.Strain = mind?.Strain ?? 0; director.Tick(dt, threat, (G.Game?.Panic ?? 0) * .01f, on && view, on, loud); if (director.Eased()) mind?.AddStrain(Mind.By.Relief30);
            if (G.Authority && letGo.Tick(dt, director.Relieving, peeky.Hunts, peeky.SeesPlayer)) peeky.LetGo();
            // Whether he likes to look at him is asked at the few meetings the night has for it, in the suit of the day as well.
            int look = looks.Tick(dt, Beats.Short(G.Story?.CurrentBeat), view, view && me.InGaze(peeky.Eye, Gaze.PeekyHalfAngle), peeky.Here ? Vector3.Distance(peeky.Eye, me.EyePos) : 999f, out var entry); if (look != 0) mind?.Note(Habit.LOOK, look > 0, entry);
        }

        // ------------------------------------------------------------------ what the actors ask
        internal float PlayerDistance(Vector3 p) => G.Player != null && G.Player.Transform ? Vector3.Distance(G.Player.Transform.position, p) : 999f;
        internal float Light(Vector3 p) => G.World == null || Env.Chapter < 3 ? 1f : G.World.LightAt(p + Vector3.up * 1.1f);
        internal int Others(MannequinActor self, out Vector3[] at)
        {
            if (spots.Length < mannequins.Count + 1) spots = new Vector3[Mathf.NextPowerOfTwo(mannequins.Count + 1)]; int n = 0; for (int i = 0; i < mannequins.Count; i++) if (mannequins[i] != self && mannequins[i].Visible) spots[n++] = mannequins[i].Position; if (peeky.Here) spots[n++] = peeky.Transform.position; at = spots; return n;
        }
        internal ICollection<string> Neighbours(MannequinActor self) { poses.Clear(); for (int i = 0; i < mannequins.Count; i++) { var m = mannequins[i]; if (m != self && m.Visible && (m.Position - self.Position).sqrMagnitude < 36f) poses.Add(m.PoseName); } return poses; }
        internal PoseContext Context(bool partner)
        {
            if (partner) { var i = G.Coop.PartnerInfo; return new PoseContext { Crouching = i.Crouching, Running = i.Running, Filming = i.Filming || i.Phone, Hiding = !string.IsNullOrEmpty(i.HidingIn), Flashlight = i.Flashlight, Posing = i.Posing, Working = i.InMinigame }; }
            var p = G.Player; return p == null ? default : new PoseContext { Crouching = p.IsCrouching, Running = p.IsRunning, Filming = p.IsFilming, Hiding = p.HidingIn != null, Flashlight = p.Flashlight, Posing = p.IsPosing, Working = G.Minigames != null && G.Minigames.Active };
        }
        internal bool ScreenCentred()
        {
            if (screens.Count == 0 || G.Player == null) return false; bool hit = false; foreach (var s in screens) { if (!s.Value) deadScreens.Add(s.Key); else if (!hit && s.Value.gameObject.activeInHierarchy) hit = G.Player.InGaze(s.Value.position, Gaze.PeekyHalfAngle); } if (deadScreens.Count > 0) { foreach (var k in deadScreens) screens.Remove(k); deadScreens.Clear(); } return hit;
        }
        internal MannequinActor TakeKiller()
        {
            var k = Killer; Killer = null; if (k != null && mannequins.Contains(k) && k.Visible) return k; float best = 36f; k = null; var at = G.Player != null ? G.Player.EyePos : Vector3.zero; foreach (var m in mannequins) { float d = (m.Position - at).sqrMagnitude; if (m.Visible && d < best) { best = d; k = m; } } return k;
        }

        // ------------------------------------------------------------------ contract
        public IPeeky Peeky => peeky; public IReadOnlyList<IMannequin> Mannequins => shown; public bool AnyoneHunting => hunting; public float Threat => threat; public float Tension => director.Tension;
        public IMannequin SpawnMannequin(string id, Vector3 pos, float yaw, string pose = "idle", int number = 0)
        {
            if (string.IsNullOrEmpty(id)) id = "mannequin_" + mannequins.Count; if (byId.ContainsKey(id)) Despawn(id); var m = new MannequinActor(this, id, pos, yaw, pose, number); byId[id] = m; mannequins.Add(m); shown.Add(m); return m;
        }
        public IMannequin Mannequin(string id) => id != null && byId.TryGetValue(id, out var m) ? m : null; public ICharacter Character(string id) => id != null && people.TryGetValue(id, out var c) ? c : null;
        public ICharacter SpawnCharacter(string kind, string id, Vector3 pos, float yaw)
        {
            kind = (kind ?? "man").ToLowerInvariant(); if (string.IsNullOrEmpty(id)) id = kind; if (people.ContainsKey(id)) Despawn(id); IPuppet c = kind.Contains("echo") || kind.Contains("doll") ? new DollActor(this, kind, id, pos, yaw) : new PersonActor(this, kind, id, pos, yaw); people[id] = c; cast.Add(c); return c;
        }
        public void Despawn(string id)
        {
            if (id == null) return; if (id == "peeky") { peeky.Vanish(); return; } if (byId.TryGetValue(id, out var m)) { byId.Remove(id); mannequins.Remove(m); shown.Remove(m); if (Killer == m) Killer = null; m.Destroy(); if (id.StartsWith(HideFigure)) { var place = id.Substring(HideFigure.Length); if (HidePlaces.By(place) == id) HidePlaces.Free(place); } } if (people.TryGetValue(id, out var c)) { people.Remove(id); cast.Remove(c); c.Destroy(); }
        }
        public void DespawnAll()
        {
            kill.Release(); for (int i = mannequins.Count - 1; i >= 0; i--) if (mannequins[i].Id.StartsWith(HideFigure)) Despawn(mannequins[i].Id); seats.Clear(); foreach (var r in moves) r.End(); moves.Clear(); DarkFrame = Still = false; foreach (var m in mannequins) m.Destroy(); foreach (var c in cast) c.Destroy(); mannequins.Clear(); shown.Clear(); byId.Clear(); cast.Clear(); people.Clear(); screens.Clear(); Killer = null; peeky.AsCameraHolder = false; peeky.ReverseGaze(null); peeky.Vanish(); threat = 0; hunting = false; spike = 0;
        }
        public void CalmAll() { peeky.Calm(); foreach (var m in mannequins) m.Calm(); }
        public void SetCrowd(string preset) => crowd.Set(preset); public void CrowdReact(string kind, Vector3? at = null, float strength = 1f) => crowd.React(kind, at, strength);
        public void PeekyScreen(string id, Transform screen) { if (id == null) return; if (screen) screens[id] = screen; else screens.Remove(id); }
        public bool MayAppear(Vector3 at) => !peeky.Here && peeky.State != PeekyState.HoldsDown && director.MayAppear(Env.Chapter < 5) && director.FairSpawn(G.Player != null && G.Player.Sees(at + Vector3.up * 1.6f, .05f), PlayerDistance(at));
        // ------------------------------------------------------------------ the shop moves, a full house, somebody in your place
        const string HideFigure = "hide_figure_"; public bool DarkFrame { get; set; } public bool Still { get; set; }
        /// <summary>He learns in this beat: they come as near as they like, but nobody kills him (layout.json, "no_kill").</summary>
        internal bool Learns { get { string s = G.World?.Step ?? G.Story?.CurrentBeat; if (!ReferenceEquals(s, learnsIn)) { learnsIn = s; learns = DeathPlan.Learns(G.Layout, s); } return learns; } } string learnsIn; bool learns;
        /// <summary>Somebody looks at a figure that stands or would stand there.</summary>
        internal bool Watched(Vector3 at) { var p = G.Player; for (int i = 0; i < 2; i++) { var q = at + Vector3.up * (i == 0 ? 1.5f : .7f); if (p != null && p.Sees(q, .04f)) return true; if (G.Coop is { PartnerConnected: true, Solo: false } c && c.AnyoneSees(q)) return true; } return false; }
        bool Place(string id, out Vector3 at) { at = default; if (id == null) return false; if (byId.TryGetValue(id, out var m)) { at = m.Position; return true; } if (G.Layout == null || !G.Layout.TryGet(id, out var a)) return false; at = a.Pos; return true; }
        public bool MoveTheShop(string source, string target)
        {
            if (!G.Authority) return false; if (!Place(source, out var from) || G.Layout == null || !G.Layout.TryGet(target, out var to)) { Env.Warn($"the shop has no '{source}' or no '{target}' to move"); return false; } if (Watched(from) || Watched(to.Pos)) return false; foreach (var r in moves) if (r.Move.Source == source || r.Move.Target == target) return false; moves.Add(new ShopRun { Move = new ShopMove(source, target), From = from, To = to }); return true;
        }
        sealed class ShopRun { public ShopMove Move; public Vector3 From; public Layout.Anchor To; GameObject lens; int loop; public void Whir(Transform root) { lens = new GameObject("Lens"); lens.transform.SetParent(root, false); lens.transform.position = From + Vector3.up * 2.2f; Env.Sfx("lens_focus", lens.transform.position, .6f); loop = G.Audio?.Loop("peeky_servo_loop", lens.transform, .8f, 24f) ?? 0; } public void End() { if (!lens) return; G.Audio?.StopLoop(loop, .15f); Object.Destroy(lens, .5f); lens = null; } }
        void Moves(float dt)
        {
            for (int i = moves.Count - 1; i >= 0; i--)
            {
                var r = moves[i]; int now = r.Move.Tick(dt, Watched(r.From) || Watched(r.To.Pos)); if (now == 1) r.Whir(transform); if (now == 2) { if (byId.TryGetValue(r.Move.Source, out var m)) m.Teleport(r.To.Pos, r.To.Yaw); Env.Sfx("mannequin_scrape", r.To.Pos); } if (!r.Move.Over) continue; r.End(); moves.RemoveAt(i); if (now == 2) Ev.ShopMoved?.Invoke(r.Move.Source, r.Move.Target);
            }
        }
        public void SeatFigures(string group, IReadOnlyList<Layout.Anchor> places) => seats.Set(group, places); public void SeatedWatch(string group, Transform target) => seats.Watch(group, target);
        /// <summary>Somebody already sits there, the way he would.</summary>
        public IMannequin FillHide(string hideId)
        {
            if (hideId == null || G.Layout == null || !G.Layout.Hide.TryGetValue(hideId, out var a) && !G.Layout.TryGet(hideId, out a)) { Env.Warn($"no hiding place '{hideId}' to fill"); return null; }
            var id = HideFigure + hideId; var m = SpawnMannequin(id, HidePlaces.At(a), a.Yaw, PoseSentence.Inside(Env.Family(hideId), a.Eye)); m.Lethal = false; HidePlaces.Occupy(hideId, id); return m;
        }
        public bool TryJumpscare() { bool ok = director.TryScare(); if (ok) Store(); return ok; }
        public void MakeNoise(Vector3 pos, float loudness, string who = "player") => Ev.Noise?.Invoke(pos, Mathf.Clamp01(loudness), who);
        void OnNoise(Vector3 at, float loud, string who)
        {
            if (who == "player") spike = Mathf.Max(spike, loud); peeky.Hear(at, loud, who); if (loud > .4f) for (int i = 0; i < mannequins.Count; i++) if ((mannequins[i].Position - at).sqrMagnitude < (4 + 14 * loud) * (4 + 14 * loud)) mannequins[i].Wake(); if (loud > .6f && crowd.Sim != null && crowd.Preset != "audience_1996") crowd.React("look", at, .5f);
        }
        public void KillCam(string kind, Action done) => kill.Play(kind, done);
    }
}
