using UnityEngine;
namespace OneWatching.PlayerLogic
{
    /// <summary>First-person head: a neck, a body that lands, leans and breathes. Outputs an offset in yaw space and extra rotation in degrees.</summary>
    public sealed class HeadMotion
    {
        public Vector3 Offset { get; private set; } /** x pitch, y yaw, z roll */ public Vector3 Tilt { get; private set; } public float Shake01 => Mathf.Clamp01(shakeAmp);
        Spring land, leanF, leanS, turn, peek; float stepY, shakeAmp, shakeT, shakeLen, time, panicSmooth; Vector3 vel;
        public float Peek => peek.X;
        public void Land(float fallSpeed) => land.Kick(-Mathf.Clamp(fallSpeed * 0.22f, 0.15f, 2.2f));
        /// <summary>The controller climbed a stair in one frame; the head takes a moment longer.</summary>
        public void StepUp(float dy) => stepY = Mathf.Clamp(stepY - dy, -0.45f, 0.45f);
        public void Shake(float amp, float seconds) { if (amp <= 0f || seconds <= 0f) return; float now = CurrentShake(); if (amp < now) return; shakeAmp = amp; shakeT = 0f; shakeLen = seconds; }
        float CurrentShake() => shakeLen > 0f && shakeT < shakeLen ? shakeAmp * (1f - shakeT / shakeLen) * (1f - shakeT / shakeLen) : 0f;

        /// <param name="localVel">velocity in yaw space</param><param name="yawRate">degrees per second</param><param name="peekTarget">-1..1</param>
        /// <param name="bob">head bob setting 0..1</param><param name="shakeScale">shake setting 0..1</param>
        public void Tick(Gait gait, BreathCycle breath, Vector3 localVel, float yawRate, float run01, float panic01, float peekTarget, float bob, float shakeScale, float dt)
        {
            if (dt <= 0f) return; time += dt; shakeT += dt; Vector3 acc = (localVel - vel) / dt; vel = localVel; panicSmooth = Ease.To(panicSmooth, panic01, 0.5f, dt);
            float l = land.Step(0f, 2.1f, 0.55f, dt); stepY = Ease.To(stepY, 0f, 0.055f, dt);
            leanF.Step(Mathf.Clamp(acc.z * 0.05f, -1.1f, 1.1f), 1.6f, 0.7f, dt); leanS.Step(Mathf.Clamp(-localVel.x * 0.32f, -1.2f, 1.2f), 1.8f, 0.8f, dt); turn.Step(Mathf.Clamp(-yawRate * 0.0045f, -1.6f, 1.6f), 2.2f, 0.75f, dt); peek.Step(peekTarget, 1.35f, 0.88f, dt);
            Vector3 g = gait.Head(run01) * bob; float lungs = breath.Volume, deep = Mathf.Lerp(0.0045f, 0.013f, breath.Effort);
            float tremble = panicSmooth * panicSmooth * shakeScale; float s = CurrentShake() * shakeScale;
            float n1 = Ease.Drift(time * 21f, 4f), n2 = Ease.Drift(time * 19f, 5f), n3 = Ease.Drift(time * 17f, 6f);
            Offset = new Vector3(g.x + peek.X * 0.46f, g.y + l * 0.35f * Mathf.Lerp(0.35f, 1f, bob) + stepY + lungs * deep - Mathf.Abs(peek.X) * 0.07f, leanF.X * 0.012f) + new Vector3(n1, n2, 0f) * (s * 0.03f);
            Tilt = new Vector3(leanF.X * bob + -l * 9f * bob - lungs * deep * 45f + n1 * (s * 2.2f + tremble * 0.22f) + Ease.Drift(time * 0.8f, 7f) * 0.10f,
                n2 * (s * 2f + tremble * 0.2f) + Ease.Drift(time * 0.65f, 8f) * 0.12f, g.z + (leanS.X + turn.X) * bob - peek.X * 8.5f + n3 * s * 1.6f);
        }
        public void Reset() { land.Set(0f); leanF.Set(0f); leanS.Set(0f); turn.Set(0f); peek.Set(0f); stepY = 0f; shakeLen = 0f; vel = default; Offset = Tilt = default; }
    }
}
