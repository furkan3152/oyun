using UnityEngine;
namespace OneWatching
{
    /// <summary>One hiding place from the layout. Not a component: there is nothing to see, only somewhere to be.</summary>
    sealed class HideSpot : IInteractable
    {
        readonly PlayerController player; public readonly Layout.Anchor Anchor; readonly string prompt, plain; string text;
        public HideSpot(Layout.Anchor a, PlayerController p)
        {
            Anchor = a; player = p; prompt = "ui_player_hide_" + (a.Kind ?? "any"); plain = "ui_player_hide_" + (a.Family ?? HideKinds.Family(a.Kind) ?? "any");
            // low places are looked at low: a bed, a row of seats, a carton
            float y = a.Eye != 0f ? Mathf.Clamp(a.Eye * .8f, .35f, 1.15f) : a.Kind == "ballpit" || a.Kind == "crate" ? 0.7f : 1.15f; Focus = a.Pos + Vector3.up * (a.Eye < 0f || a.Eye > 1.7f ? Mathf.Clamp(a.Eye, .15f, 1.5f) : y) + a.Forward * 0.25f;
        }
        public float EyeHeight => Anchor.Eye != 0f ? Anchor.Eye : Anchor.Kind switch { "ballpit" => 0.62f, "crate" => 0.82f, "castle" => 0.95f, "fridge" => 1.25f, "stall" => 1.55f, _ => 1.5f };
        public string Id => Anchor.Id; public string Prompt => text ??= Words.First(prompt, plain, "ui_player_hide_any"); public float HoldSeconds => 0f; public bool Enabled => player.MayHide && HidePlaces.IsFree(Id) && !HidePlaces.Marked(Id); public Vector3 Focus { get; } public float Range => 1.9f; public void OnInteract() => player.Hide(Anchor, EyeHeight, true);
    }

    static class Words
    {
        /// <summary>The text of the first of these lines that exists.</summary>
        public static string First(params string[] ids) { if (G.Lines != null) foreach (var id in ids) if (id != null && G.Lines.Has(id)) return G.Lines.Get(id).Text; return G.Lines != null ? "" : null; }
    }
}
