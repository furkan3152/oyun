using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;
namespace OneWatching.Chars
{
    /// <summary>
    /// Peeky in the world: feeds the brain, carries out its orders, and makes every order visible in the body. He speaks with three things
    /// only: distance, the lens, and his hands.
    /// </summary>
    sealed class PeekyActor : IPeeky
    {
        readonly EnemyService svc; readonly PeekyBrain brain = new(); readonly Walker walk = new(); readonly List<Vector3> gapPath = new(32);
        GameObject root, model; PeekyRig rig; FurShells fur; Material rec, lens, panel; Light glow; CapsuleCollider body; Renderer[] renderers = Array.Empty<Renderer>(); bool oldSuit, sculpted, visible, scripted, tame, holder, everTame;
        Transform lookAt; string pose; float poseTime, poseHold; float? smile; Vector3 scriptTo, velocity, lastPos, playerVel; bool scriptWalk; float scriptSpeed = 1.15f;
        float gapIn, gap, zoneIn, breathIn = 3f, distractIn, actTime, recNow, windClock, jawLate, arms; PerformAct act; Vector3 distract, actPoint, actNormal; bool actGlass, mimicking; int actBeat; Transform mimicMouth;
        string touch = "none"; float touchLeft, touchTime; bool touched; IReadOnlyList<SearchSpot> spots; PeekyState announced = PeekyState.Dormant; int tells; bool inspecting, hugging; float jingleGap; Vector3 leadHand;

        public PeekyActor(EnemyService s) { svc = s; walk.AtDoor = AtDoor; }

        // ------------------------------------------------------------------ contract
        public string Id => "peeky"; public Transform Transform => root ? root.transform : null; public string PoseName => pose; public PeekyRig Rig => rig; public bool Hugging => hugging; public Vector3 Eye => rig != null ? rig.EyePoint : Transform ? Transform.position + Vector3.up * 2.3f : Vector3.zero;
        public bool Present => visible && root && !holder && brain.State != PeekyState.Dormant; public float LookedSeconds => brain.Attention.LookedSeconds; public int Tells => inspecting ? tells : 0;
        public PeekyState State { get => brain.State; set { if (brain.State == value) return; Enter(value); } }
        public float Attention { get => brain.Attention.Value; set => brain.Attention.Set(value); }
        public bool PermanentChase { get => brain.Permanent; set => brain.Permanent = value; } public bool Lethal { get => brain.Lethal; set => brain.Lethal = value; } public float SpeedScale { get => brain.SpeedScale; set => brain.SpeedScale = Mathf.Max(0, value); }
        public float Smile { get => smile ?? .35f; set => smile = Mathf.Clamp01(value); } public bool EyesOn { get; set; } = true; public float InspectSeconds { get => brain.Inspect.Duration; set => inspectSeconds = Mathf.Max(3f, value); } float inspectSeconds = 20f;
        public bool Tame { get => tame; set { if (tame == value) return; tame = value; if (value) { scripted = true; EyesOn = false; brain.Attention.Reset(); } else if (brain.State != PeekyState.Perform) scripted = false; Dressed(); } }
        public bool AsCameraHolder { get => holder; set { if (holder == value) return; if (value) { Body(); Show(true); } holder = value; Layers(); if (value) { scripted = false; pose = null; HoldCamera(true); } else if (brain.State == PeekyState.Dormant) Show(false); } }
        public bool Visible { get => visible; set { if (value) Body(); if (visible != value) Show(value); } }

        public void Appear(Vector3 pos, float yaw, PeekyState state = PeekyState.Display)
        {
            Tame = svc.TameTime; Body(); holder = false; Layers(); hugging = false; pose = null; lookAt = null; smile = null; EyesOn = !tame; scripted = tame; scriptWalk = false; brain.Lethal = true; brain.SpeedScale = 1f; brain.Permanent = false; touchLeft = 0; act = PerformAct.None; mimicking = false; inspectSeconds = 20f;
            brain.Reset(PeekyState.Dormant); Enter(state); Place(pos, yaw); Show(true);
        }
        public void Vanish() { StopInspect(); if (brain.State != PeekyState.Dormant) { brain.Reset(PeekyState.Dormant); Announce(); } scripted = false; scriptWalk = false; pose = null; touchLeft = 0; hugging = false; if (!holder) Show(false); }
        public void LeadTo(Vector3 p) { brain.LeadTarget = p; if (brain.State == PeekyState.Led) return; scripted = true; scriptWalk = true; scriptTo = p; scriptSpeed = (tame ? 1.05f : 1.35f) * Mathf.Max(.2f, brain.SpeedScale); }
        public void LookAt(Transform t) => lookAt = t;
        public void SetPose(string name, float blend = 0f)
        {
            Body(); pose = string.IsNullOrEmpty(name) || name is "idle" or "stand" or "idle_sway" ? null : name; poseTime = 0; poseHold = 0; if (pose != null && !Known(pose)) Env.Warn($"Peeky has no pose '{pose}'; he stands"); if (blend <= 0 && rig != null) { Posture(); Hands(0); rig.Cut(); }
        }
        public void Teleport(Vector3 pos, float yaw) { Body(); Place(pos, yaw); scriptWalk = false; }
        public void Touch(string kind, float seconds = 2f) { touch = kind ?? "none"; touchLeft = touch == "none" ? 0 : Mathf.Max(.6f, seconds); touchTime = 0; touched = false; if (touchLeft > 0) { Env.Sfx("peeky_fur", Eye, .5f); Did("touch"); } }

