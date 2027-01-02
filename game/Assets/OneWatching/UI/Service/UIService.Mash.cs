// An impatient hand in the menus and in the night: -autoplay -walk first,mash -presses 400 -seed 3
// It is a gamepad that is plugged in, used without thinking and pulled out again, and a keyboard beside it. Nothing is called by name: the presses go the way the presses of a player go. Every now and then it has to find back to the menu, and the save has to be where it was.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using OneWatching.UI;
namespace OneWatching
{
    public sealed partial class UIService
    {
        Gamepad mashPad; Keyboard mashKeys; static bool mashing; static int mashQuits; readonly Dictionary<string, int> mashSeen = new();
        static readonly GamepadButton[] mashButtons = { GamepadButton.South, GamepadButton.South, GamepadButton.South, GamepadButton.East, GamepadButton.East, GamepadButton.DpadUp, GamepadButton.DpadDown, GamepadButton.DpadDown, GamepadButton.DpadLeft, GamepadButton.DpadRight, GamepadButton.Start, GamepadButton.LeftShoulder, GamepadButton.RightShoulder, GamepadButton.North, GamepadButton.West };
        static readonly Key[] mashKeyList = { Key.Enter, Key.Enter, Key.Space, Key.E, Key.Escape, Key.Escape, Key.DownArrow, Key.DownArrow, Key.UpArrow, Key.LeftArrow, Key.RightArrow, Key.Tab, Key.Digit1, Key.Digit2, Key.Digit3, Key.Q, Key.F, Key.R };
        void PlugIn(bool on) { if (on && mashPad == null) mashPad = InputSystem.AddDevice<Gamepad>("Impatient"); else if (!on && mashPad != null) { InputSystem.RemoveDevice(mashPad); mashPad = null; } }
        /// <summary>What must not be pressed in a test: nobody is called on the internet, and the program does not end.</summary>
        bool MashShy => Top is EntryPage && stack.Any(p => p is LobbyPage) || Top is StreamerPage s && Line(s, "ui_stream_on") is { } on && s.Current == on;
        async Awaitable WalkMash()
        {
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus; InputSystem.settings.updateMode = InputSettings.UpdateMode.ProcessEventsInDynamicUpdate; int n = (int)GameState.Args.Num("presses", 400), seed = (int)GameState.Args.Num("seed", 1); var dice = new System.Random(seed); var was = AllSettings(); mashing = true; mashKeys = Keyboard.current ?? InputSystem.AddDevice<Keyboard>(); int ends = 0, pulled = 0;
            try
            {
                for (int i = 1; i <= n; i++)
                {
                    walker.Alive("mash " + i); string on = Top?.GetType().Name ?? (G.Game.InMenu ? "nothing" : G.Game.Busy ? "black" : "mall"); mashSeen[on] = mashSeen.TryGetValue(on, out int c) ? c + 1 : 1; double d = dice.NextDouble();
                    if (d < .03) { bool had = mashPad != null && GameInput.UsingGamepad, free = CanPause; PlugIn(mashPad == null); await Frames(3); if (had && free && !G.Game.Busy) { Must(G.Game.Paused && pauseOpen, "the controller is gone and the night goes on"); pulled++; } }
                    else if (d < .05 && !G.Game.InMenu && G.Player is { Dead: false } && !G.Game.Busy) { Ev.PlayerDied?.Invoke("mannequin"); }
                    else if (mashPad != null && dice.Next(3) > 0)
                    {
                        var b = mashButtons[dice.Next(mashButtons.Length)]; if (MashShy) b = GamepadButton.East; else if (b == GamepadButton.East && G.Game.InMenu && dice.Next(3) > 0) b = GamepadButton.DpadDown; InputSystem.QueueStateEvent(mashPad, new GamepadState(b)); await Frames(1 + dice.Next(3)); if (mashPad != null) InputSystem.QueueStateEvent(mashPad, new GamepadState());
                    }
                    else { var k = mashKeyList[dice.Next(mashKeyList.Length)]; if (MashShy) k = Key.Escape; else if (k == Key.Escape && G.Game.InMenu && dice.Next(3) > 0) k = Key.DownArrow; InputSystem.QueueStateEvent(mashKeys, new KeyboardState(k)); await Frames(1 + dice.Next(3)); InputSystem.QueueStateEvent(mashKeys, new KeyboardState()); }
                    await Frames(1 + dice.Next(dice.Next(6) == 0 ? 60 : 4)); if (i % 50 == 0 || i == n) { await MashHome(i); ends++; if (i < n && dice.Next(4) > 0) await MashIn(dice); }
                }
            }
            finally { mashing = false; PlugIn(false); if (G.Settings != null) foreach (var k in Changed(was).ToList()) G.Settings.Set(k, was[k]); }
            Debug.Log($"WALK mashed {n} times from seed {seed}, {ends} times home, {mashQuits} times quit, {pulled} times stopped by a pulled controller; it was on " + string.Join(" ", mashSeen.OrderByDescending(x => x.Value).Select(x => x.Key + ":" + x.Value)));
            Must(mashSeen.Count > 6, "it has hardly seen anything");
        }
        /// <summary>Most of the trouble is in the night, not in the menu: he goes on, begins anew, or runs a chapter against the clock.</summary>
        async Awaitable MashIn(System.Random dice)
        {
            int way = dice.Next(4); if (way < 2 && G.Game.HasSave) { await Press("ui_menu_continue"); await Frames(4); if (Top is AgainPage a) { a.Focus(dice.Next(a.Items.Count)); a.Submit(); } }
            else if (way < 3) { await Press("ui_menu_new"); var p = await On<DifficultyPage>(); p.Focus(dice.Next(3)); p.Submit(); }
            else { await Press("ui_menu_modes"); await On<ModesPage>(); await Press("ui_mode_speedrun"); var p = await On<SpeedPage>(); for (int k = dice.Next(6); k > 0; k--) Line(p, "sr_part").Adjust(1); await Press("sr_go"); }
            await InTheMall(); await Frames(dice.Next(200));
        }
        /// <summary>Wherever it has got to: he can put everything down, stop, and is in the menu. What is saved can be gone on with.</summary>
        async Awaitable MashHome(int at)
        {
            InputSystem.QueueStateEvent(mashKeys, new KeyboardState()); if (mashPad != null) InputSystem.QueueStateEvent(mashPad, new GamepadState()); await Frames(3); await Until(() => { if (Top is DeathPage d) d.Cancel(); return !G.Game.Busy && !leaving; }, "the black to lift", 120f); // whoever stands on "save the picture" stays there as long as he likes
            for (float t = 0f; !(G.Game.InMenu && Top is MainMenu { Wiping: false }); t += Time.unscaledDeltaTime)
            {
                if (t > 120f) throw new NoWay($"no way back to the menu after press {at}; on the screen: {(Top == null ? "nothing" : Top.GetType().Name)}, busy {G.Game.Busy}, paused {G.Game.Paused}"); walker.Alive("home");
                if (G.Game.Busy || leaving) { if (Top is DeathPage d) d.Cancel(); await Frames(1); continue; }
                if (G.Game.InMenu) { if (Top is MainMenu { Wiping: true }) await Frames(2); else if (Top is WarningPage or null) throw new NoWay($"{(Top == null ? "nothing" : "the first page")} where the menu should be"); else { Top.Cancel(); await Frames(3); } continue; }
                if (pauseOpen || CanPause) { if (!pauseOpen) Pause(true); for (int k = 0; k < 5 && Top is not (PausePage or null); k++) { Top.Cancel(); await Frames(3); } if (Top is not PausePage) continue; Must(Time.timeScale == 0f, "the world goes on behind the pause"); await Press("ui_pause_menu"); await On<AskPage>(); await Press("ui_pause_menu"); await Until(() => G.Game.InMenu && !G.Game.Busy, "the menu", 90f); }
                else { Top?.Cancel(); await Frames(3); }
            }
            if (Top is MainMenu m && m.Asleep) m.Wake(); await Menu(); Must(!G.Game.Paused && !pauseOpen, "the menu thinks it is paused"); Must(Mathf.Approximately(Time.timeScale, (G.Game as GameState).BaseTimeScale), "time runs at " + Time.timeScale); Must(stack.Count == 1, $"{stack.Count} pages lie on each other in the menu"); Must(G.Net is not { Active: true }, "a room for two is still open");
            if (!G.Game.HasSave) return; string beat = (G.Game as GameState).SaveInfo(GameMode.Story).Beat; bool ended = G.Game.ChapterStarts.Count > 0; if (ended) return; await Press("ui_menu_continue"); await InTheMall(); Must(Beats.Short(G.Story.CurrentBeat) == Beats.Short(beat), $"the save stands at {beat}, the night goes on at {G.Story.CurrentBeat}"); Must(!GameInput.Suspended || Top is { Modal: true }, "his hands are still tied"); await BackToTheMenu();
        }
    }
}
