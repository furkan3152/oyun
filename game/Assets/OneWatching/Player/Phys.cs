using UnityEngine;
using OneWatching.PlayerLogic;
namespace OneWatching
{
    /// <summary>Layers and the few physics questions the player asks. No allocation.</summary>
    static class Phys
    {
        public const int World = 8, Player = 9, Enemy = 10, Interactable = 11, Prop = 12, Trigger = 13, SightBlock = 14, CameraHolder = 15, FirstPerson = 16, /** how he looks to mirrors and to the cameras of the house while the player looks out of his eyes */ OtherEyes = 17;
        /** What a light with a shadow asks for: everything that moves (bit 0) and the building, whose merged shadow meshes have a layer of their own. */ public const int Shadows = 1 | 1 << 7;
        public const int Solid = 1 << World | 1 << SightBlock | 1 << Prop, Walls = 1 << World | 1 << SightBlock;
        public static bool Sight(Vector3 a, Vector3 b) => G.World != null ? G.World.CanSee(a, b) : !Physics.Linecast(a, b, 1 << SightBlock, QueryTriggerInteraction.Ignore);
        public static void SetLayer(Transform t, int layer) { t.gameObject.layer = layer; for (int i = 0; i < t.childCount; i++) SetLayer(t.GetChild(i), layer); }
        /// <summary>Floor under a point, or the fallback height.</summary>
        public static float FloorY(Vector3 p, float up, float down, float fallback) => Physics.Raycast(p + Vector3.up * up, Vector3.down, out var h, up + down, Solid, QueryTriggerInteraction.Ignore) ? h.point.y : fallback;
    }

    /// <summary>Wall probe for the unseen operator. Starts a little behind the origin so a point touching a wall still finds it.</summary>
    sealed class OperatorEyes : IOperatorEyes
    {
        public float Clear(Vector3 from, Vector3 dir, float distance, float radius)
        {
            if (distance <= 0f) return 0f;
            float d = distance; if (Physics.SphereCast(from, radius, dir, out var h, distance, Phys.Walls, QueryTriggerInteraction.Ignore)) d = h.distance;
            // A ball that already touches a wall does not report that wall. A thin ray always does.
            if (Physics.Raycast(from, dir, out h, distance + radius, Phys.Walls, QueryTriggerInteraction.Ignore)) d = Mathf.Min(d, Mathf.Max(0f, h.distance - radius));
            return d;
        }
    }
}
