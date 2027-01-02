using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
namespace OneWatching.World
{
    /// <summary>Walkable surface, made at load from the same boxes as the collision. Doors that can be opened by hand are open to paths; locked ones and closed shutters cut the surface.</summary>
    sealed class Nav
    {
        readonly MallScene mall; NavMeshData data; NavMeshDataInstance instance; readonly NavMeshPath path = new(); Vector3[] corners = new Vector3[128]; readonly System.Func<string, bool> pass; AsyncOperation job; bool closed; readonly Dictionary<string, NavMeshLinkInstance> ladders = new(); public bool Ready { get; private set; }
        public Nav(MallScene m) { mall = m; pass = id => mall.Doors.TryGetValue(id, out var d) ? d.Passable && (d.Front == null || d.Front.Passable) : !mall.Folded.Contains(id); }
        public void Build()
        {
            var src = new List<NavMeshBuildSource>(mall.Solids.Count); foreach (var s in Solids.ForFeet(mall.Layout, mall.Solids)) { if (s.Kind is "roof" or "skylight") continue; src.Add(new NavMeshBuildSource { shape = NavMeshBuildSourceShape.Box, size = s.Size, transform = Matrix4x4.TRS(s.Center, s.Rot, Vector3.one), area = s.Walkable ? 0 : 1 }); }
            var set = NavMesh.GetSettingsByIndex(0); set.agentRadius = .3f; set.agentHeight = 1.7f; set.agentSlope = 45; set.agentClimb = .35f; set.minRegionArea = 1.5f; set.overrideVoxelSize = true; set.voxelSize = .1f; set.overrideTileSize = true; set.tileSize = 128;
            var all = new Bounds(); bool any = false; foreach (var r in mall.Layout.Rooms.Values) if (!any) { all = r.Bounds; any = true; } else all.Encapsulate(r.Bounds); all.Expand(2); data = new NavMeshData(set.agentTypeID) { name = "Mall" }; instance = NavMesh.AddNavMeshData(data); job = NavMeshBuilder.UpdateNavMeshDataAsync(data, set, src, all); if (job == null) { Sh.Once("the walkable surface could not be built; paths use the room map"); return; }
            job.completed += _ => { if (closed) return; Ready = NavMesh.SamplePosition(mall.Layout.Has("atrium_center") ? mall.Layout.Get("atrium_center").Pos : all.center, out var hit, 2, NavMesh.AllAreas); if (!Ready) Sh.Once("the walkable surface came out empty; paths use the room map"); };
        }
        /// <summary>A ladder that hangs down is a way for whoever can climb: the path has a corner at its foot and one at its head. The lift is not for them.</summary>
        public void Ladder(string id, Vector3 a, Vector3 b, float seconds, bool down)
        {
            if (ladders.Remove(id, out var old)) NavMesh.RemoveLink(old); if (!down) return; var l = new NavMeshLinkData { startPosition = a, endPosition = b, width = 0, costModifier = Mathf.Max(1, seconds * 2.5f / Mathf.Max(1, (a - b).magnitude)), bidirectional = true, area = LadderArea, agentTypeID = NavMesh.GetSettingsByIndex(0).agentTypeID }; ladders[id] = NavMesh.AddLink(l);
        }
        const int LadderArea = 3;
        public bool TryPath(Vector3 a, Vector3 b, List<Vector3> result, bool climbs = true)
        {
            int ways = climbs ? NavMesh.AllAreas : NavMesh.AllAreas & ~(1 << LadderArea);
            result.Clear(); if (!Ready) return mall.Rooms.Route(mall.Zone(a + Vector3.up * .3f), mall.Zone(b + Vector3.up * .3f), a, b, pass, result);
            if (!NavMesh.SamplePosition(a, out var from, 1.4f, ways) || !NavMesh.SamplePosition(b, out var to, 1.4f, ways) || !NavMesh.CalculatePath(from.position, to.position, ways, path)) return false;
            if (path.status == NavMeshPathStatus.PathPartial)
            {
                // From the shops up to the roof the search runs out of room and ends right under the place: from there on it is found.
                int k = Corners(); if (k < 2) return false; for (int i = 0; i < k; i++) result.Add(corners[i]); var half = corners[k - 1];
                if ((half - from.position).sqrMagnitude < 9f || !NavMesh.CalculatePath(half, to.position, ways, path) || path.status != NavMeshPathStatus.PathComplete) { result.Clear(); return false; }
            }
            else if (path.status != NavMeshPathStatus.PathComplete) return false;
            int n = Corners(); for (int i = 0; i < n; i++) result.Add(corners[i]); return n > 0;
        }
        int Corners() { int n = path.GetCornersNonAlloc(corners); while (n == corners.Length) { corners = new Vector3[n * 2]; n = path.GetCornersNonAlloc(corners); } return n; }
        public void Dispose() { closed = true; foreach (var l in ladders.Values) NavMesh.RemoveLink(l); ladders.Clear(); if (job != null && !job.isDone && data) NavMeshBuilder.Cancel(data); instance.Remove(); if (data) Object.Destroy(data); }
    }
}
