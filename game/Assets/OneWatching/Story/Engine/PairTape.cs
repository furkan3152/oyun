using System;
using System.Collections.Generic;
using UnityEngine;
namespace OneWatching
{
    /// <summary>In a night for two: ten pictures a second of four bodies, and of them only what the friend did while one was not there. Nothing is ever made up. The last scene shows it (co3.08).</summary>
    sealed class PairTape
    {
        /** a flag of the run for each kind of moment */ public const string Key = "third_tape_";
        readonly TapeRing ring = new(); readonly MomentWatch watch = new(); readonly TapeBody[] four = new TapeBody[TapeClip.Bodies]; float next, held, beside, turned, keepIn; Moment due; object run; string beat; bool wasMine; Vector3 last;
        public void Tick(StoryState s, float dt)
        {
            if (dt <= 0f || G.Game is not { Mode: GameMode.Coop } game || G.Coop is not { PartnerConnected: true } o || G.Player?.Transform is not { } me || s.Beat?.Id is not { } id || !id.StartsWith("co", StringComparison.Ordinal)) return;
            if (!ReferenceEquals(run, G.Run)) { run = G.Run; ring.Forget(); foreach (var c in Kept()) ring.Give(c); } if (beat != id) { beat = id; held = beside = turned = 0f; due = Moment.None; wasMine = false; }
            if ((next -= dt) > 0f) return; float step = 1f / TapeClip.Rate; next = Mathf.Max(0f, next + step); int mine = (int)Side.Role; var him = o.PartnerInfo; if (him.Absent || him.Away) return; Vector3 a = me.position, b = him.Position;
            four[mine] = new TapeBody { Pos = a, Yaw = me.eulerAngles.y, Kind = (byte)(mine + 1) }; four[1 - mine] = new TapeBody { Pos = b, Yaw = him.Yaw, Kind = (byte)(2 - mine) }; var pk = G.Enemies?.Peeky; bool there = pk is { Visible: true } && pk.State != PeekyState.Dormant && pk.Transform; four[2] = there ? new TapeBody { Pos = pk.Transform.position, Yaw = pk.Transform.eulerAngles.y, Kind = 3 } : default; four[3] = Figure(b);
            string room = G.World?.RoomAt(b) ?? ""; int lamps = Mathf.RoundToInt(Mathf.Clamp01(G.World?.PowerAt(b) ?? 0f) * 15f); ring.Add(four, lamps); float d = Vector3.Distance(a, b), speed = Mathf.Max(him.Speed, 0f); Vector3 way = b - last; last = b; way.y = 0f; var to = a - b; to.y = 0f;
            var m = watch.Tick(step, o.Caught, b, a, speed, way.sqrMagnitude > 1e-6f && to.sqrMagnitude > .01f ? Vector3.Dot(way.normalized, to.normalized) : 0f); if (m != Moment.None) { Keep(m, room); return; }
            // the moments that belong to one scene
            switch (Beats.Short(id))
            {
                case "co1.06": beside = d < 2.6f ? beside + step : 0f; if (beside > 10f) Keep(Moment.Together, room); break;
                case "co2.01": held = him.Haul && d > 6f ? held + step : Mathf.Max(0f, held - step); if (held > 7f) Keep(Moment.LightForYou, room); break;
                case "co2.06": held = him.Haul && d > 6f ? held + step : Mathf.Max(0f, held - step); if (held > 8f) Keep(Moment.WindsBack, room); break;
                case "co2.04": held = him.Haul ? held + step : Mathf.Max(0f, held - step); if (held > 24f) Keep(Moment.SaysNothing, room); break;
                case "co2.07": { if (!there) break; float mineTo = Vector3.Distance(a, pk.Transform.position), hisTo = Vector3.Distance(b, pk.Transform.position); bool closer = hisTo < mineTo - 1f, looks = Vector3.Angle(him.Look, pk.Transform.position + Vector3.up * 1.4f - him.Eye) < 25f; if (mineTo < hisTo - 1f) wasMine = true; else if (closer && looks && wasMine) { wasMine = false; due = Moment.TakesHimOver; keepIn = 4f; } break; }
                case "co3.05": case "co3.5": { bool outside = b.y < 2f && b.z < -24.2f, away = a.z > -23f || a.y > 3f; turned = outside && away && speed < .3f && him.Look.z > .55f ? turned + step : 0f; if (turned > 3f) Keep(Moment.LooksBackAtTheDoors, room); break; }
            }
            if (due != Moment.None && (keepIn -= step) <= 0f) { Keep(due, room); due = Moment.None; }
            void Keep(Moment kind, string where) { if (ring.Keep(kind, where) is not { } clip) return; game.Set(Key + (int)kind, clip.Text()); game.Keep(Key + (int)kind); for (int i = 1; i <= (int)Moment.Together; i++) if (!ring.Kept.ContainsKey((Moment)i) && game.HasFlag(Key + i)) game.Set(Key + i, ""); }
        }
        static TapeBody Figure(Vector3 near)
        {
            TapeBody best = default; float most = 12f * 12f; var all = G.Enemies?.Mannequins; if (all == null) return best; for (int i = 0; i < all.Count; i++) { var t = all[i]?.Transform; if (!t || all[i].Visible == false) continue; float d = (t.position - near).sqrMagnitude; if (d < most) { most = d; best = new TapeBody { Pos = t.position, Yaw = t.eulerAngles.y, Kind = 4 }; } } return best;
        }
        /// <summary>What this night has on it.</summary>
        public static List<TapeClip> Kept() { var r = new List<TapeClip>(); if (G.Game != null) for (int i = 1; i <= (int)Moment.Together; i++) if (TapeClip.Read(G.Game.Get(Key + i, "")) is { } c) r.Add(c); return r; }
    }
}
