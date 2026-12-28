using System.Collections.Generic;
using UnityEngine;
namespace OneWatching.Coop
{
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
            if ((plan -= dt) <= 0f) { plan = .4f; length = G.World != null && G.World.TryWalk(at, goal, way) && way.Count > 0 ? Length(at) : -1f; } if (length < 0f) return;
            float go = rules.Tick(dt, false, length, work != null, out bool catchUp); if (go <= 0f) return; var to = Along(at, go); if (Seen(me, to)) return; // it is never seen arriving
            var look = goal - to; float y = Mathf.Atan2(look.x, look.z) * Mathf.Rad2Deg; m.Teleport(to, y); m.SetPose(work != null && length - go < .3f ? "reach" : "stand"); yaw = y; plan = 0f; if (!catchUp) G.Audio?.Sfx("mannequin_scrape", to, .7f); // one scrape, one step, never a false one
        }
        float plan, length = -1f;
        static bool Seen(IPlayer me, Vector3 feet) { if (G.Coop?.EyesShut == true) return false; for (int i = 0; i < 3; i++) if (me.Sees(feet + Vector3.up * (.4f + i * .6f), .04f)) return true; return false; }
        float Length(Vector3 from) { float d = 0f; foreach (var p in way) { d += Vector3.Distance(from, p); from = p; } return d; }
        Vector3 Along(Vector3 from, float d) { foreach (var p in way) { float s = Vector3.Distance(from, p); if (s >= d) return Vector3.Lerp(from, p, d / s); d -= s; from = p; } return from; }
    }
}
