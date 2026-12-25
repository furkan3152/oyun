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
        public string Id; public Func<Vector3> Position; public Transform Target; public int PeakLive = 1000, Views = 40000; public float Range = 14f, HalfAngle = 20f, Seconds = 5f; public bool Counts = true;
        public Vector3 Point => Target ? Target.position : Position != null ? Position() : Vector3.zero; public bool Alive => Target || Position != null;
    }
    public static class FilmSpots
    {
        static readonly List<FilmSpot> all = new(); public static IReadOnlyList<FilmSpot> All => all;
        public static void Add(FilmSpot s) { Remove(s.Id); all.Add(s); } public static void Remove(string id) { for (int i = all.Count - 1; i >= 0; i--) if (all[i].Id == id) all.RemoveAt(i); } public static void Clear() => all.Clear();
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Reset() => all.Clear();
    }

    /// <summary>Optional, on a prop that can be carried. Without it any prop can be carried and returns to where it was picked up when lost.</summary>
    public interface ICarryable { bool TwoHands { get; } bool Throwable { get; } /** loudness 0..1 when it lands */ float ImpactNoise { get; } void OnCarried(bool carried); }
}
