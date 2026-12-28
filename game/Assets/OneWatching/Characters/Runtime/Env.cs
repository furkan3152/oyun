using System;
using System.Collections.Generic;
using UnityEngine;
namespace OneWatching.Chars
{
    /// <summary>What the actors ask the rest of the game. Every question has an answer when the module behind it is missing.</summary>
    static class Env
    {
        public const int LWorld = 8, LEnemy = 10, LSight = 14, LHolder = 15, Floor = 1 << LWorld | 1 << LSight | 1 << 12, Walls = 1 << LWorld | 1 << LSight;
        static readonly HashSet<string> warned = new();
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Reset() => warned.Clear();
        public static void Warn(string text) { if (warned.Add(text)) Debug.LogWarning("Characters: " + text); }

        public static readonly Func<Vector3, Vector3> Ground = GroundAt;
        public static Vector3 GroundAt(Vector3 p) { if (Physics.Raycast(p + Vector3.up * .7f, Vector3.down, out var h, 1.7f, Floor, QueryTriggerInteraction.Ignore) && h.normal.y > .5f) p.y = h.point.y; return p; }
        /// <summary>Is there floor to stand on, not more than a step away in height?</summary>
        public static bool HasFloor(Vector3 p, float step = .45f) => Physics.Raycast(p + Vector3.up * step, Vector3.down, step * 2.2f, Floor, QueryTriggerInteraction.Ignore);
        public static bool Clear(Vector3 from, Vector3 to, float radius = .28f)
        {
            var d = to - from; float m = d.magnitude; if (m < .001f) return true; return !Physics.SphereCast(from + Vector3.up * .95f, radius, d / m, out _, m, Floor, QueryTriggerInteraction.Ignore);
        }
        public static bool Sight(Vector3 a, Vector3 b) => G.World != null ? G.World.CanSee(a, b) : !Physics.Linecast(a, b, 1 << LSight, QueryTriggerInteraction.Ignore);
        public static bool Path(Vector3 a, Vector3 b, List<Vector3> corners)
        {
            corners.Clear(); if (G.World != null) return G.World.TryWalk(a, b, corners) && corners.Count > 0; corners.Add(b); return Clear(a, b, .2f);
        }
        public static float Length(Vector3 from, List<Vector3> c) { float d = 0; for (int i = 0; i < c.Count; i++) { d += Vector3.Distance(from, c[i]); from = c[i]; } return d; }
        /// <summary>What kind of hiding a place is; plinths have no kind in the layout. Null: a chair, a door, anything else.</summary>
        public static string Family(string id) => G.Layout != null && G.Layout.TryGet(id, out var a) ? a.Family ?? (G.Layout.Pose.ContainsKey(id) ? HideKinds.Pose : null) : null;
        public static string Room(Vector3 p) => G.Layout?.RoomAt(p + Vector3.up * .3f);
        /// <summary>Light zone of a point. -1: nowhere, and whoever stands there keeps the light he had.</summary>
        public static int Zone(Vector3 p) => RoomLight.At(p);
        public static void SetZone(Renderer r, int zone) => RoomLight.Set(r, zone);
        public static int Chapter { get { var s = G.Story; return s == null ? 0 : s.CurrentBeat != null ? Beats.Chapter(s.CurrentBeat) : 0; } }
        /// <summary>From the big loop on hiding is staying, and he waits outside.</summary>
        public static bool Waits => Chapter == 5 && string.CompareOrdinal(Beats.Short(G.Story.CurrentBeat), "c5.02") >= 0;
        public static Difficulty Difficulty => G.Game?.Difficulty ?? OneWatching.Difficulty.Creator;
        public static bool Calm => G.Settings != null && G.Settings.On(Cfg.ReduceSensitive); public static bool NoFlicker => G.Settings != null && G.Settings.On(Cfg.ReduceFlicker);
        public static int Quality { get { if (Tiers.Now.Phone) return Tiers.Now.Crowd; int q = G.Settings != null ? Mathf.RoundToInt(G.Settings.Get(Cfg.GfxPreset, 1)) : 1; return q < 0 ? 1 : Mathf.Clamp(q, 0, 2); } }
        public static void Sfx(string name, Vector3 at, float volume = 1f, float pitch = 1f) => G.Audio?.Sfx(name, at, volume, pitch);
        /// <summary>Recorded step for the floor under a point.</summary>
        /// <summary>The sound of his step, from the same table as the player's own.</summary>
        public static string Step(Vector3 p) => Surfaces.Clip(Surfaces.At(p + Vector3.up * .3f), false);
        public static float HeightAt(Vector3 p) { var id = Room(p); return id != null && G.Layout.Rooms.TryGetValue(id, out var r) ? r.Y + r.H - p.y : 9f; }
    }

