// What two people do to one night: panels, switches, tools, the engine, the console and the front shutter.
using System;
using System.Collections.Generic;
using UnityEngine;
namespace OneWatching.Coop
{
    public sealed partial class CoopService
    {
        const float NightEvery = .15f; const string EngineKey = "engine_job", SectionsKey = "console_sections", FrontDoor = "d_main"; static readonly string[] books = { EngineKey, SectionsKey };
        readonly HashSet<string> movedThings = new(StringComparer.Ordinal); readonly Dictionary<string, string> bookSeen = new(StringComparer.Ordinal); readonly RateLimit nightWork = new(30, 160); bool passing, everything, dialMoved; float nightIn, dialAt;

        void OpenNight() { Ev.PanelChanged += OnPanelHere; Ev.SwitchChanged += OnSwitchHere; Ev.ThingChanged += OnThingHere; Ev.ShutterTurned += OnTurnHere; }
        void CloseNight() { Ev.PanelChanged -= OnPanelHere; Ev.SwitchChanged -= OnSwitchHere; Ev.ThingChanged -= OnThingHere; Ev.ShutterTurned -= OnTurnHere; }
        void FreshNight() { movedThings.Clear(); bookSeen.Clear(); everything = dialMoved = false; nightIn = 0; }

        // ---- told
        bool Tells => !passing && InRun && PartnerConnected;
        /// <summary>A panel and a switch are told at once: a bang and the dark must come together on both sides.</summary>
        void OnPanelHere(string id, bool on, string who) { if (!Tells || who == "partner") return; w.Begin(Msg.Panel).Str(id).Bool(on).Str(who ?? ""); Send(true); }
        void OnSwitchHere(string id, bool on, string who) { if (!Tells || who != "player") return; w.Begin(Msg.Switch).Str(id).Bool(on); Send(true); }
        void OnThingHere(string id, string what) { if (Tells && id != null) movedThings.Add(id); }
        // A jump of the dial is a scene that sets it; both machines play the same scene.
        void OnTurnHere(string id, float turns) { bool step = Mathf.Abs(turns - dialAt) < 1.5f; dialAt = turns; if (Tells && step) dialMoved = true; }

        void TickNight(float dt)
        {
            if ((nightIn -= dt) > 0) return; nightIn = NightEvery; if (G.Game == null) return;
            if (everything) { everything = false; SendPanels(); bookSeen.Clear(); if (G.Things != null) foreach (var id in G.Layout.Items.Keys) movedThings.Add(id); }
            foreach (var k in books) { string s = G.Game.Get(k, ""); if (bookSeen.TryGetValue(k, out var was) ? was == s : s.Length == 0) continue; bookSeen[k] = s; if (s.Length > 0 && s.Length <= RemoteGuard.MaxJson) { w.Begin(Msg.Book).Str(k).Str(s); Send(true); } }
            if (movedThings.Count > 0) { foreach (var id in movedThings) SendThing(id); movedThings.Clear(); }
            if (dialMoved) { dialMoved = false; w.Begin(Msg.Dial).F32(dialAt); Send(true); }
        }
        void SendPanels() { string s = G.Run != null ? SaveJson.Text(G.Run.Panels) : ""; if (s.Length > 0 && s.Length <= RemoteGuard.MaxJson) { w.Begin(Msg.Book).Str(PanelsKey).Str(s); Send(true); } }
        const string PanelsKey = "panels_book";
        void SendThing(string id) { var t = G.Things; if (t?.Def(id) == null) return; var at = t.Where(id); Vector3 p = Vector3.zero; float yaw = 0; if (at == ThingAt.Lies) { var o = t.Object(id); if (!o) return; p = o.transform.position; yaw = o.transform.eulerAngles.y; } w.Begin(Msg.Thing).Str(id).U8((byte)at).V3(p).Angle(yaw); Send(true); }
        /// <summary>The guest's mall is loaded: he gets the night as it stands. What he already carries after a short loss he tells us himself.</summary>
        void TellEverything() { if (IsHost) everything = true; else if (G.Things != null && G.Layout != null) foreach (var id in G.Layout.Items.Keys) if (G.Things.Has(id)) movedThings.Add(id); }