        void Enter(PeekyState s)
        {
            if (s != PeekyState.Dormant) Body(); StopInspect(); act = PerformAct.None; mimicking = false; if (s != PeekyState.Perform && !tame) { scripted = false; scriptWalk = false; } if (tame) scripted = true; pose = null; brain.Difficulty = Env.Difficulty; brain.Spots = spots ??= Spots(); brain.Set(s);
            if (s == PeekyState.Inspect) { brain.Inspect.Duration = inspectSeconds; tells = 0; inspecting = true; jingleGap = 0; } if (s == PeekyState.Chase && G.Player != null) brain.Know(Target(out _), playerVel); if (s == PeekyState.Sleep) EyesOn = false; walk.Halt(); Announce();
        }
        void Announce() { if (announced == brain.State) return; announced = brain.State; Ev.PeekyChanged?.Invoke(announced); }
        void Did(string what) => Ev.PeekyDid?.Invoke(what);
        void StopInspect() { if (!inspecting) return; inspecting = false; if (rig != null) { rig.LeanTo = Vector3.zero; rig.Tilt = 0; } if (G.Player != null) G.Player.BreathCovered = false; }
        /// <summary>The player module noticed a slip while posing.</summary>
        public void Slip() { if (brain.State == PeekyState.Inspect) brain.Inspect.Tell(); }
        public void Calm() { brain.Permanent = false; brain.Attention.Reset(); if (brain.State is PeekyState.Chase or PeekyState.Search or PeekyState.Approach or PeekyState.Inspect) Enter(PeekyState.Lurk); }
        public void Forget() { spots = null; brain.Doors.Reset(); }

        static List<SearchSpot> Spots()
        {
            var l = new List<SearchSpot>(); if (G.Layout == null) return l; foreach (var h in G.Layout.Hide.Values) l.Add(new SearchSpot { Id = h.Id, Pos = h.Pos, IsHide = true }); foreach (var a in G.Layout.Anchors.Values) if (a.Id.StartsWith("corridor") || a.Id.StartsWith("bench") || a.Id.StartsWith("gallery") || a.Id.EndsWith("_door")) l.Add(new SearchSpot { Id = a.Id, Pos = a.Pos }); return l;
        }

        // ------------------------------------------------------------------ body
        void Body()
        {
            if (root) return; root = new GameObject("Peeky"); root.transform.SetParent(svc.Root, false); body = root.AddComponent<CapsuleCollider>(); body.radius = .36f; body.height = 2.2f; body.center = new Vector3(0, 1.1f, 0); root.layer = Env.LEnemy; Build(); lastPos = root.transform.position; Show(false);
        }
        void Build()
        {
            if (model) { fur?.Destroy(); Kill(rec); Kill(lens); Kill(panel); Object.Destroy(model); } oldSuit = tame; model = Bodies.Peeky(root.transform, oldSuit, out sculpted); foreach (var a in model.GetComponentsInChildren<Animator>(true)) a.enabled = false;
            rig = new PeekyRig(model, Env.Ground); fur = FurShells.Make(model); renderers = model.GetComponentsInChildren<Renderer>(true); rec = lens = panel = null;
            foreach (var r in renderers)
            {
                var ms = r.sharedMaterials; bool change = false; for (int i = 0; i < ms.Length; i++) { if (!ms[i]) continue; if (ms[i].name.StartsWith("emi_rec")) { rec = rec ? rec : new Material(ms[i]); ms[i] = rec; change = true; } else if (ms[i].shader.name == "OneWatching/Lens") { lens = lens ? lens : new Material(ms[i]); ms[i] = lens; change = true; } } if (change) r.sharedMaterials = ms;
                if (r.name.Contains("SmilePanel")) r.gameObject.SetActive(tame); else if (tame && sculpted && r.name.Contains("Mouth")) r.gameObject.SetActive(false);      // the friendly face is a printed smile over the real one
                if (r is SkinnedMeshRenderer s && sculpted) { var b = s.localBounds; b.Expand(1.6f); s.localBounds = b; }
            }
            var g = new GameObject("Rec"); var head = rig.Map.Has(Bone.Head) ? rig.Map[Bone.Head] : model.transform; g.transform.SetParent(head, true); g.transform.SetPositionAndRotation(rig.EyePoint + model.transform.forward * .16f, model.transform.rotation); glow = g.AddComponent<Light>(); glow.type = LightType.Point; glow.color = new Color(1, .05f, .02f); glow.range = 1.7f; glow.intensity = 0; glow.shadows = LightShadows.None; glow.enabled = false; Layers();
        }
        static void Kill(Object o) { if (o) Object.Destroy(o); }
        void Dressed() { if (root && oldSuit != tame) { bool was = visible; Build(); rig.Cut(); Show(was); } }
        void Layers() { if (!root) return; int l = holder ? Env.LHolder : Env.LEnemy; root.layer = l; foreach (var r in renderers) if (r) r.gameObject.layer = l; }
        void Show(bool on) { visible = on; if (model) model.SetActive(on); if (body) body.enabled = on && !holder; if (on && rig != null) rig.Cut(); zoneIn = 0; }
        void Place(Vector3 p, float yaw) { p = Env.GroundAt(p); root.transform.SetPositionAndRotation(p, Quaternion.Euler(0, yaw, 0)); walk.Place(p, yaw); lastPos = p; velocity = Vector3.zero; if (rig != null) { rig.HasLook = false; rig.Cut(); } }
        public void Destroy() { StopInspect(); fur?.Destroy(); Kill(rec); Kill(lens); if (root) Object.Destroy(root); root = model = null; rig = null; fur = null; visible = false; }