    /// <summary>The doors of the building in a flat list, with their clear height. Refreshed when a run starts.</summary>
    sealed class DoorMap
    {
        public struct Item { public IDoor Door; public Vector3 Pos; public float Height, Width; public bool AlongX, Grille; /** nobody lifts the steel of the front doors by hand */ public bool Fast; }
        readonly List<Item> items = new(); IWorld of; public IReadOnlyList<Item> Items => items;
        public void Refresh(bool force = false)
        {
            var w = G.World; if (w == null) { items.Clear(); of = null; return; } if (!force && of == w && items.Count > 0) return; of = w; items.Clear(); if (w.Doors == null) return;
            foreach (var d in w.Doors) { if (d == null) continue; var i = new Item { Door = d, Pos = d.Position, Height = 2.4f, Width = 1.2f }; if (G.Layout != null && G.Layout.Doors.TryGetValue(d.Id, out var def)) { i.Pos = def.Pos; i.Height = def.H; i.Width = def.W; i.AlongX = def.AlongX; i.Fast = def.Exterior; } i.Grille = d.Kind == "shutter"; items.Add(i); }
        }
        /// <summary>The first door on the segment from a to b that is not open enough: a leaf that has not swung out of the way, a grille that hangs lower than somebody so tall.</summary>
        public IDoor Blocking(Vector3 a, Vector3 b, float tall, out bool fast)
        {
            for (int k = 0; k < items.Count; k++) { var i = items[k]; if (!Crosses(i, a, b) || (i.Grille ? i.Door.Headroom >= Mathf.Min(tall, i.Height * .96f) : i.Door.Openness >= .8f)) continue; fast = i.Grille ? i.Fast || !i.Door.Passable : i.Door.Locked && !i.Door.IsOpen; return i.Door; } fast = false; return null;
        }
        static bool Crosses(in Item i, Vector3 a, Vector3 b)
        {
            if (Mathf.Abs(i.Pos.y - a.y) > 1.6f) return false; float pa = i.AlongX ? a.z - i.Pos.z : a.x - i.Pos.x, pb = i.AlongX ? b.z - i.Pos.z : b.x - i.Pos.x; if (pa > 0 == pb > 0 && Mathf.Abs(pb) > .05f) return false;
            float t = Mathf.Abs(pa - pb) < 1e-4f ? 0 : pa / (pa - pb), along = i.AlongX ? Mathf.Lerp(a.x, b.x, t) - i.Pos.x : Mathf.Lerp(a.z, b.z, t) - i.Pos.z; return Mathf.Abs(along) < i.Width * .5f + .25f;
        }
        /// <summary>A figure here would fill a door that one person fits through.</summary>
        public bool InFrame(Vector3 p) { for (int k = 0; k < items.Count; k++) if (Spacing.InFrame(items[k].Pos, items[k].Width, items[k].AlongX, p)) return true; return false; }
        public bool FrameAt(Vector3 p, out Item door) { for (int k = 0; k < items.Count; k++) if (Spacing.InFrame(items[k].Pos, items[k].Width, items[k].AlongX, p)) { door = items[k]; return true; } door = default; return false; }
        /// <summary>Clear height of the lowest opening within reach, for a body that has to bow.</summary>
        public float Lintel(Vector3 p, float reach)
        {
            float h = 9f; for (int k = 0; k < items.Count; k++) { var i = items[k]; if (Mathf.Abs(i.Pos.y - p.y) > 1.2f) continue; float d = Qx.FlatDist(i.Pos, p); if (d < reach + i.Width * .5f && Mathf.Abs(i.AlongX ? i.Pos.z - p.z : i.Pos.x - p.x) < reach) h = Mathf.Min(h, i.Grille && i.Door.Passable ? Mathf.Min(i.Height, i.Door.Headroom) : i.Height); } return h;
        }
    }

