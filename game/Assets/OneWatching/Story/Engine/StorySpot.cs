using System;
using UnityEngine;
namespace OneWatching
{
    /// <summary>Something the player can use because the story says so. Registered with the player module; needs no collider.</summary>
    public sealed class StorySpot : IInteractable, IDisposable
    {
        public string Id { get; } public Func<string> Text; public float HoldSeconds { get; set; } /** as far as an arm goes, from the eyes */ public const float Arm = 2.2f; public float Range { get; set; } = Arm; public Func<Vector3> Point; public Func<bool> When; public Action<StorySpot> Used; public int Uses { get; private set; } public bool Once = true; /** work for two hands: no prompt while he carries the can */ public bool NeedsHands { get; set; } bool gone, grip;
        /// <summary>Something he can say or do wherever he stands. Its place is only where he looks, so no wall stands between him and it.</summary>
        public bool Anywhere; /** clapping: a man whose shoulder he looks at goes first */ public bool Yields { get; set; }
        /// <summary>Two machines: only this one of the two sees it. Null: both. Alone, and in a co-op run without a partner, he sees everything.</summary>
        public CoopRole? Only;
        public StorySpot(string id, Func<Vector3> point, Func<string> text) { Id = id; Point = point; Text = text; }
        public string Prompt => Text != null ? Text() : null; public bool Enabled => !gone && (Uses == 0 || !Once) && For(Only, Together, Side.Role) && (When == null || When()); public Vector3 Focus => Point();
        static bool Together => G.Coop != null && G.Coop.Active && !G.Coop.Solo;
        /// <summary>Who sees a prompt that belongs to one of the two.</summary>
        public static bool For(CoopRole? only, bool together, CoopRole me) => only == null || !together || only == me;
        public void OnInteract() { if (!Enabled) return; Uses++; grip = true; Used?.Invoke(this); }
        /// <summary>His hand is still on it: from the press until the key is up, he goes away, or he cannot (hiding, posing, caught). With the setting for held keys one press takes it and the next lets go.</summary>
        public bool Gripped { get { if (!grip) return false; var p = G.Player; grip = !gone && GameInput.Held(GameAction.Interact) && p != null && !p.Dead && !p.Locked && !p.Grabbed && !p.IsPosing && p.HidingIn == null && p.Transform && Reach(p.EyePos, Focus, Range); return grip; } }
        /// <summary>He may turn his head while his hand stays where it is, but not walk off.</summary>
        public static bool Reach(Vector3 eye, Vector3 at, float range) => (eye - at).sqrMagnitude < (range + .6f) * (range + .6f);
        /// <summary>It is taken off him: the work is done.</summary>
        public void LetGo() { if (!grip) return; grip = false; GameInput.ClearToggle(GameAction.Interact); }
        /// <summary>The scooter whose handlebar this is, the desk the microphone stands on. Other furniture and every wall stand in the way of the hand.</summary>
        public bool Owns(Collider c)
        {
            if (Anywhere) return true;
            if (c != asked) { asked = c; var t = c.transform; if (t.parent && t.name == "sight") t = t.parent; furniture = G.World?.Prop(t.name) is { } prop && prop == t.gameObject; }
            return furniture && (c.ClosestPoint(Focus) - Focus).sqrMagnitude < .15f * .15f;
        }
        Collider asked; bool furniture;
        public StorySpot Add() { Interactables.Add(this); return this; }
        public void Dispose() { if (gone) return; gone = true; grip = false; Interactables.Remove(this); }
    }
}