        // ------------------------------------------------------------------ what he knows
        bool partner; Vector3 Target(out Vector3 eye)
        {
            var c = G.Coop; partner = c != null && c.PartnerConnected && !c.Solo && c.PeekyWantsPartner; if (partner) { var i = c.PartnerInfo; eye = i.Eye; return i.Position; }
            var p = G.Player; if (p == null || !p.Transform) { eye = root.transform.position + root.transform.forward * 6 + Vector3.up * 1.6f; return eye - Vector3.up * 1.6f; } eye = p.EyePos; return p.Transform.position;
        }
        /// <summary>The player looks straight at him: head or chest, the flashlight beam from chapter 3, his picture on a screen from chapter 4.</summary>
        bool Centred(int chapter)
        {
            var p = G.Player; if (p == null) return false; float a = Gaze.PeekyHalfAngle; var head = Eye; var chest = root.transform.position + Vector3.up * 1.5f; if (p.InGaze(head, a) || p.InGaze(chest, a)) return true; if (chapter >= 3 && p.Flashlight && p.BeamOn(head, a)) return true;
            if (chapter >= 4 && svc.ScreenCentred()) return true; var c = G.Coop; return c != null && c.PartnerConnected && (c.PartnerInGaze(head, a) || c.PartnerInGaze(chest, a));
        }
        PeekySenses Sense(float dt)
        {
            var at = Target(out var eye); var p = G.Player; var c = partner ? G.Coop.PartnerInfo : default; string hide = partner ? string.IsNullOrEmpty(c.HidingIn) ? null : c.HidingIn : p?.HidingIn; var self = root.transform.position;
            var s = new PeekySenses { Self = self, Player = at, PlayerVel = partner ? Vector3.zero : svc.PlayerVelocity, PlayerHidden = hide != null, HideId = hide, HidePos = at, HoldingBreath = partner ? c.HoldingBreath : p != null && p.HoldingBreath, Posing = partner ? c.Posing : p != null && p.IsPosing, PlayerDead = partner ? c.Dead || c.Caught : p == null || p.Dead, Grace = svc.Grace && !brain.Permanent, Recentred = p != null && !partner ? p.NudgeRecentred : 0, Noise = svc.PlayerNoise };
            if (partner) { partnerVel = Vector3.Lerp(partnerVel, (at - partnerLast) / Mathf.Max(dt, .001f), Qx.K(8f, dt)); partnerLast = at; s.PlayerVel = partnerVel; } playerVel = s.PlayerVel;
            if (hide != null && G.Layout != null && G.Layout.Hide.TryGetValue(hide, out var h)) s.HidePos = h.Pos; s.Centred = Centred(Env.Chapter);
            var to = eye - Eye; float d = to.magnitude; if (!s.PlayerHidden && d < 40f && (d < 3f || Vector3.Angle(Qx.Flat(rig.HeadForward), Qx.Flat(to)) < 75f)) s.CanSee = Env.Sight(Eye, eye) || Env.Sight(Eye, at + Vector3.up * .9f);
            gapIn -= dt; if (gapIn <= 0) { gapIn = .2f; gap = Env.Path(self, at, gapPath) ? Env.Length(self, gapPath) : 0; } s.Gap = gap; return s;
        }
        Vector3 partnerVel, partnerLast;

        /// <summary>Something made a sound. He knows where, not who.</summary>
        public void Hear(Vector3 at, float loud, string who)
        {
            if (!Present || scripted || loud < .3f) return; float d = Vector3.Distance(root.transform.position, at); if (d > 6f + 18f * loud) return; bool player = who is "player" or "partner"; if (player) return;       // the player's own noise reaches the brain as a sense
            if (brain.State == PeekyState.Search) brain.Search.Heard(at); else if (brain.State == PeekyState.Chase && brain.LostFor > .3f && !brain.Permanent) brain.Know(at, Vector3.zero); else if (brain.State is PeekyState.Lurk or PeekyState.Approach or PeekyState.Display) { distract = at + Vector3.up; distractIn = 2.4f; }
        }

        // ------------------------------------------------------------------ tick
        public void Tick(float dt)
        {
            if (!root || !visible) return; if (svc.TameTime && !tame && brain.State != PeekyState.Dormant) Tame = true; poseTime += dt; actTime += dt;
            if (hugging) { velocity = Vector3.zero; return; } if (holder) { HoldCamera(false); return; }
            if (!G.Authority) { Follow(dt); return; } if (brain.State == PeekyState.Dormant) return;
            brain.Difficulty = Env.Difficulty; brain.Ease = G.Game?.EnemyEase ?? 1f; if (scripted) Script(dt); else Think(dt); Move(dt); Announce();
        }
        PeekyOrder order; bool runs;
        void Think(float dt)
        {
            var s = Sense(dt); var was = brain.State; order = brain.Tick(dt, s); var cue = order.Cue; float d = Qx.FlatDist(s.Self, s.Player);
            if ((cue & PeekyCue.Focus) != 0) { rig.FocusPulse(); Env.Sfx("lens_focus", Eye, .9f); G.Game?.AddPanic(5); Did("focus"); } if ((cue & PeekyCue.LoseFocus) != 0) Did("lose_focus");
            if ((cue & PeekyCue.CloserBand) != 0 && brain.State != PeekyState.Chase) { if (brain.Band <= 1) { Env.Sfx("peeky_breath", Eye, .5f); breathIn = 3.6f; } else Env.Sfx("peeky_fur", s.Self + Vector3.up, Mathf.Lerp(.55f, .2f, brain.Band / 6f)); }
            if ((cue & PeekyCue.StepBack) != 0) { if (CanBack(order)) { Env.Sfx("peeky_step_back", s.Self, .9f); Did("step_back"); } }
            if ((cue & PeekyCue.ArmsLength) != 0) Did("arms_length"); if ((cue & PeekyCue.ChaseStart) != 0) { if (d > 2f) Env.Sfx("peeky_giggle", Eye, .8f); G.Game?.AddPanic(18); Did("chase"); } if ((cue & PeekyCue.SearchStart) != 0) Did("search"); if ((cue & PeekyCue.GaveUp) != 0) Did("gave_up"); if ((cue & PeekyCue.LetGo) != 0) { Env.Sfx("peeky_fur", s.Self + Vector3.up, .5f); Did("let_go"); } if ((cue & PeekyCue.LedArrived) != 0) Did("led_arrived");
            if ((cue & PeekyCue.Tell) != 0) { tells = brain.Inspect.Tells; Env.Sfx(tells == 1 ? "peeky_stitch" : "lens_focus", Eye, .8f); if (tells > 1) rig.FocusPulse(); G.Game?.AddPanic(12); Did("tell"); }
            if ((cue & PeekyCue.InspectDone) != 0) { StopInspect(); Did("inspect_done"); } if ((cue & PeekyCue.Jingle) != 0) G.Audio?.Jingle("box", root.transform);
            if (inspecting && brain.State != PeekyState.Inspect) StopInspect(); if (inspecting && G.Player != null) G.Player.BreathCovered = G.Audio != null && G.Audio.JingleCovers;
            if (order.Act != PerformAct.None) Perform(order.Act, s); if (was == PeekyState.Perform && brain.State != PeekyState.Perform) { act = PerformAct.None; }
            if ((cue & PeekyCue.Catch) != 0) Catch(s);
        }
        void Catch(in PeekySenses s)
        {
            if (hugging) return; if (partner) { if (!G.Coop.MayGrabPartner(Id) || !G.Coop.CatchPartner(Id, "peeky")) return; Did("catch"); Env.Sfx("peeky_hug", Eye); Enter(PeekyState.Lurk); return; }
            var p = G.Player; if (p == null || p.Dead) return; Did("catch"); Env.Sfx("peeky_catch", Eye); p.Die("peeky");
            if (!p.Dead) Enter(PeekyState.Lurk);          // co-op took over: the partner has thirty seconds
        }
        bool CanBack(in PeekyOrder o) { var dir = Qx.Flat(o.Target - root.transform.position); if (dir.sqrMagnitude < .001f) return false; dir.Normalize(); var at = root.transform.position; return Env.Clear(at, at + dir * .95f, .3f) && Env.HasFloor(at + dir * .8f); }

