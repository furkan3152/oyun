using System.Collections.Generic;
using UnityEngine;
namespace OneWatching.Coop
{
    /// <summary>A figure that only stands there has filled the one gap he has to go through. Whoever pushes against it for some time squeezes past, and behind him it is solid again.</summary>
    public sealed class Squeeze
    {
        public const float After = 3.5f, Clear = 1.1f; readonly Collider[] near = new Collider[12]; Collider mine, its; Vector3 was; float pushed;
        public void Tick(float dt, IPlayer me, bool wants)
        {
            if (me == null || !me.Transform) return; var at = me.Transform.position;
            if (its) { if (Flat(at, its.transform.position) > Clear || !its.enabled) { if (mine) Physics.IgnoreCollision(mine, its, false); its = null; } return; }
            if (me.Dead || Flat(at, was) > 1f) { was = at; pushed = 0f; return; } if (!wants) { pushed = Mathf.Max(0f, pushed - dt); return; } if ((pushed += dt) < After) return; pushed = 0f; was = at;
            if (!mine && !me.Transform.TryGetComponent(out mine)) return; int n = Physics.OverlapCapsuleNonAlloc(at + Vector3.up * .4f, at + Vector3.up * 1.4f, .6f, near, ~0, QueryTriggerInteraction.Ignore); float best = 9f;
            for (int i = 0; i < n; i++) { var c = near[i]; string name = c ? c.name : ""; if (!name.StartsWith("Mannequin ", System.StringComparison.Ordinal) || G.Enemies?.Mannequin(name.Substring(10)) is not { } m || m.State == MannequinState.Hunting && m.Lethal) continue; float d = Flat(at, c.transform.position); if (d < best) { best = d; its = c; } }
            if (!its) return; Physics.IgnoreCollision(mine, its, true); G.Audio?.Sfx("cloth_move", its.transform.position + Vector3.up, .7f);
        }
        static float Flat(Vector3 a, Vector3 b) { a.y = b.y = 0f; return Vector3.Distance(a, b); }
    }

    /// <summary>Somebody has dropped out: a figure stands where he stood, comes along and does his half (16, 1.7.1). It means one thing only: your friend is not here. It has no eyes, no breath, never squeezes, never speaks.</summary>
    public sealed class StandIn
    {
        public const string Id = "stand_in"; readonly StandRules rules = new(); readonly List<Vector3> way = new(24); IMannequin m; Vector3 spawn; float yaw; string pose = "idle"; bool wanted; float retry;
        public Transform Transform => m != null && m.Transform ? m.Transform : null; public bool Wanted => wanted;
        public void Begin(Vector3 at, float yawAt, bool crouches) { wanted = true; spawn = at; yaw = yawAt; pose = crouches ? "copy_crouch" : "stand"; Make(); }
        void Make() { var e = G.Enemies; if (e == null) return; m = e.Mannequin(Id) ?? e.SpawnMannequin(Id, spawn, yaw, pose, Side.Role == 0 ? -2 : -1); if (m == null) return; m.State = MannequinState.Prop; m.Lethal = false; }
        public void End() { wanted = false; m = null; G.Enemies?.Despawn(Id); }
        /// <summary>After a new beat everything is cleared away; it comes back where it was, as soon as nobody would see that.</summary>
        public void Tick(float dt, IPlayer me, Vector3? work)
        {
            if (!wanted || me == null || !me.Transform) return; if (Transform == null) { m = null; if ((retry -= dt) > 0f || Seen(me, spawn)) return; retry = .5f; Make(); return; }
            var at = Transform.position; spawn = at; var goal = work ?? me.Transform.position; bool seen = Seen(me, at); if (seen) { rules.Tick(dt, true, 0f, work != null, out _); return; }
            if ((plan -= dt) <= 0f) { plan = .4f; length = G.World != null && G.World.TryWalk(at, goal, way) && way.Count > 0 ? Length(at) : -1f; } if (length >= 0f) lost = 0f; else { /* the work is where no floor of the plan leads, out on the boards: after a while it simply stands there, and nobody saw it come */ if (work is not { } there) { lost = 0f; return; } if (Physics.Raycast(there + Vector3.up * .3f, Vector3.down, out var floor, 2.5f, ~0, QueryTriggerInteraction.Ignore)) there = floor.point; if (Flat(at, there) < .15f) return; if ((lost += dt) < NoWay || Seen(me, there)) return; lost = 0f; var turn = me.Transform.position - there; m.Teleport(there, yaw = Mathf.Atan2(turn.x, turn.z) * Mathf.Rad2Deg); m.SetPose("reach"); return; }
            float go = rules.Tick(dt, false, length, work != null, out bool catchUp); if (go <= 0f) return; var to = Along(at, go); if (Seen(me, to)) return; // it is never seen arriving
            var look = goal - to; float y = Mathf.Atan2(look.x, look.z) * Mathf.Rad2Deg; m.Teleport(to, y); m.SetPose(work != null && length - go < .3f ? "reach" : "stand"); yaw = y; plan = 0f; if (!catchUp) G.Audio?.Sfx("mannequin_scrape", to, .7f); // one scrape, one step, never a false one
        }
        const float NoWay = 4f; float plan, length = -1f, lost; static float Flat(Vector3 a, Vector3 b) { a.y = b.y = 0f; return Vector3.Distance(a, b); }
        static bool Seen(IPlayer me, Vector3 feet) { if (G.Coop?.EyesShut == true) return false; for (int i = 0; i < 3; i++) if (me.Sees(feet + Vector3.up * (.4f + i * .6f), .04f)) return true; return false; }
        float Length(Vector3 from) { float d = 0f; foreach (var p in way) { d += Vector3.Distance(from, p); from = p; } return d; }
        Vector3 Along(Vector3 from, float d) { foreach (var p in way) { float s = Vector3.Distance(from, p); if (s >= d) return Vector3.Lerp(from, p, d / s); d -= s; from = p; } return from; }
    }
}
