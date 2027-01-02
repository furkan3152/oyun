using System.Collections.Generic;
using UnityEngine;
namespace OneWatching.World
{
    // Lamps that somebody switches: buttons, the timer, movement lamps, the lamps of the furniture shop, and the hand that puts them out one by one.
    public sealed partial class WorldService
    {
        SwitchBoard board; readonly LampOrder order = new(); readonly Dictionary<string, Lamp> bays = new(); readonly List<string> handLamps = new(); readonly Dictionary<string, bool> handOn = new(); readonly HashSet<string> handRooms = new(), ownPower = new(); readonly List<WallPoint> buttons = new(); float looseAt; Material signOn, signOff;
        void BuildLamps()
        {
            var l = mall.Layout; board = new SwitchBoard(l, mall.Rooms); board.Changed += OnSwitch;
            foreach (var s in board.All) if (s.Lamp is { } at) bays[s.Id] = Make(s.Id, at, Vector3.down, s.Color, 1.35f, 9.5f, 115, true, false);
            foreach (var d in l.Lights.Values) if (!d.Baked && d.At.Count > 0) { Make(d.Id, d.At[0], Vector3.down, LightField.Kelvin(d.Kelvin > 0 && d.Kelvin < 3900 ? d.Kelvin : 2700), 1, 6.5f, 0, true, true); handLamps.Add(d.Id); handOn[d.Id] = true; air.Tie(lamps[d.Id]); }
            foreach (var d in l.Switches.Values) foreach (var a in d.At)
            {
                var s = board.Get(d.Id); var q = a.Rot; var at = a.Pos + q * Vector3.forward * .02f; WallPoint.Plate(mall, a.Pos, q, "emi_bulb"); string text = d.Kind == "timer" ? "ui_world_light_timer" : "ui_world_light_button";
                buttons.Add(new WallPoint(d.Id, at, 1.8f, () => WallPoint.Text(text), () => s.Works, () => { G.Audio?.Sfx("switch_click", at, .8f); G.Enemies?.MakeNoise(at, .1f, "player"); s.Press(); }));
            }
            if (mall.DaySigns.Count > 0) { signOn = mall.Bank.Shared(Shell.SignGlow); signOff = mall.Bank.Shared("mat_metalpaint_green"); }
        }
        public ISwitch Switch(string id) => board?.Get(id);
        public void Stir(Vector3 at, string who = "player") { if (at.x < 150) board?.Stir(at, who); }
        void OnSwitch(SwitchBoard.Item s, bool on, bool was, string who)
        {
            if (s.Lamp != null) { if (bays.TryGetValue(s.Id, out var b)) b.On = on; }
            else
            {
                foreach (var r in s.Rooms) { int z = mall.Rooms.Index(r); if (z >= 0) rig.Lamp(z, on ? Switched(z) : 0, on ? .1f : .35f); }
                if (on != was && s.Rooms.Count > 0) { var at = LampNear(s.Rooms[0]); G.Audio?.Sfx(on ? "lamp_on" : "lamp_off", at, .7f); if (!on && s.Kind != "motion") G.Audio?.Sfx("light_switch_far", at, .5f); }
            }
            // The clockwork is heard as long as the light lasts.
            if (s.Kind == "timer" && on != was) { if (ticking != 0) G.Audio?.StopLoop(ticking, .1f); ticking = 0; if (on && mall.Layout.Switches.TryGetValue(s.Id, out var d) && d.At.Count > 0) { if (!clockwork) { clockwork = new GameObject("clockwork").transform; clockwork.SetParent(mall.Moving, false); } clockwork.position = d.At[0].Pos; ticking = G.Audio?.Loop("clock_loop", clockwork, 1, 16) ?? 0; } }
            ambientMoves = true; if (on != was) Ev.SwitchChanged?.Invoke(s.Id, on, who);
        }
        /// <summary>The lamp of a room that is closest to him: the one he sees or hears go.</summary>
        Vector3 LampNear(string room)
        {
            int z = mall.Rooms.Index(room); if (z < 0) return Vector3.zero; var eye = G.Player?.Transform ? G.Player.EyePos : mall.Rooms[z].Center; var at = mall.Rooms[z].Center + Vector3.up * (mall.Rooms[z].H - .3f); float best = float.MaxValue;
            for (int i = 0; i < mall.Field.CountIn(z); i++) { var f = mall.Field.At(z, i); float d = (f.Pos - eye).sqrMagnitude; if (f.Layer == LightLayer.Main && d < best) { best = d; at = f.Pos; } } return at;
        }

