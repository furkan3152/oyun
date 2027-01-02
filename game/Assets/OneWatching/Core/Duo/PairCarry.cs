// Two people and one heavy thing (16, 1.2.7), and two people with one breath (1.6). Plain rules without engine objects.
using System;
using UnityEngine;
namespace OneWatching
{
    [Flags] public enum CarryCue { None = 0, /** a corner of it hit the wall */ Knock = 1, /** one let go and the end came down */ Dropped = 2, /** both put it down together */ SetDown = 4, /** both have hold of it again */ Lifted = 8, /** one alone tips it onto its edge */ Tipped = 16 }

    /// <summary>The host owns the thing and decides; every machine draws it between its own body and the friend it shows, so nobody ever sees it float beside his own hands.</summary>
    public sealed class PairCarry
    {
        public const float Drum = 1.6f, Mattress = 2.4f, /** give in the arms */ Slack = .2f, /** the most the own body is pulled with */ PullMax = 2f, Pace = 1.25f, Least = .4f, Alone = .6f, /** corners at more than that knock */ CornerSpeed = .9f, /** letting go within so long is letting go together */ Together = .5f, PickUp = 1f, Stuck = 1f;
        public const float NoiseKnock = .6f, NoiseDrop = .8f, NoiseDown = .2f, NoiseAlone = .3f, CornerAngle = 55f;
        public readonly float Grip; public PairCarry(float grip) { Grip = grip; }
        /** hands on it: 0 = Danny, 1 = Zoe */ readonly bool[] on = new bool[2]; readonly float[] lift = new float[2], stuck = new float[2]; float parting = -1f; int parted = -1; Vector3 way; bool upBefore; float turned;
        public bool Up => on[0] && on[1]; public bool Tipped => on[0] != on[1] && parting < 0f; public bool Holds(int who) => on[who]; /** his arm is still where the weight was: he cannot walk */ public bool IsStuck(int who) => stuck[who] > 0f; /** what everybody hears in this frame, 0 to 1 */ public float Noise { get; private set; } /** 1.6 in the third corner of the store: it has become lighter */ public float Ease = 1f;

        /// <param name="holdA">[Interact] held at his end of it, checked by the host</param><param name="wish">where he wants to walk, flat, length up to 1</param><param name="toGoal">the way from here to the goal of this leg</param>
        /// <returns>how far the thing moves in this frame, always along the way to the goal. Nobody can hold the other one back.</returns>
        public Vector3 Tick(float dt, bool holdA, bool holdB, Vector3 wishA, Vector3 wishB, Vector3 toGoal, out CarryCue cue)
        {
            cue = CarryCue.None; Noise = 0f; for (int i = 0; i < 2; i++) stuck[i] = Mathf.Max(0f, stuck[i] - dt); Hand(0, holdA, dt); Hand(1, holdB, dt); bool up = Up;
            if (up && !upBefore) { cue |= CarryCue.Lifted; parting = -1f; }
            else if (!up && upBefore) { if (!on[0] && !on[1]) { cue |= CarryCue.SetDown; Noise = NoiseDown; parting = -1f; } else { parting = 0f; parted = on[0] ? 1 : 0; } }
            else if (parting >= 0f)
            {
                parting += dt; int stays = 1 - parted; if (!on[stays]) { cue |= CarryCue.SetDown; Noise = NoiseDown; parting = -1f; } else if (parting > Together) { cue |= CarryCue.Dropped; Noise = NoiseDrop; stuck[stays] = Stuck; on[stays] = false; lift[stays] = 0f; parting = -1f; }
            }
            upBefore = up; toGoal.y = 0f; if (toGoal.sqrMagnitude < 1e-4f || dt <= 0f) return Vector3.zero; toGoal.Normalize(); float speed = 0f;
            if (up) { speed = Speed(wishA, wishB, toGoal) * Ease; if (Corner(toGoal, speed, dt)) { cue |= CarryCue.Knock; Noise = Mathf.Max(Noise, NoiseKnock); } } else if (Tipped && !(IsStuck(0) || IsStuck(1))) { int who = on[0] ? 0 : 1; if (lift[who] >= PickUp) { var w = who == 0 ? wishA : wishB; w.y = 0f; if (w.magnitude > .2f) { speed = Alone; Noise = Mathf.Max(Noise, NoiseAlone); } } } else way = toGoal; return toGoal * (speed * dt);
        }
        void Hand(int i, bool hold, float dt) { if (!hold || stuck[i] > 0f) { on[i] = false; lift[i] = 0f; return; } lift[i] = Mathf.Min(PickUp, lift[i] + dt); if (lift[i] >= PickUp - 1e-4f) on[i] = true; }
        /// <summary>1.25 m/s times how well they agree, 40 % at least. Two who both pull backwards agree with each other, but not with the way.</summary>
        public static float Speed(Vector3 a, Vector3 b, Vector3 way)
        {
            a.y = b.y = way.y = 0f; float k = 0f; if (a.magnitude > .2f && b.magnitude > .2f) { a.Normalize(); b.Normalize(); way.Normalize(); if (Vector3.Dot(a + b, way) > 0f) k = Vector3.Dot(a, b); } return Pace * Mathf.Max(Least, k);
        }
        // A corner is a turn of the way within a second and a half. Whoever goes slowly gets round it.
        bool Corner(Vector3 to, float speed, float dt)
        {
            if (way == Vector3.zero) way = to; float a = Vector3.Angle(way, to); if (a < CornerAngle) { way = Turned(way, to, 40f * dt / Mathf.Max(a, .01f)); turned = 0f; return false; } way = to; turned = a; return speed > CornerSpeed;
        }

