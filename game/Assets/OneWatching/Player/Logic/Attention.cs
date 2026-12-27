using System;
using System.Collections.Generic;
using UnityEngine;
namespace OneWatching.PlayerLogic
{
    /// <summary>Which usable thing the player means. Prefers the centre of the view, then the nearer one, and does not flip between two neighbours.</summary>
    public static class FocusPicker
    {
        public const float MaxAngle = 34f, Stickiness = 0.18f;
        /// <summary>Lower is better; infinity = not a candidate.</summary>
        public static float Score(float angle, float distance, float range, bool isCurrent)
        {
            if (distance > range + (isCurrent ? 0.15f : 0f)) return float.PositiveInfinity;
            float limit = Mathf.Lerp(80f, MaxAngle, Mathf.InverseLerp(0.4f, 1.3f, distance)); // things at your belly need no aiming
            if (angle > limit) return float.PositiveInfinity;
            return angle / limit + 0.45f * distance / Mathf.Max(0.1f, range) - (isCurrent ? Stickiness : 0f);
        }
    }

    /// <summary>Press for instant things, hold for slow ones. Fires once, then waits for a release.</summary>
    public sealed class HoldToUse
    {
        public float Progress { get; private set; } bool used; object target;
        public bool Tick(object t, float holdSeconds, bool down, bool held, float dt)
        {
            if (!ReferenceEquals(t, target)) { target = t; Progress = 0f; used = held && !down; }
            if (t == null) { Progress = 0f; return false; }
            if (!held) { used = false; if (holdSeconds > 0f) Progress = Mathf.Max(0f, Progress - dt * 2.5f); }
            if (used) return false;
            if (holdSeconds <= 0f) { if (!down) return false; used = true; return true; }
            if (!held) return false;
            Progress += dt / holdSeconds; if (Progress < 1f) return false; Progress = 0f; used = true; return true;
        }
    }

    /// <summary>The camera wants to look at something. The player may refuse, but it costs effort.</summary>
    public sealed class SoftLookModel
    {
        public bool Active { get; private set; } public float Resistance { get; private set; } public float Weight { get; private set; } float strength, left, fade; bool timed, ending;
        public void Begin(float strength01, float seconds) { Active = true; ending = false; strength = Mathf.Clamp01(strength01); timed = seconds > 0f; left = seconds; Resistance = 0f; }
        public void End(float fadeSeconds) { if (!Active) return; ending = true; fade = Mathf.Max(0.01f, fadeSeconds); }
        public void Cancel() { Active = ending = false; Weight = Resistance = 0f; }
        /// <summary>Degrees to add this frame (yaw, pitch), and how much of the player's own turn is let through.</summary>
        /// <param name="gap">target minus view, wrapped</param><param name="player">the player's turn this frame</param>
        public Vector2 Step(Vector2 gap, Vector2 player, float dt, out float through)
        {
            through = 1f; if (!Active || dt <= 0f) return Vector2.zero;
            if (timed && !ending) { left -= dt; if (left <= 0f) End(0.5f); }
            Weight = Mathf.MoveTowards(Weight, ending ? 0f : 1f, dt / (ending ? fade : 0.45f)); if (ending && Weight <= 0f) { Cancel(); return Vector2.zero; }
            float dist = gap.magnitude, away = dist > 0.01f ? Mathf.Max(0f, -Vector2.Dot(player, gap / dist)) / dt : 0f; // degrees per second against the pull
            Resistance = Ease.To(Resistance, Mathf.Clamp01(away / Mathf.Lerp(70f, 420f, strength)), away > 1f ? 0.06f : 0.35f, dt);
            float pull = Weight * (1f - Resistance * (1f - 0.55f * strength)); through = 1f - 0.6f * strength * Weight;
            float speed = Mathf.Min(dist * Mathf.Lerp(1.6f, 7f, strength), Mathf.Lerp(60f, 320f, strength)) * pull;
            return dist < 0.001f ? Vector2.zero : gap / dist * Mathf.Min(speed * dt, dist);
        }
    }

