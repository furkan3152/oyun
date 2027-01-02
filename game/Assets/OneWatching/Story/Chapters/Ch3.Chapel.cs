using System;
using UnityEngine;
namespace OneWatching
{
    // c3.05 and c3.06. The only room of the night in which nothing can happen, and the floor of the mall above it, in which it does.
    public sealed partial class Ch3
    {
        const string Seated = "chapel_chosen"; const float GlassE = 3.5f, GlassS = 2.5f;
        static GameObject Flame(string candle) { var p = G.World?.Prop(candle); var t = p ? Part(p.transform, "emi_flame") : null; return t ? t.gameObject : null; }
        /// <summary>A named piece of a model, wherever it hangs in it.</summary>
        static Transform Part(Transform of, string name) { for (int i = 0; i < of.childCount; i++) { var t = of.GetChild(i); if (t.name == name) return t; if (Part(t, name) is { } deep) return deep; } return null; }
        static void Burn(string candle, bool on) { var f = Flame(candle); if (f) { f.SetActive(on); f.transform.localRotation = Quaternion.identity; f.transform.localScale = Vector3.one; } if (candle == "candle_n" && Lamp("candle_n") is { } l) l.On = on; }
        /// <summary>A draft lays a flame on its side: k 0 upright .. 1 almost gone.</summary>
        static void Bend(string candle, float k) { var f = Flame(candle); if (!f) return; f.transform.localRotation = Quaternion.Euler(0f, 0f, 62f * k); f.transform.localScale = new Vector3(1f, 1f - .55f * k, 1f); }

        /// <summary>The candle with an N scratched into the wax, for every scene that can be in the chapel, also in chapters 4 and 5. It lights behind his back, a draft takes it, and it can be lit again as long as the night lasts.</summary>
        public static void Candle(StoryContext c)
        {
            Vector3 at = PropAt("candle_n", StoryContext.Up("chapel_candles", .7f)) + Vector3.up * .22f, other = PropAt("candle_2", at + Vector3.right * .3f) + Vector3.up * .2f;
            void Again(string id, Vector3 where) => c.Spot("light_" + id, where, "c3_05_ui_01", _ => { Burn(id, true); c.Sfx("candle_light", where, .8f); c.Set(CandleN, "lit"); c.Return("c3.05"); c.S.Progress(); c.Beside(Fourth); }, 0f, 2.1f, when: () => c.Get(CandleN, "") != "lit");
            Intentions(c); if (c.NG) { Burn("candle_n", true); bool done = c.Get(CandleN, "") == "lit"; Burn("candle_2", done); if (!done) Again("candle_2", other); return; }
            string s = c.Get(CandleN, ""); Burn("candle_n", s == "lit"); if (s == "lit") return; if (s == "out") { Again("candle_n", at); return; }
            c.Beside(async b =>
            {
                await b.Until(() => b.Get(Seated, false) && Among(b.Room, "chapel") && !InView(at)); await b.Wait(.4f); b.Sfx("candle_light", at, .25f); Burn("candle_n", true); bool saw = false; var meter = new HoldMeter(.9f, 1f);
                while (Among(b.Room, "chapel") && !saw) { saw = meter.Tick(b.Looking(at, 15f) && Flat(at, b.Me) < 9f && InView(at), b.Dt); await b.Frame(); }
                // Nobody has opened a door. It is only the ring, and the ring has always had a draft.
                b.Sfx("far_creak", at + Vector3.left * 5f, .25f); for (float t = 0f; t < 1.5f; t += b.Dt) { Bend("candle_n", Mathf.Clamp01(t / 1.5f + Mathf.Sin(t * 9f) * .12f)); await b.Frame(); }
                Burn("candle_n", false); b.Sfx("candle_out", at, .6f); b.Set(CandleN, "out"); Again("candle_n", at); if (!saw) return; await b.Until(() => b.Get(CandleN, "") == "lit" || !Among(b.Room, "chapel")); if (b.Get(CandleN, "") != "lit") G.Run?.Mind.Note(Habit.CARE, false, "c3.05.return");
            });
        }
        /// <summary>Three notes all night, and once a fourth. It is in the walls, and it is soft.</summary>
        static async Awaitable Fourth(StoryContext c) { await c.Wait(1.6f); G.Audio?.Jingle("box", c.S.Point("wall", By("chapel_candles", -4.4f, -1.5f, 1.8f), Quaternion.identity), 1); }

