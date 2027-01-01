using System.Collections.Generic;
using UnityEngine;
namespace OneWatching.Audio
{
    public sealed partial class AudioDirector
    {
        RoomGraph graph; IDoor[] doors, fronts; AudioReverbZone reverb; RoomSound now, target; readonly BodyClock body = new(); readonly List<Vector3> speakers = new(); readonly List<int> speakerRooms = new();

        /// <summary>One acoustic per kind of room. Decibel values are millibels as FMOD wants them.</summary>
        struct RoomSound
        {
            public float Room, RoomHF, Decay, HfRatio, Reflect, ReflectDelay, Reverb, ReverbDelay, Diffusion, Density;
            public RoomSound(float room, float hf, float decay, float hfRatio, float refl, float reflDelay, float rev, float revDelay, float diff = 100, float dens = 100) { Room = room; RoomHF = hf; Decay = decay; HfRatio = hfRatio; Reflect = refl; ReflectDelay = reflDelay; Reverb = rev; ReverbDelay = revDelay; Diffusion = diff; Density = dens; }
            public static RoomSound Lerp(in RoomSound a, in RoomSound b, float t) => new(Mathf.Lerp(a.Room, b.Room, t), Mathf.Lerp(a.RoomHF, b.RoomHF, t), Mathf.Lerp(a.Decay, b.Decay, t), Mathf.Lerp(a.HfRatio, b.HfRatio, t), Mathf.Lerp(a.Reflect, b.Reflect, t), Mathf.Lerp(a.ReflectDelay, b.ReflectDelay, t), Mathf.Lerp(a.Reverb, b.Reverb, t), Mathf.Lerp(a.ReverbDelay, b.ReverbDelay, t), Mathf.Lerp(a.Diffusion, b.Diffusion, t), Mathf.Lerp(a.Density, b.Density, t));
        }
        static RoomSound SoundOf(string style) => style switch
        {
            "concourse" or "entrance" => new(-1000, -700, 3.4f, .62f, -1500, .034f, -300, .045f),     // travertine and glass, one long tail
            "fashion" or "fitting" => new(-1400, -2200, .7f, .5f, -900, .008f, -900, .014f),            // clothes eat everything: the scrape is dry and close
            "toys" or "electronics" or "arcade" or "playhouse" => new(-1200, -1400, 1.0f, .55f, -900, .012f, -700, .02f),
            "coffee" or "food" => new(-1050, -900, 1.7f, .65f, -900, .018f, -500, .026f), "closed" => new(-1000, -900, 1.4f, .7f, -500, .012f, -400, .02f),
            "home" => new(-1150, -1500, 1.5f, .5f, -1300, .024f, -700, .034f), "pets" or "salon" => new(-1000, -700, 1.3f, .7f, -500, .01f, -400, .018f), "portrait" or "travel" => new(-1300, -1700, .7f, .5f, -700, .007f, -900, .012f),
            // the closed wing: a hundred metres of glass fronts and nobody between them. The level below: wet concrete
            "concourse_old" => new(-900, -600, 5.2f, .6f, -1700, .05f, -100, .07f), "carpark" => new(-850, -600, 6.0f, .68f, -1500, .045f, 0, .06f),
            // over the ceilings sheet metal and dust; under the sky nothing answers
            "attic" => new(-1000, -1500, 2.4f, .5f, -1100, .02f, -400, .03f, 60, 70), "plant" => new(-900, -500, 2.2f, .75f, -300, .012f, -100, .018f), "roof" => new(-2800, -1200, .4f, .5f, -2400, .03f, -3000, .05f), "costume" => new(-1450, -2500, .6f, .5f, -900, .007f, -1000, .012f),
            "office" or "staff" or "trailer" or "firstaid" => new(-1350, -1300, .6f, .6f, -500, .006f, -800, .01f), "stock" or "workshop" => new(-1050, -1200, 1.5f, .6f, -700, .013f, -450, .021f), "lobby" => new(-950, -600, 1.9f, .75f, -400, .012f, -200, .02f),
            "restroom" => new(-900, -250, 1.9f, .9f, 100, .006f, 100, .011f, 70, 60), "stairs" or "home_stairs" => new(-900, -400, 3.0f, .8f, -300, .012f, 0, .02f, 80, 80),
            "cinema" => new(-1200, -1700, 1.0f, .5f, -1100, .014f, -800, .02f), "cinema_hall" => new(-1100, -2600, 1.2f, .38f, -1600, .028f, -900, .04f),
            "security" => new(-1400, -1300, .5f, .6f, -500, .005f, -900, .009f), "service" => new(-900, -700, 2.3f, .7f, -200, .009f, -100, .016f, 70, 80),
            "chapel" => new(-900, -650, 4.4f, .72f, -1700, .026f, -100, .06f), "storage" => new(-1050, -1500, 1.6f, .55f, -900, .016f, -500, .024f), "archive" => new(-1300, -2300, .8f, .5f, -900, .01f, -900, .016f),
            "studio" => new(-1200, -2000, 1.1f, .45f, -1300, .022f, -700, .032f), "generator" or "boiler" => new(-850, -500, 2.8f, .75f, -300, .014f, 0, .022f), "loading" => new(-900, -700, 2.9f, .7f, -700, .024f, -100, .035f),
            "bedroom" => new(-1600, -1800, .4f, .6f, -700, .004f, -1300, .007f), _ => new(-1100, -1100, 1.4f, .65f, -900, .014f, -500, .022f)
        };

