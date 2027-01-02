using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;
namespace OneWatching.World
{
    /// <summary>Vacuums, wind-up toys and the glass. None of them is an enemy; all of them make noise.</summary>
    sealed class HazardSystem : IHazards
    {
        sealed class Vac { public VacuumBrain Brain; public Transform T; public int Loop; public string Id; public bool Extra; }
        sealed class Toy { public Transform T, Key; public Vector3 Home; public float Phase, Yaw; public int Loop; public bool Was, Extra; /** it runs, but it is somebody's: never destroyed, and gone from here when he picks it up */ public Transform Own; public float Speed = .13f; }
        readonly MallScene mall; readonly List<Vac> vacs = new(); readonly List<Toy> toys = new(); readonly ToyChain chain = new(); readonly GlassFloor glass; readonly Func<Vector3, Vector3, float, float> clear; Vector3 lastFeet; float noise, speed; int loops; bool vacOn, toysOn; int serial; readonly List<(Toy t, float at)> winding = new();
        const int Solid = 1 << Lay.World | 1 << Lay.Prop | 1 << Lay.Player | 1 << Lay.Enemy; const int MaxLoops = 5;
        public HazardSystem(MallScene m, Transform root)
        {
            mall = m; glass = new GlassFloor(m, root); clear = (p, d, max) => Physics.Raycast(p + Vector3.up * .07f, d, out var h, max, Solid, QueryTriggerInteraction.Ignore) ? h.distance : max;
            chain.Started += i => { var t = toys[i]; if (loops < MaxLoops && G.Audio != null) { t.Loop = G.Audio.Loop("toy_windup_loop_" + (i % 3 + 1), t.T, .8f, 14); loops++; } else G.Audio?.Sfx("toy_rattle", t.T.position, .5f); };
            chain.Alarm += p => { if (chain.Count > 8) G.Audio?.Sfx("applause_small", p, .9f); Ev.ToyAlarm?.Invoke(p); };
        }

        // ------------------------------------------------------------------ vacuums
        public void Vacuums(bool on)
        {
            if (on == vacOn) return; vacOn = on; if (!on) { for (int i = vacs.Count - 1; i >= 0; i--) if (!vacs[i].Extra) Remove(i); return; } if (!mall.Layout.Has("volt_vacuums")) return; var a = mall.Layout.Get("volt_vacuums"); var right = Vector3.Cross(Vector3.up, a.Forward);
            for (int i = 0; i < 4; i++) Launch(a.Pos + right * ((i - 1.5f) * .9f) - a.Forward * (.4f + i % 2 * .5f), a.Yaw + 180 + (i - 1.5f) * 28, false);
        }
        public void SpawnVacuum(string anchor) { if (!mall.Layout.Has(anchor)) { Sh.Once($"no anchor '{anchor}' for a vacuum"); return; } var a = mall.Layout.Get(anchor); Launch(a.Pos, a.Yaw, true); }
        void Launch(Vector3 p, float yaw, bool extra) { var id = "vacuum_" + ++serial; var g = WorldBuilder.Figure(mall, "vacuum", p, yaw); g.name = id; mall.Props[id] = g; var c = g.AddComponent<BoxCollider>(); c.center = Vector3.up * .05f; c.size = new Vector3(.34f, .1f, .34f); var body = g.AddComponent<Rigidbody>(); body.isKinematic = true; vacs.Add(new Vac { Brain = new VacuumBrain(p, yaw, serial * 31), T = g.transform, Id = id, Extra = extra, Loop = G.Audio?.Loop("vacuum_loop", g.transform, .55f, 14) ?? 0 }); G.Audio?.Sfx("vacuum_chirp", p, .6f); }
        void Remove(int i) { var v = vacs[i]; G.Audio?.StopLoop(v.Loop, .4f); mall.Props.Remove(v.Id); if (v.T) Object.Destroy(v.T.gameObject); vacs.RemoveAt(i); }

