using UnityEngine;
namespace OneWatching
{
    // co1.07: one sees everything and says nothing. The other one feels it in the arms.
    public sealed partial class CoopNight1
    {
        const float Tall = .86f, RingUp = 3f; const int Slides = 100; static readonly Vector3 WasherFrom = P(-10.6f, 5f, -31.2f), WasherTo = P(-7f, 5f, -29.6f), Sheet = P(-16.85f, 7.1f, -49.2f); static float wobble; static Vector3 Lid => WasherTo + Vector3.up * Tall;
        static Vector3 WasherAt(StoryContext c) { float k = c.Two.Step > 0 ? 1f : c.Two.Job is { } j ? Mathf.Clamp01(j.Work / j.Steps) : 0f; return Vector3.Lerp(WasherFrom, WasherTo, k); } static Vector3 Across { get { var d = (WasherTo - WasherFrom).normalized; return new Vector3(d.z, 0f, -d.x); } }
        /** who stands on it, or -1 */ static int Above() { for (int i = 0; i < 2; i++) if (Plays(i) && Feet(i).y > 5f + Tall - .3f && Feet(i).y < 7f && Flat(Feet(i), WasherTo) < .9f) return i; return -1; }
        static Beat Washer()
        {
            var hold = new WasherHold(); Vector3 was = default; float smooth = 0f;
            return new PairBeat
            {
                Id = "co1.07_hold_it_still", Building = "c2.01", Setup = WasherSetup, End = c => { Num(c, N, 0); Num(c, M, 0); },
                Steps = new[]
                {
                    // 0: it rolls on small wheels, and it squeaks
                    new PairStep { Enter = c => c.Objective("co1_07_ui_01", "cat_ladder_home", "co1_07_ui_01_hint"), Job = night => new PairJob("co1.07_roll", 8, 1f, refusals: night.Refusals), First = () => WasherAt(StoryTwo) + Across * .72f, Second = () => WasherAt(StoryTwo) - Across * .72f, FirstDoes = "co1_07_ui_02", SecondDoes = "co1_07_ui_02", Danny = Rolls, Zoe = Rolls, Cue = (c, cue) => { if ((cue & JobCue.Step) != 0) c.Sfx("trolley_roll", WasherAt(c), .6f, 1.2f); } },
                    // 1: one above with a hand in the dark, one below with both arms round it. N counts the slides, M the falls
                    new PairStep
                    {
                        Enter = c => { hold = new WasherHold(); was = default; smooth = 0f; c.Objective("co1_07_ui_01", "cat_ladder_home", "co1_07_ui_01_hint"); }, Job = night => new PairJob("co1.07_ring", 8, 1.05f, refusals: night.Refusals), First = () => Lid + Vector3.up * .8f, Second = () => WasherTo + Across * .7f, Reach = .5f, FirstDoes = "co1_07_ui_04", SecondDoes = "co1_07_ui_05", Danny = UpAndDown, Zoe = UpAndDown,
                        Cue = (c, cue) => { if ((cue & JobCue.Step) != 0) c.Sfx("chain_link", WasherTo + Vector3.up * RingUp, .35f, 1.4f); }
                    },
                    // 2: it comes down by itself, slow, oiled
                    Scene(null, async c => { Down(); c.Caption("cap_ladder", WasherTo + Vector3.up * 2f, 2.5f); c.S.Progress(); await c.Wait(4f); }, c => c.Done())
                }
            };
            // the decider feels how the one above turns his head
            void Watch(StoryContext c)
            {
                int up = Above(); if (up < 0) { was = default; return; } var look = LookOf(up); float turn = was == default || c.Dt <= 0f ? 0f : Vector3.Angle(was, look) / c.Dt; was = look; smooth = Mathf.Lerp(smooth, turn, 1f - Mathf.Exp(-9f * c.Dt)); int low = 1 - up; bool help = !Pair || !Plays(low); if (help) return;
                Vector3 wish = low == Mine ? G.Coop?.MyWish ?? Vector3.zero : Him.Wish; bool before = hold.Sliding; var now = hold.Tick(c.Dt, c.Two.Num(M) > 3 ? smooth * .5f : smooth /* after four falls it stands in the hollow it has made */, Holds(low), wish.sqrMagnitude > .06f); if (now == WasherHold.Is.Slides && !before) c.Two.Set(N, Mathf.Min(Slides, c.Two.Num(N) + 1)); else if (now == WasherHold.Is.Falls) c.Two.Set(M, Mathf.Min(Slides, c.Two.Num(M) + 1));
            }
            async Awaitable UpAndDown(StoryContext c)
            {
                c.Beside(TheSheet); c.Beside(Shoes); var top = Lid; int slid = c.Two.Num(N), fell = c.Two.Num(M); System.IDisposable cage = null, ring = null; float away = 0f, climbs = c.Now; var body = WasherBody(c); c.OnLeave(() => { cage?.Dispose(); cage = null; ring?.Dispose(); ring = null; });
                void Up() { if (cage != null || Above() >= 0) return; G.Player?.Teleport(top + Vector3.up * .02f, G.Player.Transform.eulerAngles.y); cage = c.Cage(top, .13f); c.Sfx("foot_metal", top, .7f); c.Allow(false, false, false, true, true, true); climbs = c.Now; away = 0f; }
                void Off(bool falls) { if (cage == null) return; cage.Dispose(); cage = null; G.Player?.Teleport(WasherTo - Across * 1.05f, Yaw(WasherTo - Across, WasherTo)); c.Allow(); if (falls) { G.Player?.Shake(.6f, .5f); c.Sfx("body_fall", c.Me, .9f); } else c.Sfx("foot_land", c.Me, .5f); }
                using var climb = c.Spot("first_climb", top + Vector3.up * .1f, "co1_07_ui_03", _ => Up(), 0f, 2f, false, () => cage == null && Above() < 0);
                while (true)
                {
                    if (c.Decides) Watch(c); if (Kit.Bot && Mine == 1 && cage != null && ring == null) ring = c.Goal("hold", "co1.07_hold_it_still_first", Lid + Vector3.up * 1.9f, 1f); else if (ring != null && cage == null) { ring.Dispose(); ring = null; } if (Kit.Bot && cage == null && Above() < 0 && (Mine == 0 || !Pair) && Is(Mine, WasherTo, 2.4f) && c.Now - climbs > 2f) Up();
                    // there is a way down for whoever wants down
                    if (cage != null && c.Now - climbs > 1f && !Kit.Bot) { away = GameInput.Move.sqrMagnitude > .3f && !Holds(Mine) ? away + c.Dt : 0f; if (away > .5f) Off(false); }
                    if (c.Two.Num(N) > slid) { slid = c.Two.Num(N); c.Sfx("trolley_roll", WasherTo, .8f, .8f); c.Caption("co1_07_cap_01", WasherTo, 1.5f); wobble = 1f; if (cage != null || Holds(Mine)) G.Player?.Shake(.25f, .8f); if (Mine != Above()) c.Glance(WasherTo + Vector3.up * .6f, .3f, 1f); }
                    if (c.Two.Num(M) > fell) { fell = c.Two.Num(M); Off(true); c.Caption("co1_07_cap_02", WasherTo, 1.5f); if (c.Decides) G.Enemies?.MakeNoise(WasherTo, .6f); }
                    wobble = Mathf.MoveTowards(wobble, 0f, c.Dt * .8f); if (body) body.position = WasherTo + Across * (Mathf.Sin(c.Now * 9f) * .05f * wobble); await c.Frame();
                }
            }
        }
        /** a place is asked for without its scene */ static StoryContext StoryTwo; static Transform WasherBody(StoryContext c) { var g = G.World?.Prop("first_washer"); if (!g) g = c.Spawn("washer", WasherAt(c), -90f, "first_washer", true); return g ? g.transform : null; }
        static void Down() { if (G.World != null && !G.World.LadderDown("ladder_home")) G.World.PullLadder("ladder_home"); }
        static void WasherSetup(StoryContext c, int step)
        {
            StoryTwo = c; wobble = 0f; c.Stage(new Stage { At = "home_entry", Light = LightPreset.Blackout, Music = MusicState.Unease, Viewers = 63 }); c.Allow(); Lay(c); Num(c, Number, 1); if (step == 0) { Num(c, N, 0); Num(c, M, 0); } var body = WasherBody(c); if (body) body.position = WasherAt(c); for (int i = 1; i <= LampRound.Rooms; i++) G.World?.SetLamps(LampOf(i), false, "guard"); if (step >= 2) { Down(); MadeBed(c); }
        }
        static async Awaitable Rolls(StoryContext c) { StoryTwo = c; var body = WasherBody(c); while (true) { if (body) body.position = Vector3.Lerp(body.position, WasherAt(c), 1f - Mathf.Exp(-10f * c.Dt)); await c.Frame(); } }

