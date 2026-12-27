using System;
using UnityEngine;
namespace OneWatching
{
    // The three tapes that ask something, against the clock: three seconds of picture, then the question. Answering ends the tape, and keeping one's hands still is an answer too.
    public sealed partial class Ch3
    {
        const float Asks = 3f, Untouched = 7f;
        /// <summary>The sign lights up. Who claps is through; who lets it light has refused, as in the long version.</summary>
        static async Awaitable OpeningBrief(StoryContext c)
        {
            int claps = 0; bool open = false; Contest(c, true); G.Enemies?.Peeky?.SetPose("wave"); G.UI?.Toast(StoryContext.T("t1_label") + "\n" + StoryContext.T("t1_osd_01"), 3f); c.Sfx("applause_big", House, .9f); using var hands = Hands(c, () => claps++, () => open);
            await c.Wait(Asks); open = true; var sign = Lamp("applause"); if (sign != null) sign.On = true; c.Sfx("lamp_on", PropAt("applause_sign", House) + Vector3.up * 1.6f); G.Enemies?.CrowdReact("clap", null, .9f); int roar = c.Loop("applause_loop", c.S.Point("house", House, Quaternion.identity), .8f, 40f);
            using (c.Goal("interact", "tape_clap", c.Me + Vector3.up, 60f)) if (await c.Until(() => claps > 0, Untouched)) await c.Wait(.5f); else { c.Refuse("c3.03"); G.Enemies?.CrowdReact("stare_one", By("studio_audience", -.4f, -2.2f)); await c.Wait(.4f); }
            if (sign != null) sign.On = false; G.Audio?.StopLoop(roar, .2f);
        }
        /// <summary>Hour nine, a full house, and two people one could ask.</summary>
        static async Awaitable NineBrief(StoryContext c)
        {
            c.Power("studio_1996", 1.15f); G.Enemies?.SetCrowd("audience_1996"); c.Music(MusicState.Flashback, .3f); Contest(c, true); G.Enemies?.Peeky?.SetPose("dance_1996"); G.UI?.Toast(StoryContext.T("t2_label") + "\n" + StoryContext.T("t2_osd_02"), 3f);
            var man = c.Person("man", "tape_man", By("studio_audience", -1f, -.5f), 0f); c.Person("woman", "tape_wife", By("studio_audience", 1f, -.45f), 0f); int applause = c.Loop("applause_loop", c.S.Point("house", House, Quaternion.identity), 1f, 40f); using var hands = Hands(c, null); await c.Wait(Asks); bool done = false;
            using var tap = c.Spot("tape_tap", By("studio_audience", -.85f, -.3f, 1.4f), "t_prompt_tap", _ => { c.Refuse("c3.04"); done = true; c.Anim("desk_reach"); c.Sfx("cloth_move", G.Player?.EyePos, .5f); if (man?.Transform && G.Player != null) man.LookAt(G.Player.Transform); }, 0f, 2f);
            using var ask = c.Spot("tape_ask", By("studio_audience", .85f, -.25f, 1.5f), "t_prompt_ask", _ => { c.Refuse("c3.04"); done = true; c.SayOver("t2_crowd_01"); }, 0f, 2f);
            using (c.Goal("interact", "tape_ask", By("studio_audience", .85f, -.25f, 1.5f), 2f)) await c.Until(() => done, Untouched); G.Enemies?.CrowdReact("stare_one", By("studio_audience", .4f, -2.2f)); await c.Wait(.5f); G.Audio?.StopLoop(applause, .1f); c.Sfx("applause_cut", House);
        }
        /// <summary>Two pictures: the applause, and the hand. Each ends with the press. The hand waits four seconds, and then he has not waved.</summary>
        static async Awaitable LineBrief(StoryContext c)
        {
            var nell = Contest(c, true); G.Enemies?.Peeky?.SetPose("dance_1996"); G.UI?.Toast(StoryContext.T("t6_label") + "\n" + StoryContext.T("t6_osd_01"), 3f); bool wave = false; int pressed = 0;
            using var hands = c.Verb("tape_hands", "t_prompt_clap", _ => { pressed++; c.Anim(wave ? "wave" : "clap"); G.Enemies?.CrowdReact("cheer", null, .6f); if (!wave) c.Sfx("clap_one", G.Player?.EyePos, .9f); }); hands.Text = () => StoryContext.T(wave ? "t6_ui_01" : "t_prompt_clap");
            int roar = c.Loop("applause_loop", c.S.Point("house", House, Quaternion.identity), .55f, 40f); await c.Until(() => pressed > 0, Asks); nell?.SetPose("wave_low", .6f); await c.Wait(.6f); wave = true; pressed = 0; c.S.Progress(); G.Audio?.LoopParam(roar, .7f, 1f);
            using (c.Goal("interact", "tape_hands", c.Me + Vector3.up, 60f)) if (!await c.Until(() => pressed > 0, 4f)) c.Refuse("c3.10"); c.Caption("t6_cap_applause", House, 2f); G.Audio?.LoopParam(roar, 1f, 1f); await c.Wait(.6f); G.Audio?.StopLoop(roar, .02f);
        }
    }
}
