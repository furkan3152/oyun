#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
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
        /// <summary>And no scene is over before it has begun: a door that stayed locked, or a way round, once took the whole of Bellamy's Home and the rail of the gallery out of every night, and nothing failed.</summary>
        [UnityTest, Timeout(Limit)] public IEnumerator APlanEndsAsItMust([Values("morning", "redlight", "hand", "viral", "eight")] string plan)
        {
            string now = null; float since = 0f; var gone = new List<string>(); void On(string id) { float t = G.Game?.RunTime ?? 0f; if (now != null && t - since < 1.5f && Beats.Chapter(now) > 0) gone.Add($"{now} {t - since:0.0} s"); now = id; since = t; } Ev.BeatStarted += On;
            try { yield return Play(BotPlan.Of(plan).Ending, "-checkpoint", "c0.01", "-until", "menu", "-plan", plan); } finally { Ev.BeatStarted -= On; } Assert.IsEmpty(string.Join(", ", gone), "nobody has seen these");
        }
        /// <summary>The same nights as people play them: he runs and uses whatever lies about, he hides and wanders off, he turns his back, he goes home in the middle of every scene, he is caught in every scene.</summary>
        [UnityTest, Timeout(Limit)] public IEnumerator ClumsyPeopleGetHomeToo([Values("leaves", "caught", "runs,meddles", "hides,wanders,slow", "never,away", "first")] string habit) => Play(null, "-checkpoint", "c0.01", "-until", "menu", "-plan", "morning", "-seed", "11", "-habit", habit);
        [UnityTest, Timeout(Limit)] public IEnumerator HeDiesInEveryWayAndStillGetsHome() => Play(Endings.Morning, "-checkpoint", "c1.12", "-until", "menu", "-plan", "morning", "-die");
        /// <summary>The way behind the wall lies beside the road of the story: the bot is put there.</summary>
        [UnityTest, Timeout(3600000)] public IEnumerator TheSmallRoomBehindTheScreenLeadsBack() => Play(null, "-checkpoint", "c4.90_tape_inside", "-until", "c5.21", "-plan", "hand");
    }
}
#endif