        static readonly Color Linen = new(.86f, .85f, .82f);
        /// <summary>Over the wall of the first room a sheet goes up and comes down. The third time it stays up, for as long as somebody looks at it.</summary>
        static async Awaitable TheSheet(StoryContext c)
        {
            if (!c.First("first_sheet")) return; await c.Until(() => c.Two.Step != 1 || Above() >= 0 && c.Two.Job is { Step: >= 2 }); if (c.Two.Step != 1) { MadeBed(c); return; } var sheet = Kit.Plank(c, "first_sheet", Sheet + Vector3.down * 1.4f, new Vector3(1.9f, 1.3f, .03f), Linen, .05f); var hands = new Transform[2]; for (int i = 0; i < 2; i++) hands[i] = Kit.Plank(c, "first_glove", Sheet, new Vector3(.12f, .13f, .1f), Color.white, .1f);
            sheet.rotation = Quaternion.Euler(0f, Yaw(Sheet, WasherTo), 0f); void At(float k) { sheet.position = Sheet + Vector3.up * Mathf.Lerp(-1.4f, .95f, k); for (int i = 0; i < 2; i++) { hands[i].position = sheet.position + sheet.rotation * new Vector3(i == 0 ? -.93f : .93f, .64f, .02f); hands[i].rotation = sheet.rotation; } } async Awaitable Go(float from, float to, float s) { for (float t = 0f; t < s; t += c.Dt) { At(Mathf.Lerp(from, to, Mathf.SmoothStep(0f, 1f, t / s))); await c.Frame(); } At(to); }
            for (int i = 0; i < 2; i++) { await Go(0f, 1f, 1.1f); c.Sfx(Kit.Sound("dust_sheet", "cloth_move"), Sheet, .35f); await Go(1f, 0f, 1.3f); await c.Wait(i == 0 ? 1.4f : 2.2f); }
            await Go(0f, 1f, 1.2f); for (float t = 0f, off = 0f; t < 25f && off < .6f; t += c.Dt) { int up = Above(); off = t > 2f && (up < 0 || Vector3.Angle(LookOf(up), Sheet + Vector3.up - EyeOf(up)) > 28f) ? off + c.Dt : 0f; await c.Frame(); } await Go(1f, 0f, .8f); if (sheet) sheet.gameObject.SetActive(false); foreach (var h in hands) if (h) h.gameObject.SetActive(false); MadeBed(c);
        }
        /// <summary>Turned back for the night, on both sides.</summary>
        static void MadeBed(StoryContext c) { if (c.S.Root.Find("first_turned")) return; Vector3 bed = P(-17.2f, 5.62f, -50.8f); for (int i = 0; i < 2; i++) { var t = Kit.Plank(c, "first_turned", bed + new Vector3(i == 0 ? -.4f : .4f, .02f, -.25f), new Vector3(.75f, .03f, .5f), Linen, .05f); t.rotation = Quaternion.Euler(0f, i == 0 ? 24f : -24f, 0f); } }
        static async Awaitable Shoes(StoryContext c)
        {
            await c.Until(() => c.Two.Step != 1 || Pair && Above() >= 0 && c.Two.Job is { Step: >= 3 }); if (c.Two.Step != 1 || !c.First("first_shoes")) return; int low = 1 - Above(); if (low == 0) await Bark(c, "co1_07_danny_01", "co1_07_zoe_01", "co1_07_danny_02"); else if (low == 1) await Bark(c, "co1_07_zoe_02", "co1_07_danny_03", "co1_07_zoe_03");
        }
    }
}
