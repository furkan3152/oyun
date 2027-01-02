using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.InputSystem;
namespace OneWatching.Minigames
{
    /// <summary>He stands before the open box and gets no further. After a while the line at the foot of the picture comes back and stays, then the small light moves to the part that comes next. A screw let go too early is answered at once. No Unity objects but vectors.</summary>
    public sealed class StuckHand
    {
        public const float Line = 11f, Light = 20f; float best = -1f, was; bool held; /** seconds without anything getting done */ public float Idle { get; private set; }
        public bool Tells => Idle > Line; public bool Points => Idle > Light;
        /// <summary>True in the frame in which he lets go of something that was not finished.</summary>
        public bool Tick(float progress, bool holds, bool away, float dt)
        {
            if (!away) Idle += dt; if (progress > best + .02f) { best = progress; Idle = 0f; } bool early = held && !holds && !away && was > progress + .01f; was = progress; held = holds; return early;
        }
    }
    /// <summary>Runs one repair at a time, in the world, with the world still running. Holding [look behind] turns the head away and takes the hands off the work.</summary>
    [ServiceProvider(20), DefaultExecutionOrder(700)]
    public sealed class MinigameHub : MonoBehaviour, IMinigames
    {
        sealed class Run { public MinigameKind Kind; public MinigameArgs Args; public MgLogic Logic; public MgView View; public bool Stop, Auto, Away, Released, Cam; public float Hint = 9, LookT, AwayLeft, Shown = -1, End, Aimed, Turned; public int Looks; public int Loop, Seen; public string Prompt; public Transform CamPoint; public Vector2 LastPoint; public bool HasPoint; public readonly StuckHand Stuck = new(); public Light Lamp; public Vector3 LampHome; /** the closed box that hangs there otherwise */ public GameObject Shut; /** the slip of paper in his hand, which would lie over the work */ public GameObject Slip; }
        Run run; readonly Dictionary<string, MgLogic> saved = new(); static readonly HashSet<string> warned = new(); bool cursorHidden; float ambientT, rumbleT;
        public static bool LessFlicker => G.Settings != null && G.Settings.On(Cfg.ReduceFlicker);
        /// <summary>How bright unlit things like steam may be at the panel, .05..1.</summary>
        public static float Ambient { get; private set; } = .4f;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetStatics() { warned.Clear(); Ambient = .4f; }
        public static string Text(string id) { if (G.Lines != null && G.Lines.Has(id)) return GameInput.Expand(G.Lines.Get(id).Text); if (warned.Add(id)) Debug.LogWarning($"Minigames: text '{id}' is missing"); return ""; }

        public bool Active => run != null; public float Progress => run?.Logic.Progress ?? 0;
        void Awake() { G.Minigames = this; Ev.RunStarted += Forget; Ev.MenuEntered += Forget; }
        void OnDestroy() { Ev.RunStarted -= Forget; Ev.MenuEntered -= Forget; if (run != null) TearDown(run); if (ReferenceEquals(G.Minigames, this)) G.Minigames = null; }
        void Forget() { saved.Clear(); if (run != null) run.Stop = true; }
        /// <summary>Puts the tools down. The work stays as it is and goes on from there the next time.</summary>
        public void Cancel() { if (run != null) run.Stop = true; }
        public void AutoSolve() { if (run != null) run.Auto = true; }

