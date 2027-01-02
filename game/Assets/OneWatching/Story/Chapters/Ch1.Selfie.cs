using System;
using UnityEngine;
namespace OneWatching
{
    // c1.02 : he only comes over if you look at him
    public sealed partial class Ch1
    {
        static Vector3 PeekysPost { get { var a = StoryContext.At("peeky_statue"); return a.Pos + Quaternion.Euler(0, a.Yaw, 0) * new Vector3(2.6f, 0f, 0.7f); } }
        static Vector3 SquareAt => PeekysPost + StoryContext.At("peeky_statue").Forward * 1.6f;

        static async Awaitable Selfie(StoryContext c)
        {
            if (c.Speedrun) { await SelfieBrief(c); return; }
            var peeky = G.Enemies?.Peeky; var spot = StoryContext.At("peeky_selfie"); Vector3 toward = (StoryContext.Pos("peeky_statue") - spot.Pos).normalized, side = Vector3.Cross(Vector3.up, toward);
            // one square of tape, and nobody queues. Whoever stands in it does as he is told, and nobody would have minded
            Vector3 square = SquareAt; TapeSquare(c, square, 0f); bool read = false, stood = false; float inside = 0f; Prints.Put(c, i => read |= i == 1, ("c1_02_note_01", StoryContext.Up("peeky_statue", 0.9f), 4.5f), ("c1_02_note_02", square, 3.5f));
            c.Beside(async b => { while (!stood) { await b.Wait(0.25f); inside = b.Near(square, 0.6f) ? inside + 0.25f : 0f; stood = inside >= 1f; } G.Run?.Mind.Note(Habit.OBEY, true, "c1.02.square"); });
            c.Objective("c1_02_ui_01", "peeky_selfie", "c1_02_ui_02"); await c.Go("peeky_selfie", 2.4f); c.ChatAt((1.5f, "c1_02_chat_01"), (6f, "c1_02_chat_02"), (14f, "c1_02_chat_03"));
            Vector3 waiting = spot.Pos - side * 3.9f - toward * 6.2f; var mother = Mother(c, waiting, Yaw(toward), true); var boy = Boy(c, waiting + toward * 0.9f, Yaw(toward), true); boy?.LookAt(peeky?.Transform); mother?.LookAt(boy?.Transform);
            if (peeky != null)
            {
                Vector3 home = peeky.Transform ? peeky.Transform.position : spot.Pos + toward * 5f; Vector3 dir = home - c.Me; dir.y = 0; float far = Mathf.Clamp(dir.magnitude, 4.5f, 7f); dir = dir.normalized;
                var brain = new MascotBrain(far, 1.5f, far); float shown = far, tries = 0f; bool scolded = false; peeky.State = PeekyState.Perform; peeky.LookAt(G.Player?.Transform); c.Beside(b => b.Say("c1_02_danny_01"));
                using (c.Goal("look", "peeky", c.Me + dir * 3f + Vector3.up * 1.9f))
                    while (!brain.Arrived && tries < 150f)
                    {
                        tries += c.Dt; Vector3 chest = peeky.Transform ? peeky.Transform.position + Vector3.up * 1.9f : home + Vector3.up * 1.9f; bool seen = G.Player != null && G.Player.GazeAngle(chest) < (G.Player.View == ViewMode.Third ? 17f : Gaze.PeekyHalfAngle); brain.Tick(seen, c.Dt);
                        if (Mathf.Abs(brain.Distance - shown) > 0.3f) { shown = brain.Distance; Vector3 d = chest - c.Me; d.y = 0; peeky.LeadTo(c.Me + (d.sqrMagnitude > 0.1f ? d.normalized : dir) * shown); }
                        if (brain.Sulking) { peeky.Smile = 0f; if (!scolded) { scolded = true; c.ChatAt((2.4f, "c1_02_chat_04"), (5f, "c1_02_chat_05")); c.Beside(b => b.Say("c1_02_danny_02")); } } else peeky.Smile = 0.2f;
                        await c.Frame();
                    }
                if (!scolded && !c.Speedrun) await c.Say("c1_02_danny_02"); // the rule is said once, whether he sulked or not
            }
            if (read && !stood) G.Run?.Mind.Note(Habit.OBEY, false, "c1.02.square");
            await GoldStar(c, boy, peeky, waiting + toward * 0.9f);

            string[] poses = { "pose_finger_guns", "pose_shocked", "pose_stand" }; int pose = await c.Choose(new[] { "c1_02_ui_03", "c1_02_ui_04", "c1_02_ui_05" }, 25f, 2); c.Set("selfie_pose", pose); c.Remember("selfie", pose.ToString()); if (GameInput.IdleSeconds < 20f) G.Run?.Mind.Note(Habit.SHOW, pose != 2, "c1.02.pose"); // two faces for the lens, or his own
            using var hold = c.Freeze("selfie"); float face = Yaw(side); G.Player?.Teleport(spot.Pos, face);
            Vector3 beside = spot.Pos + toward * 1.15f; peeky?.Teleport(beside, face); if (peeky != null) peeky.State = PeekyState.Perform; var cam = c.Held(spot.Pos + toward * 0.6f, face, 0.7f, 3.4f); c.Anim(poses[pose]); await c.Say("c1_02_danny_03");
            using (var shoot = c.Verb("take_photo", "c1_02_ui_06", null, true)) { using var g = c.Goal("press", "Interact", c.Me); G.UI?.Prompt("[" + GameInput.Label(GameAction.Interact) + "] " + StoryContext.T("c1_02_ui_06")); try { await c.Until(() => shoot.Uses > 0 || GameInput.Down(GameAction.Interact), 30f); } finally { G.UI?.Prompt(null); } }
            c.Sfx("phone_photo"); await c.Fade(0.85f, 0f); await c.Fade(0f, 0.35f); c.ChatLater("c1_02_chat_06", 1.6f); await c.Wait(1.5f); G.UI?.UnlockAlbum("selfie_peeky");

            await Hug(c, peeky, beside);
            // his mother has seen enough. He waves at somebody who stands where the camera is, and a little to the side of it
            Vector3 passing = spot.Pos - side * 3.9f, exit = passing + toward * 8.6f; if (Here(boy)) boy.Teleport(waiting + toward * 1.6f, Yaw(toward)); mother?.LookAt(null); mother?.MoveTo(passing + toward * 0.6f, 1.15f); if (Here(boy)) await c.Walk(boy, passing - toward * 1.6f, 1.25f);
            boy?.LookAt(c.S.Point("nobody", cam.position + cam.right * 0.9f - cam.forward * 0.5f, Quaternion.identity)); boy?.Play("wave"); await c.Wait(2.4f); mother?.LookAt(boy?.Transform); await c.Say("c1_02_crowd_01"); boy?.LookAt(null); DropCap(c); boy?.MoveTo(exit - toward * 1f, 1.3f); await c.Wait(0.5f); mother?.MoveTo(exit, 1.2f);
            // Danny walks out of the picture, and the picture stays. The mascot waves at where they all were. Then it has found the one who is still looking
            if (peeky != null) { peeky.SetPose("wave", 0.6f); peeky.State = PeekyState.Perform; peeky.LookAt(c.S.Point("nobody_left", beside + side * 2.5f + toward * 4f + Vector3.up * 1.2f, Quaternion.identity)); }
            c.Beside(async b => { await b.Wait(0.4f); await b.Stroll(spot.Pos - toward * 2.6f); }); await c.Say("c1_02_danny_06"); // the cap is on the tiles, and nobody says so
            if (peeky != null) { await c.Wait(1f); peeky.SetPose("idle", 0.35f); await c.Wait(0.5f); c.Mute(0.55f, 0.25f); peeky.LookAt(cam); await c.Wait(1.5f); c.Mute(0f, 1.2f); }
            c.Done(); c.EndShot(1f); if (peeky != null) { peeky.LookAt(null); peeky.LeadTo(PeekysPost); }
        }
        static float Yaw(Vector3 d) => Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg;

