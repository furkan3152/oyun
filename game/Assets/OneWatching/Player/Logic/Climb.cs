using UnityEngine;
namespace OneWatching.PlayerLogic
{
    /// <summary>Hand over hand. Forward is up, back is down, and stopping half way to listen is always possible.</summary>
    public sealed class ClimbModel
    {
        public const float Rung = .3f, FastBy = 1.6f; public enum End { None, Bottom, Top }
        /** metres above the foot */ public float Height { get; private set; } public float Length { get; private set; } /** 0..1 between two rungs, for hands and head */ public float Phase => Mathf.Repeat(Height / Rung, 1f); public float Speed { get; private set; } float per;
        /// <param name="seconds">how long the whole ladder takes</param>
        public void Begin(float length, float seconds, bool fromTop) { Length = Mathf.Max(.5f, length); per = Length / Mathf.Max(1f, seconds); Height = fromTop ? Length - .02f : .02f; Speed = 0f; }
        /// <param name="rungs">how many rungs were taken</param>
        public End Tick(float move, bool fast, float dt, out int rungs)
        {
            float want = Mathf.Abs(move) < .2f ? 0f : Mathf.Clamp(move, -1f, 1f) * per * (fast ? FastBy : 1f); Speed = Ease.To(Speed, want, .06f, dt); float before = Height; Height = Mathf.Clamp(Height + Speed * dt, 0f, Length); rungs = Mathf.Abs(Mathf.FloorToInt(Height / Rung) - Mathf.FloorToInt(before / Rung));
            return Height >= Length && want > 0f ? End.Top : Height <= 0f && want < 0f ? End.Bottom : End.None;
        }
    }

    /// <summary>Two hands on the rungs. Each holds one rung while the body goes past it and then takes the next but one; never both at once. They know the ladder, not the picture: above the last rung there is nothing to hold, and they stay below while he climbs out.</summary>
    public static class LadderHands
    {
        /** a fresh grip, this far above the eye */ public const float Above = .14f; const float moves = .7f;
        /// <summary>Height of the hand above the foot of the ladder.</summary>
        /// <param name="eye">his eyes above the foot</param><param name="first">the lowest rung</param><param name="length">floor to floor</param><param name="off">0 on the rung, 1 half way to the next</param>
        public static float At(float eye, bool right, float first, float length, out float off)
        {
            float last = Mathf.Floor((length - .1f - first) / ClimbModel.Rung), h = (eye + Above - first) / ClimbModel.Rung, one = right ? 0f : 1f, n = Mathf.Floor((h - one) / 2f) * 2f + one, t = Mathf.InverseLerp(moves, 1f, (h - n) * .5f), from = Mathf.Min(n, last - (((last - n) % 2f + 2f) % 2f)), to = Mathf.Min(n + 2f, last - (((last - n) % 2f + 2f) % 2f));
            off = from < to ? Mathf.Sin(t * Mathf.PI) : 0f; return first + ClimbModel.Rung * Mathf.Lerp(from, to, Ease.S(t));
        }
        static readonly Vector3 fingers = new Vector3(-.1f, .75f, .65f).normalized, back = new Vector3(.05f, .55f, -.8f).normalized;
        /// <summary>The hand as seen by an eye here that looks straight at the ladder.</summary>
        /// <param name="eye">in the ladder's axes, from its foot: x to the right, y up, z to the rungs</param><param name="rungs">where they are on that z</param>
        public static HandPose Pose(Vector3 eye, bool right, float first, float length, float rungs)
        {
            float y = At(eye.y, right, first, length, out float off); var g = Grasp.Bar; Vector3 f = fingers, b = back; float side = right ? 1f : -1f; Vector3 bar = new(side * (side * .15f - eye.x), y - eye.y, rungs - eye.z - .05f * off); // written for a right hand like every pose
            return new HandPose { Pos = bar - f * g.At.x - b * g.At.y, Fingers = f, Back = b, Curl = 40f, Thumb = 40f, Hold = 1f - .6f * off, With = g };
        }
    }

    /// <summary>A grille that hangs a metre up: walking into it is enough, he ducks and comes up again behind it.</summary>
    public sealed class DuckModel
    {
        public const float After = .16f, Hold = .3f; float pressed, clear; public bool On { get; private set; }
        /// <param name="wants">he walks forward</param><param name="low">something at head height right ahead, with room below it</param><param name="roof">something above him now</param>
        public bool Tick(bool wants, bool low, bool roof, float dt)
        {
            pressed = wants && low ? pressed + dt : 0f; if (!On) { if (pressed > After) { On = true; clear = 0f; } return On; }
            clear = low || roof ? 0f : clear + dt; if (clear > Hold || !wants && !roof && (clear += dt) > Hold) { On = false; pressed = 0f; } return On;
        }
        public void Reset() { On = false; pressed = clear = 0f; }
    }
}