        // ------------------------------------------------------------------ toys
        public void Toys(bool on) => Toys(on, null);
        public void Toys(bool on, Func<Vector3, bool> where)
        {
            if (on == toysOn) return; toysOn = on; if (!on) { ClearToys(); return; } int room = mall.Rooms.Index("toy_kingdom"); if (room < 0) return; var r = mall.Rooms[room]; var area = Rect.MinMaxRect(r.XZ.xMin + .5f, r.XZ.yMin + .5f, r.XZ.xMax - .5f, r.XZ.yMax - .5f);
            int count = (G.Game?.Difficulty ?? Difficulty.Creator) switch { Difficulty.Viewer => 28, Difficulty.Lost => 54, _ => 40 };
            foreach (var p in Scatter.Floor(area, r.Y, count, .95f, p => FreeFloor(p) && (where == null || where(p)), 0614)) AddToy(p, false);
        }
        bool FreeFloor(Vector3 p)
        {
            foreach (var d in mall.Layout.Doors.Values) if ((d.Pos - p).sqrMagnitude < 2.6f) return false; if (G.Player?.Transform && (G.Player.Transform.position - p).sqrMagnitude < 4) return false;
            foreach (var s in mall.Solids) { if (s.Walkable) continue; if (p.y + .4f < s.Center.y - s.Size.y / 2 || p.y > s.Center.y + s.Size.y / 2) continue; var q = Quaternion.Inverse(s.Rot) * (p - s.Center); if (Mathf.Abs(q.x) < s.Size.x / 2 + .15f && Mathf.Abs(q.z) < s.Size.z / 2 + .15f) return false; } return true;
        }
        Toy AddToy(Vector3 p, bool extra) { int i = toys.Count; float yaw = i * 137.5f % 360; var g = WorldBuilder.Figure(mall, i % 3 == 1 ? "windup_duck" : "windup_robot", p, yaw); Transform key = null; foreach (var t in g.GetComponentsInChildren<Transform>(true)) if (t.name.StartsWith("key", StringComparison.Ordinal)) key = t; var toy = new Toy { T = g.transform, Key = key, Home = p, Yaw = yaw, Phase = i * .7f, Extra = extra }; toys.Add(toy); chain.Add(p); return toy; }
        void ClearToys() { foreach (var t in toys) { if (t.Loop != 0) G.Audio?.StopLoop(t.Loop, .3f); if (t.T && t.Own == null) Object.Destroy(t.T.gameObject); } toys.Clear(); chain.Clear(); winding.Clear(); loops = 0; }
        public float NextToy(Vector3 feet) => chain.Next(feet);
        /// <summary>The batteries run down: the row nearest to him first, or the one furthest off, it does not matter to him. What still runs stays.</summary>
        public int TireToys(Vector3 at, int row = 8)
        {
            Vector3 last = at; int n = 0; for (; n < row; n++) { int i = chain.Nearest(at); if (i < 0) break; chain.Kill(i); last = chain[i].Pos; } if (n > 0) G.Audio?.Sfx("toy_rundown", last, .45f, .8f); return chain.Awake;
        }
        void Take(Toy t) { if (t.Loop != 0) { G.Audio?.StopLoop(t.Loop, .1f); t.Loop = 0; loops--; } t.T = null; t.Was = false; }
        public void WindToy(Vector3 pos, GameObject what)
        {
            if (Physics.Raycast(pos + Vector3.up * .5f, Vector3.down, out var h, 8, 1 << Lay.World, QueryTriggerInteraction.Ignore)) pos = h.point; Toy t; if (what) { foreach (var o in toys) if (o.T == what.transform) Take(o); what.transform.position = pos; t = new Toy { T = what.transform, Own = what.transform.parent ? what.transform.parent : what.transform, Home = pos, Yaw = what.transform.eulerAngles.y, Extra = true, Speed = .55f }; toys.Add(t); chain.Add(pos); } else t = AddToy(pos, true); G.Audio?.Sfx("toy_wind", pos, .7f); winding.Add((t, Time.time + .7f));
        }

        // ------------------------------------------------------------------ glass
        public void CrackGlassFloor(float amount, Vector3? from = null) => glass.Crack(amount, from); public void ShatterGlassFloor() => glass.Shatter(); public void GlassIsGone() => glass.Shatter(true); public float GlassCrack => glass.Amount; public bool GlassBroken => glass.Broken;