        /// <summary>She has covered her eyes for a hundred years. She takes her hands down while he is not looking, and the only thing in the room that notices is a flame. For every scene that can be in the chapel.</summary>
        public static void Angel(StoryContext c)
        {
            var stone = G.World?.Prop("angel"); if (!stone) return; Vector3 at = stone.transform.position; float yaw = stone.transform.eulerAngles.y; void Lowered() { c.Spawn("angel_open", at, yaw, "angel_open", true); stone.SetActive(false); }
            if (c.Get(AngelOpen, false)) { Lowered(); return; } stone.SetActive(true); c.Beside(async b =>
            {
                await b.Until(() => b.Get(Seated, false)); await b.Wait(3f); await b.Until(() => Among(b.Room, "chapel") && !InView(at + Vector3.up * 1.7f) && !InView(at + Vector3.up)); Lowered(); b.Set(AngelOpen, true); b.Sfx("cloth_move", at + Vector3.up * 1.5f, .16f, .6f);
                for (float t = 0f; t < 5f; t += b.Dt) { Bend("chapel_candle_tall_4", Mathf.Sin(t / 5f * Mathf.PI) * .35f); await b.Frame(); } Bend("chapel_candle_tall_4", 0f);
            });
        }

        // ---- the book of intentions
        const string BookLine = "book_line", BookId = "intentions"; static readonly string[] pages = { "c3_05_note_01", "c3_05_note_02", "c3_05_note_03" }, written = { "dad", "nell", "empty" }, answers = { "c3_05_note_04", "c3_05_note_05", "c3_05_note_06" };
        static Vector3 BookAt => By("chapel_center", -1.62f, -1.2f, .47f);
        /// <summary>It lies on a pew for the rest of the night. What he has written in it has been answered once the lift runs: somebody has been in here since, and has sat down where he sat.</summary>
        static void Intentions(StoryContext c)
        {
            if (c.Speedrun || G.Layout == null || !G.Layout.Has("chapel_center")) return; c.Spawn("hymn_book", BookAt, 8f, BookId, true); int page = 0; string Line() => c.Get(BookLine, "");
            c.Spot("read_intentions", BookAt + Vector3.up * .05f, "c3_05_ui_02", _ => { string l = Line(); c.Sfx("paper_slide", BookAt, .6f); if (l == "") G.UI?.ShowNote(pages[page++ % pages.Length]); else { G.UI?.ShowNote(answers[Mathf.Max(0, Array.IndexOf(written, l))]); c.Probe("book_again"); } }, 0f, 1.9f, once: false, when: () => c.Get(Seated, false) && (Line() == "" || EngineOn));
        }
        /// <summary>On his knees, page by page, as long as he likes. Thirty years of people who were sorry to bother anybody. The last page is one hand only, one line a year, and the last line is from tonight.</summary>
        static async Awaitable Leafs(StoryContext c)
        {
            for (int i = 0; i < pages.Length; i++)
            {
                c.Sfx("paper_slide", G.Player?.EyePos, .6f); G.UI?.ShowNote(pages[i]); using (c.Goal("goto", "intentions", c.Me, 2f)) { await c.Wait(.3f); await c.Until(() => G.UI == null || !GameInput.Suspended); } c.S.Progress(); await c.Wait(.4f);
                if (i < pages.Length - 1 && await c.Choose(new[] { "c3_05_choice_turn", "c3_05_choice_close" }, 20f, 1) != 0) return;
            }
            if (c.First("c3_05_danny_03")) await c.Say("c3_05_danny_03"); int k = await c.Choose(new[] { "c3_05_choice_dad", "c3_05_choice_nell", "c3_05_choice_empty" }, 30f, 2); c.Set(BookLine, written[k]); if (k == 2) return; c.Sfx("pen_write", G.Player?.EyePos, .8f); G.Run?.Mind.Note(Habit.CARE, true, "c3.05.wrote"); await c.Wait(1.6f);
        }

