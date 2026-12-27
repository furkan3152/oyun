#if UNITY_EDITOR
using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;
namespace OneWatching.Tests
{
    /// <summary>The whole story, once for each of the five endings and once with every death in it. Each of them takes a good while, so they only run when somebody asks for them:
    /// -testFilter OneWatching.Tests.WholeNightTests, or one of them: -testFilter "OneWatching.Tests.WholeNightTests.APlanEndsAsItMust(\"hand\")". They need the large mall: OW_LAYOUT=&lt;file&gt; as long as it is not the plan of the game.</summary>
    [Explicit]
    public class WholeNightTests
    {
        const int Limit = 14400000;
        static IEnumerator Play(string wanted, params string[] words) => AutoplayTests.Play(words, wanted);
        [UnityTest, Timeout(Limit)] public IEnumerator APlanEndsAsItMust([Values("morning", "redlight", "hand", "viral", "eight")] string plan) => Play(BotPlan.Of(plan).Ending, "-checkpoint", "c0.01", "-until", "menu", "-plan", plan);
        [UnityTest, Timeout(Limit)] public IEnumerator HeDiesInEveryWayAndStillGetsHome() => Play(Endings.Morning, "-checkpoint", "c1.12", "-until", "menu", "-plan", "morning", "-die");
        /// <summary>The way behind the wall lies beside the road of the story: the bot is put there.</summary>
        [UnityTest, Timeout(3600000)] public IEnumerator TheSmallRoomBehindTheScreenLeadsBack() => Play(null, "-checkpoint", "c4.90_tape_inside", "-until", "c5.21", "-plan", "hand");
    }
}
#endif