        public async Awaitable<MinigameResult> Play(MinigameKind kind, MinigameArgs args, CancellationToken ct)
        {
            args ??= new MinigameArgs(); ct.ThrowIfCancellationRequested(); while (run != null) { run.Stop = true; await Awaitable.NextFrameAsync(ct); }
            string key = $"{kind}|{args.Anchor}|{args.Level}|{args.Seed}|{args.Code}|{args.From:0.00}|{args.To:0.00}|{args.Shutter}"; var diff = G.Game?.Difficulty ?? Difficulty.Creator; if (!saved.TryGetValue(key, out var logic) || logic.Diff != diff) logic = MgLogic.Create(kind, args, diff, args.Seed); saved.Remove(key);
            var r = new Run { Kind = kind, Args = args, Logic = logic, Seen = logic.Mistakes, Auto = G.Game != null && G.Game.Cmd != null && G.Game.Cmd.Autoplay }; logic.Assist = G.Settings != null && G.Settings.On(Cfg.RhythmAssist); logic.Hands = r.Auto && FirstTime.Now is { } beginner ? new FirstHands(beginner) : null; run = r; bool dead = false;
            try
            {
                Open(r); while (!logic.Done && !r.Stop) await Awaitable.NextFrameAsync(ct);
                if (logic.Done) { r.End = logic.Ok ? .85f : .5f; while (r.End > 0 && !r.Stop) await Awaitable.NextFrameAsync(ct); } // a moment to see that it holds
            }
            catch (OperationCanceledException) { dead = true; throw; }
            finally { if (!dead && !logic.Done && logic is not Crank { Live: true }) saved[key] = logic; if (dead) saved.Clear(); TearDown(r); if (run == r) run = null; }
            var result = new MinigameResult { Ok = logic.Done && logic.Ok, Mistakes = logic.Mistakes, Seconds = logic.Seconds }; if (logic.Done) Ev.MinigameFinished?.Invoke(kind, result); return result;
        }

