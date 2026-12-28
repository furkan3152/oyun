using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;
namespace OneWatching.World
{
    /// <summary>The meshes are made for the rooms around him only, a little in every frame, and thrown away when the rooms go to sleep: all at once would be 350 MB on a computer and 190 on a phone. Until a room is done its things are drawn one by one, so nothing is ever missing.</summary>
    sealed partial class Merged
    {
        /** milliseconds a frame may give to it */ const double Slice = 3.0; /** the same on a computer while the building has just been made */ const double FirstSlice = 8.0; const float First = 20f; /** no mesh gets larger than this: one is made in one go, and its numbers fit into 16 bits */ const int LeanVertices = 60000; /** seconds after the start in which only rooms in view are done: the others may fall asleep */ const float Patience = 8f;
        sealed class Room { public readonly List<(Material look, int kind, List<(Part p, int sub)> l)> Groups = new(); public readonly HashSet<Part> Parts = new(); public readonly List<Chunk> Made = new(); /** 0 one by one, 1 being made, 2 joined */ public int State; public IEnumerator<int> Work; }
        Room[] rooms; int job = -1; float born; readonly HashSet<Renderer> joined = new(); /** rooms that are joined now */ public int Ready { get { int n = 0; if (rooms != null) foreach (var r in rooms) if (r.State == 2) n++; return n; } }
        bool Loose(int zone) => rooms != null && rooms[zone].State < 2;

        void Later(Dictionary<(int zone, Material look, int cell, int kind), List<(Part p, int sub)>> groups)
        {
            rooms = new Room[mall.Renderers.Length]; for (int i = 0; i < rooms.Length; i++) rooms[i] = new Room(); born = Time.realtimeSinceStartup;
            foreach (var (k, l) in groups) { rooms[k.zone].Groups.Add((k.look, k.kind, l)); foreach (var (p, _) in l) rooms[k.zone].Parts.Add(p); }
            for (int i = 0; i < rooms.Length; i++) foreach (var p in rooms[i].Parts) mall.Renderers[i].Add(p.R); sources.Clear(); cuts.Clear(); lesser.Clear();
        }
        IEnumerable<int> All(int zone) { foreach (var (look, kind, l) in rooms[zone].Groups) foreach (int n in Join(zone, look, kind, l, LeanVertices)) yield return n; }
        // What is in view first, then what is awake.
        int Next()
        {
            int best = -1; bool early = Time.realtimeSinceStartup - born < Patience; for (int i = 0; i < rooms.Length; i++) if (rooms[i].State == 0 && rooms[i].Groups.Count > 0 && mall.Awake.Has(i)) { if (mall.Seen.Has(i)) return i; if (best < 0 && !early) best = i; } return best;
        }
        void Step()
        {
            if (job < 0 || rooms[job].State != 1) { job = Next(); if (job < 0) return; rooms[job].State = 1; rooms[job].Work = All(job).GetEnumerator(); }
            var r = rooms[job]; double until = Time.realtimeSinceStartupAsDouble + (Tiers.Now.Lean || Time.realtimeSinceStartup - born > First ? Slice : FirstSlice) / 1000;
            do { int had = chunks.Count; bool more = r.Work.MoveNext(); for (int i = had; i < chunks.Count; i++) { chunks[i].R.enabled = false; r.Made.Add(chunks[i]); } if (!more) { Finish(job); return; } if (r.Work.Current < 0) return; } while (Time.realtimeSinceStartupAsDouble < until);
        }
        /// <summary>All rooms in view at once, for the picture tool: a jerk is no matter there.</summary>
        public void JoinNow() { if (apart) return; while (job >= 0 || Next() is var n && n >= 0 && mall.Seen.Has(n)) { Step(); if (job >= 0 && rooms[job].Work is { Current: < 0 }) System.Threading.Thread.Sleep(1); } }
        void Finish(int zone)
        {
            var r = rooms[zone]; joined.Clear(); foreach (var p in r.Parts) { if (!p.Out) Note(p); if (p.Out) foreach (var q in p.In) Write(p, q, false); else { p.R.enabled = p.R.forceRenderingOff = true; joined.Add(p.R); Clear(p, true); } }
            mall.Renderers[zone].RemoveAll(joined.Contains); foreach (var c in r.Made) c.R.enabled = true; r.State = 2; r.Work = null; job = -1; joined.Clear(); sources.Clear(); cuts.Clear();
        }
        /// <summary>The room sleeps: its meshes go, its things are ready to be drawn by themselves when it wakes.</summary>
        int Drop(int zone)
        {
            var r = rooms[zone]; if (r.State == 0) return 0; bool was = r.State == 2; r.State = 0; r.Work = null; if (job == zone) job = -1; int n = r.Made.Count;
            foreach (var c in r.Made) { Vertices -= c.M.vertexCount; Bytes -= c.Bytes; Object.Destroy(c.M); Object.Destroy(c.R.gameObject); } if (n > 0) { chunks.RemoveAll(c => c.Zone == zone); r.Made.Clear(); }
            foreach (var p in r.Parts) { p.In.Clear(); Clear(p, false); if (was && !p.Out && p.R) { p.R.enabled = false; p.R.forceRenderingOff = !mall.Seen.Has(zone); mall.Renderers[zone].Add(p.R); } } sources.Clear(); cuts.Clear(); return n;
        }
        // Whether a thing still stands where it stood, while it is drawn by itself anyway. In a room that sleeps nobody can tell: everything there is switched off.
        void Note(Part p) { if (!mall.Awake.Has(p.Zone)) return; bool same = Same(p); if (same != p.Out) return; p.Out = !same; Released += same ? -1 : 1; }
    }
}
