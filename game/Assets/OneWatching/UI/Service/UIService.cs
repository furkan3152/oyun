// The interface of the game: layers, input, and who has the screen. What things look like is in Views and ow_ui.uss.
using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.UIElements;
using OneWatching.UI;
namespace OneWatching
{
    [ServiceProvider(-400), DefaultExecutionOrder(200)]
    public sealed partial class UIService : MonoBehaviour, IUI
    {
        // order of the layers, back to front. The fade lies under the pages and the subtitles: people can still talk in the dark, and the number stays.
        VisualElement root, layHud, layPhone, layMini, fade, layPages, layOver, layCounter, rebuilt; HudView hud; Counter counter; UIDocument doc; PanelSettings panel; ThemeStyleSheet theme;
        readonly List<Page> stack = new(); Page Top => stack.Count > 0 ? stack[stack.Count - 1] : null; bool building;
        bool Calm => On(Cfg.ReduceFlicker); static bool On(string key, bool d = false) => G.Settings != null && G.Settings.On(key, d); static float Val(string key, float d) => G.Settings != null ? G.Settings.Get(key, d) : d;
        static float Udt => Time.unscaledDeltaTime * Mathf.Max(1f, Time.timeScale);

        void Awake()
        {
            G.UI = this; theme = AssetCatalog.Need<ThemeStyleSheet>("ow_theme"); (doc, panel) = Panel("Screen", 0, null); Build();
        }
        /// <summary>Without a graphics device the engine gives no font a texture and still draws every panel that has one of its own, and falls over the first letter: there such a panel stays undrawn, as the screen does.</summary>
        static bool Blind => SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null;
        (UIDocument, PanelSettings) Panel(string n, int order, RenderTexture target)
        {
            var made = AssetCatalog.Get<PanelSettings>("ow_panel"); var ps = made != null ? Instantiate(made) : ScriptableObject.CreateInstance<PanelSettings>(); ps.name = "UI " + n; ps.themeStyleSheet = theme; ps.sortingOrder = order;
            if (target == null) { ps.scaleMode = PanelScaleMode.ScaleWithScreenSize; ps.referenceResolution = new Vector2Int(1920, 1080); ps.screenMatchMode = PanelScreenMatchMode.MatchWidthOrHeight; ps.match = 1f; }
            else { ps.scaleMode = PanelScaleMode.ConstantPixelSize; ps.scale = 1; if (!Blind) ps.targetTexture = target; ps.clearColor = true; ps.colorClearValue = Color.black; }
            var go = new GameObject("UI " + n); go.SetActive(false); go.transform.SetParent(transform, false); var d = go.AddComponent<UIDocument>(); d.panelSettings = ps; go.SetActive(true); return (d, ps);
        }
        void Build()
        {
            root = doc.rootVisualElement; if (root == null) { Debug.LogWarning("UI: the document has no root; nothing will be shown"); return; } if (rebuilt == root) return; rebuilt = root; root.Clear(); root.Cls("ow"); root.pickingMode = PickingMode.Ignore;
            root.Add(layHud = El.Div("fill")); root.Add(layPhone = El.Div("fill")); root.Add(layMini = El.Div("fill")); root.Add(fade = El.Div("fill")); root.Add(layPages = El.Div("fill")); root.Add(layOver = El.Div("fill")); root.Add(layCounter = El.Div("fill safe")); BuildTouch(root);
            hud = new HudView(); layHud.Add(hud); layOver.Add(hud.Over); layCounter.Add(counter = new Counter()); counter.Set(1); counter.Big(false, true); counter.Show(false); fade.Fill(Color.black).Op(fadeA); phone = new PhoneView(phoneState) { Sound = Click }; phone.Show(false); layPhone.Add(phone); layMini.Show(false); Style(null);
        }
        void OnEnable()
        {
            Ev.RunStarted += OnRun; Ev.BeatStarted += OnBeat; Ev.PlayerDied += OnDied; Ev.Checkpoint += OnCheckpoint; Ev.VoteChanged += OnVote; Ev.EndingReached += OnEnding; Ev.FilmSpotDone += OnClip; Ev.MenuEntered += CloseAll; GameInput.LabelsChanged += Labels; Ev.BotGoal += OnGoal;
        }
        void OnDisable()
        {
            Ev.RunStarted -= OnRun; Ev.BeatStarted -= OnBeat; Ev.PlayerDied -= OnDied; Ev.Checkpoint -= OnCheckpoint; Ev.VoteChanged -= OnVote; Ev.EndingReached -= OnEnding; Ev.FilmSpotDone -= OnClip; Ev.MenuEntered -= CloseAll; GameInput.LabelsChanged -= Labels; Ev.BotGoal -= OnGoal; ListPage.Leaving = false;
        }
        void Start() { if (G.Layout != null) PhoneClock.Use(G.Layout.Steps.ConvertAll(s => (s.Id, s.Clock))); if (G.Settings != null) G.Settings.Changed += Style; if (Keyboard.current != null) { keyboard = Keyboard.current; keyboard.onTextInput += Typed; } Style(null); if (Walks) Walk(); }
        void OnDestroy() { if (G.Settings != null) G.Settings.Changed -= Style; if (keyboard != null) keyboard.onTextInput -= Typed; FreeTextures(); if (panel) Destroy(panel); GameInput.Resume("ui"); if (ReferenceEquals(G.UI, this)) G.UI = null; }