        // ---- heard
        /// <summary>The names must exist in our mall, or nothing happens.</summary>
        void ReadNight(Msg m, ref WireReader r)
        {
            if (!nightWork.Take(Local) || G.Game == null || G.Layout == null) return; passing = true;
            try
            {
                switch (m)
                {
                    case Msg.Panel: { string id = r.Str(RemoteGuard.MaxKey); bool on = r.Bool(); string who = r.Str(RemoteGuard.MaxKey); if (r.Ok && G.Run != null && NightPanels.Known(id)) G.Run.Panels.Theirs(id, on, G.Story?.CurrentBeat, who is "player" or "" ? "partner" : who == "peeky" ? who : "partner"); break; }
                    case Msg.Switch: { string id = r.Str(RemoteGuard.MaxKey); bool on = r.Bool(); if (r.Ok && RemoteGuard.GoodName(id, RemoteGuard.MaxKey)) Switched(id, on); break; }
                    case Msg.Thing: { string id = r.Str(RemoteGuard.MaxKey); int at = r.U8(); var p = r.V3(); float yaw = r.Angle(); if (!r.Ok || G.Things?.Def(id) == null || at > (int)ThingAt.Other || at == (int)ThingAt.Lies && !RemoteGuard.InWorld(p)) return; bool had = G.Things.Has(id); if (!G.Things.Theirs(id, (ThingAt)at, p, yaw, !IsHost) || had && !G.Things.Has(id)) movedThings.Add(id); break; }
                    case Msg.Book: { string k = r.Str(RemoteGuard.MaxKey), s = r.Str(RemoteGuard.MaxJson * 4); if (r.Ok && s.Length <= RemoteGuard.MaxJson) Opened(k, s); break; }
                    case Msg.Dial: { float t = r.F32(); if (r.Ok) Turned(t); break; }
                }
            }
            finally { passing = false; }
        }
        static void Switched(string id, bool on)
        {
            if (id.StartsWith(NightPanels.Section, StringComparison.Ordinal)) { Ev.SwitchChanged?.Invoke(id, on, "partner"); return; }
            if (G.World?.Switch(id) is { } s) { if (on) s.Press("partner"); else s.Off(); } else if (G.Layout.Rooms.ContainsKey(id) || G.Layout.Lights.ContainsKey(id)) G.World?.SetLamps(id, on, "partner");
        }
        void Opened(string key, string text)
        {
            if (key == PanelsKey)
            {
                if (IsHost || G.Run == null || SaveJson.Safe<NightPanels>(text) is not { } p) return; var was = G.Run.Panels; p.UseOrder(G.Layout); G.Run.Panels = p; foreach (var id in NightPanels.All) if (p.On(id) != was.On(id)) Ev.PanelChanged?.Invoke(id, p.On(id), "partner"); return;
            }
            if (Array.IndexOf(books, key) < 0) return; string mine = G.Game.Get(key, ""); G.Game.Set(key, text); Ev.BookChanged?.Invoke(key); bookSeen[key] = G.Game.Get(key, ""); if (mine.Length > 0 && bookSeen[key].Length == 0) G.Game.Set(key, bookSeen[key] = mine);
        }
        /// <summary>His hand is on the shaft. Forward it is wound, so that the slack slips here as it does there; only a motor turns it back.</summary>
        void Turned(float turns)
        {
            if (G.World?.Shutter(FrontDoor) is not { } sh || sh.Dial.RunningBack) return; float d = Mathf.Clamp(turns, 0f, ShutterDial.Full) - sh.Dial.Turns; if (d > .001f) sh.Wind(d); else if (d < -.2f) sh.Set(turns, sh.Dial.SlipsBack, sh.Dial.Limit); dialAt = sh.Dial.Turns;
        }
    }
}
