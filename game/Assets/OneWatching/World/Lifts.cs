using System;
using System.Collections.Generic;
using UnityEngine;
namespace OneWatching.World
{
    /// <summary>A thing on a wall that answers to a finger: a light button, a call button, one floor of the lift.</summary>
    sealed class WallPoint : IInteractable
    {
        public string Id { get; } public Vector3 Focus { get; } public float Range { get; } public float HoldSeconds { get; } readonly Func<string> prompt; readonly Func<bool> enabled; readonly Action use;
        public WallPoint(string id, Vector3 at, float range, Func<string> prompt, Func<bool> enabled, Action use, float hold = 0) { Id = id; Focus = at; Range = range; this.prompt = prompt; this.enabled = enabled; this.use = use; HoldSeconds = hold; Interactables.Add(this); }
        public string Prompt => prompt(); public bool Enabled => enabled(); public void OnInteract() { use(); Ev.Interacted?.Invoke(Id); } public void Remove() => Interactables.Remove(this);
        public static string Text(string id) => G.Lines != null && G.Lines.Has(id) ? G.Lines.Get(id).Text : "";
        /// <summary>A small plate with a lit button, its face along q.</summary>
        public static GameObject Plate(MallScene m, Vector3 at, Quaternion q, string lit) { var b = new Shell.Builder(); b.Box("mat_steel", at + q * new Vector3(0, 0, .008f), new Vector3(.09f, .12f, .016f), q); b.Box(lit, at + q * new Vector3(0, 0, .022f), new Vector3(.035f, .035f, .012f), q); var g = b.Build("button", m.Static, m.Bank.Shared, false); WorldBuilder.Add(m, g, m.Zone(at + q * Vector3.forward * .3f)); return g; }
    }
    /// <summary>The lift: call buttons, a panel in every cabin, and the ride. The cabins of all storeys stand exactly above each other, so half way up he is simply in the next one.</summary>
    sealed class LiftCar
    {
        readonly MallScene mall; readonly LiftPlan plan; readonly LiftRide ride; readonly List<WallPoint> points = new(); readonly Transform sound; readonly Func<bool> day; readonly Func<bool> black; int loop; public LiftPlan Plan => plan;
        public LiftCar(MallScene m, LiftPlan p, Func<bool> byDay, Func<bool> dark)
        {
            mall = m; plan = p; day = byDay; black = dark; ride = new LiftRide(p); sound = new GameObject("lift").transform; sound.SetParent(m.Moving, false); ride.Opens += h => Doors(h, true); ride.Closes += h => Doors(h, false); ride.Carries += Carry; ride.Starts += h => { StopLoop(); if (p.CabinAt(Feet) == h) G.Player?.Shake(.04f, .3f); sound.position = Middle(h) + Vector3.up; loop = G.Audio?.Loop("lift_move_loop", sound, .8f, 14) ?? 0; }; ride.Arrives += h => { StopLoop(); sound.position = Middle(h) + Vector3.up; if (p.CabinAt(Feet) == h) G.Player?.Shake(.05f, .25f); G.Audio?.Sfx("lift_stop", Middle(h) + Vector3.up, .6f); G.Audio?.Sfx("lift_ding", Middle(h) + Vector3.up * 2, .7f); };
            for (int h = 0; h < p.Halts.Count; h++)
            {
                int halt = h; foreach (var id in p.Halts[h].Doors)
                {
                    if (!m.Layout.Doors.TryGetValue(id, out var d)) continue; var n = d.AlongX ? Vector3.forward : Vector3.right; if (Vector3.Dot(n, d.Pos - Middle(h)) < 0) n = -n; var side = Vector3.Cross(Vector3.up, n); var at = d.Pos + n * (m.Layout.WallThickness / 2 + .01f) + side * (d.W / 2 + .22f) + Vector3.up * 1.15f;
                    WallPoint.Plate(m, at, Quaternion.LookRotation(n), "emi_bulb"); points.Add(new WallPoint(id + "_call", at, 1.8f, () => WallPoint.Text("ui_world_lift_call"), () => Works(halt) && ride.Now != LiftRide.Phase.Open, () => { G.Audio?.Sfx("lift_button", at, .7f); G.Enemies?.MakeNoise(at, .12f, "player"); ride.Call(halt); }));
                }
                // The panel beside the doors, one button above the other as the storeys lie.
                var first = m.Layout.Doors.TryGetValue(p.Halts[h].Doors[0], out var f) ? f : null; if (first == null) continue; var into = Middle(h) - first.Pos; into.y = 0; into = (first.AlongX ? new Vector3(0, 0, into.z) : new Vector3(into.x, 0, 0)).normalized; var along = Vector3.Cross(Vector3.up, into); float half = (first.AlongX ? p.Shaft.width : p.Shaft.height) / 2; var wall = first.Pos + into * .55f + along * Mathf.Min(half - .16f, Solids.CabinHalf - .03f);
                for (int k = 0; k < p.Halts.Count; k++)
                {
                    int to = k; var at = wall + Vector3.up * (1f + .14f * k); WallPoint.Plate(m, at, Quaternion.LookRotation(-along), p.Halts[k].Label.Length > 0 ? "emi_bulb" : "mat_brass"); points.Add(new WallPoint(p.Id + "_" + p.Halts[h].Storey + "_to_" + p.Halts[k].Storey, at, 1.7f, () => Name(to), () => Works(to) && Works(halt) && ride.Now is LiftRide.Phase.Open or LiftRide.Phase.Stands && plan.At == halt && p.CabinAt(Feet) == halt, () => { G.Audio?.Sfx("lift_button", at, .7f); ride.Press(to); }));
                }
            }
        }
        static Vector3 Feet => G.Player?.Transform ? G.Player.Transform.position : Vector3.one * 999; Vector3 Middle(int h) => new(plan.Shaft.center.x, plan.Halts[h].Y, plan.Shaft.center.y);
        string Name(int h) { string l = plan.Halts[h].Label; return l.Length == 0 ? WallPoint.Text("ui_world_lift_blank") : WallPoint.Text("ui_world_lift_floor") + " " + l; }
        // Visitors ride between the shops. The rest of the panel answers to a key by day; at night the plan unlocks its doors when the engine runs.
        bool Works(int h) { if (day() && plan.Halts[h].Storey is not ("G" or "F")) return false; foreach (var id in plan.Halts[h].Doors) if (mall.Doors.TryGetValue(id, out var d) && !d.Locked) return true; return false; }
        void Doors(int h, bool open) { foreach (var id in plan.Halts[h].Doors) if (mall.Doors.TryGetValue(id, out var d) && !d.Locked) { if (open) d.Open(1.2f); else d.Close(1.2f); } }
        bool Shut(int h) { foreach (var id in plan.Halts[h].Doors) if (mall.Doors.TryGetValue(id, out var d) && d.Openness > .02f) return false; return true; }
        // The lamp of the cabin goes out for a moment, and that is all there is to see.
        async void Carry(int from, int to)
        {
            var p = G.Player; if (p?.Transform == null || plan.CabinAt(Feet) != from) return; var up = Vector3.up * (plan.Halts[to].Y - plan.Halts[from].Y); sound.position += up; bool fade = G.UI != null && !black(); var ct = Application.exitCancellationToken;
            try { if (fade) await G.UI.Fade(1, .12f, ct); if (plan.CabinAt(Feet) == from) { var look = p.LookDir; var at = p.Transform.position; p.Teleport(at + up, Mathf.Atan2(look.x, look.z) * Mathf.Rad2Deg); p.LookAt(p.EyePos + look * 4, 0); } if (fade) await G.UI.Fade(0, .25f, ct); } catch (OperationCanceledException) { }
        }
        void StopLoop() { if (loop != 0) G.Audio?.StopLoop(loop, .4f); loop = 0; }
        /// <summary>The story sends the cabin somewhere: it stands there from now on.</summary>
        public void Stand(int halt) { for (int h = 0; h < plan.Halts.Count; h++) if (!Shut(h)) Doors(h, false); Reset(); plan.At = halt; }
        public void Trip(float seconds, int via) => ride.Trip(seconds, via);
        // At night somebody wants it above the top floor.
        int Home { get { if (day()) return -1; int h = plan.Halts.FindIndex(x => x.Label.Length == 0); return h >= 0 && Works(h) ? h : -1; } }
        public void Tick(float dt) { if ((homeIn -= dt) <= 0) { homeIn = 1; ride.Rest = Home; } Move(dt); } float homeIn;
        void Move(float dt) { StepIn(dt); ride.Tick(dt, plan.CabinAt(Feet) == plan.At, Shut(plan.At)); }
        /// <summary>He has pressed a button and still stands in the doors: he takes the one step that everybody takes. Otherwise they would wait for him for ever, and nothing would tell him why.</summary>
        void StepIn(float dt)
        {
            if (ride.Now != LiftRide.Phase.Closing || plan.CabinAt(Feet) != plan.At || Shut(plan.At) || G.Player.Dead || !G.Player.Transform.TryGetComponent<CharacterController>(out var body) || !body.enabled) return;
            foreach (var id in plan.Halts[plan.At].Doors) { if (!mall.Layout.Doors.TryGetValue(id, out var d)) continue; var into = d.AlongX ? Vector3.forward : Vector3.right; if (Vector3.Dot(into, Middle(plan.At) - d.Pos) < 0) into = -into; if (Mathf.Abs(Vector3.Dot(Feet - d.Pos, into)) < .55f) body.Move(into * (.8f * dt)); }
        }
        public void Reset() { StopLoop(); ride.Reset(); }
        public void Dispose() { StopLoop(); foreach (var p in points) p.Remove(); points.Clear(); }
    }