        // ---- c3.05
        static void ChapelSetup(StoryContext c)
        {
            Below(c, "chapel_door", MusicState.Chapel); G.Enemies?.CalmAll(); /* nothing ever follows him in here */ if (c.Loading) WithCan(c); OpeningWaits(c); NineWaits(c); Candle(c); Angel(c);
        }
        static async Awaitable SitAMinute(StoryContext c)
        {
            c.Done(); void Lowers(string room) { if (room == "chapel" && c.First("c3_05_danny_02")) c.Beside(async b => { await b.Wait(.6f); await Quiet(b); await b.Say("c3_05_danny_02"); }); } Ev.FilmRefused += Lowers; c.OnLeave(() => Ev.FilmRefused -= Lowers);
            using (c.Goal("goto", "chapel_center", StoryContext.Pos("chapel_center"), 1.4f)) await c.Until(() => Among(c.Room, "chapel") || Among(c.Room, "generator") || EngineOn); if (!Among(c.Room, "chapel")) return;
            // Without being told he has put it down at the door. One does not carry a can of diesel into a church.
            if (G.Player?.Held == NightWork.Can) { await c.Wait(.5f); var by = By("chapel_door", 1.05f, .35f); if (G.Player?.Held == NightWork.Can && Among(c.Room, "chapel")) { c.Anim("desk_reach"); G.Things.Place(NightWork.Can, by, 20f); c.Sfx("fuel_can_down", by, .5f); } }
            bool Gone() => !Among(c.Room, "chapel"); if (c.Speedrun) { c.Set(Seated, true); return; } // the next scene plays in here too, and it says where to go. Waiting for him to leave told him nothing and took that scene away
            if (!c.Get(Seated, false))
            {
                var rest = new Rest(); using (c.Goal("goto", "chapel_center", StoryContext.Pos("chapel_center"), 1.4f)) await c.Until(() => Gone() || c.Near("chapel_center", 2.2f) || rest.Tick(c, 12f)); int choice = 1;
                if (!Gone()) await c.Race(async b => { choice = await b.Choose(new[] { "c3_05_choice_sit", "c3_05_choice_go" }, 20f, 0); }, async b => { await b.Until(Gone); });
                if (choice == 0 && !Gone()) await Sit(c); c.Set(Seated, true);
            }
            // Whoever goes to the front and looks at things had no need to. That is noted, and nothing comes of it.
            bool looked = false; c.Beside(async b => { await b.Until(() => b.Near("chapel_candles", 1.8f) || b.Near("chapel_angel", 1.8f)); looked = true; });
            // The second candle needs a moment in which nobody looks at it.
            await c.Until(() => Gone() || c.Get(CandleN, "") != "" || c.NG, 16f); await c.Wait(1f); c.Probe("look_round", looked);
        }
        static async Awaitable Sit(StoryContext c)
        {
            using (c.Freeze("pew", true))
            {
                await c.Stroll(By("chapel_center", -1.05f, .85f), 1f); c.Sfx("cloth_move", c.Me + Vector3.up * .6f, .6f); if (G.Player != null) G.Player.ForceCrouch = true; c.OnLeave(() => { if (G.Player != null) G.Player.ForceCrouch = false; }); c.Anim("sit_desk"); c.Glance(PropAt("chapel_candle_tall_1", StoryContext.Up("chapel_candles", 1f)), .3f, 3f);
                if (G.Player?.Held == NightWork.Can) { var floor = By("chapel_center", -.35f, .7f); G.Things.Place(NightWork.Can, floor, 20f); c.Sfx("fuel_can_down", floor, .4f); } /* he has picked it up again: it does not sit on his knees */ c.Set(Seated, true); await c.Wait(2.4f); bool reads = await c.Choose(new[] { "c3_05_choice_book", "c3_05_choice_quiet" }, 20f, 1) == 0; if (reads) await Leafs(c); await c.Wait(1f); await c.Say("c3_05_danny_01"); await c.Wait(reads ? 2.6f : 5.2f); G.Game?.AddPanic(-45f); G.Game?.AddSanity(6f, "story:c3.05"); if (G.Player != null) G.Player.ForceCrouch = false; c.Anim("idle"); c.Sfx("cloth_move", c.Me + Vector3.up * .8f, .5f); await c.Wait(.5f);
            }
        }

