#if UNITY_EDITOR
using System.Collections;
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
            if (Bootstrap.Root) Object.DestroyImmediate(Bootstrap.Root); yield return null;
            G.Game = null; G.World = null; G.Player = null; G.Enemies = null; G.Audio = null; G.UI = null; G.Story = null; G.Net = null; G.Minigames = null; G.Modes = null; G.Settings = null;
            var args = new System.Collections.Generic.List<string> { "-autoplay", "-wipe", "-mute", "-speed", "4", "-shotdir", "Logs/autoplay", "-checkpoint", from }; if (until != null) { args.Add("-until"); args.Add(until); } args.AddRange(more);
            GameState.UseArgs(args.ToArray()); AutoplayBot.RunningInTests = true; AutoplayBot.LastExit = -1; AutoplayBot.LastReason = null; string ending = null; void OnEnd(string id) => ending = id; Ev.EndingReached += OnEnd;
            Bootstrap.Run();
            while (AutoplayBot.LastExit < 0) yield return null;
            Ev.EndingReached -= OnEnd; Assert.AreEqual(0, AutoplayBot.LastExit, AutoplayBot.LastReason); if (wanted != null) Assert.AreEqual(wanted, ending);
            G.Story?.Stop(); Object.DestroyImmediate(Bootstrap.Root); Time.timeScale = 1f; AudioListener.volume = 1f; AutoplayBot.RunningInTests = false; GameState.UseArgs();
        }
        [UnityTest, Timeout(3600000)] public IEnumerator ChapterZeroAndOnePlayThemselves() => Play("c0.01", "menu", null);
        [UnityTest, Timeout(1800000)] public IEnumerator EveryEveningCheckpointStartsOnItsOwn([Values("c1.07", "c1.09")] string from) => Play(from, from == "c1.07" ? "c1.09" : "c1.11", null);
        [UnityTest, Timeout(1800000)] public IEnumerator GoingHomeIsAnEnding() => Play("end.1_dinner", null, "end.1_dinner");
    }
}
#endif
