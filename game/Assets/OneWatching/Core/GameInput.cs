using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.InputSystem;
namespace OneWatching
{
    public enum GameAction { Move, Look, Run, Crouch, Interact, Flashlight, Pose, HoldBreath, Breathe, Film, Phone, Pause, Skip, Talk, Peek, LookBack, Throw }

    /// <summary>One button: hold or toggle, plus queued virtual presses. At most one virtual change per frame, so a fast down+up is never lost.</summary>
    public sealed class ButtonLatch
    {
        readonly Queue<bool> queue = new(); bool virt, queued, raw, latch;
        public bool Raw => raw; public bool Held { get; private set; } public bool Down { get; private set; } public bool Up { get; private set; }
        public void Virtual(bool down) { if (queued == down) return; queued = down; queue.Enqueue(down); }
        /// <param name="kept">it was down already when the keys were given back: it is held, but nobody has pressed it</param>
        public void Tick(bool realHeld, bool realPressed, bool toggle, bool kept = false)
        {
            if (queue.Count > 0) virt = queue.Dequeue();
            bool now = realHeld || virt, was = raw, heldWas = Held; raw = now;
            Down = realPressed || (now && !was && (virt || !kept));
            if (toggle) { if (Down) latch = !latch; Held = latch; } else { latch = false; Held = now; }
            Up = (heldWas && !Held) || (!toggle && realPressed && !now);
        }
        public void ClearToggle() { latch = false; }
        /// <summary>The press of this frame belonged to somebody else.</summary>
        public void Undo(bool toggle) { if (toggle && Down) Held = latch = !latch; Down = false; }
        public void Reset() { queue.Clear(); virt = queued = raw = latch = false; Held = Down = Up = false; }
    }

    /// <summary>All player input. Actions are built in code; keyboard+mouse, gamepad and fingers work at the same time. The bot uses the Virtual* calls.
    /// Down = pressed this frame. Held = held, or toggled on when the player chose toggle. Up = Held ended this frame.</summary>
    public static class GameInput
    {
        public const float MouseDegreesPerPixel = 0.075f, StickDegreesPerSecond = 170f, StickDeadZone = 0.12f;
        sealed class Slot { public string Id; public int Index; public bool Pad; public string Default; }
        sealed class Entry { public GameAction Id; public InputAction Action; public readonly ButtonLatch Latch = new(); public bool Spent, /** pressed with a finger: it stays until the next press, because the thumb is needed elsewhere */ Sticky; public float Since; public readonly List<Slot> Slots = new(); public string ToggleKey; public string LabelKbm, LabelPad, LabelTouch; }

        static InputActionMap map; static Entry[] entries; static InputActionRebindingExtensions.RebindingOperation op;
        static readonly HashSet<string> suspended = new(); static bool closed; static int tickFrame = -1; static Vector2 vMove, vLook, vLookNow; static float idle; static bool pad;
        static bool touch; static float glassAt = -99f; static Vector2 tilt; static readonly TouchHands hands = new(); static readonly List<Finger> fingers = new(10); static readonly int[] lifted = new int[16];
        /// <summary>What the fingers do, and what the glass is right now. The interface keeps the plan.</summary>
        public static TouchHands Hands => hands; public static TouchPlan Glass { get; private set; } = new();
        /// <summary>The prompt glyphs must change: another device is in use, or a binding changed.</summary>
        public static event Action LabelsChanged;
        /// <summary>The gamepad that was in use has been unplugged, and nothing else has been touched since: whoever can stop the game does.</summary>
        public static bool PadGone { get; private set; }
        static string BindingsPath => Path.Combine(Application.persistentDataPath, "bindings.json");

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() { op?.Dispose(); op = null; if (map != null) { InputSystem.onDeviceChange -= OnDevice; map.Disable(); map.Dispose(); } map = null; entries = null; suspended.Clear(); closed = false; tickFrame = -1; vMove = vLook = vLookNow = default; idle = 0; pad = touch = false; glassAt = -99f; tilt = default; hands.Clear(); Glass = new TouchPlan(); Array.Clear(lifted, 0, lifted.Length); LabelsChanged = null; PadGone = false; }