        // ---- c3.06
        static Vector3 OnGlass(Vector3 below) { var m = StoryContext.Pos("chapel_glass_above"); return new Vector3(Mathf.Clamp(below.x, m.x - GlassE, m.x + GlassE), m.y, Mathf.Clamp(below.z, m.z - GlassS, m.z + GlassS)); }
        /// <summary>The crack stays for the rest of the night. For Setup of every later scene: a restart builds the glass anew.</summary>
        public static void Crack(StoryContext c) { if (c.Get(Cracked, false) && (G.World?.Hazards?.GlassCrack ?? 1f) < .1f) G.World.Hazards.CrackGlassFloor(.12f, StoryContext.Pos("chapel_glass_above")); }
        static void GlassSetup(StoryContext c)
        {
            Below(c, "chapel_center", MusicState.None); if (c.Loading) WithCan(c); OpeningWaits(c); NineWaits(c); Candle(c); Angel(c); Crack(c);
        }
        static void GlassEnd(StoryContext c) { c.Mute(0f, 2f); G.Enemies?.Peeky?.Vanish(); c.Set(Cracked, true); Crack(c); }
        static async Awaitable OnTheGlass(StoryContext c)
        {
            if (c.Early) return; string version = c.Version("9"); c.Objective("c3_06_obj", "generator_door", "c3_06_obj_hint"); // nobody films in there. From the door outside, up through it, one sees the soles on the glass where he has stopped
            Vector3 door = G.World?.Door("d_chapel")?.Position ?? StoryContext.Pos("chapel_door"); c.Clip("N06", () => (G.Enemies?.Peeky?.Transform ? G.Enemies.Peeky.Transform.position : StoryContext.Pos("chapel_glass_above")) + Vector3.down * .2f, 26f, 11f, door + Flatten(door - StoryContext.Pos("chapel_center")) * 1.4f);
            WhenFilmed(c, "N06", (.3f, "c3_06_n06_01"), (1.8f, "c3_06_n06_02"), (3f, "c3_06_n06_03"), (4.4f, "c3_06_n06_04"), (5.6f, "c3_06_n06_05"), (7.4f, "c3_06_n06_06"), (9.6f, "c3_06_n06_07"), (11.2f, "c3_06_n06_08"), (13.4f, "c3_06_n06_09"), (15.6f, "c3_06_n06_10"));
            var up = new Overhead(); var above = G.Enemies?.Peeky; if (above != null) { c.Beside(b => Above(b, above, version, door, up)); c.Beside(b => ToTheLift(b, above, up)); } using var g = c.Goal("goto", "generator_door", StoryContext.Pos("generator_door"), 1.8f); await c.Until(() => Among(c.Room, "generator") || c.Near("generator_door", 2f) || c.Me.y > -2f); if (up.Gone) await c.Until(() => up.In, 9f); c.Done();
        }
        /// <summary>Where the steps over his head are, and whether they have left him.</summary>
        sealed class Overhead { public Vector3 At; public bool Gone, In; } const string LiftWaits = "lift_waits"; static Vector3 Shaft(float up) => By("lift_b_door", 2.7f, 0f, up);
        /// <summary>At the corner of the ring the steps are no longer over him. They go ahead, straight to the shaft, and the cabin up there takes a weight. It cannot come down: there is no power. He is on his way to change that, and nobody says so.</summary>
        static async Awaitable ToTheLift(StoryContext c, IPeeky he, Overhead up)
        {
            await c.Until(() => Among(c.Room, "svc_e svc_lift") && up.At != Vector3.zero); up.Gone = true; Vector3 from = new(c.Me.x, up.At.y, c.Me.z), to = Shaft(5f); int n = c.Speedrun ? 2 : 5; for (int i = 1; i <= n; i++) { c.Sfx("steps_above", Vector3.Lerp(from, to, i / (float)n), .55f); if (i == 1) c.Caption("cap_peeky_step", from); await c.Wait(i == 1 ? .7f : .42f); }
            if (he.State == PeekyState.Display && !InView(he.Transform.position)) he.Vanish(); c.Sfx("lift_stop", to, .9f, .7f); c.Sfx("far_creak", to, .6f, .8f); c.Caption("c3_06_cap_01", to, 3f); c.Set(LiftWaits, true); await c.Wait(.9f); await Quiet(c, 2f); if (c.First("c3_06_danny_04")) await c.Say("c3_06_danny_04"); up.In = true;
        }
        /// <summary>He walks where Danny walks, a storey higher, and stands when the can knocks. Looking up is free. Staring makes him kneel.</summary>
        static async Awaitable Above(StoryContext c, IPeeky he, string version, Vector3 door, Overhead up)
        {
            bool Under() => Among(c.Room, "chapel"); await c.Until(Under); await c.Wait(.5f); Vector3 ahead = Vector3.zero; void Stand(Vector3 at) { he.Appear(at, YawTo(at, c.Me)); he.Lethal = false; he.SpeedScale = .95f; }
            Vector3 first = version switch { "look+" => OnGlass(StoryContext.Pos("chapel_glass_above") + new Vector3(GlassE, 0f, 0f)), "look-" => OnGlass(c.Me + Flatten(StoryContext.Pos("chapel_door") - c.Me) * 1.6f), _ => OnGlass(c.Me + Vector3.right * 1.5f) };
            Stand(first); c.Mute(.65f, 1.5f); c.OnLeave(() => { if (he.State == PeekyState.Display) he.Vanish(); }); if (c.NG) he.SetPose("wave"); else he.LeadTo(OnGlass(c.Me));
            // whoever crosses with his eyes on the door hears it over his head: a foot on the glass, then a knuckle, exactly where he is
            bool glanced = false; c.Beside(async b => { var at = b.Me; c.Sfx("steps_above", first, .8f); c.Caption("cap_peeky_step", first); await b.Until(() => glanced || !Under() || Flat(at, b.Me) > 2.6f); if (glanced || !Under() || !he.Transform || he.State == PeekyState.Dormant) return; var over = OnGlass(b.Me); if (!InView(he.Transform.position) && !InView(over)) he.Teleport(over, he.Transform.eulerAngles.y); b.Sfx("steps_above", over, .8f); await b.Wait(.6f); if (glanced || !Under()) return; b.Sfx("glass_knuckles", he.Transform.position, .8f); b.Caption("cap_glass_tap", he.Transform.position); b.Sfx("glass_stress", he.Transform.position, .5f); });
            float dwell = c.ByDiff(1f, .6f, .4f), stare = 0f, walked = 0f, wait = c.NG ? 2.4f : 0f, idle = 0f, low = 0f, calm = 0f; bool cracked = c.Get(Cracked, false), down = false, listed = false; Vector3 was = c.Me, his = first; int bumps = 0; float next = 3.4f; var rest = new Rest();
            while (true)
            {
                await c.Frame(); if (up.Gone) { if (Under() || he.State == PeekyState.Dormant) return; continue; } if (he.State == PeekyState.Dormant) { if (!Under()) continue; Stand(OnGlass(c.Me)); down = listed = false; low = 0f; }
                var me = c.Me; float step = Flat(me, was); was = me; bool carries = G.Player?.Held == NightWork.Can, moves = step > .003f; if (moves) { walked += step; idle = 0f; } else idle += c.Dt; Vector3 at = he.Transform.position; bool sees = Under() && InView(at + Vector3.up * .1f) && c.Looking(at + Vector3.up * .15f, 17f);
                // Seen from outside, through the door, by a phone that records: he stands still for it. Whoever has filmed too much tonight is looked at in return.
                bool filmed = !Under() && (G.Player?.IsFilming ?? false) && c.Near(door, 4f) && c.Looking(at, 26f);
                // On the ring there is no glass above him, only a ceiling, and it walks too.
                if (!Under() && !(filmed && version == "show+")) { his = up.At = Vector3.MoveTowards(his, new Vector3(me.x, his.y, me.z), c.Dt * 1.3f); if (moves && walked > next) { next = walked + 1.5f; c.Sfx("steps_above", his, .3f); } if (down) Up(); continue; }
                his = at; if (sees && !glanced) { glanced = true; if (c.First("c3_06_danny_01")) c.Beside(async b => { await b.Wait(.5f); await b.Say("c3_06_danny_01"); }); }
                bool counts = sees && !(version == "look+" && Mathf.Abs(at.x - StoryContext.Pos("chapel_glass_above").x) > GlassE - .6f) || filmed; stare = counts ? stare + c.Dt : Mathf.Max(0f, stare - c.Dt * 1.5f); wait -= c.Dt;
                if (carries && moves && walked > next && !down) { bumps++; next = walked + c.Roll("scene", 4.2f, 6.6f); wait = c.Roll("scene2", 1.2f, 2f); c.Sfx("fuel_can_down", me + Vector3.up * .5f, .28f, 1.15f); he.LeadTo(at); }
                if (listed) { if (moves) { listed = false; Up(); } continue; }
                if (rest.Tick(c, 20f) && !listed) { listed = true; he.SetPose("prone", 1.4f); c.Sfx("glass_stress", at, .4f); continue; }           // as Danny lay there this afternoon
                if (!down && (stare > dwell || !carries && G.Things?.Def(NightWork.Can) != null && !EngineOn && !Fuelled && glanced && idle > 2.5f && sees))
                {
                    down = true; low = 0f; he.LeadTo(at); he.SetPose("press_glass", .9f); await c.Wait(.9f); c.Sfx("glass_knuckles", he.Transform.position, .4f);
                    if (!cracked) { cracked = true; c.Set(Cracked, true); await c.Wait(.5f); G.World?.Hazards?.CrackGlassFloor(.12f, he.Transform.position); c.Sfx("glass_crack", he.Transform.position, .9f); await c.Wait(.8f); if (c.First("c3_06_danny_02")) await c.Say("c3_06_danny_02"); }
                    continue;
                }
                if (down) { low += c.Dt; calm = sees ? 0f : calm + c.Dt; if (low > 2.5f && calm > 1.4f) Up(); continue; }
                if (wait > 0f) continue; Vector3 want = OnGlass(me + (version == "look-" ? Flatten(StoryContext.Pos("chapel_door") - me) * 1.7f : Vector3.zero)); if (Flat(want, ahead) > .35f || Flat(at, want) > .8f) { ahead = want; he.SetPose("walk"); he.LeadTo(want); }
                void Up() { down = false; stare = 0f; he.SetPose("stand", .8f); }
            }
        }
        static Vector3 Flatten(Vector3 v) { v.y = 0f; return v.sqrMagnitude < 1e-4f ? Vector3.zero : v.normalized; }
    }
}
