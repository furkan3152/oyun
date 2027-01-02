// Whether the machine keeps up, and what is done when it does not. No engine calls.
using System;
using System.Collections.Generic;
namespace OneWatching
{
    /// <summary>Takes a little of the render scale when frames are missed for long or the device gets hot, and gives it back when there is room. Nothing changes while somebody is hunted, frightened or watching a scene: then it waits.</summary>
    public sealed class Governor
    {
        public const int Steps = 3; /** seconds of trouble until it helps */ public const float Patience = 8f; /** seconds without trouble until it gives back */ public const float Trust = 45f; /** quiet seconds before anything may change */ public const float Settle = 3f;
        public int Level { get; private set; } float mean, bad, good, quiet, sinceRise = 1e9f, trust = Trust;
        /// <summary>The part of the render scale that is left on this level.</summary>
        public float Scale => 1f - .1f * Level;
        /// <param name="dt">seconds of the last frame</param> <param name="target">seconds a frame should take</param>
        /// <param name="work">seconds the frame really worked, or 0 when nobody knows: a capped frame says nothing about how much room there is</param>
        /// <param name="calm">nothing frightening is going on</param> <param name="heat">0 cool to 3 hot: the level it must at least have</param>
        /// <returns>true when the level changed</returns>
        public bool Tick(float dt, float target, float work, bool calm, int heat)
        {
            if (dt <= 0 || dt > .5f) { mean = 0; return false; } // the game was loading or not in front
            mean = mean <= 0 ? dt : mean + (dt - mean) * Math.Min(1f, dt * 1.5f); quiet = calm ? quiet + dt : 0; sinceRise += dt; heat = Math.Max(0, Math.Min(Steps, heat));
            bool late = mean > target * 1.25f, easy = mean < target * 1.08f && (work <= 0 || work < target * .72f); bad = late ? bad + dt : Math.Max(0, bad - 2 * dt); good = easy ? good + dt : 0;
            if (quiet < Settle) return false; int was = Level;
            if (Level < heat) { Level++; quiet = 0; good = 0; }
            else if (bad >= Patience && Level < Steps) { Level++; bad = good = 0; if (sinceRise < 90f) trust = Math.Min(600f, trust * 2); }
            else if (good >= (work > 0 ? trust : trust * 2) && Level > heat) { Level--; good = bad = 0; sinceRise = 0; }
            return Level != was;
        }
        public void Reset() { Level = 0; mean = bad = good = quiet = 0; }
        /// <summary>From what Android says about its temperature (0 none, 1 light, 2 moderate, 3 severe and worse) and the battery (0 to 1, below 0 unknown) to the least level.</summary>
        public static int Heat(int status, float battery, bool charging) { int h = status <= 0 ? 0 : status == 1 ? 1 : status == 2 ? 2 : 3; return battery >= 0 && battery < .15f && !charging ? Math.Max(h, 1) : h; }
    }

    /// <summary>The short measurement of the first evening: ten calm seconds of the real game say whether the guess was right.</summary>
    public sealed class Trial
    {
        public const float Skip = 6f, Length = 10f; float time; readonly List<float> frames = new(), work = new();
        /// <returns>null while it measures; then -1 the level is too high, 0 right, 1 there is room for the next one</returns>
        public int? Tick(float dt, float target, float worked, bool calm)
        {
            if (!calm || dt > .5f) { time = 0; frames.Clear(); work.Clear(); return null; } if ((time += dt) < Skip) return null; frames.Add(dt); if (worked > 0) work.Add(worked); if (time < Skip + Length || frames.Count < 30) return null;
            frames.Sort(); if (frames[frames.Count / 2] > target * 1.25f) return -1; if (work.Count < frames.Count / 2) return 0; work.Sort(); return work[work.Count * 95 / 100] < target * .5f ? 1 : 0;
        }
    }
}
