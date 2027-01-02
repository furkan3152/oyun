using System;
using UnityEngine;
namespace OneWatching
{
    // c4.25: the steps overhead have had a place all night. There is a chair at every place he trusted, and beside every chair a bucket of popcorn that nobody has touched.
    public sealed partial class Ch4b
    {
        static readonly string[] chairs = { "cat_chair_fountain", "cat_chair_camp", "cat_chair_wc", "cat_chair_bell" }, buckets = { "cat_ring_popcorn_bucket_1", "cat_ring_popcorn_bucket_2", "cat_ring_popcorn_bucket_3", "cat_home_popcorn_bucket_1" };
        static bool OverTheCeiling(StoryContext c) => c.Me.y > StoryContext.Pos("cat_chair_bell").y - 1f; static bool OnTheRoof(StoryContext c) => c.Me.y > StoryContext.Pos("roof_hatch").y - 1f;

        static void AboveSetup(StoryContext c)
        {
            Night(c, "lift_b_e_door", 1); G.Enemies?.CalmAll(); GoesUnseen(); if (c.Loading) G.World?.StandLift("B"); Vector3 last = PropAt("cat_home_folding_chair_1", Off("cat_chair_bell", 0f, 1f));
            if (c.NG && G.World != null && !G.World.Prop("chair_beside")) c.Spawn("folding_chair", last + StoryContext.At("cat_chair_bell").Rot * Vector3.right * .72f, StoryContext.At("cat_chair_bell").Yaw + 176f, "chair_beside", true); // for two
            // his bed lies where he slept, and somebody has pulled it straight
            if (G.World != null && !G.World.Prop("his_bed")) { var bed = G.Layout != null && G.Layout.Camps.TryGetValue(c.Get("camp", "sofa"), out var camp) ? camp : StoryContext.At("camp_sofa"); c.Spawn(AssetCatalog.Has<GameObject>("sleeping_bag") ? "sleeping_bag" : "folded_stack", bed.Pos + bed.Rot * new Vector3(0f, .02f, .35f), bed.Yaw + 90f, "his_bed", true); }
        }
        static void AboveEnd(StoryContext c) { G.Enemies?.CalmAll(); if (He is { } p) { p.EyesOn = true; p.SpeedScale = 1f; } GoesUnseen(); if (Unseen(PropAt("ew_court_table_long_1", Vector3.down * 90f))) G.Enemies?.SeatFigures("family", null); if (G.Player != null) G.Player.ForceCrouch = false; }

        static async Awaitable Above(StoryContext c)
        {
            c.Objective("c4_25_ui_01", "lift_b_e_door", "c4_25_ui_01_hint"); Climb(c); await c.Until(() => OverTheCeiling(c)); c.Objective("c4_25_ui_01", "cat_chair_bell"); c.Music(MusicState.None, 4f); bool sat = false, tub = false;

            foreach (var id in buckets) { var at = PropAt(id, Vector3.down * 90f) + Vector3.up * .25f; c.Beside(async b => { await Noticed(b, at, 2.1f, .7f); if (tub) return; tub = true; await Quiet(b); if (b.First("full_to_the_rim")) await b.Say("c4_25_danny_02"); }); }
            var bed = Off("cat_chair_camp", 0f, 1.6f, -.6f); c.Beside(async b => { await Noticed(b, bed, 3f, .9f, 34f); await b.Wait(.8f); await Quiet(b); if (b.First("my_bed")) await b.Say("c4_25_danny_01"); }); c.Beside(b => FarBelow(b));

            var seat = PropAt("cat_home_folding_chair_1", Off("cat_chair_bell", 0f, 1f)); var sit = c.Spot("last_chair", seat + Vector3.up * .5f, "co3_04_ui_05", _ => c.Beside(async b => { await LastChair(b, seat); sat = true; }), 0f, 2f); c.Extras("last_chair", sit);
            foreach (var id in chairs) using (c.Goal("goto", id, StoryContext.Pos(id), 1.2f)) await c.Until(() => OnTheRoof(c) || !OverTheCeiling(c) && c.S.BeatTime > 400f || c.Near(id, 1.5f) || sat);
            if (!sat && !OnTheRoof(c)) using (c.Goal("interact", "last_chair", sit.Focus, 1.6f)) await c.Until(() => sat || OnTheRoof(c) || !c.Near("cat_chair_bell", 7f)); c.Objective("c4_25_ui_01", "plant_ladder");
            if (c.Speedrun) c.Beside(async b => { await b.Until(() => b.Near("plant_ladder", 4f) || OnTheRoof(b)); b.Question("c4_09_chat_01", 4f); }); // the scene on the roof is cut there, her question is not
            using (c.Goal("goto", "roof_hatch", StoryContext.Pos("roof_hatch"), 1.6f)) await c.Until(() => OnTheRoof(c)); c.Done(); await Quiet(c);
        }

