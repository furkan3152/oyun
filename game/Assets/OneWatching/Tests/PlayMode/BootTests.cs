#if UNITY_EDITOR
using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
namespace OneWatching.Tests
{
    /// <summary>Starts the real game from nothing. Any error in the log fails the test.</summary>
    public class BootTests
    {
        static IEnumerator Fresh(params string[] args)
        {
            if (Bootstrap.Root) Object.Destroy(Bootstrap.Root); yield return null; Time.timeScale = 1f; AudioListener.pause = false;
            G.Game = null; G.World = null; G.Player = null; G.Enemies = null; G.Audio = null; G.UI = null; G.Story = null; G.Minigames = null; G.Modes = null; G.Settings = null; G.Layout = null; G.Lines = null;
            AutoplayBot.RunningInTests = true; AutoplayBot.LastExit = -1; AutoplayBot.LastReason = null; GameState.UseArgs(args); Bootstrap.Run();
        }
        [UnityTearDown] public IEnumerator Clean() { if (Bootstrap.Root) Object.Destroy(Bootstrap.Root); GameState.UseArgs(); AutoplayBot.RunningInTests = false; Time.timeScale = 1f; AudioListener.pause = false; yield return null; }

        [UnityTest, Timeout(600000)]
        public IEnumerator EveryServiceIsThere()
        {
            yield return Fresh("-profile", "test", "-wipe"); for (int i = 0; i < 10; i++) yield return null;
            Assert.IsNotNull(G.Layout, "layout"); Assert.IsNotNull(G.Lines, "lines"); Assert.IsNotNull(G.Settings, "settings"); Assert.IsNotNull(G.Game, "game"); Assert.IsNotNull(G.World, "world"); Assert.IsNotNull(G.Player, "player"); Assert.IsNotNull(G.Enemies, "enemies"); Assert.IsNotNull(G.Audio, "audio"); Assert.IsNotNull(G.UI, "ui"); Assert.IsNotNull(G.Story, "story"); Assert.IsNotNull(G.Minigames, "minigames"); Assert.IsNotNull(G.Modes, "modes");
            Assert.IsNotNull(Object.FindAnyObjectByType<Camera>(), "a camera"); Assert.IsTrue(G.Game.InMenu);
        }
    }
}
#endif