        // ---- ambience. Order says who leaves first when Peeky comes: people, light, machines, air, and last the room itself.
        sealed class Layer { public string Id; public AudioSource S; public int Order; public float Target, Gain; public AudioLowPassFilter L; }
        readonly List<Layer> ambience = new(); const int AmbOrders = 5;

        void BuildSpace()
        {
            var z = new GameObject("Room reverb"); z.transform.SetParent(ear, false); reverb = z.AddComponent<AudioReverbZone>(); reverb.reverbPreset = AudioReverbPreset.User; reverb.minDistance = 4000; reverb.maxDistance = 4001; now = target = SoundOf(null); ApplyReverb();
        }
        void ApplyReverb()
        {
            reverb.room = (int)now.Room; reverb.roomHF = (int)now.RoomHF; reverb.roomLF = 0; reverb.decayTime = now.Decay; reverb.decayHFRatio = now.HfRatio; reverb.reflections = (int)now.Reflect; reverb.reflectionsDelay = now.ReflectDelay; reverb.reverb = (int)now.Reverb; reverb.reverbDelay = now.ReverbDelay; reverb.diffusion = now.Diffusion; reverb.density = now.Density;
        }
        void BindLayout()
        {
            if (graph != null || G.Layout == null || G.Layout.Rooms.Count == 0) return; graph = new RoomGraph(G.Layout); doors = new IDoor[graph.Portals.Count]; fronts = new IDoor[doors.Length]; speakers.Clear(); speakerRooms.Clear();
            foreach (var s in G.Layout.Speakers) { int at = graph.Room(G.Layout.RoomAt(s.Pos) ?? s.Room); if (at >= 0) { speakers.Add(s.Pos); speakerRooms.Add(at); } } if (speakers.Count > 0) return; // a mall without a plan of them: one every ten metres
            foreach (var r in G.Layout.Rooms.Values)
            {
                if (r.Style is not ("concourse" or "fashion" or "toys" or "electronics" or "coffee" or "entrance" or "restroom" or "cinema" or "food" or "arcade" or "playhouse")) continue;
                int nx = Mathf.Max(1, Mathf.RoundToInt(r.XZ.width / 10f)), nz = Mathf.Max(1, Mathf.RoundToInt(r.XZ.height / 10f));
                for (int x = 0; x < nx; x++) for (int k = 0; k < nz; k++) { speakers.Add(new Vector3(r.XZ.xMin + (x + .5f) * r.XZ.width / nx, r.Y + r.H - .35f, r.XZ.yMin + (k + .5f) * r.XZ.height / nz)); speakerRooms.Add(graph.Room(r.Id)); }
            }
        }

