using System;
using System.Collections.Generic;
using UnityEngine;
namespace OneWatching
{
    // c1.09 : do whatever you want. And then the only place in this building that he will ever call safe, chosen with his own feet
    public sealed partial class Ch1
    {
        /// <summary>Where he sleeps: "sofa", "ballpit" or "cinema", the keys of "camps" in layout.json. The night comes back to it three times.</summary>
        public const string Camp = "camp";
        static readonly string[] beds = { "sofa", "ballpit", "cinema" };
        static Layout.Anchor BedAt(string which)
        {
            if (G.Layout != null && G.Layout.Camps.TryGetValue(which, out var a)) return a; if (which != "sofa") return StoryContext.At(which == "ballpit" ? "play_ballpit" : "cinema_seat");
            var couch = G.World?.Prop("coffee_sofa_1"); var bar = StoryContext.At("coffee_counter"); if (!couch) return bar; return new Layout.Anchor { Id = "camp_sofa", Storey = bar.Storey, Room = bar.Room, Yaw = couch.transform.eulerAngles.y, Pos = couch.transform.position + couch.transform.forward * 1.2f };
        }
        /// <summary>A sleeping bag, a bottle and his backpack. The same three things under the same names all night.</summary>
        static void MakeCamp(StoryContext c, string which)
        {
            c.Set(Camp, which); NoCamp(); var b = BedAt(which); var turn = Quaternion.Euler(0, b.Yaw, 0); Vector3 lies = b.Pos + turn * new Vector3(0f, 0.02f, 0.35f); Sit(c.Spawn(Made("sleeping_bag", "folded_stack"), lies, b.Yaw + 90f, "his_bed", keep: true)); Sit(c.Spawn(Made("water_bottle", "cup_soda"), lies + turn * new Vector3(-0.55f, 0f, 0.3f), b.Yaw, "his_water", keep: true));
            Vector3 bag = b.Pos + turn * new Vector3(0.75f, 0f, 0.1f); if (G.Things?.Def("backpack") == null) { Sit(c.Spawn("backpack", bag, b.Yaw + 20f, "his_bag", keep: true)); return; } if (G.Things.Where("backpack") is ThingAt.With) return; if (which == "sofa") G.Things.Place("backpack"); else G.Things.Place("backpack", bag, b.Yaw + 20f);
        }
        static void NoCamp() { G.World?.Despawn("his_bed"); G.World?.Despawn("his_water"); G.World?.Despawn("his_bag"); }
        static string Made(string prop, string standIn) => AssetCatalog.Has<GameObject>(prop) ? prop : standIn;
        /// <summary>Until he has put it down it is on his back, and nowhere else.</summary>
        static void BagOnHisBack(StoryContext c) { if (c.Get(Camp, "") != "") return; NoCamp(); if (G.Things?.Def("backpack") != null && G.Things.Where("backpack") is ThingAt.Hook or ThingAt.Lies) G.Things.Take("backpack"); }

