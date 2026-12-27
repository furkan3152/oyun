using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
namespace OneWatching.Tests
{
    public class ButtonLatchTests
    {
        [Test] public void HoldFollowsTheKey() { var b = new ButtonLatch(); b.Tick(true, true, false); Assert.IsTrue(b.Down && b.Held); b.Tick(true, false, false); Assert.IsTrue(b.Held && !b.Down); b.Tick(false, false, false); Assert.IsTrue(b.Up && !b.Held); b.Tick(false, false, false); Assert.IsFalse(b.Up); }
        [Test] public void ToggleStaysOnUntilTheNextPress() { var b = new ButtonLatch(); b.Tick(true, true, true); b.Tick(false, false, true); Assert.IsTrue(b.Held); b.Tick(true, true, true); Assert.IsTrue(!b.Held && b.Up); b.Tick(false, false, true); b.Tick(true, true, true); b.ClearToggle(); b.Tick(false, false, true); Assert.IsFalse(b.Held); }
        [Test] public void AVeryShortRealPressIsSeen() { var b = new ButtonLatch(); b.Tick(false, true, false); Assert.IsTrue(b.Down && b.Up); }
        [Test] public void FastVirtualTapsAreNotLost() { var b = new ButtonLatch(); b.Virtual(true); b.Virtual(false); b.Virtual(true); b.Virtual(true); int downs = 0, ups = 0; for (int i = 0; i < 5; i++) { b.Tick(false, false, false); if (b.Down) downs++; if (b.Up) ups++; } Assert.AreEqual(2, downs); Assert.AreEqual(1, ups); Assert.IsTrue(b.Held); }
        /// <summary>A key that was down before a page opened is still held when the page has gone, but it is no new press; a press of the bot is one.</summary>
        [Test] public void AKeyThatStayedDownIsNoNewPress([Values] bool toggle) { var b = new ButtonLatch(); b.Tick(true, true, toggle); b.Tick(false, false, toggle); bool held = b.Held; b.Tick(true, false, toggle, true); Assert.IsFalse(b.Down); Assert.AreEqual(!toggle || held, b.Held); b.Tick(false, false, toggle); b.Virtual(true); b.Tick(false, false, toggle, true); Assert.IsTrue(b.Down); }
        [Test] public void APressSomebodyElseHasUsedLeavesNoTrace([Values] bool toggle) { var b = new ButtonLatch(); b.Tick(true, true, toggle); b.Undo(toggle); Assert.IsFalse(b.Down); if (toggle) Assert.IsFalse(b.Held); b.Tick(false, false, toggle); Assert.IsFalse(b.Held || b.Down); }
        [TestCase("interact", true)] [TestCase("HoldBreath", true)] [TestCase("Jump", false)] [TestCase("99", false)] public void ActionNames(string s, bool ok) => Assert.AreEqual(ok, GameInput.TryParse(s, out _));
    }
    public class BotLogicTests
    {
        [Test] public void TwoSentencesForEverAreNoProgress()
        {
            var c = new StallClock(30); bool stalled = false; for (int i = 0; i < 40 && !stalled; i++) { c.Progress(i % 2 == 0 ? "line doll" : "line danny"); for (int k = 0; k < 6 && !stalled; k++) stalled = c.Tick(1); } Assert.IsTrue(stalled);
            c.Fresh(); Assert.IsFalse(c.Tick(1)); c.Progress("line doll"); Assert.AreEqual(0f, c.Quiet); // the same scene, played again after a death
        }
        [Test] public void StallNeedsRealProgress() { var c = new StallClock(10); for (int i = 0; i < 9; i++) { Assert.IsFalse(c.Tick(1)); c.Progress("goal a"); } Assert.IsFalse(c.Tick(1)); /* first Progress reset it once */ Assert.IsFalse(c.Tick(.9f)); Assert.IsTrue(c.Tick(1)); c.Progress("goal b"); Assert.IsFalse(c.Tick(1)); }
        [Test] public void WalksTheCornersAndArrives()
        {
            var f = new PathFollower(1); f.Set(new List<Vector3> { Vector3.zero, new(5, 0, 0), new(5, 0, 5) }); var p = Vector3.zero; int n = 0;
            while (!f.Empty && n++ < 2000) p += f.Step(p, .5f, .02f, out _) * (2.6f * .02f); Assert.Less((p - new Vector3(5, 0, 5)).magnitude, .6f); Assert.AreEqual(0, f.Unstuck);
        }
        [Test] public void OnASlowMachineTheBotStillWalks()
        {
            // the player moves first in a frame, then the bot gives its order for the next one
            foreach (float dt in new[] { .016f, .34f, 1.34f })
            {
                var f = new PathFollower(5); f.Set(new List<Vector3> { Vector3.zero, new(6, 0, 0), new(6, 0, 9) }); var order = new BotOrder(); var p = Vector3.zero; var dir = Vector3.zero; float now = 0; int frame = 100;
                for (; now < 60 && !f.Empty; frame++) { now += dt; if (order.Holds(now, frame)) p += dir * Mathf.Min(1.5f * dt, 2f); dir = f.Step(p, .6f, dt, out _); order.Give(now, frame); if (dt > 1 && now > 20) break; }
                Assert.Greater(p.magnitude, 3f, "steps of " + dt); if (dt < 1) Assert.IsTrue(f.Empty, "steps of " + dt);
            }
            var o = new BotOrder(); Assert.IsFalse(o.Holds(0, 0)); o.Give(5, 10); Assert.IsTrue(o.Holds(5.4f, 40)); Assert.IsTrue(o.Holds(9f, 12)); Assert.IsFalse(o.Holds(9f, 13)); Assert.IsFalse(o.Holds(9f, 5), "frames of another run");
            foreach (float s in new[] { 0f, 1f, 4f, 8f }) Assert.That(FrameStep.Most(s) * Mathf.Max(1, s), Is.InRange(.09f, .41f));
        }
        [Test] public void SlipsPastAnObstacle()
        {
            // a pillar in the way: moving into it is refused, only sideways steps get past
            var f = new PathFollower(3); f.Set(new List<Vector3> { Vector3.zero, new(6, 0, 0) }); var p = Vector3.zero; int n = 0; bool asked = false;
            while (!f.Empty && n++ < 4000) { var q = p + f.Step(p, .5f, .02f, out bool r) * (2.6f * .02f); asked |= r; if ((new Vector2(q.x - 3, q.z)).magnitude > .8f) p = q; }
            Assert.IsTrue(f.Empty, $"stopped at {p.x:0.0} {p.z:0.0}"); Assert.Greater(f.Unstuck, 0);
        }
        [Test] public void OpensOnlyTheDoorHeWalksThrough()
        {
            var door = new Vector3(-31, 0, 5); Assert.IsTrue(BotRules.InTheWay(new Vector3(-30.6f, 0, 4.4f), new Vector3(-31.3f, 0, 4.7f), door), "the sill"); Assert.IsTrue(BotRules.InTheWay(new Vector3(-29.6f, 0, 5), new Vector3(-36, 0, 5), door));
            Assert.IsFalse(BotRules.InTheWay(new Vector3(-29.6f, 0, 5), new Vector3(-20, 0, 5), door), "behind him"); Assert.IsFalse(BotRules.InTheWay(new Vector3(-30, 0, 3.8f), new Vector3(-30, 0, 12), door + Vector3.left * .2f), "he walks past it"); Assert.IsFalse(BotRules.InTheWay(new Vector3(-25, 0, 5), new Vector3(-36, 0, 5), door), "too far"); Assert.IsFalse(BotRules.InTheWay(new Vector3(-30, 5, 5), new Vector3(-36, 5, 5), door), "another storey");
        }
        sealed class Leaf : IDoor { public string Id { get; set; } public bool IsOpen { get; set; } public bool Locked { get; set; } public Vector3 Position { get; set; } public void Open(float seconds) { } public void Close(float seconds) { } public void Slam() { } public void Lock() { } public void Unlock() { } }
        /// <summary>The fitting room: his way out leads past the curtain of the next cabin.</summary>
        [Test] public void TheCurtainOfAHidingPlaceIsNoDoor()
        {
            Vector3 me = new(-26.9f, 0f, 22.5f), next = new(-23.7f, 0f, 20.7f); var curtain = new Leaf { Id = "hide_fitting_3", Position = new Vector3(-25.4f, 0f, 22.5f) }; Assert.IsTrue(BotRules.InTheWay(me, next, curtain.Position), "it hangs beside his way");
            var mall = new Layout(); Assert.AreSame(curtain, BotRules.OnTheWay(new[] { curtain }, mall, me, next)); mall.Hide["hide_fitting_3"] = new Layout.Anchor(); Assert.IsNull(BotRules.OnTheWay(new[] { curtain }, mall, me, next));
            var door = new Leaf { Id = "d_fitting", Position = curtain.Position }; Assert.AreSame(door, BotRules.OnTheWay(new[] { curtain, door }, mall, me, next)); door.IsOpen = true; Assert.IsNull(BotRules.OnTheWay(new[] { curtain, door }, mall, me, next)); door.IsOpen = false; door.Locked = true; Assert.IsNull(BotRules.OnTheWay(new[] { curtain, door }, mall, me, next));
        }
        [Test] public void NobodyWalksBehindACurtain() { foreach (var goal in new[] { "goto", "lead", "interact", "hold", "film", "pose", "crouch" }) Assert.IsTrue(BotRules.LeavesHiding(goal), goal); foreach (var goal in new[] { "hide", "wait", "press", "minigame", "phone", "look_away", "breathe", "choose" }) Assert.IsFalse(BotRules.LeavesHiding(goal), goal); }
        [Test] public void AHeldKeyIsLetGoNowAndThen() { Assert.IsTrue(BotRules.Presses(0f)); Assert.IsTrue(BotRules.Presses(8.5f), "the starter on the hardest setting"); Assert.IsFalse(BotRules.Presses(14.2f)); Assert.IsTrue(BotRules.Presses(14.5f)); Assert.IsFalse(BotRules.Presses(1.3f, 1.2f, .3f)); Assert.IsFalse(BotRules.Presses(-1f)); }
    }
    public class CommandLineTests
    {
        [Test] public void Parses() { var c = new CommandLine(new[] { "game", "-autoplay", "-speed", "8", "-checkpoint", "c2.03", "-offset", "-3.5", "-mute" }); Assert.IsTrue(c.Autoplay && c.Has("mute")); Assert.AreEqual(8f, c.Num("speed", 1)); Assert.AreEqual("c2.03", c.Str("checkpoint")); Assert.AreEqual(-3.5f, c.Num("offset", 0)); Assert.IsNull(c.Str("mute")); }
        [Test] public void CatalogIdsIgnoreFoldersAndExtensions() { Assert.AreEqual("peeky", AssetCatalog.Normalize("Chars/Monsters/peeky.fbx")); Assert.AreEqual("a_01", AssetCatalog.Normalize("a_01")); }
    }
}