        void TickSpace()
        {
            BindLayout(); solveIn -= dt; slowIn -= dt;
            if (graph != null && solveIn <= 0)
            {
                solveIn = .12f; string r = G.Layout.RoomAt(earPos); if (earPos.x > 150) r = null; if (r != null || earPos.x > 150) earRoom = r;
                if (slowIn <= 0) { slowIn = .5f; RefreshDoors(); }
                graph.Solve(earRoom, earPos);
            }
            float want = worldMute; var pk = G.Enemies?.Peeky; if (pk != null && pk.Transform && pk.Visible && !quiet.Spared) { var p = graph != null ? graph.Evaluate(graph.Room(G.Layout.RoomAt(pk.Transform.position)), pk.Transform.position).Distance : Vector3.Distance(earPos, pk.Transform.position); want = Mathf.Max(want, Subtraction.FromPeeky(pk.State, p, pk.Attention)); }
            subtraction = Mathf.MoveTowards(subtraction, want, dt * (want > subtraction ? .55f : .3f)); // slower to come back than to go
            target = SoundOf(earPos.x > 150 ? "bedroom" : graph != null ? graph[graph.Room(earRoom)]?.Style : null); float k = 1 - Mathf.Exp(-dt * 3.5f); now = RoomSound.Lerp(now, target, k); ApplyReverb(); TickAmbience();
        }
        void RefreshDoors()
        {
            var w = G.World; if (w == null) return;
            for (int i = 0; i < doors.Length; i++) { var p = graph.Portals[i]; if (p.Ladder != null) p.Open = w.LadderDown(p.Ladder) ? 1 : 0; if (p.Door == null) continue; if (p.Door == "atrium_glass") { p.Open = glassGone ? 1 : 0; continue; } if (doors[i] == null && (doors[i] = w.Door(p.Door)) != null) fronts[i] = w.Door(p.Door + "_shutter"); p.Open = Mathf.Min(DoorSound.Open(doors[i]), DoorSound.Open(fronts[i])); }
        }
        bool glassGone;

        void TickAmbience()
        {
            foreach (var l in ambience) l.Target = 0; string style = earPos.x > 150 ? "bedroom" : graph != null ? graph[graph.Room(earRoom)]?.Style : null; var w = G.World;
            float power = w == null || earRoom == null ? 0 : w.GetPower(earRoom, LightLayer.Main); bool basement = earPos.y < -1.5f, outside = earRoom == "entrance", sky = graph != null && graph[graph.Room(earRoom)] is { Outdoor: true };
            if (style != null)
            {
                Want(sky ? "amb_outside" : Bed(style), 1f, 2); if (!sky) Want("amb_tone", .5f, 4); if (style != "bedroom" && !sky) Want(basement ? "amb_air_basement" : "amb_air", basement ? .7f : .55f, 3); if (power > .04f && style != "bedroom" && style != "chapel" && !sky) Want("amb_hum", .3f * Mathf.Clamp01(power), 1);
                if (outside) Want("amb_outside", .5f, 1); if (G.Player?.HidingIn != null && Clip("amb_wardrobe", false)) Want("amb_wardrobe", .8f, 4); // his own small box of air
            }
            float crowd = music == MusicState.MallDay ? .6f : music == MusicState.MallClosing ? .3f : 0; if (crowd > 0 && !basement && style != "bedroom") Want(style == "concourse" && Clip("amb_mall_day", false) ? "amb_mall_day" : "amb_crowd", crowd * (style == "concourse" || style == "food" || style == "entrance" ? 1 : .45f), 0);
            MindLayers(style == "bedroom");
            for (int i = 0; i < ambience.Count; i++)
            {
                var l = ambience[i]; l.Gain = Mathf.MoveTowards(l.Gain, l.Target, dt * .8f); float g = l.Gain * Subtraction.AirGain(subtraction, l.Order, AmbOrders) * bus[(int)Bus.Ambience]; l.S.volume = g * .8f;
                if (l.Gain <= 0 && l.S.isPlaying) l.S.Stop(); else if (l.Gain > 0 && !l.S.isPlaying) { l.S.timeSamples = Random.Range(0, Mathf.Max(1, l.S.clip.samples - 1)); l.S.Play(); }
            }
        }
        readonly Dictionary<string, string> beds = new(); static readonly Dictionary<string, string> alike = new() { ["entrance"] = "concourse", ["fitting"] = "fashion", ["cinema_hall"] = "cinema", ["closed"] = "service", ["loading"] = "service", ["stairs"] = "service", ["storage"] = "service", ["archive"] = "service", ["boiler"] = "generator", ["food"] = "concourse", ["coffee"] = "concourse", ["toys"] = "fashion", ["electronics"] = "fashion", ["playhouse"] = "arcade", ["kiosk"] = "concourse", ["escalator"] = "concourse", ["lift"] = "service", ["home"] = "fashion", ["home_stairs"] = "service", ["concourse_old"] = "service", ["carpark"] = "loading", ["salon"] = "fashion", ["portrait"] = "fashion", ["pets"] = "service", ["travel"] = "security", ["firstaid"] = "security", ["office"] = "security", ["staff"] = "security", ["trailer"] = "security", ["lobby"] = "service", ["stock"] = "storage", ["workshop"] = "storage", ["costume"] = "storage", ["plant"] = "electric_room", ["attic"] = "storage" };
        /// <summary>The recorded bed of a room, its nearest relative, or null (tone and air still play).</summary>
        string Bed(string style) { if (beds.TryGetValue(style, out var id)) return id; foreach (var s in new[] { style, alike.TryGetValue(style, out var a) ? a : null }) if (s != null) foreach (var pre in new[] { "amb_", "room_", "roomtone_" }) if (id == null && Clip(pre + s, false)) id = pre + s; if (id == null) WarnOnce("bed:" + style, $"Audio: no room bed for '{style}' (amb_{style})"); return beds[style] = id; }
        void Want(string id, float gain, int order)
        {
            if (id == null) return; foreach (var l in ambience) if (l.Id == id) { l.Target = Mathf.Max(l.Target, gain); return; }
            var c = Clip(id, false) ?? (id == "amb_air_basement" ? Clip("amb_air", false) : null); if (!c) { if (warned.Add("amb:" + id)) Debug.LogWarning($"Audio: no clip '{id}'"); return; }
            var go = new GameObject("Ambience " + id); go.transform.SetParent(transform, false); var s = go.AddComponent<AudioSource>(); s.clip = c; s.loop = true; s.playOnAwake = false; s.spatialBlend = 0; s.volume = 0; s.priority = 160; s.bypassReverbZones = true; ambience.Add(new Layer { Id = id, S = s, Order = order, Target = gain });
        }