        static Entry E(GameAction a) { Init(); return entries[(int)a]; }
        static void Init()
        {
            if (map != null) return;
            map = new InputActionMap("Game"); entries = new Entry[Enum.GetValues(typeof(GameAction)).Length];
            Vector(GameAction.Move, "<Gamepad>/leftStick", ("up", "<Keyboard>/w"), ("down", "<Keyboard>/s"), ("left", "<Keyboard>/a"), ("right", "<Keyboard>/d"), ("up", "<Keyboard>/upArrow"), ("down", "<Keyboard>/downArrow"), ("left", "<Keyboard>/leftArrow"), ("right", "<Keyboard>/rightArrow"));
            Vector(GameAction.Look, "<Gamepad>/rightStick");
            Button(GameAction.Run, Cfg.ToggleRun, "<Keyboard>/leftShift", null, "<Gamepad>/leftStickPress");
            Button(GameAction.Crouch, Cfg.ToggleCrouch, "<Keyboard>/leftCtrl", "<Keyboard>/c", "<Gamepad>/buttonEast");
            Button(GameAction.Interact, Cfg.ToggleInteract, "<Keyboard>/e", "<Mouse>/leftButton", "<Gamepad>/buttonSouth");
            Button(GameAction.Flashlight, null, "<Keyboard>/f", null, "<Gamepad>/buttonNorth");
            Button(GameAction.Pose, Cfg.TogglePose, "<Keyboard>/q", null, "<Gamepad>/leftTrigger");
            Button(GameAction.HoldBreath, Cfg.ToggleHoldBreath, "<Keyboard>/space", null, "<Gamepad>/rightTrigger");
            Button(GameAction.Breathe, Cfg.ToggleBreathe, "<Mouse>/rightButton", "<Keyboard>/x", "<Gamepad>/leftShoulder");
            Button(GameAction.Film, null, "<Keyboard>/r", null, "<Gamepad>/rightShoulder");
            Button(GameAction.Phone, null, "<Keyboard>/tab", null, "<Gamepad>/dpad/up");
            Button(GameAction.Pause, null, "<Keyboard>/escape", null, "<Gamepad>/start");
            Button(GameAction.Skip, Cfg.ToggleSkip, "<Keyboard>/enter", null, "<Gamepad>/buttonWest");
            Button(GameAction.Talk, Cfg.ToggleTalk, "<Keyboard>/v", null, "<Gamepad>/dpad/right");
            Button(GameAction.Peek, Cfg.TogglePeek, "<Keyboard>/leftAlt", "<Keyboard>/z", "<Gamepad>/dpad/left");
            Button(GameAction.LookBack, null, "<Mouse>/middleButton", "<Keyboard>/b", "<Gamepad>/rightStickPress");
            Button(GameAction.Throw, null, "<Keyboard>/g", null, "<Gamepad>/dpad/down"); // tap: put down, hold and release: throw
            LoadBindings(); InputSystem.onDeviceChange += OnDevice; map.Enable(); touch = Tiers.Phone && Gamepad.current == null;
        }
        static void Vector(GameAction id, string stick, params (string part, string path)[] keys)
        {
            var e = entries[(int)id] = new Entry { Id = id, Action = map.AddAction(id.ToString(), InputActionType.Value, expectedControlLayout: "Vector2") };
            for (int i = 0; i < keys.Length; i += 4)
            {
                var c = e.Action.AddCompositeBinding("2DVector(mode=0)");
                for (int k = i; k < i + 4; k++) c = c.With(keys[k].part, keys[k].path);
                for (int k = 0; k < 4; k++) e.Slots.Add(new Slot { Id = keys[i + k].part + (i == 0 ? "" : "2"), Index = i / 4 * 5 + 1 + k, Default = keys[i + k].path });
            }
            e.Slots.Add(new Slot { Id = "pad", Index = e.Action.bindings.Count, Pad = true, Default = stick }); e.Action.AddBinding(stick);
        }
        static void Button(GameAction id, string toggleKey, string key, string key2, string padPath)
        {
            var e = entries[(int)id] = new Entry { Id = id, ToggleKey = toggleKey, Action = map.AddAction(id.ToString(), InputActionType.Button) };
            void Add(string slot, string path, bool isPad) { e.Slots.Add(new Slot { Id = slot, Index = e.Action.bindings.Count, Pad = isPad, Default = path }); e.Action.AddBinding(path); }
            Add("key", key, false); Add("key2", key2 ?? "", false); Add("pad", padPath, true);
        }

