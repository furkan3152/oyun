using UnityEngine;
namespace OneWatching.PlayerLogic
{
    /// <summary>Standing still on a plinth. Small jitter is forgiven, real movement costs stillness, and an uncovered breath fogs the glass.</summary>
    public sealed class PoseModel
    {
        public const float LungSeconds = 9.5f, RefillSeconds = 1.4f, Settle = 0.45f, TellCooldown = 1.1f, CapSeconds = 20f;
        public enum Tell { None, Move, Breath }
        public float Stillness { get; private set; } = 1f; public float Air { get; private set; } = 1f; public float Fog { get; private set; } public float Seconds { get; private set; } public int Tells { get; private set; }
        public bool Holding { get; private set; } public bool Exhaling => exhale > 0f; public bool Gasping { get; private set; }
        float pixels, exhale, cooldown, breathT; bool armed;

        public void Begin() { Stillness = 1f; Air = 1f; Fog = Seconds = pixels = exhale = cooldown = breathT = 0f; Tells = 0; Holding = Gasping = false; armed = false; }

        /// <param name="mousePixels">raw mouse travel this frame</param><param name="stick">stick deflection 0..1</param><param name="moveInput">walk input 0..1</param>
        /// <param name="covered">a sound hides the breath right now</param>
        public Tell Tick(float mousePixels, float stick, float moveInput, bool holdBreath, bool covered, Difficulty d, float dt)
        {
            Seconds += dt; cooldown -= dt; var tell = Tell.None;
            // Mouse travel leaks away over a quarter second, so high polling rates and a trembling sensor stay inside the zone at any frame rate.
            float zone = Gaze.PoseDeadZone(d, false), stickZone = Gaze.PoseDeadZone(d, true);
            pixels = Mathf.Max(0f, pixels * Mathf.Exp(-dt / 0.25f)) + mousePixels;
            float over = Mathf.Max(0f, pixels - zone) / 40f + Mathf.Max(0f, stick - stickZone) * 1.5f + Mathf.Max(0f, moveInput - stickZone);
            bool moved = over > 0f && Seconds > Settle; // the step onto the plinth itself is free
            if (moved) Stillness = Mathf.Max(0f, Stillness - (0.35f + over * 2.2f) * Mathf.Min(dt, 0.05f) * 6f); else Stillness = Mathf.MoveTowards(Stillness, 1f, dt / 1.6f);
            if (moved && Stillness < 0.55f && cooldown <= 0f) tell = Tell.Move;

            Gasping = false; bool was = Holding; Holding = holdBreath && Air > 0f && !(exhale > 0f && Air < 0.25f);
            if (Holding) { exhale = 0f; armed = true; Air = Mathf.Max(0f, Air - dt / LungSeconds); if (Air <= 0f) { Holding = false; Gasping = true; } }
            if (was && !Holding) { exhale = RefillSeconds; if ((Gasping || !covered) && cooldown <= 0f && tell == Tell.None) tell = Tell.Breath; }
            if (!Holding)
            {
                exhale = Mathf.Max(0f, exhale - dt); Air = Mathf.Min(1f, Air + dt / RefillSeconds);
                // Never holding at all: normal breath comes out every few seconds.
                breathT += dt; if (exhale <= 0f && breathT > (armed ? 2.6f : 3.4f)) { breathT = 0f; exhale = 0.8f; if (!covered && cooldown <= 0f && tell == Tell.None && Seconds > 2f) tell = Tell.Breath; }
            }
            else breathT = 0f;
            Fog = Mathf.Clamp01(Fog + (exhale > 0f && !covered ? dt * 0.55f : -dt * 0.09f));
            if (tell != Tell.None) { Tells++; cooldown = TellCooldown; }
            return tell;
        }
    }

    /// <summary>Holding the breath while hidden or standing: same lungs, no plinth.</summary>
    public sealed class Lungs
    {
        public float Air { get; private set; } = 1f; public bool Holding { get; private set; } public bool Gasp { get; private set; } bool spent;
        /// <param name="rate">how fast the air goes, 1 = standing in the open</param>
        public void Tick(bool hold, float panic01, float dt, float rate = 1f)
        {
            Gasp = false; if (!hold) spent = false; bool was = Holding; Holding = hold && !spent && Air > 0f;
            if (Holding) { Air = Mathf.Max(0f, Air - dt * rate / Mathf.Lerp(12f, 7f, panic01)); if (Air <= 0f) { Holding = false; spent = true; Gasp = true; } }
            else Air = Mathf.Min(1f, Air + dt / 3.5f);
            if (was && !Holding && Air < 0.35f) Gasp = true;
        }
        public void Reset() { Air = 1f; Holding = spent = Gasp = false; }
    }
}
