using System.Collections.Generic;
using UnityEngine;
namespace OneWatching
{
    // co1.05: somebody counts, somebody hides, and somebody else walks behind the one who seeks.
    public sealed partial class CoopNight1
    {
        const string Twin = "first_twin"; const float Counts = 30f, Dark = 28f, Glove = 60f, Seeking = 120f; static readonly string[] RailIds = { "hide_rack_1", "hide_rack_2", "hide_rack_3", "hide_rack_4" }; static readonly string[] BotHides = { "hide_fitting_1", "hide_rack_4" };
        static List<Vector3> rails; static List<Vector3> Rails { get { if (rails == null) { rails = new List<Vector3>(); foreach (var id in RailIds) rails.Add(StoryContext.Pos(id)); } return rails; } }
        /** who seeks; alone nobody does */ static int Seeker(StoryContext c) => Pair ? Mathf.Clamp(c.Two.Num(Seeks, 2) - 1, 0, 1) : -1; static int Hider(StoryContext c) => Pair ? 1 - Seeker(c) : Mine;
        static Beat Thirty()
        {
            float began = 0f, held = 0f, waited = 0f, seen = 0f, out_ = 0f; bool found = false;
            return new PairBeat
            {
                Id = "co1.05_thirty", Checkpoint = true, Building = "c1.09", Setup = ThirtySetup, End = c => { G.Enemies?.Despawn(Twin); if (c.Decides) He?.Vanish(); Num(c, N, 0); Num(c, M, 0); },
                Steps = new[]
                {
                    // 0: one goes to the till. The other one is allowed to look where the good places are
                    new PairStep { Enter = c => { rails = null; held = waited = 0f; Goals(c); }, Danny = ToTheTill, Zoe = ToTheTill, Over = c => { int s = Seeker(c); if (s < 0) return Is(Mine, StoryContext.Pos("bellamys_center"), 9f); held = Holds(s) && Is(s, StoryContext.Pos("bellamys_counter"), 2.2f) ? held + c.Dt : 0f; if (All(StoryContext.Pos("bellamys_center"), 12f)) waited += c.Dt; return held > .5f || waited > 50f; } },
                    // 1: thirty, and at twenty-eight the lights
                    new PairStep { Enter = c => { began = c.Now; Goals(c); }, Danny = Count, Zoe = Count, Over = c => c.Now - began > Counts + 3.5f },
                    // 2: two minutes in the dark
                    new PairStep
                    {
                        Enter = c => { began = c.Now; seen = out_ = 0f; found = false; Goals(c); }, Danny = Seek, Zoe = Seek, Done = (c, night) => night.Set(M, found ? 1 : 2),
                        Over = c =>
                        {
                            float t = c.Now - began; int h = Hider(c), s = Seeker(c); bool open = HideOf(h) == null; if (s < 0) { out_ = open ? out_ + c.Dt : 0f; return t > 40f && c.Two.Num(N) == 1 && out_ > 2.5f || t > Seeking + 30f; }
                            float d = Flat(Feet(s), Feet(h)); bool looks = Plays(s) && Plays(h) && Mathf.Abs(Feet(s).y - Feet(h).y) < 1.5f && Vector3.Angle(LookOf(s), Chest(h) - EyeOf(s)) < 24f; seen = looks && (open ? d < 5f && Sees(s, Chest(h), 24f) : d < 1.9f) ? seen + c.Dt : 0f; if (seen > .7f) return found = true; // a hand's length, a light on the coats, and a moment
                            out_ = open && t > 20f ? out_ + c.Dt : 0f; return out_ > 3f && d < 9f || t > Seeking;
                        }
                    },
                    // 3: nobody is angry with anybody. Then the question
                    Scene(null, Who, c => c.Done())
                }
            };
        }
        static void Goals(StoryContext c) => c.Objective(Mine == Seeker(c) ? "co1_05_ui_01" : "co1_05_ui_02", null, null);
        static void ThirtySetup(StoryContext c, int step) { c.Stage(new Stage { At = "bellamys_door", Light = step < 2 ? LightPreset.ClosedNight : LightPreset.Blackout, Music = step < 2 ? MusicState.NightFun : MusicState.Unease, Viewers = 44 }); c.Allow(); Lay(c); Wipe(c, "price"); if (c.Decides && c.Loading) He?.Vanish(); }