        /// <summary>Settings that change how the interface looks.</summary>
        void Style(string key)
        {
            if (key != null && key is not (Cfg.UiScale or Cfg.PlainFont or Cfg.CenterDot or Cfg.Grain or Cfg.ReduceFlicker)) return; if (root == null) return;
            root.Is("plain-font", On(Cfg.PlainFont)); float s = Val(Cfg.UiScale, 1f); hud.Scale(s); chat.MaxRows = WordRoom.Lines(6, s); crowd.MaxRows = WordRoom.Lines(4, s); counter.Zoom(s); phone.Zoom(Mathf.Min(s, 1.06f)); foreach (var p in stack) if (p is MainMenu m) { m.Calm = Calm; m.TextSize = s; }
        }

        // ---- pages
        T Push<T>(T p, Action closed = null) where T : Page
        {
            p.Sound = Click; p.Closed = () => { stack.Remove(p); closed?.Invoke(); }; stack.Add(p); layPages.Add(p); p.schedule.Execute(p.Shown); return p;
        }
        void Pop(Page p) { if (p != null && p.IsOpen) p.Close(); }
        void CloseAll() { for (int i = stack.Count - 1; i >= 0; i--) if (i < stack.Count) { var p = stack[i]; stack.RemoveAt(i); p.Closed = null; p.RemoveFromHierarchy(); } menu = null; pauseOpen = false; }

        static readonly Dictionary<string, string> sounds = new() { ["ui_move"] = "ui_hover", ["ui_ok"] = "ui_confirm", ["ui_adjust"] = "ui_slider", ["ui_no"] = "ui_deny", ["ui_key"] = "ui_type", ["phone_key"] = "phone_type", ["phone_nope"] = "ui_deny", ["paper_down"] = "paper_slide", ["menu_clap"] = "clap_one" };
        void Click(string s) => G.Audio?.Sfx(sounds.TryGetValue(s, out var n) ? n : s, null, .7f);

