#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
namespace OneWatching.Tests
{
    /// <summary>One run of the bot with the words of the variable OW_BOT, several runs with a semicolon between them. For looking into one scene; left out of the normal test run.
    /// OW_BOT="-checkpoint c1.09 -until c1.11 -trace; -checkpoint c1.09 -until c1.11 -layout /tmp/other.json" and -testFilter OneWatching.Tests.OnDemandTests</summary>
    public class OnDemandTests
    {
        [UnityTest, Explicit, Timeout(7200000)]
        public IEnumerator Bot()
        {
            string words = Environment.GetEnvironmentVariable("OW_BOT"); if (string.IsNullOrWhiteSpace(words)) Assert.Ignore("OW_BOT is empty"); var wrong = new List<string>();
            foreach (var run in words.Split(';'))
            {
                yield return AutoplayTests.Begin(run.Split(' ', StringSplitOptions.RemoveEmptyEntries)); while (AutoplayBot.LastExit < 0) yield return null;
                if (AutoplayBot.LastExit != 0) wrong.Add(run.Trim() + ": " + AutoplayBot.LastReason); AutoplayTests.Tear(); yield return null;
            }
            Assert.IsEmpty(string.Join("\n", wrong));
        }
        /// <summary>Chapters 0 and 1 at the speed of the game, with as many pictures in a second as a slow, an ordinary and a fast machine shows. OW_BOT may name another piece of the night.</summary>
        [UnityTest, Explicit, Timeout(7200000)]
        public IEnumerator AtSoManyPictures([Values(20, 60, 144)] int inASecond)
        {
            string words = Environment.GetEnvironmentVariable("OW_BOT"); if (string.IsNullOrWhiteSpace(words)) words = "-checkpoint c0.01 -until c2.01";
            yield return AutoplayTests.Begin((words + " -speed 1").Split(' ', StringSplitOptions.RemoveEmptyEntries)); Time.captureDeltaTime = 1f / inASecond; float longest = 0f; int n = 0;
            try { while (AutoplayBot.LastExit < 0) { yield return null; if (n++ > 5) longest = Mathf.Max(longest, Time.deltaTime); } } finally { Time.captureDeltaTime = 0f; }
            Debug.Log($"PICTURES {inASecond}: {n} frames, longest {longest:0.0000} s"); Assert.LessOrEqual(longest, 1.01f / inASecond, "the frames were not as long as they should be"); AutoplayTests.End(null);
        }
    }
}
#endif
