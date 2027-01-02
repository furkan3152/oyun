#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.TestTools;
namespace OneWatching.Tests
{
    /// <summary>He leaves for the menu in the middle of something, comes back, and the evening is as it was. Another window comes to the front. Everything with the gamepad.</summary>
    public class LeavingTests
    {
        static bool Plays => G.Story is { CurrentBeat: not null } && !G.Game.InMenu && !G.Game.Busy;
        static IEnumerable<string> Pages() => ((IEnumerable)G.UI.GetType().GetField("stack", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic).GetValue(G.UI)).Cast<object>().Select(p => p.GetType().Name);
        static AutoplayBot Bot => Bootstrap.Root.GetComponentInChildren<AutoplayBot>();
        static IEnumerator Evening() { yield return RestartTests.Until("the evening begins", () => Plays && !G.Player.Locked, 240f); }

        /// <summary>Whatever he does when he leaves: nothing of it is in the menu, and the evening begins again as it began the first time. An exception on the way fails the test by itself.</summary>
        [UnityTest, Timeout(1800000)]
        public IEnumerator FromTheMiddleOfItToTheMenu([Values("curtain", "coming out", "carrying", "minigame", "phone", "video", "dying", "dead")] string doing)
        {
            yield return AutoplayTests.Begin(new[] { "-checkpoint", "c1.07", "-continue" }); yield return Evening(); var first = RestartTests.Inventory(); Bot.enabled = false; float left = 1.2f; string spoke = null; void Line(string id, float seconds) => spoke = id;
            switch (doing)
            {
                case "curtain": G.Player.HideIn("hide_fitting_3"); yield return new WaitForSeconds(1.5f); Assert.AreEqual("hide_fitting_3", G.Player.HidingIn); break;
                case "coming out": G.Player.HideIn("hide_fitting_3"); yield return new WaitForSeconds(1.5f); G.Player.LeaveHiding(); break;
                case "carrying": var box = GameObject.CreatePrimitive(PrimitiveType.Cube); box.transform.localScale = Vector3.one * .2f; box.AddComponent<Rigidbody>(); G.Player.Carry(box); yield return new WaitForSeconds(.5f); Assert.AreEqual(box, G.Player.Carried); break;
                case "minigame": Forget(G.Minigames.Play(MinigameKind.Breakers, new MinigameArgs(), CancellationToken.None)); yield return new WaitForSeconds(1f); Assert.IsTrue(G.Minigames.Active); break;
                case "phone": G.UI.OpenPhone(PhonePage.Messages); yield return new WaitForSeconds(1f); Assert.IsTrue(G.UI.PhoneOpen); break;
                case "video": G.UI.OpenPhone(PhonePage.Gallery); yield return new WaitForSeconds(1f); G.UI.GetType().GetMethod("Video", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic).Invoke(G.UI, new object[] { 1 }); yield return new WaitForSeconds(.3f); left = 12f; break;
                case "dying": G.Player.Die("mannequin"); for (int i = 0; i < 20; i++) yield return null; Assert.IsTrue(G.Game.Busy); break;
                case "dead": G.Player.Die("mannequin"); yield return RestartTests.Until("the picture of his death", () => Pages().Contains("DeathPage"), 90f); Assert.IsTrue(G.Game.Busy); break;
            }
            G.Game.QuitToMenu(); yield return RestartTests.Until("the menu", () => G.Game.InMenu && !G.Game.Busy); Ev.LineStarted += Line;
            try { yield return new WaitForSeconds(left); } finally { Ev.LineStarted -= Line; } // a leaf shuts, a voice goes on: whatever was still to come has come
            Assert.IsNull(spoke, "somebody goes on talking in the menu"); Assert.IsNull(G.Player.HidingIn); Assert.IsNull(G.Player.Carried); Assert.IsFalse(G.Player.Dead); Assert.IsFalse(G.Player.CameraTaken); Assert.IsFalse(G.Minigames.Active); Assert.IsFalse(G.UI.PhoneOpen); Assert.IsNull(G.Story.CurrentBeat);
            G.Game.Continue(); yield return RestartTests.Until("back from the menu", () => !G.Game.InMenu); yield return Evening(); Assert.IsEmpty(RestartTests.Differences(first, RestartTests.Inventory()), "left over after " + doing); AutoplayTests.Tear();
        }
        /// <summary>In every hiding place: while he looks out through what is painted before him, no leaf that closes behind him is drawn there; when he is out again it is. Walls and sight stay.</summary>
        [UnityTest, Timeout(1800000)]
        public IEnumerator NoLeafStandsBehindTheGap()
        {
            yield return AutoplayTests.Begin(new[] { "-checkpoint", "c1.07", "-continue" }); yield return Evening(); Bot.enabled = false; var bad = new List<string>(); int leaves = 0;
            foreach (var a in G.Layout.Hide.Values.ToList())
            {
                if (G.World.Door(a.Id) is not Component leaf) continue; leaves++; Renderer[] On() => leaf.GetComponentsInChildren<Renderer>().Where(r => r.enabled).ToArray(); int before = On().Length;
                G.Player.HideIn(a.Id); yield return new WaitForSeconds(2f); if (G.Player.HidingIn != a.Id) { bad.Add(a.Id + ": he is not in it"); continue; } if (On().Length > 0) bad.Add($"{a.Id}: {On()[0].name} is drawn behind the gap");
                G.Player.LeaveHiding(); yield return new WaitForSeconds(1f); if (On().Length != before) bad.Add($"{a.Id}: {before} parts before, {On().Length} after");
            }
            CollectionAssert.IsEmpty(bad); Assert.Greater(leaves, 0); AutoplayTests.Tear();
        }
        static async void Forget(Awaitable<MinigameResult> game) { try { await game; } catch (OperationCanceledException) { } }

