using System;
using UnityEngine;
namespace OneWatching
{
    // c5.01. Forty turns that do nothing, as all night. Then the shaft does not come back, and there is a hand's width of morning on the floor.
    public sealed partial class Ch5
    {
        const string Barred = "grille_wound_down"; static Vector3 AtTheShaft => By("shutter_shaft", .45f, -.95f);

        static void CrankSetup(StoryContext c)
        {
            Vector3 at = By("main_doors", -.6f, -2.4f); Night(c, "main_doors", LightPreset.Generator, MusicState.None, 1, at, YawTo(at, StoryContext.Pos("shutter_shaft"))); G.Enemies?.Peeky?.Vanish(); Stripped(c); c.HasWith(Handle); G.World?.Despawn("handle_on_shaft"); c.Dial(0f, false, ShutterDial.Slack); c.Set(Barred, false);
            if (c.Loading) { Tidy(c); Packed(c); } else Chairs(c); PlanLamps.Set("gap_doors", .1f);
        }
        /// <summary>The dial says 42, the handle is still on the shaft, and nobody wipes it. Both are there when he comes back.</summary>
        static void CrankEnd(StoryContext c) { c.Dial(ShutterDial.FirstLight, false, ShutterDial.FirstLight); HandleOnShaft(c); Thing(c, "blood_grip", ShaftAt + Vector3.up * .04f, StoryContext.At("shutter_shaft").Yaw, "blood_on_handle"); PlanLamps.Set("gap_doors", 1f); c.Done(); }

        static async Awaitable TheCrank(StoryContext c)
        {
            var dial = G.World?.Shutter(NightWork.FrontDoor)?.Dial; var he = G.Enemies?.Peeky; if (dial == null) return; c.Objective("c5_01_ui_01", "shutter_shaft", "c5_01_ui_01_hint"); Vector3 shaft = StoryContext.Up("shutter_shaft", 1.12f);
            // Whoever thinks ahead winds a shop grille down first. It buys him two seconds.
            void Used(string id) { if (id == null || id == NightWork.GrilleSpot + NightWork.FrontDoor || !id.StartsWith(NightWork.GrilleSpot, StringComparison.Ordinal)) return; if (G.World.Door(id.Substring(NightWork.GrilleSpot.Length)) is { } d && d.Openness < .3f) c.Set(Barred, true); } Ev.Interacted += Used; c.OnLeave(() => Ev.Interacted -= Used);
            c.Beside(async b => { await b.Until(() => b.Near(shaft + Vector3.down, 3.2f) || dial.Turns > .5f); await b.Wait(.5f); await b.Say("c5_01_danny_01"); });
            // The one who watches. Either she is on her way and has only one hand free, or she is as she always is.
            c.Beside(async b =>
            {
                if (!Comes(b)) { await b.Until(() => dial.Turns >= 21f); b.FromHer("c5_01_chat_01"); return; }
                foreach (float turn in new[] { 8f, 19f, 30f }) { await b.Until(() => dial.Turns >= turn); b.Typing(3.4f); await b.Wait(6f); }
            });
            bool holds = c.NG && he != null; if (holds) c.Beside(async b => { await b.Until(() => dial.Turns >= 14f && G.Minigames is { Active: true }); HoldsTheOtherSide(b, he); }); // the second night he has brought a hand
            c.Beside(async b => { await b.Until(() => dial.Turns >= 34f); b.Mute(.55f, 5f); });
            await c.WindShutter(ShutterDial.Slack);

            // Forty. All night this was the moment in which it ran back. He waits for it.
            await c.Wait(2.4f); await c.Say("c5_01_danny_03", 0f, 0f); c.Mute(.9f, .5f); await c.Wait(2.6f); await c.Say("c5_01_danny_04", 0f, 0f); if (!holds) { c.Sfx("peeky_breath", c.Me - Flatten(StoryContext.At("shutter_shaft").Pos - c.Me) * 5.5f + Vector3.up * 1.9f, .28f); } await c.Wait(1.5f); await c.Say("c5_01_danny_02", 0f, 0f);

            // Forty-one. Forty-two.
            c.Dial(ShutterDial.Slack, false, ShutterDial.FirstLight); c.Beside(async b => { while (dial.Turns < ShutterDial.FirstLight) { PlanLamps.Set("gap_doors", Mathf.Lerp(.1f, 1f, (dial.Turns - ShutterDial.Slack) / 2f)); await b.Frame(); } PlanLamps.Set("gap_doors", 1f); });
            if (!holds && he != null) c.Beside(async b => { await b.Until(() => dial.Turns >= 40.7f); InTheGlass(b, he); }); await c.WindShutter(ShutterDial.FirstLight); G.Minigames?.Cancel(); await c.Wait(.25f); if (he == null) { c.Light(LightPreset.Blackout, .15f); return; }
            await Strikes(c, he);
        }
        /// <summary>The pane beside the doors, and in it something mostly yellow. He stands out there exactly as far behind the glass as his reflection would.</summary>
        static void InTheGlass(StoryContext c, IPeeky he) { Vector3 pane = By("main_doors", -4.4f, 1f), stands = By("main_doors", -4.2f, 4.1f); he.Appear(stands, YawTo(stands, pane), PeekyState.Display); he.EyesOn = false; he.LookAt(G.Player?.Transform); }
        /// <summary>The second night: a white glove lies on the other half of the crank, and turns with it.</summary>
        static void HoldsTheOtherSide(StoryContext c, IPeeky he) { Vector3 at = By("shutter_shaft", -.95f, -.35f); he.Appear(at, YawTo(at, StoryContext.Pos("shutter_shaft")), PeekyState.Display); he.EyesOn = false; he.SetPose("hand_out", 0f); c.Sfx("cloth_move", at + Vector3.up, .3f); }

