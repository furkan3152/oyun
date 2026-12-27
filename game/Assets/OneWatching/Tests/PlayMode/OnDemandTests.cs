#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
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
    }
}
#endif