        /// <summary>The boy walks up to a thing two heads taller than his mother and puts a star on it. It is still there at five in the morning.</summary>
        static async Awaitable GoldStar(StoryContext c, ICharacter boy, IPeeky peeky, Vector3 back)
        {
            if (!Here(boy) || peeky?.Transform == null || c.Get("peeky_star", false)) return; Vector3 front = peeky.Transform.position + peeky.Transform.forward * 0.95f; float t0 = c.Now; boy.MoveTo(front, 2.1f); await c.Until(() => c.Now - t0 > 0.3f && !boy.Moving, 6f); if (!Here(boy)) return;
            boy.LookAt(peeky.Transform); boy.Play("reach"); await c.Wait(0.7f); c.Set("peeky_star", true); PeekysStar(c); c.Sfx("paper_slide", front + Vector3.up * 1.2f, 0.5f); await c.Wait(0.6f); boy.Play("idle"); boy.MoveTo(back, 1.7f);
        }

        /// <summary>It is a good hug. It goes on. After the ending in which he took the hand it is a short one, and the hand comes out of it.</summary>
        static async Awaitable Hug(StoryContext c, IPeeky peeky, Vector3 beside)
        {
            bool taken = (G.Game?.Meta("ending_last", 0) ?? 0) == 7; c.Sfx("peeky_step_soft", beside, 0.7f); peeky?.SetPose("hug", 0.7f); c.Anim("hugged", 0.5f); c.Sfx("peeky_hug", beside + Vector3.up * 1.4f, 0.6f); await c.Wait(0.8f);
            if (taken) { peeky?.SetPose("hand_out", 0.9f); c.Anim("idle", 0.7f); await c.Wait(0.9f); await c.Say("c1_02_danny_08"); await c.Wait(1.6f); return; }
            await c.Say("c1_02_danny_04"); c.Chat("c1_02_chat_08"); await c.Wait(2.2f); c.Chat("c1_02_chat_09"); await c.Wait(1.2f);
            for (int i = 0; i < 2; i++) { c.Sfx("locker_bump", beside + Vector3.up * 1.35f, 0.32f, 1.25f); await c.Wait(0.42f); } // he pats a back, and it is a door
            await c.Wait(c.NG ? 2.6f : 1f); await c.Say("c1_02_danny_05"); await c.Wait(1.3f); peeky?.SetPose("idle", 0.9f); c.Anim("idle", 0.6f); c.ChatLater("c1_02_chat_07", 20f); await c.Wait(0.5f);
        }
    }
}