    /// <summary>Path following shared by Peeky and by people: repaths at a pace the frame rate does not change, opens doors on the way.</summary>
    sealed class Walker
    {
        public readonly PathRunner Run = new(); readonly List<Vector3> corners = new(32); Vector3 goal; float repath, waiting; IDoor door; public bool Unreachable { get; private set; } public IDoor WaitingAt => waiting > 0 ? door : null; public float Length { get; private set; }
        public void Place(Vector3 p, float yaw) { Run.Place(p, yaw); goal = p; repath = 0; waiting = 0; door = null; Unreachable = false; }
        public void Halt() { if (Run.HasPath) Run.Stop(); goal = Run.Pos; repath = 0; waiting = 0; door = null; }
        /// <summary>Asks how to treat a closed door: seconds to wait before it opens, and how long the opening takes. Negative = leave it.</summary>
        public Func<IDoor, (float wait, float open)> AtDoor; /** how high a grille has to hang for him; the player ducks under one metre, he lifts it */ public float Tall = 1.9f;
        public bool Tick(float dt, Vector3 target, float speed, float stopAt, DoorMap doors, bool faceMotion = true)
        {
            repath -= dt; bool moved = (target - goal).sqrMagnitude > .16f; if (moved) Unreachable = false; // another place, another way
            if (repath <= 0 || moved && repath < .2f) { repath = .35f; goal = target; if (Env.Path(Run.Pos, target, corners)) { Unreachable = false; Length = Env.Length(Run.Pos, corners); Run.SetPath(corners); } else { Unreachable = true; Run.Stop(); } }
            if (waiting > 0) { waiting -= dt; if (door != null && door.Openness > .75f) waiting = 0; Run.Tick(dt, 0, 0, faceMotion); return false; }
            if (doors != null && Run.HasPath && speed > .05f)
            {
                var d = Run.NextCorner - Run.Pos; var ahead = Run.Pos + Vector3.ClampMagnitude(d, Mathf.Max(1.35f, Run.Speed * .32f)); var hit = doors.Blocking(Run.Pos, ahead, Tall, out bool fast);
                if (hit != null)
                {
                    if (fast) { Unreachable = true; Run.Stop(); return true; }
                    sinceOpen += dt; if (hit != door || !opening && hit.Openness < .05f && sinceOpen > openTime + .6f) { door = hit; var (w, o) = AtDoor?.Invoke(hit) ?? (.45f, 1.2f); if (w < 0) { Unreachable = true; Run.Stop(); return true; } waiting = w; openTime = o; opening = true; Run.Tick(dt, 0, 0, faceMotion); return false; }
                    if (opening) { opening = false; sinceOpen = 0; if (hit.Kind == "shutter") hit.OpenBy(Tall, openTime + .6f); else hit.Open(openTime); } // a grille goes up in his hands, and one hears it
                    Run.Tick(dt, Mathf.Min(speed, .15f), 0, faceMotion); return false;      // the leaf is still swinging
                }
                if (door != null) { door = null; opening = false; }
            }
            return Run.Tick(dt, speed, stopAt, faceMotion);
        }
        bool opening; float openTime, sinceOpen;
    }
}