        public void Tick(float dt)
        {
            glass.Tick(dt); if (dt <= 0) return; var p = G.Player; var feet = p?.Transform ? p.Transform.position : Vector3.one * 9999; float v = (feet - lastFeet).magnitude / dt; speed = v > 12 ? 0 : Mathf.Lerp(speed, v, 1 - Mathf.Exp(-dt * 12)); lastFeet = feet; bool low = p != null && p.IsCrouching;
            for (int i = 0; i < vacs.Count; i++)
            {
                var c = vacs[i]; if (!c.T) continue; float left = Mathf.Min(dt, .4f); while (left > 0) { float s = Mathf.Min(left, .05f); left -= s; c.Brain.Tick(s, clear); if (c.Brain.Bumped) { G.Audio?.Sfx("vacuum_bump", c.Brain.Pos, .5f); G.Enemies?.MakeNoise(c.Brain.Pos, .12f, "vacuum"); } } c.T.SetPositionAndRotation(c.Brain.Pos, Quaternion.Euler(0, c.Brain.Heading, 0));
                if (p != null && !p.Dead && p.HidingIn == null && c.Brain.Trips(feet, speed, low)) { p.Shake(.3f, .35f); p.NudgeView(UnityEngine.Random.Range(-9f, 9f), 16, .3f); G.Game?.AddPanic(8); G.Audio?.Sfx("vacuum_chirp", c.Brain.Pos, .8f); G.Audio?.Sfx("toy_blocks", c.Brain.Pos, .4f); G.Enemies?.MakeNoise(feet, .6f, "player"); Ev.VacuumHit?.Invoke(c.Brain.Pos); }
            }
            if (toys.Count == 0) return; for (int i = winding.Count - 1; i >= 0; i--) if (Time.time >= winding[i].at) { int k = toys.IndexOf(winding[i].t); winding.RemoveAt(i); if (k >= 0) chain.Trigger(k, true); }
            if (p != null && !p.Dead) chain.StepOn(feet, speed, low ? .55f : 1); chain.Tick(dt);
            for (int i = 0; i < toys.Count; i++)
            {
                var t = toys[i]; if (!t.T) continue; if (t.Own != null && (t.T.parent != t.Own && t.T != t.Own || !t.T.gameObject.activeInHierarchy)) { Take(t); continue; } bool run = chain[i].Running; if (!run) { if (t.Was) { t.Was = false; if (t.Loop != 0) { G.Audio?.StopLoop(t.Loop, .2f); t.Loop = 0; loops--; G.Audio?.Sfx("toy_rundown", t.T.position, .5f); } t.T.rotation = Quaternion.Euler(0, t.Yaw, 0); } continue; }
                // Waddles on the spot, a little forward, and loses heart towards the end.
                t.Was = true; float power = Mathf.Clamp01(chain[i].Left / 2.5f); t.Phase += dt * 13 * Mathf.Lerp(.35f, 1, power); t.Yaw += Mathf.Sin(t.Phase * .23f) * 50 * dt; var f = Quaternion.Euler(0, t.Yaw, 0) * Vector3.forward; var at = t.T.position; at.y = t.Home.y; if (power > .2f && clear(at, f, .2f) >= .2f) at += f * (t.Speed * power * dt); else t.Yaw += 160 * dt;
                t.T.SetPositionAndRotation(at + Vector3.up * (Mathf.Abs(Mathf.Sin(t.Phase)) * .012f), Quaternion.Euler(0, t.Yaw, Mathf.Sin(t.Phase) * 9 * power)); if (t.Key) t.Key.Rotate(0, 0, -300 * power * dt, Space.Self); chain.Move(i, at);
            }
            if (chain.Running > 0 && (noise -= dt) <= 0 && G.Authority) { noise = .8f; Vector3 sum = default; int n = 0; for (int i = 0; i < toys.Count; i++) if (chain[i].Running && toys[i].T) { sum += toys[i].T.position; n++; } if (n > 0) G.Enemies?.MakeNoise(sum / n, Mathf.Min(1, .35f + n * .05f), "toy"); }
        }
        public void Reset() { for (int i = vacs.Count - 1; i >= 0; i--) Remove(i); vacOn = toysOn = false; ClearToys(); glass.Reset(); }
    }
}
