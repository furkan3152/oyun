using System;
using System.Collections.Generic;
using UnityEngine;
namespace OneWatching.World
{
    /// <summary>Lamps that light for somebody and go out by themselves: light buttons, the clockwork timer, movement lamps. Only the clocks; what burns is told through Changed.</summary>
    public sealed class SwitchBoard
    {
        /// <summary>How far a movement lamp of a bay group sees.</summary>
        public const float Bay = 6.5f;
        public sealed class Item : ISwitch
        {
            readonly SwitchBoard board; public string Id { get; } public string Kind { get; } public readonly float Seconds; /** rooms whose lamps it lights */ public readonly List<string> Rooms = new(); /** one lamp of its own: a bay group */ public readonly Vector3? Lamp; public readonly Color Color = Color.white;
            /** the bay groups of one sensor, each a switch of its own */ public readonly List<Item> Parts = new(); internal float Left; bool works = true;
            internal Item(SwitchBoard b, string id, string kind, float seconds, Vector3? lamp = null, Color? color = null) { board = b; Id = id; Kind = kind; Seconds = seconds; Lamp = lamp; if (color is { } c) Color = c; }
            public bool On => SecondsLeft > 0; public float SecondsLeft { get { float s = Left; for (int i = 0; i < Parts.Count; i++) s = Mathf.Max(s, Parts[i].Left); return s; } }
            /// <summary>False puts it out and keeps it out.</summary>
            public bool Works { get => works; set { works = value; for (int i = 0; i < Parts.Count; i++) Parts[i].works = value; if (!value) Off(); } }
            /// <summary>A press starts the full time again. All bay groups of a sensor at once.</summary>
            public void Press(string who = "player") { if (!works) return; if (Parts.Count > 0) { for (int i = 0; i < Parts.Count; i++) Parts[i].Press(who); return; } bool was = Left > 0; Left = Seconds; board.Changed?.Invoke(this, true, was, who); }
            public void Off() { for (int i = 0; i < Parts.Count; i++) Parts[i].Off(); if (Left <= 0) return; Left = 0; board.Changed?.Invoke(this, false, true, "time"); }
        }
        readonly Dictionary<string, Item> items = new(StringComparer.Ordinal); readonly List<Item> all = new(); readonly Layout l; readonly HashSet<string> rooms = new(StringComparer.Ordinal);
        /// <summary>switch, on, was it on before (a new press while it burns), who</summary>
        public event Action<Item, bool, bool, string> Changed; public IReadOnlyList<Item> All => all;

