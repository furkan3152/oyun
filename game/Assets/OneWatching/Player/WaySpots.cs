using UnityEngine;
namespace OneWatching
{
    /// <summary>One end of a ladder that stands. A folded one is pulled down from above; that prompt comes from the building.</summary>
    sealed class LadderSpot : IInteractable
    {
        readonly PlayerController player; public readonly Layout.Link Link; public readonly bool Top; public readonly Vector3 Foot, Head;
        public LadderSpot(Layout.Link l, bool top, PlayerController p) { Link = l; Top = top; player = p; Id = l.Id + (top ? "_top" : "_foot"); bool aHigh = l.A.y > l.B.y; Foot = aHigh ? l.B : l.A; Head = aHigh ? l.A : l.B; }
        /// <summary>The lowest rung above the foot, and how far before it they are: the ladders this house builds itself, or the one on the wall.</summary>
        public void Rungs(out float first, out float away) { first = .3f; away = .12f; foreach (var p in G.Layout.Props) if (p.Type == "ladder_fixed" && Mathf.Abs(p.Pos.x - Foot.x) < 1f && Mathf.Abs(p.Pos.z - Foot.z) < 1f && Mathf.Abs(p.Pos.y - Foot.y) < 1f) { first = .15f; away = Mathf.Max(Mathf.Abs(p.Pos.x - Foot.x), Mathf.Abs(p.Pos.z - Foot.z)) - .115f; } }
        string text; public string Id { get; } public string Prompt => text ??= Words.First(Top ? "ui_player_ladder_down" : "ui_player_ladder_up"); public float HoldSeconds => 0f; public float Range => 1.9f; public bool NeedsHands => true; public bool Enabled => player.OnFoot && G.World != null && G.World.LadderDown(Link.Id); public Vector3 Focus => Top ? hatch ??= Hatch() : Foot + Vector3.up * 1.2f; public void OnInteract() => player.Climb(this);
        /// <summary>What his hand goes to up there. Where something is built over the opening, it is the lid: whoever looks for the ladder inside it sees only the box.</summary>
        Vector3? hatch; Vector3 Hatch() => Physics.Raycast(Head + Vector3.up * 1.5f, Vector3.down, out var h, 1.25f, Phys.Solid, QueryTriggerInteraction.Ignore) ? h.point + Vector3.up * .06f : Head + Vector3.up * .25f;
    }

    /// <summary>His hand is out. Whoever wants to be led takes it.</summary>
    sealed class HandSpot : IInteractable
    {
        readonly PlayerController player; string text; public HandSpot(PlayerController p) => player = p; public string Id => "peeky_hand"; public string Prompt => text ??= Words.First("ui_player_hand_take"); public float HoldSeconds => 0f; public float Range => 2f;
        public bool Enabled => G.Enemies?.Peeky is { HandOut: true, HandHeld: false, Visible: true } && player.MayClimb; /** asked by everybody who looks round for prompts, also while he is not in the building: then it is nowhere near */ public Vector3 Focus { get { var t = G.Enemies?.Peeky?.Transform; if (!t || !player.Transform) return Vector3.down * 1000f; Vector3 to = player.Transform.position - t.position; to.y = 0f; return t.position + Vector3.up * 1f + to.normalized * .45f; } }
        public void OnInteract() => G.Enemies.Peeky.HoldHand(true);
    }

    /// <summary>A thing of the night where it lies or hangs. Things that bring a prompt of their own are left to it.</summary>
    sealed class ThingSpot : IInteractable
    {
        readonly PlayerController player; readonly Layout.ItemDef def; GameObject seen; bool own; string text; public ThingSpot(Layout.ItemDef d, PlayerController p) { def = d; player = p; Id = d.Id; }
        public string Id { get; } public string Prompt => text ??= Words.First("ui_player_take_" + def.Id, "ui_player_take_" + def.Type, "ui_player_take"); public float HoldSeconds => 0f; public float Range => 1.9f; public Vector3 Focus => seen ? seen.transform.position + Vector3.up * .06f : def.Pos;
        public bool Enabled { get { var t = G.Things; if (t == null || !player.MayTake) return false; var o = t.Object(Id); if (!o || !o.activeInHierarchy || t.Has(Id)) return false; if (o != seen) { seen = o; own = o.GetComponentInChildren<IInteractable>() != null; } return !own; } }
        public void OnInteract() => player.PickUp(Id); Furniture under; /** its own body, a bag as high as a knee, is no wall between it and his hand */ public bool Owns(Collider c) => seen && c.transform.IsChildOf(seen.transform) || (under ??= new Furniture(new Vector3(def.Pos.x, G.Layout.FloorY(def.Storey), def.Pos.z))).Has(c);
    }

    /// <summary>The hook it came from, while he holds it.</summary>
    sealed class HookSpot : IInteractable
    {
        readonly PlayerController player; readonly Layout.ItemDef def; string text; public HookSpot(Layout.ItemDef d, PlayerController p) { def = d; player = p; Id = "hook_" + d.Id; }
        public string Id { get; } public string Prompt => text ??= Words.First("ui_player_hang_" + def.Type, "ui_player_hang"); public float HoldSeconds => 0f; public float Range => 1.9f; public Vector3 Focus => G.Things?.HookPos(def.Id) ?? def.Pos; public bool Enabled => player.Held == def.Id && G.Things != null && player.OnFoot; public void OnInteract() => player.HangBack(def.Id);
    }
}
