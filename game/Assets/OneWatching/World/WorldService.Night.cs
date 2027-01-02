using System.Collections.Generic;
using UnityEngine;
namespace OneWatching.World
{
    // How the building stands in every beat: doors and grilles, ladders, the lift, the front shutter, the clock over the street.
    public sealed partial class WorldService
    {
        NightPlan plan; DoorSteps doorSteps; string step; bool stepAfter, fresh = true; readonly Dictionary<string, Ladder> ladders = new(); readonly List<LiftCar> lifts = new(); readonly Dictionary<string, FrontShutter> shutters = new(); StreetClockFace clock;
        /// <summary>The beat the building was last set to, or null.</summary>
        public string Step => step; bool AtNight => plan.Known && step != null && plan.IsNight(step); static bool Black => G.Player?.Transform == null || G.Game != null && G.Game.Busy;
        void BuildNight()
        {
            var l = mall.Layout; plan = new NightPlan(l); doorSteps = new DoorSteps(plan); foreach (var k in l.Links) if (k.Kind == "ladder") ladders[k.Id] = new Ladder(mall, nav, k); else if (k.Kind == "lift") mall.Folded.Add(k.Id); /* nobody but him presses buttons */ foreach (var d in l.Lifts.Values) if (d.Stops.Count > 1) lifts.Add(new LiftCar(mall, new LiftPlan(l, d), () => !AtNight, () => Black));
            foreach (var d in l.Doors.Values) if (mall.Doors.TryGetValue(d.Id, out var door) && door.Front != null) shutters[d.Id] = new FrontShutter(door.Front, d.Id);
            if (plan.Known && mall.Props.TryGetValue("street_clock", out var c)) { l.Circuits.TryGetValue("generator", out var g); clock = new StreetClockFace(mall, c, new StreetClock(plan, "c1.12", g?.Back)); }
        }
        public void SetStep(string beatId, bool after = false)
        {
            if (plan == null || !plan.Known || plan.Index(beatId) < 0) return; bool dark = AtNight, now = fresh || Black; bool first = fresh; fresh = false; step = beatId; stepAfter = after;
            foreach (var d in mall.Layout.Doors.Values)
            {
                if (!mall.Doors.TryGetValue(d.Id, out var door)) continue; bool steel = door.Front != null; var body = steel ? door.Front : door; bool moved = doorSteps.Change(d.Id, body.DoorKind, beatId, after, out var want);
                if (steel && want.Day && AtNight) shutters[d.Id].Stand(); else if (moved) body.Want(want, now); // once the night has begun, only the dial lifts the steel
                if (steel && moved) door.Want(new DoorWant(want.Day, 0, !want.Day, false), now); // the glass behind it: nobody walks out before the last beat, however early he winds
            }
            foreach (var k in ladders.Values) k.Want(!plan.Folded(k.Id, beatId, after), now); if (AtNight && !dark) { foreach (var id in handLamps) handOn[id] = false; } HandLamps(first || now); clock?.Set(beatId);
        }
        public bool LadderDown(string id) => id != null && ladders.TryGetValue(id, out var k) && k.Down;
        public void PullLadder(string id) { if (id != null && ladders.TryGetValue(id, out var k)) k.Pull(); else Sh.Once($"no ladder '{id}'"); }
        public IShutter Shutter(string doorId) => doorId != null && shutters.TryGetValue(mall.Layout.Real(doorId), out var s) ? s : null;
        /// <summary>The cabin of the lift stands on this storey from now on ("C": over the top floor, and nobody sent it there).</summary>
        public void StandLift(string storey, string id = "lift") { foreach (var c in lifts) if (c.Plan.Id == id) { int h = c.Plan.Halts.FindIndex(x => x.Storey == storey); if (h >= 0) c.Stand(h); } }
        /// <summary>The next ride of the player takes so many seconds, and the doors open once at a storey nobody chose.</summary>
        public void LiftTrip(float seconds, string stopAt = null, string id = "lift") { foreach (var c in lifts) if (c.Plan.Id == id) c.Trip(seconds, stopAt == null ? -1 : c.Plan.Halts.FindIndex(x => x.Storey == stopAt)); }
        HideThings hideThings; PlinthDust dust; public GameObject HideThing(string hideId) => hideThings?[hideId];
        void TickNight(float dt) { hideThings?.Tick(); dust?.Tick(dt, G.Game != null && G.Game.Get("plinth_dusted", false), fresh); foreach (var k in ladders.Values) k.Tick(dt); for (int i = 0; i < lifts.Count; i++) lifts[i].Tick(dt); foreach (var s in shutters.Values) s.Tick(dt); clock?.Tick(dt); }
        void ResetNight() { fresh = true; step = null; stepAfter = false; doorSteps.Forget(); foreach (var k in ladders.Values) k.Reset(); foreach (var c in lifts) c.Reset(); foreach (var s in shutters.Values) s.Reset(); clock?.Set(null); }
        void EndNight() { dust?.Dispose(); foreach (var k in ladders.Values) k.Dispose(); foreach (var c in lifts) c.Dispose(); }
    }
    /// <summary>The hands of the street clock. A model brings its own ("hand_hour", "hand_minute"); until then four plain faces.</summary>
    sealed class StreetClockFace
    {
        readonly StreetClock time; readonly List<(Transform t, bool hour, Quaternion rest)> hands = new(); string beat; float since, next;
        public StreetClockFace(MallScene m, GameObject prop, StreetClock c)
        {
            time = c; foreach (var t in prop.GetComponentsInChildren<Transform>(true)) { bool h = t.name.StartsWith("hand_hour"), n = t.name.StartsWith("hand_minute"); if (h || n) hands.Add((t, h, t.localRotation)); } if (hands.Count > 0) return;
            var size = WorldBuilder.SizeOf(m, "street_clock"); if (size == Vector3.zero) size = new Vector3(.95f, 1, .95f); int zone = m.Zone(prop.transform.position + Vector3.up * .2f); for (int side = 0; side < 4; side++)
            {
                var q = prop.transform.rotation * Quaternion.Euler(0, side * 90, 0); var at = prop.transform.position + Vector3.up * (size.y / 2) + q * Vector3.forward * (size.z / 2 + .012f); var b = new Shell.Builder(); b.Box("mat_wood_white", at, new Vector3(size.x * .8f, size.x * .8f, .02f), q); Put(b.Build("face", prop.transform, m.Bank.Shared, false));
                foreach (bool hour in new[] { true, false }) { var pin = new GameObject(hour ? "hand_hour" : "hand_minute").transform; pin.SetPositionAndRotation(at + q * Vector3.forward * (hour ? .016f : .022f), q); pin.SetParent(prop.transform, true); float len = size.x * (hour ? .2f : .32f); var a = new Shell.Builder(); a.Box("mat_plastic_black", new Vector3(0, len / 2 - .03f, 0), new Vector3(hour ? .035f : .022f, len, .004f)); Put(a.Build("hand", pin, m.Bank.Shared, false)); hands.Add((pin, hour, pin.localRotation)); }
            }
            void Put(GameObject g) { if (!g) return; foreach (var r in g.GetComponentsInChildren<Renderer>()) { MaterialBank.SetZone(r, zone); if (zone >= 0) m.Renderers[zone].Add(r); } }
        }
        public void Set(string b) { beat = b; since = 0; next = 0; }
        /// <summary>One minute of play is a minute on the clock; the next beat brings the time of the plan.</summary>
        public void Tick(float dt)
        {
            since += dt; if ((next -= dt) > 0) return; next = 1; if (time.Shows(beat, Mathf.Min(since / 60, 30), out _) is not { } min) min = 18 * 60 + since / 60;
            // Seen from the front the hands turn to the right, which is to the left for the clock itself.
            foreach (var (t, hour, rest) in hands) if (t) t.localRotation = rest * Quaternion.Euler(0, 0, hour ? min * .5f % 360 : min * 6 % 360);
        }
    }
}
