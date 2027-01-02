// The interface under two thumbs: which buttons are there, what a finger on a page does, and what makes room for the hands. Without a touch screen nothing in here runs.
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using OneWatching.UI;
using Scroller = OneWatching.UI.Scroller;
namespace OneWatching
{
    public sealed partial class UIService
    {
        TouchView glassView; TouchLayout glassLayout; bool touchOn, walked, insetsOn; int sceneAsks, namedNow; string namedFor; int namedDevice = -1; Vector4 insetsNow; bool TakeBack { get { if (glassView == null || !glassView.Backed) return false; glassView.Backed = false; return true; } }
        static bool HasGlass => Touchscreen.current != null || Tiers.Phone; // "-phone" shows the buttons on a computer too

        /// <summary>What the scene waits for, in the words the story uses for it.</summary>
        void OnGoal(BotGoal g) => sceneAsks = Asks(g.Kind, g.Id);
        public static int Asks(string kind, string id) => kind switch { "press" => string.IsNullOrEmpty(id) ? 0 : GameInput.TryParse(id, out var a) && a > GameAction.Look ? TouchOffers.Bit(a) : 0, "hold" or "answer" => TouchOffers.Bit(GameAction.Interact), "pose" => TouchOffers.Bit(GameAction.Pose), "crouch" => TouchOffers.Bit(GameAction.Crouch), "breathe" => TouchOffers.Bit(GameAction.Breathe), "minigame" when id == "hold_still" => TouchOffers.Bit(GameAction.Interact), /* a cabinet of the story, not a panel */ _ => 0 };
        int said; float saidUntil;
        /// <summary>A short message that names a key has its button, too, and a while longer than the words are there.</summary>
        void Says(string text, float seconds)
        {
            said = 0; if (string.IsNullOrEmpty(text) || text.IndexOf('[') < 0) return; saidUntil = Time.unscaledTime + seconds + 10f;
            foreach (var p in PromptText.Parse(text, keyName)) if (p.Key && GameInput.ByLabel(p.Text, out var a) && a > GameAction.Look) said |= TouchOffers.Bit(a);
        }
        /// <summary>Somebody rings or has asked something, or a recording runs: that is answered with the button, too.</summary>
        int Waits => ring is { Rings: true } ? TouchOffers.Bit(GameAction.Interact) | TouchOffers.Bit(GameAction.Phone) : askShown?.panel != null || stopShown?.panel != null ? TouchOffers.Bit(GameAction.Interact) : 0;
        int Named() { if (promptRaw == namedFor && namedDevice == GameInput.Device) return namedNow; namedFor = promptRaw; namedDevice = GameInput.Device; namedNow = 0; foreach (var p in string.IsNullOrEmpty(promptRaw) ? new List<PromptText.Part>() : PromptText.Parse(promptRaw, keyName)) if (p.Key && GameInput.ByLabel(p.Text, out var a) && a > GameAction.Look) namedNow |= TouchOffers.Bit(a); return namedNow; }

        void BuildTouch(VisualElement at)
        {
            at.Add(glassView = new TouchView()); touchOn = insetsOn = false; insetsNow = default; root.RegisterCallback<PointerDownEvent>(FingerDown, TrickleDown.TrickleDown); root.RegisterCallback<PointerMoveEvent>(FingerMoves, TrickleDown.TrickleDown); root.RegisterCallback<PointerUpEvent>(FingerUp, TrickleDown.TrickleDown); root.RegisterCallback<PointerUpEvent>(FingerBeside); root.RegisterCallback<PointerCancelEvent>(_ => { finger = -1; UI.Page.Dragged = true; }, TrickleDown.TrickleDown);
        }