        void Move(float dt)
        {
            var p = walk.Run; velocity = Vector3.zero; runs = false; if (scripted) return; var o = order; var self = root.transform.position; float inFace = Qx.FlatDist(self, o.Look);
            switch (o.Move)
            {
                case PeekyMove.Walk: case PeekyMove.Run: case PeekyMove.Follow:
                    bool chase = o.Move == PeekyMove.Run; p.TurnRate = chase ? 420f : 170f; p.Accel = chase ? 5.5f : 1.8f; walk.Tick(dt, o.Target, o.Speed, o.StopAt, svc.Doors); if (walk.Unreachable) { if (brain.State == PeekyState.Search) brain.Unreachable(); } runs = chase && p.Speed > 3f;
                    if (p.Speed < .1f && inFace > .4f) Face(o.Look, dt, 90f); break;
                case PeekyMove.StepBack: if (CanBack(o)) { var dir = Qx.Flat(o.Target - self).normalized; float k = Mathf.Sin(Mathf.Clamp01(Qx.FlatDist(o.Target, self) / PeekyBrain.BackStep) * Mathf.PI); p.Pos = Env.GroundAt(p.Pos + dir * (o.Speed * (.35f + k) * dt)); } walk.Halt(); Face(o.Look, dt, 60f); break;
                default: if (p.HasPath || p.Speed > .01f) { p.Stop(); p.Speed = 0; } walk.Halt(); if (act == PerformAct.None && brain.State is not (PeekyState.Sleep or PeekyState.Display) && inFace > .4f) Face(o.Look, dt, 55f); break;
            }
            Apply(dt);
        }
        void Face(Vector3 at, float dt, float rate) { float y = Qx.YawOf(at - walk.Run.Pos), d = Mathf.Abs(Qx.Delta(walk.Run.Yaw, y)); if (d > 32f || turning) { turning = d > 4f; walk.Run.Yaw = Qx.Turn(walk.Run.Yaw, y, rate * dt); } } bool turning;
        void Apply(float dt)
        {
            var p = walk.Run; var at = p.Pos; var g = Env.GroundAt(at); if (Mathf.Abs(g.y - at.y) < .5f) at.y = Mathf.Lerp(root.transform.position.y, g.y, Qx.K(18f, dt)); if (Mathf.Abs(at.y - root.transform.position.y) > .6f) at.y = p.Pos.y; velocity = (at - root.transform.position) / Mathf.Max(dt, 1e-4f); velocity = Vector3.ClampMagnitude(velocity, 9f); root.transform.SetPositionAndRotation(at, Quaternion.Euler(0, p.Yaw, 0)); lastPos = at;
        }
        (float, float) AtDoor(IDoor d)
        {
            if (brain.State != PeekyState.Chase) { Env.Sfx("peeky_fur", d.Position + Vector3.up, .4f); return (.8f, 1.7f); }       // otherwise he opens doors like a guest
            var plan = brain.Doors.Hit(); if (plan.Knock) Env.Sfx("knock", d.Position + Vector3.up * 1.7f); return (plan.Wait, plan.OpenSeconds);
        }

        // story walks: no decisions, only a body
        void Script(float dt)
        {
            var p = walk.Run; p.TurnRate = 140f; p.Accel = 1.6f; if (scriptWalk) { walk.Tick(dt, scriptTo, scriptSpeed, .05f, svc.Doors); if (Qx.FlatDist(p.Pos, scriptTo) < .12f || walk.Unreachable) { if (walk.Unreachable) Env.Warn($"Peeky cannot reach {scriptTo}"); scriptWalk = false; walk.Halt(); } }
            else { walk.Run.Speed = 0; if (lookAt && brain.State != PeekyState.Sleep) Face(lookAt.position, dt, 60f); if (Env.Chapter >= 1 && !tame) brain.Attention.Tick(dt, Centred(Env.Chapter), Gaze.PeekyDwell(Env.Difficulty)); } Apply(dt);
        }
        // co-op guest: the host moves him, this side only gives him a body
        void Follow(float dt) { var at = root.transform.position; var v = (at - lastPos) / Mathf.Max(dt, 1e-4f); if ((at - lastPos).sqrMagnitude > 4f) { v = Vector3.zero; rig.Cut(); } lastPos = at; velocity = Vector3.Lerp(velocity, v, Qx.K(10f, dt)); runs = velocity.magnitude > 3f; walk.Run.Place(at, root.transform.eulerAngles.y); }