        /// <summary>Called once per frame by Bootstrap before everything else. Safe to call more than once.</summary>
        public static void Tick()
        {
            if (tickFrame == Time.frameCount) return; tickFrame = Time.frameCount; Init();
            vLookNow = vLook; vLook = default; bool active = vLookNow != default || vMove != default, padNow = pad, touchNow = touch; ReadGlass(); if (hands.Any) active = true; bool ghosts = Time.unscaledTime - glassAt < .6f; // some systems make a mouse out of every finger
            for (int i = 0; i < entries.Length; i++)
            {
                var e = entries[i]; if (e.Id <= GameAction.Look) continue;
                bool open = suspended.Count == 0 || e.Id == GameAction.Pause || e.Id == GameAction.Skip;
                bool ghost = ghosts && e.Action.activeControl?.device is Mouse, real = !ghost && e.Action.WasPressedThisFrame(), now = real || hands.Pressed(e.Id), down = !ghost && e.Action.IsPressed() || hands.Held(e.Id), pressed = open && now; if (pressed && hands.Pressed(e.Id) && (e.Id == GameAction.Crouch || e.Id == GameAction.Pose || e.Id == GameAction.HoldBreath && TouchOffers.Creeps)) e.Sticky = true;
                // the breath stays held after a tap, and only as long as the finger is there after a long touch
                if (e.Id == GameAction.HoldBreath && e.Sticky && TouchRules.LetsGo(ref e.Since, hands.Pressed(e.Id), hands.Held(e.Id), TouchOffers.Creeps, Time.unscaledDeltaTime)) e.Latch.ClearToggle();
                // the press that chose something in a menu or put a note away is used up: it does nothing in the room until the key has been let go
                if (now) e.Spent = !open && e.Id != GameAction.Run; /* nobody chooses with it, and who holds it wants to run on */ else if (!down) e.Spent = false;
                e.Latch.Tick(open && !e.Spent && down, pressed, Toggles(e), closed); if (e.Sticky && !e.Latch.Held && !e.Latch.Raw) e.Sticky = false;
                if (e.Latch.Raw || pressed) active = true;
                if (pressed && real && e.Action.activeControl != null && !(touch && ByBack(e.Action.activeControl))) { padNow = e.Action.activeControl.device is Gamepad; touchNow = false; }
            }
            closed = suspended.Count > 0; var kb = Keyboard.current; var mouse = Mouse.current; var gp = Gamepad.current;
            if ((kb != null && kb.anyKey.isPressed && !(touch && kb.escapeKey.isPressed)) || (!ghosts && mouse != null && (mouse.delta.ReadValue().sqrMagnitude > 0.5f || mouse.leftButton.isPressed))) { active = true; padNow = touchNow = false; }
            if (gp != null && (gp.leftStick.ReadValue().sqrMagnitude > 0.09f || gp.rightStick.ReadValue().sqrMagnitude > 0.09f)) { active = true; padNow = true; touchNow = false; }
            if (hands.Came) { touchNow = true; padNow = false; } if (padNow != pad || touchNow != touch) { pad = padNow; touch = touchNow; LabelsChanged?.Invoke(); }
            if (PadGone && (gp != null || kb != null && kb.anyKey.isPressed || mouse != null && mouse.leftButton.isPressed || hands.Any)) PadGone = false; if (active) idle = 0; else if (Application.isFocused && !PadGone) idle += Time.deltaTime;
        }