        void TickTouch(float udt)
        {
            if (glassView == null || !HasGlass) return; bool on = GameInput.UsingTouch; var g = TouchGlass.Now; Insets(g.Insets); var p = G.Player; bool mini = G.Minigames != null && G.Minigames.Active, play = Playing && Top == null && writing == null && !(G.Game?.Paused ?? false) && fake == null;
            bool cut = G.Story != null && G.Story.InCutscene, bound = p != null && p.Locked && !mini && !phoneUp; if (fadeA > .97f && !hud.SkipOn) play &= cut;
            var s = new TouchScene { Play = play, Cutscene = cut || bound, Skip = hud.SkipOn, Phone = phoneUp, Hiding = p?.HidingIn != null, Posing = p is { IsPosing: true }, Panel = mini, Coop = G.Net is { Active: true, PartnerConnected: true } && Playing, Filming = p is { IsFilming: true }, Player = TouchOffers.Player, PanelOffers = TouchOffers.Panel, Scene = sceneAsks | TouchOffers.Scene, Named = mini ? 0 : Named() | Waits | (Time.unscaledTime < saidUntil ? said : 0) };
            int buttons = !on ? 0 : writing != null && Top == null && (Waits & TouchOffers.Bit(GameAction.Interact)) != 0 ? TouchOffers.Bit(GameAction.Interact) : TouchRules.Buttons(s); /* while he writes the whole glass is letters, only her question has a button */ var taste = TouchTaste.Of(G.Settings); taste.Left &= !phoneUp; /* his phone lies where the buttons would be */ var l = glassLayout = TouchLayout.Of(g, taste, buttons, TouchOffers.StaysPut && s.Hiding && !phoneUp);
            var plan = GameInput.Glass; l.Fill(plan, g, s.Hiding); if (phoneUp) { float from = g.ToScreen(new Vector2(PhoneFrame.Right(l.Width) + 20f, 0f)).x; plan.Stick = Rect.MinMaxRect(from, 0f, Mathf.Max(plan.Stick.xMax, from + g.W * .24f), plan.Stick.yMax); } /* the phone lies where his left thumb walks: it walks beside it */ plan.Closed = !play; plan.Points = play && !phoneUp && (mini ? TouchOffers.PanelPoints : TouchOffers.DeskPoints); plan.Taps = TouchRules.Taps(s, buttons); plan.Taken = taken ??= Picks;
            if (on != touchOn) { touchOn = on; root.Is("touch", on); hud.Touch(on); if (!on) { glassView.Nothing(); glassView.Back(false, null, 1f); Rooms(null, g); } } root.Is("touch-small", on && g.UnitsPerMm > 12f); if (!on) return;
            walked |= GameInput.Hands.Move != Vector2.zero; int asked = mini ? 0 : s.Named | s.Scene; glassView.Tick(l, g, asked, Val(Cfg.TouchAlpha, .7f), udt, s.Filming, p?.LungAir ?? 1f, play && !walked && !s.Cutscene && !mini && !phoneUp); Rooms(l, g);
            bool leave = Top is { Modal: true } and not (MainMenu or WarningPage or DeathPage or ViewsPage or CreditsPage { OfEnding: true }) || writing != null; glassView.Back(leave, l, udt); if (!leave) glassView.Backed = false; Thumbs(Top != null ? Top : phoneUp ? phone : null, g); Glide(udt);
        }
        Func<Vector2, bool> taken; bool Picks(Vector2 at)
        {
            if (root?.panel == null || G.Minigames is { Active: true } && !phoneUp) return false; var e = root.panel.Pick(RuntimePanelUtils.ScreenToPanel(root.panel, new Vector2(at.x, Screen.height - at.y))); if (e == null || e == root) return false; for (var u = e; u != null; u = u.parent) { if (u == root) return true; if (u.ClassListContains("mini-area")) return false; /* a picture of the story: the hands go on under it */ } return false;
        }