        /// <summary>The man behind the camera: he stands where the picture is taken from, both hands on the phone. Only reflections see him.</summary>
        void HoldCamera(bool cut)
        {
            var c = G.Player?.Cam; if (!c) return; var f = Qx.Flat(c.transform.forward); f = f.sqrMagnitude < .001f ? Vector3.forward : f.normalized; var at = Env.GroundAt(c.transform.position - f * .82f - Vector3.up * .6f); if (c.transform.position.y - at.y > 2.6f) at.y = c.transform.position.y - 2.1f; root.transform.SetPositionAndRotation(at, Quaternion.LookRotation(f)); velocity = Vector3.zero; if (cut) rig.Cut();
        }

        // ------------------------------------------------------------------ the things he does when nobody looks
        void Perform(PerformAct a, in PeekySenses s)
        {
            act = a; actTime = 0; actBeat = 0; switch (a)
            {
                case PerformAct.Tap: actGlass = Pane(root.transform.position + Vector3.up * 1.7f, 1.7f, out actPoint, out actNormal); Did("perform_tap"); break;
                case PerformAct.Buzz: Env.Sfx("phone_buzz", s.Player + Vector3.up, .8f); Did("perform_buzz"); break; case PerformAct.Clap: Did("perform_clap"); break;
                case PerformAct.Mimic: if (G.Audio != null && !G.Audio.Speaking) { mimicking = true; jawLate = 0; G.Audio.Say("bark_perform_01", Mouth()); } Did("perform_mimic"); break;
            }
        }
        Transform Mouth() { if (!mimicMouth) { mimicMouth = new GameObject("Mouth").transform; mimicMouth.SetParent(rig.Map.Has(Bone.Head) ? rig.Map[Bone.Head] : model.transform, true); mimicMouth.position = Eye - Vector3.up * .3f + root.transform.forward * .3f; } return mimicMouth; }
        static bool Pane(Vector3 from, float reach, out Vector3 point, out Vector3 normal)
        {
            point = normal = default; float best = reach * reach; bool hit = false; if (G.Layout == null) return false; foreach (var g in G.Layout.Glass) { var b = new Bounds(g.Center, g.Size); var q = b.ClosestPoint(from); float d = (q - from).sqrMagnitude; if (d < best) { best = d; point = q; normal = g.Size.x < g.Size.z ? new Vector3(Mathf.Sign(from.x - q.x), 0, 0) : new Vector3(0, 0, Mathf.Sign(from.z - q.z)); hit = true; } } return hit;
        }

        // ------------------------------------------------------------------ show it
        static bool Known(string n) => PeekyPosture.TryNamed(n, out _) || n is "hug" or "wave" or "hand_out" or "offer_hand" or "cover_eyes" or "cover_eyes_peekaboo" or "selfie" or "draw_smile" or "tap" or "knock_glass" or "clap" or "clap_once" or "stand_statue" or "statue" or "dance" or "dance_1996" or "sleep" or "collapse_sleep" or "sit_down" or "press_glass" or "idle_peek" or "inspect_face" or "hold_hand_walk" or "walk_heavy" or "stoop_door";
        void Posture()
        {
            var st = brain.State; float speed = Qx.Flat(velocity).magnitude; PeekyPosture p = PeekyPosture.Stand; if (pose != null) { if (pose is "sleep" or "collapse_sleep" or "sit_down") p = PeekyPosture.Sit; else if (pose == "idle_peek") p = PeekyPosture.Peek; else if (pose == "inspect_face") p = PeekyPosture.Lean; else PeekyPosture.TryNamed(pose, out p); if (pose is "dance" or "dance_1996") { p.Roll = Mathf.Sin(poseTime * 3.6f) * 9f; p.HipY = -.05f - Mathf.Abs(Mathf.Cos(poseTime * 3.6f)) * .06f; } }
            else if (holder) { p = PeekyPosture.Lean; } else if (st == PeekyState.Sleep) p = PeekyPosture.Sit; else if (runs) p = PeekyPosture.Gallop; else if (speed > .15f) p = st == PeekyState.Led || tame ? PeekyPosture.Stand : PeekyPosture.Walk; else if (st == PeekyState.Inspect) p = PeekyPosture.Lean; else if (st == PeekyState.Search && brain.Search.Phase == SearchPhase.Peek) p = PeekyPosture.Peek; else if (st == PeekyState.Chase) p = PeekyPosture.Walk;
            rig.Posture = p; float low = Mathf.Min(svc.Doors.Lintel(root.transform.position, 1.7f), Env.HeightAt(root.transform.position)); rig.Stoop = Mathf.Clamp01((2.95f - low) / .75f);
        }

