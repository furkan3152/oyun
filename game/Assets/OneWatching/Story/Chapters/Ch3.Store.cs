using System;
using System.Collections.Generic;
using UnityEngine;
namespace OneWatching
{
    // c3.02. Sixty of them: forty-eight stand, eight lie in their crates and four are wrapped. He counts sixty-one, and nobody has asked him to count.
    public sealed partial class Ch3
    {
        // Four rows of twelve, metres east and south of storage_center. Between them is room for one person who turns his shoulders, and one way through is as wide as a cart.
        static readonly Vector2[] stock =
        {
            new(-9.2f, 6.4f), new(-6.9f, 6.4f), new(-5.5f, 6.4f), new(-4.1f, 6.4f), new(-2.7f, 6.4f), new(-1.3f, 6.4f), new(1.8f, 6.4f), new(3.2f, 6.4f), new(4.6f, 6.4f), new(8.2f, 5.6f), new(-8.6f, 7.6f), new(-3.5f, 7.6f),
            new(-9.2f, .4f), new(-7.8f, .4f), new(-6.4f, .4f), new(-5f, .4f), new(-3.6f, .4f), new(-2.2f, .4f), new(1.8f, .4f), new(3.2f, .4f), new(4.6f, .4f), new(6f, .4f), new(7.4f, .4f), new(8.8f, .4f),
            new(-9.2f, -2.4f), new(-7.8f, -2.4f), new(-6.4f, -2.4f), new(-5f, -2.4f), new(-3.6f, -2.4f), new(-2.2f, -2.4f), new(-.8f, -2.4f), new(1.8f, -2.4f), new(3.2f, -2.4f), new(4.6f, -2.4f), new(6f, -2.4f), new(7.4f, -2.4f),
            new(.7f, -5f), new(-3.8f, -7.3f), new(-2.4f, -7.3f), new(-1f, -7.3f), new(3.2f, -7.3f), new(4.6f, -7.3f), new(7.2f, -7.3f), new(8.6f, -7.3f), new(-9.2f, -9.9f), new(-4.3f, -9.9f), new(-2.9f, -9.9f), new(-1.5f, -9.9f),
        };
        const int Standing = 48, Row = 12, Odd = 48, OnTheBench = 9, Fallen = 36; const string OddId = "stock_hold";
        /// <summary>Where one more can stand without being in anybody's way: beside the studio door, at the back wall, in the first row.</summary>
        static readonly Vector2[] spare = { new(8.8f, -2.4f), new(0f, -9.9f), new(-8.05f, 6.4f) };
        static readonly string[] stockIds = Ids(), stockPose = { "stand", "hand_on_hip", "arms_crossed", "stand", "display_coat", "look_over_shoulder", "stand", "present" };
        static string[] Ids() { var a = new string[Standing]; for (int i = 0; i < a.Length; i++) a[i] = "stock_" + (i + 1).ToString("00"); return a; }
        static Vector3 StockAt(int i) => By("storage_center", stock[i].x, stock[i].y); static IMannequin Stock(int i) => G.Enemies?.Mannequin(i == Odd ? OddId : stockIds[i]);
        static string PoseOf(int i, bool up) => i == Fallen && !up ? "lie_front" : i == OnTheBench ? "sit" : stockPose[i * 5 % stockPose.Length];

        /// <summary>Puts out what is missing, so many at a time, their backs to the door. Returns how many are still to come.</summary>
        static int PutStock(int atOnce)
        {
            if (G.Enemies == null || G.Layout == null || !G.Layout.Has("storage_center")) return 0; int left = 0; bool up = G.Game?.Get(FallenUp, false) ?? false;
            for (int i = 0; i < Standing; i++)
            {
                if (G.Enemies.Mannequin(stockIds[i]) != null) continue; if (atOnce-- <= 0) { left++; continue; }
                G.Enemies.SpawnMannequin(stockIds[i], StockAt(i), i == OnTheBench ? 270f : i == Fallen ? 96f : i * 37 % 13 - 6f, PoseOf(i, up)); var m = G.Enemies.Mannequin(stockIds[i]); if (m != null) m.State = MannequinState.Prop;
            }
            return left;
        }
        static void ClearStock() { if (G.Enemies == null) return; foreach (var id in stockIds) if (G.Enemies.Mannequin(id) != null) G.Enemies.Despawn(id); if (G.Enemies.Mannequin(OddId) != null) G.Enemies.Despawn(OddId); }