        /// <summary>The back button of a phone arrives as Escape. It is part of the glass and not a keyboard somebody has plugged in.</summary>
        static bool ByBack(InputControl c) => c.device is Keyboard k && c == k.escapeKey;
        static void ReadGlass()
        {
            fingers.Clear(); var glass = Touchscreen.current; if (glass != null)
                for (int i = 0; i < glass.touches.Count && i < lifted.Length; i++)
                {
                    var t = glass.touches[i]; var phase = t.phase.ReadValue(); if (phase == UnityEngine.InputSystem.TouchPhase.None) continue; int id = t.touchId.ReadValue(); bool gone = phase is UnityEngine.InputSystem.TouchPhase.Ended or UnityEngine.InputSystem.TouchPhase.Canceled;
                    if (gone) { if (lifted[i] == id) continue; lifted[i] = id; if (phase == UnityEngine.InputSystem.TouchPhase.Canceled) continue; } fingers.Add(new Finger { Id = id, At = t.position.ReadValue(), Ended = gone }); // what the system takes away was no tap
                }
            if (fingers.Count > 0) glassAt = Time.unscaledTime; hands.Tick(fingers, Glass, Time.unscaledDeltaTime); tilt = default;
            // whoever stands still on a plinth is not given away by the hand that holds the phone
            if (touch && HandDevice.Spin is { } spin && suspended.Count == 0 && !(G.Player?.IsPosing ?? false)) tilt = TouchLook.Tilt(spin, Time.unscaledDeltaTime, G.Settings?.Get(Cfg.TouchGyroSens, 1f) ?? 1f);
        }

        static bool Toggles(Entry e) => e.Sticky || e.ToggleKey != null && !(touch && e.Id == GameAction.Run) /* the stick says itself when he runs */ && G.Settings != null && G.Settings.On(e.ToggleKey);
        /// <summary>The interface has used this press (B put the phone away): it must not make him crouch as well.</summary>
        public static void Spend(GameAction a) { var e = E(a); if (!e.Action.IsPressed() && !hands.Held(a)) return; e.Spent = true; e.Latch.Undo(Toggles(e)); }
        /// <summary>It is the d-pad that is pressed for this action. On the open phone the d-pad moves from line to line.</summary>
        public static bool ByDpad(GameAction a) => E(a).Action.activeControl?.parent is UnityEngine.InputSystem.Controls.DpadControl;
        public static bool Down(GameAction a) { Tick(); return E(a).Latch.Down; }
        public static bool Held(GameAction a) { Tick(); return E(a).Latch.Held; }
        public static bool Up(GameAction a) { Tick(); return E(a).Latch.Up; }
        /// <summary>Really pressed this frame, even while Suspended. For the phone key that must also close the phone.</summary>
        public static bool PressedRaw(GameAction a) => E(a).Action.WasPressedThisFrame() || hands.Pressed(a); /** the same for a key that stays down */ public static bool HeldRaw(GameAction a) => E(a).Action.IsPressed() || hands.Held(a);
        /// <summary>A finger has pressed it and gone, and it still counts: the button on the glass shows it.</summary>
        public static bool Stays(GameAction a) { var e = E(a); return e.Sticky && e.Latch.Held; }
        /// <summary>Physically held, ignoring the toggle option.</summary>
        public static bool RawHeld(GameAction a) { Tick(); return E(a).Latch.Raw; }
        /// <summary>Ends a toggled hold. Call when the action was used up (a tap interaction, a finished hold, getting caught).</summary>
        public static void ClearToggle(GameAction a) => E(a).Latch.ClearToggle(); /** every one of them: a new run, a death and the menu begin with open hands */ public static void ClearToggles() { Init(); foreach (var e in entries) e.Latch.ClearToggle(); }
        public static Vector2 Move { get { Tick(); return vMove != default ? vMove : suspended.Count > 0 ? Vector2.zero : hands.Move != default ? hands.Move : Vector2.ClampMagnitude(DeadZone(E(GameAction.Move).Action.ReadValue<Vector2>()), 1f); } }

