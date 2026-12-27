using System;
using System.Collections.Generic;
using UnityEngine;
namespace OneWatching.Chars
{
    public struct Sitter { public Vector3 Pos; public float Yaw, HeadYaw, HeadPitch, Late, Seed; public int Row; public bool Up, Gone; }

    /// <summary>
    /// A full house. They watch the film. Heads turn while the picture is dark and at no other time, and they stay as they are until it is dark again.
    /// Whoever moves in the dark is heard; whoever runs makes them stand up, row by row, the nearest first.
    /// </summary>
    public sealed class SeatedLogic
    {
        public const int Max = 60; public const float Hears = .10f, Runs = .9f, /** this long into the dark one may still come to a stop */ Stops = .3f, HeadLimit = 78f, Settle = .45f, RowEvery = .8f, Reach = 16f;
        public readonly Sitter[] All; public int Count => All.Length; public int Rows { get; } public int RowsUp { get; private set; } /** somebody moved in the last dark frame */ public bool Heard { get; private set; } /** a good part of them has turned its head in this tick */ public bool Turned { get; private set; }
        float dark, ran, sinceRow = 9f; int owed; Vector3 noise; readonly bool[] up;
        public SeatedLogic(IReadOnlyList<(Vector3 pos, float yaw)> seats, int seed)
        {
            int n = Mathf.Min(Max, seats.Count); All = new Sitter[n]; var rng = new Rng(seed); var rows = new List<(float d, float yaw, float y)>();
            for (int i = 0; i < n; i++)
            {
                // a row is everybody who sits equally far from the screen
                var (p, yaw) = seats[i]; float a = yaw * Mathf.Deg2Rad, d = p.x * Mathf.Sin(a) + p.z * Mathf.Cos(a); int row = rows.FindIndex(r => Mathf.Abs(r.d - d) < .45f && Mathf.Abs(Qx.Delta(r.yaw, yaw)) < 20f); if (row < 0) { row = rows.Count; rows.Add((d, yaw, p.y)); }
                All[i] = new Sitter { Pos = p, Yaw = yaw + rng.Range(-2.5f, 2.5f), Row = row, Seed = rng.Value, Late = rng.Range(0f, .32f), HeadYaw = rng.Range(-4f, 4f), HeadPitch = rng.Range(-3f, 5f) };
            }
            Rows = rows.Count; up = new bool[Rows];
        }
        public void Remove(int i) { if (i >= 0 && i < All.Length) All[i].Gone = true; } public bool Has(int i) => i >= 0 && i < All.Length && !All[i].Gone;
        /// <param name="watch">whom they look at, null = the film</param><param name="player">where the player is, when he is in the hall</param><param name="loud">how much he moves: 0 stands, 1 runs</param><param name="seen">is this figure looked at right now, in the light of the film</param>
        /// <returns>the row that has just stood up, or -1</returns>
        public int Tick(float dt, bool darkFrame, Vector3? watch, Vector3? player, float loud, Func<Vector3, bool> seen)
        {
            if (dt <= 0) return -1; Turned = false; int turned = 0; sinceRow += dt; bool near = player is Vector3 q && Nearest(q) < Reach;
            if (near && loud >= Runs) { ran += dt; noise = player.Value; if (ran > .35f) { ran -= RowEvery; owed = Mathf.Min(Rows - RowsUp, owed + 1); } } else ran = Mathf.Min(ran, 0) + (ran < 0 ? dt : 0);
            if (darkFrame)
            {
                if (dark <= 0) Heard = false; dark += dt; if (near && loud >= Hears && dark > Stops) { Heard = true; noise = player.Value; }
                var at = Heard ? (Vector3?)noise : watch; for (int i = 0; i < All.Length; i++) { ref var s = ref All[i]; if (s.Gone || dark < s.Late) continue; float yaw = (s.Seed - .5f) * 8f, pitch = (s.Seed * 7f % 1f - .4f) * 8f; if (at is Vector3 p) { var d = p + Vector3.up * 1.5f - (s.Pos + Vector3.up * (s.Up ? 1.6f : 1.18f)); yaw = Mathf.Clamp(Qx.Delta(s.Yaw, Qx.YawOf(d)), -HeadLimit, HeadLimit) + (s.Seed - .5f) * 5f; pitch = Mathf.Clamp(-Mathf.Atan2(d.y, Qx.Flat(d).magnitude) * Mathf.Rad2Deg, -25f, 25f); } if (Mathf.Abs(s.HeadYaw - yaw) > 12f) turned++; s.HeadYaw = yaw; s.HeadPitch = pitch; } Turned = turned > 0 && turned >= All.Length / 10;
            }
            else dark = 0;
            if (owed <= 0 || sinceRow < Settle) return -1; int row = NextRow(); if (row < 0) { owed = 0; return -1; } if (!darkFrame && Seen(row, seen)) return -1;
            up[row] = true; RowsUp++; owed--; sinceRow = 0; for (int i = 0; i < All.Length; i++) if (All[i].Row == row) All[i].Up = true; return row;
        }
        float Nearest(Vector3 p) { float b = 999f; for (int i = 0; i < All.Length; i++) if (!All[i].Gone && Mathf.Abs(All[i].Pos.y - p.y) < 2.5f) b = Mathf.Min(b, Qx.FlatDist(All[i].Pos, p)); return b; }
        int NextRow() { int r = -1; float b = 1e9f; for (int i = 0; i < All.Length; i++) { if (All[i].Gone || up[All[i].Row]) continue; float d = Qx.FlatDist(All[i].Pos, noise); if (d < b) { b = d; r = All[i].Row; } } return r; }
        bool Seen(int row, Func<Vector3, bool> seen) { if (seen == null) return false; for (int i = 0; i < All.Length; i++) if (!All[i].Gone && All[i].Row == row && seen(All[i].Pos + Vector3.up * 1.1f)) return true; return false; }