        static readonly (string plan, string old, Vector2 at)[] cords = { ("cord_1", "storage_row_1", new(1f, 8.2f)), ("cord_2", "storage_row_2", new(1f, 1.4f)), ("cord_3", "storage_row_3", new(7f, 1.4f)), ("cord_4", "storage_row_4", new(1f, -6.6f)) };
        static readonly (int figure, string tag)[] tags = { (6, "c3_02_tag_01"), (13, "c3_02_tag_02"), (19, "c3_02_tag_03"), (27, "c3_02_tag_04"), (33, "c3_02_tag_05"), (41, "c3_02_tag_06") };

        static void StoreSetup(StoryContext c)
        {
            Below(c, "storage_door", MusicState.Dread); PutStock(int.MaxValue); for (int i = 0; i < cords.Length; i++) { var l = Lamp(cords[i].plan, cords[i].old); if (l != null) { l.Blink(0f, 0f); l.On = i == 1; } }
            // the one who waits on the bench has been waiting for a while
            c.Spawn("blood_temple_run", StockAt(OnTheBench) + new Vector3(-.12f, 1.22f, .04f), 270f, "blood_bench", true); foreach (var (f, _) in tags) c.Spawn("tag_foot", StockAt(f) + new Vector3(.12f, .06f, -.1f), f * 23 % 40, "tag_" + stockIds[f], true);
        }
        static void StoreEnd(StoryContext c)
        {
            // Whoever has started to walk goes home when nobody looks. The ones he has ticked never started.
            for (int i = 0; i < Standing; i++) if (Stock(i) is { State: MannequinState.Hunting or MannequinState.Stalker } m) m.State = MannequinState.Returned;
        }

        /// <summary>What one visit to the store knows. Nothing of it is needed later but what stands in the flags.</summary>
        sealed class Count
        {
            public ulong Ticked; public int Ticks, Who = Odd, Near = -1; public bool Found, Turned; public float CalmUntil, Next = 25f; public readonly float[] Looked = new float[Standing + 1]; public readonly List<int> Burning = new() { 1 }; public int Walking;
            public bool Has(int i) => (Ticked >> i & 1) != 0; public void Tick(int i) { if (Has(i)) return; Ticked |= 1ul << i; Ticks++; }
        }
        static bool Burns(Count n, int row) => n.Burning.Contains(row);
        static bool Through(StoryContext c) => Among(c.Room, "studio_1996 svc_b_n workshop costume_store generator svc_b_e");

        static async Awaitable SixtyOne(StoryContext c)
        {
            string version = c.Version("8"); var n = new Count(); if (ulong.TryParse(c.Get(Ticks, ""), out var had)) { for (int i = 0; i <= Odd; i++) if ((had >> i & 1) != 0) n.Tick(i); } n.Found = c.Get(HoldFound, false);
            c.Objective("c3_02_ui_01", "studio_door", "c3_02_ui_01_hint"); c.SideRoom("workshop"); c.Clip("N05", () => StoryContext.Up("storage_center", 1.35f), 24f, 11f);
            WhenFilmed(c, "N05", (.4f, "c3_02_n05_06"), (1.6f, "c3_02_n05_04"), (3.2f, "c3_02_n05_08"), (4.6f, "c3_02_n05_01"), (5.8f, "c3_02_n05_02"), (7.6f, "c3_02_n05_10"), (9.4f, "c3_02_n05_05"), (11.4f, "c3_02_n05_03"), (13.4f, "c3_02_n05_09"), (15.6f, "c3_02_n05_07"));
            Cords(c, n); PlaceOdd(c, version, n); if (c.NG) Figure("stock_62", By("storage_center", spare[0].x, spare[0].y), 4f, "arms_crossed");
            var tag = new StorySpot("tag", () => TagAt(n), () => StoryContext.T("c3_02_ui_tag")) { Range = 1.9f, Once = false, When = () => n.Near >= 0 && !n.Has(n.Near) && (G.Things?.Def("chalk") == null || G.Things.Has("chalk")), Used = _ => Ticked(c, version, n) }.Add(); c.OnLeave(tag.Dispose);
            if (!c.Loading || !n.Found) c.Beside(b => WalksThrough(b, n)); LieThere(c); c.Beside(b => Watch(b, version, n)); c.Beside(b => Wander(b, n)); if (c.Diff == Difficulty.Viewer) c.Beside(async b => { await b.Wait(75f); if (!n.Found && Stock(n.Who) is { } o && Flat(o.Transform.position, b.Me) < 14f) b.Glance(o.Transform.position + Vector3.up * 1.3f, .3f, 1.8f); });
            using (c.Goal("goto", "studio_door", By("studio_door", -10.2f, -5.5f), .8f)) await c.Until(() => Through(c));
            if (!n.Found) c.Probe("count", n.Ticks > 5); c.Done();
        }

