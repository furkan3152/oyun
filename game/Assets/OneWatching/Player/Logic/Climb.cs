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