        static Vector3 Turned(Vector3 from, Vector3 to, float k) { var v = Vector3.Lerp(from, to, Mathf.Clamp01(k)); return v.sqrMagnitude > 1e-4f ? v.normalized : to; }

        /// <summary>What the arms do to the own body: toward the friend when he is too far, away when he is too near. Only ever the own one.</summary>
        public Vector3 Pull(Vector3 own, Vector3 friend) { var d = friend - own; d.y = 0f; float len = d.magnitude; if (len < 1e-3f) return Vector3.zero; float off = len - Grip; off = off > Slack ? off - Slack : off < -Slack ? off + Slack : 0f; return d / len * Mathf.Clamp(off * 6f, -PullMax, PullMax); }
        /// <summary>Where this machine draws it: at a fixed distance before the own hands, on the line to the friend it shows.</summary>
        public Pose Draw(Vector3 own, Vector3 friend, float height, float yawBefore) { var d = friend - own; d.y = 0f; float len = d.magnitude; var dir = len > .05f ? d / len : Quaternion.Euler(0f, yawBefore, 0f) * Vector3.forward; var at = own + dir * Mathf.Clamp(len * .5f, Grip * .5f - Slack * .5f, Grip * .5f + Slack * .5f); at.y = Mathf.Lerp(own.y, friend.y, .5f) + height; return new Pose(at, Quaternion.LookRotation(dir)); }
        /// <summary>Two bytes on the line: which way he wants to walk, and how much.</summary>
        public static ushort PackWish(Vector3 w) { w.y = 0f; float m = Mathf.Clamp01(w.magnitude); return m < .02f ? (ushort)0 : (ushort)(Mathf.RoundToInt(Mathf.Repeat(Mathf.Atan2(w.x, w.z) * Mathf.Rad2Deg, 360f) / 360f * 255f) % 255 << 8 | Mathf.RoundToInt(m * 255f)); }
        public static Vector3 UnpackWish(ushort v) => new Vector3(Mathf.Sin((v >> 8) / 255f * 2f * Mathf.PI), 0f, Mathf.Cos((v >> 8) / 255f * 2f * Mathf.PI)) * ((v & 255) / 255f);
    }

    /// <summary>One bench, one curtain, two people. While one holds his breath the other may breathe; both at once move the curtain.</summary>
    public sealed class PairBreath
    {
        public const float Hold = 7f, Recover = 4f, Curtain = 1.5f; readonly float[] air = { 1f, 1f }; readonly bool[] gasp = new bool[2]; float moved;
        /** 0 to 1: how much air he has left */ public float Air(int who) => air[who]; /** out of breath: he cannot hold it now */ public bool Gasps(int who) => gasp[who]; /** 0 still, 1 he has seen it */ public float Moves => Mathf.Clamp01(moved / Curtain);
        /// <summary>True once when the curtain has moved for too long: he looks in, and it begins again.</summary>
        public bool Tick(float dt, bool holdA, bool holdB)
        {
            bool a = Lung(0, holdA, dt), b = Lung(1, holdB, dt); if (a && b) moved += dt; else moved = Mathf.Max(0f, moved - dt * .5f); if (moved < Curtain) return false; moved = 0f; return true;
        }
        bool Lung(int i, bool hold, float dt) { bool holds = hold && !gasp[i]; air[i] = Mathf.Clamp01(air[i] + (holds ? -dt / Hold : dt / Recover)); if (air[i] <= 0f) gasp[i] = true; else if (air[i] >= .999f) gasp[i] = false; return !holds; }
    }
}