        // ---- room for the hands
        readonly List<VisualElement> safes = new();
        /// <summary>The notch and the round corners take the same from both sides, so that the middle stays the middle.</summary>
        void Insets(Vector4 v)
        {
            if (v == insetsNow && insetsOn == (v != default)) return; insetsNow = v; insetsOn = v != default; safes.Clear(); root.Query(className: "safe").ToList(safes); float w = ScreenShape.WidthInReference(Screen.width, Screen.height), side = Mathf.Max(v.x, v.z);
            foreach (var e in safes) { if (insetsOn) { e.style.width = Mathf.Min(2360f, w - 2f * side); e.style.top = v.y; } else { e.style.width = StyleKeyword.Null; e.style.top = StyleKeyword.Null; } }
        }
        VisualElement chatBox, tasksBox, timeBox; float roomSide = -1f, roomRight = -1f, roomChat = -1f; bool roomPhone;
        void Rooms(TouchLayout l, in TouchGlass g)
        {
            subsBox ??= hud.Over.Q(null, "subs"); chatBox ??= hud.Q(null, "chat"); tasksBox ??= hud.Q(null, "tasks"); timeBox ??= hud.Q(null, "run");
            if (l == null) { hud.Thumbs = 0f; roomSide = roomRight = roomChat = -1f; if (!phoneUp) { subsBox.style.left = StyleKeyword.Null; subsBox.style.right = StyleKeyword.Null; } chatBox.style.bottom = StyleKeyword.Null; tasksBox.style.right = StyleKeyword.Null; timeBox.style.right = StyleKeyword.Null; return; }
            // the captions do not jump when a button comes or goes: they keep to the widest place they have needed in this minute
            float side = Mathf.Round(Mathf.Max(l.Side, roomKeep = Mathf.Max(l.Side, roomKeep - Time.unscaledDeltaTime * 6f))); hud.Thumbs = side; bool left = On(Cfg.TouchLeft) && !phoneUp; float inset = Mathf.Max(insetsNow.x, insetsNow.z), extra = (ScreenShape.WidthInReference(g.W, g.H) - hud.SafeWidth) / 2f;
            if (phoneUp) { subsBox.style.right = side; if (promptBox != null) promptBox.style.right = Mathf.Max(0f, side - extra); roomSide = -1f; } else if (side != roomSide || roomPhone) { roomSide = side; subsBox.style.left = subsBox.style.right = side; } roomPhone = phoneUp;
            float right = left ? 60f : Mathf.Max(60f, l.Column - extra), chat = Mathf.Clamp(left ? l.Full : 33f * g.UnitsPerMm + insetsNow.w, 142f, 760f); if (right != roomRight) { roomRight = right; tasksBox.style.right = timeBox.style.right = right; } if (chat != roomChat) { roomChat = chat; chatBox.style.bottom = chat; }
        }
        float roomKeep;

