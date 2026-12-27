using System.Collections.Generic;
using UnityEngine;
namespace OneWatching
{
    /// <summary>Which room's light falls on something that moves. Every renderer carries the number of a room to the shaders: the rooms in the order of the plan, after them the bedroom and the street. Whoever moves has to say where he is, or he wears the light of the first room all night.</summary>
    public static class RoomLight
    {
        static Layout of; static readonly Dictionary<string, int> index = new(); static float front;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Reset() { of = null; index.Clear(); }
        /** the bedroom stands far away from the mall */ public const float BedroomFrom = 150f;
        /// <summary>-1: in a wall, or nowhere. Then he keeps the light he had.</summary>
        public static int At(Layout l, Vector3 p)
        {
            if (l == null) return -1; if (of != l) { of = l; index.Clear(); foreach (var r in l.Rooms.Values) index[r.Id] = Mathf.Min(RoomMask.Size - 1, index.Count); front = l.Rooms.TryGetValue("entrance", out var e) ? e.XZ.yMin : float.MinValue; }
            if (p.x > BedroomFrom) return l.Rooms.Count; var id = l.RoomAt(p + Vector3.up * .3f); return id != null ? index[id] : p.z < front - .05f ? l.Rooms.Count + 1 : -1;
        }
        public static int At(Vector3 p) => At(G.Layout, p);
        public static void Set(Renderer r, int zone) { if (zone < 0) return; if (r is SkinnedMeshRenderer s) s.SetShaderUserValue((uint)zone); else if (r is MeshRenderer m) m.SetShaderUserValue((uint)zone); }
    }
}