        // ---- input: arrows, d-pad, stick, shoulder buttons, letters. The mouse arrives through the elements themselves
        Keyboard keyboard; Vector2Int held; float repeat; readonly List<char> typed = new();
        void Typed(char c) { if (typed.Count < 32) typed.Add(c); }
        static bool Hit(ButtonControl b) => b != null && b.wasPressedThisFrame;
        Vector2Int Direction(bool stick)
        {
            var k = Keyboard.current; var g = Gamepad.current; int x = 0, y = 0;
            if (k != null) { if (k.rightArrowKey.isPressed) x++; if (k.leftArrowKey.isPressed) x--; if (k.downArrowKey.isPressed) y++; if (k.upArrowKey.isPressed) y--; if (stick && x == 0 && y == 0 && !(Top is EntryPage)) { if (k.dKey.isPressed) x++; if (k.aKey.isPressed) x--; if (k.sKey.isPressed) y++; if (k.wKey.isPressed) y--; } }
            if (g != null) { var d = g.dpad.ReadValue(); if (stick) { var s = g.leftStick.ReadValue(); if (s.magnitude > .55f && s.magnitude > d.magnitude) d = Mathf.Abs(s.x) > Mathf.Abs(s.y) ? new Vector2(Mathf.Sign(s.x), 0) : new Vector2(0, Mathf.Sign(s.y)); } if (d.x > .5f) x++; else if (d.x < -.5f) x--; if (d.y > .5f) y--; else if (d.y < -.5f) y++; }
            return y != 0 ? new Vector2Int(0, Math.Sign(y)) : new Vector2Int(Math.Sign(x), 0);
        }
        void Input(float dt)
        {
            if (GameInput.Rebinding) { typed.Clear(); return; }
            var p = Top; bool onPhone = p == null && phoneUp; Page to = p ?? (onPhone ? phone : null); var k = Keyboard.current; var g = Gamepad.current;
            bool pause = GameInput.PressedRaw(GameAction.Pause) || TakeBack, cancel = Hit(g?.buttonEast);
            if (WriteInput(pause, dt)) return;
            if (to is ChoiceView && pause) { Pause(true); typed.Clear(); return; } // the way out of a choice is the pause menu, which stops its clock
            if (pause || (cancel && to != null)) { if (to != null) { if (to.Cancel()) { if (onPhone && cancel) GameInput.Spend(GameAction.Crouch); typed.Clear(); return; } if (onPhone) { ClosePhone(); if (cancel) GameInput.Spend(GameAction.Crouch); return; } if (pause && CanPause && !(to is MainMenu or WarningPage)) Pause(true); } else if (pause && CanPause) Pause(true); typed.Clear(); return; }
            if (onPhone && phone.Settled && GameInput.PressedRaw(GameAction.Phone) && !GameInput.ByDpad(GameAction.Phone) && G.Player != null && G.Player.Locked) { ClosePhone(); return; } // while he sits still the player module does not listen to this key
            if (to == null) { typed.Clear(); return; }
            var dir = Direction(p != null && p.Modal); if (dir != held) { held = dir; repeat = .38f; if (dir != default) to.Nav(dir); } else if (dir != default && (repeat -= dt) <= 0) { repeat = .09f; to.Nav(dir); }
            bool space = Hit(k?.spaceKey) && to.Modal, enter = Hit(k?.enterKey) || Hit(k?.numpadEnterKey), e = to.Modal && Hit(k?.eKey) && !(to is EntryPage); if ((enter || space || e || Hit(g?.buttonSouth)) && !(to is EntryPage && (enter || space))) to.Submit();
            if (k != null && !(to is EntryPage)) for (int i = 0; i < 10; i++) if (k[(Key)((int)Key.Digit1 + i)].wasPressedThisFrame || k[(Key)((int)Key.Numpad0 + (i + 1) % 10)].wasPressedThisFrame) to.Digit((i + 1) % 10);
            foreach (char c in typed) to.Typed(c == '\r' ? '\n' : c); typed.Clear(); if (to is not EntryPage && Hit(k?.backspaceKey)) to.Typed('\b');
            if (to is EntryPage en && k != null && k.ctrlKey.isPressed && k.vKey.wasPressedThisFrame) en.Fill(GUIUtility.systemCopyBuffer);
            if (to is SettingsPage st) { if (Hit(g?.leftShoulder)) st.Turn(-1); if (Hit(g?.rightShoulder)) st.Turn(1); }
            if (g != null) { float s = -g.rightStick.ReadValue().y; if (Mathf.Abs(s) > .25f) { if (to is PhoneView ph) ph.Scroll(s * dt * 1100); else if (to is ChannelPage ch) ch.Scroll(s * dt * 1100); } }
        }
        bool CanPause => G.Game != null && !G.Game.InMenu && !G.Game.Busy && !(Top is DeathPage or CreditsPage or ViewsPage or SpeedCardPage);

