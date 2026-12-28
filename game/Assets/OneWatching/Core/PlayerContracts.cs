// Small shared pieces around the player: things that can be used, filmed or carried.
using System;
using System.Collections.Generic;
using UnityEngine;
namespace OneWatching
{
    /// <summary>Things that can be used without a collider on the Interactable layer (story prompts, hide spots). Colliders are found by the player itself.</summary>
    public static class Interactables
    {
        static readonly List<IInteractable> all = new(); public static IReadOnlyList<IInteractable> All => all;
        public static void Add(IInteractable i) { if (i != null && !all.Contains(i)) all.Add(i); } public static void Remove(IInteractable i) => all.Remove(i);
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Reset() => all.Clear();
    }

    /// <summary>Something worth filming at night (beat sheet 9.5). The player module times the clip and pays the reward, once per run.</summary>
    public class FilmSpot
    {
        public string Id; public Func<Vector3> Position; public Transform Target; public int PeakLive = 1000, Views = 40000; public float Range = 14f, HalfAngle = 20f, Seconds = 5f; public bool Counts = true; /** where one has to stand for it, if it is not simply near by */ public Vector3? From;
        public Vector3 Point => Target ? Target.position : Position != null ? Position() : Vector3.zero; public bool Alive => Target || Position != null;
    }
    public static class FilmSpots
    {
        /// <summary>Whether the camera sees this from here. The shelf something stands in does not hide it: the sight box of a shelf is one solid block, with everything that is on it inside.</summary>
        public static bool Shows(Vector3 eye, Vector3 at) => !Physics.Linecast(eye, at, out var hit, 1 << 14, QueryTriggerInteraction.Ignore) || (hit.collider.ClosestPoint(at) - at).sqrMagnitude < 1e-6f;
        static readonly List<FilmSpot> all = new(); public static IReadOnlyList<FilmSpot> All => all;
        public static void Add(FilmSpot s) { Remove(s.Id); all.Add(s); } public static void Remove(string id) { for (int i = all.Count - 1; i >= 0; i--) if (all[i].Id == id) all.RemoveAt(i); } public static void Clear() => all.Clear();
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Reset() => all.Clear();
    }

    /// <summary>What [Interact] does with the thing in the hand while nothing else is in focus: chalk marks, the map unfolds. One use for every type or id of layout.json; the last one set counts. Stays until Remove.</summary>
    public static class HandUses
    {
        public sealed class Use { public string Key; /** a line id, shown while the use is possible; null: he finds out */ public string Prompt; public Func<bool> When; public Action Do; public bool Possible => When == null || When(); }
        static readonly Dictionary<string, Use> all = new(StringComparer.Ordinal);
        /// <param name="typeOrId">"chalk", or "gary_torch" for this one thing only</param><param name="when">null: always</param>
        public static void Set(string typeOrId, Action use, Func<bool> when = null, string prompt = null) => all[typeOrId] = new Use { Key = typeOrId, Do = use, When = when, Prompt = prompt }; public static void Remove(string typeOrId) => all.Remove(typeOrId); public static bool Has(string typeOrId) => all.ContainsKey(typeOrId);
        /// <summary>The use of a thing right now, or null.</summary>
        public static Use Of(string id, string type) => id != null && all.TryGetValue(id, out var u) && u.Possible || type != null && all.TryGetValue(type, out u) && u.Possible ? u : null;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] public static void Clear() => all.Clear();
    }

    /// <summary>Drops of diesel on the floor, in the order in which they fell. Written by the player while he carries the can; gone with a new run.</summary>
    public static class FuelTrail
    {
        static readonly List<Vector3> drops = new(); public static IReadOnlyList<Vector3> Drops => drops; public static Action Changed;
        public static void Show(IReadOnlyList<Vector3> all) { drops.Clear(); drops.AddRange(all); Changed?.Invoke(); } public static void Clear() { if (drops.Count == 0) return; drops.Clear(); Changed?.Invoke(); }
        /// <summary>The drop nearest to a point within so many metres, or null: what he follows, and what a beam finds.</summary>
        public static Vector3? Near(Vector3 p, float within) { Vector3? best = null; float d = within * within; foreach (var x in drops) if ((x - p).sqrMagnitude < d) { d = (x - p).sqrMagnitude; best = x; } return best; }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Reset() { drops.Clear(); Changed = null; }
    }

    /// <summary>Where he has put a tick of chalk. A chapter asks whether the crate, the door or the figure there has one: ChalkMarks.Near(point, 1f) != null. Gone with a new run.</summary>
    public static class ChalkMarks
    {
        public const int Most = 60; static readonly List<(Vector3 pos, Vector3 normal)> marks = new(); public static IReadOnlyList<(Vector3 pos, Vector3 normal)> All => marks; public static Action<Vector3> Made;
        public static void Add(Vector3 p, Vector3 normal) { if (marks.Count >= Most) marks.RemoveAt(0); marks.Add((p, normal)); Made?.Invoke(p); } public static void Clear() => marks.Clear();
        public static Vector3? Near(Vector3 p, float within) { Vector3? best = null; float d = within * within; foreach (var m in marks) if ((m.pos - p).sqrMagnitude < d) { d = (m.pos - p).sqrMagnitude; best = m.pos; } return best; }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Reset() { marks.Clear(); Made = null; }
    }

    /// <summary>Optional, on a prop that can be carried. Without it any prop can be carried and returns to where it was picked up when lost.</summary>
    public interface ICarryable { bool TwoHands { get; } bool Throwable { get; } /** loudness 0..1 when it lands */ float ImpactNoise { get; } void OnCarried(bool carried); }
}
