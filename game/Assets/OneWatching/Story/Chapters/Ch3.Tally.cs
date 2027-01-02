using UnityEngine;
namespace OneWatching
{
    /// <summary>How somebody counts who cannot see: four short strokes and one across, and then he listens whether anybody has moved. The chalk is louder than a step, and not louder than somebody who runs or something that falls.</summary>
    public sealed class Tally
    {
        public enum Tell { None, Stroke, Across, Listens, Heard, CountsOn }
        public const int Strokes = 4; public const float Each = .62f, Across = .95f, /** nobody stops on the spot: so long after the last stroke he may still be walking */ Grace = .75f, Enough = .3f, TooLoud = .7f, After = 2.2f;
        readonly float silence; float t, heard; int drawn; bool stopped;
        public bool Listening { get; private set; } /** bundles he has drawn to the end */ public int Bundles { get; private set; } /** how often the other one was heard */ public int Strikes { get; private set; }
        public Tally(float silence) { this.silence = Mathf.Max(Grace + Enough * 2f, silence); }
        /// <param name="moves">he walks, or moves something</param><param name="runs">so loud that it can be heard over the chalk</param>
        public Tell Tick(bool moves, bool runs, float dt)
        {
            t += dt; if (stopped) { if (t < After) return Tell.None; stopped = false; t = 0f; drawn = 0; Listening = false; return Tell.CountsOn; }
            bool audible = Listening ? moves && t > Grace : runs; heard = audible ? heard + dt : Mathf.Max(0f, heard - dt * .5f); if (heard > (Listening ? Enough : TooLoud)) { heard = 0f; t = 0f; stopped = true; Listening = true; Strikes++; return Tell.Heard; }
            if (Listening) { if (t < silence) return Tell.None; Listening = false; t = 0f; drawn = 0; heard = 0f; return Tell.CountsOn; }
            if (drawn < Strokes) { if (t < Each) return Tell.None; t = 0f; drawn++; return Tell.Stroke; } if (drawn == Strokes) { if (t < Each) return Tell.None; t = 0f; drawn++; return Tell.Across; }
            if (t < Across) return Tell.None; t = 0f; heard = 0f; Listening = true; Bundles++; return Tell.Listens;
        }
        /// <summary>How far he comes along the row with one bundle: in long strides while the other is far off, one figure at a time at the end.</summary>
        public static float Stride(float far) => Mathf.Max(1.5f, far * .3f);
    }

    // c3.02, the second half of the room. Sixty figures and one who counts them, and he always forgets himself. He can be heard and not seen, and he hears as well as he is heard.
    public sealed partial class Ch3
    {
        const string RailAside = "store_rail", RailId = "store_rail"; const float CountLane = -3.7f;
        /// <summary>A rail of wrapped coats that somebody has rolled before the door to the studio. Metres east and south of storage_center.</summary>
        public static readonly Vector2 railShut = new(9.3f, -5f), railOpen = new(9.3f, -6.35f);
        static Vector3 RailNow(Count n) => InStore(Vector2.Lerp(railShut, railOpen, n.Rail)); /** the end one takes hold of, at the height of a hand */ static Vector3 RailGrip(Count n) => RailNow(n) + new Vector3(-.36f, 1.15f, -.3f);
        static void PutRail(StoryContext c, bool aside) { var g = c.Spawn("rack_rail", InStore(railShut), 90f, RailId, true); if (g) g.transform.position = InStore(aside ? railOpen : railShut); }

