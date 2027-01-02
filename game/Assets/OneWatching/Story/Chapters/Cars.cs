using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
namespace OneWatching
{
    /// <summary>A part of a model that turns about an axis of that model, however its file nests it.</summary>
    readonly struct Hinge
    {
        readonly Transform t, root; readonly Quaternion rest; readonly Vector3 axis; public bool Is => t;
        public Hinge(Transform root, string name, Vector3 axis) { this.root = root; this.axis = axis; t = Part(root, name); rest = t ? Quaternion.Inverse(root.rotation) * t.rotation : Quaternion.identity; }
        public void To(float degrees) { if (t) t.rotation = root.rotation * Quaternion.AngleAxis(degrees, axis) * rest; }
        public static Transform Part(Transform root, string name) { if (root) foreach (var x in root.GetComponentsInChildren<Transform>(true)) if (x != root && x.name == name) return x; return null; }
    }

    /// <summary>The lamps of a car as one sees them: glass that is dead until there is current on it. What they throw on the wall is a lamp of lighting.json.</summary>
    sealed class CarLenses
    {
        static readonly int Emission = Shader.PropertyToID("_EmissionColor"), Layer = Shader.PropertyToID("_EmissionLayer"); static readonly Color warm = new(1f, 0.74f, 0.48f), red = new(1f, 0.05f, 0.025f), amber = new(1f, 0.36f, 0.03f);
        readonly List<Material> head, tail, beacon; readonly List<(Renderer of, Material[] plain)> before = new(); float h = -1f, r = -1f, a = -1f;
        public CarLenses(StoryContext c, Transform car) { head = Own(car, "lamp_head"); tail = Own(car, "lamp_tail"); beacon = Own(car, "beacon"); Head(0f); Tail(0f); Beacon(0f); c.OnLeave(() => { foreach (var (of, plain) in before) if (of) of.sharedMaterials = plain; foreach (var l in new[] { head, tail, beacon }) foreach (var m in l) if (m) UnityEngine.Object.Destroy(m); }); }
        // Only the glass and the reflector behind it. The rest of the part is chrome and stays that.
        List<Material> Own(Transform car, string part)
        {
            var l = new List<Material>(); var t = Hinge.Part(car, part); if (!t) return l;
            foreach (var x in t.GetComponentsInChildren<Renderer>(true)) { var ms = x.sharedMaterials; var plain = (Material[])ms.Clone(); bool any = false; for (int i = 0; i < ms.Length; i++) { var m = ms[i]; if (!m || !m.HasProperty(Emission) || !(m.name.Contains("lamp") || m.name.Contains("lens") || m.name.Contains("reflector"))) continue; ms[i] = m = new Material(m) { name = m.name }; if (m.HasProperty(Layer)) m.SetFloat(Layer, 2f); l.Add(m); any = true; } if (any) { before.Add((x, plain)); x.sharedMaterials = ms; } } return l;
        }
        static void Burn(List<Material> l, Color c, float k) { c *= k; c.a = 1f; foreach (var m in l) if (m) m.SetColor(Emission, c); }
        public void Head(float k) { if (Mathf.Abs(k - h) > 0.002f) Burn(head, warm, (h = k) * 11f); } public void Tail(float k) { if (Mathf.Abs(k - r) > 0.002f) Burn(tail, red, (r = k) * 5f); } public void Beacon(float k) { if (Mathf.Abs(k - a) > 0.002f) Burn(beacon, amber, (a = k) * 9f); }
    }

    /// <summary>A car on the forecourt: what one hears of it, its body, its lamps, and whoever sits in it. Without a model it is what it used to be: a sound and two lights.</summary>
    sealed class RoadCar
    {
        /// <summary>Metres of the model: x to its right, y up, z ahead.</summary>
        sealed class Make { public Vector3 Lamp, Seat, Glass, Beacon; public float Sweep, Door, Back; public string BackPart; public bool Rolls; }
        static readonly Dictionary<string, Make> makes = new()
        {
            ["car_mom"] = new Make { Lamp = new(0.5f, 0.61f, 1.965f), Seat = new(0.335f, 0.5f, 0.12f), Glass = new(0f, 0.816f, 0.578f), Sweep = 95f, Door = 62f, BackPart = "boot", Back = 78f },
            ["truck"] = new Make { Lamp = new(0.722f, 0.815f, 2.695f), Seat = new(0.4f, 0.77f, -0.1f), Glass = new(0f, 0.661f, 0.75f), Sweep = 80f, Door = 60f, BackPart = "tailgate", Back = -90f, Beacon = new(-0.26f, 1.85f, 0.08f), Rolls = true },
        };
        const float Stroke = 1.5f /* there and back, as wipers_loop has it */, Turns = 0.75f /* a second; slow enough for everybody */, PerMetre = 155f;