        static async Awaitable ToTheTill(StoryContext c)
        {
            if (Mine != Seeker(c)) { using var walk = c.Goal("goto", "bellamys_center", StoryContext.Pos("bellamys_center"), 2f); if (!Pair) TurnedAway(c); await c.Until(() => false); return; }
            using var wall = Wall(c); using var goal = c.Goal("hold", wall.Id, wall.Focus, 1f); while (true) { if (G.Coop != null) G.Coop.Hauling = wall.Gripped; await c.Frame(); }
        }
        static StorySpot Wall(StoryContext c) { var s = new StorySpot("first_count", () => StoryContext.Up("bellamys_counter", 1.2f) + StoryContext.At("bellamys_counter").Forward * .5f, () => StoryContext.T("co1_05_ui_03")) { Once = false, Range = 2f }.Add(); c.OnLeave(s.Dispose); return s; }
        /// <summary>Alone: a figure stands at the till with its face to the wall, as somebody who counts. It does not count.</summary>
        static void TurnedAway(StoryContext c) { if (!c.Decides || G.Enemies?.Mannequin(Twin) != null) return; var till = StoryContext.At("bellamys_counter"); Figure(till.Pos, till.Yaw, "look_over_shoulder", "stand"); }
        static void Figure(Vector3 at, float yaw, string pose, string calm = null) { var m = G.Enemies?.SpawnMannequin(Twin, at, yaw, calm ?? pose); if (m == null) return; m.State = MannequinState.Prop; m.Lethal = false; }

        static async Awaitable Count(StoryContext c)
        {
            int s = Seeker(c); bool me = Mine == s; string who = s == 1 ? "zoe" : "danny"; if (c.Loading) await c.Wait(1f); float began = c.Now; if (!Pair) TurnedAway(c);
            using var wall = me ? Wall(c) : null; using var goal = me ? c.Goal("hold", wall.Id, wall.Focus, 1f) : c.Goal("hide", BotHides[Pair ? 0 : 1], StoryContext.At(BotHides[Pair ? 0 : 1]).Pos, 1.2f); if (me) c.Beside(async b => { while (b.Two.Step == 1) { if (G.Coop != null) G.Coop.Hauling = wall.Gripped; await b.Frame(); } if (G.Coop != null) G.Coop.Hauling = false; });
            async Awaitable At(float t) => await c.Until(() => c.Now - began >= t); void Aloud(string n) { if (s >= 0) c.SayOver("co1_05_" + who + n); } // the count is part of the game: it is heard whoever talks to whom
            Aloud("_01"); await At(10f); Aloud("_08"); await At(24f); Aloud("_09"); await At(Dark); c.Sfx("light_row_off", StoryContext.Up("bellamys_center", 3.5f), .9f); c.Light(LightPreset.Blackout, .1f); c.Music(MusicState.Unease, 1f); c.S.Progress(); await At(Counts); Aloud("_02"); await c.Until(() => false);
        }