        /// <summary>Mouse position in screen pixels, or the finger that works on something. Null on a gamepad, without a mouse, and while no finger is there.</summary>
        public static Vector2? Pointer => touch ? suspended.Count > 0 ? null : hands.Pointer : pad || suspended.Count > 0 || Mouse.current == null ? null : Mouse.current.position.ReadValue();
        /// <summary>Raw mouse movement this frame in pixels. For the pose dead zone. A finger counts as the mouse that would turn him as far.</summary>
        public static Vector2 MousePixels { get { Tick(); return suspended.Count > 0 ? Vector2.zero : Mice + TouchLook.Degrees(hands.Look, Time.unscaledDeltaTime, 1f) / MouseDegreesPerPixel; } }
        static Vector2 Mice => Mouse.current == null || Time.unscaledTime - glassAt < .6f ? Vector2.zero : Mouse.current.delta.ReadValue();
        /// <summary>Right stick -1..1 without a dead zone. For the pose dead zone.</summary>
        public static Vector2 LookStick { get { Tick(); return suspended.Count > 0 ? Vector2.zero : E(GameAction.Look).Action.ReadValue<Vector2>(); } }
        /// <summary>Degrees to turn this frame (x yaw right, y pitch up) with sensitivity and inversion applied. Pass unscaled delta time.</summary>
        public static Vector2 LookDelta(float unscaledDt)
        {
            Tick(); var s = G.Settings; float sm = s?.Get(Cfg.SensMouse, 1f) ?? 1f, sp = s?.Get(Cfg.SensPad, 1f) ?? 1f;
            var st = DeadZone(LookStick); float m = st.magnitude; var d = (suspended.Count > 0 ? Vector2.zero : Mice * (MouseDegreesPerPixel * sm) + TouchLook.Degrees(hands.Look, Time.unscaledDeltaTime, s?.Get(Cfg.SensTouch, 1f) ?? 1f)) + st * (m * StickDegreesPerSecond * sp * unscaledDt);
            if (s != null && s.On(Cfg.InvertY)) d.y = -d.y; if (s != null && s.On(Cfg.InvertX)) d.x = -d.x;
            return d + tilt + vLookNow;
        }
        static Vector2 DeadZone(Vector2 v) { float m = v.magnitude; return m < StickDeadZone ? Vector2.zero : v / m * Mathf.Min(1f, (m - StickDeadZone) / (1f - StickDeadZone)); }

        /// <summary>The last used device is a gamepad.</summary>
        public static bool UsingGamepad => pad; /** the last thing used was the glass */ public static bool UsingTouch => touch; /** 0 keys and mouse, 1 gamepad, 2 fingers: for everything that keeps a text with keys in it */ public static int Device => touch ? 2 : pad ? 1 : 0;
        /// <summary>Game seconds without any input. Stands still while paused, unfocused, or when the controller is unplugged.</summary>
        public static float IdleSeconds { get { Tick(); return idle; } }
        public static void ResetIdle() => idle = 0;
        /// <summary>Stops real input for gameplay (menus, text fields). Pause and Skip still work, and so does the bot.</summary>
        public static void Suspend(string reason) => suspended.Add(reason);
        public static void Resume(string reason) => suspended.Remove(reason);
        public static bool Suspended => suspended.Count > 0;

        // ---- bot
        public static bool TryParse(string name, out GameAction a) => Enum.TryParse(name, true, out a) && Enum.IsDefined(typeof(GameAction), a);
        public static void VirtualPress(GameAction a, bool down) => E(a).Latch.Virtual(down);
        /// <summary>By action name, e.g. "Interact". Unknown names are reported once per call.</summary>
        public static void VirtualPress(string action, bool down) { if (TryParse(action, out var a) && a > GameAction.Look) VirtualPress(a, down); else Debug.LogWarning($"GameInput: unknown action '{action}'"); }
        /// <summary>Stays until changed; zero gives control back to the player.</summary>
        public static void VirtualMove(Vector2 v) => vMove = Vector2.ClampMagnitude(v, 1f);
        /// <summary>Extra look degrees for the next frame.</summary>
        public static void VirtualLook(Vector2 degrees) => vLook += degrees;
        public static void VirtualReset() { Init(); vMove = vLook = vLookNow = default; foreach (var e in entries) e.Latch.Reset(); }

