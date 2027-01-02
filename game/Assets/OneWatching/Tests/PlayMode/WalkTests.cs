#if UNITY_EDITOR
using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;
namespace OneWatching.Tests
{
    /// <summary>From the first page to the menu again, line by line, as a hand would do it (UIService.Walk). What does not answer, changes nothing or leads nowhere is named in the message.</summary>
    public class WalkTests
    {
        [UnityTest, Timeout(1800000)] public IEnumerator EveryPageOfTheMenuAnswers() => AutoplayTests.Play(new[] { "-walk", "first,settings,pages" }, null);
        [UnityTest, Timeout(1800000)] public IEnumerator ANewNightAPauseAndBackToIt([Values("Viewer", "Creator", "Lost")] string level) => AutoplayTests.Play(new[] { "-walk", "first,story,continue", "-difficulty", level }, null);
        /// <summary>A chapter against the clock: its card, and then the menu. Before, the night went on after it without a clock and without another card.</summary>
        /// <summary>Keyboard and controller without thinking, the controller pulled out again and again, out of the night at any moment.</summary>
        [UnityTest, Timeout(1800000)] public IEnumerator AnImpatientHandBreaksNothing([Values("2", "3", "5")] string seed) => AutoplayTests.Play(new[] { "-walk", "first,mash", "-presses", "600", "-seed", seed }, null);
        [UnityTest, Timeout(3600000)] public IEnumerator APractisedChapterEndsWhereItBegan() => AutoplayTests.Play(new[] { "-walk", "first,practice", "-chapter", "2" }, null);
        [UnityTearDown] public IEnumerator Clean() { AutoplayTests.Tear(); yield return null; }
    }
}
#endif
