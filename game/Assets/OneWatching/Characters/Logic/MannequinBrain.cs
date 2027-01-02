using System;
using UnityEngine;
namespace OneWatching.Chars
{
    public struct MannequinSenses
    {
        /// <summary>smallest gaze angle over its body points with line of sight, over all players; 180 when nobody has line of sight</summary>
        public float GazeAngle;
        /// <summary>any part is inside a player's screen, even outside the ±40° (wide screens, high FOV)</summary>
        public bool OnScreen;
        public float Light; public bool NeedsLight, PlayerIdle, Grace, Token, PlayerDead; public float PathDistance; public float Dt;
    }
    [Flags] public enum MannequinCue { None = 0, Step = 1, Grab = 2, FrozenBySight = 4 }

    /// <summary>
    /// When a mannequin may move. Seen has hysteresis in angle, light and time, so a flick of the eyes or a one-frame flicker
    /// can never show it moving, and it can never use one either.
    /// </summary>
    public sealed class MannequinBrain
    {
        public const float Enter = Gaze.MannequinHalfAngle, Exit = Gaze.MannequinHalfAngle + 6f, UnseenGrace = .38f, DarkGrace = .30f, LitOn = .10f, LitOff = .055f, EdgePatience = 1.3f;
        public const float StepLength = 1.15f, GrabReach = .95f, StalkDistance = 2.3f, IdleDistance = 2.0f;
        public MannequinState State = MannequinState.Prop; public float Speed = 1.15f; public bool Lethal = true, /** the beat is one in which nobody can kill him */ Learns; public bool Kills => Lethal && !Learns; /** how long it stands at his back before it takes hold: seconds in which a look over the shoulder still saves him */ public float Patience = .7f;
        public bool Seen { get; private set; } = true; public bool Lit { get; private set; } = true; public float UnseenFor { get; private set; } public int Steps { get; private set; }
        float next, dark, edge, close; bool angleSeen; Rng rng;
        public MannequinBrain(int seed) { rng = new Rng(seed); next = 1f; } public void Seed(int seed) => rng = new Rng(seed);
        public void Rest(float seconds) { next = Mathf.Max(next, seconds); close = 0; }
        public void ForgetSight() { UnseenFor = 0; Seen = true; angleSeen = true; edge = 0; close = 0; }
        public bool Moves => State is MannequinState.Stalker or MannequinState.Hunting or MannequinState.Returned;

        public MannequinCue Tick(in MannequinSenses s)
        {
            var cue = MannequinCue.None; float dt = s.Dt; if (dt <= 0) return cue;
            angleSeen = s.GazeAngle <= (angleSeen ? Exit : Enter);
            if (s.NeedsLight) { if (s.Light >= LitOn) { dark = 0; Lit = true; } else if (s.Light < LitOff) { dark += dt; if (dark > DarkGrace) Lit = false; } else if (Lit) dark = 0; } else { Lit = true; dark = 0; }
            bool now = angleSeen && Lit; if (now && !Seen) cue |= MannequinCue.FrozenBySight; Seen = now;
            if (now) { UnseenFor = 0; edge = 0; close = 0; next = Mathf.Max(next, .25f); return cue; }
            UnseenFor += dt;
            if (!Moves || s.PlayerDead || s.Grace || !s.Token) return cue;
            // On screen but beyond the rule's cone: wait, then go anyway. Fair on every aspect ratio, and hard to film.
            if (s.OnScreen && Lit && !(s.NeedsLight && s.Light < LitOff)) { edge += dt; if (edge < EdgePatience) return cue; } else edge = 0;
            if (UnseenFor < UnseenGrace) return cue;
            float stop = State == MannequinState.Stalker ? StalkDistance : State == MannequinState.Hunting && (!Kills || s.PlayerIdle) ? IdleDistance : 0f;
            next -= dt;
            if (State == MannequinState.Hunting && Kills && !s.PlayerIdle && s.PathDistance <= GrabReach + .25f) { close += dt; if (close > Patience) cue |= MannequinCue.Grab; return cue; }
            close = 0;
            if (next > 0 || s.PathDistance <= stop + .15f || State == MannequinState.Returned && s.PathDistance < .1f) return cue;
            float interval = StepLength / Mathf.Max(.1f, Speed) * rng.Range(.78f, 1.3f);
            if (s.PathDistance < 3f + StepLength) interval = Mathf.Max(interval, 1.15f);      // the last steps always leave time to hear and turn
            next = interval; edge = 0; Steps++; return cue | MannequinCue.Step;
        }
        /// <summary>How far this step goes: irregular, shorter at the end, never past the stop line.</summary>
        public float StepSize(float pathDistance)
        {
            float stop = State == MannequinState.Stalker ? StalkDistance : State == MannequinState.Hunting ? Kills ? GrabReach : IdleDistance : 0f;
            return Mathf.Clamp(Mathf.Min(StepLength * rng.Range(.75f, 1.2f), pathDistance < 3f ? .8f : 9f), 0, Mathf.Max(0, pathDistance - stop));
        }
    }