        // ---- a finger on a page: it chooses what it lets go of, moves long lists, and slides values
        int finger = -1; Vector2 fingerFrom, fingerLast; float fingerAt, speed, stepped; bool fingerSide; Scroller scrolls, glides; VisualElement tabs; Page fingerPage; Item fingerItem; static float Slip => 2.4f * TouchGlass.Now.UnitsPerMm;
        void FingerDown(PointerDownEvent e)
        {
            UI.Page.Dragged = false; if (e.pointerType != UnityEngine.UIElements.PointerType.touch) return; finger = e.pointerId; fingerFrom = fingerLast = e.position; fingerAt = Time.unscaledTime; speed = stepped = 0f; fingerSide = false; scrolls = glides = null; tabs = null; fingerItem = null; fingerPage = Top ?? (phoneUp ? phone : null);
            for (var u = e.target as VisualElement; u != null; u = u.parent) { scrolls ??= u as Scroller; if (tabs == null && u.ClassListContains("cam-side")) tabs = u; if (fingerItem == null && fingerPage != null) foreach (var i in fingerPage.Items) if (i.El == u) { fingerItem = i; break; } }
        }
        void FingerMoves(PointerMoveEvent e)
        {
            if (e.pointerId != finger || root.panel.GetCapturingElement(e.pointerId) != null) return; Vector2 at = e.position, all = at - fingerFrom, by = at - fingerLast; fingerLast = at;
            if (!UI.Page.Dragged)
            {
                if (all.magnitude < Slip) return; bool across = Mathf.Abs(all.x) > Mathf.Abs(all.y); if (across && fingerItem?.Adjust != null && fingerItem.Enabled) fingerSide = true; else if (scrolls is not { Max: > 1f } && tabs == null) return; UI.Page.Dragged = true; by = Vector2.zero;
            }
            if (fingerSide) { float step = 2.6f * TouchGlass.Now.UnitsPerMm; stepped += by.x; while (Mathf.Abs(stepped) >= step) { int d = stepped > 0f ? 1 : -1; stepped -= d * step; if (fingerPage is { IsOpen: true } && fingerItem.Adjust(d)) Click("ui_adjust"); } return; }
            if (scrolls != null) { scrolls.By(-by.y / scrolls.Size); speed = Mathf.Lerp(speed, -by.y / Mathf.Max(.004f, Time.unscaledDeltaTime), .4f); if (fingerPage is ChannelPage c) c.Scroll(0f); } else if (tabs != null) Shift(tabs, by.y);
        }
        void FingerUp(PointerUpEvent e) { if (e.pointerId != finger) return; if (scrolls != null && UI.Page.Dragged && !fingerSide) glides = scrolls; }
        /// <summary>Nothing was hit: the nearest thing within half a fingertip is what he meant. Where there is nothing to choose, a tap goes on.</summary>
        void FingerBeside(PointerUpEvent e)
        {
            if (e.pointerId != finger) return; finger = -1; var p = fingerPage; if (UI.Page.Dragged || p == null || !p.IsOpen || p != Top && p != phone) return; if (p.Items.Count == 0) { if (p.Modal) p.Submit(); return; }
            Vector2 at = e.position; Item best = null; float near = 5f * TouchGlass.Now.UnitsPerMm; foreach (var i in p.Items) { if (!i.Visible || i.Submit == null) continue; var r = i.Rect; if (!(r.width > 0f) || !Drawn(i.El)) continue; float d = Vector2.Distance(at, new Vector2(Mathf.Clamp(at.x, r.xMin, r.xMax), Mathf.Clamp(at.y, r.yMin, r.yMax))); if (d < near) { near = d; best = i; } } if (best != null) p.Tap(best);
        }
        static bool Drawn(VisualElement e) { for (; e != null; e = e.parent) if (e.resolvedStyle.display == DisplayStyle.None) return false; return true; }
        void Glide(float udt) { if (glides == null) return; glides.By(speed * udt / glides.Size); speed *= Mathf.Exp(-udt * 4.5f); if (Mathf.Abs(speed) < 20f || glides.panel == null) glides = null; }
        /// <summary>The column of tabs is longer than a small screen: it moves under the thumb.</summary>
        float tabsAt; void Shift(VisualElement column, float by)
        {
            float high = 0f, now = 0f; foreach (var c in column.Children()) { high = Mathf.Max(high, c.layout.yMax); now = c.style.translate.value.y.value; } float to = Mathf.Clamp(now + by, Mathf.Min(0f, column.contentRect.height - high), 0f); tabsAt = to; foreach (var c in column.Children()) c.Move(0f, to);
        }

        // ---- rows a thumb can hit
        Page rowsOf; float rowsMm; readonly HashSet<VisualElement> rowsDone = new();
        void Thumbs(Page p, in TouchGlass g)
        {
            if (p == null) { rowsOf = null; return; } float mm = g.UnitsPerMm; if (p != rowsOf || mm != rowsMm) { rowsOf = p; rowsMm = mm; rowsDone.Clear(); tabsAt = 0f; } if (rowsDone.Count > 400) rowsDone.Clear(); if (p is MainMenu) return; // its lines are painted on a board
            foreach (var i in p.Items)
            {
                var e = i.El; if (e == null || rowsDone.Contains(e) || !(e.layout.height > 0f)) continue; rowsDone.Add(e); if (tabsAt != 0f && i.Group == "tab") e.Move(0f, tabsAt); if (i.Area != null || e.resolvedStyle.position == Position.Absolute) continue; float size = e.worldBound.height / e.layout.height, need = TouchLayout.LeastMm * mm / Mathf.Max(.2f, size); if (e.layout.height >= need) continue;
                e.style.minHeight = need; e.style.flexShrink = 0f; if (e.resolvedStyle.flexDirection == FlexDirection.Row) e.style.alignItems = Align.Center; else e.style.justifyContent = Justify.Center; if (e.layout.width < need) e.style.minWidth = need;
            }
        }
    }
}