        public SwitchBoard(Layout layout, RoomPortals portals = null)
        {
            l = layout; foreach (var d in l.Switches.Values)
            {
                var s = Add(new Item(this, d.Id, d.Kind, d.Seconds)); if (d.PerBayGroup) { int n = 0; foreach (var k in l.Lights.Values) if (k.Room == d.Room && k.Layer == LightLayer.Main) foreach (var p in k.At) s.Parts.Add(Add(new Item(this, d.Id + "_" + ++n, d.Kind, d.Seconds, p, LightField.Kelvin(k.Kelvin)))); rooms.Add(d.Room); s.Rooms.Add(d.Room); }
                else foreach (var r in l.Group(d.Room)) { s.Rooms.Add(r); rooms.Add(r); }
            }
            // The plan names lamps that wait for a button or a movement in rooms that have neither. A cupboard with a button lamp belongs to the button of the corridor before it; the rest see for themselves.
            foreach (var k in l.Lights.Values)
            {
                if (k.Layer != LightLayer.Main || !k.Baked || rooms.Contains(k.Room) || !Waits(k.SwitchedBy, out string kind, out float seconds)) continue; Item with = null; int at = portals?.Index(k.Room) ?? -1;
                if (kind == "button" && at >= 0) foreach (var p in portals.Portals) { if (p.Link != null || p.A != at && p.B != at) continue; string beside = portals[p.A == at ? p.B : p.A].Id; with = all.Find(x => x.Kind == "button" && x.Rooms.Contains(beside)); if (with != null) break; }
                if (with == null) with = Add(new Item(this, "sensor_" + k.Room, "motion", seconds)); with.Rooms.Add(k.Room); rooms.Add(k.Room);
            }
        }
        Item Add(Item s) { items[s.Id] = s; all.Add(s); return s; }
        /// <summary>"motion 20 s" and "button 40 s" of the plan.</summary>
        public static bool Waits(string by, out string kind, out float seconds) { kind = null; seconds = 0; var w = by?.Split(' '); if (w == null || w.Length < 2 || w[0] is not ("motion" or "button") || !float.TryParse(w[1], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out seconds)) return false; kind = w[0]; return true; }
        public Item Get(string id) => id != null && items.TryGetValue(id, out var s) ? s : null;
        /// <summary>Do the lamps of this room wait for somebody?</summary>
        public bool Covers(string room) => room != null && rooms.Contains(room);
        /// <summary>Is a room lit by one of its switches now?</summary>
        public bool Lit(string room) { for (int i = 0; i < all.Count; i++) if (all[i].Left > 0 && all[i].Rooms.Contains(room)) return true; return false; }
        /// <summary>Somebody moves at a point. A sensor sees its rooms; in a hall with bay groups only the nearest lamp does. Asked for with every step, so it only counts as news when the lamp was out.</summary>
        public void Stir(Vector3 at, string who)
        {
            string room = null; bool asked = false; for (int i = 0; i < all.Count; i++)
            {
                var s = all[i]; if (s.Kind != "motion" || s.Lamp != null) continue; if (!asked) { asked = true; room = l.RoomAt(at + Vector3.up * .5f); } if (room == null) return; if (!s.Rooms.Contains(room)) continue; if (s.Parts.Count == 0) { s.Press(who); return; }
                Item best = null; float d = Bay; foreach (var p in s.Parts) { var q = p.Lamp.Value - at; q.y = 0; if (q.magnitude < d) { d = q.magnitude; best = p; } } best?.Press(who); return;
            }
        }
        public void Tick(float dt) { for (int i = 0; i < all.Count; i++) { var s = all[i]; if (s.Left > 0 && (s.Left -= dt) <= 0) { s.Left = 0; Changed?.Invoke(s, false, true, "time"); } } }
        /// <summary>The story sets the power of a room by hand: what a switch had lit there is over.</summary>
        public void Quiet(string room) { for (int i = 0; i < all.Count; i++) if (all[i].Left > 0 && all[i].Rooms.Contains(room)) all[i].Off(); }
        public void Reset() { for (int i = 0; i < all.Count; i++) { all[i].Works = true; all[i].Left = 0; } }
    }

    /// <summary>Lamps go out one after another in a given order.</summary>
    public sealed class LampOrder
    {
        readonly List<string> list = new(); float every, t; public string Who { get; private set; } public int Left => list.Count;
        /// <summary>The first one goes at once. A new order replaces the old one; null or an empty one stops.</summary>
        public void Start(IReadOnlyList<string> order, float seconds, string who) { list.Clear(); every = Mathf.Max(.05f, seconds); t = 0; Who = who; if (order != null) for (int i = 0; i < order.Count; i++) if (order[i] != null) list.Add(order[i]); }
        /// <summary>The next lamp that is due, or null. Ask again until it is null: a long frame can hold two.</summary>
        public string Next(ref float dt) { if (list.Count == 0) return null; t -= dt; dt = 0; if (t > 0) return null; t += every; var id = list[0]; list.RemoveAt(0); return id; }
    }

    /// <summary>What a name means when somebody asks for lamps: single lamps, or the lamps of whole rooms.</summary>
    public readonly struct LampSet
    {
        public readonly List<string> Lamps, Rooms; LampSet(List<string> l, List<string> r) { Lamps = l; Rooms = r; } public bool Any => Lamps.Count + Rooms.Count > 0;
        /// <summary>A lamp by its own id, an area by the lamps that stand in it, a room or a group with everything in it.</summary>
        public static LampSet Of(Layout l, string id, Func<string, bool> known = null)
        {
            var lamps = new List<string>(); var rooms = new List<string>(); if (id == null) return new LampSet(lamps, rooms); if (l.Lights.TryGetValue(id, out var one)) { if (one.Baked) rooms.Add(one.Room); else lamps.Add(id); return new LampSet(lamps, rooms); } if (known != null && known(id)) { lamps.Add(id); return new LampSet(lamps, rooms); }
            foreach (var r in l.Group(id)) if (l.Rooms.ContainsKey(r)) rooms.Add(r); foreach (var k in l.Lights.Values) if (!k.Baked && (k.Area == id || rooms.Contains(k.Room))) lamps.Add(k.Id); return new LampSet(lamps, rooms);
        }
    }
}
