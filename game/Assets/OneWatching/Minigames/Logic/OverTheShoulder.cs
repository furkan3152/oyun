using System.Collections.Generic;
using UnityEngine;
namespace OneWatching.Minigames
{
    /// <summary>
    /// Where he looks when he turns round from a box. Straight behind him, unless somebody stands at arm's length: then to that one, also when it has come up beside him.
    /// A look that holds only what is exactly behind would let the one at his elbow take him while he does the right thing.
    /// </summary>
    public static class OverTheShoulder
    {
        /// <summary>At arm's length, in metres; what one look holds to each side, less than the figures allow, because his eyes are not where his feet are; and how far a neck and a hip turn from straight behind.</summary>
        public const float Near = 1.8f, Holds = 28f, Turns = 100f;
        /// <param name="sides">degrees from straight behind him, one for each that is near</param> <param name="look">the how-manieth look: with too many round him for one he looks to the one side and then to the other</param>
        public static float Yaw(IReadOnlyList<float> sides, int look)
        {
            if (sides == null || sides.Count == 0) return 0f; float a = 999f, b = -999f; foreach (float s in sides) { a = Mathf.Min(a, s); b = Mathf.Max(b, s); }
            float yaw = b - a <= 2f * Holds ? (a + b) * .5f : look % 2 == 0 ? a + Holds : b - Holds; return Mathf.Clamp(yaw, -Turns, Turns);
        }
    }
}
