using System;
using System.Collections.Generic;
using UnityEngine;
namespace OneWatching
{
    /// <summary>The autoplay bot's decisions without Unity services: how long nothing has happened, and how to walk a list of corners without getting stuck.</summary>
    public sealed class StallClock
    {
        public readonly float Limit; public float Quiet { get; private set; } string last; /** what it was that last counted */ public string Last { get; private set; } = "-"; const int Often = 4; readonly Dictionary<string, int> said = new();
        public StallClock(float limit = 180f) { Limit = limit; }
        /// <summary>A new beat, a finished line, a new goal or an item counts as progress. Repeating the same goal does not, and neither does something that has been heard or done again and again in one scene: a doll that says its two sentences for ever is no way forward.</summary>
        public void Progress(string what) { if (what == last) return; last = what; said.TryGetValue(what, out int n); said[what] = n + 1; if (n < Often) { Quiet = 0; Last = what; } }
        /// <summary>A scene begins, the first time or again.</summary>
        public void Fresh() { said.Clear(); last = null; Quiet = 0; }
        public bool Tick(float dt) { Quiet += dt; return Quiet > Limit; }
    }

    public static class BotRules
    {
        /// <summary>Is the key down now? It is let go for a moment after every stretch, so that something that wants a new press gets one. The longest hold of the game is eight seconds.</summary>
        public static bool Presses(float age, float stretch = 14f, float pause = .4f) => age >= 0f && age % (stretch + pause) < stretch;
        /// <summary>The closed door he has to open to go on, or null. The curtain of a hiding place is a door for the world as well, but [E] there puts him behind it.</summary>
        public static IDoor OnTheWay(IEnumerable<IDoor> doors, Layout mall, Vector3 me, Vector3 next)
        {
            if (doors != null) foreach (var d in doors) if (!d.IsOpen && !d.Locked && !(mall != null && mall.Hide.ContainsKey(d.Id)) && InTheWay(me, next, d.Position)) return d; return null;
        }
        /// <summary>Is there something above him, or just before him, that he must duck under?</summary>
        public static bool Low(IEnumerable<IDoor> doors, Vector3 me, float reach = 1.1f, float tall = 1.85f, Layout mall = null)
        {
            if (doors != null) foreach (var d in doors) if (!(mall != null && mall.Hide.ContainsKey(d.Id)) && d.Passable && d.Headroom < tall && Mathf.Abs(d.Position.y - me.y) < 1.2f && d.NearSill(me, reach)) return true; return false;
        }
        /// <summary>What nobody can do from behind a curtain.</summary>
        public static bool LeavesHiding(string goal) => goal is "goto" or "lead" or "interact" or "hold" or "film" or "pose" or "crouch";
        /// <summary>Does the next stretch of the way lead through this door, and is it close enough for the handle? Half a metre beyond the corner counts too: a corner of the way often lies on the sill.</summary>
        public static bool InTheWay(Vector3 me, Vector3 next, Vector3 door, float reach = 1.7f)
        {
            if (Mathf.Abs(door.y - me.y) > 1.2f) return false; Vector2 at = new(door.x - me.x, door.z - me.z), way = new(next.x - me.x, next.z - me.z); float far = way.magnitude; if (far < .05f || at.magnitude > reach) return false;
            way /= far; float on = Vector2.Dot(at, way); return on > 0f && on < far + .5f && (at - way * on).magnitude < .9f;
        }
    }

    /// <summary>An order of the bot holds for half a second of the game, but always for the next two frames: on a slow machine one frame is longer than that, and he would never take a step.</summary>
    public sealed class BotOrder { float until = float.MinValue; int frame = int.MinValue; public void Give(float now, int frame) { until = now + .5f; this.frame = frame; } public bool Holds(float now, int frame) => now < until || this.frame != int.MinValue && frame - this.frame is >= 0 and <= 2; }

    /// <summary>How much of the game one frame may be. A slow machine makes the game slow, it does not make it jump: nobody walks through a door leaf or dies in a frame he did not see.</summary>
    public static class FrameStep { /** seconds of real time, for Time.maximumDeltaTime */ public static float Most(float scale) => Mathf.Clamp(.34f / Mathf.Max(1f, scale), .05f, .1f); }

    public sealed class PathFollower
    {
        readonly List<Vector3> corners = new(); int at; float stuck, side, slip, best = float.MaxValue; readonly System.Random rng; public int Unstuck { get; private set; } public bool Empty => at >= corners.Count;
        public PathFollower(int seed) { rng = new System.Random(seed); }
        public void Set(List<Vector3> path) { corners.Clear(); corners.AddRange(path); at = corners.Count > 1 ? 1 : 0; best = float.MaxValue; if (corners.Count == 0) stuck = side = 0; }
        public void Clear() { corners.Clear(); at = 0; }
        public Vector3 Next(Vector3 fallback) => Empty ? fallback : corners[at];
        /// <summary>World direction to walk, zero on arrival. Without progress for a second it slips sideways, alternating sides; after three tries it asks for a new path.</summary>
        public Vector3 Step(Vector3 pos, float arrive, float dt, out bool replan)
        {
            replan = false;
            while (!Empty) { var d = corners[at] - pos; bool final = at == corners.Count - 1; if (new Vector2(d.x, d.z).magnitude > (final ? arrive : 0.35f) || Mathf.Abs(d.y) > 2.2f) break; at++; best = float.MaxValue; stuck = 0; }
            if (Empty) return Vector3.zero;
            var to = corners[at] - pos; to.y = 0; float dist = to.magnitude; if (dist < best - 0.05f) { best = dist; stuck = 0; } else stuck += dt;
            if (side != 0 && (slip += dt) > 0.75f) { side = 0; stuck = 0; best = dist; }
            else if (side == 0 && stuck > 1f) { Unstuck++; side = Unstuck % 2 == 0 ? 1f : -1f; slip = 0; if (Unstuck % 3 == 0) replan = true; }
            var dir = dist < 1e-3f ? Vector3.forward : to / dist;
            // first a little back, off the thing that blocks, then around it
            if (side != 0) dir = (dir * (slip < 0.2f ? -0.5f : 0.35f) + Vector3.Cross(Vector3.up, dir) * side * (0.8f + 0.4f * (float)rng.NextDouble())).normalized;
            return dir;
        }
    }
}