    /// <summary>Hands out the right to hunt: only the nearest N, with stickiness so the set does not flip every second.</summary>
    public static class HuntTokens
    {
        public static void Assign(float[] distance, bool[] wants, bool[] token, int count, int max)
        {
            int have = 0; for (int i = 0; i < count; i++) { if (!wants[i]) token[i] = false; if (token[i]) have++; }
            while (have > max) { int far = -1; for (int i = 0; i < count; i++) if (token[i] && (far < 0 || distance[i] > distance[far])) far = i; token[far] = false; have--; }
            while (have < max) { int near = -1; for (int i = 0; i < count; i++) if (wants[i] && !token[i] && (near < 0 || distance[i] < distance[near])) near = i; if (near < 0) return; token[near] = true; have++; }
            int worst = -1, best = -1; for (int i = 0; i < count; i++) { if (token[i] && (worst < 0 || distance[i] > distance[worst])) worst = i; if (wants[i] && !token[i] && (best < 0 || distance[i] < distance[best])) best = i; }
            if (worst >= 0 && best >= 0 && distance[best] + 2.5f < distance[worst]) { token[worst] = false; token[best] = true; }
        }
    }
    public static class Spacing
    {
        public const float Min = 1.05f;
        /** a door this wide leaves nobody room beside a figure */ public const float Narrow = 1.7f, Sill = .8f;
        public static bool InFrame(Vector3 door, float width, bool alongX, Vector3 p) => width < Narrow && Mathf.Abs(door.y - p.y) < 1.6f && Mathf.Abs(alongX ? door.z - p.z : door.x - p.x) < Sill && Mathf.Abs(alongX ? door.x - p.x : door.z - p.z) < width * .5f + .3f;
        /** it has stood in the only way for so long; then it goes out of it */ public const float Blocks = 5f, /** and leaves him the time to go through */ LetsPass = 5f;
        /// <summary>Where a figure stands that no longer stands in the door: beside the frame, first on the side the player is not on. Whoever goes through has it at his shoulder.</summary>
        public static Vector3 BesideFrame(int k, Vector3 door, float width, bool alongX, Vector3 player)
        {
            Vector3 through = alongX ? Vector3.forward : Vector3.right, along = alongX ? Vector3.right : Vector3.forward; float side = Vector3.Dot(player - door, through) > 0f ? -1f : 1f; if (k >= 4) side = -side; float lat = width * .5f + (k % 4 < 2 ? .55f : .95f); return door + through * (side * 1.05f) + along * (k % 2 == 0 ? lat : -lat);
        }
        /// <summary>A step that would end in a narrow door goes on to the other side of it, as far as limit allows, or ends before it. 0: not now.</summary>
        public static float PastTheSill(float size, float limit, System.Func<float, bool> inFrame)
        {
            if (!inFrame(size)) return size; for (float d = size + .1f; d <= limit && d < size + 2f; d += .1f) if (!inFrame(d)) return d; for (float d = size - .1f; d > .1f; d -= .1f) if (!inFrame(d)) return d; return 0f;
        }
        /// <summary>Slides a landing point sideways or shortens the step until it keeps its distance; false when the step has no room.</summary>
        public static bool Fit(Vector3 from, ref Vector3 to, Vector3[] others, int count)
        {
            var dir = Qx.Flat(to - from); float len = dir.magnitude; if (len < .05f) return false; dir /= len; var side = new Vector3(dir.z, 0, -dir.x); float y = to.y;
            for (int k = 0; k < 7; k++)
            {
                float l = k < 5 ? len : len * .55f, o = k == 0 || k == 5 ? 0 : k == 1 ? .5f : k == 2 ? -.5f : k == 3 ? .9f : k == 4 ? -.9f : .4f; var p = from + dir * l + side * o; p.y = y; bool ok = true;
                for (int i = 0; i < count; i++) if (Mathf.Abs(others[i].y - p.y) < 1.5f && Qx.FlatDist(others[i], p) < Min) { ok = false; break; }
                if (ok) { to = p; return true; }
            }
            return false;
        }
    }
}
