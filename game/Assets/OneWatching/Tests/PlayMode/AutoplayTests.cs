#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
namespace OneWatching.Tests
{
    /// <summary>The bot plays the real game with every module that is installed. Pictures of the beats land in Logs/autoplay.</summary>
    public class AutoplayTests
    {
        static IEnumerator Play(string from, string until, string wanted, params string[] more)
        {
            var words = new List<string> { "-checkpoint", from }; if (until != null) { words.Add("-until"); words.Add(until); } words.AddRange(more); return Play(words, wanted);
        }
        internal static IEnumerator Play(IReadOnlyCollection<string> words, string wanted) { yield return Begin(words); while (AutoplayBot.LastExit < 0) yield return null; End(wanted); }
        /// <summary>Starts the bot with a game made from nothing. With OW_LAYOUT=file every run is played in that mall instead of the one in StreamingAssets.</summary>
        internal static IEnumerator Begin(IReadOnlyCollection<string> words)
        {
            Tear(); yield return null; foreach (var scene in new[] { GameState.BootScene, GameState.MallScene }) Assert.IsTrue(Application.CanStreamedLevelBeLoaded(scene), $"scene {scene} is missing in the build settings; run OneWatching/Set Up Project first"); // without them the game stays in the scene of the test and nothing is ever unloaded
            var args = new List<string> { "-autoplay", "-wipe", "-mute", "-shotdir", "Logs/autoplay" }; if (!words.Contains("-speed")) { args.Add("-speed"); args.Add("4"); } if (Environment.GetEnvironmentVariable("OW_LAYOUT") is { Length: > 0 } mall && !words.Contains("-layout")) { args.Add("-layout"); args.Add(mall); } args.AddRange(words);
            GameState.UseArgs(args.ToArray()); AutoplayBot.RunningInTests = true; AutoplayBot.LastExit = -1; AutoplayBot.LastReason = null; ending = null; Ev.EndingReached += OnEnd;
            Application.SetStackTraceLogType(LogType.Log, StackTraceLogType.None); // the bot's diary is long enough without them
            Bootstrap.Run();
        }
        /// <summary>The bot has said why it stopped; the game goes.</summary>
        internal static void End(string wanted) { int exit = AutoplayBot.LastExit; string why = AutoplayBot.LastReason, end = ending; Tear(); Assert.AreEqual(0, exit, why); if (wanted != null) Assert.AreEqual(wanted, end); }
        static string ending; static void OnEnd(string id) => ending = id;
        /// <summary>No service is left, whatever state it was in.</summary>
        internal static void Tear()
        {
            // a pad that was pulled out pauses the game as soon as he can play: that would be the game of the next test, and nobody would ever go on
            if (GameInput.PadGone) UnityEngine.InputSystem.InputSystem.RemoveDevice(UnityEngine.InputSystem.InputSystem.AddDevice<UnityEngine.InputSystem.Gamepad>());
            Ev.EndingReached -= OnEnd; G.Story?.Stop(); if (Bootstrap.Root) UnityEngine.Object.DestroyImmediate(Bootstrap.Root); G.Game = null; G.World = null; G.Player = null; G.Enemies = null; G.Audio = null; G.UI = null; G.Story = null; G.Net = null; G.Minigames = null; G.Modes = null; G.Things = null; G.Settings = null; G.Layout = null; G.Lines = null;
            Application.SetStackTraceLogType(LogType.Log, StackTraceLogType.ScriptOnly); Time.timeScale = 1f; AudioListener.volume = 1f; AudioListener.pause = false; AutoplayBot.RunningInTests = false; GameState.UseArgs();
        }
        [UnityTearDown] public IEnumerator Clean() { Tear(); yield return null; }
        [UnityTest, Timeout(3600000)] public IEnumerator ChapterZeroAndOnePlayThemselves() => Play("c0.01", "c2.01", null);
        [UnityTest, Timeout(1800000)] public IEnumerator EveryEveningCheckpointStartsOnItsOwn([Values("c1.07", "c1.09")] string from) => Play(from, from == "c1.07" ? "c1.09" : "c1.11", null);
        /// <summary>By day the way out belongs to the story (push twice, and he goes home). It must not be a door he opens and walks through into the street.</summary>
        [UnityTest, Timeout(1800000)] public IEnumerator TheWayOutIsNoOrdinaryDoorByDay()
        {
            yield return Begin(new[] { "-checkpoint", "c1.01" }); while (AutoplayBot.LastExit < 0 && (G.Story?.CurrentBeat == null || G.Game.Busy)) yield return null; Assert.AreEqual(-1, AutoplayBot.LastExit, AutoplayBot.LastReason); yield return null;
            var door = G.World.Door("d_main"); Assert.IsNotNull(door); Assert.IsTrue(door.Locked, "he can walk out of the mall in " + G.Story.CurrentBeat); Assert.IsFalse(Interactables.All.Any(i => i.Id == "d_main" && i.Enabled), "it asks to be opened"); Tear();
        }
        /// <summary>The story goes on upstairs while he is behind the curtain of the fitting room: he comes out by himself and does not creep behind the next one on his way.</summary>
        [UnityTest, Timeout(1800000)] public IEnumerator TheBotFindsOutOfTheFittingRoom()
        {
            string asked = null; void Goal(BotGoal g) => asked = g.Id; Ev.BotGoal += Goal; try { yield return Begin(new[] { "-checkpoint", "c1.03" }); while (AutoplayBot.LastExit < 0 && asked != "sit_burger") yield return null; } finally { Ev.BotGoal -= Goal; } Assert.AreEqual(-1, AutoplayBot.LastExit, AutoplayBot.LastReason); // a chair on the upper floor, and the story waits for him
            G.Player.HideIn("hide_fitting_3"); yield return null; Assert.AreEqual("hide_fitting_3", G.Player.HidingIn); string room = G.World.RoomAt(G.Player.Transform.position); Assert.AreEqual("fitting", room);
            int entered = 0; void Count(string id) { if (id != null) entered++; } Ev.HideChanged += Count; try { for (float t = 0f; t < 40f && AutoplayBot.LastExit < 0 && G.World.RoomAt(G.Player.Transform.position) == room; t += Time.deltaTime) yield return null; } finally { Ev.HideChanged -= Count; }
            Assert.AreEqual(0, entered, "he has crept behind a curtain on his way"); Assert.IsNull(G.Player.HidingIn, "he stays behind the curtain"); Assert.AreNotEqual(room, G.World.RoomAt(G.Player.Transform.position), "he does not find out"); Tear();
        }
        [UnityTest, Timeout(1800000)] public IEnumerator SupperLeadsBackToTheDoors() => Play("c1.07b_supper", "c1.08", null);
    }
}
#endif