        // ---- labels
        /// <summary>The key or button name for prompts, for the device in use: "E", "Left Shift", "A".</summary>
        public static string Label(GameAction a)
        {
            var e = E(a); if (touch) { if (e.LabelTouch != null) return e.LabelTouch; var w = TouchWords.Of(a); if (G.Lines != null) e.LabelTouch = w; return w; }
            ref string cache = ref (pad ? ref e.LabelPad : ref e.LabelKbm); if (cache != null) return cache;
            if (a == GameAction.Look && !pad) return cache = "Mouse";
            if (a == GameAction.Move && !pad) { var sb = new StringBuilder(); foreach (var n in new[] { "up", "left", "down", "right" }) sb.Append(Text(e, e.Slots.Find(x => x.Id == n))); return cache = sb.ToString(); }
            foreach (var s in e.Slots) if (s.Pad == pad) { var t = Text(e, s); if (t.Length > 0) return cache = t; }
            return cache = "?";
        }
        /// <summary>Which action a key in a finished text stands for, whatever device it was written for: a prompt may be older than the hand on the controls.</summary>
        public static bool ByLabel(string label, out GameAction a)
        {
            Init(); a = default; if (string.IsNullOrEmpty(label)) return false; int now = Device; for (int n = 0; n < 3; n++) { int k = (now + n) % 3; foreach (var e in entries) if (label == (k == 0 ? e.LabelKbm : k == 1 ? e.LabelPad : e.LabelTouch)) { a = e.Id; return true; } } return false;
        }
        static string Text(Entry e, Slot s) => e.Action.bindings[s.Index].effectivePath is not { Length: > 0 } path ? "" : NoScreen ? InputControlPath.ToHumanReadableString(path, InputControlPath.HumanReadableStringOptions.OmitDevice) : e.Action.GetBindingDisplayString(s.Index, InputBinding.DisplayStringOptions.DontIncludeInteractions);
        /// <summary>Started with -nographics. The names of the keys on the player's keyboard come from the window system, and without one that question ends the program.</summary>
        static bool NoScreen => SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null;
        /// <summary>Replaces {Interact}, {Film} ... in a line with the current key names.</summary>
        public static string Expand(string text)
        {
            if (string.IsNullOrEmpty(text) || text.IndexOf('{') < 0) return text;
            var sb = new StringBuilder(text.Length + 8);
            for (int i = 0; i < text.Length; i++)
            {
                int end; if (text[i] == '{' && (end = text.IndexOf('}', i)) > 0 && TryParse(text.Substring(i + 1, end - i - 1), out var a)) { sb.Append(Label(a)); i = end; } else sb.Append(text[i]);
            }
            return sb.ToString();
        }

