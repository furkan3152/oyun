using System;
using System.Collections.Generic;
using UnityEngine;
namespace OneWatching
{
    // What goes on in a mall while one is busy with oneself: seven people of wood in a window, a mascot on his round, and three things that pass once.
    public sealed partial class Ch1
    {
        // ---- Bellamy's window. Six on the low plinths, No. 7 on the floor beside the empty one, day and night in the same places
        static readonly string[] display = { "look_over_shoulder", "arms_crossed", "head_turn", "present", "look_up", "stand" };
        /// <summary>Seven people who have just stopped talking.</summary>
        static void Window(StoryContext c)
        {
            if (G.Enemies == null || G.Layout == null) return; for (int n = 1; n <= 6; n++) if (G.Enemies.Mannequin("window_" + n) == null && G.World?.Prop("pedestal_" + n) is { } plinth && plinth) Figure("window_" + n, plinth.transform.position + Vector3.up * Top(plinth), StoryContext.At("bellamys_window_r").Yaw + (n % 3 - 1) * 14f, display[n - 1], n);
            if (G.Enemies.Mannequin("window_7") == null) { var a = StoryContext.At("bellamys_window_r"); Figure("window_7", a.Pos, a.Yaw, "hand_on_hip", 7); }
        }
        static void Figure(string id, Vector3 at, float yaw, string pose, int number) { if (G.Enemies.SpawnMannequin(id, at, yaw, pose, number) is { } m) m.State = MannequinState.Prop; }
        static float Top(GameObject plinth) { float y = plinth.transform.position.y; float top = y; foreach (var r in plinth.GetComponentsInChildren<Renderer>()) top = Mathf.Max(top, r.bounds.max.y); return Mathf.Min(0.6f, top - y); }
        static IMannequin Seven => G.Enemies?.Mannequin("window_7");
        static void WindowAway() { for (int n = 1; n <= 7; n++) G.Enemies?.Despawn("window_" + n); }

        // ---- the mascot's afternoon
        static readonly string[] round = { "peeky", "corridor_g_sw", "info_desk", "corridor_g_se", "bench_w" };
        /// <summary>After the photo he stays downstairs: a slow round, and once he comes past whoever is there. He never crosses anybody's way and never follows.</summary>
        static void Waddle(StoryContext c) => c.Beside(async b =>
        {
            int at = b.Get("mascot_leg", 0); while (true)
            {
                await b.Wait(24f, 40f); var p = G.Enemies?.Peeky; if (p?.Transform == null || !p.Visible || G.Player == null || G.Player.Locked || Mathf.Abs(b.Me.y - p.Transform.position.y) > 2f) continue;
                string next = round[++at % round.Length]; b.Set("mascot_leg", at); Vector3 to = next == "peeky" ? PeekysPost : StoryContext.Pos(next) + new Vector3(1.2f, 0f, next == "info_desk" ? -1.6f : 1.2f); if (b.Near(to, 3f)) continue; p.State = PeekyState.Perform; p.LookAt(null); p.LeadTo(to);
                await b.Until(() => p.Transform == null || b.Near(p.Transform.position, 7f) || (p.Transform.position - to).magnitude < 1f, 24f); if (p.Transform == null || !b.Near(p.Transform.position, 7f) || !b.First("mascot_waved")) continue; p.LookAt(G.Player?.Transform); p.SetPose("wave", 0.5f); await b.Wait(3.2f); p.SetPose("idle", 0.6f); p.LookAt(null); p.LeadTo(to);
            }
        });

