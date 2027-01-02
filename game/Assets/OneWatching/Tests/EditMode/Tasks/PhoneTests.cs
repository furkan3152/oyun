using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using OneWatching.UI;
namespace OneWatching.Tests
{
    public class PhoneTests
    {
        [Test] public void WhatWorksSinceWhen()
        {
            void Is(PhoneSignal? s, params string[] beats) { foreach (var b in beats) Assert.AreEqual(s, PhoneLine.At(b), b); }
            Is(PhoneSignal.Full, "c0.01_cold_open", "c1.07_dinners_ready", "c1.21_ready_or_not", "co1.01_in_the_car"); Is(PhoneSignal.Wifi, "c1.12_lights_out", "c2.01_first_person", "c3.07_generator", "c4.04_security_office", "c4.25_above", "c4.09_crackers", "co2.04_the_drum");
            Is(PhoneSignal.OneBar, "c4.10_unique_viewers"); Is(PhoneSignal.WifiCalling, "c5.21_last_round", "c5.05_eight_plinths", "end.4_morning"); Is(null, "ep.01_no_footage", null); Assert.IsFalse(PhoneLine.Rings(PhoneSignal.Wifi)); Assert.IsFalse(PhoneLine.Rings(PhoneSignal.OneBar)); Assert.IsTrue(PhoneLine.Rings(PhoneSignal.WifiCalling));
            Assert.IsFalse(PhoneLine.Cracked("c4.10_unique_viewers")); Assert.IsFalse(PhoneLine.Cracked("c5.02_the_loop")); Assert.IsTrue(PhoneLine.Cracked("c5.03_glass")); Assert.IsTrue(PhoneLine.Cracked("end.8_viewer"));
        }
        [Test] public void WhatAStorySetsHoldsUntilTheEveningMovesOn()
        {
            var k = new SignalKeeper(); Assert.IsTrue(k.Beat("c2.01_x")); Assert.AreEqual(PhoneSignal.Wifi, k.Now); Assert.IsTrue(k.Set(PhoneSignal.None)); Assert.IsFalse(k.Beat("c3.01_x")); Assert.AreEqual(PhoneSignal.None, k.Now); var saved = new SignalKeeper(); saved.Load(k.Save()); Assert.AreEqual(PhoneSignal.None, saved.Now);
            Assert.IsTrue(k.Beat("c4.10_x")); Assert.AreEqual(PhoneSignal.OneBar, k.Now); Assert.IsTrue(k.Beat("c5.21_x")); Assert.AreEqual(PhoneSignal.WifiCalling, k.Now); Assert.IsFalse(k.Beat("ep.01_x")); saved.Load("nonsense"); Assert.AreEqual(PhoneSignal.Full, saved.Now);
        }
        [Test] public void ATextSaysHowItWent()
        {
            var p = new PhoneModel(); p.AddMessage("danny", "a", "hey", 730, PhoneSignal.Wifi); p.AddMessage("danny", "b", "can you come get me", 912, PhoneSignal.OneBar); p.AddMessage("danny", "c", "ok", 460); p.AddMessage("mom", "d", "hi", 461, PhoneSignal.Wifi);
            CollectionAssert.AreEqual(new[] { PhoneModel.Sent.Failed, PhoneModel.Sent.Sending, PhoneModel.Sent.Delivered }, p.Messages.Take(3).Select(PhoneModel.StateOf)); Assert.IsTrue(p.Deliver(1001)); Assert.IsFalse(p.Deliver(1002)); Assert.AreEqual(1001, p.Messages[1].At); Assert.AreEqual(PhoneModel.Sent.Failed, PhoneModel.StateOf(p.Messages[0]), "what failed has failed");
            Assert.AreEqual(PhoneModel.Sent.Failed, PhoneModel.StateOf(new PhoneModel.Message { Mine = true, Minute = 500 }), "a save from before"); Assert.AreEqual(PhoneModel.Sent.Delivered, PhoneModel.StateOf(new PhoneModel.Message { Mine = true, Minute = 440 }));
        }
        [Test] public void VoicemailsComeAsFilesAndWaitWithoutAConnection()
        {
            var p = new PhoneModel(); Assert.IsFalse(p.AddVoicemail("vm2", 733, PhoneSignal.None)); CollectionAssert.AreEqual(new[] { "vm2" }, p.Waiting); Assert.AreEqual(0, p.Voicemails.Count); Assert.IsTrue(p.AddVoicemail("vm2", 740, PhoneSignal.Wifi)); Assert.AreEqual(0, p.Waiting.Count); Assert.IsTrue(p.Voicemails[0].File); p.AddVoicemail("vm1", 400); Assert.IsFalse(p.Voicemails[1].File);
            p.HeardTo("vm2", .4f); p.HeardTo("vm2", .2f); Assert.AreEqual(.4f, p.Share("vm2")); Assert.AreEqual(2, p.NewVoicemails); p.HeardTo("vm2", 1f); Assert.IsTrue(p.Voicemails[0].Heard); Assert.AreEqual(1f, PhoneModel.FromJson(p.ToJson()).Share("vm2")); Assert.AreEqual(0f, p.Share("vm9"));
            var lines = new[] { "short", "a much longer line that takes its time" }; Assert.AreEqual(0f, PhoneLine.Share(lines, 0, 0f)); Assert.Less(PhoneLine.Share(lines, 1, 0f), .5f); Assert.AreEqual(1f, PhoneLine.Share(lines, 1, 1f), 1e-5f);
        }
        [Test] public void AMissedCallStandsThereUntilHeLooks() { var p = new PhoneModel(); p.MissCall("mom", 1000); p.MissCall("mom", 1002); Assert.AreEqual(("mom", 2), p.Unseen()); p.SeeCalls(); Assert.AreEqual(((string)null, 0), p.Unseen()); }

