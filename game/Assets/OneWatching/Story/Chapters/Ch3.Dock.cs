using System;
using UnityEngine;
namespace OneWatching
{
    // c3.21. The biggest hope of the night, and nobody has suggested it to him. Behind the door is no yard. It is good packing, in his size.
    public sealed partial class Ch3
    {
        static IDoor Dock => G.World?.Door("d_dock"); static float DockUp => Dock?.Openness ?? 0f;
        /// <summary>For Setup: the can is in both hands, as a scene after the dock needs it.</summary>
        static void WithCan(StoryContext c) { if (EngineOn || Fuelled || G.Things?.Def(NightWork.Can) == null) return; c.HasWith(NightWork.Can); G.Player?.Hold(NightWork.Can); }
        /// <summary>A plate or a sheet that somebody has screwed to whatever is in front of an anchor, at the height of his eyes.</summary>
        static Vector3 Plate(StoryContext c, string type, string id, string anchor, float right, float up)
        {
            var a = StoryContext.At(anchor); var from = a.Pos + a.Rot * new Vector3(right, up, 0f); bool hit = Physics.Raycast(from, a.Forward, out var h, 5f, ~0, QueryTriggerInteraction.Ignore); var at = hit ? h.point + h.normal * .012f : from + a.Forward * 1.4f; c.Spawn(type, at, hit ? Quaternion.LookRotation(h.normal).eulerAngles.y : a.Yaw + 180f, id, true); return at;
        }

        static void DockSetup(StoryContext c)
        {
            Below(c, "generator_door", MusicState.Unease); OpeningWaits(c); ArchiveClaps(c);
        }

        /// <summary>Far in, beside the open crate: nobody has unloaded it. The dock has only its place.</summary>
        static Vector3 CanInside => By("trailer_crate_8", .75f, -.1f); static bool CanIsInside => G.Things?.Object(NightWork.Can) is { } o && o && G.World?.RoomAt(o.transform.position) == "trailer";
        /// <summary>For Setup of every scene below until he has it. Somebody who carried it off himself finds it where he left it.</summary>
        static void CanWaits(StoryContext c)
        {
            if (HasDiesel(c) || G.Layout == null || !G.Layout.Has("trailer_crate_8") || G.Things?.Def(NightWork.Can) is not { } def) return; var o = G.Things.Object(NightWork.Can); if (o && (Flat(o.transform.position, def.Pos) > .6f || InView(o.transform.position + Vector3.up * .2f))) return; G.Things.Place(NightWork.Can, CanInside, 200f);
        }
        static async Awaitable TheDock(StoryContext c)
        {
            if (c.Early) { await c.Wait(.5f); return; }
            // He looks for an engine and finds a gauge. Whoever comes to the bay first has found the answer before the question.
            bool knows = false; var plate = Plate(c, "sign_dock_note", "plate_dock", "generator_fuel", .75f, 1.5f); c.Spot("plate_dock", plate, "ui_note_paper", _ => { knows = true; Reads(c, "c3_21_note_01", null); }, 0f, 2f, once: false);
            void Gauge(string id) { if (id == "engine_fuel") knows = true; } Ev.Interacted += Gauge; c.OnLeave(() => Ev.Interacted -= Gauge); bool InBay() => Among(c.Room, "loading trailer");
            c.Objective("c3_01_obj", "generator_fuel", "c3_01_obj_hint"); using (c.Goal("goto", "generator_fuel", StoryContext.Pos("generator_fuel"), 1.4f)) await c.Until(() => knows || InBay() || HasDiesel(c) || c.Near("generator_fuel", 1.6f));
            c.Objective("c3_21_ui_01", "dock_can", "c3_21_ui_01_hint"); c.SideRoom("boiler"); c.Beside(Behind);
            using (c.Goal("goto", "loading_center", StoryContext.Pos("loading_center"), 2f)) await c.Until(() => InBay() || HasDiesel(c));
            // It is not where the plate says. He looks at the empty place, and then there is only one place left where it can be.
            if (CanIsInside && !HasDiesel(c))
            {
                c.Beside(async b => { await b.Until(() => Among(b.Room, "loading") && b.Near("dock_can", 7f)); if (DockUp < .3f && b.First("c3_21_danny_06")) { await b.Wait(.4f); await Quiet(b); await b.Say("c3_21_danny_06"); } });
                c.Objective("c3_21_ui_01", "dock_hoist", "c3_21_ui_02_hint"); c.Beside(async b => { float t = 0f; while (DockUp < .3f && !HasDiesel(b)) { await b.Frame(); if (Among(b.Room, "loading")) t += b.Dt; if (t > 38f) { t = -50f; G.UI?.Toast(StoryContext.T("c3_21_ui_02_hint"), 6f); } } }); c.Beside(Feet);
                while (!HasDiesel(c) && !(Dock?.Passable ?? true)) { using var chain = c.Goal("interact", NightWork.GrilleSpot + "d_dock", StoryContext.Up("dock_hoist", 1.2f), 1.5f); await c.Until(() => HasDiesel(c) || (Dock?.Passable ?? true), 6f); }
            }
            if (G.Things?.Def(NightWork.Can) != null) await c.Fetch(NightWork.Can); if (c.First("c3_06_danny_03")) c.Beside(async b => { await b.Wait(1.2f); await Quiet(b); await b.Say("c3_06_danny_03"); });
            // With the can or with the can standing on the far side of the door: he has left the bay.
            bool Taken() { if (HasDiesel(c)) return true; var o = G.Things?.Object(NightWork.Can); return !o || !Among(G.World?.RoomAt(o.transform.position), "loading trailer"); }
            while (InBay() || !Taken()) { if (!Taken()) { await c.Fetch(NightWork.Can); await c.Frame(); } /* he can hang it back on its hook: then it is fetched once more */ using (c.Goal("goto", "svc_s_mid", StoryContext.Pos("svc_s_mid"), 1.6f)) await c.Until(() => !InBay() || !Taken()); } c.Done();
        }

