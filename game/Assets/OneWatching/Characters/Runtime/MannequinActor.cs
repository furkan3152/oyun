using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;
namespace OneWatching.Chars
{
    /// <summary>One shop mannequin. It is only ever seen standing still; everything it does happens between two looks.</summary>
    sealed class MannequinActor : IMannequin
    {
        readonly EnemyService svc; readonly MannequinBrain brain; readonly PoseSentence sentence; readonly GameObject root, model; readonly HumanRig rig; readonly CapsuleCollider body; readonly List<Vector3> path = new(24); readonly Renderer[] renderers; readonly Renderer tag; readonly Material tagMaterial; readonly string homePose; readonly int seed;
        Vector3 home; float homeYaw, pathIn, wake, doorWait, cracks, zoneIn; bool pathOk, resting; LastSight sight; float turnIn; Vector3 turnedTo; public SentAnyway Sent; public bool Meant => Sent.On; IDoor door; Material[] own; Transform turnTo; string pose; float gaze = 180f; readonly Vector3[] parts = new Vector3[4]; ICollection<string> near;
        public string Id { get; } public int Number { get; } public Transform Transform => root ? root.transform : null; public string PoseName => pose; public bool SeenNow => brain.Seen; public HumanRig Rig => rig; public float PathDistance { get; private set; } = 999f; public bool Token; public bool Wants => visible && State == MannequinState.Hunting && !resting; public Vector3 Position => root.transform.position; public MannequinBrain Brain => brain;
        public float Speed { get => brain.Speed; set => brain.Speed = Mathf.Max(.05f, value); } public bool Lethal { get => brain.Lethal; set => brain.Lethal = value; } public float Patience { get => brain.Patience; set => brain.Patience = Mathf.Max(.7f, value); } bool visible = true;
        public MannequinState State { get => brain.State; set { if (brain.State == value) return; brain.State = value; Sent.Sent(svc.Director.Relieving); sight.Forget(); if (value == MannequinState.Seated) Strike("sit"); resting = false; brain.Rest(value == MannequinState.Returned ? .6f : 1.2f); pathIn = 0; PathDistance = 999f; if (value is MannequinState.Stalker or MannequinState.Hunting) sentence.Reset(); } }
        public bool Visible { get => visible; set { if (visible == value) return; visible = value; model.SetActive(value); body.enabled = value; brain.ForgetSight(); } }
        public float Cracks { get => cracks; set { value = Mathf.Clamp01(value); if (Mathf.Approximately(cracks, value)) return; cracks = value; Crack(); } }

        public MannequinActor(EnemyService s, string id, Vector3 pos, float yaw, string pose, int number)
        {
            svc = s; Id = id; Number = number; seed = Hash(id) + number; brain = new MannequinBrain(OneWatching.Rng.Tonight(id, number).Seed); homePose = string.IsNullOrEmpty(pose) ? "idle" : pose; sentence = new PoseSentence(homePose, seed); if (!Poses.Has(homePose)) Env.Warn($"mannequins have no pose '{homePose}'; 'stand' is used");
            root = new GameObject("Mannequin " + id) { layer = Env.LEnemy }; root.transform.SetParent(s.Root, false); body = root.AddComponent<CapsuleCollider>(); body.radius = .22f; body.height = 1.8f; body.center = new Vector3(0, .92f, 0); model = Bodies.Mannequin(root.transform, seed, number); rig = new HumanRig(model.transform, seed, Env.Ground); if (number > 0) tag = Bodies.HangTag(rig.Map, number, out tagMaterial);
            renderers = model.GetComponentsInChildren<Renderer>(true); foreach (var r in renderers) { r.gameObject.layer = Env.LEnemy; if (r is SkinnedMeshRenderer k) { var b = k.localBounds; b.Expand(1f); k.localBounds = b; } } home = Env.GroundAt(pos); homeYaw = yaw; Put(home, yaw); Strike(homePose); zoneIn = seed % 25 * .01f; // not all of a full shop in the same frame
        }
        public static int Hash(string s) { int h = 17; foreach (char c in s ?? "") h = h * 31 + c; return h & 0x7fffffff; }
        void Put(Vector3 p, float yaw) { root.transform.SetPositionAndRotation(p, Quaternion.Euler(0, yaw, 0)); int z = Env.Zone(p); foreach (var r in renderers) if (r) Env.SetZone(r, z); }
        void Strike(string name) { pose = name; rig.Snap(name); }
        /// <summary>"copy": the body Danny shows right now.</summary>
        public void SetPose(string name, float blend = 0f) { if (name == "copy") name = PoseSentence.Mirror(svc.Context(false)); if (name != null && !Poses.Has(name)) Env.Warn($"mannequins have no pose '{name}'; 'stand' is used"); Strike(name ?? homePose); }
        public void Teleport(Vector3 pos, float yaw) { Put(Env.GroundAt(pos), yaw); rig.Snap(pose); brain.ForgetSight(); pathIn = 0; }
        public void TurnHeadTo(Vector3 p) => rig.TurnHead(p); public void LookAt(Transform t) { turnTo = t; turnedTo = Vector3.one * 9999f; if (t && State != MannequinState.Seated) rig.TurnHead(t.position); }
        public void Wake() => wake = 5f; public void Calm() { if (State is MannequinState.Hunting or MannequinState.Stalker) State = MannequinState.Prop; }
        void Crack()
        {
            if (own == null) { var l = new List<Material>(); foreach (var r in renderers) { if (r == tag) continue; var ms = r.sharedMaterials; for (int i = 0; i < ms.Length; i++) { ms[i] = new Material(ms[i]); l.Add(ms[i]); } r.sharedMaterials = ms; } own = l.ToArray(); }
            foreach (var m in own) { m.SetFloat("_CrackAmount", Mathf.Lerp(.12f, 1f, cracks)); m.SetVector("_CrackAt", new Vector4(Mathf.Sin(seed) * .1f, 1.2f, .1f, 1)); }
        }
        public void Destroy() { if (own != null) foreach (var m in own) Object.Destroy(m); if (tagMaterial) Object.Destroy(tagMaterial); if (root) Object.Destroy(root); }