        readonly StoryContext c; readonly Transform at, car; readonly Make make; readonly CarLenses lens; readonly Hinge door, back, beacon; readonly Hinge[] wipers, wheels; readonly List<(Transform who, Vector3 seat, Light[] own)> riders = new(); ILamp left, right, amber;
        int loop = -1; float volume, pitch, wiped = -1f, turned, rolled, dip, dipping, pushed, brake, doorAt, backAt; bool flashes; Vector3 lampsAt; Quaternion lampsTo;
        /** 0..1: its lamps burn without lighting anything, where a wall is in between */ public float Lit; /** the middle of it, on the ground */ public Transform At => at; public bool Real => car; public GameObject Body => car ? car.gameObject : null;

        /// <param name="lamps">the two lamps of lighting.json that are its head lamps, left one first. They go where it goes</param>
        public RoadCar(StoryContext c, string type, Vector3 where, Vector3 nose, string lamps = null)
        {
            this.c = c; nose = Vector3.ProjectOnPlane(nose, Vector3.up); var way = Quaternion.LookRotation(nose.sqrMagnitude > 1e-4f ? nose : Vector3.forward); at = c.S.Point("car", where, way); wipers = wheels = Array.Empty<Hinge>();
            if (!makes.TryGetValue(type, out make)) return; var g = Kit.Thing(c, type, where, way.eulerAngles.y, "story_" + type); if (!g) return; car = g.transform; foreach (var o in g.GetComponentsInChildren<NavMeshObstacle>(true)) o.enabled = false;
            int zone = RoomLight.At(where); foreach (var r in g.GetComponentsInChildren<Renderer>(true)) RoomLight.Set(r, zone); // outside is a room of its own, and the shop does not know that
            lens = new CarLenses(c, car); door = new Hinge(car, "door_l", Vector3.up); back = new Hinge(car, make.BackPart, Vector3.right); beacon = new Hinge(car, "beacon", Vector3.up); wipers = new[] { new Hinge(car, "wiper_l", make.Glass), new Hinge(car, "wiper_r", make.Glass) };
            if (make.Rolls) wheels = new[] { new Hinge(car, "wheel_fl", Vector3.right), new Hinge(car, "wheel_fr", Vector3.right), new Hinge(car, "wheel_rl", Vector3.right), new Hinge(car, "wheel_rr", Vector3.right) };
            var two = (lamps ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries); if (two.Length == 2) { left = G.World?.Lamp(two[0]); right = G.World?.Lamp(two[1]); } Settle(0f); c.Beside(async b => { while (car) { Settle(b.Dt); await b.Frame(); } });
        }
        /// <summary>A point of the car: so far to its right, so far ahead of its middle, so high.</summary>
        public Vector3 Place(float side, float ahead, float up = 0f) => at.position + at.right * side + at.forward * ahead + Vector3.up * up;