        // ---- putting the hardware into the room
        void Open(Run r)
        {
            GameInput.ClearToggle(GameAction.Interact); r.View = MgView.For(r.Logic); r.View.Begin(r.Logic); var root = r.View.K.Root; root.SetParent(transform, false); var p = G.Player; var v = r.View; Vector3 eye = p?.EyePos ?? Vector3.up * 1.6f, fwd = Flat(p != null ? p.LookDir : Vector3.forward);
            if (!v.InHand)
            {
                Vector3 foot; bool known = false; if (!string.IsNullOrEmpty(r.Args.Anchor) && G.Layout != null) { try { var a = G.Layout.Get(r.Args.Anchor); foot = a.Pos; fwd = Flat(a.Forward); known = true; } catch (KeyNotFoundException) { foot = default; if (warned.Add("anchor:" + r.Args.Anchor)) Debug.LogWarning($"Minigames: anchor '{r.Args.Anchor}' does not exist; the panel opens in front of the player"); } } else foot = default;
                if (!known) foot = p != null ? p.Transform.position : Vector3.zero; var from = foot + Vector3.up * v.Height; var turn = Quaternion.LookRotation(fwd);
                // the closed box on the wall makes room for the open one; and he stands so near to it that the wall is looked for from behind him
                if (p?.Carried is { activeSelf: true } slip && !ThingBook.TwoHands(G.Things?.Def(p.Held)?.Type)) { slip.SetActive(false); r.Slip = slip; }
                if (v.Wall && known && G.World?.Prop(r.Args.Anchor) is { activeSelf: true } shut) { shut.SetActive(false); r.Shut = shut; Physics.SyncTransforms(); }
                if (v.Wall && Before(from, fwd, out var hit)) root.SetPositionAndRotation(hit.point + hit.normal * .008f, Quaternion.LookRotation(-Flat(hit.normal)));
                else { root.SetPositionAndRotation(from + fwd * (v.Wall ? .72f : .86f), turn); v.K.Post(v.Height, .1f); }
                var lamp = new GameObject("work light").AddComponent<Light>(); lamp.transform.SetParent(root, false); lamp.transform.localPosition = new Vector3(-.12f, v.Half.y + .1f, -.42f); lamp.type = LightType.Point; lamp.range = 1.5f; lamp.color = new Color(1f, .93f, .84f); lamp.intensity = .32f; lamp.shadows = LightShadows.None; r.Lamp = lamp; r.LampHome = lamp.transform.localPosition; // just enough to read by when the flashlight is dead
                Vector3 focus = root.TransformPoint(v.Aim); float away = Vector3.Distance(new Vector3(eye.x, focus.y, eye.z), focus), fov = p?.Cam ? p.Cam.fieldOfView : 50, need = Mathf.Clamp((v.Half.y + .03f) / Mathf.Tan(fov * .5f * Mathf.Deg2Rad) - v.Work, .5f, 1.1f); bool near = away > need * .94f && away < need + .35f && Vector3.Angle(focus - eye, root.forward) < 48; p?.Lock("minigame");
                if (p != null && (p.View != ViewMode.First || !near)) { var c = r.CamPoint = new GameObject("over the shoulder").transform; c.SetParent(root, false); c.localPosition = v.Aim + new Vector3(p.View == ViewMode.First ? 0 : .1f, .1f, p.View == ViewMode.First ? -need : -need - .1f); c.LookAt(focus, Vector3.up); r.Cam = true; p.TakeCamera(c, .45f, 0, true); } else p?.LookAt(focus, .35f);
            }
            else Follow(r); int zone = RoomLight.At(v.InHand ? eye : root.position - root.forward * .4f); foreach (var x in root.GetComponentsInChildren<Renderer>(true)) RoomLight.Set(x, zone); // it stands in the light of this room
            if (v.LoopName != null) r.Loop = G.Audio?.Loop(v.LoopName, root, .001f, 9) ?? 0;
        }
        /// <summary>The first thing in front of the place that stands square to it.</summary>
        static bool Before(Vector3 from, Vector3 fwd, out RaycastHit best)
        {
            const float Back = .8f; best = default; float near = float.MaxValue; foreach (var h in Physics.RaycastAll(from - fwd * Back, fwd, Back + 1.5f, 1 << 8, QueryTriggerInteraction.Ignore)) if (h.distance > Back - .1f && h.distance < near && Vector3.Dot(h.normal, -fwd) > .7f) { near = h.distance; best = h; } return near < float.MaxValue;
        }
        static Vector3 Flat(Vector3 d) { d.y = 0; return d.sqrMagnitude < 1e-4f ? Vector3.forward : d.normalized; }
        void TearDown(Run r)
        {
            TouchOffers.Panel = 0; TouchOffers.PanelPoints = false;
            G.Audio?.StopLoop(r.Loop, .25f); var p = G.Player; if (r.Cam) p?.ReleaseCamera(.45f); if (r.View != null && !r.View.InHand) p?.Unlock("minigame"); if (r.CamPoint) Destroy(r.CamPoint.gameObject); if (r.Shut) r.Shut.SetActive(true); if (r.Slip) r.Slip.SetActive(true); r.View?.K?.Destroy(); if (r.Prompt != null) G.UI?.Prompt(null); GameInput.ClearToggle(GameAction.Interact); if (cursorHidden) { cursorHidden = false; if (Cursor.lockState == CursorLockMode.None) Cursor.visible = true; } StopRumble();
        }
        void Follow(Run r) { var c = G.Player?.Cam; if (!c) c = Camera.main; if (c) r.View.K.Root.SetPositionAndRotation(c.transform.position, c.transform.rotation); }

