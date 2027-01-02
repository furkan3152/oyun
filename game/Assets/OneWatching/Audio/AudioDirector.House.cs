using System.Collections.Generic;
using UnityEngine;
namespace OneWatching.Audio
{
    /// <summary>What the building itself sounds like: machines that hum where they stand and fall silent with their circuit, a leak, a clock, steel that cools far away, and what a long night does to Danny's ears.</summary>
    public sealed partial class AudioDirector
    {
        enum Runs { Always, OnMains, InDaylight }
        sealed class Machine { public string Clip; public Transform T; public float Volume, Range; public Runs Runs; public int Handle; public float Near; public bool Drips; public float Next; }
        const int MaxMachines = 6; readonly List<Machine> machines = new(); object machinesOf; float houseIn, sanityWas = -1, panicWas, panicIn; HouseVoice houseVoice = new(1996); readonly List<Vector3> farSpots = new();

        static (string clip, float volume, float range, Runs runs)? MachineOf(string type) => type switch
        {
            "vending_machine" or "soda_machine" => ("vending_loop", .6f, 11, Runs.OnMains), "clock_wall" => ("clock_loop", .45f, 6, Runs.Always), "popcorn_machine" => ("popcorn_loop", .55f, 15, Runs.InDaylight), "tv_wall" => ("tv_wall_loop", .5f, 18, Runs.InDaylight),
            "panel_electric" => ("elec_hum_loop", .4f, 6, Runs.OnMains), "ceiling_sprinkler_leak" => ("drip", .8f, 14, Runs.Always), _ => null
        };
        void BindMachines()
        {
            if (ReferenceEquals(machinesOf, G.Layout) || G.Layout == null) return; ForgetMachines(); foreach (var m in machines) if (m.T) Destroy(m.T.gameObject); machines.Clear(); farSpots.Clear(); machinesOf = G.Layout;
            void Add(string clip, Vector3 at, float volume, float range, Runs runs) { if (!Clip(clip, false)) return; var t = new GameObject("Machine " + clip).transform; t.SetParent(transform, false); t.position = at; machines.Add(new Machine { Clip = clip, T = t, Volume = volume, Range = range, Runs = runs, Drips = clip == "drip" }); }
            foreach (var p in G.Layout.Props) if (MachineOf(p.Type) is { } d && !p.Id.EndsWith("_stopped")) Add(d.clip, p.Pos + Vector3.up * (d.clip == "vending_loop" ? 1 : 0), d.volume, d.range, d.runs);
            if (G.Layout.Has("arcade_center")) Add("arcade_attract_loop", G.Layout.Get("arcade_center").Pos + Vector3.up * 1.4f, .7f, 24, Runs.InDaylight);
            foreach (var r in G.Layout.Rooms.Values) farSpots.Add(r.Bounds.center + Vector3.up * (r.H * .4f));
        }
        void ForgetMachines() { foreach (var m in machines) { if (m.Handle != 0) StopLoop(m.Handle, .3f); m.Handle = 0; } }
        void ResetHouse() { foreach (var m in machines) m.Handle = 0; sanityWas = -1; panicWas = 0; houseVoice = new HouseVoice(1996); }

        void TickHouse()
        {
            var w = G.World; if (w == null || G.Layout == null) return; BindMachines(); bool away = earPos.x > 150 || G.Game == null || G.Game.InMenu || w.Era == Era.Y1996;
            houseIn -= dt; if (houseIn <= 0)
            {
                houseIn = .25f; for (int i = 0; i < machines.Count; i++)
                {
                    var m = machines[i]; var p = m.T.position; float d = (p - earPos).magnitude; if (Mathf.Abs(p.y - earPos.y) > 4.4f) d += 20; float power = away || d > m.Range ? 0 : m.Runs == Runs.Always ? 1 : w.PowerAt(p); bool runs = power > (m.Runs == Runs.InDaylight ? .55f : .02f); m.Near = runs ? d / m.Range : 9;
                }
                for (int i = 0; i < machines.Count; i++)
                {
                    var m = machines[i]; if (m.Drips) continue; int closer = 0; for (int k = 0; k < machines.Count; k++) if (!machines[k].Drips && machines[k].Near < m.Near) closer++; bool on = m.Near <= 1 && closer < MaxMachines;
                    if (on && m.Handle == 0) m.Handle = Loop(m.Clip, m.T, m.Volume, m.Range); else if (!on && m.Handle != 0) { StopLoop(m.Handle, .35f); m.Handle = 0; }
                }
            }
            for (int i = 0; i < machines.Count; i++) { var m = machines[i]; if (!m.Drips || m.Near > 1 || (m.Next -= dt) > 0) continue; m.Next = Random.Range(1.1f, 4.6f); Sfx("drip", m.T.position, m.Volume * Random.Range(.7f, 1)); }

            bool night = afterClosing = !away && music is not (MusicState.MallDay or MusicState.MallClosing) && w.Preset is not (LightPreset.Open or LightPreset.FakeMorning), quiet = night && house > .5f && !notes.Danger && !Speaking && subtraction < .15f && !(G.Story != null && G.Story.InCutscene) && !(G.Player != null && (G.Player.Dead || G.Player.IsPosing));
            int word = houseVoice.Tick(dt, quiet); if (word >= 0) FarAway(HouseVoice.Words[word]); TickMind();
        }
        /// <summary>Somewhere else, never behind the player's back: a distant room, heard through the doors that lead there.</summary>
        void FarAway(string name)
        {
            int pick = -1, seen = 0; for (int i = 0; i < farSpots.Count; i++) { float d = Vector3.Distance(farSpots[i], earPos); if (d < 18 || d > 52) continue; if (Random.Range(0, ++seen) == 0) pick = i; } if (pick >= 0) Sfx(name, farSpots[pick], .9f, Random.Range(.94f, 1.05f));
        }

        // ---- a long night. No bar shows it; it is only heard.
        /// <summary>Under the rooms, on the ambience slider. Peeky takes everything away except this: it is not outside.</summary>
        void MindLayers(bool away)
        {
            var g = G.Game; if (away || g == null || g.InMenu || G.World == null || G.World.Era == Era.Y1996) return; float s = g.Sanity; if (s >= 48) return;
            Want("sanity_low_loop", Mathf.InverseLerp(48, 12, s) * .8f, AmbOrders); if (s < 30) Want(s < 14 ? "whispers_name_loop" : "whispers_loop", Mathf.InverseLerp(30, 8, s) * .7f, AmbOrders);
        }
        void TickMind()
        {
            var g = G.Game; if (g == null || g.InMenu) return; float s = g.Sanity; if (g.Busy || G.Player != null && G.Player.Dead) { sanityWas = s; panicWas = g.Panic; return; } // a rewind is not a feeling
            if (sanityWas < 0) sanityWas = s; else if (Mathf.Abs(s - sanityWas) > 3.9f) { Sfx(s < sanityWas ? "sanity_drop" : "sanity_up", null, .7f); sanityWas = s; } else if (s > sanityWas) sanityWas = s;
            panicIn -= dt; if (g.Panic - panicWas > 17 && panicIn <= 0) { panicIn = 14; Sfx("panic_rise", null, .7f); } panicWas = Mathf.Lerp(panicWas, g.Panic, 1 - Mathf.Exp(-dt * 3));
        }
    }
}
