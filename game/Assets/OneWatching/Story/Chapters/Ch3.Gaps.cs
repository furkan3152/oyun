using System.Collections.Generic;
using UnityEngine;
namespace OneWatching
{
    /// <summary>The wide gap of the second row and the narrow one at the wall, metres east and south of storage_center: who stands in it, and where they stand once they have made room.</summary>
    public static class StoreGaps
    {
        public static readonly Vector2[] WideShut = { new(-1.4f, .4f), new(-.6f, .4f), new(.2f, .4f), new(1f, .4f), new(2.5f, .4f) }, WideOpen = { new(-1.4f, .4f), new(-1.4f, -.8f), new(1f, -.8f), new(1f, .4f), new(2.5f, .4f) };
        public static readonly Vector2[] NarrowShut = { new(6.7f, .4f), new(8.1f, .4f) }, NarrowOpen = { new(6.05f, 1.5f), new(8.85f, 1.5f) };
        /// <summary>The ones of the row itself, who never leave it, from west to east.</summary>
        public static readonly float[] Row = { -2.2f, 1.8f, 3.2f, 4.6f, 6f, 7.4f, 8.8f }; public const float Z = .4f;
        /// <summary>The widest opening between two who stand in the line, from one end to the other, metres between their shoulders.</summary>
        public static float Widest(IEnumerable<Vector2> inLine, float from, float to)
        {
            var x = new List<float>(); foreach (float r in Row) if (r >= from && r <= to) x.Add(r); foreach (var p in inLine) if (Mathf.Abs(p.y - Z) < .3f && p.x >= from && p.x <= to) x.Add(p.x);
            x.Sort(); float most = 0f; for (int i = 1; i < x.Count; i++) most = Mathf.Max(most, x[i] - x[i - 1] - .44f); return most;
        }
    }
    // c3.02, what happens to whoever only wants to get across. Once it is dark before him for a second, and then the rows have no gap any more. Light holds them, and this time it holds them in his way.
    public sealed partial class Ch3
    {
        const string StoreHunted = "store_hunted", StoreShut = "store_shut", Counted = "store_counted";
        /// <summary>Who steps into a gap: the row behind it. Whoever is ticked stays where he is, and the next one goes.</summary>
        static readonly int[] steps = { 29, 30, 31, 32, 34, 28, 35, 26, 25 }, frame = { 17, 18, 19, 22, 23 }; const int WideCord = 1, NarrowCord = 2;
        static Vector3 InStore(Vector2 at) => By("storage_center", at.x, at.y);
        /// <summary>A lamp with a cord burns over this place. His own light does not count: that one he takes along.</summary>
        static bool UnderLamp(Vector3 feet) => (G.World?.LightAt(feet + Vector3.up, false) ?? 0f) > .1f;

        sealed class Gap { public Vector2[] Shut, Open; public int Cord; public readonly List<int> Who = new(); public bool Made; public float Unwatched; public Vector3 Middle => InStore((Shut[Shut.Length > 2 ? 1 : 0] + Shut[Shut.Length > 2 ? 2 : 1]) * .5f); }
        static Gap[] TwoGaps() => new[] { new Gap { Shut = StoreGaps.WideShut, Open = StoreGaps.WideOpen, Cord = WideCord }, new Gap { Shut = StoreGaps.NarrowShut, Open = StoreGaps.NarrowOpen, Cord = NarrowCord } };
        static void Choose(Gap[] gaps, Count n) { int k = 0; foreach (var g in gaps) { g.Who.Clear(); while (g.Who.Count < g.Shut.Length && k < steps.Length) { int i = steps[k++]; if (i != n.Who && !n.Has(i) && Stock(i) is { State: MannequinState.Prop }) { g.Who.Add(i); n.Busy.Add(i); } } } foreach (int i in frame) n.Busy.Add(i); }
        static void StandIn(Gap g, int k, Vector2 at, Vector3 facing) { if (k >= g.Who.Count || Stock(g.Who[k]) is not { } m) return; var p = InStore(at); m.SetPose("stand"); m.Teleport(p, YawTo(p, facing)); m.TurnHeadTo(facing + Vector3.up * 1.6f); }
        /// <summary>The current for two lamps hangs over the two gaps. Whoever pulls a third cord puts out the older of them, and that is a way too.</summary>
        static void BothLamps(Count n) { foreach (int k in new[] { WideCord, NarrowCord }) { if (!Burns(n, k)) n.Burning.Add(k); Light(k, true); } }
        /** on the far side of the rows, and in this room: two floors further up he is not across */ static bool Beyond(StoryContext c) => Among(c.Room, "mannequin_storage") && c.Me.z > By("storage_center", 0f, -1.5f).z;