        /// <summary>Whoever only wants to get across: the lamp behind him goes out by its cord, and when it burns again those between him and the door look after him. They have not taken a step.</summary>
        static async Awaitable WalksThrough(StoryContext c, Count n)
        {
            await c.Until(() => Among(c.Room, "mannequin_storage")); var from = c.Me; float since = c.Now; await c.Until(() => n.Ticks > 0 || n.Found || Through(c) || Flat(from, c.Me) > 6.5f); if (n.Ticks > 0 || n.Found || Through(c) || c.Now - since > 14f) return; n.Next = Mathf.Min(n.Next, 9f);
            Vector3 look = Flatten(G.Player?.LookDir ?? Vector3.forward), behind = c.Me - look * 3.2f; int row = -1; float d = float.MaxValue; foreach (int b in n.Burning) { var l = Lamp(cords[b].plan, cords[b].old); if (l == null) continue; float q = Flat(l.Position, behind); if (q < d) { d = q; row = b; } } var cord = row < 0 ? behind + Vector3.up * 1.6f : By("storage_center", cords[row].at.x, cords[row].at.y, 1.75f);
            c.Sfx("switch_click", cord, 1f, .9f); if (row >= 0) Light(row, false); await c.Wait(.7f); c.Sfx("mannequin_turn_many", behind + Vector3.up, .7f); c.Caption("cap_scrape", behind + Vector3.up); var eye = G.Player?.EyePos ?? c.Me;
            for (int i = 0; i < Standing; i++) if (i != Fallen && i != OnTheBench && Stock(i) is { State: MannequinState.Prop } m && Flat(m.Transform.position, c.Me) < 11f && !Shown(m.Transform.position)) { m.TurnHeadTo(eye); if (Vector3.Dot(m.Transform.position - c.Me, look) < 0f && !InView(m.Transform.position + Vector3.up * 1.2f)) m.Teleport(m.Transform.position, YawTo(m.Transform.position, c.Me)); }
            await c.Wait(.8f); if (row >= 0 && n.Burning.Contains(row)) { c.Sfx("switch_click", cord, .8f); Light(row, true); }
        }

        // ---- four cords, and current for two
        static void Cords(StoryContext c, Count n)
        {
            bool told = false;
            for (int i = 0; i < cords.Length; i++)
            {
                int row = i; var lamp = Lamp(cords[i].plan, cords[i].old); var at = By("storage_center", cords[i].at.x, cords[i].at.y, 1.75f); if (lamp != null) at = new Vector3(lamp.Position.x, at.y, lamp.Position.z);
                c.Spot("cord_" + (i + 1), at, "th_chain", _ =>
                {
                    c.Sfx("switch_click", at, .9f); if (Burns(n, row)) { n.Burning.Remove(row); Light(row, false); return; }
                    n.Burning.Add(row); Light(row, true); if (n.Burning.Count <= 2) return; int first = n.Burning[0]; n.Burning.RemoveAt(0); Light(first, false); if (!told) { told = true; G.UI?.Toast(StoryContext.T("c3_02_ui_lamps"), 3f); }
                }, 0f, 2.1f, once: false);
            }
        }
        static void Light(int row, bool on) { var l = Lamp(cords[row].plan, cords[row].old); if (l != null) l.On = on; }

        // ---- the one that is not on the list
        static void PlaceOdd(StoryContext c, string version, Count n)
        {
            if (n.Found && Stock(Odd) != null) return; if (version == "hide+" && G.Enemies?.FillHide("hide_store_wrap") != null) return;      // under the sheet in the corner, and the sheet has knees
            var at = By("storage_center", spare[1].x, spare[1].y); var m = Figure(OddId, at, 3f, version == "show+" ? "phone_look" : "stand"); if (version != "show+" || m == null) return;
            // it holds its hand as if there were a phone in it, and something in there focuses
            c.Beside(async b => { while (!n.Found) { await b.Wait(9f, 15f); if (Among(b.Room, "mannequin_storage") && Flat(m.Transform.position, b.Me) < 12f && !Shown(m.Transform.position)) b.Sfx("lens_focus", m.Transform.position + Vector3.up * 1.3f, .4f); } });
        }
        static Vector3 OddAt(string version, Count n) => n.Who != Odd ? Stock(n.Who)?.Transform.position ?? StockAt(n.Who) : version == "hide+" && Stock(Odd) == null ? StoryContext.Pos("hide_store_wrap") : Stock(Odd)?.Transform.position ?? By("storage_center", spare[1].x, spare[1].y);
        static Vector3 TagAt(Count n) => n.Near < 0 ? Vector3.down * 90f : (n.Near == n.Who && n.Who == Odd ? OddAt("hide+", n) : Stock(n.Near)?.Transform.position ?? StockAt(n.Near)) + Vector3.up * .3f;