        // ---- mouse pointer. The player module frees it for pause, menu, phone, webcam and minigames; pages do it for themselves
        bool pointerMine;
        void Pointer()
        {
            var p = Top; bool want = p != null && p.Modal && p.Pointer && !GameInput.UsingGamepad, player = G.Player == null ? G.Game == null || G.Game.InMenu : (G.Game != null && (G.Game.Paused || G.Game.InMenu)) || phoneUp || G.Player.View == ViewMode.Webcam || (G.Minigames != null && G.Minigames.Active);
            if (want) { pointerMine = true; if (UnityEngine.Cursor.lockState != CursorLockMode.None) UnityEngine.Cursor.lockState = CursorLockMode.None; if (!UnityEngine.Cursor.visible) UnityEngine.Cursor.visible = true; }
            else if (pointerMine) { pointerMine = false; if (!player) { UnityEngine.Cursor.lockState = CursorLockMode.Locked; UnityEngine.Cursor.visible = false; } }
            if (player && GameInput.UsingGamepad && UnityEngine.Cursor.visible) { UnityEngine.Cursor.visible = false; pointerHidden = true; } else if (pointerHidden && !GameInput.UsingGamepad) { pointerHidden = false; if (UnityEngine.Cursor.lockState == CursorLockMode.None) UnityEngine.Cursor.visible = true; }
        }
        bool pointerHidden, suspended;
        void Labels() { hud?.PromptDirty(); }
        /// <summary>The controller is gone. In the middle of a death or behind the black the game cannot stop: it does as soon as he could play again, unless he has taken up something else by then.</summary>
        void TickPad() { if (!GameInput.PadGone) { padTold = false; return; } if (padTold || !CanPause) return; padTold = true; if (!pauseOpen) Pause(true); Toast(T.S("ui_pad_lost"), 4f); } bool padTold;

        void Update()
        {
            if (root == null || doc.rootVisualElement != rebuilt) { Build(); if (root == null) return; }
            float dt = Time.deltaTime, udt = Time.unscaledDeltaTime; Input(udt);
            bool modal = Top != null && Top.Modal; if (modal != suspended) { suspended = modal; if (modal) GameInput.Suspend("ui"); else GameInput.Resume("ui"); } Pointer();
            TickPad(); TickFade(); TickPlay(dt, udt); TickMenu(udt); ListPage.Leaving = leaving; TickTouch(udt); for (int i = stack.Count - 1; i >= 0; i--) if (i < stack.Count) stack[i].Tick(udt);
            for (int i = 0; i < stack.Count; i++) stack[i].Is("covered", i < stack.Count - 1 && !(stack[i] is MainMenu)); counter.Tick(udt);
        }

        // ---- fade
        float fadeA = 1f, fadeFrom, fadeTo, fadeT, fadeLen; int fadeId; Color fadeColor = Color.black;
        public async Awaitable Fade(float toAlpha, float seconds, CancellationToken ct, Color? color = null)
        {
            int id = ++fadeId; fadeFrom = fadeA; fadeTo = Mathf.Clamp01(toAlpha); fadeT = 0; fadeLen = Mathf.Max(0, seconds); if (color.HasValue) fadeColor = color.Value; else if (fadeA < .01f || toAlpha > .5f) fadeColor = Color.black; if (fadeLen <= 0) { fadeA = fadeTo; ShowFade(); return; }
            ShowFade(); // what has just been laid under it must not be seen for a frame
            while (id == fadeId && fadeT < fadeLen) { if (ct.IsCancellationRequested) return; await Awaitable.NextFrameAsync(); if (this == null) return; }
        }
        void TickFade() { if (fadeT < fadeLen) { fadeT += Udt; fadeA = Mathf.Lerp(fadeFrom, fadeTo, Mathf.Clamp01(fadeT / fadeLen)); if (fadeT >= fadeLen) fadeA = fadeTo; ShowFade(); } }
        void ShowFade() { if (fade == null) return; fade.Show(fadeA > .001f); fade.Fill(fadeColor); fade.Op(fadeA); if (menu != null) layPages.Op(1 - fadeA); else layPages.Op(1); }
    }
}