        /// <summary>Two hands on the bar, and it rolls as long as he leans on it. One of the four wheels has not been oiled since somebody last needed the door.</summary>
        static void Rail(StoryContext c, Count n)
        {
            n.Rail = c.Speedrun || c.Get(RailAside, false) ? 1f : 0f; var g = G.World?.Prop(RailId); if (!g || n.Rail >= 1f) return; g.transform.position = RailNow(n); float whole = c.ByDiff(5.4f, 6.6f, 7.8f) /* longer than it counts: he has to stop once with his hands full */, next = 0f;
            var grip = new StorySpot("store_rail", () => RailGrip(n), () => StoryContext.T("c3_02_ui_04")) { Once = false, NeedsHands = true, Range = 2f, When = () => n.Rail < 1f }.Add(); c.OnLeave(grip.Dispose);
            c.Beside(async b => { await Noticed(b, () => RailNow(n) + Vector3.up, 5f, .5f, 26f); if (n.Rail > 0f) return; await Quiet(b, 4f); if (n.Rail <= 0f && b.First("c3_02_danny_10")) await b.Say("c3_02_danny_10"); });
            c.Beside(async b =>
            {
                while (n.Rail < 1f)
                {
                    await b.Frame(); n.Rolls = grip.Gripped; if (!n.Rolls || !g) { next = Mathf.Min(next, .1f); continue; } n.Rail = Mathf.Min(1f, n.Rail + b.Dt / whole); g.transform.position = RailNow(n);
                    if ((next -= b.Dt) <= 0f) { next = 1.1f; b.Sfx("trolley_roll", RailNow(n), .7f, 1.1f); b.Sfx("valve_squeak", RailNow(n) + Vector3.up * .1f, .35f, 1.5f); b.Caption("c3_02_cap_05", RailNow(n), 1.4f); G.Enemies?.MakeNoise(RailNow(n), .3f); }
                }
                n.Rolls = false; grip.LetGo(); b.Sfx("hangers_swing", RailNow(n) + Vector3.up * 1.4f, .8f); b.Keep(RailAside, true); b.S.Progress();
            });
        }

        /// <summary>The one who counts comes along the row, to the end of it or to him. While the chalk scratches he can walk and push; when it is still, he had better be too. Whoever is heard is no stock. Whoever stands until it has reached him is: sixty-one, and from then on nobody looks for him. Light holds it as it holds all of them, and the right tag ends it.</summary>
        static async Awaitable CountsHim(StoryContext c, Count n)
        {
            if (c.Get(Counted, false) || n.Found || Through(c)) return; var tally = new Tally(c.ByDiff(2.5f, 2.9f, 3.3f)); var body = n.Who == Odd ? Stock(Odd) : null; Vector3 at = InStore(new Vector2(c.Me.x > StoryContext.Pos("storage_center").x - 1.5f ? -8.3f : 8f, CountLane)), was = c.Me; var ear = Vector3.up * .5f;
            n.Tally = tally; n.Still = true; c.Mute(.45f, .8f); float began = c.Now, told = 0f; bool held = false, stood = true; int freed = c.ByDiff(3, 2, 2);
            void Steps(Vector3 to) { at = to; if (body?.Transform && !Shown(body.Transform.position) && !Shown(to) && Flat(to, c.Me) > 1.2f && Fits(to)) { body.SetPose("reach_low"); body.Teleport(to, YawTo(to, c.Me)); } }
            Vector3 Nearer(float by) { float far = Flat(at, c.Me); var to = far < 1.5f ? at : Vector3.MoveTowards(at, new Vector3(c.Me.x, at.y, c.Me.z), Mathf.Min(by, far - 1.1f)); return to; }
            Steps(at); c.Caption("c3_02_cap_01", at + ear, 2.6f);
            try
            {
                while (true)
                {
                    await c.Frame(); if (Through(c)) return; if (n.Found) { c.Sfx("porcelain_set", at, .5f, 1.5f); c.Caption("c3_02_cap_06", at, 2.6f); c.Keep(Counted, true); return; } if (!Beyond(c)) return;
                    var p = G.Player; float speed = c.Dt > 0f ? Flat(was, c.Me) / c.Dt : 0f; was = c.Me; bool low = p?.IsCrouching ?? false, hidden = p?.HidingIn != null; if (tally.Strikes < freed) n.CalmUntil = Mathf.Max(n.CalmUntil, c.Now + 6f);
                    told += c.Dt; if (told > 36f) { told = -60f; G.UI?.Toast(StoryContext.T("c3_02_ui_05_hint"), 7f); }
                    // In light it is one of them, and none of them has ever held a piece of chalk.
                    bool now = UnderLamp(at) || body?.Transform && Flat(body.Transform.position, at) < .3f && Shown(body.Transform.position); if (now != held) { held = now; n.Held = held; if (held) c.Sfx("mannequin_hand", at + ear, .5f); } if (held) { c.S.Progress(); continue; }
                    bool moves = !hidden && speed > (low && Flat(at, c.Me) > 4f ? 1.6f : .45f) || n.Rolls, runs = !hidden && (p?.IsRunning ?? false) && speed > 2f;
                    switch (tally.Tick(moves, runs, c.Dt))
                    {
                        case Tally.Tell.Stroke: c.Sfx("chalk_tick", at + ear, .95f, .94f + tally.Bundles % 3 * .04f); break;
                        case Tally.Tell.Across: c.Sfx("chalk_tick", at + ear, 1f, .6f); if (tally.Bundles < 3) c.Caption("c3_02_cap_02", at + ear, 1.5f); break;
                        case Tally.Tell.Listens: c.Caption("c3_02_cap_03", at + ear, 1.9f); break;
                        case Tally.Tell.CountsOn:
                            if (Flat(at, c.Me) < 1.8f && tally.Strikes < freed + 1) { await Counts(); return; } Steps(Nearer(Tally.Stride(Flat(at, c.Me)))); c.Sfx("mannequin_scrape", at, .3f); break;
                        case Tally.Tell.Heard:
                            // It is quiet. That is worse. Then they turn, all of them.
                            stood = false; c.Caption("c3_02_cap_04", at + ear, 2.2f); c.Sfx("mannequin_turn_many", c.Me + Vector3.up, .9f); LooksAfterHim(c); Steps(Nearer(Mathf.Max(2f, Flat(at, c.Me) * .45f))); c.Sfx("mannequin_scrape", at, .8f); if (tally.Strikes == 1) told = Mathf.Max(told, 24f);
                            if (tally.Strikes >= freed) { n.CalmUntil = 0f; n.Wakes = true; } else if (c.First("c3_02_danny_09")) c.Beside(async b => { await b.Wait(1f); await Quiet(b, 3f); if (!Through(b)) await b.Say("c3_02_danny_09"); }); break;
                    }
                }
            }
            finally { n.Still = false; n.Tally = null; n.Held = false; c.Mute(0f, 2f); G.Run?.Mind.Note(Habit.HIDE, stood && c.Now - began > 8f, "c3.02.stood"); }

            async Awaitable Counts()
            {
                var p = G.Player; Vector3 back = (p?.EyePos ?? c.Me) + Vector3.down * .35f - Flatten(p?.LookDir ?? Vector3.forward) * .35f; c.Sfx("cloth_move", back, .5f); await c.Wait(.25f); c.Sfx("chalk_tick", back, 1f); c.Keep(Counted, true); G.UI?.Toast(StoryContext.T(c.NG ? "c3_02_ngp_62" : "c3_02_ui_61"), 3.5f); n.CalmUntil = Mathf.Max(n.CalmUntil, c.Now + 60f); n.Still = false; n.Tally = null;
                Vector3 from = c.Me, on = InStore(new Vector2(at.x < c.Me.x ? 8f : -8.3f, CountLane)); c.Beside(async b => { for (int i = 1; i <= 4; i++) { await b.Wait(.75f); b.Sfx("chalk_tick", Vector3.Lerp(from, on, i / 4f) + ear, .7f - i * .1f); } if (Through(b)) return; await Quiet(b); await b.Say("c3_02_danny_08"); }); await c.Frame();
            }
        }