        /// <summary>Nobody sits like his neighbour, but nobody moves either.</summary>
        public static readonly CrowdAct[] Sits = { CrowdAct.Sit, CrowdAct.SitLaugh, CrowdAct.SitClap, CrowdAct.SitCheer };
        public static BodyPose Sitting(int i)
        {
            var p = Poses.Get("sit"); if (i == 1) { p.HandL = new Vector3(-.06f, .60f, .27f); p.HandR = new Vector3(.05f, .625f, .27f); p.SpineRot = new Vector3(3f, 2f, 0); p.FootL += new Vector3(.02f, 0, -.05f); } if (i == 2) p = p.Mirrored(); if (i == 3) { p.HandL = new Vector3(-.29f, .63f, .17f); p.HandR = new Vector3(.29f, .63f, .15f); p.SpineRot = new Vector3(1f, -2f, -1f); p.FootR += new Vector3(-.03f, 0, .06f); } return p;
        }
        const float Pitch = .6f;
        /// <summary>The seats of a room as the layout has them: its rows of cinema seats, one figure per seat.</summary>
        public static List<(Vector3 pos, float yaw)> SeatsOf(Layout l, string room)
        {
            var r = new List<(Vector3, float)>(); if (l == null || room == null) return r;
            foreach (var p in l.Props) { if (p.Type != "cinema_seats" || l.RoomAt(p.Pos + Vector3.up * .5f) != room) continue; int n = Mathf.Max(1, Mathf.RoundToInt(p.Size.x / Pitch)); float a = p.Yaw * Mathf.Deg2Rad, step = Pitch; var side = new Vector3(Mathf.Cos(a), 0, -Mathf.Sin(a)); var front = new Vector3(Mathf.Sin(a), 0, Mathf.Cos(a)); for (int i = 0; i < n; i++) r.Add((p.Pos + front * .08f + side * ((i - (n - 1) * .5f) * step), p.Yaw)); }
            return r;
        }
    }
}