        /// <summary>Which foot his chalk is nearest to, whom he has looked at, and where the odd one goes while he looks elsewhere.</summary>
        static async Awaitable Watch(StoryContext c, string version, Count n)
        {
            const float step = .15f; bool moved = false; bool Hidden(Vector3 p) => !Shown(p) && Flat(p, c.Me) > 3.2f; float first = 0f;
            while (true)
            {
                await c.Wait(step); var p = G.Player; if (p == null) continue; int best = -1, seen = -1; float near = 2f, centre = 9f; Vector3 eye = p.EyePos;
                for (int i = 0; i <= Odd; i++)
                {
                    var m = Stock(i); Vector3 at = m != null ? m.Transform.position : i == Odd ? OddAt(version, n) : StockAt(i); float d = Flat(at, c.Me); if (d > 12f) continue; float a = p.GazeAngle(at + Vector3.up * (d < 2.4f ? .5f : 1.3f));
                    if (d < near && a < 48f) { near = d; best = i; } if (a < centre && Shown(at)) { centre = a; seen = i; }
                }
                n.Near = best; if (seen >= 0) n.Looked[seen] += step; if (n.Found || moved) continue; first = Among(c.Room, "mannequin_storage") ? first + step : first;
                // It has moved, or it has not. Only one of the sixty-one ever does, and only once.
                if (version == "look+" && n.Ticks >= 3) { int most = -1; for (int i = 0; i < Standing; i++) if (i != OnTheBench && i != Fallen && !n.Has(i) && (most < 0 || n.Looked[i] > n.Looked[most])) most = i; if (most >= 0) { n.Who = most; moved = true; } }
                else if (Stock(Odd) is { } o && Hidden(o.Transform.position))
                {
                    Vector3? to = version == "probe+" && StoryContext.Pos("storage_center").z + 1f < c.Me.z ? By("storage_center", spare[2].x, spare[2].y) : version == "hide-" && Flat(c.Me, StoryContext.Pos("storage_door")) > 8f ? By("storage_door", -.55f, .7f) : c.Diff == Difficulty.Lost && n.Ticks >= 3 && version is not ("probe+" or "hide-") ? By("storage_center", spare[c.NG ? 2 : 0].x, spare[c.NG ? 2 : 0].y) : null;
                    if (to is not { } there || !Hidden(there)) continue; moved = true; c.Sfx("mannequin_scrape", there, .5f); o.Teleport(there, YawTo(there, c.Me));
                }
            }
        }

        static void Ticked(StoryContext c, string version, Count n)
        {
            int i = n.Near; if (i < 0) return; var at = TagAt(n); c.Sfx("chalk_tick", at, .8f); if (i == n.Who) { if (!n.Found) { n.Found = true; c.Set(HoldFound, true); c.Beside(b => Hold(b, n)); } return; }
            n.Tick(i); c.Set(Ticks, n.Ticked.ToString()); c.S.Progress(); foreach (var (f, t) in tags) if (f == i) G.UI?.Toast(StoryContext.T(t), 4.5f);
            if (Stock(i) is { State: MannequinState.Hunting } m) { m.State = MannequinState.Prop; n.Walking--; }
            if (n.Ticks == 1) c.TrySay("c3_02_danny_05"); else if (n.Ticks == 11) c.TrySay("c3_02_danny_02"); else if (c.NG && n.Ticks == 20) c.TrySay("c3_02_ngp_danny");
        }