        public void Animate(float dt)
        {
            if (!root || !visible || rig == null || dt <= 0) return; var t = root.transform; float dist = G.Player != null ? Vector3.Distance(G.Player.EyePos, Eye) : 10f; windClock += dt; if (distractIn > 0) distractIn -= dt; if (!hugging) Posture();
            Target(out var eye); var st = brain.State; bool asleep = st == PeekyState.Sleep || pose is "sleep" or "collapse_sleep";
            if (!hugging)
            {
                rig.HasLook = !asleep; rig.LookPoint = holder && G.Player?.Cam ? G.Player.Cam.transform.position + G.Player.Cam.transform.forward * 6f : distractIn > 0 ? distract : lookAt ? lookAt.position : st == PeekyState.Search && !scripted ? order.Look + Vector3.up * 1.2f : st == PeekyState.Led ? Vector3.Lerp(brain.LeadTarget + Vector3.up * 1.4f, eye, brain.Attention.Feeding ? 1 : .15f) : eye; if (st == PeekyState.Display && !lookAt && dist > 22f) rig.HasLook = false;
                rig.HeadSpeed = runs ? 260f : st == PeekyState.Search ? 150f : tame ? 160f : 95f; rig.Tilt = inspecting ? tells * 11f + Mathf.Sin(poseTime * .5f) * 2f : tame ? Mathf.Sin(windClock * 1.1f) * 5f : 0;
                if (inspecting) { var to = eye - Eye; float near = tells >= 2 ? .34f : tells == 1 ? .62f : .85f; rig.LeanTo = Qx.Flat(to).normalized * Mathf.Clamp(to.magnitude - near, 0, .7f) + Vector3.up * Mathf.Clamp(to.y, -.5f, .1f); } else rig.LeanTo = Vector3.zero;
            }
            rig.EyesOn = EyesOn; rig.Attention = brain.Attention.Value; rig.Lit = G.Player != null && G.Player.Flashlight && !tame && dist < 14f && G.Player.FlashlightAt(Eye) > .25f;
            rig.SmileTarget = hugging ? 1f : asleep ? 0 : smile ?? Mathf.Lerp(.30f, 1f, brain.Attention.Value) - (brain.Attention.IgnoredFor > 6f ? .18f : 0); rig.SadTarget = asleep ? 1 : 0; rig.JawTarget = hugging ? .35f : runs ? .3f : 0;
            // His mouth is late. The voice is not his.
            if (mimicking) { float v = G.Audio?.VoiceLevel ?? 0; jawLate = Mathf.Lerp(jawLate, v, Qx.K(3.2f, dt)); rig.JawTarget = Mathf.Clamp01(jawLate * 1.6f); if (actTime > 1f && (G.Audio == null || !G.Audio.Speaking) && jawLate < .03f) mimicking = false; }
            Hands(dt); rig.Tick(dt, velocity, runs ? GaitStyle.Gallop : GaitStyle.Knuckle); Steps(); Lights(dt); fur?.Tick(dist, -rig.BodyLag * .012f - Vector3.ClampMagnitude(velocity, 6f) * .0045f, tame ? .02f : .035f);
            zoneIn -= dt; if (zoneIn <= 0) { zoneIn = .4f; int z = Env.Zone(t.position); foreach (var r in renderers) if (r) Env.SetZone(r, z); }
            if (!tame && !holder && !hugging && EyesOn && !runs) { breathIn -= dt; if (breathIn <= 0) { breathIn = 4.2f + Mathf.PerlinNoise(windClock, .3f) * 1.6f; if (dist < 3.8f) Env.Sfx("peeky_breath", Eye, Mathf.InverseLerp(4f, 1.2f, dist) * .7f); } }
        }
        void Steps()
        {
            if (holder) return; float sp = Qx.Flat(velocity).magnitude; if (sp < .1f) return; var l = rig.Gait.Limbs; for (int i = 0; i < 4; i++)
            {
                if (!l[i].Landed) continue; if (i < 2) { if (order.Move == PeekyMove.StepBack && !scripted) continue; Env.Sfx(tame ? "toy_squeak" : runs ? "peeky_step_run" : "peeky_step", l[i].Pos, tame ? .32f : runs ? 1f : Mathf.Lerp(.45f, .85f, sp / 2.4f), tame ? .72f : 1f); if (runs && G.Player != null) { float d = Vector3.Distance(l[i].Pos, G.Player.EyePos); if (d < 9f) G.Player.Shake(.05f * (1 - d / 9f), .12f); } }
                else if (runs) Env.Sfx("peeky_step_soft", l[i].Pos, .5f);
            }
        }
        void Lights(float dt)
        {
            float want = !EyesOn || tame ? 0 : Mathf.Lerp(.10f, 1f, brain.Attention.Value); if (hugging) want = 1; if (brain.State == PeekyState.Sleep && !hugging) want = 0; recNow = Mathf.MoveTowards(recNow, want, dt * (want > recNow ? 1.6f : .8f)); float live = recNow > .12f && !Env.NoFlicker ? .86f + .14f * Mathf.Sin(windClock * 5.1f) : 1f, r = recNow * live;
            if (rec) rec.SetColor(Emission, new Color(5.5f, .30f, .16f) * (r * r)); if (lens) lens.SetFloat(Rec, r); if (glow) { glow.enabled = r > .02f && !holder; glow.intensity = r * .55f; }
        }
        static readonly int Emission = Shader.PropertyToID("_EmissionColor"), Rec = Shader.PropertyToID("_Rec");

