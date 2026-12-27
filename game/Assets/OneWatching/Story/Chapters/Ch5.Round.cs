using System;
using System.Collections.Generic;
using UnityEngine;
namespace OneWatching
{
    // c5.21. Twenty to five. Nobody. The mall has been closed as one closes a mall: properly, by somebody who likes the work. It is worse than the dark.
    public sealed partial class Ch5
    {
        static readonly string[] display = { "look_over_shoulder", "arms_crossed", "head_turn", "present", "look_up", "stand" }; const string Courts = "chair_up_";
        static readonly List<GameObject> putAway = new();

        static void RoundSetup(StoryContext c)
        {
            Night(c, Is("roof_signal") ? "roof_signal" : "gallery_s", LightPreset.Generator, MusicState.None); if (G.Enemies?.Peeky is { } he && (he.Transform == null || Unseen(he.Transform.position, 1.6f))) he.Vanish(); Stripped(c);
            // It hangs where it belongs, wherever he may have put it down.
            if (G.Things?.Def(Handle) != null && G.Things.Where(Handle) is ThingAt.Lies or ThingAt.Gone or ThingAt.Other) G.Things.Place(Handle); Tidy(c); Packed(c);
        }
        static void RoundEnd(StoryContext c) { c.HasWith(Handle); if (c.Get("phone_delivered", 0) == 0) c.Delivered(4, 41); c.Done(); }

        static void SideBySide(StoryContext c) { LapCones.Lie(c); foreach (var (id, at, _) in LapCones.Fallen(c)) if (G.World?.Prop(id) is { } cone && cone) LapCones.Topple(cone, at, 90f); }
        /// <summary>Everything stands where it stood yesterday evening. What Danny has knocked over still lies there, but side by side, with the tips in one direction: that is Danny's, and somebody has tidied it without putting it away.</summary>
        static void Tidy(StoryContext c)
        {
            SideBySide(c);
            if (Is("bellamys_window_r")) { float yaw = StoryContext.At("bellamys_window_r").Yaw; for (int n = 1; n <= 6; n++) { if (G.World?.Prop("pedestal_" + n) is not { } stand || !stand) continue; var top = stand.transform.position; if (Physics.Raycast(top + Vector3.up * 1.6f, Vector3.down, out var h, 1.7f, ~0, QueryTriggerInteraction.Ignore) && h.point.y < top.y + 1f) top = h.point; Figure("window_" + n, top, yaw + (n % 3 - 1) * 14f, display[n - 1], MannequinState.Prop, n); } }
            Chairs(c);
        }
        /// <summary>The chairs of the food court stand on the tables, legs up. The real ones wait inside until this part of the night is over; what is left on the tables is gone.</summary>
        static void Chairs(StoryContext c)
        {
            if (G.Layout == null || G.World == null) return; var tables = new List<Vector3>(); foreach (var p in G.Layout.Props) if (p.Type == "food_table") tables.Add(p.Pos); if (tables.Count == 0) return; int n = 0;
            foreach (var p in G.Layout.Props)
            {
                bool chair = p.Type == "food_chair"; if (!chair && p.Type is not ("fries_small" or "popcorn_spill" or "papers_scatter" or "cup_soda") || p.Id == null) continue; Vector3 table = default; float best = 1.3f; foreach (var t in tables) { float d = Flat(t, p.Pos); if (d < best && Mathf.Abs(t.y - p.Pos.y) < 1.2f) { best = d; table = t; } } if (best >= 1.3f) continue;
                var real = G.World.Prop(p.Id); if (!real || !real.activeSelf) continue; if (chair) { n++; var side = Flatten(p.Pos - table) * .42f; var up = Thing(c, "food_chair", table + side + Vector3.up * 1.2f, p.Yaw, Courts + n); if (!up) continue; if (up.TryGetComponent<Rigidbody>(out var b)) b.isKinematic = true; up.transform.SetPositionAndRotation(table + side + Vector3.up * 1.2f, Quaternion.Euler(0f, YawTo(side, Vector3.zero), 0f) * Quaternion.Euler(0f, 0f, 180f)); }
                real.SetActive(false); putAway.Add(real);
            }
            c.OnLeave(BackOnTheFloor);
        }
        static void BackOnTheFloor() { foreach (var g in putAway) if (g) g.SetActive(true); putAway.Clear(); }
        static void ChairsDown() { for (int n = 1; n < 60; n++) if (G.World?.Prop(Courts + n)) G.World.Despawn(Courts + n); }