        /// <summary>One of the five. The lamp behind him goes out, and when he turns round they have turned round.</summary>
        static async Awaitable Hold(StoryContext c, Count n)
        {
            c.Probe("count"); n.CalmUntil = c.Now + 60f; Vector3 there = TagAt(n); c.Spawn("tag_hold", there + Vector3.down * .24f, 20f, "tag_hold", true); G.UI?.Toast(StoryContext.T("c3_02_tag_hold"), 5f); await Quiet(c); await c.Say("c3_02_danny_03"); await c.Wait(1.1f);
            bool loud = G.Enemies?.TryJumpscare() ?? false; c.Music(MusicState.None, .1f); Vector3 behind = c.Me - (G.Player?.LookDir ?? Vector3.forward) * 3f; int row = -1; float far = float.MaxValue; foreach (int b in n.Burning) { var l = Lamp(cords[b].plan, cords[b].old); if (l == null) continue; float d = Flat(l.Position, behind); if (d < far) { far = d; row = b; } }
            if (row >= 0) { n.Burning.Remove(row); Light(row, false); } await c.Wait(.45f); c.Sfx("mannequin_turn_many", behind + Vector3.up, loud ? 1f : .5f); n.Turned = true;
            // Whoever stands in his light turns when he looks away. Nobody is ever seen doing it.
            c.Beside(async b => { var left = new List<int>(); for (int i = 0; i <= Odd; i++) if (i != Fallen && i != OnTheBench) left.Add(i); while (left.Count > 0) { for (int k = left.Count - 1; k >= 0; k--) { var m = Stock(left[k]); if (m == null) { left.RemoveAt(k); continue; } var p = m.Transform.position; if (Shown(p)) continue; m.Teleport(p, YawTo(p, b.Me)); m.TurnHeadTo(G.Player?.EyePos ?? b.Me); left.RemoveAt(k); } await b.Frame(); } });
            await c.Until(() => { for (int i = 0; i < Standing; i++) if (Stock(i) is { } m && Shown(m.Transform.position) && c.Looking(m.Transform.position + Vector3.up * 1.4f, 14f) && Vector3.Angle(m.Transform.forward, c.Me - m.Transform.position) < 40f) return true; return false; }, 9f);
            if (loud) c.Sfx("sting_seen", null, .5f); await c.Wait(1.5f); await c.Say("c3_02_danny_04"); await c.Wait(24f); c.Music(MusicState.Dread, 6f);
        }

        // ---- the ones that walk
        /// <summary>Only out of rows without a lamp, never one he has ticked, never at somebody who stands still.</summary>
        static async Awaitable Wander(StoryContext c, Count n)
        {
            var rest = new Rest(); int most = c.ByDiff(2, 4, 6); float speed = c.ByDiff(.85f, 1.05f, 1.25f), clock = 0f;
            while (true)
            {
                await c.Frame(); bool still = rest.Tick(c, 6f); bool here = Among(c.Room, "mannequin_storage"); if (here && !still && c.Now > n.CalmUntil) clock += c.Dt;
                if (n.Walking > 0 && (c.Now < n.CalmUntil || !here && Through(c))) { for (int i = 0; i < Standing; i++) if (Stock(i) is { State: MannequinState.Hunting } w) w.State = MannequinState.Returned; n.Walking = 0; }
                if (clock < n.Next || n.Walking >= most || !here) continue; n.Next = clock + c.ByDiff(22f, 15f, 10f); int best = -1; float d = float.MaxValue;
                for (int i = 0; i < Standing; i++)
                {
                    if (i == n.Who || i == OnTheBench || i == Fallen || n.Has(i) || Burns(n, i / Row) || Stock(i) is not { State: MannequinState.Prop } m) continue; var at = m.Transform.position; float q = Flat(at, c.Me); if (q < 6f || q > d || Shown(at)) continue; d = q; best = i;
                }
                if (best < 0) continue; var go = Stock(best); go.Speed = speed; go.State = MannequinState.Hunting; n.Walking++;
            }
        }

        /// <summary>One of the sixty lies across the way to the studio. It can be stepped over.</summary>
        static void LieThere(StoryContext c)
        {
            if (c.Get(FallenUp, false)) return; Vector3 at = StockAt(Fallen); var up = c.Spot("fallen", at + Vector3.up * .3f, "c3_08_ui_01", _ => { c.Set(FallenUp, true); c.Sfx("cloth_move", at, .7f); c.Sfx("mannequin_hand", at + Vector3.up, .5f); if (Stock(Fallen) is { } m) { m.SetPose("stand", .5f); m.Teleport(at, YawTo(at, c.Me)); } G.Run?.Mind.Note(Habit.CARE, true, "c3.02.stand_up"); }, 2.5f, 1.9f); up.NeedsHands = true;
            c.Beside(async b => { await Noticed(b, () => at + Vector3.up * .25f, 6f, 1f, 22f); await b.Until(() => up.Uses > 0 || Through(b)); if (up.Uses == 0) G.Run?.Mind.Note(Habit.CARE, false, "c3.02.stand_up"); });
        }
    }
}