        /// <summary>He comes over him, long and soft and fast, and the big head meets the steel. A seam opens. There is no man in there.</summary>
        static async Awaitable Strikes(StoryContext c, IPeeky he)
        {
            var p = G.Player; if (p == null) return; using var hold = c.Freeze("strike", true); bool loud = G.Enemies == null || G.Enemies.TryJumpscare(); Vector3 me = c.Me, into = Flatten(StoryContext.At("main_doors").Forward), side = Vector3.Cross(Vector3.up, into); if (Vector3.Dot(StoryContext.Pos("atrium_center") - me, into) > 0f) into = -into; Vector3 from = me - into * 4.2f + side * .7f, over = me + into * .3f + side * .5f; float yaw = YawTo(Vector3.zero, into);
            he.Appear(from, yaw, PeekyState.Display); he.Lethal = false; he.SetPose("lean", 0f); c.Sfx("peeky_lunge", from + Vector3.up * 1.6f, loud ? 1f : .7f); if (loud) c.Sfx("cloth_move", from + Vector3.up, 1f, .7f); await c.Wait(.12f);
            // Danny goes down on his heels before he has thought anything at all. That is what saves him.
            p.ForceCrouch = true; c.OnLeave(() => { if (G.Player != null) G.Player.ForceCrouch = false; }); for (float t = 0f; t < .34f; t += c.Dt) { float k = t / .34f; he.Teleport(Vector3.Lerp(from, over, k * k), yaw); await c.Frame(); } he.Teleport(over, yaw); Vector3 head = over + into * .75f + Vector3.up * 1.85f;
            c.Sfx("knock", head, 1f, .62f); c.Sfx("shutter_rattle", head, 1f); c.Caption("c5_01_cap_01", head, 2f); p.Shake(.8f, .45f); c.Light(LightPreset.Blackout, .15f); c.Sfx("power_down", StoryContext.Up("atrium_center", 3f), .7f); c.Mute(0f, 1.2f); c.Sfx("danny_gasp", p.EyePos, .8f); p.LookAt(over + into * .35f + Vector3.up * 1.95f, .16f); await c.Wait(.5f);

            // From the ear to the neck. Behind it: a cheek of painted plaster, lowered eyes, somebody's face. A palm lies on it before one can be sure.
            he.LookAt(p.Transform); he.SetPose("torn"); c.Sfx("cloth_move", head, .8f, 1.3f); c.Caption("c5_01_cap_02", head, 1.8f); await c.Wait(1.05f); he.LookAt(null); await c.Wait(.35f); p.ForceCrouch = false; G.Game?.AddPanic(30f); c.Music(MusicState.Chase, .4f);
        }
    }
}