        /// <summary>The lamp before him goes out, his hand with the light flinches, and when it burns again they stand shoulder to shoulder under it. After that they make room in one way only: in the dark, behind his back.</summary>
        static async Awaitable Gaps(StoryContext c, Count n)
        {
            if (c.Speedrun) return; var gaps = TwoGaps(); await c.Until(() => Among(c.Room, "mannequin_storage")); Vector3 line = InStore(new Vector2(-.2f, .4f)); bool known = c.Get(StoreShut, false);
            if (!known)
            {
                float from = c.Me.z; await c.Until(() => n.Found || Through(c) || Among(c.Room, "mannequin_storage") && c.Me.z - from > 2f); if (n.Found || Through(c) || line.z - c.Me.z < 3.6f) return;
                var cord = Lamp(cords[WideCord].plan, cords[WideCord].old)?.Position ?? line + Vector3.up * 2f; Choose(gaps, n); n.CalmUntil = Mathf.Max(n.CalmUntil, c.Now + 30f); foreach (int b in n.Burning) Light(b, false); n.Burning.Clear(); c.Sfx("switch_click", cord, 1f, .9f); G.Player?.LowerLight(1.7f); await c.Wait(.25f); c.Keep(StoreShut, true);
                c.Sfx("mannequin_turn_many", line + Vector3.up, .8f); c.Caption("cap_scrape", line + Vector3.up); float until = c.Now + .9f; var left = new List<(Gap g, int k)>(); foreach (var g in gaps) for (int k = 0; k < g.Who.Count; k++) left.Add((g, k));
                while (left.Count > 0 && c.Now < until) { for (int j = left.Count - 1; j >= 0; j--) { var (g, k) = left[j]; var to = InStore(g.Shut[k]); if (Stock(g.Who[k]) is not { } m || Shown(m.Transform.position) || Shown(to) || Flat(to, c.Me) < 1.5f) continue; StandIn(g, k, g.Shut[k], c.Me); if (j % 2 == 0) c.Sfx("mannequin_scrape", to, .7f); left.RemoveAt(j); } await c.Frame(); }
                while (c.Now < until) await c.Frame(); LooksAfterHim(c); c.Sfx("switch_click", cord, .9f); BothLamps(n); c.Beside(async b => { await Noticed(b, () => gaps[0].Middle + Vector3.up * 1.4f, 9f, .5f, 24f); await Quiet(b); if (!Beyond(b) && b.First("c3_02_danny_06")) await b.Say("c3_02_danny_06"); });
            }
            else { Choose(gaps, n); n.CalmUntil = Mathf.Max(n.CalmUntil, c.Now + 20f); foreach (int b in n.Burning) Light(b, false); n.Burning.Clear(); BothLamps(n); foreach (var g in gaps) for (int k = 0; k < g.Who.Count; k++) if (!Shown(InStore(g.Shut[k])) || c.Loading) StandIn(g, k, g.Shut[k], c.Me); }
            n.Shut = gaps; c.Beside(b => Helps(b, n)); Again:
            while (!Beyond(c) && !Through(c))
            {
                await c.Frame(); foreach (var g in gaps)
                {
                    if (g.Made) continue; var mid = g.Middle; bool near = Flat(mid, c.Me) < 6f, watched = false; for (int k = 0; k < g.Who.Count && !watched; k++) if (Stock(g.Who[k]) is { } m) watched = Shown(m.Transform.position); bool dark = !Burns(n, g.Cord); g.Unwatched = near && dark && !watched ? g.Unwatched + c.Dt : 0f; if (g.Unwatched < 1.1f) continue;
                    // Nobody has pushed anybody. They have only been asked nicely.
                    g.Made = true; for (int k = 0; k < g.Who.Count; k++) { if (Shown(InStore(g.Open[k]))) { g.Made = false; break; } } if (!g.Made) continue; for (int k = 0; k < g.Who.Count; k++) { bool moves = g.Shut[k] != g.Open[k]; if (moves) { c.Sfx("mannequin_scrape", InStore(g.Open[k]), .95f); StandIn(g, k, g.Open[k], c.Me); } else Stock(g.Who[k])?.TurnHeadTo(G.Player?.EyePos ?? c.Me); } c.Caption("bark_cap_scrape_near", mid + Vector3.up, 2.4f); c.S.Progress(); c.Beside(async b => { await b.Wait(1.2f); if (!Beyond(b) && !n.Still && !b.S.Speaking && b.First("c3_02_danny_07")) await b.Say("c3_02_danny_07"); });
                }
            }
            if (Through(c)) return; n.Shut = null; n.Busy.Clear();
            // He is in. Behind him the row has no gap again, and nobody has to see it: he hears it.
            foreach (var g in gaps) if (g.Made) c.Beside(async b => { await b.Until(() => Through(b) || b.Me.z > line.z + 2.2f && !g.Who.Exists(i => Stock(i) is { } m && Shown(m.Transform.position)) && System.Array.TrueForAll(g.Shut, s => !Shown(InStore(s)) && Flat(InStore(s), b.Me) > 1.3f), 20f); if (Through(b) || g.Who.Exists(i => Stock(i) is { } m && Shown(m.Transform.position))) return; for (int k = 0; k < g.Who.Count; k++) if (Flat(InStore(g.Shut[k]), b.Me) > 1.2f) StandIn(g, k, g.Shut[k], b.Me); b.Sfx("mannequin_scrape", g.Middle, .9f); g.Made = false; });
            await CountsHim(c, n);
            // He has gone back to the near side, or out and round the house: the row is shut before him again, and opens again the same way.
            await c.Until(() => Through(c) || Among(c.Room, "mannequin_storage") && c.Me.z < line.z - .8f); if (Through(c)) return; foreach (var g in gaps) foreach (int i in g.Who) n.Busy.Add(i); foreach (int i in frame) n.Busy.Add(i); n.Shut = gaps; c.Beside(b => Helps(b, n)); goto Again;
        }
        /// <summary>Those at his back have turned round. Nobody has taken a step.</summary>
        static void LooksAfterHim(StoryContext c) { var eye = G.Player?.EyePos ?? c.Me; for (int i = 0; i < Standing; i++) if (i != Fallen && i != OnTheBench && Stock(i) is { State: MannequinState.Prop } m && Flat(m.Transform.position, c.Me) < 11f && !Shown(m.Transform.position)) m.TurnHeadTo(eye); }
        /// <summary>After forty seconds before a shut row somebody tells him how it is with the light. He need not know that there is a third way at the west wall, and one through the door to the back stairs.</summary>
        static async Awaitable Helps(StoryContext c, Count n)
        {
            float t = 0f; while (n.Shut != null && !Beyond(c) && !Through(c)) { await c.Frame(); bool made = System.Array.Exists(n.Shut, g => g.Made); t = made || !Among(c.Room, "mannequin_storage") ? 0f : t + c.Dt; if (t < 38f) continue; t = -40f; G.UI?.Toast(StoryContext.T("c3_02_ui_03_hint"), 7f); }
        }
        /// <summary>The way for a tester: to the gap, and when it is shut, the lamp out and the face away.</summary>
        static async Awaitable Crosses(StoryContext c, Count n)
        {
            while (!Through(c))
            {
                var shut = n.Shut; if (shut == null || Beyond(c) || shut[0].Made) { if (shut != null && shut[0].Made && !Beyond(c)) { using var through = c.Goal("goto", "store_gap_through", shut[0].Middle + Vector3.forward * 2.8f, .5f); await c.Until(() => Through(c) || Beyond(c) || n.Shut == null, 25f); await c.Frame(); continue; } using var on = c.Goal("goto", "studio_door", By("studio_door", -10.2f, -5.5f), .8f); await c.Until(() => Through(c) || !Beyond(c) && n.Shut != null && !n.Shut[0].Made || n.Still, 400f); if (n.Still) { using var s = c.Goal("wait", "counted"); await c.Until(() => !n.Still); } continue; }
                var g = shut[0]; if (!System.Array.Exists(g.Who.ToArray(), i => Stock(i) is { } m && Shown(m.Transform.position)) && Flat(g.Middle, c.Me) > 4f) { using var go = c.Goal("goto", "store_gap", g.Middle, 3f); await c.Until(() => Through(c) || Flat(g.Middle, c.Me) < 4f, 20f); await c.Frame(); continue; }
                if (Burns(n, g.Cord)) { using var pull = c.Goal("interact", "cord_" + (g.Cord + 1), Lamp(cords[g.Cord].plan, cords[g.Cord].old)?.Position + Vector3.down * 1.15f ?? g.Middle + Vector3.up * 1.7f, 1.5f); await c.Until(() => Through(c) || !Burns(n, g.Cord), 20f); await c.Frame(); continue; }
                using (c.Goal("look_away", "store_gap_away", g.Middle + Vector3.up * 1.3f)) await c.Until(() => Through(c) || g.Made || Burns(n, g.Cord), 12f); await c.Frame();
            }
        }

