using UnityEngine;
namespace OneWatching
{
    /// <summary>One hiding place from the layout. Not a component: there is nothing to see, only somewhere to be.</summary>
    sealed class HideSpot : IInteractable
    {
        readonly PlayerController player; public readonly Layout.Anchor Anchor; readonly string prompt; string text;
        public HideSpot(Layout.Anchor a, PlayerController p) { Anchor = a; player = p; prompt = "ui_player_hide_" + (a.Kind ?? "any"); Focus = a.Pos + Vector3.up * (a.Kind == "ballpit" || a.Kind == "crate" ? 0.7f : 1.15f) + a.Forward * 0.25f; }
        public float EyeHeight => Anchor.Eye > 0f ? Anchor.Eye : Anchor.Kind switch { "ballpit" => 0.62f, "crate" => 0.82f, "castle" => 0.95f, "fridge" => 1.25f, "stall" => 1.55f, _ => 1.5f };
        public string Id => Anchor.Id; public string Prompt => text ??= G.Lines == null ? "" : G.Lines.Has(prompt) ? G.Lines.Get(prompt).Text : G.Lines.Has("ui_player_hide_any") ? G.Lines.Get("ui_player_hide_any").Text : ""; public float HoldSeconds => 0f; public bool Enabled => player.MayHide && HidePlaces.IsFree(Id) && !HidePlaces.Marked(Id); public Vector3 Focus { get; } public float Range => 1.9f; public void OnInteract() => player.HideIn(Id);
    }
}
