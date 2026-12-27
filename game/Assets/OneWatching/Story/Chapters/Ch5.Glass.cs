using System;
using System.Collections.Generic;
using UnityEngine;
namespace OneWatching
{
    // c5.03. It holds a mannequin. It does not hold two people. For once there is one way, and it goes down.
    public sealed partial class Ch5
    {
        static void GlassSetup(StoryContext c)
        {
            Night(c, "atrium_glass", LightPreset.Blackout, MusicState.None); Stripped(c); if (c.Loading) { c.Dial(ShutterDial.FirstLight, false, ShutterDial.FirstLight); HandleOnShaft(c); Tidy(c); } else Chairs(c); if ((G.World?.Hazards?.GlassCrack ?? 1f) < .3f) G.World.Hazards.CrackGlassFloor(.3f, GlassMiddle);
            if (G.Enemies?.Peeky is not { } he) return; he.PermanentChase = false; if (he.Transform == null || !he.Visible) { Vector3 at = Edge(c.Me - Flatten(GlassMiddle - c.Me) * 4f, 2f); he.Appear(at, YawTo(at, GlassMiddle), PeekyState.Display); } he.Lethal = false; he.State = PeekyState.Display; he.LookAt(G.Player?.Transform);
        }
        static void GlassEnd(StoryContext c)
        {
            if (G.Player != null) G.Player.ForceCrouch = false; if (G.World?.Hazards is { GlassBroken: false } h) { if (c.Loading) h.GlassIsGone(); else h.ShatterGlassFloor(); } c.Set(GlassGone, true); G.Enemies?.Peeky?.Vanish(); ChairsDown(); if (c.Me.y > StoryContext.Pos("chapel_center").y + 2f) G.Player?.Teleport(StoryContext.Pos("chapel_center"), 0f); c.Mute(0f, 3f); c.Done();
        }

        static async Awaitable TheGlass(StoryContext c)
        {
            var he = G.Enemies?.Peeky; var h = G.World?.Hazards; var p = G.Player; if (he == null || h == null || p == null) return; c.Done(); c.Mute(.7f, .5f); c.OnLeave(() => { if (G.Player != null) G.Player.ForceCrouch = false; }); c.S.Place("peeky", he.Transform); float steps = Mathf.Max(.3f, h.GlassCrack); Vector3 was = c.Me; bool begged = false;
            // Every step is one more line. He does the last two metres on hands and knees without having decided to.
            c.Beside(async b => { float walked = 0f; while (!h.GlassBroken) { await b.Frame(); bool on = OnGlass(b.Me); p.ForceCrouch = on; walked += on ? Flat(b.Me, was) : 0f; was = b.Me; if (walked < .55f) continue; walked = 0f; steps = Mathf.Min(.9f, steps + .06f); h.CrackGlassFloor(steps, b.Me); } });

            bool both = false; while (!both)
            {
                if (!OnGlass(c.Me)) { both = await HeWaitsOnIt(c, he); if (both) break; }
                // He comes to the rim and stops. He has understood something, or it looks like that.
                Vector3 rim = Edge(he.Transform.position), me = c.Me; if (Flat(he.Transform.position, me) > 12f && Unseen(he.Transform.position)) { rim = Edge(me - Flatten(p.LookDir) * 6f); he.Teleport(rim + Flatten(rim - GlassMiddle) * 1.4f, YawTo(rim, GlassMiddle)); }
                he.SetPose("stand", .3f); he.LeadTo(rim); await c.Until(() => Flat(he.Transform.position, rim) < .5f || !OnGlass(c.Me), 7f); if (!OnGlass(c.Me)) continue; he.LookAt(p.Transform); he.SetPose("lean", .5f); c.Sfx("foot_glass", rim, .7f, .7f); c.Sfx("glass_stress", rim, 1f);
                using (c.Goal("look", "peeky", he.Transform.position + Vector3.up * 1.6f)) { if (!begged) { begged = true; await c.Say("c5_03_danny_01", 0f, .2f); } else await c.Wait(1f); }
                // One foot in the air. As long as Danny is still, so is he; as long as nobody moves, nothing happens. Then somebody moves.
                me = c.Me; using (c.Goal("goto", null, GlassMiddle, .5f)) await c.Until(() => Flat(c.Me, me) > .22f, c.Speedrun ? 1.5f : 7f); if (!OnGlass(c.Me)) continue; both = true;
                if (c.NG) { c.Sfx("glass_crack", me, .9f); h.CrackGlassFloor(.93f, me); c.Sfx("foot_glass", rim, .5f); me = c.Me; await c.Until(() => Flat(c.Me, me) > .5f, 4f); } // the second night it holds for one more step
                Vector3 onto = Vector3.MoveTowards(rim, GlassMiddle, 1.15f); he.SetPose("stand", .15f); he.LeadTo(onto); await c.Wait(.45f);
            }
            c.Sfx("foot_glass", he.Transform.position, 1f, .6f); h.CrackGlassFloor(.97f, he.Transform.position); c.Mute(.95f, .15f); c.SayOver("c5_03_danny_02"); await c.Wait(1.05f); await Falls(c, he, h);
        }