        static async Awaitable Seek(StoryContext c)
        {
            int s = Seeker(c), h = Hider(c); c.Light(LightPreset.Blackout, .1f); string hers = s == 1 ? "zoe" : "danny", his = h == 1 ? "zoe" : "danny"; if (!Pair) { await AloneInTheCoats(c); return; }
            using var pinged = Listen(c, h); if (c.Decides) c.Beside(b => HeWalks(b, s, h)); var behind = new HoldMeter(1f); int turned = 0; bool was = false; float again = 0f, buzz = c.Now;
            string twinAt = HideOf(h) == "hide_fitting_3" ? "hide_fitting_1" : "hide_fitting_3"; var cloth = StoryContext.At(twinAt); if (Mine == s) c.Spot("first_curtain", cloth.Pos + cloth.Forward * .5f + Vector3.up * 1.1f, "co1_05_ui_04", _ => { c.Sfx("curtain_open", cloth.Pos + Vector3.up, .9f); c.Glance(cloth.Pos + Vector3.up * .6f, .5f, 1.4f); });
            using var goal = Mine == s ? c.Goal("goto", "first_seek", Feet(h), 1.2f) : c.Goal("hide", BotHides[0], StoryContext.At(BotHides[0]).Pos, 1.2f); float from = c.Now; int sleeves = c.Two.Num(N);
            while (true)
            {
                if (c.Two.Num(N) > sleeves) { sleeves = c.Two.Num(N); Vector3 face = Chest(h) + Vector3.up * .4f; c.Sfx("cloth_move", face, .8f); c.Sfx(Kit.Sound("curtain_soft", "cloth_move"), face, .5f, .8f); c.Caption("co1_05_cap_02", face, 2f); if (Mine == h) c.Beside(async b => { await b.Fade(.4f, .5f); await b.Wait(1.4f); await b.Fade(0f, .9f); }); } // cloth before his face, for as long as it takes to understand it
                var p = He; bool there = p is { Visible: true } && p.Transform; Vector3 him = there ? p.Transform.position : default; if (Kit.Bot && Mine == s) Ev.BotGoal?.Invoke(new BotGoal { Kind = "goto", Id = "first_seek", Target = c.Now - from < 25f ? StoryContext.Pos("bellamys_center") : c.Now - from < 45f ? StoryContext.Pos("bellamys_counter") : Feet(h), Radius = 1f });
                if (there)
                {
                    float d = Flat(him, Feet(s)), a = CoatWalker.Angle(EyeOf(s), LookOf(s), him); bool back = a > CoatWalker.Blind;
                    if (behind.Tick(back && d < 8f && Sees(h, him + Vector3.up * 1.5f, 16f), c.Dt) && c.First("first_behind")) c.Beside(b => Bark(b, "co1_05_" + his + "_06"));
                    if (was && !back && a < 70f && d < 9f && c.Now > again) { again = c.Now + 14f; turned++; c.Sfx("hangers_ring", him + Vector3.up * 1.4f, .5f); c.Caption("co1_05_cap_01", him + Vector3.up * 1.4f, 2f); if (turned == 1) c.Beside(b => Bark(b, "co1_05_" + hers + "_07")); } was = back;
                }
                if (c.Now - from > Seeking - 8f && buzz <= from) { buzz = c.Now; c.Sfx("phone_buzz", Chest(h), .9f); c.Caption("co1_05_cap_03", Chest(h), 3f); if (HideOf(h) != null) { string lamp = "first_glow"; G.World?.AddLamp(lamp, Chest(h), Vector3.up, new Color(.6f, .75f, 1f), .35f, 3f); c.OnLeave(() => G.World?.RemoveLamp(lamp)); } }
                await c.Frame();
            }
        }
        /// <summary>A sign or a knock from the one who hides has a price. A word costs nothing.</summary>
        static System.IDisposable Listen(StoryContext c, int hider) { void Heard(PingKind k, bool mine) { if (mine == (hider == Mine)) c.Set("first_price", c.Now); } Ev.Pinged += Heard; var off = new Off(() => Ev.Pinged -= Heard); c.OnLeave(off.Dispose); return off; }
        sealed class Off : System.IDisposable { System.Action a; public Off(System.Action a) => this.a = a; public void Dispose() { a?.Invoke(); a = null; } }

