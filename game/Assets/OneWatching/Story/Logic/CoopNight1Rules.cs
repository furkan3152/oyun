using System;
using System.Collections.Generic;
using UnityEngine;
namespace OneWatching
{
    // The small rules of the first stretch of the night for two, without a scene, so that tests can play them.

    /// <summary>The mannequin game. Judged on the machine of the one who looks, with a little grace: a slow line never convicts anybody.</summary>
    public sealed class StatueGame
    {
        public const float Grace = .2f, Moves = .25f, Round = 30f, Way = 5f, Pause = 1.6f, Tie = .25f; float seen, rest; public int Caught { get; private set; }
        /// <summary>True in the frame in which somebody is caught moving.</summary>
        public bool Judge(float dt, bool looks, float speed)
        {
            if (rest > 0f) { rest -= dt; return false; } seen = looks && speed > Moves ? seen + dt : Mathf.Max(0f, seen - dt * 2f); if (seen < Grace) return false; seen = 0f; rest = Pause; Caught++; return true; // he is put back on the stage meanwhile
        }
        /// <summary>How far he is on the way to the mat, 0 to Way.</summary>
        public static float Along(Vector3 at, Vector3 from, Vector3 mat) { var d = mat - from; d.y = 0f; at.y = from.y; float len = d.magnitude; return len < 1e-3f ? 0f : Mathf.Clamp(Vector3.Dot(at - from, d / len), 0f, len); }
        /// <summary>1 Danny, 2 Zoe, 0 a draw.</summary>
        public static int Winner(float danny, float zoe) => Mathf.Abs(danny - zoe) < Tie ? 0 : danny > zoe ? 1 : 2;
        /// <summary>Whoever loses seeks; a draw: Zoe. 0 Danny, 1 Zoe.</summary>
        public static int Seeker(int winner) => winner == 2 ? 0 : 1;
    }

    /// <summary>The man with the lamps: one room after the other, and never faster than a tired man walks.</summary>
    public static class LampRound
    {
        public const int Last = 19, Rooms = 20; public const float RoomSeconds = 5f, Pace = 1.9f, NearPoor = 2.4f, Loud = .4f;
        public static float Leg(float metres) => Mathf.Max(RoomSeconds, metres / Pace);
        /// <summary>Does he see this one? In the open by his cone, in a poor place when he passes it, anywhere when it is loud.</summary>
        public static bool Finds(Vector3 guard, Vector3 facing, Vector3 who, bool hidden, bool goodPlace, bool holdsBreath, bool crouches, bool sight, float noise)
        {
            var to = who - guard; if (Mathf.Abs(to.y) > 2f) return false; to.y = 0f; float d = to.magnitude; if (hidden && !holdsBreath && noise > Loud && d < 7f) return true; if (hidden && !goodPlace && !holdsBreath && d < NearPoor) return true; return GuardSense.Notices(guard, facing, who, hidden, holdsBreath, crouches, sight, noise);
        }
    }

    /// <summary>Somebody walks behind the one who seeks, and is a coat whenever that one could see him. He never leaves the reach of a rail, so that the way back into it is shorter than any turn of a head.</summary>
    public sealed class CoatWalker
    {
        public const float Blind = 100f, Clear = 1f, FromRail = 1.1f, Behind = 3.4f, StepIn = .35f; float clear; public int Rail { get; private set; } = -1; public bool Out { get; private set; }
        public static float Angle(Vector3 eye, Vector3 look, Vector3 at) { var d = at - eye; d.y = look.y = 0f; return d.sqrMagnitude < 1e-4f || look.sqrMagnitude < 1e-4f ? 0f : Vector3.Angle(look, d); }
        /// <summary>The rail he would like to be at: the nearest one that is at his back and not too near. -1: none.</summary>
        public static int Wants(Vector3 seeker, Vector3 look, IReadOnlyList<Vector3> rails)
        {
            int best = -1; float least = float.MaxValue; for (int i = 0; i < rails.Count; i++) { var d = rails[i] - seeker; d.y = 0f; float m = d.magnitude; if (m < Behind || m >= least || Angle(seeker, look, rails[i]) < Blind) continue; least = m; best = i; } return best;
        }
        public void StandAt(int rail) { Rail = rail; Out = false; clear = 0f; }
        /// <summary>Where he stands or goes now. He is out only while the seeker walks and has not looked this way for a second.</summary>
        public Vector3 Tick(float dt, Vector3 seeker, Vector3 look, float speed, IReadOnlyList<Vector3> rails)
        {
            var rail = rails[Mathf.Max(0, Rail)]; clear = Angle(seeker, look, rail) > Blind ? clear + dt : 0f; Out = clear >= Clear && speed > .3f; var d = seeker - rail; d.y = 0f; return Out && d.magnitude > Behind ? rail + d.normalized * FromRail : rail;
        }
    }

    /// <summary>The washer under somebody's feet. A sudden turn of the one above slides it; the one below leans against it, or it goes.</summary>
    public sealed class WasherHold
    {
        public enum Is { Still, Slides, Steady, Falls } public const float Jerk = 90f, ToLean = 1.2f, Calm = .8f; float sliding = -1f, calm;
        public bool Sliding => sliding >= 0f;
        public Is Tick(float dt, float degreesPerSecond, bool held, bool leans)
        {
            if (sliding >= 0f) { sliding += dt; if (held && leans) { sliding = -1f; calm = Calm; return Is.Steady; } if (sliding < ToLean) return Is.Slides; sliding = -1f; calm = Calm; return Is.Falls; }
            if ((calm -= dt) > 0f || degreesPerSecond <= Jerk) return Is.Still; sliding = 0f; return Is.Slides;
        }
    }

    /// <summary>Forty turns come back in twelve seconds: slowly, politely, whoever holds on.</summary>
    public static class WoundBack
    {
        public const float Seconds = 12f, From = ShutterDial.Slack, Opens = 3f; public static float At(float t) => From * (1f - Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / Seconds)));
    }
}
