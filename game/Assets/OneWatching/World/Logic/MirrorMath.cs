using UnityEngine;
namespace OneWatching.World
{
    /// <summary>Where an eye is when it looks into a glass.</summary>
    public static class MirrorMath
    {
        public static Vector3 Flip(Vector3 v, Vector3 n) => v - 2f * Vector3.Dot(v, n) * n;
        /// <summary>The eye behind the glass. It looks along the reflected direction with its right hand still on the right, so the picture comes out the wrong way round and is read back flipped.</summary>
        public static (Vector3 at, Quaternion look) Across(Vector3 eye, Quaternion look, Vector3 glass, Vector3 n) => (glass + Flip(eye - glass, n), Quaternion.LookRotation(Flip(look * Vector3.forward, n), Flip(look * Vector3.up, n)));
        /// <summary>Where on the glass behind him he sees a point when he looks into the glass in front of him. false: not in this pair of mirrors.</summary>
        public static bool Twice(Vector3 eye, Vector3 seen, Vector3 front, Vector3 frontN, Vector3 behind, Vector3 behindN, out Vector3 onFront, out Vector3 onBehind)
        {
            Vector3 one = front + Flip(eye - front, frontN), two = behind + Flip(one - behind, behindN); onFront = onBehind = default; if (!Cut(two, seen, behind, behindN, out onBehind) || !Cut(one, onBehind, front, frontN, out onFront)) return false; return Vector3.Dot(eye - front, frontN) > 0f && Vector3.Dot(seen - behind, behindN) > 0f && Vector3.Dot(one - behind, behindN) > 0f;
        }
        static bool Cut(Vector3 a, Vector3 b, Vector3 p, Vector3 n, out Vector3 at) { var d = b - a; float k = Vector3.Dot(d, n); at = default; if (Mathf.Abs(k) < 1e-6f) return false; float t = Vector3.Dot(p - a, n) / k; at = a + d * t; return t > 0f && t < 1f; }
    }
}
