using UnityEngine;
namespace OneWatching.World
{
    /// <summary>Switches rooms off that no camera can see. Works on the renderers only, so nothing is ever unloaded or late.</summary>
    sealed class Culler
    {
        readonly MallScene mall; ulong shown = ulong.MaxValue, before; public ulong Seen => shown; readonly int entrance;
        public Culler(MallScene m) { mall = m; entrance = m.Rooms.Index("entrance"); }
        /// <param name="room">where the view starts; below 0 = where the camera stands. A mirror image starts behind the wall.</param>
        public ulong Mask(Camera c, int room = -1)
        {
            var eye = c.transform.position; if (eye.x > 150) return 1ul << mall.BedZone; if (room < 0) room = mall.Rooms.Index(mall.Layout.RoomAt(eye)); ulong v = mall.Rooms.Visible(room, eye, c.projectionMatrix * c.worldToCameraMatrix); if (entrance < 0 || (v & 1ul << entrance) != 0) v |= 1ul << mall.StreetZone; return v;
        }
        public void Look(Camera c) => Apply(c ? Mask(c) : ulong.MaxValue);
        public void Push(Camera c, int room) { before = shown; Apply(Mask(c, room)); } public void Pop() => Apply(before);
        /// <summary>After something new was added to a room.</summary>
        public void Refresh() { ulong v = shown; shown = ~v; Apply(v); }
        void Apply(ulong v)
        {
            if (v == shown) return; ulong diff = v ^ shown; shown = mall.Seen = v;
            for (int i = 0; i < mall.Renderers.Length; i++) { if ((diff & 1ul << i) == 0) continue; bool off = (v & 1ul << i) == 0; var l = mall.Renderers[i]; for (int k = 0; k < l.Count; k++) if (l[k]) l[k].forceRenderingOff = off; }
            // The moon falls through two storeys: its shafts and the glass floor belong to more than one room.
            foreach (var d in mall.Doors.Values) d.Cull(v); for (int i = 0; i < mall.Loose.Count; i++) mall.Loose[i].Show(); if (mall.AtriumGlass != null && mall.AtriumGlass.Renderer) mall.AtriumGlass.Renderer.forceRenderingOff = (v & mall.GlassRooms) == 0; for (int i = 0; i < mall.Shared.Count; i++) if (mall.Shared[i].r) mall.Shared[i].r.forceRenderingOff = (v & mall.Shared[i].rooms) == 0;
        }
    }
}
