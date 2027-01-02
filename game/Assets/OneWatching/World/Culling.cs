using UnityEngine;
namespace OneWatching.World
{
    /// <summary>Switches rooms off that no camera can see, and takes the far parts of the mall out of the scene altogether. What of a seen room can really be met by a look from where he stands is asked in Merged.From. Works on the renderers only, so nothing is ever unloaded or late.</summary>
    sealed class Culler
    {
        readonly MallScene mall; RoomMask shown = RoomMask.All, before; Vector4[] holes, own; /** where the look of holes and of own starts; null: nobody knows */ Layout.Room stand, stood; Camera eye; public RoomMask Seen => shown; readonly int entrance; readonly Districts far; readonly WakeQueue queue; RoomMask shot; /** renderers switched in one frame, for rooms that nobody looks at yet */ const int Budget = 120;
        public Culler(MallScene m) { mall = m; holes = new Vector4[m.Renderers.Length]; own = new Vector4[m.Renderers.Length]; entrance = m.Rooms.Index("entrance"); far = new Districts(m.Rooms, m.Renderers.Length); queue = new WakeQueue(RoomMask.First(m.Renderers.Length)); }
        /// <param name="room">where the view starts; below 0 = where the camera stands. A mirror image starts behind the wall.</param>
        public RoomMask Mask(Camera c, int room = -1)
        {
            var eye = c.transform.position; stand = null; if (eye.x > 150) { System.Array.Fill(holes, new Vector4(-1, -1, 1, 1)); return RoomMask.Bit(mall.BedZone); } if (room < 0) { room = mall.Rooms.Index(mall.Layout.RoomAt(eye)); if (room >= 0) stand = mall.Rooms[room]; /* not for a mirror: its eye stands where nobody can stand */ else if (AtTheDoors(eye)) room = entrance; } var v = mall.Rooms.Visible(room, eye, c.projectionMatrix * c.worldToCameraMatrix, holes); if (entrance < 0 || v.Has(entrance) || room >= 0 && mall.Rooms[room].Outdoor) v |= RoomMask.Bit(mall.StreetZone); return v;
        }
        /** outside, a few steps in front of the main doors: from there one sees the entrance hall and what lies behind its openings. Without this a camera at the doors (the last scenes, the album) knew no room and drew the whole mall, 4000 to 7000 draws a picture. Further away or higher up the roof comes into view, so there everything stays. */
        bool AtTheDoors(Vector3 eye) { if (entrance < 0) return false; var r = mall.Rooms[entrance]; return eye.x > r.XZ.xMin && eye.x < r.XZ.xMax && eye.z <= r.XZ.yMin && eye.z > r.XZ.yMin - 4f && eye.y > r.Y - .6f && eye.y < r.Y + r.H; }
        /// <param name="at">the room he is in, or -1</param>
        public void Look(Camera c, float dt, int at)
        {
            mall.Merged?.Look(); this.eye = c; Apply(c ? Mask(c) : RoomMask.All); if (c) mall.Merged?.From(stand, c.transform.position); mall.Merged?.Show(shown, c ? holes : null, c); var want = far.Tick(dt, at, shown | shot); shot = RoomMask.None; for (int n = 0; n < Budget && queue.Next(want, shown, mall.Renderers.Length, out int z, out bool wake);) n += Switch(z, wake); mall.Awake = queue.Done;
        }
        int Switch(int zone, bool on) { var l = mall.Renderers[zone]; for (int k = 0; k < l.Count; k++) if (l[k]) l[k].enabled = on; for (int i = 0; i < mall.Loose.Count; i++) if (mall.Loose[i].Zone == zone) mall.Loose[i].Sleep(!on); return l.Count + 1 + (mall.Merged?.Wake(zone, on) ?? 0); }
        // A picture of a security camera is taken in the middle of a frame: its rooms have to be there now, and stay for the next one.
        public void Push(Camera c, int room) { before = shown; stood = stand; (own, holes) = (holes, own); var v = Mask(c, room); shot |= v; Apply(v); mall.Merged?.From(stand, c.transform.position); mall.Merged?.Show(v, holes, c); } public void Pop() { (own, holes) = (holes, own); stand = stood; Apply(before); if (eye) mall.Merged?.From(stand, eye.transform.position); mall.Merged?.Show(before, eye ? holes : null, eye); }
        /// <summary>After something new was added to a room.</summary>
        public void Refresh() { var v = shown; shown = ~v; Apply(v); }
        void Apply(RoomMask v)
        {
            var asleep = v & ~queue.Done; if (asleep.Any) { for (int i = 0; i < mall.Renderers.Length; i++) if (asleep.Has(i) && queue.Take(i)) Switch(i, true); mall.Awake = queue.Done; }
            if (v == shown) return; var diff = v ^ shown; shown = mall.Seen = v;
            for (int i = 0; i < mall.Renderers.Length; i++) { if (!diff.Has(i)) continue; bool off = !v.Has(i); var l = mall.Renderers[i]; for (int k = 0; k < l.Count; k++) if (l[k]) l[k].forceRenderingOff = off; }
            // The moon falls through two storeys: its shafts and the glass floor belong to more than one room.
            foreach (var d in mall.Doors.Values) d.Cull(v); for (int i = 0; i < mall.Loose.Count; i++) mall.Loose[i].Show(); if (mall.AtriumGlass != null && mall.AtriumGlass.Renderer) mall.AtriumGlass.Renderer.forceRenderingOff = !v.Overlaps(mall.GlassRooms); for (int i = 0; i < mall.Shared.Count; i++) if (mall.Shared[i].r) mall.Shared[i].r.forceRenderingOff = !v.Overlaps(mall.Shared[i].rooms);
        }
    }
}