        /// <summary>Whoever goes round it: every lamp in the building is out, and in the middle of the grey square he stands and waits. The glass speaks under him. Nobody comes to fetch Danny for quite a while. True: they are on it together.</summary>
        static async Awaitable<bool> HeWaitsOnIt(StoryContext c, IPeeky he)
        {
            foreach (var id in heads) PlanLamps.Set(id, 0f); he.LookAt(null); if (!OnGlass(he.Transform.position)) { if (Unseen(he.Transform.position) && Unseen(GlassMiddle)) he.Appear(GlassMiddle, YawTo(GlassMiddle, c.Me), PeekyState.Display); else he.LeadTo(GlassMiddle); } he.Lethal = false; he.LookAt(G.Player.Transform);
            using (c.Goal("goto", "atrium_glass", StoryContext.Pos("atrium_glass"), 1f)) { float creak = 0f; for (float t = 0f; t < 40f; t += c.Dt) { if (OnGlass(c.Me)) return OnGlass(he.Transform.position); if ((creak -= c.Dt) < 0f) { creak = 5.5f; c.Sfx("glass_stress", GlassMiddle, .5f); } await c.Frame(); } }
            // Then he does come, takes him by the sleeve and walks him back, carefully, as one walks somebody home.
            for (int i = 0; i < 3 && !OnGlass(c.Me); i++)
            {
                if (G.Player.HidingIn != null) { await c.Until(() => G.Player.HidingIn == null || OnGlass(c.Me), 20f); if (G.Player.HidingIn != null) G.Player.LeaveHiding(); } he.LookAt(null); var from = Behind5(c); if (Flat(he.Transform.position, c.Me) > 14f && Unseen(from)) he.Teleport(from, YawTo(from, c.Me)); for (float t = 0f; t < 24f && Flat(he.Transform.position, c.Me) > 1.3f && !OnGlass(c.Me); t += .5f) { he.LeadTo(c.Me); await c.Wait(.5f); } if (OnGlass(c.Me)) return OnGlass(he.Transform.position); if (Flat(he.Transform.position, c.Me) < 1.7f) break;
            }
            await WalkedHome(c, he); return true;
        }
        static Vector3 Behind5(StoryContext c) { var back = c.Me - Flatten(G.Player.LookDir) * 5f; return G.World != null && G.World.CanSee(c.Me + Vector3.up, back + Vector3.up) ? back : c.Me; }
        static async Awaitable WalkedHome(StoryContext c, IPeeky he)
        {
            using var hold = c.Freeze("sleeve", true); c.Sfx("peeky_fur", c.Me + Vector3.up, .7f); c.Sfx("cloth_move", c.Me + Vector3.up, .8f); he.SetPose("hold_hand_walk", .3f); var way = new List<Vector3>(); if (Mathf.Abs(c.Me.y - GlassMiddle.y) > 1.5f || G.World == null || !G.World.TryPath(c.Me, GlassMiddle, way) || way.Count < 2) { await c.Fade(1f, .6f); Vector3 near = StoryContext.Pos("atrium_glass"); G.Player.Teleport(near, YawTo(near, GlassMiddle)); way.Clear(); way.Add(GlassMiddle); await c.Wait(.8f); await c.Fade(0f, .6f); }
            foreach (var p in way) for (float t = 0f, most = Flat(p, c.Me) / 1.2f + 2f; t < most && Flat(p, c.Me) > .25f && !(OnGlass(c.Me, -1f)); t += c.Dt) { var d = Flatten(p - c.Me); c.MoveBody(d * (1.2f * c.Dt)); he.Teleport(c.Me + Vector3.Cross(Vector3.up, d) * .75f + d * .2f, YawTo(Vector3.zero, d)); await c.Frame(); } he.SetPose("stand", .2f);
        }

        /// <summary>Five metres. He sees the grey roof go away above him, and a big head that looks down over the edge of it and comes after him.</summary>
        static async Awaitable Falls(StoryContext c, IPeeky he, IHazards h)
        {
            var p = G.Player; using var hold = c.Freeze("fall"); Vector3 land = StoryContext.Pos("chapel_center"); c.Hush(); c.Mute(0f, .02f); h.ShatterGlassFloor(); if (On(Cfg.ReduceFlicker)) c.Beside(b => b.Fade(.5f, .3f)); p.LookAt(c.Me + Vector3.up * 5f + Flatten(he.Transform.position - c.Me) * 1.2f, .3f); c.Sfx("cloth_move", c.Me, 1f, 1.2f);
            Vector3 over = land - c.Me; over.y = 0f; float v = .5f; for (float t = 0f; t < 1.7f && c.Me.y > land.y + .2f; t += c.Dt) { v += 9.8f * c.Dt; c.MoveBody(Vector3.down * (v * c.Dt) + over * Mathf.Min(1f, c.Dt)); if (t > .3f && he.Transform) he.Teleport(he.Transform.position + Vector3.down * ((v - 2.9f) * c.Dt), he.Transform.eulerAngles.y); await c.Frame(); }
            p.Shake(1f, .5f); c.Sfx("body_fall", land, 1f); await c.Fade(1f, .05f); c.Sfx("glass_debris", land + Vector3.up, .8f); he.Vanish(); p.Teleport(land, 0f); c.Mute(1f, .12f); G.Game?.AddPanic(20f); await c.Wait(c.Speedrun ? .2f : 2.6f);
        }
    }
}