        // ------------------------------------------------------------------ hands
        Vector3 At(float x, float y, float z) => root.transform.position + root.transform.rotation * new Vector3(x, y, z); Vector3 D(float x, float y, float z) => root.transform.rotation * new Vector3(x, y, z);
        void Hands(float dt)
        {
            if (hugging) return; var t = root.transform; Target(out var eye); bool l = false, r = false;
            if (holder && G.Player?.Cam) { var c = G.Player.Cam.transform; rig.Reach(0, c.position - c.right * .10f - c.forward * .03f, c.up * .6f + c.right * .5f, -c.forward, .45f); rig.Reach(1, c.position + c.right * .10f - c.forward * .03f, c.up * .6f - c.right * .5f, -c.forward, .45f); return; }
            if (touchLeft > 0) { touchLeft -= dt; touchTime += dt; r = Touching(eye); }
            else if (brain.State == PeekyState.Led && !scripted) { var at = Target(out _); var side = (t.position - at); side.y = 0; leadHand = at + side.normalized * .30f + Vector3.up * .92f; rig.Reach(1, leadHand, Qx.Flat(at - t.position).normalized + Vector3.down * .5f, D(0, 1, 0), .5f); r = true; }
            else if (pose != null) PoseHands(pose, eye, ref l, ref r);
            else if (act != PerformAct.None && brain.State == PeekyState.Perform) ActHands(eye, ref l, ref r);
            else if (!scripted && brain.State is PeekyState.Approach or PeekyState.Lurk && brain.Attention.Feeding && Qx.FlatDist(t.position, eye) < 1.75f)
            {
                // Arm's length. Both hands open, palms up, the way one asks for a hug.
                arms = Mathf.Min(1, arms + dt * 1.4f); float o = Mathf.Lerp(.42f, .30f, arms); rig.Reach(0, At(-o, 1.28f, .55f + .18f * arms), D(.25f, .1f, 1), D(-.5f, -.8f, 0), .12f); rig.Reach(1, At(o, 1.30f, .53f + .18f * arms), D(-.25f, .1f, 1), D(.5f, -.8f, 0), .12f); l = r = true;
            }
            else if (brain.State == PeekyState.Search && brain.Search.Phase == SearchPhase.Peek && !scripted) { var q = brain.Search.Current.Pos + Vector3.up * 1.55f; var to = Qx.Flat(q - t.position).normalized; rig.Reach(0, q - to * .42f - Vector3.Cross(Vector3.up, to) * .28f, Vector3.up * .8f + to * .3f, -to, .3f); l = true; }
            if (!(brain.State is PeekyState.Approach or PeekyState.Lurk && brain.Attention.Feeding)) arms = 0; if (!l) rig.Let(0); if (!r) rig.Let(1);
        }
        void PoseHands(string n, Vector3 eye, ref bool l, ref bool r)
        {
            float k = poseTime; switch (n)
            {
                case "hug": case "selfie": { var c = Qx.FlatDist(root.transform.position, eye) < 2.2f ? eye - Vector3.up * .42f : At(0, 1.2f, .6f); var to = Qx.Flat(c - root.transform.position).normalized; var side = Vector3.Cross(Vector3.up, to); rig.Reach(0, c - side * .30f + to * .10f, side * .7f + to * .5f, -side, .35f); l = true; if (n == "hug") { rig.Reach(1, c + side * .30f + to * .10f, -side * .7f + to * .5f, side, .35f); r = true; } break; }
                case "wave": { float w = Mathf.Sin(k * 5.2f) * .13f; rig.Reach(1, At(.62f + w, 2.15f, .22f), D(w * 1.6f, 1, 0), D(0, 0, -1), .06f); r = true; break; }
                case "hand_out": case "offer_hand": case "hold_hand_walk": rig.Reach(1, At(.26f, 1.05f, .78f), D(0, -.15f, 1), D(.1f, -1, 0), .16f); r = true; break;
                case "cover_eyes": case "cover_eyes_peekaboo": { float o = n == "cover_eyes" ? 0 : Mathf.Clamp01((k - 2.4f) * 2.4f) * .24f; var e = Eye; var f = Qx.Flat(rig.HeadForward).normalized; var s = Vector3.Cross(Vector3.up, f); rig.Reach(0, e + f * .19f - s * (.15f + o) - Vector3.up * .13f, Vector3.up, f, .05f); rig.Reach(1, e + f * .19f + s * (.15f + o) - Vector3.up * .13f, Vector3.up, f, .05f); l = r = true; break; }
                case "draw_smile": { float a = Mathf.Lerp(-1f, 1f, Mathf.PingPong(k * .55f, 1f)); rig.Reach(1, At(a * .26f, 1.62f + a * a * .14f, .72f), D(0, .1f, 1), D(0, 1, 0), .72f); r = true; break; }
                case "tap": case "knock_glass": { if (!actGlass && poseTime < .1f) actGlass = Pane(root.transform.position + Vector3.up * 1.7f, 1.9f, out actPoint, out actNormal); if (!actGlass) { actPoint = At(.12f, 1.7f, .8f); actNormal = -D(0, 0, 1); } float b = Mathf.Repeat(k, 1.1f); int n3 = (int)(k / 1.1f); rig.Reach(1, actPoint + actNormal * (b < .25f ? .07f : .16f), -actNormal, Vector3.up, .7f); if (n3 != (int)poseHold && b > .2f) { poseHold = n3; Env.Sfx("glass_tap", actPoint); } r = true; break; }
                case "clap": case "clap_once": { float c = n == "clap" ? Mathf.PingPong(k * 1.9f, 1f) : Mathf.Clamp01(1.2f - Mathf.Abs(k - .75f) * 3f); float o = Mathf.Lerp(.34f, .05f, c); rig.Reach(0, At(-o, 1.42f, .62f), D(.1f, .8f, .6f), D(-1, 0, 0), .1f); rig.Reach(1, At(o, 1.42f, .62f), D(-.1f, .8f, .6f), D(1, 0, 0), .1f); int b = n == "clap" ? (int)(k * 1.9f / 2f + .5f) : k > .72f ? 1 : 0; if (b != (int)poseHold) { poseHold = b; if (b > 0) Env.Sfx("peeky_clap", At(0, 1.4f, .6f)); } l = r = true; break; }
                case "statue": case "stand_statue": case "mannequin": rig.Reach(1, At(.66f, 2.12f, .20f), D(.1f, 1, 0), D(0, 0, -1), .04f); rig.Reach(0, At(-.52f, 1.02f, .22f), D(-.3f, -.6f, .6f), D(-1, .2f, 0), .15f); l = r = true; break;
                case "dance": case "dance_1996": { float a = Mathf.Sin(k * 3.6f), b = Mathf.Cos(k * 3.6f); rig.Reach(0, At(-.55f, 1.55f + a * .45f, .35f), D(-.2f, 1, .1f), D(0, 0, -1), .1f); rig.Reach(1, At(.55f, 1.55f - a * .45f, .35f + b * .05f), D(.2f, 1, .1f), D(0, 0, -1), .1f); l = r = true; break; }
                case "press_glass": rig.Reach(0, At(-.42f, .06f, .75f), D(0, 0, 1), D(0, 1, 0), 0); rig.Reach(1, At(.42f, .06f, .75f), D(0, 0, 1), D(0, 1, 0), 0); l = r = true; break;
            }
        }
        void ActHands(Vector3 eye, ref bool l, ref bool r)
        {
            float k = actTime; if (act == PerformAct.Tap)
            {
                if (k > 2.6f) { act = PerformAct.None; return; } var f = Qx.Flat(rig.HeadForward).normalized; var e = actGlass ? actPoint : rig.EyePoint + f * .10f + Vector3.Cross(Vector3.up, f) * .15f; var n = actGlass ? actNormal : f; float b = k < .8f ? 0 : Mathf.Repeat(k - .8f, .38f) / .38f; int hits = k < .8f ? 0 : Mathf.Min(3, (int)((k - .8f) / .38f) + 1);
                rig.Reach(1, e + n * (k < .8f ? .16f : b < .3f ? .06f : .13f) + (actGlass ? Vector3.zero : Vector3.down * .10f), actGlass ? -n : (-n + Vector3.up).normalized, actGlass ? Vector3.up : n, .72f); r = true; if (hits > actBeat && actBeat < 3) { actBeat = hits; Env.Sfx(actGlass ? "glass_tap" : "peeky_tap", e, .9f); }
            }
            else if (act == PerformAct.Clap)
            {
                if (k > 1.7f) { act = PerformAct.None; return; } float c = Mathf.Clamp01(1.15f - Mathf.Abs(k - .9f) * 3.2f), o = Mathf.Lerp(.36f, .05f, c * c); rig.Reach(0, At(-o, 1.45f, .60f), D(.1f, .8f, .6f), D(-1, 0, 0), .08f); rig.Reach(1, At(o, 1.45f, .60f), D(-.1f, .8f, .6f), D(1, 0, 0), .08f); l = r = true; if (actBeat == 0 && k >= .88f) { actBeat = 1; Env.Sfx("peeky_clap", At(0, 1.45f, .6f)); }
            }
            else if (act == PerformAct.Buzz) { if (k > 2f) { act = PerformAct.None; return; } rig.Reach(1, At(.10f, 1.35f, .52f), D(-.2f, .8f, .5f), D(.2f, -.2f, 1), .5f); r = true; }   // thumb on a phone that is not there
            else if (act == PerformAct.Mimic && !mimicking && k > 1f) act = PerformAct.None;
        }
        bool Touching(Vector3 eye)
        {
            var p = G.Player; if (p == null || !p.Cam) return false; var c = p.Cam.transform; var f = Qx.Flat(c.forward).normalized; var s = Vector3.Cross(Vector3.up, f); Vector3 at, fwd = -f, back = Vector3.up; switch (touch) { case "shoulder": at = eye + s * .20f - Vector3.up * .23f + f * .02f; fwd = -f + Vector3.down * .3f; break; case "chin": at = eye + f * .13f - Vector3.up * .17f; fwd = -f + Vector3.up * .4f; back = -Vector3.up; break; case "hair": at = eye + Vector3.up * .15f + f * .05f; fwd = -f; break; default: at = eye + s * .28f - Vector3.up * .62f + f * .22f; break; }
            rig.Reach(1, at, fwd, back, touch == "chin" ? .35f : .2f); if (!touched && rig.ReachAmount(1) > .95f) { touched = true; Env.Sfx("cloth_move", at, .45f); G.Game?.AddPanic(8); if (touch == "chin") { p.NudgeView(24f, -7f, 1.7f); if (inspecting) brain.Inspect.HoldChin(10f); } } return true;
        }