        // everything that hangs on it goes where it goes
        void Settle(float dt)
        {
            if (!car || !at) return; dt = Mathf.Min(dt, 0.033f); dipping += ((pushed - dip) * 89f - dipping * 5.6f) * dt; dip += dipping * dt; car.SetPositionAndRotation(at.position, at.rotation * Quaternion.Euler(dip, 0f, 0f));
            door.To(doorAt * make.Door); back.To(backAt * make.Back); foreach (var w in wheels) w.To(rolled * PerMetre % 360f); if (wiped >= 0f) { wiped += dt; float a = (0.5f - 0.5f * Mathf.Cos(wiped / Stroke * 2f * Mathf.PI)) * make.Sweep; foreach (var w in wipers) w.To(a); }
            float k = Mathf.Max(Lit, Share(left)); lens.Head(Mathf.Max(k, Share(right))); lens.Tail(Mathf.Max(brake, k > 0.01f ? 0.3f : 0f)); if (at.position != lampsAt || car.rotation != lampsTo) { lampsAt = at.position; lampsTo = car.rotation; Aim(left, -1f); Aim(right, 1f); } if (flashes) Flash(dt);
            foreach (var (who, seat, _) in riders) if (who) { who.rotation = car.rotation; var hip = Kit.Bone(who, HumanBodyBones.Hips); who.position = car.TransformPoint(seat) + Vector3.up * 0.1f - (hip ? hip.position - who.position : Vector3.up * 0.56f); }
        }
        static float Share(ILamp l) => l != null && l.On ? l.Intensity : 0f; void Aim(ILamp l, float side) { if (l == null) return; var p = make.Lamp; p.x *= side; l.Position = car.TransformPoint(p); l.Turn(car.forward + Vector3.up * 0.01f); }
        // The amber light goes round and passes everybody once in a turn. Who has asked for calm sees it burn.
        void Flash(float dt)
        {
            bool calm = G.Settings?.On(Cfg.ReduceFlicker) ?? false; turned = Mathf.Repeat(turned + dt * Turns * 360f, 360f); beacon.To(calm ? 0f : turned); var eye = G.Player?.Cam ? G.Player.Cam.transform.position : at.position + at.forward; var to = Vector3.ProjectOnPlane(eye - at.position, Vector3.up).normalized; float hit = calm ? 0.45f : Mathf.Pow(Mathf.Max(0f, Vector3.Dot(at.rotation * Quaternion.Euler(0f, turned, 0f) * Vector3.forward, to)), 5f);
            lens.Beacon(0.12f + 0.88f * hit); if (amber != null) { amber.Position = car.TransformPoint(make.Beacon + Vector3.up * 0.12f); amber.Intensity = 0.05f + 0.75f * hit; }
        }

