// Danny under the player's hands. Split by concern: this file holds services, state and the frame; Move, Look, Actions, Hide, Climb, Hands and Stage hold the rest.
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using OneWatching.PlayerLogic;
namespace OneWatching
{
    [ServiceProvider(-100), DefaultExecutionOrder(-100)]
    public sealed partial class PlayerController : MonoBehaviour, IPlayer
    {
        public const float WalkSpeed = 2.6f, RunSpeed = 4.6f, CrouchSpeed = 1.3f, StandHeight = 1.75f, CrouchHeight = 1.0f, StandEye = 1.62f, CrouchEye = 0.85f, BodyRadius = 0.3f, StepUp = .36f;
        enum Stance { Free, Hiding, Posing, Climbing }

        Transform body, rig; Camera cam; CharacterController cc; Stance stance; ViewMode view = ViewMode.First; Transform webcam;
        readonly HashSet<string> locks = new(); readonly Stamina stamina = new(); readonly Gait gait = new(); readonly BreathCycle breath = new(); readonly HeadMotion head = new(); readonly OperatorBrain op = new(); readonly OperatorEyes eyes = new();
        readonly PlayerLogic.Battery battery = new(); DannyBody danny; FpArms arms; Torch torch; PanicFx fx; BreathFog fog; PhoneCamera phoneCam;
        bool canRun = true, canPose = true, canHide = true, canFilm = true, canPhone = true, canBreathe = true, hidesBuilt; float now;

        void Awake()
        {
            if (G.Player != null && !ReferenceEquals(G.Player, this) && G.Player is UnityEngine.Object o && o) { Destroy(this); return; }
            G.Player = this;
            body = new GameObject("Danny").transform; body.gameObject.layer = Phys.Player; body.gameObject.tag = "Player"; body.SetParent(transform, false);
            cc = body.gameObject.AddComponent<CharacterController>(); cc.radius = BodyRadius; cc.height = StandHeight; cc.center = Vector3.up * (StandHeight / 2f + 0.02f); cc.stepOffset = StepUp; cc.slopeLimit = 50f; cc.skinWidth = 0.03f; cc.minMoveDistance = 0f;
            rig = new GameObject("View").transform; rig.SetParent(transform, false);
            var cg = new GameObject("Camera") { tag = "MainCamera" }; cg.transform.SetParent(rig, false); cam = cg.AddComponent<Camera>(); cg.AddComponent<AudioListener>();
            cam.nearClipPlane = 0.04f; cam.farClipPlane = 120f; cam.allowHDR = true; cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = Color.black;
            var data = cam.GetUniversalAdditionalCameraData(); data.renderPostProcessing = true; data.renderShadows = true; data.volumeLayerMask = ~0;
            danny = new DannyBody(body); arms = new FpArms(cam.transform); torch = new Torch(transform); fx = new PanicFx(transform); fog = new BreathFog(transform); phoneCam = new PhoneCamera(cam); insideView = new InsideView(transform); puddles = new FuelPuddles(transform);
            ApplyView(); battery.Level = 1f; gait.Reset(); head.Reset(); lastSafe = body.position;
        }
        void Start() { if (G.World == null) Debug.LogWarning("Player: no world service; sight uses plain raycasts."); }
        void OnEnable() { Ev.RunStarted += OnRun; Ev.MenuEntered += OnMenu; Ev.LineStarted += OnLine; Ev.LineFinished += OnLineEnd; Ev.HideTouched += OnHideTouched; Ev.BeatStarted += OnBeat; Ev.ThingChanged += OnThing; }
        void OnDisable() { Ev.RunStarted -= OnRun; Ev.MenuEntered -= OnMenu; Ev.LineStarted -= OnLine; Ev.LineFinished -= OnLineEnd; Ev.HideTouched -= OnHideTouched; Ev.BeatStarted -= OnBeat; Ev.ThingChanged -= OnThing; fx?.StopRumble(); SetCursor(false); }
        void OnDestroy() { WithdrawSpots(); danny?.Dispose(); arms?.Dispose(); torch?.Dispose(); fx?.Dispose(); fog?.Dispose(); phoneCam?.Dispose(); insideView?.Dispose(); puddles?.Dispose(); chalkDust?.Dispose(); if (deathFrame) Destroy(deathFrame); if (ReferenceEquals(G.Player, this)) G.Player = null; }
        void OnRun() { ResetForRun(); }
        void OnMenu() { ResetForRun(); }
        void ResetForRun()
        {
            locks.Clear(); Revive(); battery.Level = 1f; torch.On = false; FlashlightAvailable = false; AllowAbilities(); Recording = false; RefuseFilm = false; BreathCovered = false;
            film.Reset(BaseLive()); liveShown = -1; EndSoftLook(0.01f); soft.Cancel(); taken = null; takeW = 0f; webcam = null; SetView(ViewMode.First); trail.Clear(); FuelTrail.Clear(); filmChance.Clear(); hideChance.Reset(); hinted.Clear(); chances = 0; mineDirty = true; ForgetUses(); MarkedBack = G.Game?.Get("chalk_tick", false) ?? false;
        }