        static Layout.Anchor Bed(StoryContext c) => G.Layout != null && G.Layout.Camps.TryGetValue(c.Get("camp", "sofa"), out var a) ? a : StoryContext.At("camp_sofa");
        /// <summary>His camp, packed: the bag rolled and strapped, the bottle beside it, and the little mouse he let run on the car park, wound up.</summary>
        static void Packed(StoryContext c)
        {
            var b = Bed(c); Vector3 lies = b.Pos + b.Rot * new Vector3(0f, .02f, .35f); foreach (var id in new[] { "his_bed", "his_water", "his_bed_2", "bag_strap", "bag_strap_2" }) G.World?.Despawn(id); string roll = AssetCatalog.Has<GameObject>("sleeping_bag_rolled") ? "sleeping_bag_rolled" : "folded_stack";
            Thing(c, roll, lies, b.Yaw + 90f, "his_bed"); Thing(c, "cargo_strap", lies + Vector3.up * .13f, b.Yaw, "bag_strap"); Thing(c, AssetCatalog.Has<GameObject>("water_bottle") ? "water_bottle" : "cup_soda", lies + b.Rot * new Vector3(-.5f, 0f, 0f), b.Yaw, "his_water");
            if (c.NG) { Vector3 second = lies + b.Rot * new Vector3(0f, 0f, .42f); Thing(c, roll, second, b.Yaw + 90f, "his_bed_2"); Thing(c, "cargo_strap", second + Vector3.up * .13f, b.Yaw, "bag_strap_2"); }
            if (G.Things?.Def(Mouse) != null && !G.Things.Has(Mouse)) G.Things.Place(Mouse, lies + b.Rot * new Vector3(.46f, 0f, .06f), b.Yaw + 200f);
        }

        static async Awaitable LastRound(StoryContext c)
        {
            c.Objective("c5_21_ui_01", "main_doors", "c5_21_ui_01_hint"); bool took = HasIt(Handle), buzzed = false; var camp = Bed(c).Pos + Vector3.up * .25f;
            c.Beside(async b => { await Noticed(b, () => camp, 5f, .6f, 22f); await Quiet(b); if (b.First("c5_21_danny_02")) await b.Say("c5_21_danny_02"); });
            c.Beside(async b => { while (!b.Near(camp, 6f)) await b.Wait(.3f); for (int n = 0; n < 2; n++) { await b.Until(() => b.Near(camp, 5f) && GameInput.IdleSeconds > 3f); await LittleRound(b); await b.Wait(14f); } });
            // Beside the doors stands something that was not there. It is for somebody, and it is clean.
            Vector3 stand = Is("pose_doors") ? StoryContext.Up("pose_doors", .4f) : StoryContext.Up("main_doors", .4f); c.Beside(async b => { await Noticed(b, () => stand, 7f, .8f, 18f); await Quiet(b); if (b.First("c5_21_danny_01")) await b.Say("c5_21_danny_01"); });
            c.Beside(ChairPushedIn);
            // The message has waited eight hours for one bar. It buzzes once, and the phone stays in the pocket: he does not have to look, he knows what it says.
            async Awaitable Buzz(float after) { if (buzzed) return; buzzed = true; if (!c.Speedrun) await c.Wait(after); if (c.Get("phone_delivered", 0) == 0) c.Delivered(4, 41); }
            if (!took) { await c.Fetch(Handle); if (HasIt(Handle)) await Buzz(1.1f); }
            if (c.Room != "entrance") await c.EnterRoom("entrance", "main_doors"); await Buzz(.6f);
            // Whoever has not looked at it says it here: it is the only thing in the hall that is new.
            c.Glance(stand, .3f, 1.6f); if (!c.Speedrun) await c.Wait(1.4f); await Quiet(c); if (c.First("c5_21_danny_01")) await c.Say("c5_21_danny_01"); c.Done();
        }
        /// <summary>The mouse runs one small circle on the floor in front of his bed, and stops where it began.</summary>
        static async Awaitable LittleRound(StoryContext c)
        {
            if (G.Things?.Where(Mouse) != ThingAt.Lies || G.Things.Object(Mouse) is not { } m || !m || Flat(m.transform.position, c.Me) > 7f) return; var t = m.transform; Vector3 from = t.position, centre = from + t.right * .32f; var turn = t.rotation; int hum = c.Loop("toy_windup_loop", t, .35f, 9f);
            for (float s = 0f; s < 4.6f && m && G.Things.Where(Mouse) == ThingAt.Lies; s += c.Dt) { float k = s / 4.6f; k = k < .8f ? k * 1.1f : Mathf.Lerp(.88f, 1f, 1f - (1f - (k - .8f) / .2f) * (1f - (k - .8f) / .2f)); var q = Quaternion.Euler(0f, 360f * k, 0f); t.SetPositionAndRotation(centre + q * (from - centre), q * turn); await c.Frame(); }
            G.Audio?.StopLoop(hum, .15f); if (m) c.Sfx("toy_rundown", t.position, .3f);
        }
        /// <summary>A minute without a step, and somewhere a chair is pushed in by half a finger. He is not in a hurry either.</summary>
        static async Awaitable ChairPushedIn(StoryContext c)
        {
            Vector3 at = c.Me; float still = 0f; while (true) { await c.Wait(.5f); if ((c.Me - at).sqrMagnitude > .04f) { at = c.Me; still = 0f; continue; } still += .5f; if (still < 60f) continue; var p = G.Player; Vector3 back = p != null ? -Flatten(p.LookDir) : Vector3.forward; c.Sfx("mannequin_scrape", c.Me + back * 11f + Vector3.up * .3f, .22f, 1.35f); return; }
        }
    }
}
