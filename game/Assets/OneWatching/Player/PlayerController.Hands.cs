// OWNER IN THIS WAVE: area "hiding" alone (docs/tech/architecture.md). Area "tasks": do not write here, use IPlayer.Held/Hold and Ev.ThingChanged. Hiding removes this line when done.
using System.Collections.Generic;
using UnityEngine;
using OneWatching.PlayerLogic;
namespace OneWatching
{
    // what is in the hands: carrying, dropping, throwing
    public sealed partial class PlayerController
    {
        GameObject carried; bool carryTwoHands; ICarryable carryInfo; float throwHeld; readonly List<PropHome> homes = new();
        public GameObject Carried => carried;
        public void Carry(GameObject prop)
        {
            if (prop == null || prop == carried) return; if (carried != null) Drop();
            carried = prop; carryInfo = prop.GetComponentInChildren<ICarryable>(); var b = RoughBounds(prop); carryTwoHands = carryInfo != null ? carryInfo.TwoHands : Mathf.Max(b.size.x, Mathf.Max(b.size.y, b.size.z)) > 0.32f;
            PropHome h = null; foreach (var x in homes) if (x.Prop == prop) h = x; if (h == null) homes.Add(h = new PropHome(prop)); h.Pick(carryTwoHands, arms, danny, view == ViewMode.First);
            carryInfo?.OnCarried(true); G.Audio?.Sfx("cloth_move", prop.transform.position, 0.7f); Ev.CarryChanged?.Invoke(prop); throwHeld = 0f;
        }
        static Bounds RoughBounds(GameObject g) { var b = new Bounds(g.transform.position, Vector3.zero); bool any = false; foreach (var r in g.GetComponentsInChildren<Renderer>()) { if (any) b.Encapsulate(r.bounds); else { b = r.bounds; any = true; } } return b; }
        PropHome Home(GameObject p) { foreach (var h in homes) if (h.Prop == p) return h; return null; }
        public void Drop()
        {
            if (carried == null) { carried = null; return; } var h = Home(carried); Vector3 f = Quaternion.Euler(0f, bodyYaw, 0f) * Vector3.forward, p = body.position + Vector3.up * 0.8f; float d = Physics.SphereCast(p, 0.15f, f, out var hit, 0.65f, Phys.Walls, QueryTriggerInteraction.Ignore) ? hit.distance : 0.65f; p += f * d; p.y = Phys.FloorY(p, 0.1f, 2.5f, body.position.y);
            var was = carried; carried = null; carryInfo?.OnCarried(false); carryInfo = null; h?.Put(p, bodyYaw); G.Audio?.Sfx("toy_blocks", p, 0.35f); Noise(0.1f); Ev.CarryChanged?.Invoke(null); if (was == null) homes.Remove(h);
        }
        public void Throw()
        {
            if (carried == null) return; var h = Home(carried); if (h == null) { Drop(); return; } float noiseOnHit = carryInfo != null ? carryInfo.ImpactNoise : 0.55f; carried = null; carryInfo?.OnCarried(false); carryInfo = null;
            Vector3 dir = (cam.transform.forward + Vector3.up * 0.22f).normalized, from = body.position + Vector3.up * (eyeHeight - 0.15f) + Quaternion.Euler(0f, yaw, 0f) * Vector3.right * 0.18f; if (Physics.Raycast(from, dir, 0.4f, Phys.Walls)) { h.Put(body.position, bodyYaw); return; }
            h.Fly(from + dir * 0.3f, dir * 8.2f + new Vector3(vel.x, 0f, vel.z) * 0.6f, noiseOnHit); G.Audio?.Sfx("cloth_move", from, 0.6f); reachT = 0.25f; reachAt = from + dir * 1.2f; Ev.CarryChanged?.Invoke(null);
        }
        void TickCarry(bool can, float dt)
        {
            if (carried == null) { if (!ReferenceEquals(carried, null)) { carried = null; carryInfo = null; Ev.CarryChanged?.Invoke(null); } throwHeld = 0f; return; }
            Home(carried)?.Hold(view == ViewMode.First, arms, danny, dt);
            if (!can) { throwHeld = 0f; return; } bool mayThrow = carryInfo == null ? !carryTwoHands : carryInfo.Throwable;
            if (GameInput.Held(GameAction.Throw)) throwHeld += dt; else if (throwHeld > 0f) { if (throwHeld > 0.28f && mayThrow) Throw(); else Drop(); throwHeld = 0f; }
        }
        void TickHomes(float dt) { for (int i = homes.Count - 1; i >= 0; i--) { var h = homes[i]; if (h.Prop == null) { homes.RemoveAt(i); continue; } if (h.Prop != carried && h.Tick(this, dt)) homes.RemoveAt(i); } }
        /// <summary>After a death everything that lies about is where it came from.</summary>
        void ReturnHomes() { foreach (var h in homes) if (h.Prop != null && h.Prop != carried) h.Return(); homes.RemoveAll(h => h.Prop != carried || h.Prop == null); }
    }
}