        // ---- frame
        bool Halted => Time.deltaTime <= 0f || (G.Game != null && G.Game.Paused);
        /// <summary>The player's hands are on the controls.</summary>
        bool InControl => locks.Count == 0 && !Dead && !Grabbed && view != ViewMode.Webcam && taken == null && !(G.Game != null && G.Game.InMenu) && !lookTween.Active;
        void Update()
        {
            SetCursor(WantsCursor()); if (Halted) { fx.StopRumble(); return; }
            float dt = Time.deltaTime; now += dt;
            if (!hidesBuilt && G.Layout != null) BuildSpots();
            danny.TryLoad(); arms.TryLoad(danny);
            TickLook(dt); TickMove(dt); TickBody(dt); TickActions(dt); TickBreath(dt); TickCover(dt); TickChances(dt); TickOffers(dt);
            noise = Mathf.Max(BreathNoise(), Ease.To(noise, 0f, 0.3f, dt));
        }
        void LateUpdate()
        {
            if (Halted) { phoneCam.Rest(); return; } float dt = Time.deltaTime;
            TickView(dt); TickHands(dt); TickTorch(dt); TickRoomLight(dt); insideView.Tick(OwnEyes && view != ViewMode.Webcam && taken == null, inside, body.position + Vector3.up * spotEye, spotYaw, breath.Volume * (lungs.Holding ? 0f : Mathf.Lerp(.5f, 1.2f, breath.Effort)), torch.On, now, dt); arms.Before(insideView.Shows, view == ViewMode.First ? carried : null); fx.Tick(G.Game != null ? G.Game.Panic / 100f : 0f, torch.On && !battery.Reserve, Grabbed, breath, dt); fog.Tick(pose.Fog, stance == Stance.Posing && view == ViewMode.First, dt); phoneCam.Tick(view == ViewMode.First && film.Raised > 0.3f, dt);
        }

        public bool MarkedBack { get; set; }
        readonly System.Collections.Generic.List<Renderer> worn = new(64); float litIn;
        /// <summary>The light of the room falls on him as on the wall beside him: his arms, his clothes, what he carries. Things come and go in his hands, so all of them are asked again.</summary>
        void TickRoomLight(float dt) { litIn -= dt; if (litIn > 0f) return; litIn = .25f; bool bag = BagOnBack(); danny.Pack(bag); danny.Marked(MarkedBack, bag, stance == Stance.Free && !IsCrouching && view != ViewMode.Webcam); int z = RoomLight.At(body.position); if (z < 0) return; transform.GetComponentsInChildren(true, worn); foreach (var r in worn) RoomLight.Set(r, z); }

        /// <summary>One bag: it is on his back or it stands somewhere, never both. At home it only goes on when he leaves.</summary>
        bool BagOnBack()
        {
            bool Stands(string id) => G.World?.Prop(id) is { } p && p && p.activeInHierarchy; if (body.position.x > RoomLight.BedroomFrom) return G.World?.Prop("bedroom_backpack") is { } home && home && !home.activeInHierarchy;
            if (Stands("his_bag") || Stands("bag_at_basin")) return false; return G.Things?.Def("backpack") == null || G.Things.Where("backpack") is not (ThingAt.Hook or ThingAt.Lies or ThingAt.Other);
        }