        // ------------------------------------------------------------------ by hand
        LampSet Lamps(string id) => LampSet.Of(mall.Layout, id, x => lamps.ContainsKey(x));
        // Where a panel stands behind a circuit the panel decides, whenever it was repaired or switched off; the plan knows the rest.
        bool Live(string circuit) => step == null || ((circuit != null && mall.Layout.Circuits.TryGetValue(circuit, out var c) ? G.Run?.Panels.Feeds(c, plan, step, stepAfter) : null) ?? plan.Live(circuit, step, stepAfter));
        void OnPanel(string id, bool on, string who) { if (id == NightPanels.ConsoleFuse) { if (on) cctv.Section(null, true); return; } if (step != null) HandLamps(false); }
        void OnSection(string id, bool on, string who) { if (id.StartsWith(NightPanels.Section, System.StringComparison.Ordinal) && (on || G.Run != null && !G.Run.Panels.On(NightPanels.ConsoleFuse))) cctv.Section(id.Substring(NightPanels.Section.Length), on); }
        string CircuitOf(string room) => mall.Layout.Lights.TryGetValue("main_" + room, out var d) ? d.Circuit : mall.Layout.Rooms.TryGetValue(room, out var r) ? r.Circuit : null;
        // A lamp somebody left on burns when its circuit has current. That changes with the beats.
        void HandLamps(bool quiet)
        {
            foreach (var id in handLamps) { if (!lamps.TryGetValue(id, out var l)) continue; bool on = handOn[id] && Fed(id); if (l.On == on) continue; if (quiet) l.Silent(on); else l.On = on; }
            foreach (var r in handRooms) Hand(mall.Rooms.Index(r), r, 0);
        }
        void Hand(int zone, string room, float fade) { if (zone < 0) return; bool dark = looks[zone].Main < .1f; rig.Lamp(zone, dark && Live(CircuitOf(room)) ? Switched(zone) : 0, fade); ambientMoves = true; }
        /** At night a switch lights the night circuit: every third lamp, pools with dark between them. By day all of them. */
        float Switched(int zone) { float day = LightPresets.Lit(kinds[zone]); return Preset is LightPreset.ClosedNight or LightPreset.Blackout or LightPreset.Generator ? Mathf.Min(day, .34f) : day; }
        bool Fed(string lamp) { foreach (var s in ownPower) if (lamp.StartsWith(s, System.StringComparison.Ordinal)) return true; return Live(mall.Layout.Lights[lamp].Circuit); }
        public void OwnPower(string lamps, bool on) { if (on ? ownPower.Add(lamps) : ownPower.Remove(lamps)) HandLamps(false); }
        public void SetLamps(string id, bool on, string who = "player")
        {
            var set = Lamps(id); if (!set.Any) { Sh.Once($"no lamps '{id}'"); return; } bool was = LampsOn(id);
            foreach (var n in set.Lamps) { if (handOn.ContainsKey(n)) { handOn[n] = on; lamps[n].On = on && Fed(n); } else if (lamps.TryGetValue(n, out var l)) l.On = on; }
            foreach (var r in set.Rooms) { int z = mall.Rooms.Index(r); if (z < 0) continue; if (!on) { handRooms.Remove(r); board.Quiet(r); rig.Lamp(z, 0); } rig.Gate(z, on, .06f); if (on && !board.Covers(r)) { handRooms.Add(r); Hand(z, r, .06f); } G.Audio?.Sfx("switch_click", LampNear(r), .6f); }
            ambientMoves = true; if (LampsOn(id) != was) Ev.SwitchChanged?.Invoke(id, on, who);
        }
        /// <summary>Does anything of it burn now? Switched on without current is off.</summary>
        public bool LampsOn(string id)
        {
            if (board.Get(id) is { } s) return s.On; var set = Lamps(id); foreach (var n in set.Lamps) if (lamps.TryGetValue(n, out var l) && l.On) return true; foreach (var r in set.Rooms) { int z = mall.Rooms.Index(r); if (z >= 0 && rig.Burns(z)) return true; } return false;
        }
        public void PutOut(IReadOnlyList<string> ids, float every, string who = "peeky") => order.Start(ids, every, who);
        void TickLamps(float dt)
        {
            board.Tick(dt); float left = dt; while (order.Next(ref left) is { } id) { var at = Douse(id); Ev.LampOut?.Invoke(id, at, order.Left); }
            // Loose things take the light of the room they are in. A dozen a frame is enough for all of them.
            int n = mall.Loose.Count; if (n == 0) return; looseAt += Mathf.Min(n, Mathf.Max(1, n * dt * 5)); while (looseAt >= 1) { looseAt -= 1; looseNext = (looseNext + 1) % mall.Loose.Count; var p = mall.Loose[looseNext]; if (p) p.Look(); }
        }
        int looseNext, ticking; Transform clockwork;
        // One lamp less. It stays out until somebody switches it on.
        Vector3 Douse(string id)
        {
            var set = Lamps(id); var at = Vector3.zero; if (!set.Any) { Sh.Once($"no lamps '{id}'"); return at; } foreach (var n in set.Lamps) { if (handOn.ContainsKey(n)) handOn[n] = false; if (lamps.TryGetValue(n, out var l)) { l.On = false; at = l.Position; } }
            foreach (var r in set.Rooms) { int z = mall.Rooms.Index(r); if (z < 0) continue; at = LampNear(r); if (rig.Burns(z)) G.Audio?.Sfx("light_row_off", at, .8f); handRooms.Remove(r); board.Quiet(r); rig.Lamp(z, 0); rig.Gate(z, false, .04f); } ambientMoves = true; return at;
        }
        // Signs of the shops go with the shops; every other green sign has a battery.
        void Signs(LightPreset p) { if (signOn == null) return; bool on = p is LightPreset.Open or LightPreset.FakeMorning; foreach (var r in mall.DaySigns) if (r) { var m = r.sharedMaterials; for (int i = 0; i < m.Length; i++) if (m[i] == signOn || m[i] == signOff) m[i] = on ? signOn : signOff; r.sharedMaterials = m; } }
        void ResetLamps() { if (ticking != 0) G.Audio?.StopLoop(ticking, 0); ticking = 0; order.Start(null, 0, null); board.Reset(); handRooms.Clear(); ownPower.Clear(); foreach (var id in handLamps) handOn[id] = true; for (int i = 0; i < mall.Rooms.Count; i++) { rig.Lamp(i, 0); rig.Gate(i, true); } }
        void EndLamps() { foreach (var b in buttons) b.Remove(); buttons.Clear(); }
    }
}
