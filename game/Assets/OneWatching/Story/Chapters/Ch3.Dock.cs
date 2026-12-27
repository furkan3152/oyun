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

        static async Awaitable TheDock(StoryContext c)
        {
            if (c.Early) { await c.Wait(.5f); return; }
            // He looks for an engine and finds a gauge. Whoever comes to the bay first has found the answer before the question.
            bool knows = false; var plate = Plate(c, "sign_dock_note", "plate_dock", "generator_fuel", .75f, 1.5f); c.Spot("plate_dock", plate, "ui_note_paper", _ => { knows = true; Reads(c, "c3_21_note_01", null); }, 0f, 2f, once: false);
            void Gauge(string id) { if (id == "engine_fuel") knows = true; } Ev.Interacted += Gauge; c.OnLeave(() => Ev.Interacted -= Gauge); bool InBay() => Among(c.Room, "loading trailer");
            c.Objective("c3_01_obj", "generator_fuel", "c3_01_obj_hint"); using (c.Goal("goto", "generator_fuel", StoryContext.Pos("generator_fuel"), 1.4f)) await c.Until(() => knows || InBay() || HasDiesel(c) || c.Near("generator_fuel", 1.6f));
            c.Objective("c3_21_ui_01", "dock_can", "c3_21_ui_01_hint"); c.SideRoom("boiler"); c.Beside(Behind);
            using (c.Goal("goto", "loading_center", StoryContext.Pos("loading_center"), 2f)) await c.Until(() => InBay() || HasDiesel(c));
            if (G.Things?.Def(NightWork.Can) != null) await c.Fetch(NightWork.Can); if (c.First("c3_06_danny_03")) c.Beside(async b => { await b.Wait(1.2f); await Quiet(b); await b.Say("c3_06_danny_03"); });
            // With the can or with the can standing on the far side of the door: he has left the bay.
            bool Taken() { if (HasDiesel(c)) return true; var o = G.Things?.Object(NightWork.Can); return !o || !Among(G.World?.RoomAt(o.transform.position), "loading trailer"); }
            using (c.Goal("goto", "svc_s_mid", StoryContext.Pos("svc_s_mid"), 1.6f)) await c.Until(() => !InBay() && Taken()); c.Done();
        }

        /// <summary>Behind the pallets. It walks while the chain runs and stands when the chain stands, so his own hands are the clock.</summary>
        static async Awaitable Behind(StoryContext c)
        {
            await c.Until(() => Among(c.Room, "loading")); var one = Figure("dock_one", By("loading_crates", -.6f, -3.1f), 180f, "stand"); if (one == null) return; one.Speed = c.ByDiff(.8f, 1f, 1.15f); float last = DockUp, still = 9f; bool told = false; var home = one.Transform.position;
            while (true)
            {
                await c.Frame(); float now = DockUp; still = Mathf.Abs(now - last) > .0004f ? 0f : still + c.Dt; last = now; bool chain = still < .35f && Among(c.Room, "loading") && c.Near("dock_hoist", 2.6f);
                var want = chain ? MannequinState.Hunting : MannequinState.Prop; if (one.State != want) one.State = want;
                if (!told && !chain && still > .5f && still < 3f && Flat(one.Transform.position, home) > 1.5f) { told = true; c.Caption("c3_21_cap_02", one.Transform.position + Vector3.up, 2.6f); c.Sfx("mannequin_scrape", one.Transform.position, .35f); }
            }
        }

        // ---- the trailer: runs beside every scene below, because the chain can be hauled at any time
        static async Awaitable Trailer(StoryContext c)
        {
            var open = PropAt("trailer_crate_open_1", StoryContext.Pos("trailer_crate_8")); Vector3 shape = open + Vector3.up * .5f; if (c.NG) c.Spawn("smartphone", shape + new Vector3(.16f, -.06f, .05f), 12f, "shape_phone", true);
            c.Beside(async b => { while (true) { await b.Wait(5f, 11f); if (Among(b.Room, "trailer") || Among(b.Room, "loading") && b.Near("dock_door", 5f)) b.Sfx("roof_tick", StoryContext.Up("trailer_mid", 1.4f) + new Vector3(0f, 0f, UnityEngine.Random.Range(-3f, 3f)), .35f); } });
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