        // ---- rebinding
        public struct BindingInfo { public GameAction Action; public string Slot; public bool Pad; public string Label; public bool Changed; }
        /// <summary>Slots: "key", "key2", "pad"; for Move "up","down","left","right" and "up2".. .</summary>
        public static List<BindingInfo> Bindings() { Init(); var r = new List<BindingInfo>(); foreach (var e in entries) foreach (var s in e.Slots) r.Add(new BindingInfo { Action = e.Id, Slot = s.Id, Pad = s.Pad, Label = Text(e, s), Changed = e.Action.bindings[s.Index].effectivePath != s.Default }); return r; }
        public static bool Rebinding => op != null;
        /// <summary>Escape and Start stop the game and lead out of every menu, whatever else he has changed: they stay what they are.</summary>
        public static bool Fixed(GameAction a, bool isPad) => a is GameAction.Pause or GameAction.Look || isPad && a == GameAction.Move; static bool Leads(string path) => path is "<Keyboard>/escape" or "<Gamepad>/start";
        /// <summary>Waits for the next key and stores it. Escape (or Start) cancels. A key used by another action is swapped with it. done(false) when cancelled.</summary>
        public static void Rebind(GameAction a, string slot, Action<bool> done)
        {
            CancelRebind(); var e = E(a); var s = e.Slots.Find(x => x.Id == slot);
            if (s == null || Fixed(a, s.Pad)) { done?.Invoke(false); return; }
            map.Disable(); string old = e.Action.bindings[s.Index].effectivePath;
            void End(bool ok) { op?.Dispose(); op = null; if (ok) { SwapConflict(e, s, old); SaveBindings(); } map.Enable(); BindingsTouched(); done?.Invoke(ok); }
            op = e.Action.PerformInteractiveRebinding(s.Index).WithExpectedControlType("Button").WithTimeout(8f).OnMatchWaitForAnother(0.05f)
                .WithCancelingThrough(s.Pad ? "<Gamepad>/start" : "<Keyboard>/escape").WithControlsExcluding("<Pointer>/position").WithControlsExcluding("<Pointer>/delta").WithControlsExcluding("<Keyboard>/anyKey");
            if (s.Pad) op.WithControlsHavingToMatchPath("<Gamepad>"); else op.WithControlsHavingToMatchPath("<Keyboard>").WithControlsHavingToMatchPath("<Mouse>");
            op.OnComplete(_ => End(true)).OnCancel(_ => End(false)); op.Start();
        }
        public static void CancelRebind() { op?.Cancel(); }
        static void SwapConflict(Entry e, Slot s, string old)
        {
            string path = e.Action.bindings[s.Index].effectivePath;
            foreach (var o in entries) foreach (var x in o.Slots)
                if (!(o == e && x == s) && x.Pad == s.Pad && o.Action.bindings[x.Index].effectivePath == path) o.Action.ApplyBindingOverride(x.Index, old);
        }
        public static void ResetBindings() { Init(); map.Disable(); foreach (var e in entries) foreach (var s in e.Slots) e.Action.RemoveBindingOverride(s.Index); map.Enable(); SaveBindings(); BindingsTouched(); }
        static void BindingsTouched() { foreach (var e in entries) e.LabelKbm = e.LabelPad = null; LabelsChanged?.Invoke(); }
        static void SaveBindings()
        {
            var d = new Dictionary<string, string>(); foreach (var e in entries) foreach (var s in e.Slots) { var p = e.Action.bindings[s.Index].effectivePath; if (p != s.Default) d[e.Id + "/" + s.Id] = p; }
            try { AtomicFile.Write(BindingsPath, JsonConvert.SerializeObject(d, Formatting.Indented)); } catch (Exception x) { Debug.LogWarning("GameInput: cannot save bindings: " + x.Message); }
        }
        static void LoadBindings()
        {
            var d = AtomicFile.Read(BindingsPath, t => JsonConvert.DeserializeObject<Dictionary<string, string>>(t), out _); if (d == null) return;
            foreach (var e in entries) foreach (var s in e.Slots) if (!Fixed(e.Id, s.Pad) && d.TryGetValue(e.Id + "/" + s.Id, out var p) && p != null && !Leads(p)) e.Action.ApplyBindingOverride(s.Index, p);
        }
        static void OnDevice(InputDevice d, InputDeviceChange c)
        {
            if (d is Gamepad && pad && (c == InputDeviceChange.Disconnected || c == InputDeviceChange.Removed) && Gamepad.all.Count == 0) { PadGone = true; pad = false; } // what is written on the screen names the keys from now on: they are all he has left
            if (d is Gamepad && c is InputDeviceChange.Added or InputDeviceChange.Reconnected) PadGone = false;
            foreach (var e in entries) e.LabelKbm = e.LabelPad = null; LabelsChanged?.Invoke();
        }
    }
}
