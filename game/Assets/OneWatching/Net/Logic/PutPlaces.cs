// Where he puts somebody down to make him ready (16, 1.6), and how the figure in the friend's clothes gets about (1.2.5, 1.7.1). Plain rules.
using System;
using System.Collections.Generic;
using UnityEngine;
namespace OneWatching.Coop
{
    public static class PutPlaces
    {
        /** where a body can stand in front of the furniture today; whoever builds a place to lie or sit in adds its anchor here */ public static readonly string[] Ids = { "bellamys_window_l", "bellamys_window_r", "pedestal_8", "studio_pedestal", "camp_sofa", "camp_row", "first_aid_bed" };
        /** never here: this is where one is safe, and those rooms were a child's */ static readonly string[] never = { "chapel", "nursery", "playroom", "children" };
        public static bool Allowed(string room) { if (room == null) return true; foreach (var n in never) if (room.IndexOf(n, StringComparison.OrdinalIgnoreCase) >= 0) return false; return true; }
        static List<(string id, Vector3 pos, float yaw)> all; static Layout from;
        /// <summary>The same list in the same order on both machines, so that one number is enough on the line.</summary>
        public static IReadOnlyList<(string id, Vector3 pos, float yaw)> All(Layout l)
        {
            if (all != null && from == l) return all; var r = new List<(string id, Vector3 pos, float yaw)>(); foreach (var id in Ids) if (l.TryGet(id, out var a) && Allowed(a.Room)) r.Add((id, a.Pos, a.Yaw));
            var poses = new List<string>(l.Pose.Keys); poses.Sort(StringComparer.Ordinal); foreach (var id in poses) if (l.Pose[id] is var p && Allowed(p.Room)) r.Add((id, p.Pos, p.Yaw)); from = l; return all = r;
        }
        /// <summary>The one nearest to him that is near enough to the friend. If there is none, the one nearest to the friend: help must always be able to come. -1 only in a building without any.</summary>
        public static int Pick(IReadOnlyList<(string id, Vector3 pos, float yaw)> all, Vector3 him, Vector3? friend, float within = TuckRules.PutWithin)
        {
            int best = -1, near = -1; float b = float.MaxValue, n = float.MaxValue; for (int i = 0; i < all.Count; i++) { float d = Way(all[i].pos, him), f = friend is { } q ? Way(all[i].pos, q) : 0f; if (f <= within && d < b) { b = d; best = i; } if (f < n) { n = f; near = i; } } return best >= 0 ? best : near;
        }
        /** a storey is worth twenty metres of stairs */ static float Way(Vector3 a, Vector3 b) => new Vector2(a.x - b.x, a.z - b.z).magnitude + Mathf.Abs(a.y - b.y) * 4f;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Reset() { all = null; from = null; }
    }

    /// <summary>The figure moves only while nobody looks, a step at a time. It comes nearer by itself, never closer than two metres, and is never left behind farther than twenty-five.</summary>
    public sealed class StandRules
    {
        public const float Near = 2f, Far = 25f, Step = 1.15f, Every = .8f, /** at the place of the work it stands exactly */ AtWork = .15f; float wait;
        /// <summary>How far it may go along its way in this frame; 0 = it stands. catchUp: it is so far away that it may simply be somewhere on the way.</summary>
        public float Tick(float dt, bool seen, float way, bool toWork, out bool catchUp)
        {
            catchUp = false; wait = Mathf.Max(0f, wait - dt); if (seen) { wait = Mathf.Max(wait, .3f); return 0f; } float stop = toWork ? AtWork : Near, left = way - stop; if (left <= .05f || wait > 0f) return 0f; wait = Every;
            if (way > Far) { catchUp = true; return way - Far * .5f; } return Mathf.Min(Step, left);
        }
    }
}
