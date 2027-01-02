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
        GameObject root, model; PeekyRig rig; FurShells fur; Material rec, lens, panel; Light glow; CapsuleCollider body; Renderer[] renderers = Array.Empty<Renderer>(); bool oldSuit, sculpted, visible, scripted, tame, holder;
        Transform lookAt; string pose; float poseTime, poseHold; float? smile; Vector3 scriptTo, velocity, lastPos, playerVel; bool scriptWalk; float scriptSpeed = 1.15f;
        static readonly string[] breaths = { "peeky_breath_1", "peeky_breath_2", "peeky_breath_3", "peeky_breath_4", "peeky_breath_5", "peeky_breath_6" }; int breathAt; /** in, out, in, out: the odd takes draw air, the even ones let it go */ string Breath() => breaths[breathAt++ % breaths.Length];
        float gapIn, gap, zoneIn, breathIn = 3f, distractIn, actTime, recNow, windClock, jawLate, arms; PerformAct act; Vector3 distract, actPoint, actNormal; bool actGlass, mimicking; int actBeat; Transform mimicMouth;
        string touch = "none"; float touchLeft, touchTime; bool touched; IReadOnlyList<SearchSpot> spots; PeekyState announced = PeekyState.Dormant; int tells; bool inspecting, hugging; Vector3 leadHand;
        readonly SeamLogic seam = new(); readonly Attention turned = new(); Transform subject; float muted, stirIn, waitTime; float? scriptYaw; GameObject inner, pin; string occupying; bool away, appearing, sewn;

        public PeekyActor(EnemyService s) { svc = s; walk.AtDoor = AtDoor; walk.Tall = 2.3f; brain.Search.Closed = Closed; }

        // ------------------------------------------------------------------ contract
        public string Id => "peeky"; public Transform Transform => root ? root.transform : null; public string PoseName => pose ?? seam.State switch { Seam.Tears => "torn", Seam.Held => "cover_tear", Seam.Pinned => "pinned", _ => sewn ? "whole" : null }; public PeekyRig Rig => rig; public bool Hugging => hugging; public Vector3 Eye => rig != null ? rig.EyePoint : Transform ? Transform.position + Vector3.up * 2.3f : Vector3.zero;
        /** he stands somewhere */ public bool Here => visible && root && !holder && brain.State != PeekyState.Dormant; /** and he is about */ public bool Present => Here && brain.State is not (PeekyState.HoldsDown or PeekyState.Occupies); public PeekyBrain Brain => brain; public bool Scripted => scripted; public float LookedSeconds => brain.Attention.LookedSeconds; public int Tells => inspecting ? tells : 0;
        public PeekyState State { get => brain.State; set { if (brain.State == value) return; Enter(value); sent.Sent(svc.Director.Relieving); } } SentAnyway sent;
        public float Attention { get => GazeReversed ? turned.Value : brain.Attention.Value; set { if (GazeReversed) turned.Set(value); else brain.Attention.Set(value); } }
        public bool PermanentChase { get => brain.Permanent; set => brain.Permanent = value; } public bool Lethal { get => brain.Lethal; set => brain.Lethal = value; } public float SpeedScale { get => brain.SpeedScale; set => brain.SpeedScale = Mathf.Max(0, value); }
        public float Smile { get => smile ?? .35f; set => smile = Mathf.Clamp01(value); } public bool EyesOn { get; set; } = true; public float InspectSeconds { get => brain.Inspect.Duration; set => inspectSeconds = Mathf.Max(3f, value); } float inspectSeconds = 20f;
        public bool Tame { get => tame; set { if (tame == value) return; tame = value; if (value) { scripted = true; EyesOn = false; brain.Attention.Reset(); } else if (brain.State != PeekyState.Perform) scripted = false; Dressed(); } }
        public bool AsCameraHolder { get => holder; set { if (holder == value) return; if (value) { Body(); Show(true); } holder = value; Layers(); if (value) { scripted = false; pose = null; HoldCamera(true); } else if (brain.State == PeekyState.Dormant) Show(false); } }
        public bool Visible { get => visible; set { if (value) Body(); if (visible != value) Show(value); } }

        public void Appear(Vector3 pos, float yaw, PeekyState state = PeekyState.Display)
        {
            Tame = svc.TameTime; Body(); holder = false; Layers(); hugging = false; pose = null; lookAt = null; smile = null; EyesOn = !tame; scripted = tame; scriptWalk = false; brain.Lethal = true; brain.SpeedScale = 1f; brain.Permanent = false; touchLeft = 0; act = PerformAct.None; mimicking = false; inspectSeconds = 20f; if (seam.State is Seam.Tears or Seam.Held) seam.Set(Seam.Whole);
            brain.Reset(PeekyState.Dormant); appearing = true; Enter(state); appearing = false; sent.Sent(svc.Director.Relieving); Place(pos, yaw); Show(true);
        }
        public void Vanish() { Unpeep(); Leave(); away = false; StopInspect(); if (brain.State != PeekyState.Dormant) { brain.Reset(PeekyState.Dormant); Announce(); } scripted = false; scriptWalk = false; pose = null; touchLeft = 0; hugging = false; if (!holder) Show(false); }
        public void LeadTo(Vector3 p) { if (Peeps(pose)) SetPose(null, .4f); if (brain.State == PeekyState.Led) { brain.Lead(p); return; } brain.LeadTarget = p; scriptYaw = null; if (brain.State == PeekyState.Caring) Enter(brain.BeforeCare); scripted = true; scriptWalk = true; scriptTo = p; scriptSpeed = (tame ? 1.05f : 1.35f) * Mathf.Max(.2f, brain.SpeedScale); }
        public void LookAt(Transform t) => lookAt = t;
        public void SetPose(string name, float blend = 0f)
        {
            if (name is "torn" or "cover_tear" or "pinned" or "whole") { Sew(name); return; }
            Body(); peepFrom = Peeps(pose) && Peeps(name) ? peep : name != null && name.EndsWith("_there", StringComparison.Ordinal) ? PeepShown : PeepHidden; pose = string.IsNullOrEmpty(name) || name is "idle" or "stand" or "idle_sway" ? null : name; poseTime = 0; poseHold = 0; if (pose != null && !Known(pose)) Env.Warn($"Peeky has no pose '{pose}'; he stands"); if (blend <= 0 && rig != null) { Posture(); Hands(0); rig.Cut(); }
        }
        public void Teleport(Vector3 pos, float yaw) { Body(); Place(pos, yaw); scriptWalk = false; }
        public void Touch(string kind, float seconds = 2f) { touch = kind ?? "none"; touchLeft = touch == "none" ? 0 : Mathf.Max(.6f, seconds); touchTime = 0; touched = false; if (touchLeft > 0) { Env.Sfx("peeky_fur", Eye, .5f); Did("touch"); } }

        // ------------------------------------------------------------------ the caretaker
        /// <summary>One small kind thing; further calls queue up. Called while he is nowhere, he stands beside it.</summary>
        public void Care(string deed, Vector3 at, float seconds = 3f)
        {
            if (!Cares.Has(deed)) Env.Warn($"Peeky does not know the deed '{deed}'; he lays a hand on it"); if (brain.State is PeekyState.Dormant || !visible) { var at0 = Beside(at, Cares.Of(deed).Stand + .1f); Appear(at0, Qx.YawOf(at - at0), PeekyState.Display); } if (brain.State != PeekyState.Caring) Enter(PeekyState.Caring); brain.DoCare(deed, at, seconds);
        }
        static Vector3 Beside(Vector3 at, float d) { at = Env.GroundAt(at + Vector3.up * .1f); for (int i = 0; i < 8; i++) { var p = at + Qx.Yaw(i * 45f) * Vector3.forward * d; if (Env.HasFloor(p) && Env.Clear(p, at + (p - at).normalized * .35f, .25f)) return p; } return at + Vector3.back * d; }
        /// <summary>The deed takes hold. Only light is his own business; whatever else changes belongs to the chapter ("care_" and the deed in PeekyDid).</summary>
        void Holds(CareDeed d, Vector3 at)
        {
            if (d.Id is "lamp" or "button" && G.World != null && G.Layout != null)
            {
                Layout.SwitchDef near = null; float best = 6.25f; foreach (var w in G.Layout.Switches.Values) foreach (var a in w.At) { float q = (Qx.Flat(a.Pos - at)).sqrMagnitude; if (q < best && Mathf.Abs(a.Pos.y - at.y) < 2f) { best = q; near = w; } } var sw = near != null ? G.World.Switch(near.Id) : null;
                if (d.Id == "button") { Env.Sfx("switch_click", at, .7f); sw?.Press("peeky"); } else if (sw != null && sw.On) sw.Off(); else { var id = G.Layout.AreaAt(at + Vector3.up * .3f)?.Id ?? Env.Room(at); if (id != null) G.World.SetLamps(id, false, "peeky"); }
            }
            Did("care_" + d.Id);
        }
        /// <summary>He sits in that hiding place, or on that chair. Unseen he is simply there; seen he walks.</summary>
        public void Occupy(string placeId)
        {
            if (G.Layout == null || placeId == null || !G.Layout.TryGet(placeId, out var a)) { Env.Warn($"no place '{placeId}' for Peeky"); return; } bool walks = visible && brain.State is not (PeekyState.Dormant or PeekyState.HoldsDown) && G.Player != null && (G.Player.Sees(Eye, .05f) || G.Player.Sees(a.Pos + Vector3.up * 1.2f, .05f));
            Leave(); Enter(PeekyState.Occupies); scripted = true; occupying = placeId; scriptYaw = a.Yaw; if (Env.Family(placeId) != null) HidePlaces.Occupy(placeId, "peeky"); away = false; if (walks) { scriptWalk = true; scriptTo = HidePlaces.At(a); scriptSpeed = 1.35f * Mathf.Max(.2f, brain.SpeedScale); } else { Place(HidePlaces.At(a), a.Yaw); Show(true); }
        }
        void Leave() { if (occupying == null) return; if (HidePlaces.By(occupying) == "peeky") HidePlaces.Free(occupying); occupying = null; scriptYaw = null; }
        static bool Closed(string id) => HidePlaces.Marked(id) || HidePlaces.By(id) is not (null or "danny" or "zoe");

        // ------------------------------------------------------------------ his hand
        public bool HandOut { get => brain.Hand.Out; set { if (value == brain.Hand.Out) return; if (value) { if (brain.State != PeekyState.Led) Enter(PeekyState.Led); brain.Hand.Offer(true); } else { bool held = brain.Hand.Held; Enter(PeekyState.Display); if (held) Did("let_go"); } } }
        public bool HandHeld => brain.State == PeekyState.Led && (brain.Hand.Held || !brain.Hand.Out && !brain.Dropped);
        public void HoldHand(bool on) { if (brain.State != PeekyState.Led) return; if (on) brain.Hand.Take(); else if (brain.Hand.Out) brain.Hand.Let(); else { Enter(PeekyState.Display); Did("let_go"); } }

        // ------------------------------------------------------------------ the rule turned round
        public bool GazeReversed => subject; public void ReverseGaze(Transform t) { if (subject == t) return; subject = t; turned.Reset(); Mute(0); }
        void Mute(float v) { if (Mathf.Abs(v - muted) < (v is 0 or 1 ? .0001f : .03f)) return; muted = v; G.Audio?.Mute("peeky", v, .4f); }
        /// <summary>Every frame, also while he is nowhere: whoever looks at the subject is the lens.</summary>
        public void Reverse(float dt)
        {
            sent.Tick(svc.Director.Relieving); if (!subject) { if (muted > 0) Mute(0); return; } var p = G.Player; bool on = p != null && !p.Dead && p.InGaze(subject.position, Gaze.PeekyHalfAngle); var e = turned.Tick(dt, on, Gaze.PeekyDwell(Env.Difficulty));
            if ((e & AttentionEvent.FocusGained) != 0) { Env.Sfx("lens_focus", subject.position, .7f); Did("focus"); } if ((e & AttentionEvent.FocusLost) != 0) Did("lose_focus"); Mute(turned.Value);
        }

        // ------------------------------------------------------------------ the seam
        void Sew(string name)
        {
            Body(); sewn = true; seam.Set(name switch { "torn" => Seam.Tears, "cover_tear" => Seam.Held, "pinned" => Seam.Pinned, _ => Seam.Whole }); if (name == "torn") { Env.Sfx("peeky_stitch", Eye); Env.Sfx("peeky_lunge", Eye, .35f); Did("torn"); } if (!rig.Tear(seam.Open)) Env.Warn("this Peeky has no shape 'head_tear'; his head stays whole");
            if (seam.State == Seam.Pinned && !pin) pin = SafetyPin.Make(rig, root.layer); if (pin) pin.SetActive(seam.State == Seam.Pinned);
        }
        void Seams(float dt) { if (seam.Tick(dt)) Did("composed"); rig.Tear(seam.Open); if (inner) { bool face = seam.Face && !Env.Calm; if (inner.activeSelf != face) inner.SetActive(face); } }

        // ------------------------------------------------------------------ going
        /// <summary>He has had enough and walks off to where nobody sees him. firm: nothing holds him.</summary>
        public void WalkOff(bool firm)
        {
            if (!Here || scripted || G.Layout == null) return; var me = G.Player != null && G.Player.Transform ? G.Player.Transform.position : root.transform.position; var from = root.transform.position; Vector3? best = null; float b = 1e9f; int tries = 0; spots ??= Spots();
            for (int i = 0; i < spots.Count && tries < 24; i++) { var q = spots[i]; if (q.IsHide || Mathf.Abs(q.Pos.y - from.y) > 2f || Vector3.Distance(q.Pos, me) < 14f) continue; float d = Vector3.Distance(q.Pos, from) + (Vector3.Dot(Qx.Flat(q.Pos - from).normalized, Qx.Flat(me - from).normalized) > .4f ? 12f : 0) + (G.Player != null && G.Player.Sees(q.Pos + Vector3.up * 1.6f, .05f) ? 20f : 0); if (d >= b || d < 4f) continue; tries++; if (!Env.Path(from, q.Pos, gapPath) || Env.Length(from, gapPath) > 60f) continue; b = d; best = q.Pos; }
            if (best is { } to) { if (brain.State != PeekyState.Lurk) Enter(PeekyState.Lurk); brain.Leave(to, firm); } else if (brain.State != PeekyState.Lurk) Enter(PeekyState.Lurk);
        }
        /// <summary>A relief has begun. Told by a chapter to stay on somebody's heels he does not care.</summary>
        public bool Hunts => !sent.On && Present && !scripted && !tame && !brain.Permanent && !hugging && brain.State is PeekyState.Chase or PeekyState.Search or PeekyState.Approach; public bool SeesPlayer { get; private set; }
        public void LetGo() { Did("gave_up"); WalkOff(true); }

        void Enter(PeekyState s)
        {
            sent.Sent(false); if (s != PeekyState.Occupies) Leave(); if (s == PeekyState.HoldsDown && !appearing) { away = true; Body(); Show(false); } else if (away) { away = false; if (s != PeekyState.Dormant) Show(true); }      // with his hand on a button somewhere: he is nowhere else
            if (s != PeekyState.Dormant) Body(); StopInspect(); act = PerformAct.None; mimicking = false; if (s != PeekyState.Perform && !tame) { scripted = false; scriptWalk = false; } if (tame) scripted = true; pose = null; brain.Difficulty = G.Coop is { Solo: true } ? Difficulty.Viewer : Env.Difficulty; /* whoever is alone in a night for two has it a little easier */ brain.Spots = Known(); brain.Set(s);
            if (s == PeekyState.Inspect) { brain.Inspect.Duration = inspectSeconds; tells = 0; inspecting = true; } if (s == PeekyState.Chase && G.Player != null) brain.Know(Target(out _), playerVel); if (s == PeekyState.Sleep) EyesOn = false; walk.Halt(); Announce();
        }
        void Announce() { if (announced == brain.State) return; announced = brain.State; Ev.PeekyChanged?.Invoke(announced); }
        void Did(string what) => Ev.PeekyDid?.Invoke(what);
        void StopInspect() { if (!inspecting) return; inspecting = false; if (rig != null) { rig.LeanTo = Vector3.zero; rig.Tilt = 0; } if (G.Player != null) G.Player.BreathCovered = false; }
        /// <summary>The player module noticed a slip while posing.</summary>
        public void Slip() { if (brain.State == PeekyState.Inspect) brain.Inspect.Tell(); }
        public void Calm() { brain.Permanent = false; brain.Attention.Reset(); if (brain.State is PeekyState.Chase or PeekyState.Search or PeekyState.Approach or PeekyState.Inspect) Enter(PeekyState.Lurk); }
        int spotsOf; /** a carton can have moved since he looked last */ IReadOnlyList<SearchSpot> Known() { if (spotsOf != HidePlaces.Version) { spotsOf = HidePlaces.Version; spots = null; } return spots ??= Spots(); }
        public void Forget() { spots = null; mops = false; if (mop != null) mop.Shown = false; brain.Doors.Reset(); ReverseGaze(null); seam.Set(Seam.Whole); sewn = false; if (rig != null) Sew("whole"); sewn = false; }

        static List<SearchSpot> Spots()
        {
            var l = new List<SearchSpot>(); if (G.Layout == null) return l; foreach (var h in G.Layout.Hide.Values) l.Add(new SearchSpot { Id = h.Id, Pos = HidePlaces.At(h), IsHide = true, Family = h.Family }); foreach (var h in G.Layout.Cover.Values) l.Add(new SearchSpot { Id = h.Id, Pos = h.Pos, IsHide = true, Family = HideKinds.Cover }); foreach (var a in G.Layout.Anchors.Values) if (a.Id.StartsWith("corridor") || a.Id.StartsWith("bench") || a.Id.StartsWith("gallery") || a.Id.EndsWith("_door")) if (!a.Cover) l.Add(new SearchSpot { Id = a.Id, Pos = a.Pos }); return l;
        }

        // ------------------------------------------------------------------ body
        void Body()
        {
            if (root) return; root = new GameObject("Peeky"); root.transform.SetParent(svc.Root, false); body = root.AddComponent<CapsuleCollider>(); body.radius = .36f; body.height = 2.2f; body.center = new Vector3(0, 1.1f, 0); root.layer = Env.LEnemy; Build(); lastPos = root.transform.position; Show(false); Did("dressed");
        }
        void Build()
        {
            if (model) { fur?.Destroy(); Kill(rec); Kill(lens); Kill(panel); Object.Destroy(model); pin = null; } oldSuit = tame; model = Bodies.Peeky(root.transform, oldSuit, out sculpted); foreach (var a in model.GetComponentsInChildren<Animator>(true)) a.enabled = false;
            rig = new PeekyRig(model, Env.Ground); inner = null; foreach (var r in model.GetComponentsInChildren<Renderer>(true)) if (r.name == "Peeky_Inner") { inner = r.gameObject; inner.SetActive(false); } fur = FurShells.Make(model); renderers = model.GetComponentsInChildren<Renderer>(true); rec = lens = panel = null;
            bool print = System.Array.Exists(renderers, x => x.name.Contains("SmilePanel"));
            foreach (var r in renderers)
            {
                var ms = r.sharedMaterials; bool change = false; for (int i = 0; i < ms.Length; i++) { if (!ms[i]) continue; if (ms[i].name.StartsWith("emi_rec")) { rec = rec ? rec : new Material(ms[i]); ms[i] = rec; change = true; } else if (ms[i].shader.name == "OneWatching/Lens") { lens = lens ? lens : new Material(ms[i]); ms[i] = lens; change = true; } } if (change) r.sharedMaterials = ms;
                if (r.name.Contains("SmilePanel")) r.gameObject.SetActive(tame); else if (tame && print && r.name.Contains("Mouth")) r.gameObject.SetActive(false);      // the friendly face is a printed smile over the real one
                if (r is SkinnedMeshRenderer s && sculpted) { var b = s.localBounds; b.Expand(1.6f); s.localBounds = b; }
            }
            var g = new GameObject("Rec"); var head = rig.Map.Has(Bone.Head) ? rig.Map[Bone.Head] : model.transform; g.transform.SetParent(head, true); g.transform.SetPositionAndRotation(rig.EyePoint + model.transform.forward * .16f, model.transform.rotation); glow = g.AddComponent<Light>(); glow.type = LightType.Point; glow.color = new Color(1, .05f, .02f); glow.range = 1.7f; glow.intensity = 0; glow.shadows = LightShadows.None; glow.enabled = false; Layers();
        }
        static void Kill(Object o) { if (o) Object.Destroy(o); }
        void Dressed() { if (root && oldSuit != tame) { bool was = visible; Build(); rig.Cut(); Show(was); Did("dressed"); } }
        void Layers() { if (!root) return; int l = holder ? Env.LHolder : Env.LEnemy; root.layer = l; foreach (var r in renderers) if (r) r.gameObject.layer = l; }
        void Show(bool on) { visible = on; if (!on && mops) { mops = false; mop.Shown = false; } if (model) model.SetActive(on); if (body) body.enabled = on && !holder; if (on && rig != null) rig.Cut(); zoneIn = 0; }
        void Place(Vector3 p, float yaw) { p = Env.GroundAt(p); root.transform.SetPositionAndRotation(p, Quaternion.Euler(0, yaw, 0)); walk.Place(p, yaw); lastPos = p; velocity = Vector3.zero; if (rig != null) { rig.HasLook = false; rig.Cut(); } }
        public void Destroy() { StopInspect(); Leave(); Mute(0); mop?.Destroy(); mop = null; fur?.Destroy(); Kill(rec); Kill(lens); if (root) Object.Destroy(root); root = model = null; rig = null; fur = null; visible = false; }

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
            var at = Target(out var eye); var p = G.Player; var c = partner ? G.Coop.PartnerInfo : default; string hide = partner ? string.IsNullOrEmpty(c.HidingIn) ? null : c.HidingIn : p?.HidingIn; var self = root.transform.position; var w = svc.Watch(partner); bool posing = !partner && brain.State != PeekyState.Inspect && p != null && p.HideFamily == HideKinds.Pose;
            var s = new PeekySenses { Self = self, Player = at, PlayerVel = partner ? Vector3.zero : svc.PlayerVelocity, PlayerHidden = hide != null || posing, HideId = hide ?? (partner ? null : p?.Cover), HidePos = at, Family = w.Family, Habit = w.Counted ? w.Habit : null, Marked = HidePlaces.Marked(hide), HiddenFor = w.Seconds, First = svc.Hides(partner)?.First, Waits = Env.Waits, Pair = G.Coop is { PairRule: true }, Phase = G.Coop?.PeekyPhase ?? PairPhase.Work, Face = PairFace(eye), HoldingBreath = partner ? c.HoldingBreath : p != null && p.HoldingBreath, Posing = partner ? c.Posing : p != null && p.IsPosing, PlayerDead = partner ? c.Dead || c.Caught : p == null || p.Dead, Grace = svc.Grace && !brain.Permanent, Recentred = p != null && !partner ? p.NudgeRecentred : 0, Noise = partner ? c.Noise : svc.PlayerNoise };
            if (partner) { partnerVel = Vector3.Lerp(partnerVel, (at - partnerLast) / Mathf.Max(dt, .001f), Qx.K(8f, dt)); partnerLast = at; s.PlayerVel = partnerVel; } playerVel = s.PlayerVel;
            if (hide != null && G.Layout != null && G.Layout.Hide.TryGetValue(hide, out var h)) s.HidePos = HidePlaces.At(h); s.Centred = !GazeReversed && Centred(Env.Chapter);
            var to = eye - Eye; float d = to.magnitude; if (!s.PlayerHidden && d < 40f && (d < 3f || Vector3.Angle(Qx.Flat(rig.HeadForward), Qx.Flat(to)) < 75f)) s.CanSee = (partner || p == null || p.VisibleFrom(Eye)) && (Env.Sight(Eye, eye) || Env.Sight(Eye, at + Vector3.up * .9f)); SeesPlayer = s.CanSee;
            if (partner && partnerWas != partner) { partnerLast = at; partnerVel = Vector3.zero; } partnerWas = partner; gapIn -= dt; if (gapIn <= 0) { gapIn = .2f; gap = Env.Path(self, at, gapPath) ? Env.Length(self, gapPath) : 0; } s.Gap = gap; return s;
        }
        bool partnerWas; Vector3 partnerVel, partnerLast, closer;
        /// <summary>At whom his face points while two of them play. His hands, when he works.</summary>
        Vector3 PairFace(Vector3 eye) => G.Coop is not { PairRule: true } c ? eye : c.PeekyFaces is not { } who ? At(0f, 1f, 1.2f) : who == c.Role ? G.Player?.EyePos ?? eye : c.PartnerInfo.Eye;

        /// <summary>Something made a sound. He knows where, not who.</summary>
        public void Hear(Vector3 at, float loud, string who)
        {
            if (!Present || scripted || loud < .3f || who == "peeky") return; float d = Vector3.Distance(root.transform.position, at); if (d > 6f + 18f * loud) return; bool player = who is "player" or "partner"; if (player) return;       // the player's own noise reaches the brain as a sense
            if (brain.State == PeekyState.Search) brain.Search.Heard(at); else if (brain.State == PeekyState.Chase && brain.LostFor > .3f && !brain.Permanent) brain.Know(at, Vector3.zero); else if (brain.State is PeekyState.Lurk or PeekyState.Approach or PeekyState.Display) { distract = at + Vector3.up; distractIn = 2.4f; }
        }

        // ------------------------------------------------------------------ tick
        public void Tick(float dt)
        {
            if (!root || !visible) return; if (svc.TameTime && !tame && brain.State != PeekyState.Dormant) Tame = true; poseTime += dt; actTime += dt; waitTime = brain.Waiting ? waitTime + dt : 0; Seams(dt);
            if (hugging) { velocity = Vector3.zero; return; } if (holder) { HoldCamera(false); return; }
            if (!G.Authority) { Follow(dt); return; } if (brain.State == PeekyState.Dormant) return;
            if (Peeps(pose) && brain.State == PeekyState.Display && !scripted) { brain.Attention.Reset(); velocity = Vector3.zero; Announce(); return; } // a glimpse: he only looks. Being looked at feeds nothing, and he never begins to perform
            brain.Difficulty = Env.Difficulty; brain.Learns = svc.Learns; brain.Ease = G.Game?.EnemyEase ?? 1f; if (scripted && brain.State != PeekyState.Caring) Script(dt); else { thinks = Mathf.Min(thinks + dt, .5f); for (; thinks >= EnemyService.Think && !hugging && visible; thinks -= EnemyService.Think) Think(EnemyService.Think); } if (hugging || !visible) return; Move(dt); Announce(); stirIn -= dt; if (stirIn <= 0 && velocity.sqrMagnitude > .04f) { stirIn = .5f; G.World?.Stir(root.transform.position, "peeky"); }       // a catch starts the hug at once, inside Think
        }
        PeekyOrder order; bool runs; float thinks; internal void Reseed(int seed) { brain.Seed(seed); thinks = 0f; }
        void Think(float dt)
        {
            var s = Sense(dt); var was = brain.State; order = brain.Tick(dt, s); var cue = order.Cue; float d = Qx.FlatDist(s.Self, s.Player); if (brain.SawHiding && !partner && G.Player != null) G.Player.SeenHiding = true;
            if ((cue & PeekyCue.Focus) != 0) { rig.FocusPulse(); Env.Sfx("lens_focus", Eye, .9f); if (!brain.Hand.Out) G.Game?.AddPanic(5); Did("focus"); } if ((cue & PeekyCue.LoseFocus) != 0) Did("lose_focus");
            if ((cue & PeekyCue.CloserBand) != 0 && brain.State != PeekyState.Chase) { if (brain.Band <= 1) { Env.Sfx(Breath(), Eye, .5f); breathIn = 3.6f; } else Env.Sfx("peeky_fur", s.Self + Vector3.up, Mathf.Lerp(.55f, .2f, brain.Band / 6f)); }
            if ((cue & PeekyCue.StepBack) != 0) { if (CanBack(order)) { Env.Sfx("peeky_step_back", s.Self, .9f); Did("step_back"); } }
            if ((cue & PeekyCue.ArmsLength) != 0) Did("arms_length"); if ((cue & PeekyCue.ChaseStart) != 0) { if (d > 2f) Env.Sfx("peeky_giggle", Eye, .8f); G.Game?.AddPanic(18); Did("chase"); } if ((cue & PeekyCue.SearchStart) != 0) Did("search"); if ((cue & PeekyCue.GaveUp) != 0) { Did("gave_up"); if (s.Pair) G.Coop.PeekyLost(); else { G.Audio?.Jingle("box", root.transform); WalkOff(false); } } if ((cue & PeekyCue.LetGo) != 0) { Env.Sfx("peeky_fur", s.Self + Vector3.up, .5f); Did("let_go"); } if ((cue & PeekyCue.LedArrived) != 0) Did("led_arrived");
            if ((cue & (PeekyCue.Listens | PeekyCue.Leans | PeekyCue.Opens | PeekyCue.Touches | PeekyCue.Tidies | PeekyCue.Waits | PeekyCue.GetsUp)) != 0) AtPlace(cue, s);
            if ((cue & PeekyCue.HandTaken) != 0) { Env.Sfx("cloth_move", leadHand, .5f); Did("led_taken"); } if ((cue & PeekyCue.Left) != 0) { Env.Sfx("door_far", s.Self + Vector3.up, .7f); Did("left"); }
            if (brain.State == PeekyState.Caring) { while (brain.Care.Sound(out var sound, out float loud)) Env.Sfx(sound, brain.Care.At, loud); if ((cue & PeekyCue.CareTakes) != 0) Holds(brain.Care.Deed, brain.Care.At); if ((cue & PeekyCue.CareDone) != 0) { Did("cared"); if (brain.State == PeekyState.Caring) brain.CareOver(); } }
            if ((cue & PeekyCue.Tell) != 0) { tells = brain.Inspect.Tells; Env.Sfx(tells == 1 ? "peeky_stitch" : "lens_focus", Eye, .8f); if (tells > 1) rig.FocusPulse(); G.Game?.AddPanic(12); Did("tell"); }
            if ((cue & PeekyCue.InspectDone) != 0) { StopInspect(); Did("inspect_done"); } if ((cue & PeekyCue.Jingle) != 0) G.Audio?.Jingle("box", root.transform);
            if (inspecting && brain.State != PeekyState.Inspect) StopInspect(); if (inspecting && G.Player != null) G.Player.BreathCovered = G.Audio != null && G.Audio.JingleCovers;
            if (order.Act != PerformAct.None) Perform(order.Act, s); if (was == PeekyState.Perform && brain.State != PeekyState.Perform) { act = PerformAct.None; }
            if ((cue & PeekyCue.Catch) != 0) Catch(s);
        }
        // Everything he does at a hiding place can be heard inside before it costs anything.
        void AtPlace(PeekyCue cue, in PeekySenses s)
        {
            var c = brain.State == PeekyState.Search ? brain.Search.Current : new SearchSpot { Id = s.HideId, Pos = s.HidePos, Family = s.Family, IsHide = true }; var at = c.Pos + Vector3.up * 1.2f; bool slow = brain.State == PeekyState.Search && brain.Search.Kind == PeekKind.Slow;
            if ((cue & PeekyCue.Listens) != 0) { Env.Sfx("peeky_fur", at, .6f); Ev.HideTouched?.Invoke(c.Id, HideHabit.LooksFirst); } if ((cue & PeekyCue.Leans) != 0) Env.Sfx(slow ? Breath() : "peeky_fur", Eye, slow ? .8f : .35f); if ((cue & PeekyCue.Opens) != 0) Env.Sfx(Cares.Opens(c.Family), at, .9f);
            if ((cue & PeekyCue.Touches) != 0) { Env.Sfx(Cares.Sound(c.Family), at, .9f); Env.Sfx("peeky_hum", Eye, .8f); Ev.HideTouched?.Invoke(c.Id, HideHabit.Touches); } if ((cue & PeekyCue.Tidies) != 0 && c.IsHide) Env.Sfx(Cares.Sound(c.Family), at, .35f);
            if ((cue & PeekyCue.Waits) != 0) { Env.Sfx("curtain_soft", at, .8f); waitTime = 0; Did("waits"); } if ((cue & PeekyCue.GetsUp) != 0) Env.Sfx("peeky_fur", s.Self + Vector3.up, .9f);
        }
        void Catch(in PeekySenses s)
        {
            if (hugging) return; if (partner) { if (!G.Coop.MayGrabPartner(Id) || !G.Coop.CatchPartner(Id, "peeky")) return; Did("catch"); Env.Sfx("peeky_hug", Eye); if (!G.Coop.PartnerCaught) Enter(PeekyState.Lurk); return; }
            var p = G.Player; if (p == null || p.Dead) return; if (G.Coop is { } two && !two.MayGrabMe(Qx.FlatDist(s.Self, s.Player))) return; Did("catch"); Env.Sfx("peeky_catch", Eye); p.Die("peeky");
            if (!p.Dead && G.Coop is not { Caught: true }) Enter(PeekyState.Lurk);          // for two: he makes somebody ready and stays beside him
        }
        bool CanBack(in PeekyOrder o) { var dir = Qx.Flat(o.Target - root.transform.position); if (dir.sqrMagnitude < .001f) return false; dir.Normalize(); var at = root.transform.position; return Env.Clear(at, at + dir * .95f, .3f) && Env.HasFloor(at + dir * .8f); }

        void Move(float dt)
        {
            var p = walk.Run; velocity = Vector3.zero; runs = false; if (scripted && brain.State != PeekyState.Caring) return; var o = order; var self = root.transform.position; float inFace = Qx.FlatDist(self, o.Look);
            switch (o.Move)
            {
                case PeekyMove.Walk: case PeekyMove.Run: case PeekyMove.Follow:
                    bool chase = o.Move == PeekyMove.Run; p.TurnRate = chase ? 420f : 170f; p.Accel = chase ? 5.5f : 1.8f; walk.Tick(dt, o.Target, o.Speed, o.StopAt, svc.Doors); if (walk.Unreachable) brain.Unreachable(); runs = chase && p.Speed > 3f;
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
            else { walk.Run.Speed = 0; if (scriptYaw is float y) walk.Run.Yaw = Qx.Turn(walk.Run.Yaw, y, 120f * dt); else if (lookAt && brain.State != PeekyState.Sleep) Face(lookAt.position, dt, 60f); if (Env.Chapter >= 1 && !tame) { bool on = Centred(Env.Chapter); if (brain.State == PeekyState.Occupies) brain.Attention.Rest(dt, on); else brain.Attention.Tick(dt, on, Gaze.PeekyDwell(Env.Difficulty)); } } Apply(dt);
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
        static bool Known(string n) => Peeps(n) || PeekyPosture.TryNamed(n, out _) || n is "hug" or "wave" or "hand_out" or "offer_hand" or "cover_eyes" or "cover_eyes_peekaboo" or "selfie" or "draw_smile" or "tap" or "knock_glass" or "clap" or "clap_once" or "stand_statue" or "statue" or "dance" or "dance_1996" or "sleep" or "collapse_sleep" or "sit_down" or "press_glass" or "idle_peek" or "inspect_face" or "hold_hand_walk" or "walk_heavy" or "stoop_door";
        void Posture()
        {
            var st = brain.State; float speed = Qx.Flat(velocity).magnitude; PeekyPosture p = PeekyPosture.Stand; if (pose != null) { if (pose is "sleep" or "collapse_sleep" or "sit_down") p = PeekyPosture.Sit; else if (pose == "idle_peek") p = PeekyPosture.Peek; else if (pose == "inspect_face") p = PeekyPosture.Lean; else PeekyPosture.TryNamed(pose, out p); if (pose is "dance" or "dance_1996") { p.Roll = Mathf.Sin(poseTime * 3.6f) * 9f; p.HipY = -.05f - Mathf.Abs(Mathf.Cos(poseTime * 3.6f)) * .06f; } }
            else if (holder) { p = PeekyPosture.Lean; } else if (st == PeekyState.Sleep) p = PeekyPosture.Sit; else if (st == PeekyState.Occupies && speed < .15f && !scriptWalk) p = Seat(); else if (brain.Waiting) p = waitTime < 2f ? PeekyPosture.Lean : PeekyPosture.Sit; else if (Busy) p = brain.Care.Deed.Body switch { CareBody.Lean => PeekyPosture.Lean, CareBody.Crouch => PeekyPosture.Crouch, CareBody.Sit => PeekyPosture.Sit, _ => PeekyPosture.Stand }; else if (runs) p = PeekyPosture.Gallop; else if (speed > .15f) p = st == PeekyState.Led || tame ? PeekyPosture.Stand : PeekyPosture.Walk; else if (st == PeekyState.Inspect) p = PeekyPosture.Lean; else if (st == PeekyState.Search && brain.Search.Phase == SearchPhase.Peek) p = PeekyPosture.Peek; else if (st == PeekyState.Chase) p = PeekyPosture.Walk;
            if (Peeps(pose)) { rig.Posture = Peep(); rig.Stoop = 0; return; } Unpeep();
            rig.Posture = p; float low = Mathf.Min(svc.Doors.Lintel(root.transform.position, 1.7f), Env.HeightAt(root.transform.position)); rig.Stoop = Mathf.Clamp01((2.95f - low) / .75f);
        }

        // A glimpse (docs/tasarim/18-glimpses.md). He stands two feet behind an edge and looks round it: four fingers, then half a face, then nothing moves.
        // "glimpse_left": the edge is at his left hand. "_low": the door is only 2.1 m high. "_there": he stands at the edge already. "_back": he draws back, the fingers last; "_back_quick": somebody runs towards him. The body glides behind the wall, the place he stands on does not change.
        const float PeepHidden = .75f, PeepShown = .12f; float peep, peepFrom = PeepHidden; static bool Peeps(string n) => n != null && n.StartsWith("glimpse_", StringComparison.Ordinal); float PeepSide => pose.StartsWith("glimpse_left", StringComparison.Ordinal) ? 1f : -1f; bool PeepBack => pose.Contains("_back"); float PeepPace => pose.EndsWith("_quick", StringComparison.Ordinal) ? .54f : 1f; bool PeepLow => pose.Contains("_low");
        PeekyPosture Peep()
        {
            float k = PeepBack ? poseTime / (2.2f * PeepPace) : (poseTime - .5f) / 1.9f; peep = Mathf.Lerp(peepFrom, PeepBack ? PeepHidden : PeepShown, Qx.Smooth(Mathf.Clamp01(k))); if (model) model.transform.localPosition = new Vector3(PeepSide * peep, 0, 0);
            var p = PeekyPosture.Stand; p.Roll = PeepSide * 9f * Mathf.InverseLerp(PeepHidden, PeepShown, peep); if (PeepLow) { p.HipY = -.42f; p.HipPitch = 7f; p.Spine = 15f; } else p.HipPitch = 3f; return p;
        }
        void Unpeep() { if (peep == 0f) return; peep = 0f; if (model) model.transform.localPosition = Vector3.zero; }
        void PeepHand(ref bool l, ref bool r)
        {
            if (PeepBack && poseTime > 2f * PeepPace) return; float s = PeepSide, curl = Mathf.Lerp(.12f, .5f, Qx.Smooth(Mathf.Clamp01((PeepBack ? 1f : poseTime) / .8f))) + Mathf.Sin(windClock * 1.1f) * .02f;
            rig.Reach(s > 0 ? 0 : 1, At(-.06f * s, PeepLow ? 1.5f : 1.92f, .60f), D(.12f * s, .40f, .90f), D(-.95f * s, .20f, .20f), curl); if (s > 0) l = true; else r = true;
        }

        /// <summary>His hands are on it.</summary>
        bool Busy => brain.State == PeekyState.Caring && brain.Care.Stage == CareStage.Do;
        PeekyPosture Seat() => Env.Family(occupying) switch { "locker" or "rail" or "rack" or HideKinds.Pose => PeekyPosture.Stand, "under" => PeekyPosture.Prone, "ballpit" or "sheet" => PeekyPosture.Crouch, _ => PeekyPosture.Sit };

        public void Animate(float dt)
        {
            if (!root || !visible || rig == null || dt <= 0) return; var t = root.transform; float dist = G.Player != null ? Vector3.Distance(G.Player.EyePos, Eye) : 10f; windClock += dt; if (distractIn > 0) distractIn -= dt; if (!hugging) Posture();
            Target(out var eye); var st = brain.State; bool asleep = st == PeekyState.Sleep || pose is "sleep" or "collapse_sleep";
            if (!hugging)
            {
                rig.HasLook = !asleep; rig.LookPoint = G.Coop is { PairRule: true } && !scripted && st is not PeekyState.Caring and not PeekyState.Search && distractIn <= 0 && !lookAt ? PairFace(eye) : holder && G.Player?.Cam ? G.Player.Cam.transform.position + G.Player.Cam.transform.forward * 6f : distractIn > 0 ? distract : lookAt ? lookAt.position : brain.State == PeekyState.Caring && brain.Care.Stage != CareStage.Off ? CarePoint() : brain.Waiting ? At(0, .5f, 1.6f) : st is PeekyState.HoldsDown or PeekyState.Occupies || brain.Hand.Out && !brain.Hand.Held ? At(0, 1.5f, 5f) : st == PeekyState.Search && !scripted ? order.Look + Vector3.up * 1.2f : st == PeekyState.Led ? Vector3.Lerp(brain.LeadTarget + Vector3.up * 1.4f, eye, brain.Attention.Feeding ? 1 : .15f) : eye; if (st == PeekyState.Display && !lookAt && dist > 22f) rig.HasLook = false;
                rig.HeadSpeed = runs ? 260f : st == PeekyState.Search ? 150f : tame ? 160f : 95f; rig.Tilt = inspecting ? tells * 11f + Mathf.Sin(poseTime * .5f) * 2f : tame ? Mathf.Sin(windClock * 1.1f) * 5f : 0;
                if (inspecting) { var to = eye - Eye; float near = tells >= 2 ? .34f : tells == 1 ? .62f : .85f; var goal = Qx.Flat(to).normalized * (Qx.Flat(to).magnitude - near) + Vector3.up * to.y; closer = Vector3.ClampMagnitude(closer + goal * Qx.K(2.2f, dt), .95f); rig.LeanTo = closer; } else rig.LeanTo = closer = Vector3.zero;
            }
            rig.EyesOn = EyesOn && !Peeps(pose); rig.Attention = brain.Attention.Value; rig.Lit = G.Player != null && G.Player.Flashlight && !tame && dist < 14f && G.Player.FlashlightAt(Eye) > .25f;
            rig.SmileTarget = hugging ? 1f : asleep ? 0 : smile ?? Mathf.Lerp(.30f, 1f, brain.Attention.Value) - (brain.Attention.IgnoredFor > 6f ? .18f : 0); rig.SadTarget = asleep ? 1 : 0; rig.JawTarget = hugging ? .35f : runs ? .3f : 0;
            // His mouth is late. The voice is not his.
            if (mimicking) { float v = G.Audio?.VoiceLevel ?? 0; jawLate = Mathf.Lerp(jawLate, v, Qx.K(3.2f, dt)); rig.JawTarget = Mathf.Clamp01(jawLate * 1.6f); if (actTime > 1f && (G.Audio == null || !G.Audio.Speaking) && jawLate < .03f) mimicking = false; }
            Hands(dt); rig.Tick(dt, velocity, runs ? GaitStyle.Gallop : GaitStyle.Knuckle); Steps(); Lights(dt); fur?.Tick(dist, -rig.BodyLag * .012f - Vector3.ClampMagnitude(velocity, 6f) * .0045f, tame ? .02f : .035f);
            zoneIn -= dt; if (zoneIn <= 0) { zoneIn = .4f; int z = Env.Zone(t.position); foreach (var r in renderers) if (r) Env.SetZone(r, z); }
            if (!tame && !holder && !hugging && EyesOn && !Peeps(pose) && !runs) { breathIn -= dt; if (breathIn <= 0) { breathIn = 4.2f + Mathf.PerlinNoise(windClock, .3f) * 1.6f; if (dist < 3.8f) Env.Sfx(Breath(), Eye, Mathf.InverseLerp(4f, 1.2f, dist) * .7f); } }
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
            float want = !EyesOn || tame || Peeps(pose) ? 0 : Mathf.Lerp(.10f, 1f, brain.Attention.Value); if (hugging) want = 1; if (brain.State == PeekyState.Sleep && !hugging) want = 0; recNow = Mathf.MoveTowards(recNow, want, dt * (want > recNow ? 1.6f : .8f)); float live = recNow > .12f && !Env.NoFlicker ? .86f + .14f * Mathf.Sin(windClock * 5.1f) : 1f, r = recNow * live;
            if (rec) rec.SetColor(Emission, new Color(5.5f, .30f, .16f) * (r * r)); if (lens) lens.SetFloat(Rec, r); if (glow) { glow.enabled = r > .02f && !holder; glow.intensity = r * (G.World is { Hush: < 1f } ? .09f : .55f); /* where a scene lights him itself, his red is only an edge */ }
        }
        static readonly int Emission = Shader.PropertyToID("_EmissionColor"), Rec = Shader.PropertyToID("_Rec");

        // ------------------------------------------------------------------ hands
        Vector3 At(float x, float y, float z) => root.transform.position + root.transform.rotation * new Vector3(x, y, z); Vector3 D(float x, float y, float z) => root.transform.rotation * new Vector3(x, y, z);
        void Hands(float dt)
        {
            if (hugging) return; var t = root.transform; Target(out var eye); bool l = false, r = false;
            if (holder && G.Player?.Cam) { var c = G.Player.Cam.transform; rig.Reach(0, c.position - c.right * .10f - c.forward * .03f, c.up * .6f + c.right * .5f, -c.forward, .45f); rig.Reach(1, c.position + c.right * .10f - c.forward * .03f, c.up * .6f - c.right * .5f, -c.forward, .45f); return; }
            if (G.Coop is { PairRule: true, PeekyArms: > 0 } two && G.Player != null && two.PartnerConnected)
            {
                // Two of them, and two arms. He would like to have both.
                Vector3 a = G.Player.EyePos, b = two.PartnerInfo.Eye; bool left = Vector3.Dot(a - t.position, t.right) < Vector3.Dot(b - t.position, t.right); void Arm(int side, Vector3 at) { var d = Qx.Flat(at - t.position).normalized; rig.Reach(side, At(side == 0 ? -.2f : .2f, 1.4f, 0f) + d * .6f, d, Vector3.up, .12f); }
                Arm(left ? 0 : 1, a); if (two.PeekyArms > 1) Arm(left ? 1 : 0, b); else rig.Let(left ? 1 : 0); return;
            }
            if (touchLeft > 0) { touchLeft -= dt; touchTime += dt; r = Touching(eye); }
            else if (brain.Hand.Out && brain.Hand.Drawn) { } else if (brain.Hand.Offered)
            {
                // Behind his back, open, palm up. The fingers move a little: somebody who waits without turning round.
                leadHand = At(.40f, 1.14f, -.66f); /* held out as far as it goes, at the height of his belt and clear of it: it is the one thing in the picture */ rig.Reach(1, leadHand, D(.10f, .05f, -1), D(.1f, -1, .1f), .16f + .10f * Mathf.Max(0, Mathf.Sin(windClock * 1.3f))); r = true;
            }
            else if (brain.State == PeekyState.Led && !scripted) { var at = Target(out _); var side = (t.position - at); side.y = 0; leadHand = at + side.normalized * .30f + Vector3.up * .92f; if (brain.Hand.Pull is { } way && !brain.HasLead) leadHand += Qx.Yaw(t.eulerAngles.y + way) * Vector3.forward * (.24f + .05f * Mathf.Sin(windClock * 2.1f)); rig.Reach(1, leadHand, Qx.Flat(at - t.position).normalized + Vector3.down * .5f, D(0, 1, 0), .5f); r = true; }
            else if (Busy) CareReach(ref l, ref r);
            else if (brain.Waiting || brain.State == PeekyState.Occupies && !scriptWalk && Seat().HipY < -.5f && Seat().HipPitch < 60f) { if (brain.Waiting && waitTime < 2f) { var q = order.Look + Vector3.up * 1.5f; var to = Qx.Flat(q - t.position).normalized; var side = Vector3.Cross(Vector3.up, to); rig.Reach(1, t.position + to * .8f + Vector3.up * 1.5f + side * Mathf.Lerp(-.3f, .3f, Qx.Smooth(waitTime / 1.6f)), to * .3f + Vector3.up * .6f, -to, .5f); r = true; } else { Lap(); l = r = true; } }
            else if (brain.State == PeekyState.HoldsDown) { rig.Reach(1, At(.16f, 1.22f, .60f), D(0, 0, 1), D(0, 1, 0), .72f); r = true; }
            else if (pose != null) PoseHands(pose, eye, ref l, ref r);
            else if (act != PerformAct.None && brain.State == PeekyState.Perform) ActHands(eye, ref l, ref r);
            else if (!scripted && brain.State is PeekyState.Approach or PeekyState.Lurk && brain.Attention.Feeding && Qx.FlatDist(t.position, eye) < 1.75f)
            {
                // Arm's length. Both hands open, palms up, the way one asks for a hug.
                arms = Mathf.Min(1, arms + dt * 1.4f); float o = Mathf.Lerp(.42f, .30f, arms); rig.Reach(0, At(-o, 1.28f, .55f + .18f * arms), D(.25f, .1f, 1), D(-.5f, -.8f, 0), .12f); rig.Reach(1, At(o, 1.30f, .53f + .18f * arms), D(-.25f, .1f, 1), D(.5f, -.8f, 0), .12f); l = r = true;
            }
            else if (brain.State == PeekyState.Search && brain.Search.Phase == SearchPhase.Peek && !scripted) { var q = brain.Search.Current.Pos + Vector3.up * 1.55f; var to = Qx.Flat(q - t.position).normalized; rig.Reach(0, q - to * .42f - Vector3.Cross(Vector3.up, to) * .28f, Vector3.up * .8f + to * .3f, -to, .3f); l = true; }
            Mops(ref l, ref r); if (!(brain.State is PeekyState.Approach or PeekyState.Lurk && brain.Attention.Feeding)) arms = 0; if (seam.Palm > .02f) { rig.SeamAt(out var at, out var n, out var up); var side = seam.State == Seam.Tears ? Mathf.Lerp(.35f, .05f, seam.Palm) : .05f; rig.Reach(0, at + n * side - up * .11f, up, n, .1f); l = true; } if (!l) rig.Let(0); if (!r) rig.Let(1);
        }
        void Lap() { rig.Reach(0, At(-.17f, .72f, .46f), D(.35f, -.1f, 1), D(0, 1, 0), .25f); rig.Reach(1, At(.17f, .74f, .44f), D(-.35f, -.1f, 1), D(0, 1, 0), .25f); }
        /// <summary>A point on the floor means the thing that stands there: the deed knows how high its hands go.</summary>
        Vector3 CarePoint() { var d = brain.Care.Deed; var p = brain.Care.At; float y = root.transform.position.y; if (d.Hands is CareHands.Mend or CareHands.Lap) return At(0, 1.1f, .9f); if (p.y - y < .15f) p.y = y + d.Height; return p; }
        void CareReach(ref bool l, ref bool r)
        {
            var d = brain.Care.Deed; float k = brain.Care.Share, t = brain.Care.Time, m = Mathf.Clamp01(k / d.Takes); var p = CarePoint(); var to = Qx.Flat(p - root.transform.position); to = to.sqrMagnitude < .01f ? root.transform.forward : to.normalized; var side = Vector3.Cross(Vector3.up, to); var up = Vector3.up;
            switch (d.Hands)
            {
                case CareHands.Smooth: { float o = Mathf.Lerp(.07f, .33f, Qx.Smooth(Mathf.PingPong(t * .9f, 1f))); var flat = to + Vector3.down * .15f; rig.Reach(0, p - side * o - to * .1f + up * .04f, flat, up, .08f); rig.Reach(1, p + side * o - to * .1f + up * .04f, flat, up, .08f); l = r = true; break; }
                case CareHands.Turn: { float a = Qx.Smooth(m) * 210f + Mathf.Sin(t * 7f) * 6f; var turn = Qx.Axis(to, -a); rig.Reach(1, p - to * .09f + turn * up * .03f, to, turn * up, .62f); r = true; break; }
                case CareHands.Lay: { if (k > d.Takes + .14f) break; float h = Mathf.Lerp(.42f, .05f, Qx.Smooth(m)); var c = p + up * h - to * Mathf.Lerp(.22f, .06f, m); rig.Reach(0, c - side * .15f, to + Vector3.down * .2f, -side + up * .3f, .3f); rig.Reach(1, c + side * .15f, to + Vector3.down * .2f, side + up * .3f, .3f); l = r = true; break; }
                case CareHands.Draw: rig.Reach(1, p - to * .06f + side * Mathf.Lerp(-.32f, .32f, Qx.Smooth(m)), to * .4f + up * .5f, -to, .55f); r = true; break;
                case CareHands.Mend:
                {
                    // Needle and thread: one hand holds the corner of his mouth, the other draws the thread out, again and again.
                    var f = rig.HeadForward.normalized; var s = Vector3.Cross(Vector3.up, f).normalized; var mouth = rig.EyePoint + f * .10f - Vector3.up * .24f + s * Mathf.Lerp(-.12f, .14f, k); float c = Mathf.Repeat(t, 1.7f) / 1.7f, pull = Qx.Smooth(c < .35f ? 0 : c < .75f ? (c - .35f) / .4f : (1 - c) / .25f);
                    rig.Reach(0, mouth - s * .13f + f * .06f - Vector3.up * .08f, s * .7f + up * .6f - f * .2f, f, .4f); rig.Reach(1, mouth + s * (.06f + pull * .34f) + f * (.09f + pull * .20f) - Vector3.up * (.05f - pull * .12f), -s * .8f - f * .4f + up * .2f, f, .68f); l = r = true; break;
                }
                case CareHands.Lap: Lap(); l = r = true; break;
                case CareHands.Write: rig.Reach(1, p + side * (Mathf.Repeat(t * .06f, .16f) - .04f + Mathf.Sin(t * 13f) * .008f) + up * .07f, to + Vector3.down * .6f, up + side * .4f, .7f); rig.Reach(0, p - side * .24f + up * .03f, to, up, .1f); l = r = true; break;
                case CareHands.Press: rig.Reach(1, p - to * Mathf.Lerp(.24f, .05f, k < d.Takes ? Qx.Smooth(m) : 1 - Qx.Smooth((k - d.Takes) / .25f)), to, up, .72f); r = true; break;
                case CareHands.Mop: { float a = Mathf.Sin(t * 1.9f); Pole(p + side * (a * .52f) + to * (.06f * Mathf.Cos(t * 3.8f)), At(.06f + a * .10f, 1.36f, .40f), to, side); l = r = true; break; }
                default: rig.Reach(1, p - to * .08f + up * .03f, to + Vector3.down * .25f, up, .1f); r = true; break;
            }
        }
        // ---- the mop: it is there from the first stroke until he does something else or is gone, also on the way from one place to the next
        MopTool mop; bool mops;
        void Pole(Vector3 foot, Vector3 through, Vector3 to, Vector3 side)
        {
            mop ??= new MopTool(root.transform.parent); foot.y = Mathf.Max(foot.y, root.transform.position.y); var along = (through - foot).normalized; mop.Shown = mops = true; mop.Place(foot, along, to, Env.Zone(root.transform.position)); var low = foot + along * .78f; var high = foot + along * 1.22f; rig.Reach(0, low - side * .035f, to + along * .25f, -side, .86f); rig.Reach(1, high + side * .035f, to + along * .25f, side, .86f);
        }
        void Mops(ref bool l, ref bool r)
        {
            bool working = brain.State == PeekyState.Caring && brain.Care.Stage != CareStage.Off && brain.Care.Deed.Hands == CareHands.Mop; if (working && Busy) return; if (!mops && !working) return;
            if (runs || touchLeft > 0 || holder || brain.State is not (PeekyState.Caring or PeekyState.Display or PeekyState.Lurk) || brain.State == PeekyState.Caring && !working) { if (mops) { mops = false; Env.Sfx("prop_drop", root.transform.position, .4f); var f = root.transform.forward; mop.Place(root.transform.position + root.transform.right * .7f + Vector3.up * .03f, (f + Vector3.up * .02f).normalized, Vector3.up, Env.Zone(root.transform.position)); } return; }
            Pole(At(.44f, 0f, .30f) + Vector3.up * .10f, At(.40f, 1.3f, .36f), D(0, 0, 1), D(1, 0, 0)); l = r = true;
        }
        void PoseHands(string n, Vector3 eye, ref bool l, ref bool r)
        {
            if (Peeps(n)) { PeepHand(ref l, ref r); return; }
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
        public void BeginHug(Vector3 camera) { Body(); if (!visible) Show(true); StopInspect(); hugging = true; EyesOn = true; pose = null; act = PerformAct.None; walk.Halt(); velocity = Vector3.zero; var to = Qx.Flat(root.transform.position - camera); if (to.sqrMagnitude < .01f) to = Vector3.forward; to.Normalize(); var at = Env.GroundAt(new Vector3(camera.x, root.transform.position.y, camera.z) + to * PeekyRig.HugDistance); root.transform.SetPositionAndRotation(at, Quaternion.LookRotation(-to)); rig.Cut(); body.enabled = false; }
        /// <param name="k">0..1 through the hug</param>
        public void Hug(float k, Vector3 cam, float dt) { if (rig == null) return; rig.Hug(k, cam, root.transform.forward, dt); brain.Attention.Set(1); }
        public void EndHug() { if (!hugging) return; hugging = false; if (rig != null) { rig.Let(0); rig.Let(1); rig.LeanTo = Vector3.zero; } }
    }
}