        // ---- heart and lungs
        void TickBody()
        {
            TickCover(); var g = G.Game; var p = G.Player; if (g == null || p == null || g.InMenu || p.Dead || (G.Story != null && G.Story.InCutscene)) return;
            float effort = p.IsRunning ? 1 : 0; effortNow = Mathf.MoveTowards(effortNow, effort, dt * (effort > effortNow ? .22f : .12f));
            var o = body.Tick(dt, Mathf.Clamp01(g.Panic / 100f), effortNow, subtraction, p.HoldingBreath, p.LungAir); bool first = p.View == ViewMode.First, own = p.GuidedBreath != 0; // the player module voices the breaths he takes on purpose
            if (own && (o == BodyClock.Out.In || o == BodyClock.Out.Exhale)) return;
            switch (o)
            {
                case BodyClock.Out.Lub: if (body.HeartLevel > .03f) Body("body_lub", body.HeartLevel); break; case BodyClock.Out.Dub: if (body.HeartLevel > .03f) Body("body_dub", body.HeartLevel * .8f); break;
                case BodyClock.Out.In: if (first && (body.BreathLevel > .05f || p.HoldingBreath)) Body("body_in", Mathf.Max(body.BreathLevel, p.HoldingBreath ? .6f : 0)); break;
                case BodyClock.Out.Exhale: if (first && body.BreathLevel > .05f) Body("body_out", body.BreathLevel); break; case BodyClock.Out.Gasp: if (first) { Body("body_gasp", 1); Caption(gasp ??= new SoundInfo("body_gasp", Bus.Body, caption: "cap_gasp", every: 2), null); } break;
            }
        }
        bool covering; void TickCover() { bool c = JingleCovers; if (c == covering) return; covering = c; if (G.Player != null) G.Player.BreathCovered = c; } // while the notes sound, a breath in a pose is not heard
        float effortNow; SoundInfo gasp;
        void Body(string name, float v) { var c = Clip(name); if (c) Voice(name, c, SoundTable.Of(name), null, null, v * .8f, 1 + Random.Range(-.02f, .02f), false, 1); }
    }
}