        // ---- each frame
        void Update()
        {
            if (rumbleT > 0 && (rumbleT -= Time.unscaledDeltaTime) <= 0) StopRumble(); var r = run; if (r == null || r.View == null) return; float dt = Time.deltaTime; if (dt <= 0 || (G.Game != null && G.Game.Paused)) { r.HasPoint = false; return; }
            if (r.Logic.Done) { r.End -= dt; Mix(r); Hint(r, dt); return; }
            bool phone = G.UI != null && G.UI.PhoneOpen; if (r.Args.Interruptible && !r.Auto && !phone && r.Released && GameInput.Down(GameAction.Crouch)) { r.Stop = true; GameInput.ClearToggle(GameAction.Crouch); return; } Offer(r);
            LookBehind(r, phone, dt); var i = Read(r, dt); if (phone || r.Away || r.AwayLeft > 0) { i = new MgInput { Away = true, Digit = -1 }; } r.Logic.Tick(dt, i, r.Auto); Stuck(r, i, dt); Drain(r); Mix(r); Hint(r, dt);
        }
        /// <summary>What a finger can do here: most panels are touched where they are, a crank and a breath are one large button.</summary>
        static void Offer(Run r)
        {
            var g = r.Logic; bool breath = g is Rhythm { Breath: true }; TouchOffers.PanelPoints = g is not (Crank or Rhythm); TouchOffers.Panel = (breath ? TouchOffers.Bit(GameAction.Breathe) : g is Crank or Rhythm ? TouchOffers.Bit(GameAction.Interact) : 0) | (r.View.InHand ? 0 : TouchOffers.Bit(GameAction.LookBack)) | (r.Args.Interruptible ? TouchOffers.Bit(GameAction.Crouch) : 0);
        }
        /// <summary>The point he turns to: behind him, or to the hunter at his elbow.</summary>
        static Vector3 Shoulder(Run r, IPlayer p)
        {
            Vector3 back = -r.View.K.Root.forward; back.y = 0f; back = back.sqrMagnitude > .01f ? back.normalized : -p.Transform.forward; around.Clear();
            if (G.Enemies is { } e) foreach (var m in e.Mannequins) { if (m is not { State: MannequinState.Hunting, Visible: true } || !m.Transform) continue; var d = m.Transform.position - p.Transform.position; if (Mathf.Abs(d.y) > 1.5f) continue; d.y = 0f; if (d.sqrMagnitude > .01f && d.magnitude < OverTheShoulder.Near) around.Add(Vector3.SignedAngle(back, d, Vector3.up)); }
            return p.EyePos + Quaternion.Euler(0f, OverTheShoulder.Yaw(around, r.Looks++), 0f) * back * 4f + Vector3.down * .3f;
        }
        static readonly List<float> around = new();
        void LookBehind(Run r, bool phone, float dt)
        {
            var p = G.Player; if (p == null || r.View.InHand) return; bool want = !phone && GameInput.Held(GameAction.LookBack); r.AwayLeft -= dt;
            if (want != r.Away)
            {
                r.Away = want; r.HasPoint = false; if (want) { if (r.Cam) p.ReleaseCamera(.3f); p.LookAt(Shoulder(r, p), .3f); r.Turned = 0f; } else { r.AwayLeft = .3f; r.Aimed = .4f; if (r.Cam) p.TakeCamera(r.CamPoint, .3f, 0, true); else p.LookAt(r.View.K.Root.TransformPoint(r.View.Aim), .3f); }
            }
            else if (r.Away && (r.Turned += dt) > .38f) { r.Turned = 0f; p.LookAt(Shoulder(r, p), .3f); } // one glance goes from the one side to the other, if somebody is there
            else if (!r.Away && !r.Cam && (r.Aimed -= dt) <= 0) { r.Aimed = .5f; var f = r.View.K.Root.TransformPoint(r.View.Aim); if (p.GazeAngle(f) > 2.5f) p.LookAt(f, .4f); } // something turned the head; turn it back
        }
        MgInput Read(Run r, float dt)
        {
            var g = r.Logic; bool breath = g is Rhythm { Breath: true }; bool held = GameInput.Held(GameAction.Interact) || breath && GameInput.Held(GameAction.Breathe); if (!r.Released) { if (!held) r.Released = true; return new MgInput { Digit = -1 }; } // the press that opened the panel does not count
            var i = new MgInput { Held = held, Down = GameInput.Down(GameAction.Interact) || breath && GameInput.Down(GameAction.Breathe), Up = GameInput.Up(GameAction.Interact), Digit = g is Keypad ? Digit() : -1 }; Vector2 l = GameInput.Move, s = GameInput.LookStick, stick = l.sqrMagnitude > s.sqrMagnitude ? l : s; bool knob = g is Signal { Active: >= 0 }; if (g is Valve) i.Stick = stick;
            if (stick.sqrMagnitude > .02f && g is not (Crank or Rhythm or Valve)) { i.Move = stick * (stick.magnitude * (knob ? .12f : .34f) * dt); r.HasPoint = false; return i; }
            var m = GameInput.Pointer; if (m == null || !float.IsFinite(m.Value.x + m.Value.y)) { r.HasPoint = false; return i; } var cam = G.Player?.Cam; if (!cam) cam = Camera.main; if (!cam) return i;
            Vector2 point; if (g is Signal { Phone: true }) { var vp = cam.ScreenToViewportPoint(m.Value); point = new Vector2((vp.x - .5f) * .75f, (vp.y - .5f) * .55f); } else if (r.View.InHand) return i; else { var root = r.View.K.Root; var ray = cam.ScreenPointToRay(m.Value); var plane = new Plane(-root.forward, root.TransformPoint(new Vector3(0, 0, r.View.Work))); if (!plane.Raycast(ray, out float d) || d > 4) return i; point = root.InverseTransformPoint(ray.GetPoint(d)); }
            if (!r.HasPoint) { r.HasPoint = true; r.LastPoint = point; } bool moved = (point - r.LastPoint).sqrMagnitude > 1e-9f; if (knob) i.Move = point - r.LastPoint; else if (moved || !GameInput.UsingGamepad) i.Move = point - g.Ptr; r.LastPoint = point; return i;
        }
        static int Digit() { var k = Keyboard.current; if (k == null) return -1; for (int d = 0; d < 10; d++) if (k[d == 0 ? Key.Digit0 : Key.Digit1 + (d - 1)].wasPressedThisFrame || k[Key.Numpad0 + d].wasPressedThisFrame) return d; return -1; }

