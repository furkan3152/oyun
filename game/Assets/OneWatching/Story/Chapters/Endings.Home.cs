using System.Collections.Generic;
using UnityEngine;
namespace OneWatching
{
    /// <summary>Ending 1, "Dinner". He goes home. We are not invited, and it is the best ending he could have had.</summary>
    public sealed class EndingHome : Chapter
    {
        public override string Id => "end_home"; public override int Order => 101;
        public override IEnumerable<Beat> Beats() { yield return new Beat { Id = Endings.Dinner, Setup = Home, Run = Supper }; }

        static void Home(StoryContext c)
        {
            if (!c.Loading) G.UI?.Fade(1f, 0f, c.Token); else if (G.Game != null) G.Game.HoldBlack = true; c.S.ForgetObjective();
            c.Stage(new Stage { Set = "bedroom", Pos = Bedroom.Door, Yaw = 180f, View = ViewMode.Webcam, Light = LightPreset.Open, Music = MusicState.None, Live = false, Flashlight = false, Hud = false }); c.Allow(false, false, false, false, false, false); Bedroom.Enter(c, sit: false); G.Player?.Teleport(Bedroom.Door, 180f); c.LoopAt("amb_kitchen_far", Bedroom.Hall, 0.7f, 14f);
        }
        static async Awaitable Supper(StoryContext c)
        {
            bool early = c.Get("dinner_early", false); using var hold = c.Freeze("home"); await c.Fade(1f, 0f); c.Sfx("bus_door"); await c.Wait(2.6f); c.Sfx("door_house"); c.Spawn("backpack", Bedroom.Door + new Vector3(-0.5f, 0f, -0.35f), 20f, "home_bag"); await c.Fade(0f, 1.8f); await c.Wait(0.8f); c.Sfx("bag_drop", Bedroom.Door);
            // in the hall, a laptop shuts a little too fast
            c.Sfx("laptop_shut", Bedroom.Hall + Vector3.up * 0.8f, 0.9f); await c.Wait(0.5f); await c.Say("e1_danny_01"); await c.MomMaySpeak(); await c.Say(early ? "e1_mom_02" : "e1_mom_01"); c.Music(MusicState.EndingWarm, 4f); c.Anim("look_at_camera"); await c.Wait(0.9f); await c.Say("e1_danny_02");
            c.Anim("walk"); Vector3 from = Bedroom.Door, to = Bedroom.Chair + Vector3.forward * -0.2f; var body = G.Player?.Transform; for (float t = 0; t < 2.4f; t += c.Dt) { if (body) { body.position = Vector3.Lerp(from, to, Mathf.SmoothStep(0f, 1f, t / 2.4f)); body.rotation = Quaternion.LookRotation(Vector3.back); } await c.Frame(); } c.Anim("close_laptop", 0.3f);

            // he closes it on us
            var lid = c.Verb("close_laptop", "story_ui_close_laptop", null, true); G.UI?.Prompt("[" + GameInput.Label(GameAction.Interact) + "] " + StoryContext.T("story_ui_close_laptop")); using (c.Goal("press", "Interact")) await c.Until(() => lid.Uses > 0 || GameInput.Down(GameAction.Interact), 9f); G.UI?.Prompt(null);
            c.Sfx("laptop_shut"); await c.Fade(1f, 0.16f); c.Mute(0.35f, 0.3f); await c.Wait(1f); c.S.Place("mom", null); await c.Say("e1_mom_03"); await c.Say("e1_danny_03"); if (c.NG) { await c.Wait(0.8f); c.Sfx("plate_set"); await c.Say("e1_danny_07"); await c.Say("e1_mom_07"); }
            int forks = c.Loop("dinner_table_loop", null, 0.8f); await c.Wait(2.2f); await c.Say("e1_mom_04"); await c.Say("e1_danny_04"); await c.Wait(0.7f); await c.Say("e1_mom_05"); await c.Wait(2.6f); await c.Say("e1_danny_05"); await c.Wait(2f);

            // Continue leads back to the doors: he forgot something, and it was us
            c.Set("dinner_return", true); c.Set("mom_called", true); c.Set("door_pushes", 0); G.Game?.SaveCheckpoint("c1.07_dinners_ready"); c.S.EndRun = true; if (G.Game != null) G.Game.FinishEnding(Endings.Dinner); else Ev.EndingReached?.Invoke(Endings.Dinner); G.UI?.ShowEnding(Endings.Dinner);
            G.Audio?.StopLoop(forks, 6f); if (G.UI == null) { await c.Wait(4f); G.Game?.QuitToMenu(); }
        }
    }
}