        /// <summary>The way for a tester through the second half: walks and pushes while it counts, stands while it listens. A beginner first has to be heard once, and a careful one stands until he is counted.</summary>
        static async Awaitable PastTheCount(StoryContext c, Count n)
        {
            bool Stops() => n.Tally is { Listening: true } t && !n.Held && (FirstTime.Now == null || t.Strikes > 0 || t.Bundles > 2); bool On() => Through(c) || !Beyond(c);
            // Somebody careful does not trust the rhythm. Once he knows that it listens he does not stir any more, and it comes, and it counts him.
            if (FirstTime.Now is { Pace: >= .75f } && n.Tally is { } it && !n.Held && (it.Strikes > 0 || it.Bundles > 2)) { using var still = c.Goal("wait", "store_stands"); await c.Until(() => On() || n.Tally == null || n.Held, 60f); return; }
            if (Stops()) { using var s = c.Goal("wait", "store_listens"); await c.Until(() => On() || !Stops(), 9f); return; }
            if (n.Rail < 1f) { bool Near() => Flat(c.Me, RailGrip(n)) < (n.Rail > 0f ? 1.9f : 1.3f); bool near = Near(); using var g = near ? c.Goal("hold", "store_rail", RailGrip(n), 1.5f) : c.Goal("goto", "store_rail", RailNow(n) + Vector3.left + Vector3.back * .3f, .5f); await c.Until(() => On() || Stops() || n.Rail >= 1f || Near() != near, 20f); return; }
            using var on = c.Goal("goto", "studio_door", InStore(new Vector2(11.6f, -4.7f)), .8f); await c.Until(() => On() || Stops(), 30f);
        }
    }
}