        // ---- c1.09
        static async Awaitable Yours(StoryContext c)
        {
            if (c.Speedrun) { await YoursBrief(c); return; }
            int used = 0, looked = 0; float busy = 0f; c.Objective("c1_09_ui_01", null, "c1_09_ui_01_hint"); if (!c.Loading) await c.Wait(0.8f); c.ChatAt((1f, "c1_09_chat_01"), (7f, "c1_09_chat_02"), (10f, "c1_09_chat_03"), (31f, "c1_09_chat_06"), (52f, "c1_09_chat_18")); c.Viewers(9, 14f); await c.Say("c1_09_danny_01");
            void Did() { used++; busy = c.Now + 5f; c.Viewers(used switch { 1 => 43, 2 => 188, 3 => 231, _ => 256 }, used == 2 ? 20f : 14f); c.S.Progress(); }
            Vector3 pop = StoryContext.Up("cinema_popcorn", 1.1f) - StoryContext.At("cinema_popcorn").Forward * -0.5f, pit = StoryContext.Up("play_ballpit", 0.8f), desk = StoryContext.Up("info_desk", 1.1f), glass = StoryContext.Up("atrium_glass", 0.6f); bool popped = false, jumped = false, slid = false; int spoke = 0;
            var toys = new List<StorySpot>
            {
                c.Spot("popcorn", pop, "story_ui_popcorn", s => { c.Anim("eat_popcorn"); c.Sfx("popcorn_scoop", pop); if (popped) return; popped = true; Did(); G.Game?.AddItem("popcorn"); c.Beside(b => b.Say("c1_09_danny_02")); c.ChatAt((2f, "c1_09_chat_05")); c.ChatLater("c1_09_chat_17", 30f); }, once: false),
                c.Spot("ballpit", pit, "story_ui_jump", s => { bool first = !jumped; jumped = true; c.Beside(b => Cannonball(b, first)); if (first) Did(); }, 0f, 3f, false),
                c.Spot("pa_mic", desk, "c1_09_ui_02", s => { int n = spoke++; if (n == 0) Did(); if (n < 2) c.Beside(b => Mic(b, n)); else c.Sfx("pa_feedback", desk); }, 0f, 2.4f, false),
                c.Spot("sock_slide", glass, "story_ui_slide", s => { bool first = !slid; slid = true; c.Beside(b => Slide(b, first)); if (first) Did(); }, 0f, 2.6f, false),
            };
            bool forty = false; c.Beside(async b => { await b.Until(() => b.S.Count.Shown >= 40 && !b.S.Speaking); forty = true; b.Chat("c1_09_chat_04"); await b.Say("c1_09_danny_07"); });
            var statue = StoryContext.Up("peeky_statue", 2f); c.Beside(async b => { await b.LookAt(statue, 1.2f, 16f); b.Chat("c1_09_chat_15"); });
            c.Beside(async b => { while (true) { await b.Idle(20f); if (popped && !b.S.Speaking && G.Player is { Locked: false }) { b.Anim("eat_popcorn"); await b.Wait(1.6f); b.Anim("smile_soft", 0.6f); } await b.Until(() => GameInput.IdleSeconds < 3f); } });
            var grille = G.World?.Door("d_playhouse"); if (grille != null) Prints.Put(c, ("c1_09_note_01", grille.Position + Vector3.up * 1.3f, 3.6f)); // it has hung a metre off the floor for years
            c.Beside(b => DarkShops(b, () => looked++)); c.Beside(Stray);

            // two of the four. Whoever does nothing at all has had a long day
            string bed = null; bool Tired() => bed == null && GameInput.IdleSeconds > 180f;
            while (used < 2 && !Tired())
            {
                int k = !popped ? 0 : spoke == 0 ? 2 : !jumped ? 1 : 3; using var g = c.Goal("interact", toys[k].Id, toys[k].Focus, toys[k].Range); int was = used; await c.Until(() => used > was || Tired()); await c.Until(() => c.Now > busy && !c.S.Speaking, 14f);
            }
            // then he looks at places differently: which of these is a bed?
            var places = new StorySpot[beds.Length]; for (int i = 0; i < beds.Length; i++) { string which = beds[i]; var at = BedAt(which); places[i] = c.Spot("bed_" + which, at.Pos + Quaternion.Euler(0, at.Yaw, 0) * Vector3.forward * 0.4f + Vector3.up * 0.45f, "c1_09_ui_05", _ => bed ??= which, 0f, 2.7f, true, () => bed == null && G.Player is { Locked: false } && c.Now > busy); }
            c.Objective("c1_09_ui_01", G.Layout != null && G.Layout.Has("camp_sofa") ? "camp_sofa" : null, "c1_09_ui_01_hint"); c.Vote("tw_q_bed", new[] { "tw_o_sofa", "tw_o_pit", "tw_o_row" }, (b, w) => { if (bed == null) b.Objective("c1_09_ui_01", new[] { "camp_sofa", "camp_pit", "camp_row" }[w], "c1_09_ui_01_hint"); }); float from = c.Now; using (c.Goal("interact", places[0].Id, places[0].Focus, places[0].Range)) await c.Until(() => bed != null || Tired() || c.Now - from > 180f && !c.S.Speaking && G.Player is { Locked: false } && GameInput.IdleSeconds > 25f);
            await c.Until(() => !c.S.Speaking && G.Player is { Locked: false }, 12f); await Bed(c, bed ?? "sofa", bed == null); c.Viewers(306, 9f); await c.Until(() => c.S.Count.Shown >= 290 && forty && !c.S.Speaking, 26f);
            c.Chat("c1_09_chat_16"); await c.Wait(3f); c.Anim("look_at_camera"); await c.Say("c1_09_danny_08"); c.Probe("all_of_it", used > 2 || looked > 1); c.Done(); await c.Wait(2f);
        }
        /// <summary>He unrolls the bag, puts the bottle where his hand will look for it, and stands there like somebody who has built a house.</summary>
        static async Awaitable Bed(StoryContext c, string which, bool byHimself)
        {
            var at = BedAt(which); var turn = Quaternion.Euler(0, at.Yaw, 0); using var hold = c.Freeze("bed"); Vector3 stand = at.Pos + turn * new Vector3(0.1f, 0f, -0.55f);
            if (byHimself && !c.Near(at.Pos, 4f)) { await c.Fade(1f, 0.8f); G.Player?.Teleport(stand, at.Yaw); await c.Wait(0.8f); await c.Fade(0f, 0.8f); } // nobody wanted anything from him for three minutes
            else await c.Stroll(stand); if (G.Player?.Transform) G.Player.Transform.rotation = turn; View(c, stand, at.Yaw + 180f, 1.2f, 3.2f);
            c.Anim("crouch_idle", 0.5f); await c.Wait(0.6f); c.Sfx("bag_drop", at.Pos, 0.6f); await c.Wait(0.9f); c.Sfx("cloth_move", at.Pos, 0.9f); await c.Wait(0.35f); MakeCamp(c, which); c.Sfx("cloth_move", at.Pos, 0.6f, 0.85f); await c.Wait(1.1f); c.Sfx("put_down", at.Pos, 0.45f); await c.Wait(0.9f);
            if (byHimself) { c.Anim("sit", 0.6f); await c.Wait(6f); } c.Anim("get_up", 0.3f); await c.Wait(1f); c.Anim("idle", 0.4f); c.EndShot(1.1f); c.Sfx("put_down", at.Pos, 0.2f); c.S.Progress();
        }