        // ---- what one does with it
        public void Run(string want, float volume, float pitch) { this.volume = volume; this.pitch = pitch; if (loop < 0) loop = c.Loop(Kit.Sound(want, "generator_loop"), at, volume, 46f); G.Audio?.LoopParam(loop, volume, pitch); }
        /// <summary>Drives to a point while the engine gets nearer.</summary>
        /// <param name="bends">two points that pull the way towards them; it leaves towards the first and arrives from the second. None: straight on</param>
        /// <param name="leaves">it starts slowly and is fast in the end, instead of the other way round</param>
        public async Awaitable Drive(StoryContext b, Vector3 to, float seconds, float loud, float high, Vector3[] bends = null, bool leaves = false, bool backwards = false)
        {
            Vector3 from = at.position, p1 = bends != null ? bends[0] : Vector3.Lerp(from, to, 0.33f), p2 = bends != null ? bends[1] : Vector3.Lerp(from, to, 0.67f); Vector3 On(float u) { float w = 1f - u; return from * (w * w * w) + p1 * (3f * w * w * u) + p2 * (3f * w * u * u) + to * (u * u * u); }
            // the same speed on every part of the way, however it bends
            const int n = 40; var far = new float[n + 1]; for (int i = 1; i <= n; i++) far[i] = far[i - 1] + Vector3.Distance(On((i - 1f) / n), On((float)i / n)); float Where(float way) { int i = 1; while (i < n && far[i] < way) i++; return (i - 1 + Mathf.InverseLerp(far[i - 1], far[i], way)) / n; }
            void Go(float way) { float u = Where(way); var p = On(u); var d = Vector3.ProjectOnPlane(On(Mathf.Min(1f, u + 0.01f)) - On(Mathf.Max(0f, u - 0.01f)), Vector3.up); rolled += Vector3.Distance(at.position, p) * (backwards ? -1f : 1f); at.position = p; if (bends != null && d.sqrMagnitude > 1e-6f) at.rotation = Quaternion.LookRotation(backwards ? -d : d); }
            float v = volume, q = pitch; for (float t = 0f; t < seconds; t += b.Dt) { float k = t / seconds; Go(far[n] * (leaves ? k * k : 1f - (1f - k) * (1f - k))); bool stops = !leaves && k > 0.3f; brake = stops ? 1f : 0f; pushed = stops ? Mathf.Clamp(far[n] / (seconds * seconds) * 0.2f, 0.1f, 0.9f) : leaves ? -0.3f : 0f; G.Audio?.LoopParam(loop, Mathf.Lerp(v, loud, k), Mathf.Lerp(q, high, Mathf.Sin(k * Mathf.PI))); await b.Frame(); }
            Go(far[n]); pushed = 0f; volume = loud; G.Audio?.LoopParam(loop, loud, pitch); if (leaves) return; await b.Wait(0.5f); brake = 0f;
        }
        public async Awaitable Off(StoryContext b, float seconds) { for (float t = 0f; t < seconds; t += b.Dt) { float k = 1f - t / seconds; G.Audio?.LoopParam(loop, volume * k, pitch * Mathf.Lerp(0.7f, 1f, k)); await b.Frame(); } G.Audio?.StopLoop(loop, 0.05f); loop = -1; }
        /// <summary>The driver's door. Somebody who is in a hurry leaves it open.</summary>
        public async Awaitable Door(StoryContext b, bool open, float seconds = 0.6f) { float a = doorAt, to = open ? 1f : 0f; for (float t = 0f; t < seconds; t += b.Dt) { float k = t / seconds; doorAt = Mathf.Lerp(a, to, open ? 1f - (1f - k) * (1f - k) : k * k); await b.Frame(); } doorAt = to; }
        /// <summary>Boot or tailgate.</summary>
        public async Awaitable Back(StoryContext b, bool open, float seconds = 0.8f) { float a = backAt, to = open ? 1f : 0f; for (float t = 0f; t < seconds; t += b.Dt) { backAt = Mathf.Lerp(a, to, Mathf.SmoothStep(0f, 1f, t / seconds)); await b.Frame(); } backAt = to; }
        /// <summary>At once, for a scene that begins when it stands there already.</summary>
        public void Stands(bool door, bool back) { doorAt = door ? 1f : 0f; backAt = back ? 1f : 0f; Settle(0f); }
        public void Wipe(bool on) { if (on == wiped >= 0f) return; wiped = on ? 0f : -1f; if (!on) foreach (var w in wipers) w.To(0f); }
        /// <summary>The amber light on its roof, if it has one.</summary>
        public void Flash(bool on)
        {
            if (!beacon.Is || flashes == on) return; flashes = on; if (!on) { lens.Beacon(0f); G.World?.RemoveLamp("car_beacon"); amber = null; return; }
            amber = G.World?.AddLamp("car_beacon", car.TransformPoint(make.Beacon + Vector3.up * 0.12f), Vector3.down, new Color(1f, 0.6f, 0.2f), 0.05f, 13f); c.OnLeave(() => { if (amber != null) G.World?.RemoveLamp("car_beacon"); });
        }
        /// <summary>From now on he sits in it and goes where it goes. Seat 0: the driver, 1: beside the driver.</summary>
        public void Sit(ICharacter who, int seat = 0) { if (who?.Transform && Sit(who.Transform, seat)) Kit.Act(who, "sit_drive", "sit_idle", 0f); }
        public bool Sit(Transform who, int seat) { if (!car || !who) return false; Out(who); var s = make.Seat; if (seat == 0) s.x = -s.x; var own = Array.FindAll(who.GetComponentsInChildren<Light>(true), l => l.enabled); foreach (var l in own) l.enabled = false; riders.Add((who, s, own)); return true; } // his flashlight is off in here
        public void Out(Transform who) { int i = riders.FindIndex(x => x.who == who); if (i < 0) return; foreach (var l in riders[i].own) if (l) l.enabled = true; riders.RemoveAt(i); }
        /// <summary>Where one stands who gets in or out on that side, clear of the open door.</summary>
        public Vector3 Beside(int seat) => Place((seat == 0 ? -1f : 1f) * (make?.Seat.x + 0.95f ?? 1.3f), make?.Seat.z - 0.2f ?? 0f); /** round the open door */ public Vector3 PastDoor => Place(-(make?.Seat.x + 1.75f ?? 2f), 0.75f); /** at the tail, a little to the left */ public Vector3 Behind => Place(-0.35f, make != null && make.Rolls ? -3.3f : -2.45f);
    }
}