    /// <summary>A ladder between two storeys. Folded it is a hatch in a ceiling; pulled down it stays.</summary>
    sealed class Ladder
    {
        public readonly string Id; public readonly Vector3 Top, Foot; public readonly float Seconds; readonly MallScene mall; readonly Nav nav; readonly GameObject body, hatch, rungs; readonly List<GameObject> packed = new(); readonly WallPoint pull; bool pulled; bool? pending; float look; public bool Down { get; private set; }
        public Ladder(MallScene m, Nav n, Layout.Link k)
        {
            mall = m; nav = n; Id = k.Id; Top = k.A.y > k.B.y ? k.A : k.B; Foot = k.A.y > k.B.y ? k.B : k.A; Seconds = k.Seconds; string low = m.Layout.RoomAt(Foot + Vector3.up * .5f); int lowZone = m.Rooms.Index(low); float ceiling = lowZone >= 0 ? m.Rooms[lowZone].Y + m.Rooms[lowZone].H : Top.y - .6f;
            foreach (var p in m.Layout.Props) if (p.Type == "ladder_fold" && Mathf.Abs(p.Pos.x - Foot.x) < 1 && Mathf.Abs(p.Pos.z - Foot.z) < 1 && p.Pos.y > Foot.y - .5f && p.Pos.y < Top.y && m.Props.TryGetValue(p.Id, out var g)) packed.Add(g);
            var fixedOne = m.Layout.Props.Find(p => p.Type == "ladder_fixed" && Mathf.Abs(p.Pos.x - Foot.x) < 1 && Mathf.Abs(p.Pos.z - Foot.z) < 1 && Mathf.Abs(p.Pos.y - Foot.y) < 1); var side = Solids.LadderSide(m.Layout, Foot, Top); if (fixedOne != null) { var to = fixedOne.Pos - Foot; to.y = 0; if (to.sqrMagnitude > .001f) side = Mathf.Abs(to.x) > Mathf.Abs(to.z) ? new Vector3(Mathf.Sign(to.x), 0, 0) : new Vector3(0, 0, Mathf.Sign(to.z)); }
            float h = ceiling - Foot.y + .1f; var q = Quaternion.LookRotation(side); if (fixedOne == null) { var b = new Shell.Builder(); for (int s = -1; s <= 1; s += 2) b.Box("mat_steel", Foot + q * new Vector3(s * .23f, h / 2, .12f), new Vector3(.03f, h, .06f), q); for (float y = .3f; y < h; y += .3f) b.Box("mat_steel", Foot + q * new Vector3(0, y, .12f), new Vector3(.44f, .03f, .03f), q); body = b.Build(Id, m.Static, m.Bank.Shared); WorldBuilder.Add(m, body, lowZone); }
            // What his hands find: it also tells him which way to look on the rungs.
            rungs = new GameObject(Id + "_rungs") { layer = Lay.World }; rungs.transform.SetParent(m.Moving, false); rungs.transform.SetPositionAndRotation(Foot + side * .12f + Vector3.up * (h / 2), q); rungs.AddComponent<BoxCollider>().size = new Vector3(.5f, h, .06f);
            var f = new Shell.Builder(); f.Box("mat_plastic_black", new Vector3(Foot.x, ceiling - .01f, Foot.z), new Vector3(.8f, .02f, .8f)); f.Box("mat_steel", new Vector3(Top.x, Top.y + .012f, Top.z), new Vector3(.8f, .02f, .8f)); hatch = f.Build(Id + "_hatch", m.Static, m.Bank.Shared, false); WorldBuilder.Add(m, hatch, lowZone);
            // One pull from above. From below nobody reaches it.
            if (m.Layout.Ladders.TryGetValue(Id, out bool folds) && folds) pull = new WallPoint(Id + "_pull", Top + Vector3.up * .15f, 1.9f, () => WallPoint.Text("ui_world_ladder_pull"), () => !Down, () => { Pull(); G.Enemies?.MakeNoise(Top, .5f, "player"); }, 1.2f); Show(!(pull != null));
        }
        void Show(bool down) { Down = down; pending = null; if (body) body.SetActive(down); if (rungs) rungs.SetActive(down); foreach (var g in packed) if (g) g.SetActive(!down); if (down) mall.Folded.Remove(Id); else mall.Folded.Add(Id); mall.Merged?.LookAll(false); nav.Ladder(Id, Solids.Clear(mall.Solids, Foot), Solids.Clear(mall.Solids, Top), Seconds, down); }
        public void Pull() { pulled = true; if (Down) return; Show(true); G.Audio?.Sfx("ladder_down", Foot + Vector3.up * 2); Ev.DoorMoved?.Invoke(Id, "open", Foot); }
        /// <summary>As a beat finds it. What he pulled down himself stays down.</summary>
        public void Want(bool down, bool now) { if (pulled && !down || down == Down) { pending = null; return; } if (now) Show(down); else { pending = down; look = 0; } }
        public void Tick(float dt)
        {
            if (pending is not { } down || (look -= dt) > 0) return; look = .3f; var p = G.Player; if (p?.Transform == null) { Show(down); return; } var b = new Bounds((Top + Foot) / 2, new Vector3(1, Top.y - Foot.y + 1, 1)); var q = b.ClosestPoint(p.Transform.position); if (Unseen.Now(G.Game != null && G.Game.Busy, p.SeesBounds(b), b.Contains(p.Transform.position), (q - p.Transform.position).magnitude)) Show(down);
        }
        public void Reset() { pulled = false; Show(!(pull != null)); } public void Dispose() { pull?.Remove(); }
    }

