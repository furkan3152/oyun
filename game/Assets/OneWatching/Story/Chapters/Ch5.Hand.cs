using System;
using UnityEngine;
namespace OneWatching
{
    // c5.06. For the first time he does not look at us. There is no objective, and there never is one for this.
    public sealed partial class Ch5
    {
        static void HandSetup(StoryContext c)
        {
            Night(c, "studio_center", LightPreset.Flashback1996, MusicState.None, Comes(c) ? 0 : 1); if (!NightPanelOn()) c.PanelsAre(NightPanels.StageLights); c.Light(LightPreset.Flashback1996, 1.5f); Contest(c); c.Set("hand_taken", false); if (G.World?.Door("d_studio_gen") is { } way && !way.IsOpen) way.Open(c.Loading ? 0f : 1.4f); PlanLamps.Set("st_front_l st_front_r st_house applause st_plinth_8", 0f); if (G.Enemies?.Peeky is not { } he) return;
            if (he.Transform == null || !he.Visible || Unseen(he.Transform.position)) HeStandsBeforeHer(c, he); he.Lethal = false; he.EyesOn = false; he.LookAt(null); if (Flat(he.Transform.position, BeforeSeven) > .5f) { he.State = PeekyState.Display; he.LeadTo(BeforeSeven); }
        }
        static void HandEnd(StoryContext c) { if (c.Get("hand_taken", false) && StoryContext.Offered(Endings.TakeHisHand)) return; if (G.Enemies?.Peeky is { } he) { he.HandOut = false; if (Unseen(he.Transform ? he.Transform.position : c.Me)) he.Vanish(); } }

        static async Awaitable HisHand(StoryContext c)
        {
            var he = G.Enemies?.Peeky; var p = G.Player; if (he == null || p == null || !Is(Eight)) return; c.S.Place("peeky", he.Transform); bool taken = false, gone = false; void Did(string what) { if (what == "led_taken") taken = true; else if (what == "let_go") gone = true; } Ev.PeekyDid += Did; c.OnLeave(() => Ev.PeekyDid -= Did);
            c.Beside(async b => { b.Sfx("applause_to_one", House, .5f); await b.Wait(10.6f); b.Caption("cap_hands_one_pair", House, 4f); for (int i = 0; i < 3; i++) { b.Sfx("clap_one", House, .3f - i * .07f, .96f - i * .03f); await b.Wait(1.2f + i * .5f); } }); // a house that empties: one pair of hands, slower, and then not that
            await c.Until(() => Flat(he.Transform.position, BeforeSeven) < .5f || Leaves5(c), 16f); float yaw = StoryContext.At("studio_plinth_7").Yaw; if (Flat(he.Transform.position, BeforeSeven) < .6f || Unseen(he.Transform.position)) he.Teleport(BeforeSeven, yaw); he.LookAt(null); he.SetPose("hand_out", .9f); c.Sfx("cloth_move", he.Transform.position + Vector3.up, .4f); await c.Wait(.6f); he.HandOut = true; bool said = false;
            using (c.Goal("goto", "d_studio_gen", WayOut + Vector3.right * 1.6f, 1f))
                while (!Leaves5(c))
                {
                    await c.Frame(); if (gone && !taken) { gone = false; await c.Until(() => Leaves5(c), 1.6f); if (!Leaves5(c)) await Offered5(c, he, yaw); continue; } if (!taken) continue; taken = false; gone = false;
                    // The fingers close round his, careful of the bandage. Either they know which way they want to go, or nobody does.
                    G.Player?.Shake(.05f, .3f); if (c.TakeHand()) { await c.ByHand(); c.Mute(.9f, .15f); c.Sfx("applause_cut", House, .7f); await c.Wait(1.4f); var bag = c.S.Point("bag", c.Me + Vector3.up * .9f - Flatten(p.LookDir) * .25f, Quaternion.identity); c.S.Place("nell", bag); c.OnLeave(() => c.S.Place("nell", null)); await c.Say("e7_doll_01"); await c.Wait(1.1f); return; }
                    float held = 0f; while (!gone && held < 13f && !Leaves5(c)) { held += c.Dt; if (!said && held > 3.2f) { said = true; await Quiet(c, 3f); await c.Say("e7_danny_18"); } await c.Frame(); }
                }
            await c.Wait(.3f);
        }
        /// <summary>He goes back to his place, turns his back to her, and holds it out again. Nothing is lost, and nobody explains it.</summary>
        static async Awaitable Offered5(StoryContext c, IPeeky he, float yaw)
        {
            if (he.HandHeld) return; if (he.State != PeekyState.Display) he.State = PeekyState.Display; he.LookAt(null); if (Flat(he.Transform.position, BeforeSeven) > .3f) { he.LeadTo(BeforeSeven); await c.Until(() => Flat(he.Transform.position, BeforeSeven) < .35f || Leaves5(c), 9f); he.Teleport(BeforeSeven, yaw); } he.SetPose("hand_out", .7f); await c.Wait(.5f); he.HandOut = true;
        }
    }
}