        [UnityTest, Timeout(1800000)]
        public IEnumerator OutOfACutsceneToTheMenu()
        {
            yield return AutoplayTests.Begin(new[] { "-checkpoint", "c1.02", "-continue" });
            for (int round = 0; round < 2; round++)
            {
                yield return RestartTests.Until("a cutscene", () => Plays && G.Story.InCutscene, 400f); for (int i = 0; i < 20; i++) yield return null;
                G.Game.QuitToMenu(); yield return RestartTests.Until("the menu", () => G.Game.InMenu && !G.Game.Busy); yield return new WaitForSeconds(1.2f); Assert.IsFalse(G.Story.InCutscene); Assert.IsFalse(G.Player.Locked, "he is still held"); Assert.IsFalse(G.Player.CameraTaken); Assert.IsNull(G.Story.CurrentBeat);
                G.Game.Continue(); yield return RestartTests.Until("back from the menu", () => !G.Game.InMenu);
            }
            yield return Evening(); AutoplayTests.Tear();
        }

        /// <summary>The program runs on behind another window. When that window comes while the picture is black, the game has to rest as soon as he could play.</summary>
        [UnityTest, Timeout(1800000)]
        public IEnumerator AnotherWindowComesWhileThePictureIsBlack()
        {
            yield return AutoplayTests.Begin(new[] { "-checkpoint", "c1.07", "-continue" }); yield return Evening(); Bot.enabled = false; var words = GameState.Args.Str("checkpoint"); var game = (GameState)G.Game;
            GameState.UseArgs("-mute", "-checkpoint", words); // somebody plays, not the bot: for the bot the game never rests
            game.InFront(false); Assert.IsTrue(game.Paused, "it goes on behind the other window"); game.InFront(true); Assert.IsTrue(game.Paused, "only he may go on"); game.Paused = false; G.UI.ShowPause(false); yield return null; Assert.IsFalse(game.Paused);
            G.Player.Die("mannequin"); yield return null; Assert.IsTrue(game.Busy); game.InFront(false); Assert.IsFalse(game.Paused); for (float t = 0f; game.Busy; t += Time.unscaledDeltaTime) { Assert.Less(t, 120f, "he never wakes up"); yield return null; }
            yield return null; yield return null; Assert.IsTrue(game.Paused, "he wakes up and nobody is there"); game.InFront(true); AutoplayTests.Tear();
        }

