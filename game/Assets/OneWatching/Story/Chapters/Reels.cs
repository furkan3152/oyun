using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
namespace OneWatching
{
    // The tapes that lie beside the way. What was passed by stands on Gary's shelf from c4.04 on, and his recorder plays it. Two were never on a shelf: one lies in a toy castle, and one hangs on the eighth hanger and still runs.

    /// <summary>For the Setup of every scene from c4.01 to c5.21. Nobody has to see any of it, and no ending asks how many he has seen; only what he does in number seven is counted.</summary>
    static class Reels
    {
        const string Inside = "c4.90_tape_inside", Demo = "c4.91_tape_little_echo", Cam = "eighth_hanger"; const int Shelved = 6;
        /// <summary>He watches one. The scene around him waits (StoryContext.Tape); its prompts do not lie in the way meanwhile.</summary>
        static bool watching; [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Reset() => watching = false;

        static Vector3 By(string anchor, float east, float south, float up = 0f) => StoryContext.Pos(anchor) + new Vector3(east, up, -south);
        static Vector3 Off(string anchor, float right, float ahead, float up = 0f) { var a = StoryContext.At(anchor); return a.Pos + a.Rot * new Vector3(right, up, ahead); }
        static float YawTo(Vector3 from, Vector3 to) { var d = to - from; d.y = 0f; return d.sqrMagnitude < 1e-4f ? 0f : Quaternion.LookRotation(d).eulerAngles.y; }
        static bool Is(string anchor) => G.Layout != null && G.Layout.Has(anchor); static bool Seen(StoryContext c, int n) => c.Get("tape.T" + n, false);
        /// <summary>In his bag: from the shelf upstairs, or picked up where it lay.</summary>
        static bool Has(StoryContext c, int n) => c.Get("tape_found.T" + n, false) || c.Get("tape_" + n + "_taken", false);
        static bool Free(StoryContext c) => !watching && !c.S.Speaking && (G.Enemies == null || !G.Enemies.AnyoneHunting) && !(G.Minigames != null && G.Minigames.Active);
        /// <summary>The guard has gone and his shelf is what it is for the rest of the night.</summary>
        static bool Collected(StoryContext c) { string ch = c.S.Beat.Chapter?.Id; return ch is "ch4b" or "ch5" || ch == "ch4a" && c.S.Beat.Prefix is not ("c4.01" or "c4.02" or "c4.03"); }

        public static void Offer(StoryContext c)
        {
            if (Collected(c)) { Shelf(c); Recorder(c); } else Ch2.Papers(c); Castle(c); Hanger(c, true);
        }

        // ---- LOST & FOUND
        static Vector3 OnShelf(float along, float up) { if (G.Layout != null) foreach (var p in G.Layout.Props) if (p.Id == "security_shelf_metal_1") return p.Pos + Quaternion.Euler(0f, p.Yaw, 0f) * new Vector3(along, up, 0f); return Off("security_monitors", -5.4f, 0f, up); }
        /// <summary>What he has not taken with him has been picked up since, and nothing lies in two places.</summary>
        static void Shelf(StoryContext c)
        {
            if (!Is("security_monitors") || G.World == null) return; float yaw = StoryContext.At("security_desk").Yaw + 90f; var lost = new List<StorySpot>();
            for (int t = 1; t <= Shelved; t++)
            {
                int n = t; string id = "lost_tape_" + n; if (Seen(c, n) || Has(c, n)) { if (G.World.Prop(id)) G.World.Despawn(id); continue; } if (n is 3 or 4 or 5 && G.World.Prop("tape_" + n) is { } old && old) old.SetActive(false);
                var at = OnShelf(n % 2 == 0 ? .49f : .27f, 1.66f + (n - 1) / 2 * .028f); if (!c.Spawn("vhs_tape_" + n, at, yaw, id, true)) continue;
                lost.Add(c.Spot(id, at, "ui_player_take", s => { c.Sfx("item_pick", s.Focus, .8f); G.World?.Despawn(id); c.Keep("tape_found.T" + n, true); G.Game?.AddItem("vhs_tape_" + n); c.S.Progress(); }, 0f, 1.8f));
            }
            if (lost.Count > 0 && c.S.Beat.Prefix == "c4.04") c.Extras("lost", lost.ToArray());
        }
        static int Next(StoryContext c) { for (int n = 1; n <= Shelved; n++) if (Has(c, n) && !Seen(c, n)) return n; return 0; }
        /// <summary>The machine under the monitors takes any of them. In c4.04 it first has something to show that is newer.</summary>
        static void Recorder(StoryContext c)
        {
            if (!Is("security_monitors") || c.S.Beat.Prefix == "c4.04") return; int shown = -1; string text = null; var at = Off("security_monitors", 0f, .1f, 1f);
            var s = new StorySpot("recorder_tape", () => at, () => { int n = Next(c); if (n != shown) { shown = n; text = StoryContext.T("story_ui_play") + ": " + StoryContext.T("t" + n + "_label"); } return text; }) { Once = false, Range = 2.4f, When = () => Next(c) > 0 && Free(c) }.Add();
            s.Used = _ => { int n = Next(c); if (n > 0) c.Beside(b => Watch(b, at, d => Play(d, n), null)); }; c.OnLeave(s.Dispose);
        }
        static async Awaitable Play(StoryContext c, int n)
        {
            switch (n)
            {
                case 3: await Ch2.SignUps(c); c.Set("done.c2.90_tape_number_eight", true); break; case 4: await Ch2.Tryout(c); c.Set("done.c2.91_tape_mascot_tryout", true); break;
                case 5: await LittleEcho(c); c.Set("done." + Demo, true); break; default: await Ch3.Again(c, "T" + n); break;
            }
        }
        /// <summary>In goes the tape, and out again when it is over.</summary>
        static async Awaitable Watch(StoryContext c, Vector3 set, Func<StoryContext, Awaitable> scene, string flag)
        {
            if (watching) return; watching = true; c.OnLeave(() => watching = false);
            try { G.Enemies?.CalmAll(); c.Sfx("vhs_insert", set); await c.Wait(.9f); c.Sfx("vhs_play", set, .8f); await c.Wait(.4f); await scene(c); if (flag != null) c.Set("done." + flag, true); c.Sfx("vhs_eject", set, .7f); c.S.Progress(); } finally { watching = false; }
        }

        // ---- c4.91 : in the castle. A small television for small people stands beside it
        static void Castle(StoryContext c)
        {
            if (!Is("toys_castle") || !Is("toys_counter") || Seen(c, 5)) return; Vector3 front = StoryContext.Pos("toys_castle"), at = By("toys_castle", -1.95f, .4f), slot = at + Vector3.up * .24f; c.Spawn("crt_tv", at, YawTo(at, front), "tv_of_tape_5", true);
            var lies = G.World?.Prop("tape_5"); if (Has(c, 5)) { if (lies) lies.SetActive(false); } else if (lies && lies.activeSelf) c.Spot("take_tape_5", lies.transform.position + Vector3.up * .03f, "t5_label", _ => { c.Sfx("item_pick", lies.transform.position); lies.SetActive(false); c.Set("tape_5_taken", true); c.S.Progress(); }, 0f, 1.8f);
            c.Spot("play_tape_5", slot, "t5_label", _ => c.Beside(b => Watch(b, slot, LittleEcho, Demo)), 0f, 2f, false, () => Has(c, 5) && !Seen(c, 5) && Free(c));
        }
        /// <summary>June 12, 1996, a quarter to four. A girl records a toy in one take. There is room for one more, and she keeps it.</summary>
        public static async Awaitable LittleEcho(StoryContext c) => await c.Tape("T5", "toys_counter", InOneTake, "none");
        static async Awaitable InOneTake(StoryContext c)
        {
            Vector3 me = StoryContext.Pos("toys_counter"), doll = Off("toys_counter", .12f, .62f, .965f), behind = Off("toys_counter", -.12f, 1.48f); var lady = c.Person("old_woman", "demo_lady", behind, YawTo(behind, me)); lady?.SetPose("stand"); lady?.LookAt(G.Player?.Transform);
            var toy = c.Spawn("echo_doll", doll, YawTo(doll, me), "demo_doll"); c.S.Place("nell", G.Player?.Transform); c.OnLeave(() => c.S.Place("nell", null)); G.UI?.Toast(StoryContext.T("t5_label") + "\n" + StoryContext.T("t5_osd_01") + "\n\n" + StoryContext.T("t5_obj"), 5f); G.Player?.LookAt(doll + Vector3.up * .2f, 1.4f); c.LoopAt("crowd_walla_loop", By("toys_counter", 4f, -6f, 2f), .22f, 30f);
            await c.Wait(1.8f); await Speak(c, "t5_crowd_01", lady); bool whispered = false; using (c.Verb("whisper", "t5_prompt_whisper", _ => whispered = true, true)) using (c.Goal("interact", "whisper", c.InFront(), 60f)) await c.Until(() => whispered, 14f); // whoever says nothing is a girl who has waited long enough
            c.Sfx("toy_squeak", doll, .5f); await c.Wait(.5f); await c.Say("t5_nell_01"); await c.Wait(.5f); c.Sfx("toy_squeak", doll, .45f, .9f); await c.Wait(.3f); if (toy) { float len = c.S.StartLine("c2_04_doll_01", toy.transform); await c.Wait(len + .5f); }
            c.Sfx("clap_single", behind + Vector3.up * 1.1f, .35f); await Speak(c, "t5_crowd_02", lady); bool more = false; using (c.Verb("whisper_more", "t5_prompt_whisper", _ => more = true, true)) await c.Until(() => more, 4f); await c.Say("t5_nell_02"); c.Sfx("cloth_move", doll, .5f); if (toy) toy.SetActive(false);
            await c.Wait(.5f); await Speak(c, "t5_crowd_03", lady); await c.Wait(.7f); await c.Say("t5_nell_03"); await c.Wait(1.6f);
        }
        static async Awaitable Speak(StoryContext c, string id, ICharacter p) { p?.Talk(true); try { await c.Say(id); } finally { p?.Talk(false); } }

        // ---- c4.90 : the eighth hanger
        static Vector3 CamAt { get { if (G.Layout != null) foreach (var p in G.Layout.Props) if (p.Id == "costume_store_garment_rail_long_3") return p.Pos + Quaternion.Euler(0f, p.Yaw, 0f) * new Vector3(-.92f, 1.32f, .12f); return Off("costume_center", 1.1f, 1.4f, 1.32f); } }
        /// <summary>A little camera on the strap it was worn on. Before c4.04 it is only a dead thing between old suits. runs: from then on it does what it was told to do in 1996.</summary>
        public static void Hanger(StoryContext c, bool runs)
        {
            if (G.World?.Prop("tape_7") is { } loose && loose) loose.SetActive(false); /* the seventh is in the camera, nowhere else */ if (!Is("costume_center")) return; var at = CamAt; var cam = c.Spawn("camcorder", at, StoryContext.At("costume_center").Yaw + 168f, Cam, true); if (cam) foreach (var x in cam.GetComponentsInChildren<Collider>(true)) x.enabled = false; if (!runs || !Collected(c)) return;
            var red = Kit.Dot(c, "hanger_red", .006f, new Color(1f, .07f, .05f) * 2.2f); if (red.at) { red.at.SetPositionAndRotation(at + (StoryContext.Pos("costume_center") - at).normalized * .11f + Vector3.up * .04f, Quaternion.LookRotation(at - StoryContext.Up("costume_center", 1.5f))); c.Beside(async b => { while (red.at) { red.at.gameObject.SetActive(!red.at.gameObject.activeSelf); await b.Wait(.8f); } }); }
            c.Spot("play_tape_7", at, "t7_label", _ => c.Beside(b => Watch(b, at, PeekyCam, Inside)), 0f, 1.9f, false, () => Free(c)); if (Seen(c, 7) || !Is("food_kitchen")) return;
            // A toy sings into it, much too slowly. Next to it one hears it plainly, and through the dead shaft behind the food court as well.
            c.Beside(async b => { await b.Wait(9f, 16f); while (!Seen(b, 7)) { bool below = b.Me.y < at.y - 1f + 2.4f, above = Among(b.Room, "food_court concourse_f security"); if (!b.S.Speaking && !watching && (below && (b.Me - at).sqrMagnitude < 32f * 32f || above)) b.Sfx("doll_jingle_full", below ? at : StoryContext.Pos("food_kitchen") + Vector3.down * 6f, .45f, .55f); await b.Wait(below ? 24f : 34f, below ? 32f : 52f); } });
        }
        static bool Among(string room, string rooms) { if (string.IsNullOrEmpty(room)) return false; for (int at = 0; (at = rooms.IndexOf(room, at, StringComparison.Ordinal)) >= 0; at += room.Length) { int end = at + room.Length; if ((at == 0 || rooms[at - 1] == ' ') && (end == rooms.Length || rooms[end] == ' ')) return true; } return false; }
        public static async Awaitable PeekyCam(StoryContext c) { try { await c.Tape("T7", "studio_audience", InTheHead); } finally { Ch3.Strike(c); G.UI?.Prompt(null); } }

        /// <summary>He dances and she is loved. It is only a tape of a very good evening, until somebody stands still for ten seconds.</summary>
        static async Awaitable InTheHead(StoryContext c)
        {
            const float Stop = 10f, Evening = 66f; Ch3.Contest(c, false); using var hold = c.Freeze("inside", true); Vector3 feet = By("studio_plinth_8", -1.5f, -.6f), house = By("studio_audience", 0f, 2.2f, 1.25f), seven = StoryContext.Up("studio_plinth_7", 1.5f), eye = feet + Vector3.up * 2.02f; c.S.Place("sam", G.Player?.Transform); c.OnLeave(() => c.S.Place("sam", null));
            var t = c.Shot(eye, house, 0f, 50f, false); var holes = new SuitEyes(c); int air = c.Loop("peeky_breath_loop", G.Player?.Transform, .5f, 3f), roar = c.Loop("applause_loop", c.S.Point("house", house, Quaternion.identity), .5f, 40f);
            bool open = false, still = false, thin = false; int steps = 0; float idle = 0f, danced = 0f, warm = .5f, fog = .75f, lean = 0f, to = 0f, turn = 0f; GameInput.ClearToggle(GameAction.HoldBreath);
            c.Beside(async b =>
            {
                while (true)
                {
                    float dt = b.Dt; if (open && !still)
                    {
                        idle += dt; if (idle < 3f) danced += dt; if (idle > .3f && GameInput.Down(GameAction.HoldBreath)) { idle = 0f; steps++; warm = Mathf.Min(1f, warm + .13f); if (thin) thin = false; float side = steps % 2 == 0 ? 1f : -1f; b.Beside(async d => { await d.Wait(.34f); to = side; d.Sfx("peeky_step_soft", feet, .8f); if (steps % 7 == 0 && warm > .7f) d.Sfx("crowd_cheer", house, .5f); }); } // half a beat late, because he cannot see his feet
                        if (idle > 3f && !thin) { thin = true; b.Caption("t7_cap_stop", house, 2.6f); } if (idle >= Stop) still = true;
                    }
                    if (idle > 1.4f) warm = Mathf.MoveTowards(warm, still ? 0f : .06f, dt * .13f); if (idle > .8f) to = Mathf.MoveTowards(to, 0f, dt * 2f); lean = Mathf.Lerp(lean, to, 1f - Mathf.Exp(-dt * 5f)); turn = Mathf.MoveTowards(turn, still ? 1f : 0f, dt / 2.6f); fog = Mathf.MoveTowards(fog, idle < 2f ? .95f : .12f, dt * .09f); G.Audio?.LoopParam(roar, Mathf.Lerp(.03f, .8f, warm), 1f); G.Audio?.LoopParam(air, still ? .22f : Mathf.Lerp(.35f, .65f, Mathf.Clamp01(1f - idle * .2f)), 1f);
                    if (t) { var q = Quaternion.LookRotation(Vector3.Slerp((house - eye).normalized, (seven - eye).normalized, Mathf.SmoothStep(0f, 1f, turn))); t.SetPositionAndRotation(eye + q * new Vector3(lean * .16f, -Mathf.Abs(lean) * .05f, 0f), q * Quaternion.Euler(0f, 0f, -lean * 5f)); } holes.Fog(fog, b.Now); await b.Frame();
                }
            });
            G.UI?.Toast(StoryContext.T("t7_label") + "\n" + StoryContext.T("t7_osd_01") + "\n\n" + StoryContext.T("t7_obj"), 5f); c.Caption("t7_cap_cheer", house, 2.6f); await c.Wait(1.4f); await c.Say("t7_sam_01"); await c.Say("t7_ricky_01"); open = true; G.UI?.Prompt(StoryContext.T("t7_prompt_dance"));
            using (c.Goal("press", "HoldBreath"))
            {
                await c.Until(() => still || steps >= 3 || idle > 5f); if (!still) await c.Say("t7_crowd_01"); await c.Until(() => still || steps >= 12); if (!still) await c.Say("t7_sam_02"); await c.Until(() => still || steps >= 26 || danced > 34f); if (!still) await c.Say("t7_sam_03"); await c.Until(() => still || danced > Evening);
            }
            G.UI?.Prompt(null); await c.Until(() => !c.S.Speaking, 5f); if (!still) { open = false; await c.Say("t7_sam_05"); c.Sfx("crowd_cheer", house, .8f); await c.Wait(1.8f); return; }
            // It is quiet enough now. She stands two metres from him and has the toy in her arm
            await c.Wait(1.2f); await c.Say("t7_doll_01"); await c.Wait(.9f); await c.Say("t7_sam_04"); c.Return("c4.90"); c.S.Progress(); await c.Wait(3.4f);
        }

        /// <summary>Two holes in foam and plush. When he dances they mist over; when he stands still he can see.</summary>
        sealed class SuitEyes
        {
            readonly VisualElement mist; float shown = -1f;
            public SuitEyes(StoryContext c)
            {
                var s = new Slate(c, "suit_eyes"); mist = Slate.Drawn(s.Root, 0f, 0f, 0f, 0f, (p, w, h) => { const int Rings = 26; /* so many that no edge of one is seen */ for (int n = 0; n < Rings; n++) { float i = n * 5f / Rings; p.fillColor = new Color(.78f, .8f, .74f, .027f); foreach (float x in new[] { -1f, 1f }) { p.BeginPath(); Slate.Oval(p, w * .5f + x * 395f + 14f * Mathf.Sin(n * 1.3f + x), h * (.6f + i * .035f), 480f - i * 70f, 410f - i * 70f, .05f * Mathf.Sin(n * 2.1f)); p.Fill(); } } }); mist.style.opacity = 0f;
                Slate.Drawn(s.Root, 0f, 0f, 0f, 0f, (p, w, h) =>
                {
                    const float D = 395f; Vector2 m = new(w * .5f, h * .49f); void Holes(float g) { foreach (float x in new[] { -1f, 1f }) Slate.Oval(p, m.x + x * D, m.y, 372f + g, 402f + g, x * .08f); }
                    void Wall() { p.MoveTo(new Vector2(-20f, -20f)); p.LineTo(new Vector2(w + 20f, -20f)); p.LineTo(new Vector2(w + 20f, h + 20f)); p.LineTo(new Vector2(-20f, h + 20f)); p.ClosePath(); }
                    for (int i = 0; i < 6; i++) { p.fillColor = new Color(.055f, .042f, .018f, i == 0 ? 1f : .3f); p.BeginPath(); Wall(); Holes(20f - i * 10f); p.Fill(FillRule.OddEven); } p.strokeColor = new Color(.42f, .32f, .1f, .35f); p.lineWidth = 9f; p.BeginPath(); Holes(16f); p.Stroke(); // the edge of the plush, where a little light comes round
                });
            }
            /// <summary>k: 0 clear, 1 misted over. It breathes with him.</summary>
            public void Fog(float k, float now) { float v = Mathf.Clamp01(k * (.86f + .14f * Mathf.Sin(now * 2.3f))); if (Mathf.Abs(v - shown) < .004f) return; shown = v; mist.style.opacity = v; }
        }
    }
}