    /// <summary>Filming with the phone at night: raise, roll, hold a subject for five seconds, and the crowd is back until you stop.</summary>
    public sealed class FilmModel
    {
        public const float Raise = 0.45f, Lower = 0.35f, Reward = 0.18f; public enum Phase { Down, Up, Refusing }
        public Phase State { get; private set; } public float Raised { get; private set; } public bool Rolling => State == Phase.Up && Raised >= 1f; public float Clip { get; private set; } public string Spot { get; private set; } public float Live { get; private set; } = 1f; public float Seconds { get; private set; } float refuse, peak; bool banked;
        public void Start() { if (State != Phase.Up) { State = Phase.Up; Clip = Seconds = 0f; Spot = null; banked = false; peak = 0f; } }
        public void Stop() { if (State == Phase.Up) State = Phase.Down; Clip = 0f; Spot = null; }
        /// <summary>Raises it halfway, thinks better of it.</summary>
        public void Refuse() { if (State == Phase.Down) { State = Phase.Refusing; refuse = 0f; } }
        /// <param name="spot">id of the framed subject or null</param><param name="peakLive">viewers it draws</param>
        /// <returns>true when a clip has just been completed</returns>
        public bool Tick(string spot, float seconds, float peakLive, float baseLive, float dt)
        {
            bool done = false;
            if (State == Phase.Refusing) { refuse += dt; float k = refuse / 1.3f; Raised = k < 1f ? 0.55f * Mathf.Sin(Mathf.Clamp01(k) * Mathf.PI) : 0f; if (k >= 1f) State = Phase.Down; }
            else Raised = Mathf.MoveTowards(Raised, State == Phase.Up ? 1f : 0f, dt / (State == Phase.Up ? Raise : Lower));
            if (Rolling)
            {
                Seconds += dt;
                if (spot != Spot) { if (spot != null || Clip <= 0f) { Spot = spot; Clip = 0f; banked = false; } }
                if (spot != null && !banked) { Clip = Mathf.Min(1f, Clip + dt / Mathf.Max(0.1f, seconds)); if (Clip >= 1f) { banked = true; done = true; } }
                else if (spot == null) { Clip = Mathf.Max(0f, Clip - dt * 0.35f); if (Clip <= 0f) Spot = null; }
                peak = Mathf.Max(peak, spot != null ? peakLive * Mathf.Lerp(0.15f, 1f, banked ? 1f : Clip) : Mathf.Min(420f, 35f + Seconds * 22f));
                Live = Grow(Mathf.Max(Live, 1f), Mathf.Max(peak, baseLive), 1.1f, dt);
            }
            else Live = State == Phase.Up ? Live : Grow(Live, baseLive, 0.55f, dt);
            return done;
        }
        // Crowds arrive and leave by multiples, not by addition.
        static float Grow(float a, float b, float halfLife, float dt) { float r = Mathf.Exp(Ease.To(Mathf.Log(a + 1f), Mathf.Log(b + 1f), halfLife, dt)) - 1f; return Mathf.Abs(r - b) < 0.6f ? b : r; }
        public void Reset(float live) { State = Phase.Down; Raised = Clip = Seconds = 0f; Spot = null; Live = live; banked = false; }
    }

    /// <summary>What a room's floor sounds like, and how far a step carries.</summary>
    public static class Surfaces
    {
        static readonly Dictionary<string, string> byStyle = new() {
            ["concourse"] = "tile", ["entrance"] = "tile", ["fashion"] = "wood", ["fitting"] = "carpet", ["toys"] = "vinyl", ["electronics"] = "vinyl", ["coffee"] = "wood", ["closed"] = "concrete", ["restroom"] = "tile", ["stairs"] = "concrete", ["cinema"] = "carpet",
            ["cinema_hall"] = "carpet", ["playhouse"] = "foam", ["arcade"] = "carpet", ["food"] = "tile", ["security"] = "vinyl", ["service"] = "concrete", ["chapel"] = "stone", ["storage"] = "concrete", ["archive"] = "concrete", ["studio"] = "wood", ["generator"] = "metal", ["boiler"] = "metal", ["loading"] = "concrete",
            // the night mall: more shops, the store under the building, the walkways, the parking deck
            ["attic"] = "metal", ["carpark"] = "concrete", ["concourse_old"] = "terrazzo", ["costume"] = "concrete", ["firstaid"] = "vinyl", ["home"] = "wood", ["home_stairs"] = "wood", ["lobby"] = "carpet", ["office"] = "carpet", ["pets"] = "vinyl", ["plant"] = "concrete", ["portrait"] = "carpet", ["roof"] = "gravel", ["salon"] = "vinyl", ["staff"] = "vinyl", ["stock"] = "concrete", ["trailer"] = "metal", ["travel"] = "carpet", ["workshop"] = "wood" };
        public static string Of(string style) => style != null && byStyle.TryGetValue(style, out var s) ? s : "tile";
        /// <summary>The floor of one of the furnished rooms (Layout.Area.Floor).</summary>
        public static string OfArea(string floor) => floor switch { "carpet" => "carpet", "turf" => "foam", "hard" => "tile", _ => null };
        public static float Loudness(string s) => s switch { "carpet" => 0.45f, "foam" => 0.35f, "wood" => 0.9f, "vinyl" => 0.85f, "metal" => 1.35f, "glass" => 1.15f, "gravel" => 1.2f, "stone" => 1f, _ => 1f };
        /// <summary>Which recorded floor a surface borrows.</summary>
        public static string Clip(string s, bool run) => s switch { "carpet" or "foam" => "foot_carpet", "wood" => "foot_wood", "metal" => "foot_metal", "glass" => "foot_glass", "stone" or "concrete" or "gravel" => "foot_stone", _ => run ? "foot_terrazzo_run" : "foot_terrazzo" };
        /// <summary>0..1 for IEnemies.MakeNoise. Crouching is nearly silent; running is heard two rooms away.</summary>
        public static float Step(string surface, bool crouch, bool run) => Mathf.Clamp01((crouch ? 0.06f : run ? 0.62f : 0.24f) * Loudness(surface));
    }
}