        // ---- gamepad
        Gamepad pad; InputSettings.BackgroundBehavior behind; InputSettings.EditorInputBehaviorInPlayMode view;
        void Plug()
        {
            behind = InputSystem.settings.backgroundBehavior; view = InputSystem.settings.editorInputBehaviorInPlayMode; InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus; InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView; pad = InputSystem.AddDevice<Gamepad>();
        }
        [UnityTearDown] public IEnumerator Unplug()
        {
            if (pad != null) { InputSystem.RemoveDevice(pad); pad = null; InputSystem.RemoveDevice(InputSystem.AddDevice<Gamepad>()); /* a pad that is pulled out pauses the game as soon as he can play: that would be the game of the next test, and nobody would ever go on */ InputSystem.settings.backgroundBehavior = behind; InputSystem.settings.editorInputBehaviorInPlayMode = view; } GameInput.Resume("test"); AutoplayTests.Tear(); yield return null;
        }
        void Hold(params GamepadButton[] down) { var s = new GamepadState(); foreach (var b in down) s = s.WithButton(b); InputSystem.QueueStateEvent(pad, s); }
        IEnumerator Tap(GamepadButton b) { Hold(b); yield return null; yield return null; Hold(); yield return null; yield return null; }

        /// <summary>A puts a note away, A takes a note. One press must not do both.</summary>
        [UnityTest] public IEnumerator ThePressThatClosesAPageDoesNothingInTheRoom()
        {
            Plug(); yield return null; bool down = false; void Look() => down |= GameInput.Down(GameAction.Interact);
            Hold(GamepadButton.South); yield return null; yield return null; Assert.IsTrue(GameInput.HeldRaw(GameAction.Interact), "the pad does not arrive"); Assert.IsTrue(GameInput.Held(GameAction.Interact)); Hold(); yield return null; yield return null; GameInput.Tick(); Assert.IsFalse(GameInput.Held(GameAction.Interact));
            GameInput.Suspend("test"); yield return null; GameInput.Tick(); Hold(GamepadButton.South); yield return null; GameInput.Tick(); yield return null; GameInput.Tick(); GameInput.Resume("test"); for (int i = 0; i < 5; i++) { yield return null; Look(); } Assert.IsFalse(down, "the press that closed the page is a press in the room as well"); Assert.IsFalse(GameInput.Held(GameAction.Interact));
            Hold(); yield return null; Look(); yield return null; Look(); Assert.IsFalse(down); Hold(GamepadButton.South); for (int i = 0; i < 3; i++) { yield return null; Look(); } Assert.IsTrue(down, "the next press counts again");
        }

        /// <summary>The d-pad opens the phone and then moves about in it, up as well as down. B puts it away, and he does not crouch for it.</summary>
        [UnityTest, Timeout(1800000)] public IEnumerator ThePhoneWithTheGamepad()
        {
            yield return AutoplayTests.Begin(new[] { "-checkpoint", "c1.07", "-continue" }); yield return Evening(); Bot.enabled = false; GameInput.VirtualReset(); G.Player.AllowAbilities(); Plug(); yield return null; float crouch = G.Settings.Get(Cfg.ToggleCrouch, 0f); G.Settings.Set(Cfg.ToggleCrouch, 1f);
            try
            {
                yield return Tap(GamepadButton.DpadUp); Assert.IsTrue(G.UI.PhoneOpen, "up takes the phone out"); yield return new WaitForSeconds(2f); Assert.IsTrue(G.UI.PhoneOpen);
                yield return Tap(GamepadButton.DpadDown); yield return Tap(GamepadButton.DpadUp); yield return new WaitForSeconds(.2f); Assert.IsTrue(G.UI.PhoneOpen, "nobody can go up a line: up puts the phone away");
                yield return Tap(GamepadButton.East); yield return new WaitForSeconds(.5f); Assert.IsFalse(G.UI.PhoneOpen, "B puts it away"); Assert.IsFalse(GameInput.Held(GameAction.Crouch), "and he crouches for it"); Assert.IsFalse(G.Player.IsCrouching);
                yield return Tap(GamepadButton.East); yield return new WaitForSeconds(.3f); Assert.IsTrue(GameInput.Held(GameAction.Crouch), "B without the phone is still crouching"); yield return Tap(GamepadButton.East);
            }
            finally { G.Settings.Set(Cfg.ToggleCrouch, crouch); }
            AutoplayTests.Tear();
        }
    }
}
#endif
