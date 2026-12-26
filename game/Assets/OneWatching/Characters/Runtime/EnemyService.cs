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
        const string SeenKey = "director_peeky_seen", ScareKey = "director_scares"; const float MaxStep = .1f;
        readonly List<MannequinActor> mannequins = new(); readonly List<IMannequin> shown = new(); readonly Dictionary<string, MannequinActor> byId = new(); readonly Dictionary<string, IPuppet> people = new(); readonly List<IPuppet> cast = new(); readonly Dictionary<string, Transform> screens = new(); readonly List<string> deadScreens = new();
        readonly Director director = new(); readonly HashSet<string> poses = new(); PeekyActor peeky; CrowdStage crowd; KillCam kill; Vector3[] spots = new Vector3[16]; float[] distance = new float[16]; bool[] wants = new bool[16], token = new bool[16]; float doorsIn, spike, threat; Vector3 lastPlayer; bool hadPlayer, hunting;

        internal Transform Root => transform; internal DoorMap Doors { get; } = new(); internal Vector3 PlayerVelocity { get; private set; } internal float PlayerNoise { get; private set; } internal bool Grace => director.Grace > 0; internal MannequinActor Killer; internal PeekyActor Hugger => peeky; internal Director Director => director;
        /// <summary>By day, and in 1996, he is the mascot everybody loves.</summary>
        internal bool TameTime { get { var w = G.World; return w != null && (w.Era == Era.Y1996 || w.Preset == LightPreset.Open && Env.Chapter <= 1); } }

        // ------------------------------------------------------------------ life
        void Awake()
        {
            if (G.Enemies is Object o && o && o != this) { Destroy(this); return; } G.Enemies = this; peeky = new PeekyActor(this); crowd = new CrowdStage(this); kill = new KillCam(this);
        }
        void OnEnable() { Ev.Checkpoint += OnCheckpoint; Ev.PlayerDied += OnDied; Ev.PlayerRevived += OnRevived; Ev.RunStarted += OnRun; Ev.MenuEntered += OnMenu; Ev.Noise += OnNoise; Ev.PoseTell += OnTell; Ev.LightsRow += OnRow; Ev.Caption += OnCaption; }
        void OnDisable() { Ev.Checkpoint -= OnCheckpoint; Ev.PlayerDied -= OnDied; Ev.PlayerRevived -= OnRevived; Ev.RunStarted -= OnRun; Ev.MenuEntered -= OnMenu; Ev.Noise -= OnNoise; Ev.PoseTell -= OnTell; Ev.LightsRow -= OnRow; Ev.Caption -= OnCaption; }
        void OnDestroy()
        {
            if (kill == null) return; kill.Destroy(); peeky.Destroy(); foreach (var m in mannequins) m.Destroy(); foreach (var c in cast) c.Destroy(); crowd.Destroy(); mannequins.Clear(); cast.Clear(); Bodies.Release(); Dress.Release(); if (ReferenceEquals(G.Enemies, this)) G.Enemies = null;
        }
        void OnCheckpoint(string id) { director.Checkpoint(id); Store(); }
        void Store() { var g = G.Game; if (g == null) return; g.Set(SeenKey, director.PeekyVisible); g.Set(ScareKey, director.Scares); g.Keep(SeenKey); g.Keep(ScareKey); }
        void OnDied(string cause) { director.Died(); Store(); }
        void OnRevived() { director.Revived(); kill.Release(); }
        void OnRun() { kill.Release(); peeky.Forget(); Doors.Refresh(true); director.PeekyVisible = G.Game?.Get<float>(SeenKey) ?? 0; director.Scares = G.Game?.Get<int>(ScareKey) ?? 0; }
        void OnMenu() { DespawnAll(); SetCrowd("none"); }
        void OnTell(string kind) => peeky.Slip();
        void OnRow(Vector3 at, float left) => crowd.Row(left);
        void OnCaption(string id, Vector3? at, float seconds) { if (id == "cap_crowd" && crowd.Preset == "audience_1996") crowd.React("look", null, .5f); }

        // ------------------------------------------------------------------ frame
        void Update()
        {
            float all = Time.deltaTime; if (all <= 0) return; doorsIn -= all; if (doorsIn <= 0) { doorsIn = 5f; Doors.Refresh(); } Player(all); kill.Tick(all);
            bool auth = G.Authority; int chapter = Env.Chapter; float ease = G.Game?.EnemyEase ?? 1f, pace = director.Pace * ease; int steps = Mathf.Clamp(Mathf.CeilToInt(all / MaxStep), 1, 8); float dt = all / steps;
            for (int s = 0; s < steps; s++)
            {
                if (!kill.Holding) peeky.Tick(dt); if (auth && !kill.Holding) { if (s == 0) Tokens(); for (int i = 0; i < mannequins.Count; i++) mannequins[i].Tick(dt, pace, chapter); } for (int i = 0; i < cast.Count; i++) cast[i].Tick(dt);
            }
            for (int i = 0; i < mannequins.Count; i++) mannequins[i].LateTick(); crowd.Tick(all); Feel(all);
        }
        void LateUpdate() { float dt = Time.deltaTime; if (dt > 0) { peeky.Animate(dt); for (int i = 0; i < cast.Count; i++) cast[i].Animate(dt); } crowd.Draw(); }

        void Player(float dt)
        {
            var p = G.Player; spike = Mathf.Max(0, spike - dt * 1.6f); if (p == null || !p.Transform) { hadPlayer = false; PlayerVelocity = Vector3.zero; PlayerNoise = 0; return; }
            var at = p.Transform.position; var d = at - lastPlayer; lastPlayer = at; if (!hadPlayer || d.sqrMagnitude > 4f) { hadPlayer = true; PlayerVelocity = Vector3.zero; } else PlayerVelocity = Vector3.Lerp(PlayerVelocity, d / dt, Qx.K(9f, dt)); PlayerNoise = Mathf.Max(p.NoiseLevel, spike);
        }
        void Tokens()
        {
            int n = mannequins.Count; if (n == 0) return; if (distance.Length < n) { int size = Mathf.NextPowerOfTwo(n); Array.Resize(ref distance, size); Array.Resize(ref wants, size); Array.Resize(ref token, size); }
            for (int i = 0; i < n; i++) { var m = mannequins[i]; distance[i] = m.PathDistance; wants[i] = m.Wants; token[i] = m.Token; } HuntTokens.Assign(distance, wants, token, n, Gaze.MaxActiveMannequins(Env.Difficulty)); for (int i = 0; i < n; i++) mannequins[i].Token = token[i];
        }
        void Feel(float dt)
        {
            var me = G.Player; if (me == null || !me.Transform) { threat = 0; hunting = false; return; } var at = me.Transform.position; float t = 0; hunting = false; bool loud = false, on = peeky.Present && !peeky.Tame;
            if (on)
            {
                float d = Vector3.Distance(peeky.Transform.position, at); switch (peeky.State)
                {
                    case PeekyState.Chase: t = Mathf.Lerp(1f, .7f, Mathf.InverseLerp(4f, 22f, d)); hunting = loud = true; break; case PeekyState.Search: t = Mathf.Lerp(.85f, .4f, Mathf.InverseLerp(3f, 18f, d)); hunting = true; break; case PeekyState.Inspect: t = .8f; break; case PeekyState.Approach: t = Mathf.Lerp(.7f, .2f, Mathf.InverseLerp(1.5f, 14f, d)); break;
                    case PeekyState.Lurk: case PeekyState.Perform: t = Mathf.Lerp(.4f, .08f, Mathf.InverseLerp(2f, 14f, d)); break;
                }
            }
            for (int i = 0; i < mannequins.Count; i++) { var m = mannequins[i]; if (!m.Visible || m.State is not (MannequinState.Hunting or MannequinState.Stalker)) continue; if (m.State == MannequinState.Hunting && !m.Token) continue; float d = m.PathDistance; if (d > 20f) continue; float w = Mathf.Lerp(.8f, .1f, Mathf.InverseLerp(1.2f, 14f, d)) * (m.State == MannequinState.Hunting ? 1f : .55f); if (m.State == MannequinState.Hunting && d < 14f) hunting = true; t = Mathf.Max(t, w); }
            for (int i = 0; i < cast.Count; i++) if (cast[i] is PersonActor { Guarding: true } g && g.Visible) t = Mathf.Max(t, g.CanSeePlayer ? .75f : Mathf.Lerp(.35f, 0, Vector3.Distance(g.Transform.position, at) / 14f));
            threat = Mathf.MoveTowards(threat, t, dt * (t > threat ? 2.5f : .6f)); director.Tick(dt, threat, (G.Game?.Panic ?? 0) * .01f, on && me.Sees(peeky.Eye), on, loud);
        }

        // ------------------------------------------------------------------ what the actors ask
        internal float PlayerDistance(Vector3 p) => G.Player != null && G.Player.Transform ? Vector3.Distance(G.Player.Transform.position, p) : 999f;
        internal float Light(Vector3 p) => G.World == null || Env.Chapter < 3 ? 1f : G.World.LightAt(p + Vector3.up * 1.1f);
        internal int Others(MannequinActor self, out Vector3[] at)
        {
            if (spots.Length < mannequins.Count + 1) spots = new Vector3[Mathf.NextPowerOfTwo(mannequins.Count + 1)]; int n = 0; for (int i = 0; i < mannequins.Count; i++) if (mannequins[i] != self && mannequins[i].Visible) spots[n++] = mannequins[i].Position; if (peeky.Present) spots[n++] = peeky.Transform.position; at = spots; return n;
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
            if (id == null) return; if (id == "peeky") { peeky.Vanish(); return; } if (byId.TryGetValue(id, out var m)) { byId.Remove(id); mannequins.Remove(m); shown.Remove(m); if (Killer == m) Killer = null; m.Destroy(); } if (people.TryGetValue(id, out var c)) { people.Remove(id); cast.Remove(c); c.Destroy(); }
        }
        public void DespawnAll()
        {
            kill.Release(); foreach (var m in mannequins) m.Destroy(); foreach (var c in cast) c.Destroy(); mannequins.Clear(); shown.Clear(); byId.Clear(); cast.Clear(); people.Clear(); screens.Clear(); Killer = null; peeky.AsCameraHolder = false; peeky.Vanish(); threat = 0; hunting = false; spike = 0;
        }
        public void CalmAll() { peeky.Calm(); foreach (var m in mannequins) m.Calm(); }
        public void SetCrowd(string preset) => crowd.Set(preset); public void CrowdReact(string kind, Vector3? at = null, float strength = 1f) => crowd.React(kind, at, strength);
        public void PeekyScreen(string id, Transform screen) { if (id == null) return; if (screen) screens[id] = screen; else screens.Remove(id); }
        public bool MayAppear(Vector3 at) => !peeky.Present && director.MayAppear(Env.Chapter < 5) && director.FairSpawn(G.Player != null && G.Player.Sees(at + Vector3.up * 1.6f, .05f), PlayerDistance(at));
        public bool TryJumpscare() { bool ok = director.TryScare(); if (ok) Store(); return ok; }
        public void MakeNoise(Vector3 pos, float loudness, string who = "player") => Ev.Noise?.Invoke(pos, Mathf.Clamp01(loudness), who);
        void OnNoise(Vector3 at, float loud, string who)
        {
            if (who == "player") spike = Mathf.Max(spike, loud); peeky.Hear(at, loud, who); if (loud > .4f) for (int i = 0; i < mannequins.Count; i++) if ((mannequins[i].Position - at).sqrMagnitude < (4 + 14 * loud) * (4 + 14 * loud)) mannequins[i].Wake(); if (loud > .6f && crowd.Sim != null && crowd.Preset != "audience_1996") crowd.React("look", at, .5f);
        }
        public void KillCam(string kind, Action done) => kill.Play(kind, done);
    }
}
