using System;
using UnityEngine;
namespace OneWatching
{
    /// <summary>Something the player can use because the story says so. Registered with the player module; needs no collider.</summary>
    public sealed class StorySpot : IInteractable, IDisposable
    {
        public string Id { get; } public Func<string> Text; public float HoldSeconds { get; set; } public float Range { get; set; } = 2.2f; public Func<Vector3> Point; public Func<bool> When; public Action<StorySpot> Used; public int Uses { get; private set; } public bool Once = true; bool gone;
        public StorySpot(string id, Func<Vector3> point, Func<string> text) { Id = id; Point = point; Text = text; }
        public string Prompt => Text != null ? Text() : null; public bool Enabled => !gone && (Uses == 0 || !Once) && (When == null || When()); public Vector3 Focus => Point();
        public void OnInteract() { if (!Enabled) return; Uses++; Used?.Invoke(this); }
        public StorySpot Add() { Interactables.Add(this); return this; }
        public void Dispose() { if (gone) return; gone = true; Interactables.Remove(this); }
    }
}