        void Drain(Run r)
        {
            var g = r.Logic; if (g.Out.Count == 0) return; var root = r.View.K.Root;
            for (int k = 0; k < g.Out.Count; k++)
            {
                var e = g.Out[k]; Vector3 at = r.View.InHand ? root.position : root.TransformPoint(new Vector3(e.At.x, e.At.y, r.View.Work));
                switch (e.Kind)
                {
                    case MgOut.Sound: G.Audio?.Sfx(e.Name, at, e.A, e.B); if (e.Name is "mg_tight" or "mg_main" or "mg_lock" or "mg_gate" or "mg_fuse_in" or "mg_breaker" or "mg_ratchet" or "mg_wire_seat") Rumble(.16f, .06f); break;
                    case MgOut.Noise: if (G.Enemies != null) G.Enemies.MakeNoise(at, e.A); else Ev.Noise?.Invoke(at, e.A, "player"); break;
                    case MgOut.Step: Ev.MinigameStep?.Invoke(r.Kind, e.I, e.N); break; case MgOut.Switch: Ev.MinigameSwitch?.Invoke(r.Kind, e.I, e.N != 0); break; case MgOut.Code: Ev.CodeEntered?.Invoke(r.Args.Anchor, e.Name, e.I != 0); break;
                    case MgOut.Shock: r.View.K.Sparks(new Vector3(e.At.x, e.At.y, r.View.Work), LessFlicker ? 3 : 14); G.Player?.Shake(.25f * e.A, .22f); r.View.Jolt(1); Rumble(.7f, .16f); break;
                }
            }
            g.Out.Clear(); if (g.Mistakes > r.Seen) { G.Game?.AddPanic(3f * (g.Mistakes - r.Seen)); r.Seen = g.Mistakes; r.Hint = 6; r.View.Jolt(.6f); }
        }
        /// <summary>Whoever does nothing, or not enough, is shown the next part by the light he works by. No text explains it.</summary>
        void Stuck(Run r, in MgInput i, float dt)
        {
            var g = r.Logic; if (r.Auto || g is Rhythm or Crank) return; if (r.Stuck.Tick(g.Progress, i.Held || i.Stick.sqrMagnitude > .3f, i.Away, dt) && g is Wires or Fuses or Breakers) { r.Hint = Mathf.Max(r.Hint, 6f); G.Audio?.Sfx("mg_screw", r.View.K.Root.TransformPoint(new Vector3(g.Ptr.x, g.Ptr.y, r.View.Work)), .7f, .6f); r.View.Jolt(.25f); }
            if (!r.Lamp) return; bool on = r.Stuck.Points; Vector3 at = r.LampHome; if (on && g.NextPart() is { } p) at = new Vector3(p.x, p.y + .05f, r.View.Work - .1f); else on = false; float k = 1f - Mathf.Exp(-dt * 2.2f); var t = r.Lamp.transform; t.localPosition = Vector3.Lerp(t.localPosition, at, k); r.Lamp.range = Mathf.Lerp(r.Lamp.range, on ? .34f : 1.5f, k); r.Lamp.intensity = Mathf.Lerp(r.Lamp.intensity, on ? .55f : .32f, k);
        }
        void Mix(Run r) { if (r.Loop == 0) return; r.View.LoopMix(out float v, out float p); G.Audio?.LoopParam(r.Loop, v, p); }
        /// <summary>The control line leaves when it is no longer needed and comes back after a mistake.</summary>
        void Hint(Run r, float dt)
        {
            var g = r.Logic; r.Hint -= dt; bool beat = g is Rhythm or Crank; string id = g.Done || r.Auto || (r.Hint <= 0 && !beat && !r.Stuck.Tells) ? null : r.Away ? "mg_hint_back" : g is Signal { Phone: true } ? "mg_hint_phone" : g is Rhythm { Breath: true } ? "mg_hint_breath" : g is Crank { RunsBack: true } ? null : g is Crank { OnChain: true } ? "mg_hint_chain" : HintId(r.Kind); float ring = g is Rhythm h ? Mathf.Round(h.Ideal * 40) / 40 : g is Crank c ? Mathf.Round(c.PushNow && !c.RunsBack ? c.Phase / Crank.Power * 40 : 0) / 40 : 0; if (id == r.Prompt && ring == r.Shown) return; r.Prompt = id; r.Shown = ring; G.UI?.Prompt(id == null ? null : Line(id), ring);
        }
        readonly Dictionary<string, string> lines = new(); int padLines;
        string Line(string id) { if (padLines != GameInput.Device) { padLines = GameInput.Device; lines.Clear(); } if (!lines.TryGetValue(id, out var s)) lines[id] = s = Text(id); return s; }
        static string HintId(MinigameKind k) => k switch { MinigameKind.Wires => "mg_hint_wires", MinigameKind.Fuses => "mg_hint_fuses", MinigameKind.Breakers => "mg_hint_breakers", MinigameKind.Valve => "mg_hint_valve", MinigameKind.Keypad => "mg_hint_keypad", MinigameKind.Signal => "mg_hint_signal", MinigameKind.Crank => "mg_hint_crank", MinigameKind.Projector => "mg_hint_projector", _ => "mg_hint_rhythm" };