        // ------------------------------------------------------------------ sight
        void Points(Vector3 at) { parts[0] = at + Vector3.up * 1.68f; parts[1] = at + Vector3.up * 1.2f; parts[2] = at + Vector3.up * .8f; parts[3] = at + Vector3.up * .3f; }
        /// <summary>Smallest angle to any body point somebody has in sight. 180 = nobody.</summary>
        float Look(Vector3 at, out bool screen)
        {
            screen = false; float best = 180f; var p = G.Player; Points(at); if (p != null && G.Coop is not { EyesShut: true }) for (int i = 0; i < 4; i++) { float a = p.GazeAngle(parts[i]); if (a >= best || a > 100f || !Env.Sight(p.EyePos, parts[i])) continue; best = a; if (a > MannequinBrain.Exit && !screen) screen = p.Sees(parts[i], .02f); if (a < 20f) break; }
            var c = G.Coop; if (best > MannequinBrain.Enter && c != null && c.PartnerConnected && !c.Solo) for (int i = 0; i < 3; i++) if (c.AnyoneSees(parts[i])) return 0; return best;
        }

        // ------------------------------------------------------------------ tick
        internal void Reseed() => brain.Seed(OneWatching.Rng.Tonight(Id, Number).Seed);
        public void Tick(float dt, float pace, int chapter)
        {
            if (!visible || !root) return; zoneIn -= dt; if (!brain.Moves) { if (State == MannequinState.Prop) { if (zoneIn <= 0) { float every = svc.PlayerDistance(Position) > 45f ? .75f : .25f; zoneIn += every; gaze = Look(Position, out _); Senses(every, 0, false, chapter, 999f, true); } } else if (State == MannequinState.Seated && (zoneIn <= 0)) { zoneIn += .25f; gaze = Look(Position, out _); Senses(.25f, svc.Light(Position), false, chapter, 999f, true); } return; }
            wake -= dt; var pos = Position; Vector3 goal; bool partner = false; if (State == MannequinState.Returned) goal = home; else { goal = Prey(out partner); if (!partner && G.Player != null) goal = sight.Goal(G.Player.VisibleFrom(pos + Vector3.up * 1.62f), goal, pos); else sight.Forget(); }
            gaze = Look(pos, out bool screen); pathIn -= dt; if (pathIn <= 0 && !resting) { pathIn = brain.Seen ? 1.2f : .4f; pathOk = Env.Path(pos, goal, path); PathDistance = pathOk ? Env.Length(pos, path) : 999f; }
            if (State == MannequinState.Returned && !resting) { float hd = Qx.FlatDist(pos, home); if (hd < .1f && Mathf.Abs(pos.y - home.y) < .3f) { Settle(); return; } if (!brain.Seen && brain.UnseenFor > 1.2f && svc.PlayerDistance(pos) > 11f && svc.PlayerDistance(home) > 9f && Look(home, out _) > 100f) { Put(home, homeYaw); Strike(homePose); Settle(); return; } }
            if (resting) return; bool idle = GameInput.IdleSeconds > 12f && !partner; float speed = brain.Speed; brain.Speed = speed * pace * (wake > 0 ? 1.45f : 1f); var cue = Senses(dt, svc.Light(pos), screen, chapter, PathDistance, State == MannequinState.Returned || Token || State == MannequinState.Stalker && (Meant || !svc.Director.Relieving), idle || sight.Hidden && !partner && State == MannequinState.Hunting); brain.Speed = speed;
            stands = svc.Doors.FrameAt(pos, out var frame) && svc.PlayerDistance(pos) < 7f ? stands + dt : 0f; if (stands > Spacing.Blocks && brain.UnseenFor > MannequinBrain.UnseenGrace && !svc.Grace && G.Player is { Dead: false }) { LetsHimPass(frame); return; }
            if ((cue & MannequinCue.Grab) != 0) { Grab(partner); return; } if ((cue & MannequinCue.Step) != 0) Step(goal, partner, chapter, idle);
        }
        /// <summary>It has stood in the only door for some time and he has not taken his eyes off it. The next time he does it stands beside the door, and the way is open. No hunt is worth a night that cannot go on.</summary>
        void LetsHimPass(in DoorMap.Item door)
        {
            var from = Position; int n = svc.Others(this, out var others); var me = G.Player != null && G.Player.Transform ? G.Player.Transform.position : from;
            for (int k = 0; k < 8; k++)
            {
                var at = Env.GroundAt(Spacing.BesideFrame(k, door.Pos, door.Width, door.AlongX, me)); if (Mathf.Abs(at.y - from.y) > .4f || svc.Doors.InFrame(at) || Qx.FlatDist(at, me) < 1.2f || !Env.Path(from, at, path) || Env.Length(from, path) > 4.5f || Qx.FlatDist(path[^1], at) > .25f) continue; bool free = true; for (int i = 0; i < n; i++) if (Mathf.Abs(others[i].y - at.y) < 1.5f && Qx.FlatDist(others[i], at) < Spacing.Min) free = false;
                if (!free || Look(at, out bool scr) <= MannequinBrain.Exit || scr) continue; Put(at, Qx.YawOf(me - at)); Strike("stand"); rig.TurnHead(G.Player?.EyePos ?? me); Env.Sfx("mannequin_scrape", at, 1f); Ev.MannequinStepped?.Invoke(Id, at); G.World?.Stir(at, Id); stands = 0f; pathIn = 0; brain.Rest(Spacing.LetsPass); return;
            }
            stands -= .5f; brain.Rest(.5f);
        }
        float stands;
        MannequinCue Senses(float dt, float light, bool screen, int chapter, float distance, bool token, bool idle = false)
        {
            var p = G.Player; var s = new MannequinSenses { GazeAngle = gaze, OnScreen = screen, NeedsLight = chapter >= 3, Light = light, PlayerIdle = idle, Grace = svc.Grace, Token = token, PlayerDead = p == null || p.Dead, PathDistance = distance, Dt = dt }; brain.Learns = svc.Learns; return brain.Tick(s);
        }
        void Settle() { resting = true; PathDistance = 0; if (pose != homePose && !brain.Seen) { Put(home, homeYaw); Strike(homePose); } else Put(home, homeYaw); }
        Vector3 Prey(out bool partner)
        {
            partner = false; var p = G.Player; var mine = p != null && p.Transform ? p.Transform.position : Position; var c = G.Coop; if (c == null || !c.PartnerConnected || c.Solo) return mine; var i = c.PartnerInfo; if (i.Dead || i.Caught || i.Absent || i.Away) return c.Caught ? home : mine; if (c.Caught) { partner = true; return i.Position; } if (p == null || p.Dead || Vector3.Distance(i.Position, Position) < Vector3.Distance(mine, Position) - 1.5f) { partner = true; return i.Position; } return mine;
        }
        void Step(Vector3 goal, bool partner, int chapter, bool idle)
        {
            var pos = Position; if (!Env.Path(pos, goal, path)) { PathDistance = 999f; return; } PathDistance = Env.Length(pos, path); float size = brain.StepSize(PathDistance); if (size < .12f) return; bool follows = State != MannequinState.Hunting || !brain.Kills;
            /* whoever only follows never stops in a narrow door: he would shut it for good for somebody who keeps an eye on him */ if (follows && (size = Spacing.PastTheSill(size, PathDistance - (State == MannequinState.Returned ? 0f : MannequinBrain.StalkDistance), d => svc.Doors.InFrame(Along(pos, d)))) < .12f) return; /* a hunter stops in one only when he is about to take hold */ if (!follows && PathDistance > 2.6f && Spacing.PastTheSill(size, PathDistance - MannequinBrain.GrabReach - .2f, d => svc.Doors.InFrame(Along(pos, d))) is var past && past > .12f) size = past; var to = Along(pos, size); var shut = svc.Doors.Blocking(pos, to, 1.9f, out bool fast);
            if (shut != null)
            {
                // It stands at a closed door until nobody has looked for a while. Then the door is open.
                if (shut != door) { door = shut; doorWait = 6f; } doorWait -= Mathf.Max(.5f, MannequinBrain.StepLength / Mathf.Max(.2f, brain.Speed)); if (fast) return; if (doorWait <= 0) { if (shut.Kind == "shutter") shut.OpenBy(1.95f, 3f); else shut.Open(2.4f); door = null; } return;
            }
            int n = svc.Others(this, out var others); if (!Spacing.Fit(pos, ref to, others, n) || follows && svc.Doors.InFrame(to)) return; to = Env.GroundAt(to);
            // Where it will stand must be out of sight as well, or the player would see it appear.
            float land = Look(to, out bool scr); if ((land <= MannequinBrain.Exit || scr) && (chapter < 3 || svc.Light(to) > MannequinBrain.LitOff)) { brain.Rest(.35f); return; } var c = G.Coop; if (c != null && c.PartnerConnected && !c.MayStep(Id)) { brain.Rest(.2f); return; }
            var eye = partner ? c.PartnerInfo.Eye : G.Player?.EyePos ?? goal + Vector3.up * 1.6f; bool home_ = State == MannequinState.Returned; float yaw = home_ ? Qx.FlatDist(to, home) < .15f ? homeYaw : Qx.YawOf(home - to) : Qx.YawOf(goal - to); Put(to, yaw);
            if (home_) Strike(Qx.FlatDist(to, home) < .15f ? homePose : "stand"); else { near = svc.Neighbours(this); var x = svc.Context(partner); x.Distance = PathDistance - size; x.Lethal = brain.Kills && !idle; x.Hiding |= sight.Hidden && !partner; x.WasLit = chapter >= 3; Strike(sentence.Next(x, near)); if (sentence.Beat != PoseSentence.Cover) rig.TurnHead(eye); }
            pathIn = 0; if (!home_ || svc.PlayerDistance(to) < 14f) Env.Sfx("mannequin_scrape", to, home_ ? .6f : 1f); Ev.MannequinStepped?.Invoke(Id, to); G.World?.Stir(to, Id);
        }
        Vector3 Along(Vector3 from, float d) { for (int i = 0; i < path.Count; i++) { float s = Vector3.Distance(from, path[i]); if (s >= d) return Vector3.Lerp(from, path[i], d / s); d -= s; from = path[i]; } return from; }
        void Grab(bool partner)
        {
            if (partner) { var c = G.Coop; if (c == null || !c.MayGrabPartner(Id) || !c.CatchPartner(Id, "mannequin")) { brain.Rest(1f); return; } Env.Sfx("mannequin_grab", Position + Vector3.up); State = MannequinState.Returned; return; }
            var p = G.Player; if (p == null || p.Dead) return; if (p.HidingIn != null || G.Coop is { } two && !two.MayGrabMe(0f) && two.PartnerConnected && !two.PairRule) { brain.Rest(2f); return; } svc.Killer = this; Env.Sfx("mannequin_grab", Position + Vector3.up * 1.3f); p.Die("mannequin"); if (!p.Dead) State = MannequinState.Returned;
        }
        /// <summary>Kill cam: put in front of the camera in a pose, like one more step.</summary>
        public void Pounce(Vector3 at, Vector3 eye, string name) { Put(Env.GroundAt(at), Qx.YawOf(eye - at)); Strike(name); rig.TurnHead(eye); }
        public Vector3 Face => rig.Map.Has(Bone.Head) ? rig.Map[Bone.Head].position + root.transform.up * .12f + root.transform.forward * .08f : Position + Vector3.up * 1.7f;
        /// <summary>Whoever TurnHeadTo or LookAt pointed at keeps being looked at, but the head only moves unseen.</summary>
        public void LateTick()
        {
            if (!turnTo || !visible || brain.Moves) return; if (State == MannequinState.Seated ? !svc.DarkFrame : brain.Seen || brain.UnseenFor <= .3f) return; turnIn -= Time.deltaTime; var at = turnTo.position; if (turnIn > 0 || (at - turnedTo).sqrMagnitude < .01f) return; turnIn = .1f; turnedTo = at; rig.TurnHead(at);
        }
    }
}
