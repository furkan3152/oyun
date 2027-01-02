using System;
using UnityEngine;
namespace OneWatching
{
    // The middle of the lap. Behind the third corner nobody is behind him any more.
    public sealed partial class Ch5
    {
        const string Turned5 = "loop_turned"; /** 0 not yet or over, 1 he comes from in front, 2 after him into the corridor, 3 he is at the door */ sealed class TurnState { public int Step; public bool Tried; public bool On => Step > 0; }
        static readonly string[] wing = { "exit_corridor", "exit_lobby", "first_aid", "wc_f" };
        static bool InWing(StoryContext c) { foreach (var r in wing) if (c.Room == r) return true; return false; }
        static Vector3 ExitHand => StoryContext.Pos("exit_door");

        /// <summary>
        /// Steps behind him, and then none. He comes from in front, along the gallery Danny has to take, with his arms open and in no hurry: he knows the building. Between them a door stands open under a green sign, and there is morning in it.
        /// The bar gives five centimetres, as it did in the evening, and outside hangs a chain. So there is the one thing nobody does in a chase: step aside into the dark and let him go by. He walks to the door as well. He lays a hand on it, and looks at the light, as if he had never thought of it. Behind his back is the way out of here.
        /// </summary>
        static async Awaitable Turn5(StoryContext c, IPeeky he, Lap lap, TurnState turn, string gift, Action hunt)
        {
            if (c.Get(Turned5, false)) return; Vector3 ahead = By("gallery_s", -5f, 0f), corner = By("gallery_s", 12.6f, -.1f), mouth = StoryContext.Pos("exit_corridor_start"); bool Him(Vector3 at, float near) => he.Transform && Flat(he.Transform.position, at) < near;
            await c.Until(() => lap.Passed(1)); if (!await c.Until(() => lap.Passed(2) || he.State == PeekyState.Chase && he.Transform && Flat(c.Me, corner) < 7.5f && Flat(c.Me, ahead) > 14f && Flat(he.Transform.position, c.Me) > 3f && Unseen(he.Transform.position, 1.6f) && Unseen(ahead, 1.6f)) || lap.Passed(2)) return;
            turn.Step = 1; lap.Rests = true; he.PermanentChase = false; he.Appear(ahead, YawTo(ahead, corner), PeekyState.Display); he.SetPose("cover_tear"); he.Lethal = true; he.LookAt(G.Player.Transform); foreach (var id in new[] { "d_exit_corr", "d_exit_lobby" }) if (G.World?.Door(id) is { Locked: false } d) d.Open(.8f);
            c.Beside(Pulls5(turn)); bool told = false; void Again() { bool stood = turn.Step == 3; turn.Step = 0; lap.Rests = false; c.Keep(Turned5, true); if (told) c.Objective("c5_02_ui_01"); if (gift == "hide+" && c.Room == "wc_f") return; /* there he knocks */ c.Music(MusicState.Chase); hunt(); if (stood) he.SpeedScale = c.ByDiff(.88f, .92f, .96f); /* he has looked at the light, and it takes him a while to be as angry again */ }
            // First one hears that there is nobody behind him. Then who is in front.
            await c.Wait(.25f); c.Sfx("peeky_clap", ahead + Vector3.up * 1.4f, 1f); c.Caption("cap_clap_one", ahead + Vector3.up); he.SpeedScale = c.ByDiff(1f, 1.12f, 1.25f); he.LeadTo(By("gallery_s", 8.6f, .6f));
            while (!InWing(c))
            {
                await c.Frame(); if (!he.Transform) { Again(); return; } float d = Flat(he.Transform.position, c.Me); if (d < 3.2f || Flat(c.Me, corner) > 11f || lap.Passed(2) || Him(By("gallery_s", 8.6f, .6f), .6f)) { Again(); return; } // he has run into his arms, or back the way he came: then it is a chase as before
            }
            // In here he does not run. There is only one door at the end, and he has the key.
            turn.Step = 2; he.SpeedScale = c.ByDiff(.95f, 1.05f, 1.2f); float near = 0f; foreach (var to in new[] { mouth, StoryContext.Pos("exit_corridor_mid"), By("exit_door", -6f, -3.5f) }) { he.LeadTo(to); while (!Him(to, .9f)) { await c.Frame(); near = Seen5(c, he, 4.6f) ? near + c.Dt : Mathf.Max(0f, near - c.Dt); if (near > c.ByDiff(1.2f, .9f, .6f) || Gone5(c, he)) { Again(); return; } } }
            bool there = c.Room is "exit_lobby" or "exit_corridor"; if (there) { he.LookAt(G.Player.Transform); c.Sfx("lens_focus", he.Transform.position + Vector3.up * 2f, 1f); await c.Wait(c.ByDiff(2.2f, 1.5f, .9f)); if (!(c.Room is "first_aid" or "wc_f")) { Again(); return; } }
            turn.Step = 3; he.LookAt(null); c.Music(MusicState.None, 2.5f); float seen = 0f; while (true)
            {
                foreach (bool door in new[] { true, false })
                {
                    Vector3 at = door ? ExitHand : StoryContext.Pos("wc_f_lobby"); he.SpeedScale = 1.1f; if (!door && G.World?.Door("d_wc_f") is { IsOpen: false } w) w.OpenBy(.7f, .6f); he.Care("quiet", at + Vector3.up * 1.15f + (door ? Vector3.right * .9f : Vector3.zero), door ? c.ByDiff(13f, 10f, 8f) : 8f); bool hand = false; float since = c.Now;
                    while (he.State == PeekyState.Caring && c.Now - since < 40f)
                    {
                        await c.Frame(); if (!hand && Him(at, 1.7f)) { hand = true; if (door) { c.Sfx("chain_link", ExitHand + Vector3.up, .5f); c.Sfx("peeky_hum", ExitHand + Vector3.up * 1.6f, .8f); c.Caption("cap_hum_three", ExitHand); if (!told) { told = true; c.S.Progress(); c.ObjectiveAt("c5_02_ui_03", mouth); } } }
                        seen = Seen5(c, he, 7f) || Flat(he.Transform.position, c.Me) < 6f && G.Player.NoiseLevel > .6f ? seen + c.Dt : Mathf.Max(0f, seen - c.Dt); if (seen > c.ByDiff(.7f, .5f, .35f) || Gone5(c, he)) { Again(); return; }
                    }
                }
            }
        }
        /// <summary>He has him before his eyes, and near.</summary>
        static bool Seen5(StoryContext c, IPeeky he, float near) { if (!he.Transform || G.Player == null) return true; var eye = he.Transform.position + Vector3.up * 2f; var to = G.Player.EyePos - eye; to.y = 0f; return to.magnitude < near && Vector3.Angle(he.Transform.forward, to) < 70f && G.Player.VisibleFrom(eye) && (G.World?.CanSee(eye, G.Player.EyePos) ?? true); }
        /// <summary>He is out of this wing again, or well on his way there.</summary>
        static bool Gone5(StoryContext c, IPeeky he) => !InWing(c) && !c.Near(StoryContext.Pos("exit_corridor_start"), 4f) || he.Transform && c.Me.x < he.Transform.position.x - 15f && c.Room == "exit_corridor";
        /// <summary>He throws himself at the bar. It was the same this evening, when it was funny.</summary>
        static Func<StoryContext, Awaitable> Pulls5(TurnState turn) => async b =>
        {
            await b.Until(() => turn.Step >= 2 && Flat(b.Me, ExitHand) < 1.7f); turn.Tried = true; var bar = ExitHand + new Vector3(1.1f, 1.05f, 0f); b.Sfx("door_push_bar", bar, 1f); G.World?.Door("d_exit")?.OpenBy(.05f, .15f); G.Player?.Shake(.35f, .35f); b.Sfx("chain_run", bar, .9f); b.Caption("cap_chain", bar); await b.Wait(.7f); b.Sfx("chain_link", bar, .7f); b.Sfx("birds_first", bar + Vector3.right * 6f, .3f);
        };
        /// <summary>The way for a tester through all this.</summary>
        static async Awaitable Bot5Turn(StoryContext c, IPeeky he, TurnState turn)
        {
            Vector3 dark = StoryContext.Pos("first_aid_bed") + Vector3.right * .9f; int Now() => c.Room == "first_aid" && !(turn.Step == 3 && he.Transform && Flat(he.Transform.position, ExitHand) < 2.4f) ? turn.Step == 1 || !turn.Tried ? 1 : Flat(c.Me, dark) < 1.6f ? 3 : 2 : turn.Step == 3 ? 4 : turn.Tried ? 2 : 1;
            while (turn.On)
            {
                int now = Now(); using var g = now switch { 1 => c.Goal("goto", "exit_door", ExitHand, 1.2f), 2 => c.Goal("goto", "first_aid_bed", dark, 1.2f), 3 => c.Goal("wait", "he_goes_by"), _ => c.Goal("goto", "exit_corridor_start", StoryContext.Pos("exit_corridor_start"), 1.2f) }; await c.Until(() => !turn.On || Now() != now, 20f);
            }
        }
    }
}