        /// <summary>The camera of this chapter, from a side where nothing stands between it and him.</summary>
        static Transform View(StoryContext c, Vector3 danny, float yaw, float blend, float distance)
        {
            Vector3 head = danny + Vector3.up * 1.6f; foreach (float turn in sides) { Vector3 eye = danny + Quaternion.Euler(0, yaw + turn, 0) * new Vector3(0.45f, 2.7f, distance); if (G.World == null || G.World.CanSee(head, eye)) return c.Held(danny, yaw + turn, blend, distance); } return c.Held(danny, yaw, blend, 1.8f);
        }
        static readonly float[] sides = { 0f, 40f, -40f, 80f, -80f, 120f, -120f, 180f };

        static async Awaitable Cannonball(StoryContext c, bool first)
        {
            Vector3 pit = StoryContext.Pos("play_ballpit"); using (c.Freeze("ballpit", play: true))
            {
                if (first) { await c.Until(() => !c.S.Speaking, 3f); Vector3 to = pit - c.Me; to.y = 0; if (G.Player?.Transform && to.sqrMagnitude > 0.1f) G.Player.Transform.rotation = Quaternion.LookRotation(to); c.SayOver("c1_09_danny_03"); await c.Wait(1.9f); } // with great dignity, at the edge
                c.Anim("cannonball"); Vector3 d = pit + (pit - c.Me).normalized * 1.2f - c.Me; d.y = 0; for (float t = 0; t < 0.55f; t += c.Dt) { c.MoveBody(d * (c.Dt / 0.55f)); await c.Frame(); } c.Sfx("ballpit_splash", pit); G.Player?.Shake(0.4f, 0.3f);
                if (first) c.ChatAt((0.6f, "c1_09_chat_07"), (3f, "c1_09_chat_08"), (6f, "c1_09_chat_09"), (9f, "c1_09_chat_10")); await c.Wait(1.2f); c.Anim("get_up", 0.5f); c.Sfx("ballpit_splash", pit, 0.35f, 0.9f); await c.Wait(first ? 1.5f : 0.7f); c.Anim("idle", 0.5f); // getting out again takes him longer than getting in
            }
        }
        static async Awaitable Mic(StoryContext c, int n)
        {
            await c.Until(() => !c.S.Speaking, 4f); c.Sfx("pa_click", StoryContext.Up("info_desk", 1f)); string id = n == 0 ? "c1_09_danny_04" : "c1_09_danny_05"; if (c.NG) { c.Caption("c1_09_pa_01", null, 4f); c.Timeline((0.75f, () => c.Sfx("pa_answer", StoryContext.Up("gallery_n", 3f), 0.7f))); }
            await c.Say(id); if (n == 0) c.ChatLater("c1_09_chat_11", 0.8f); else c.ChatAt((1f, "c1_09_chat_12"), (2.6f, "c1_09_chat_13"));
        }
        static async Awaitable Slide(StoryContext c, bool first)
        {
            using (c.Freeze("slide", play: true))
            {
                if (first) { c.Anim("crouch_idle", 0.3f); c.Sfx("cloth_move", c.Me, 0.5f); await c.Wait(0.5f); c.Sfx("prop_drop", c.Me, 0.35f); await c.Wait(0.35f); c.Sfx("prop_drop", c.Me, 0.3f); await c.Wait(0.25f); c.ChatLater("c1_09_chat_14", 0.2f); } // the shoes come off for this
                Vector3 dir = StoryContext.Pos("chapel_glass_above") - c.Me; if (dir.sqrMagnitude < 1f) dir = G.Player?.LookDir ?? Vector3.forward; var body = SockSlide.Start(dir, 4.4f); if (G.Player?.Transform) G.Player.Transform.rotation = Quaternion.LookRotation(new Vector3(dir.x, 0, dir.z)); c.Anim("sock_slide"); int hiss = G.Audio?.Loop("sock_slide_loop", G.Player?.Transform, 0.8f) ?? -1; c.OnLeave(() => G.Audio?.StopLoop(hiss, 0.1f));
                if (first) c.Timeline((0.7f, () => c.TrySay("c1_09_danny_06"))); while (body.Moving) { var want = body.Step(c.Dt); var got = c.MoveBody(want); got.y = 0; if (want.magnitude > 1e-4f && got.magnitude < want.magnitude * 0.3f) break; await c.Frame(); }
                G.Audio?.StopLoop(hiss, 0.2f); c.Anim("idle", 0.3f);
            }
        }