        // ---- once each, for whoever happens to be there
        static void Passing(StoryContext c)
        {
            c.Beside(Rack); if (G.Layout != null && G.Layout.Has("ew_site")) c.Beside(Boards); c.Beside(LastScreening);
        }
        static async Awaitable Once(StoryContext c, string what, string anchor, float near, float far) { await c.Until(() => !c.Get("passed_" + what, false) && G.Player != null && !G.Player.Locked && !c.S.Speaking && c.Near(StoryContext.Pos(anchor), far) && !c.Near(StoryContext.Pos(anchor), near)); await c.Wait(2f); c.Set("passed_" + what, true); }
        /// <summary>A long rail of coats comes through the shop by itself and out through the back. Somebody is pushing it; one sees his feet.</summary>
        static async Awaitable Rack(StoryContext c)
        {
            await Once(c, "rack", "bellamys_center", 2f, 16f); var from = StoryContext.Pos("hide_fitting_1") + new Vector3(4.6f, 0f, -3f); string rear = G.World?.Door("d_bell_rear") != null ? "d_bell_rear" : "d_bell_toys"; var door = G.World?.Door(rear); Vector3 to = door?.Position ?? StoryContext.Pos("bellamys_counter") + Vector3.forward * 2.4f;
            var man = c.Person("man", "rack_pusher", from, 90f); var rail = c.Spawn("garment_rail_long", from, 0f, "rolling_rack"); if (!Here(man) || !rail) return; Sit(rail); int wheels = c.Loop("trolley_roll", rail.transform, 0.5f, 16f); man.Play("carry"); c.Beside(b => b.Walk(man, to, 1.05f)); await c.Frame(); float t = 0f;
            while (Here(man) && t < 34f && (man.Transform.position - to).magnitude > 1.5f) { t += c.Dt; Push(rail.transform, man.Transform); await c.Frame(); }
            door?.Open(0.6f); for (float k = 0; k < 1.6f && Here(man); k += c.Dt) { rail.transform.position += man.Transform.forward * (1.05f * c.Dt); man.Transform.position += man.Transform.forward * (0.6f * c.Dt); await c.Frame(); }
            G.Audio?.StopLoop(wheels, 0.3f); G.World?.Despawn("rolling_rack"); G.Enemies?.Despawn("rack_pusher"); c.Sfx("door_far", to, 0.4f); await c.Wait(0.5f); door?.Close(1.1f);
        }
        static void Push(Transform rail, Transform man) => rail.SetPositionAndRotation(man.position + man.forward * 1.55f, Quaternion.Euler(0, man.eulerAngles.y + 90f, 0));
        /// <summary>A contractor with a ladder on his shoulder goes behind the boards of the East Wing. From tomorrow on it is his.</summary>
        static async Awaitable Boards(StoryContext c)
        {
            await Once(c, "boards", "corridor_g_e", 5f, 24f); Vector3 from = StoryContext.Pos("corridor_g_se"), sill = StoryContext.Pos("corridor_g_e") + Vector3.right * 2.2f; var man = c.Person("man", "contractor", from, 60f); if (!Here(man)) return; var load = c.Spawn("ladder_fold", from, 0f, "contractor_load"); if (load) { Sit(load); Pin(load, man.Transform, man.Transform.position + Vector3.up * 1.3f + man.Transform.right * 0.28f, man.Transform.rotation * Quaternion.Euler(90f, 0f, 0f)); }
            await c.Walk(man, sill, 1.2f); c.Sfx("knock_soft", sill + Vector3.up * 1.4f, 0.6f); man.Play("look"); await c.Until(() => !c.Near(sill, 14f), 30f); if (c.Near(sill, 14f)) { await c.Until(() => !(G.Player?.Sees(man.Transform.position + Vector3.up, 0.1f) ?? false) || !c.Near(sill, 14f), 60f); } // they open to him, and not to a man with a camera at his heels
            var door = G.World?.Door("d_ew_site"); if (!c.Near(sill, 14f)) { door?.MoveTo(0.7f, 0.8f); await c.Wait(1f); await c.Walk(man, StoryContext.Pos("ew_site") + Vector3.right * 1.6f, 1.3f); door?.MoveTo(0f, 0.6f); } G.World?.Despawn("contractor_load"); G.Enemies?.Despawn("contractor"); c.Sfx("door_far", sill, 0.5f);
        }
        /// <summary>The last film of the house is over. Five people come out, and nobody talks.</summary>
        static async Awaitable LastScreening(StoryContext c)
        {
            await Once(c, "cinema", "cinema_box", 4f, 26f); if (Mathf.Abs(c.Me.y - StoryContext.Pos("cinema_box").y) > 2f) return; string[] who = { "old_man", "young_woman", "father", "old_woman", "man" }; Vector3 from = StoryContext.Pos("cinema_box") + new Vector3(-2.4f, 0f, 1.2f), to = StoryContext.Pos("gallery_n") + new Vector3(4f, 0f, 0.4f); var door = G.World?.Door("d_cinema_hall"); if (door is { IsOpen: false }) door.Open(0.9f); var all = new List<ICharacter>();
            for (int i = 0; i < who.Length; i++) { var p = c.Person(who[i], "last_show_" + i, from, 180f); if (!Here(p)) continue; all.Add(p); float side = i % 2 * 0.7f; p.MoveTo(to + new Vector3(i * 0.8f, 0f, side), 0.95f + i % 3 * 0.12f); await c.Wait(1.3f, 2.4f); }
            await c.Until(() => all.TrueForAll(p => !Here(p) || !p.Moving), 40f); foreach (var p in all) G.Enemies?.Despawn(p.Id);
        }
    }
}