        void LateUpdate()
        {
            var r = run; if (r == null || r.View == null) return; if ((ambientT -= Time.unscaledDeltaTime) <= 0) { ambientT = .3f; Ambient = Mathf.Clamp(G.World != null ? G.World.LightAt(r.View.K.Root.position - r.View.K.Root.forward * .3f) : .4f, .05f, 1); }
            if (r.View.InHand) Follow(r); if (Time.deltaTime > 0) r.View.Frame(Time.deltaTime, !r.Logic.Away && (GameInput.Held(GameAction.Interact) || r.Auto));
            bool hide = !(G.Game != null && G.Game.Paused) && !(G.UI != null && G.UI.PhoneOpen); if (hide && Cursor.visible) { Cursor.visible = false; cursorHidden = true; } else if (!hide && cursorHidden) { Cursor.visible = true; cursorHidden = false; } // the tool is the pointer
        }

        void Rumble(float a, float t) { Buzz.Do(a, t); float s = G.Settings != null ? G.Settings.Get(Cfg.Rumble, 1f) : 1f; if (s <= 0 || !GameInput.UsingGamepad || Gamepad.current == null) return; rumbleT = t; Gamepad.current.SetMotorSpeeds(a * s, a * s * .7f); }
        void StopRumble() { if (rumbleT == 0) return; rumbleT = 0; Gamepad.current?.SetMotorSpeeds(0, 0); }
    }
}