        /// <summary>The button without a number. It has been pressed more often than all the others together.</summary>
        static void Climb(StoryContext c)
        {
            string Storey() { string best = "B"; float d = float.MaxValue; foreach (var (s, a) in stops) { float f = Mathf.Abs(StoryContext.Pos(a).y - c.Me.y); if (f < d) { d = f; best = s; } } return best; }
            // The button he needs is the one on the floor where he is now: he may have gone for a walk since.
            c.Beside(async b => { while (!OverTheCeiling(b)) { var here = Storey(); bool Gone() => !InLift(b) && Storey() != here; Ride(b, here == "G" ? "lift_g_door" : here == "F" ? "lift_f_door" : "lift_b_e_door", here == "G" ? "d_lift_g" : here == "F" ? "d_lift_f" : "d_lift_b_e", () => "lift_" + Storey() + "_to_C", () => OverTheCeiling(b) || Gone()); await b.Until(() => OverTheCeiling(b) || Gone()); await b.Frame(); } });
            c.Beside(async b => { while (!OverTheCeiling(b)) { await b.Until(() => InLift(b)); await b.Until(() => !InLift(b) || GameInput.IdleSeconds > 18f); if (InLift(b) && Button("lift_" + Storey() + "_to_C") is { Enabled: true } blank) { b.Anim("desk_reach"); blank.OnInteract(); await b.Wait(5f); } } });
        }
        static readonly (string storey, string anchor)[] stops = { ("B", "lift_b_e_door"), ("G", "lift_g_door"), ("F", "lift_f_door") };

        /// <summary>He sits down on it, to see. It is the best seat in the house, and that is the bad part.</summary>
        static async Awaitable LastChair(StoryContext c, Vector3 seat)
        {
            using (c.Freeze("chair", true))
            {
                await c.Stroll(Vector3.Lerp(StoryContext.Pos("cat_chair_bell"), seat, .8f), 1f); c.Sfx("cloth_move", c.Me + Vector3.up * .6f, .6f); if (G.Player != null) G.Player.ForceCrouch = true; c.OnLeave(() => { if (G.Player != null) G.Player.ForceCrouch = false; }); c.Anim("sit"); c.Glance(Off("cat_chair_bell", 0f, 6f, -4.5f), .4f, 3.5f); await c.Wait(3.2f);
                await Quiet(c); await c.Say("c4_25_danny_03"); await c.Wait(c.Speedrun ? .4f : 2.6f); if (G.Player != null) G.Player.ForceCrouch = false; c.Anim("idle"); c.Sfx("cloth_move", c.Me + Vector3.up * .8f, .5f);
            }
        }

        /// <summary>Ten metres down, small, somebody sets a cone straight. Whoever looks for too long is looked at.</summary>
        static async Awaitable FarBelow(StoryContext c)
        {
            var p = He; if (p == null) return; Vector3 at = Off("cat_chair_fountain", -6f, 15.2f, -10f), cone = at + new Vector3(.9f, 0f, .35f); if (G.World != null && !G.World.Prop("far_cone") && Unseen(cone, .4f)) c.Spawn("traffic_cone", cone, 0f, "far_cone"); // north of the moving stairs: there one looks down to the floor, past two storeys
            await c.Until(() => c.Near("cat_chair_fountain", 7f)); if (!Unseen(at)) await c.Until(() => Unseen(at), 20f); if (p.State != PeekyState.Dormant || !Unseen(at)) return;
            p.Appear(at, YawTo(at, cone), PeekyState.Display); p.Lethal = false; p.EyesOn = false; p.SpeedScale = .7f; c.OnLeave(() => { if (He is { } h) { h.EyesOn = true; h.SpeedScale = 1f; } }); float stared = 0f, since = c.Now; bool raised = false; Vector3 Head() => p.Transform ? p.Transform.position + Vector3.up * 1.7f : at;
            // the cone twice, until it is straight enough for him; then the floor, from there along the glass and back. The bucket has stood there all the time
            Vector3 pail = at + new Vector3(-1.1f, 0f, -.7f); if (G.World != null && !G.World.Prop("far_bucket") && Unseen(pail, .6f)) c.Spawn("mop_bucket", pail, 200f, "far_bucket");
            c.Beside(async b => { for (int i = 0; i < 2 && !raised; i++) { await Deed(b, p, "cone", i % 2 == 0 ? cone : cone + Vector3.right * .05f, 3.4f, () => raised); await b.Until(() => raised, 4f); } for (int i = 0; i < 12 && !raised; i++) { if (i % 4 == 0) b.Sfx("water_splash", pail, .3f, 1.1f); await Deed(b, p, "mop", at + new Vector3(-1.6f - 1.5f * (i % 8 < 4 ? i % 8 : 8 - i % 8), 0f, i % 2 * .5f), 5.5f, () => raised); } });
            while (c.Now - since < 90f && OverTheCeiling(c) && !OnTheRoof(c)) { await c.Frame(); if (p.Transform == null) return; if (!raised) { stared = c.Looking(Head(), 9f) && G.Player != null && G.Player.Sees(Head(), 0f) ? stared + c.Dt : Mathf.Max(0f, stared - c.Dt * .5f); if (stared < 5.5f) continue; raised = true; p.LeadTo(p.Transform.position); p.LookAt(G.Player?.Transform); p.EyesOn = true; c.Mute(.6f, .8f); since = c.Now - 78f; } else if (!c.Looking(Head(), 14f)) break; } // twelve seconds, or until somebody looks away first
            c.Mute(0f, 2f); p.LookAt(null); await c.Until(() => p.Transform == null || Unseen(p.Transform.position, 1.7f), 40f); p.Vanish(); if (Unseen(pail, .6f)) G.World?.Despawn("far_bucket"); await c.Wait(9f); if (!OnTheRoof(c)) { c.Sfx("trolley_roll", at, .3f); await c.Wait(14f); c.Sfx("lift_ding", StoryContext.Up("lift_g_door", 2.2f), .5f); }
        }
    }
}