    /// <summary>The front shutter on its shaft: the height follows the dial.</summary>
    sealed class FrontShutter : IShutter
    {
        readonly WorldDoor door; readonly string id; bool back; public ShutterDial Dial { get; } = new(); public FrontShutter(WorldDoor d, string doorId) { door = d; id = doorId; }
        public float Wind(float turns)
        {
            float n = Dial.Wind(turns); if (n > 0) { door.Hold(Dial.Height); Ev.ShutterTurned?.Invoke(id, Dial.Turns); } if (Dial.RunningBack && !back) { back = true; Ev.ShutterSlipped?.Invoke(id); } return n;
        }
        public void Set(float turns, bool slipsBack, float limit = ShutterDial.Full) { bool moved = Mathf.Abs(turns - Dial.Turns) > 1e-4f; Dial.Set(turns, slipsBack, limit); back = false; door.Hold(Dial.Height); if (moved) Ev.ShutterTurned?.Invoke(id, Dial.Turns); }
        public void Tick(float dt) { if (!back) return; bool end = Dial.Tick(dt); door.Hold(Dial.Height); Ev.ShutterTurned?.Invoke(id, Dial.Turns); if (end || !Dial.RunningBack) { back = false; G.Audio?.Sfx("shutter_stop", door.Position + Vector3.up * .3f, .7f); } }
        public void Reset() { Dial.Set(0, true); back = false; } /** where the dial has it */ public void Stand() => door.Hold(Dial.Height);
    }
}