        /// <summary>Behind the pallets. It walks while the chain runs and stands when the chain stands, so his own hands are the clock.</summary>
        static async Awaitable Behind(StoryContext c)
        {
            await c.Until(() => Among(c.Room, "loading")); var one = Figure("dock_one", By("loading_crates", -.6f, -3.1f), 180f, "stand"); if (one == null) return; one.Speed = c.ByDiff(.8f, 1f, 1.15f); float last = DockUp, still = 9f; bool told = false, first = DockUp < .05f; var home = one.Transform.position;
            while (true)
            {
                await c.Frame(); if (atSill) { if (one.State != MannequinState.Prop) one.State = MannequinState.Prop; continue; } float now = DockUp; still = Mathf.Abs(now - last) > .0004f ? 0f : still + c.Dt; last = now; bool chain = still < .35f && Among(c.Room, "loading") && c.Near("dock_hoist", 2.6f);
                var want = chain ? MannequinState.Hunting : MannequinState.Prop; if (one.State != want) { if (want == MannequinState.Prop) first = false; else one.Lethal = !first; one.State = want; } // while he learns what it does, it does not take hold
                if (!told && !chain && still > .5f && still < 3f && Flat(one.Transform.position, home) > 1.5f) { told = true; c.Caption("c3_21_cap_02", one.Transform.position + Vector3.up, 2.6f); c.Sfx("mannequin_scrape", one.Transform.position, .35f); }
            }
        }

