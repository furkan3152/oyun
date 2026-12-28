// Who does which half of the work, read off where the two stand and what they do. Plain rules: both machines get the same answer from the same picture.
using UnityEngine;
namespace OneWatching
{
    public static class PairHands
    {
        /// <summary>Each needs a place of his own. halves: the first place is Danny's and the second Zoe's (a weight, a height). Otherwise either may take either.</summary>
        /// <returns>who works, and which place is left for a figure: 0, 1 or -1</returns>
        public static (bool danny, bool zoe, int free) At(Vector3? danny, Vector3? zoe, Vector3 first, Vector3 second, float reach, bool halves)
        {
            bool a0 = Near(danny, first, reach), a1 = Near(danny, second, reach), b0 = Near(zoe, first, reach), b1 = Near(zoe, second, reach);
            if (halves) return (a0, b1, a0 == b1 ? -1 : a0 ? 1 : 0);
            if (a0 && b1 && !(a1 && b0 && Closer(danny.Value, zoe.Value, second, first))) return (true, true, -1); if (a1 && b0) return (true, true, -1); // two people, two places
            bool a = a0 || a1, b = b0 || b1; if (a && b) { bool his = (danny.Value - (a0 ? first : second)).sqrMagnitude <= (zoe.Value - (b0 ? first : second)).sqrMagnitude; return (his, !his, a0 ? 1 : 0); } // both at the same place: one pair of hands too many
            if (!a && !b) return (false, false, -1); var at = a ? danny.Value : zoe.Value; bool one = a ? a0 : b0, two = a ? a1 : b1; int mine = one && two ? (at - first).sqrMagnitude <= (at - second).sqrMagnitude ? 0 : 1 : one ? 0 : 1; return (a, b, 1 - mine);
        }
        static bool Closer(Vector3 a, Vector3 b, Vector3 forA, Vector3 forB) => (a - forA).sqrMagnitude + (b - forB).sqrMagnitude < (a - forB).sqrMagnitude + (b - forA).sqrMagnitude;
        /** a storey above is not here */ static bool Near(Vector3? p, Vector3 at, float reach) { if (p is not { } q) return false; float y = Mathf.Abs(q.y - at.y); q.y = at.y; return y < 1.5f && (q - at).sqrMagnitude <= reach * reach; }
        /// <summary>How far a wish to walk points along the way, -1 to 1.</summary>
        public static float Along(Vector3 wish, Vector3 way) { wish.y = way.y = 0f; return way.sqrMagnitude < 1e-6f ? 0f : Mathf.Clamp(Vector3.Dot(wish, way.normalized), -1f, 1f); }
        /// <summary>The keys and the view make a wish in the world.</summary>
        public static Vector3 Wish(Vector2 keys, Vector3 look) { look.y = 0f; if (look.sqrMagnitude < 1e-6f) return Vector3.zero; look.Normalize(); return Vector3.ClampMagnitude(new Vector3(look.z, 0f, -look.x) * keys.x + look * keys.y, 1f); }
    }
}
