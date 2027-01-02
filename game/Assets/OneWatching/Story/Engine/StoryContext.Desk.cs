using System;
using System.Collections.Generic;
using UnityEngine;
namespace OneWatching
{
    // Danny's desk, seen by the webcam: nobody walks here, things are picked with the pointer or by stepping left and right.
    public sealed partial class StoryContext
    {
        /// <summary>Lets the player use these things until "until" is true. The prompt names the one that is picked out.</summary>
        public async Awaitable Desk(IReadOnlyList<StorySpot> things, Func<bool> until)
        {
            TouchOffers.DeskPoints = true; using var g = Goal("press", "Interact"); int at = -1; bool stepped = false; Vector2? last = GameInput.Pointer; string shown = null;
            try
            {
                while (!until())
                {
                    var cam = G.Player?.Cam; var ptr = GameInput.Pointer; float x = GameInput.Move.x;
                    if (at >= 0 && !things[at].Enabled) at = -1;
                    bool missed = false; if (GameInput.UsingTouch) { if (ptr == null || last == null) last = new Vector2(-999f, -999f); } else if (last == null) last = ptr; // a finger comes down on what it means; the mouse: it was hidden until now: where it shows up is not a choice
                    if (ptr is Vector2 m && cam && (m - last.Value).sqrMagnitude > 4f)
                    {
                        last = m; int best = -1; float bd = Screen.height * 0.16f; bd *= bd;
                        for (int i = 0; i < things.Count; i++) { if (!things[i].Enabled) continue; Vector3 s = cam.WorldToScreenPoint(things[i].Focus); if (s.z <= 0f) continue; float d = ((Vector2)s - m).sqrMagnitude; if (d < bd) { bd = d; best = i; } }
                        if (best >= 0) at = best; else missed = GameInput.UsingTouch; // a finger beside everything uses nothing
                    }
                    if (Mathf.Abs(x) < 0.3f) stepped = false; else if (!stepped) { stepped = true; at = StepSpot(things, at, x > 0f ? 1 : -1); }
                    if (at < 0) at = StepSpot(things, -1, 1);
                    string p = at >= 0 ? things[at].Prompt : null; if (p != shown) { shown = p; G.UI?.Prompt(string.IsNullOrEmpty(p) ? null : "[" + GameInput.Label(GameAction.Interact) + "] " + p); }
                    if (at >= 0 && !missed && GameInput.Down(GameAction.Interact) && !(G.UI != null && G.UI.PhoneOpen)) { var s = things[at]; GameInput.ClearToggle(GameAction.Interact); s.OnInteract(); Ev.Interacted?.Invoke(s.Id); }
                    await Frame();
                }
            }
            finally { TouchOffers.DeskPoints = false; G.UI?.Prompt(null); }
        }
        static int StepSpot(IReadOnlyList<StorySpot> things, int from, int by) { int n = things.Count; for (int i = 1; i <= n; i++) { int k = ((from < 0 && by < 0 ? 0 : from) + by * i % n + n * 2) % n; if (things[k].Enabled) return k; } return -1; }
    }
}