        // ---- plain state
        public Transform Transform => body; public Camera Cam => cam; public ViewMode View => view;
        public Vector3 EyePos => view == ViewMode.First || stance == Stance.Hiding ? cam.transform.position : body.position + Vector3.up * eyeHeight;
        public Vector3 LookDir => cam.transform.forward;
        public void Lock(string reason) { if (locks.Add(reason ?? "")) { film.Stop(); peekHeld = 0f; hold.Tick(null, 0f, false, false, 0f); ClearPrompt(); } }
        public void Unlock(string reason) => locks.Remove(reason ?? "");
        public bool Locked => locks.Count > 0 || Dead || Grabbed;
        public bool Flashlight { get => torch.On; set { if (value && (!FlashlightAvailable || HandsFull)) return; if (torch.On != value) { torch.On = value; G.Audio?.Sfx(!value ? "flash_off" : battery.Level < 0.08f && !battery.Reserve ? "flash_slap" : "flash_on", null, 0.7f); } } }
        bool torchAllowed; public bool FlashlightAvailable { get => torchAllowed; set { torchAllowed = value; if (!value) torch.On = false; } }
        /// <summary>0..100</summary>
        public float Battery { get => battery.Level * 100f; set => battery.Level = value / 100f; } public bool OnReserve => battery.Reserve;
        public bool IsPosing => stance == Stance.Posing; public float PoseStillness => stance == Stance.Posing ? pose.Stillness : 1f; public float PoseSeconds => stance == Stance.Posing ? pose.Seconds : 0f; public float GlassFog => stance == Stance.Posing ? pose.Fog : 0f;
        public string HidingIn => stance == Stance.Hiding ? hidingIn : null; public bool HoldingBreath => stance == Stance.Posing ? pose.Holding : lungs.Holding; public float LungAir => stance == Stance.Posing ? pose.Air : lungs.Air; public bool BreathCovered { get; set; } public float GuidedBreath => rhythm.Active ? (rhythm.Inhaling ? 1f : -1f) : 0f;
        public bool IsFilming => view == ViewMode.First ? film.Rolling : Recording; public float NoiseLevel => noise; public bool IsCrouching => crouch01 > 0.5f; public bool IsRunning => running; public bool Leaning => Mathf.Abs(head.Peek) > 0.25f;
        public void AllowAbilities(bool run = true, bool pose = true, bool hide = true, bool film = true, bool phone = true, bool breathe = true) { canRun = run; canPose = pose; canHide = hide; canFilm = film; canPhone = phone; canBreathe = breathe; if (!film) this.film.Stop(); if (!breathe) rhythm.Stop(); }

        public void SetView(ViewMode v) { if (v == view) return; view = v; film.Reset(BaseLive()); peekHeld = 0f; if (v == ViewMode.Third) op.Cut(body.position, yaw, 0f); if (v == ViewMode.First) pitch = Mathf.Clamp(pitch, -80f, 80f); ApplyView(); }
        public void SetWebcam(Transform camPoint) { webcam = camPoint; if (camPoint) SetView(ViewMode.Webcam); }
        void ApplyView()
        {
            bool first = view == ViewMode.First, eyes = first || view == ViewMode.Third && OwnEyes; danny.SetHidden(eyes && !first); danny.SetFirstPerson(first); arms.Visible = first; torch.Snap();
            cam.cullingMask = ~(1 << Phys.CameraHolder | 1 << Phys.OtherEyes | (eyes ? 0 : 1 << Phys.FirstPerson));
        }

        // ---- cursor
        bool cursorFree = true;
        bool WantsCursor() => (G.Game != null && (G.Game.Paused || G.Game.InMenu)) || (G.UI != null && G.UI.PhoneOpen) || view == ViewMode.Webcam || (G.Minigames != null && G.Minigames.Active);
        void SetCursor(bool free) { if (cursorFree == free) return; cursorFree = free; Cursor.lockState = free ? CursorLockMode.None : CursorLockMode.Locked; Cursor.visible = free; }

        // ---- bot
        Vector3 botDir, botAim; readonly BotOrder botMove = new(), botLook = new(); bool botRun; bool BotMoves => botMove.Holds(now, Time.frameCount); bool BotLooks => botLook.Holds(now, Time.frameCount);
        public void AimAt(Vector3 p) { botAim = p; botLook.Give(now, Time.frameCount); }
        public void BotMove(Vector3 dir, bool run) { dir.y = 0f; botDir = Vector3.ClampMagnitude(dir, 1f); botRun = run; botMove.Give(now, Time.frameCount); }
        public void BotPress(string action, bool down) => GameInput.VirtualPress(action, down);
    }

    /// <summary>A scripted turn of the head that takes a fixed time.</summary>
    struct LookTween { public bool Active; public Vector3 Target; public float T, Len, Yaw0, Pitch0; }
}