        /// <summary>Somebody counts them, in the dark, with a piece of chalk. It comes along the row towards him and goes on behind him. Whoever stands still is stock, and nobody does anything to stock. Whoever walks has been heard by all the others.</summary>
        static async Awaitable CountsHim(StoryContext c, Count n)
        {
            if (c.Get(Counted, false) || n.Found) return; if (Through(c) || Flat(c.Me, InStore(new Vector2(8.8f, -5f))) < 2.4f) return;
            bool east = c.Me.x > StoryContext.Pos("storage_center").x + 3f; Vector3 from = InStore(new Vector2(east ? -2.5f : 8.3f, -2.6f)); const int Before = 5, After = 4; n.Still = true; n.CalmUntil = Mathf.Max(n.CalmUntil, c.Now + 9f); c.Mute(.55f, .6f); bool stood = true; float since = c.Now;
            try
            {
                for (int i = 0; i < Before; i++) { var at = Vector3.Lerp(from, c.Me, i / (float)Before) + Vector3.up * .5f; c.Sfx("chalk_tick", at, .6f + i * .08f); if (i is 0 or 2) c.Caption("c3_02_cap_01", at, 2.2f); var was = c.Me; await c.Wait(.85f); if (Through(c)) return; if (i >= 2 && Flat(was, c.Me) > .5f) { stood = false; break; } }
                c.Keep(Counted, true); G.Run?.Mind.Note(Habit.HIDE, stood, "c3.02.stood");
                if (!stood)
                {
                    // It is quiet. That is worse. Then they turn, all of them, and two rows away somebody starts to walk.
                    await c.Wait(.5f); c.Sfx("mannequin_turn_many", c.Me + Vector3.up, 1f); LooksAfterHim(c); n.CalmUntil = 0f; n.Wakes = true; return;
                }
                var p = G.Player; Vector3 ear = (p?.EyePos ?? c.Me) + Vector3.down * .35f - Flatten(p?.LookDir ?? Vector3.forward) * .35f; c.Sfx("cloth_move", ear, .5f); await c.Wait(.2f); c.Sfx("chalk_tick", ear, 1f); G.UI?.Toast(StoryContext.T(c.NG ? "c3_02_ngp_62" : "c3_02_ui_61"), 3.5f); n.CalmUntil = Mathf.Max(n.CalmUntil, c.Now + 45f); await c.Wait(.9f); n.Still = false;
                Vector3 me2 = c.Me, on = InStore(new Vector2(east ? 9.2f : -8f, -3.4f)); for (int i = 1; i <= After; i++) { c.Sfx("chalk_tick", Vector3.Lerp(me2, on, i / (float)After) + Vector3.up * .5f, .7f - i * .1f); await c.Wait(.8f); } if (!Through(c)) { await Quiet(c); await c.Say("c3_02_danny_08"); }
            }
            finally { n.Still = false; c.Mute(0f, 2f); }
        }
    }
}