        [Test] public void AHeldKeyOnlyCountsWithAFreeHand()
        {
            var k = new HoldKey(); Assert.IsFalse(k.Tick(true, false, true, 1f), "it was down before the prompt came"); Assert.IsFalse(k.Tick(true, false, false, .1f)); Assert.IsFalse(k.Tick(true, true, true, .2f)); Assert.IsTrue(k.Tick(true, false, true, .25f)); Assert.IsFalse(k.Tick(true, false, true, 1f), "once");
            k.Tick(true, false, false, .1f); k.Tick(false, true, true, .3f); Assert.IsFalse(k.Tick(true, false, true, 1f), "whoever opens a drawer does not answer anybody");
        }
        [Test] public void AnswersComeAndGoWithoutASound()
        {
            var a = new Answers(); Assert.IsNull(a.Now); a.Ask("q1", 20f, null); a.Tick(null, false, 19f); Assert.AreEqual("q1", a.Now); a.Tick(null, false, 2f); Assert.IsNull(a.First);
            a.Ask("q2", 20f, null); a.Tick(null, true, 30f); Assert.AreEqual("q2", a.Now, "while his hand is busy its time runs at half the speed"); a.Ask("q3", 0f, null); Assert.AreEqual("q3", a.Chat, "one under the chat"); a.Tick(null, false, 9999f); Assert.AreEqual("q3", a.Take()); Assert.IsNull(a.Take());
        }
        [Test] public void OnTheRoofOneStandsUnderEveryQuestion()
        {
            var a = new Answers(); a.Ask("late1", 0, "m1"); a.Ask("late2", 0, "m2"); Assert.IsNull(a.Now); Assert.AreEqual("late1", a.First); a.Tick("m2", false, .1f); a.Tick("m2", false, .5f); Assert.IsNull(a.Now, "he has to rest on it"); a.Tick("m2", false, .6f); Assert.AreEqual("late2", a.Now); Assert.AreEqual("m2", a.Resting);
            Assert.AreEqual("late2", a.Take()); Assert.AreEqual("late1", a.First); a.Tick("m1", false, 0f); a.Tick("m1", false, 1.1f); Assert.AreEqual("late1", a.Now); a.Ask(null, 0, null); Assert.IsNull(a.First);
        }

        static readonly WriteStep[] Fine = { new() { Text = "can you co", Pause = 1.2f }, new() { Delete = 10, Pause = 2f }, new() { Text = "im fine go to bed", Pause = .6f, Send = true } };
        [Test] public void WhateverHePressesTheLettersAreHis()
        {
            int asked = 0; var typed = new List<int>(); var w = new SelfWriting(() => { asked++; return Fine; }); w.Typed = typed.Add; Assert.IsFalse(w.Begun); for (int i = 0; i < 10; i++) w.Key(); Assert.AreEqual("can you co", w.Text); Assert.IsTrue(w.Waits); w.Key(); Assert.AreEqual("can you co", w.Text, "nothing helps while he thinks"); Assert.AreEqual(1, asked);
            w.Tick(false, 1.3f); for (int i = 0; i < 4; i++) w.Key(); Assert.AreEqual("can yo", w.Text); for (int i = 0; i < 6; i++) w.Key(); Assert.AreEqual("", w.Text); w.Tick(false, 2.1f); for (int i = 0; i < 17; i++) w.Key(); Assert.AreEqual("im fine go to bed", w.Text); Assert.AreEqual(0, w.Sent.Count); w.Tick(false, .7f); CollectionAssert.AreEqual(new[] { "im fine go to bed" }, w.Sent); Assert.IsTrue(w.Done); CollectionAssert.AreEqual(new[] { 0, 1, 2 }, typed);
        }
        [Test] public void LeftAloneItWritesItself()
        {
            var w = new SelfWriting(() => Fine, 20f); for (float t = 0; t < 19.5f; t += .1f) w.Tick(false, .1f); Assert.IsFalse(w.Begun); float n = 0; for (; n < 60f && !w.Done; n += .1f) w.Tick(false, .1f); Assert.IsTrue(w.Done); Assert.IsTrue(w.ByItself); Assert.Less(n, 20f); Assert.AreEqual("im fine go to bed", w.Sent.Single());
            var h = new SelfWriting(() => Fine, 20f); h.Key(); float held = 0; for (; held < 60f && !h.Done; held += .1f) h.Tick(true, .1f); Assert.IsTrue(h.Done, "one key that stays down is enough"); Assert.IsFalse(h.ByItself);
        }
        [Test] public void NothingToWriteIsNoTrap() { var w = new SelfWriting(() => null); w.Key(); Assert.IsTrue(w.Done); }
        [Test] public void ACallRingsIsTakenOrStops()
        {
            var c = new Incoming("mom", 10f); c.Tick(9f); Assert.IsTrue(c.Rings); c.Tick(2f); Assert.AreEqual("missed", c.Result); Assert.IsTrue(c.Over); c.Answer(); Assert.AreEqual("missed", c.Result); var d = new Incoming("mom", 0f); d.Tick(500f); Assert.IsTrue(d.Rings); d.Answer(); d.Decline(); Assert.IsTrue(d.Talking); d.Tick(3f); Assert.AreEqual(3f, d.Talks); d.HangUp(); Assert.AreEqual("answered", d.Result); Assert.IsFalse(d.Talking);
            var e = new Incoming("mom", 10f); e.Decline(); Assert.AreEqual("declined", e.Result); Assert.IsTrue(e.Over);
        }
    }
}
