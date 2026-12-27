using System.Collections.Generic;
using UnityEngine;
using OneWatching.PlayerLogic;
namespace OneWatching
{
    /// <summary>One hiding place from the layout. Not a component: there is nothing to see, only somewhere to be.</summary>
    sealed class HideSpot : IInteractable
    {
        readonly PlayerController player; public readonly Layout.Anchor Anchor; readonly string prompt, plain; string text;
        public HideSpot(Layout.Anchor a, PlayerController p)
        {
            Anchor = a; player = p; prompt = "ui_player_hide_" + (a.Kind ?? "any"); plain = "ui_player_hide_" + (a.Family ?? HideKinds.Family(a.Kind) ?? "any");
            focus = HideStyle.FocusOf(a);
        }
        public float EyeHeight => Height(Anchor); internal static float Height(Layout.Anchor a) => a.Eye != 0f ? a.Eye : a.Kind switch { "ballpit" => 0.62f, "crate" => 0.82f, "castle" => 0.95f, "fridge" => 1.25f, "stall" => 1.55f, _ => 1.5f };
        public string Id => Anchor.Id; public string Prompt => text ??= Words.First(prompt, plain, "ui_player_hide_any"); public float HoldSeconds => 0f; public bool Enabled => player.MayHide && HidePlaces.IsFree(Id) && !HidePlaces.Marked(Id); readonly Vector3 focus; Furniture own; public bool Owns(Collider c) => (own ??= new Furniture(Anchor.Pos)).Has(c); public Vector3 Focus => focus + HidePlaces.MovedBy(Id); public float Range => 1.9f; public bool NeedsHands => true; public void OnInteract() => player.Hide(Anchor, EyeHeight, true);
    }

    /// <summary>The counter a thing lies on, the bed a place is under. The last answer is kept: this is asked in every frame in which he stands before it.</summary>
    sealed class Furniture
    {
        readonly HashSet<string> ids; Collider asked; bool own; public Furniture(Vector3 floor) => ids = G.Layout.FurnitureAt(floor);
        public bool Has(Collider c) { if (ids.Count == 0) return false; if (c == asked) return own; asked = c; var t = c.transform; if (t.parent && t.name == "sight") t = t.parent; return own = ids.Contains(t.name); }
    }

    static class Words
    {
        /// <summary>The text of the first of these lines that exists.</summary>
        public static string First(params string[] ids) { if (G.Lines != null) foreach (var id in ids) if (id != null && G.Lines.Has(id)) return G.Lines.Get(id).Text; return G.Lines != null ? "" : null; }
    }
}
