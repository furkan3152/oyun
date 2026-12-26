using System.Collections.Generic;
using UnityEngine;
namespace OneWatching.Chars
{
    /// <summary>Moves along a corner list like something heavy: brakes for corners, swings wide, then has to build speed again.</summary>
    public sealed class PathRunner
    {
        public float Accel = 5.5f, Brake = 9f, CornerSpeed = 1.9f, TurnRate = 300f;
        public Vector3 Pos; public float Yaw, Speed; public Vector3 Velocity { get; private set; }
        readonly List<Vector3> path = new(24); int next; float skid;
        public bool HasPath => next < path.Count; public Vector3 NextCorner => HasPath ? path[next] : Pos; public Vector3 End => path.Count > 0 ? path[path.Count - 1] : Pos;
        public float Remaining { get { float d = 0; var p = Pos; for (int i = next; i < path.Count; i++) { d += Vector3.Distance(p, path[i]); p = path[i]; } return d; } }
        public bool Skidding => skid > 0;
        public void Place(Vector3 p, float yaw) { Pos = p; Yaw = yaw; Speed = 0; skid = 0; Velocity = Vector3.zero; path.Clear(); next = 0; }
        public void SetPath(List<Vector3> corners)
        {
            path.Clear(); next = 0; for (int i = 0; i < corners.Count; i++) path.Add(corners[i]);
            while (next < path.Count && Qx.FlatDist(Pos, path[next]) < .08f) next++;
        }
        public void SetStraight(Vector3 to) { path.Clear(); path.Add(to); next = 0; }
        public void Stop() { path.Clear(); next = 0; }

        static float Turn(Vector3 a, Vector3 b) { a.y = b.y = 0; return a.sqrMagnitude < 1e-6f || b.sqrMagnitude < 1e-6f ? 0 : Vector3.Angle(a, b); }
        float CornerLimit(float angle, float top) => Mathf.Lerp(top, Mathf.Min(top, CornerSpeed), Mathf.Clamp01((angle - 18f) / 72f));

        /// <returns>true when the end was reached in this tick</returns>
        public bool Tick(float dt, float topSpeed, float stopAt = 0f, bool faceMotion = true)
        {
            if (dt <= 0) return false;
            if (!HasPath) { Speed = Mathf.Max(0, Speed - Brake * dt); Velocity = Vector3.zero; return false; }
            float limit = topSpeed, ahead = 0; var p = Pos; var dir = path[next] - Pos;
            for (int i = next; i < path.Count && ahead < 6f; i++)
            {
                var seg = path[i] - p; ahead += seg.magnitude;
                float v = i + 1 < path.Count ? CornerLimit(Turn(seg, path[i + 1] - path[i]), topSpeed) : stopAt > 0 ? 0 : topSpeed;
                float d = Mathf.Max(0, ahead - (i + 1 < path.Count ? 0 : stopAt)); limit = Mathf.Min(limit, Mathf.Sqrt(v * v + 2f * Brake * d)); p = path[i];
            }
            if (skid > 0) { skid -= dt; limit = Mathf.Min(limit, CornerSpeed); }
            Speed = Speed < limit ? Mathf.Min(limit, Speed + Accel * dt) : Mathf.Max(limit, Speed - Brake * 1.4f * dt);
            float left = Speed * dt; var start = Pos; bool done = false;
            while (left > 0 && HasPath)
            {
                var to = path[next] - Pos; float d = to.magnitude; bool last = next == path.Count - 1;
                if (last && stopAt > 0 && Remaining <= stopAt) { done = true; Speed = 0; path.Clear(); next = 0; break; }
                if (last && stopAt > 0) left = Mathf.Min(left, Mathf.Max(0, d - stopAt) + 1e-4f);
                if (d <= left)
                {
                    Pos = path[next]; left -= d; float a = last ? 0 : Turn(to, path[next + 1] - path[next]); next++;
                    if (a > 55f && Speed > 2.5f) skid = .12f;
                    if (!HasPath) { done = true; path.Clear(); next = 0; }
                }
                else { Pos += to / Mathf.Max(d, 1e-5f) * left; left = 0; }
            }
            Velocity = (Pos - start) / dt; if (faceMotion && dir.x * dir.x + dir.z * dir.z > 1e-5f) Yaw = Qx.Turn(Yaw, Qx.YawOf(HasPath ? NextCorner - Pos : dir), TurnRate * dt);
            return done;
        }
    }

    /// <summary>Chase numbers. The goal: he hangs about a second behind anyone who runs well, close enough to hear, and takes everyone who stumbles or stops.</summary>
    public static class ChaseTuning
    {
        public const float PlayerRun = 4.6f, BaseSpeed = 4.9f, CatchReach = 1.15f;
        public static float ByDifficulty(Difficulty d) => d == Difficulty.Viewer ? .90f : d == Difficulty.Creator ? 1f : 1.08f;
        /// <param name="gap">path metres between him and the player</param>
        /// <param name="lookedBack">the player is centring him while running</param>
        public static float Speed(Difficulty d, float gap, bool lookedBack, float scale, float ease)
        {
            float near = d == Difficulty.Viewer ? .72f : d == Difficulty.Creator ? .76f : .82f, band = gap < 5.5f ? Mathf.Lerp(near, 1f, Mathf.Clamp01((gap - 1f) / 4.5f)) : 1f + Mathf.Clamp((gap - 9f) * .025f, 0, .20f);
            return BaseSpeed * ByDifficulty(d) * band * (lookedBack ? 1.12f : 1f) * scale * ease;
        }
    }

    /// <summary>
    /// When his runner has to walk, he walks too, a little faster, hands dragging, for as long as a person needs to get their breath back.
    /// He wants the game to go on. Somebody who only ever walks runs out of this patience.
    /// </summary>
    public sealed class Savour
    {
        public const float Slow = 3f, Extra = .2f; float left = 5f; public bool Active { get; private set; }
        static float Max(Difficulty d) => d == Difficulty.Viewer ? 6f : d == Difficulty.Creator ? 5f : 4.2f;
        public void Reset() { left = 99; Active = false; }
        public float Limit(float dt, Difficulty d, float speed, float playerSpeed, float gap)
        {
            float max = Max(d); left = Mathf.Min(left, max); bool slow = playerSpeed < Slow;
            if (!slow) left = Mathf.Min(max, left + dt * 1.8f); Active = slow && left > 0 && gap < 12f && playerSpeed > .4f;
            if (!Active) return speed; left -= dt; return Mathf.Min(speed, playerSpeed + Extra * ChaseTuning.ByDifficulty(d) + Mathf.Max(0, gap - 6f) * .3f);
        }
    }

    public struct DoorPlan { public float Wait, OpenSeconds; public bool Knock, Slowly; }
    /// <summary>First two slams cost him time. On the third he has understood handles, and that is worse.</summary>
    public sealed class DoorRule
    {
        public int Slams { get; private set; } public void Reset() => Slams = 0;
        public DoorPlan Hit() { Slams++; return Slams >= 3 ? new DoorPlan { Wait = .35f, OpenSeconds = 2.2f, Slowly = true } : new DoorPlan { Wait = Slams == 1 ? 1.9f : 1.6f, OpenSeconds = .45f, Knock = true }; }
    }
}
