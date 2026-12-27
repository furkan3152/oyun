#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
namespace OneWatching.Tests
{
    /// <summary>What must not survive: a run that was left for the menu, and a game whose services are gone. The services live as long as the program, so whatever one run leaves in them is there in the next one.</summary>
    public class RestartTests
    {
        const BindingFlags Any = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
        /// <summary>Everything of the game that other things sign up with, and who has.</summary>
        internal static SortedDictionary<string, int> Inventory()
        {
            var have = new SortedDictionary<string, int>(StringComparer.Ordinal); void Count(string what) => have[what] = have.GetValueOrDefault(what) + 1;
            foreach (var type in new[] { typeof(Ev), typeof(GameInput), typeof(FuelTrail), typeof(ChalkMarks) }) foreach (var f in type.GetFields(Any)) if (typeof(Delegate).IsAssignableFrom(f.FieldType) && f.GetValue(null) is Delegate d) foreach (var l in d.GetInvocationList()) Count($"{type.Name}.{f.Name} <- {l.Method.DeclaringType?.Name}.{l.Method.Name}");
            foreach (var i in Interactables.All) Count($"use {i.GetType().Name}" + (i is UnityEngine.Object o && !o ? " (gone)" : "")); foreach (var s in FilmSpots.All) Count("film " + s.Id); if (GameInput.Suspended) Count("the keys are off");
            foreach (var g in Resources.FindObjectsOfTypeAll<Camera>()) if (g.gameObject.scene.IsValid() && g.isActiveAndEnabled) Count("camera " + g.name); foreach (var a in Resources.FindObjectsOfTypeAll<AudioListener>()) if (a.gameObject.scene.IsValid() && a.isActiveAndEnabled) Count("ears " + a.name);
            if (Bootstrap.Root) foreach (Transform t in Bootstrap.Root.transform) Count("service " + t.name); if (G.Player is { } p) { if (p.Locked) Count("he cannot move"); if (p.CameraTaken) Count("the camera is taken"); if (p.HidingIn != null) Count("he hides"); if (p.Held != null) Count("he holds " + p.Held); }
            return have;
        }
        internal static string Differences(SortedDictionary<string, int> was, SortedDictionary<string, int> now) => string.Join("\n", was.Keys.Union(now.Keys).Where(k => was.GetValueOrDefault(k) != now.GetValueOrDefault(k)).Select(k => $"{k}: {was.GetValueOrDefault(k)} -> {now.GetValueOrDefault(k)}"));

        /// <summary>Plays until the scene wants him to hide and he is in there. Fails when the bot gives up first.</summary>
        static IEnumerator IntoHiding()
        {
            while (AutoplayBot.LastExit < 0 && G.Player?.HidingIn == null) yield return null; Assert.AreEqual(-1, AutoplayBot.LastExit, AutoplayBot.LastReason);
        }
        internal static IEnumerator Until(string what, Func<bool> then, float seconds = 60f) { for (float t = 0; !then(); t += Time.unscaledDeltaTime) { Assert.Less(t, seconds, what); Assert.AreEqual(-1, AutoplayBot.LastExit, AutoplayBot.LastReason); yield return null; } }

        [UnityTest, Timeout(1800000)]
        public IEnumerator ToTheMenuAndBackTwice()
        {
            yield return AutoplayTests.Begin(new[] { "-checkpoint", "c1.07", "-until", "c1.08", "-continue" }); SortedDictionary<string, int> first = null;
            for (int round = 0; round < 3; round++)
            {
                // the same moment of the same scene every time: black is gone, the scene has begun, he may walk
                yield return Until("the evening begins", () => G.Story is { CurrentBeat: not null } && !G.Game.InMenu && !G.Game.Busy && !G.Player.Locked, 240f); var now = Inventory(); if (first == null) first = now; else Assert.IsEmpty(Differences(first, now), $"left over in round {round + 1}");
                yield return IntoHiding(); if (round == 2) break; // out of a hiding place, with a key held down, in the middle of a goal: the untidiest moment to leave
                G.Game.QuitToMenu(); yield return Until("the menu", () => G.Game.InMenu && !G.Game.Busy); Assert.IsNull(G.Player.HidingIn); Assert.IsNull(G.Story.CurrentBeat, "the story goes on behind the menu"); Assert.IsFalse(Interactables.All.Any(i => i.GetType().Name == "StorySpot"), "things of the scene are still offered in the menu"); Assert.IsTrue(G.Game.HasSave); for (int i = 0; i < 30; i++) yield return null;
                G.Game.Continue(); yield return Until("back from the menu", () => !G.Game.InMenu);
            }
            while (AutoplayBot.LastExit < 0) yield return null; AutoplayTests.End(null);
        }

        [UnityTest, Timeout(1800000)]
        public IEnumerator NothingHoldsOnToAGameThatIsGone()
        {
            AutoplayTests.Tear(); yield return null; yield return null; var before = Inventory(); // keepers that live as long as the program and belong to no game (StainKeeper, DannyHand)
            for (int round = 0; round < 2; round++)
            {
                yield return AutoplayTests.Begin(new[] { "-checkpoint", "c1.07", "-until", "c1.08" }); yield return IntoHiding(); // the second time the places of the first game would be offered as well
                AutoplayTests.Tear(); yield return null; yield return null; var left = Inventory(); foreach (var k in left.Keys.Where(k => k.StartsWith("camera ") || k.StartsWith("ears ") || before.TryGetValue(k, out int n) && n == left[k]).ToList()) left.Remove(k); Assert.IsEmpty(string.Join("\n", left.Keys), $"left over after game {round + 1}");
            }
        }
    }
}
#endif