        static bool atSill;
        /// <summary>He is at the far end, the can is there, and the only way out is a metre high. One link of the chain, and under the door stand two feet. Whoever goes towards them with his eyes on them can duck past: they are only feet. Whoever looks at the crate once more finds the sill empty, and it stands at the hoist, its hand on the chain he has hauled.</summary>
        static async Awaitable Feet(StoryContext c)
        {
            atSill = false; c.OnLeave(() => atSill = false); Vector3 sill = StoryContext.Pos("dock_door"), under = By("dock_door", -.45f, .6f), chain = StoryContext.Pos("dock_hoist"), hoist = By("dock_hoist", .95f, -.5f); if (c.Speedrun || G.Enemies == null) return;
            await c.Until(() => Among(c.Room, "trailer") && Flat(c.Me, sill) > 8f && !InView(under + Vector3.up * .3f)); var one = G.Enemies?.Mannequin("dock_one"); if (one == null || Shown(one.Transform.position)) return;
            await c.Wait(.5f); await c.Until(() => !InView(under + Vector3.up * .3f) && !InView(under + Vector3.up * .8f)); if (!Among(c.Room, "trailer") || Flat(c.Me, under) < 3f) return; atSill = true; one.State = MannequinState.Prop; one.SetPose("stand"); one.Teleport(under, 180f); c.Sfx("chain_link", StoryContext.Up("dock_hoist", 1.6f), 1f); c.Caption("c3_21_cap_03", StoryContext.Up("dock_hoist", 1.4f), 2.6f); await c.Wait(.5f); c.Sfx("mannequin_hand", under + Vector3.up * .4f, .9f);
            bool saw = false; float away = 0f; while (Among(c.Room, "trailer")) { await c.Frame(); bool now = InView(under + Vector3.up * .3f) && Flat(c.Me, under) < 11f; if (now && !saw && c.Looking(under + Vector3.up * .4f, 20f)) { saw = true; c.S.Progress(); } away = saw && !now ? away + c.Dt : 0f; if (away > .9f && Flat(c.Me, under) > 1.6f) break; }
            await c.Until(() => !InView(under + Vector3.up * .5f) && !InView(hoist + Vector3.up) && Flat(c.Me, hoist) > 1.2f, 30f); if (InView(under + Vector3.up * .5f) || InView(hoist + Vector3.up)) return; one.SetPose("reach"); one.Teleport(hoist, YawTo(hoist, chain)); c.Sfx("chain_link", hoist + Vector3.up * 1.5f, .8f);
        }

        // ---- the trailer: runs beside every scene below, because the chain can be hauled at any time
        static async Awaitable Trailer(StoryContext c)
        {
            var open = PropAt("trailer_crate_open_1", StoryContext.Pos("trailer_crate_8")); Vector3 shape = open + Vector3.up * .5f; if (c.NG) c.Spawn("smartphone", shape + new Vector3(.16f, -.06f, .05f), 12f, "shape_phone", true);
            c.Beside(async b => { while (true) { await b.Wait(5f, 11f); if (Among(b.Room, "trailer") || Among(b.Room, "loading") && b.Near("dock_door", 5f)) b.Sfx("roof_tick", StoryContext.Up("trailer_mid", 1.4f) + new Vector3(0f, 0f, b.Roll("scene", -3f, 3f)), .35f); } });
            c.Beside(async b =>
            {
                await b.Until(() => Among(b.Room, "loading") && b.Near("dock_hoist", 3.2f) && DockUp < .1f); if (b.First("c3_21_danny_01")) { await b.Wait(.7f); await Quiet(b); if (DockUp < .15f) await b.Say("c3_21_danny_01"); }
            });
            await c.Until(() => DockUp > .3f); if (c.First("c3_21_danny_02")) { await Noticed(c, () => StoryContext.Up("dock_door", .7f) + Vector3.back * 2.4f, 7f, .4f, 24f); await Quiet(c); await c.Say("c3_21_danny_02"); }
            await c.Until(() => Among(c.Room, "trailer")); if (c.First("c3_21_cap_01")) c.Caption("c3_21_cap_01", StoryContext.Up("trailer_mid", 2.4f), 3f);
            // He looks at it the way one looks at good work. Then he looks at it.
            if (c.First("c3_21_danny_03")) { await Noticed(c, () => shape, 3.4f, 1.3f, 20f); await Quiet(c); await c.Say("c3_21_danny_03"); }
            if (c.First("c3_21_danny_04")) { await c.Wait(2.4f); await Noticed(c, () => shape, 3.4f, .8f, 20f); await c.Until(() => !c.S.Speaking); c.Mute(.7f, .5f); await c.Wait(.9f); await c.Say("c3_21_danny_04"); await c.Wait(2.2f); c.Mute(0f, 3f); }
            // For the count: he holds the phone up in front of it.
            await c.Until(() => (G.Player?.IsFilming ?? false) && Flat(shape, c.Me) < 2.4f && c.Looking(shape, 22f)); if (c.First("c3_21_chat_01")) { await c.Wait(1.4f); c.Chat("c3_21_chat_01"); }
        }
    }
}
