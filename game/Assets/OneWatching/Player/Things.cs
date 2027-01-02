using UnityEngine;
using OneWatching.PlayerLogic;
namespace OneWatching
{
    /// <summary>Remembers where a carried thing came from. If it is left behind out of sight, it quietly goes home.</summary>
    sealed class PropHome
    {
        public readonly GameObject Prop; readonly Vector3 pos; readonly Quaternion rot; readonly Transform parent; readonly Collider[] cols; readonly bool[] colOn; readonly int layer; readonly Vector3 centre; Rigidbody body; bool ownBody, wasKinematic; Transform holder; bool two, flying; float alone, airTime, noise; Vector3 last; Grip grip; Seat seat = Seat.Palm; readonly Bounds box; readonly float scale; /** metres from its foot to its top */ public float High => box.size.y * scale; /** id of a thing of the night that was thrown: it stays where it lands */ public string Thing; public string HitSound = "toy_blocks"; /** it fell out of the building */ public bool Lost { get; private set; }
        public PropHome(GameObject p)
        {
            Prop = p; pos = p.transform.position; rot = p.transform.rotation; parent = p.transform.parent; layer = p.layer; cols = p.GetComponentsInChildren<Collider>(); colOn = new bool[cols.Length]; body = p.GetComponent<Rigidbody>(); if (body) wasKinematic = body.isKinematic;
            var r = p.GetComponentInChildren<Renderer>(); centre = r != null ? p.transform.InverseTransformPoint(r.bounds.center) : Vector3.zero; scale = Mathf.Max(.001f, p.transform.lossyScale.x); box = Box(p.transform);
        }
        /// <summary>The thing in its own axes, however it lies.</summary>
        static Bounds Box(Transform t)
        {
            Bounds b = default; bool any = false; foreach (var f in t.GetComponentsInChildren<MeshFilter>(true)) { if (f.sharedMesh == null) continue; var m = f.sharedMesh.bounds; for (int i = 0; i < 8; i++) { var q = t.InverseTransformPoint(f.transform.TransformPoint(m.center + Vector3.Scale(m.extents, new Vector3((i & 1) * 2 - 1, (i & 2) - 1, (i & 4) / 2 - 1)))); if (any) b.Encapsulate(q); else { b = new Bounds(q, Vector3.zero); any = true; } } } return b;
        }
        public void Pick(bool twoHands, Grip how, Seat sits, FpArms arms, DannyBody danny, bool first)
        {
            two = twoHands; grip = how; seat = sits; flying = false; Lost = false; alone = 0f; for (int i = 0; i < cols.Length; i++) if (cols[i]) { colOn[i] = cols[i].enabled || colOn[i]; cols[i].enabled = false; } if (body) { if (!body.isKinematic) { body.linearVelocity = Vector3.zero; body.angularVelocity = Vector3.zero; } body.isKinematic = true; } Attach(first, arms, danny);
        }
        void Attach(bool first, FpArms arms, DannyBody danny)
        {
            holder = first ? (two || !arms.Ready ? arms.Between : arms.PropR) : two || danny.HandR == null ? danny.Between : danny.HandR; Prop.transform.SetParent(holder, true); Phys.SetLayer(Prop.transform, first ? Phys.FirstPerson : Phys.Prop);
        }
        public void Hold(bool first, FpArms arms, DannyBody danny, float dt)
        {
            var want = first ? (two || !arms.Ready ? arms.Between : arms.PropR) : two || danny.HandR == null ? danny.Between : danny.HandR; if (holder != want || (holder != null && Prop.transform.parent != holder)) Attach(first, arms, danny); var t = Prop.transform; float k = Ease.K(0.07f, dt);
            int seen = first ? Phys.FirstPerson : danny.Drawn ? Phys.Prop : Phys.OtherEyes; if (Prop.layer != seen) Phys.SetLayer(t, seen); // by day he is sometimes not in the picture: then nothing hangs in the air where he stands
            // In his own hand before his own eyes the fingers are round it: it lies as they do.
            if (first && want == arms.PropR) { arms.Put(seat, box, scale, out var put, out var turned); t.rotation = Quaternion.Slerp(t.rotation, turned, k); t.position = Vector3.Lerp(t.position, put, k); return; }
            // Held by its middle and kept level with the view, whatever pivot the model came with.
            Quaternion face = G.Player != null && G.Player.Cam != null ? Quaternion.LookRotation(Vector3.Slerp(G.Player.Cam.transform.forward, Vector3.ProjectOnPlane(G.Player.Cam.transform.forward, Vector3.up), 0.6f)) : holder.rotation; t.rotation = Quaternion.Slerp(t.rotation, face * Quaternion.Euler(grip == Grip.Read ? 38f : 0f, 180f, 0f), k); Vector3 c = t.TransformPoint(centre), at = holder.position; if (grip == Grip.Low) at += face * new Vector3(0f, -0.17f, -0.04f); t.position += (at - c) * k;
        }
        void Loose() { Prop.transform.SetParent(parent, true); Phys.SetLayer(Prop.transform, layer == Phys.FirstPerson ? Phys.Prop : layer); for (int i = 0; i < cols.Length; i++) if (cols[i]) cols[i].enabled = colOn[i]; alone = 0f; }
        /// <summary>Out of the hand, at rest, for somebody else to put somewhere.</summary>
        public void Loosen() { if (Prop == null) return; Loose(); Still(); flying = false; }
        void Still() { if (!body) return; if (ownBody) { Object.Destroy(body); body = null; ownBody = false; return; } if (!body.isKinematic) { body.linearVelocity = Vector3.zero; body.angularVelocity = Vector3.zero; } body.isKinematic = wasKinematic; }
        public void Put(Vector3 floor, float yaw) { Loose(); Still(); Prop.transform.SetPositionAndRotation(floor, Quaternion.Euler(0f, yaw + 180f, 0f)); flying = false; }
        public void Fly(Vector3 from, Vector3 velocity, float noiseOnHit)
        {
            Loose(); if (!body) { body = Prop.AddComponent<Rigidbody>(); ownBody = true; body.mass = 0.4f; } foreach (var c in cols) if (c is MeshCollider m && !m.convex) m.convex = true; if (cols.Length == 0 && !Prop.TryGetComponent<SphereCollider>(out _)) { var s = Prop.AddComponent<SphereCollider>(); s.radius = 0.08f; s.center = centre; }
            Prop.transform.position = from; body.isKinematic = false; body.interpolation = RigidbodyInterpolation.Interpolate; body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic; body.linearVelocity = velocity; body.angularVelocity = new Vector3(5f, 2f, -3f); flying = true; airTime = 0f; noise = noiseOnHit; last = velocity;
        }
        /// <summary>True when there is nothing left to remember.</summary>
        public bool Tick(PlayerController p, float dt)
        {
            Vector3 at = Prop.transform.position;
            if (flying && body)
            {
                airTime += dt; Vector3 v = body.linearVelocity; if (noise > 0f && airTime > 0.04f && (v - last - Physics.gravity * dt).magnitude > 2.2f) { G.Audio?.Sfx(HitSound, at, 0.9f); if (G.Enemies != null) G.Enemies.MakeNoise(at, noise, "thrown"); else Ev.Noise?.Invoke(at, noise, "thrown"); noise = noise > 0.3f ? noise * 0.35f : 0f; }
                last = v; if (airTime > 0.6f && body.IsSleeping() || airTime > 8f) { flying = false; body.isKinematic = !ownBody ? wasKinematic : true; }
            }
            bool lost = at.y < -9f || (G.Layout != null && G.Layout.Rooms.Count > 0 && p.Transform.position.x < 150f && Room(at) == null); if (lost) { Lost = true; if (Thing == null) Return(); return true; } if (Thing != null) return !flying;
            bool far = (at - p.Transform.position).sqrMagnitude > 49f; alone = far && !p.Sees(at, 0.1f) ? alone + dt : 0f; if (alone > 20f && !p.Sees(pos, 0.1f)) { Return(); return true; }
            return (at - pos).sqrMagnitude < 0.04f && !flying && far;
        }
        float roomT; string roomNow = ""; string Room(Vector3 at) { roomT -= Time.deltaTime; if (roomT <= 0f) { roomT = 1f; roomNow = G.Layout.RoomAt(at + Vector3.up * 0.2f); } return roomNow; }
        public void Return() { if (Prop == null) return; Loose(); Still(); Prop.transform.SetPositionAndRotation(pos, rot); flying = false; }
    }
}