        /// <summary>He is real, and he can always be gone: he stays within a step of the coats, and moves only behind a back.</summary>
        static async Awaitable HeWalks(StoryContext c, int s, int h)
        {
            var p = He; if (p == null) return; string twinAt = HideOf(h) == "hide_fitting_3" ? "hide_fitting_1" : "hide_fitting_3"; var cloth = StoryContext.At(twinAt); if (!Seen(cloth.Pos)) Figure(cloth.Pos + cloth.Forward * .3f, cloth.Yaw, "copy_crouch");
            var walk = new CoatWalker(); float began = c.Now, served = 0f, price = c.Get("first_price", -99f); bool glove = false; Vector3 going = Vector3.positiveInfinity; float hop = 2f;
            while (c.Two.Step == 2)
            {
                int want = CoatWalker.Wants(Feet(s), LookOf(s), Rails); hop -= c.Dt;
                if (walk.Rail < 0 || !walk.Out && want >= 0 && want != walk.Rail && hop < 0f) { int to = walk.Rail < 0 ? Mathf.Max(0, want) : want; bool gone = !p.Visible || !Seen(p.Transform.position); if (gone && !Seen(Rails[to])) { p.Appear(Rails[to], Yaw(Rails[to], Feet(s)), PeekyState.Display); p.Lethal = false; p.EyesOn = false; walk.StandAt(to); going = Rails[to]; hop = 4f; } }
                if (p.Visible && walk.Rail >= 0)
                {
                    p.Attention = 0f; bool called = c.Get("first_price", -99f) > price && c.Now - served > 9f, due = !glove && c.Now - began > Glove;
                    // to the one who hides: only when the other back is turned, and only for as long as it is
                    if ((called || due) && HideOf(h) != null && CoatWalker.Angle(Feet(s), LookOf(s), Feet(h)) > CoatWalker.Blind && Flat(Feet(s), Feet(h)) > CoatWalker.Behind && !Sees(s, p.Transform.position + Vector3.up, 60f)) { price = c.Get("first_price", -99f); served = c.Now; glove = true; await Tucks(c, p, s, h); going = Vector3.positiveInfinity; walk.StandAt(walk.Rail); continue; }
                    var to = walk.Tick(c.Dt, Feet(s), LookOf(s), s == Mine ? (G.Player?.IsRunning == true ? 3f : c.S != null && Moves(c) ? 1.2f : 0f) : Him.Speed, Rails); if ((to - going).sqrMagnitude > .04f) { going = to; p.SpeedScale = walk.Out ? 1f : 2.6f; p.LeadTo(to); }
                }
                await c.Frame();
            }
            p.SpeedScale = 1f; while (p.Visible && Seen(p.Transform.position)) await c.Frame(); p.Vanish();
        }
        static bool Moves(StoryContext c) => (G.Coop?.MyWish ?? Vector3.zero).sqrMagnitude > .1f;
        /// <summary>The steps stop beside the place. The sleeve before the face is pulled a little further across, so that nobody finds him. Then the steps go on.</summary>
        static async Awaitable Tucks(StoryContext c, IPeeky p, int s, int h)
        {
            Vector3 place = Feet(h), d = p.Transform.position - place; d.y = 0f; Vector3 before = place + (d.sqrMagnitude > .01f ? d.normalized : Vector3.forward) * 1.15f; p.SpeedScale = 1.2f; p.LeadTo(before); await c.Until(() => Flat(p.Transform.position, before) < .5f || CoatWalker.Angle(Feet(s), LookOf(s), p.Transform.position) < 80f, 6f); if (Flat(p.Transform.position, before) > 1.2f) return;
            await c.Wait(.8f); p.Touch("hand", 1.6f); c.Two.Set(N, c.Two.Num(N) + 1); await c.Wait(2f);
        }

        /// <summary>One alone hides from nobody. There is no counting, only silence, and then the dark.</summary>
        static async Awaitable AloneInTheCoats(StoryContext c)
        {
            using var goal = c.Goal("hide", BotHides[1], StoryContext.At(BotHides[1]).Pos, 1.2f); await c.Until(() => G.Player?.HidingIn != null, 60f); await c.Wait(Kit.Bot ? 8f : 22f); var p = G.Player; if (p == null) return;
            Vector3 before = c.Me; if (p.HidingIn is { } id && G.Layout.Hide.TryGetValue(id, out var h)) before = h.Pos + Quaternion.Euler(0f, h.Yaw, 0f) * Vector3.forward * 1.5f; await c.Until(() => !Seen(before) && (G.Enemies?.Mannequin(Twin) is not { } m || !m.Transform || !Seen(m.Transform.position)), 20f); G.Enemies?.Despawn(Twin); Figure(before, Yaw(before, c.Me), "stand"); c.Sfx("mannequin_scrape", before, .5f); c.Two.Set(N, 1);
            using var out_ = c.Goal("goto", "bellamys_door", StoryContext.Pos("bellamys_door"), 2f); await c.Until(() => false);
        }

        static async Awaitable Who(StoryContext c)
        {
            c.Music(MusicState.Unease, 2f); if (!Pair) { await c.Wait(4f); return; } int s = Seeker(c), h = Hider(c); string seeks = s == 1 ? "zoe" : "danny", hid = h == 1 ? "zoe" : "danny"; bool found = c.Two.Num(M) == 1;
            using var goal = c.Goal("goto", "bellamys_center", StoryContext.Pos("bellamys_center"), 2f); if (found) { if (Mine == h && G.Player?.HidingIn != null) G.Player.LeaveHiding(); await c.Say("co1_05_" + seeks + "_03"); c.Sfx("hangers_ring", StoryContext.Up(RailIds[0], 1.4f), .35f); }
            await c.Wait(CoopTalk.On ? 6f : 14f); await Bark(c, "co1_05_" + hid + "_04", "co1_05_" + seeks + "_05"); await c.Wait(2f);
        }
    }
}