        /// <summary>Whoever goes from window to window and looks in. There is nothing to find, and that is what he wants to know.</summary>
        static async Awaitable DarkShops(StoryContext c, Action looked)
        {
            string[] shops = { "toys_door", "volt_door", "arcade_door", "bellamys_door" }; var seen = new float[shops.Length]; while (true)
            {
                await c.Wait(0.25f); for (int i = 0; i < shops.Length; i++) { if (seen[i] < 0f) continue; var a = StoryContext.At(shops[i]); Vector3 inside = a.Pos + Vector3.forward * (Mathf.Sign(a.Pos.z) * 4f) + Vector3.up * 1.2f; seen[i] = c.Near(a.Pos, 3.4f) && c.Looking(inside, 26f) ? seen[i] + 0.25f : 0f; if (seen[i] < 1f) continue; seen[i] = -1f; looked(); }
            }
        }
        /// <summary>One of VoltHouse's vacuum cleaners was outside when the grille came down. It goes about its work, meets a shoe, and is bowed to.</summary>
        static async Awaitable Stray(StoryContext c)
        {
            Vector3 at = StoryContext.Pos("volt_door") + new Vector3(-0.8f, 0.01f, -2.4f); var go = c.Spawn("vacuum", at, 200f, "vacuum_out"); if (!go) return; Sit(go); var t = go.transform; int motor = c.Loop("vacuum_loop", t, 0.35f, 9f); var way = new List<Vector3>(); string[] stops = { "corridor_g_ne", "info_desk", "peeky_selfie", "atrium_center", "corridor_g_nw" }; int next = 0; bool bowed = false;
            while (true)
            {
                bool level = Mathf.Abs(c.Me.y - t.position.y) < 1.5f; Vector3 to = level && c.Near(t.position, 9f) && !bowed ? c.Me : G.Layout != null && G.Layout.Has(stops[next % stops.Length]) ? StoryContext.Pos(stops[next % stops.Length]) + Vector3.right * 1.6f : at; next++; way.Clear(); if (G.World == null || !G.World.TryPath(t.position, to, way) || way.Count < 2) { await c.Wait(3f); continue; }
                bool hit = false; for (int i = 1; i < way.Count && !hit; i++)
                    for (float limit = (way[i] - t.position).magnitude / 0.32f + 2f; limit > 0f; limit -= c.Dt)
                    {
                        Vector3 d = way[i] - t.position; d.y = 0f; if (d.magnitude < 0.15f) break; t.rotation = Quaternion.RotateTowards(t.rotation, Quaternion.LookRotation(d), 90f * c.Dt); t.position += Vector3.ClampMagnitude(t.forward * (0.32f * c.Dt), d.magnitude);
                        Vector3 shoe = c.Me - t.position; if (Mathf.Abs(shoe.y) < 1f) { shoe.y = 0f; if (shoe.magnitude < 0.42f) { hit = true; break; } } await c.Frame();
                    }
                if (!hit) { await c.Wait(1.5f, 4f); continue; }
                c.Sfx("vacuum_bump", t.position, 0.7f); await c.Wait(0.4f); c.Sfx("vacuum_chirp", t.position, 0.6f); if (!bowed && G.Player is { Locked: false } && !c.S.Speaking) { bowed = true; c.Anim(AssetCatalog.Has<AnimationClip>("danny_bow") ? "bow" : "shrug"); }
                var turned = t.rotation * Quaternion.Euler(0, 140f, 0); for (float k = 0; k < 1.6f; k += c.Dt) { t.rotation = Quaternion.RotateTowards(t.rotation, turned, 95f * c.Dt); await c.Frame(); } for (float k = 0; k < 3f; k += c.Dt) { t.position += t.forward * (0.3f * c.Dt); await c.Frame(); }
            }
        }
    }
}