        // ------------------------------------------------------------------ the hug
        public void BeginHug(Vector3 camera) { Body(); if (!visible) Show(true); StopInspect(); hugging = true; EyesOn = true; pose = null; act = PerformAct.None; walk.Halt(); velocity = Vector3.zero; var to = Qx.Flat(root.transform.position - camera); if (to.sqrMagnitude < .01f) to = Vector3.forward; to.Normalize(); var at = Env.GroundAt(new Vector3(camera.x, root.transform.position.y, camera.z) + to * .92f); root.transform.SetPositionAndRotation(at, Quaternion.LookRotation(-to)); rig.Cut(); body.enabled = false; }
        /// <param name="k">0..1 through the hug</param>
        public void Hug(float k, Vector3 cam)
        {
            if (rig == null) return; var f = root.transform.forward; var s = root.transform.right; rig.HasLook = true; rig.LookPoint = cam; rig.HeadSpeed = 200f; rig.Posture = PeekyPosture.Lean; rig.Stoop = 0; float rise = Qx.Smooth(Mathf.Clamp01(k / .28f)), wrap = Qx.Smooth(Mathf.Clamp01((k - .30f) / .28f)), lean = Qx.Smooth(Mathf.Clamp01((k - .55f) / .33f)); rig.Tilt = lean * 13f;
            float o = Mathf.Lerp(Mathf.Lerp(.50f, .23f, rise), .15f, wrap), z = Mathf.Lerp(-.30f, .20f, wrap), y = Mathf.Lerp(-.30f, -.06f, wrap); rig.Reach(0, cam - s * o + f * z + Vector3.up * y, f + s * wrap * .9f, -s + Vector3.up * .2f, .25f); rig.Reach(1, cam + s * o + f * z + Vector3.up * y, f - s * wrap * .9f, s + Vector3.up * .2f, .25f);
            var d = cam - rig.EyePoint; rig.LeanTo = Vector3.ClampMagnitude(d, 1.1f) * lean + Vector3.up * (Mathf.Min(0, d.y) * .8f * Mathf.Max(rise * .3f, lean)); brain.Attention.Set(1);
        }
        public void EndHug() { if (!hugging) return; hugging = false; if (rig != null) { rig.Let(0); rig.Let(1); rig.LeanTo = Vector3.zero; } }
    }
}
