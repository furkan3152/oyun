using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
namespace OneWatching
{
    /// <summary>The cones of the upper street. What he knocks over for fun at half past ten lies there for the rest of the night, and he will run through it at five in the morning.</summary>
    public static class LapCones
    {
        /// <summary>"cone_3:-16.8:5:8.2:40;..." : which, where it lies, and which way it points.</summary>
        public const string Down = "cones_down"; const string Type = "traffic_cone"; const float Low = 0.16f;
        /// <summary>Puts every fallen cone back on its side. For the Setup of any scene that happens up there.</summary>
        public static void Lie(StoryContext c)
        {
            var down = Fallen(c); if (G.Layout != null) foreach (var p in G.Layout.Props) if (p.Type == Type && p.Id != null && p.Id.StartsWith("cone_", StringComparison.Ordinal) && !down.Exists(d => d.id == p.Id) && G.World?.Prop(p.Id) is { } up && up && up.transform.up.y < 0.7f) { up.transform.SetPositionAndRotation(p.Pos, Quaternion.Euler(0, p.Yaw, 0)); Solid(up, true); } // a fall that was taken back
            foreach (var (id, at, yaw) in down) { var go = G.World?.Prop(id); if (!go) go = c.Spawn(Type, at, yaw, id, keep: true); if (go) Topple(go, at, yaw); }
        }
        /// <summary>Where they lie.</summary>
        public static List<(string id, Vector3 at, float yaw)> Fallen(StoryContext c)
        {
            var l = new List<(string, Vector3, float)>(); foreach (var one in c.Get(Down, "").Split(';', StringSplitOptions.RemoveEmptyEntries)) { var f = one.Split(':'); if (f.Length == 5 && F(f[1], out float x) && F(f[2], out float y) && F(f[3], out float z) && F(f[4], out float yaw)) l.Add((f[0], new Vector3(x, y, z), yaw)); } return l;
        }
        static bool F(string s, out float v) => float.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out v);
        internal static void Save(StoryContext c, List<Cone> cones) { var l = new List<string>(); foreach (var k in cones) if (k.Down && k.Go) l.Add(FormattableString.Invariant($"{k.Go.name}:{k.At.x:0.00}:{k.At.y:0.00}:{k.At.z:0.00}:{k.Yaw:0}")); c.Set(Down, string.Join(";", l)); }
        /// <summary>One that has fallen later in the night, or that somebody has put on its feet again (yaw null): the scenes after this one, and a night that is loaded, find it like that.</summary>
        internal static void Now(StoryContext c, GameObject go, float? yaw = null)
        {
            if (!go) return; var l = new List<string>(); foreach (var one in c.Get(Down, "").Split(';', StringSplitOptions.RemoveEmptyEntries)) if (!one.StartsWith(go.name + ":", StringComparison.Ordinal)) l.Add(one);
            if (yaw is float y) { var at = go.transform.position; l.Add(FormattableString.Invariant($"{go.name}:{at.x:0.00}:{at.y - Low:0.00}:{at.z:0.00}:{y:0}")); } c.Set(Down, string.Join(";", l));
        }
        /// <summary>On its side nobody trips over it; it only tells.</summary>
        internal static void Topple(GameObject go, Vector3 at, float yaw) { Solid(go, false); go.transform.SetPositionAndRotation(at + Vector3.up * Low, Quaternion.Euler(0, yaw, 0) * Quaternion.Euler(84f, 0, 20f)); }
        internal static void Solid(GameObject go, bool solid) { foreach (var k in go.GetComponentsInChildren<Collider>(true)) k.enabled = solid; foreach (var o in go.GetComponentsInChildren<UnityEngine.AI.NavMeshObstacle>(true)) o.enabled = solid; }

        internal sealed class Cone
        {
            public GameObject Go; public Vector3 At; public float Yaw; public bool Down, Race; /** how near he came without touching it, in the race */ public float Near = 9f; Quaternion up; Vector3 stood;
            public Cone(GameObject go, bool race) { Go = go; At = stood = go.transform.position; up = go.transform.rotation; Race = race; }
            public bool Touch(Vector3 me, in ScooterBody b)
            {
                if (Down || !Go) return false; var d = At - me; if (Mathf.Abs(d.y) > 1.5f) return false; d.y = 0; float q = d.sqrMagnitude; if (Race) Near = Mathf.Min(Near, q); if (q > 0.5f || Mathf.Abs(b.Speed) < 0.8f) return false;
                Down = true; At = stood + b.Forward * 1.1f + Vector3.Cross(Vector3.up, b.Forward) * (Vector3.Dot(d, Quaternion.Euler(0, 90f, 0) * b.Forward) > 0f ? 0.5f : -0.5f); Yaw = b.Yaw; Topple(Go, At, Yaw); return true;
            }
            /// <summary>Somebody has kept the place tidy: it stands where it lay.</summary>
            public void PutBack(Vector3? place = null) { Down = false; Vector3 to = place ?? new Vector3(At.x, stood.y, At.z); At = stood = to; if (!Go) return; Go.transform.SetPositionAndRotation(to, up); Solid(Go, true); }
        }
        /// <summary>The twenty that stand along the upper street, and four in a line between the tables of the food court, where somebody has had the same idea before him.</summary>
        internal static List<Cone> Take(StoryContext c)
        {
            var l = new List<Cone>(); for (int n = 1; n <= 20; n++) if (G.World?.Prop("cone_" + n) is { } go && go) l.Add(new Cone(go, false));
            var way = new List<Vector3>(); Vector3 a = StoryContext.Pos("food_center"), b = StoryContext.Pos("gallery_s"); if (G.World == null || !G.World.TryPath(a, b, way) || way.Count < 2) { way.Clear(); way.Add(a); way.Add(b); }
            for (int n = 0; n < 4; n++) { float want = 1.8f + n * 2.3f; for (int i = 1; i < way.Count; i++) { float d = Vector3.Distance(way[i - 1], way[i]); if (want > d) { want -= d; continue; } if (d < 0.01f) continue; if (c.Spawn(Type, Vector3.Lerp(way[i - 1], way[i], want / d), n * 47f, "race_cone_" + n, keep: true) is { } go && go) l.Add(new Cone(go, true)); break; } }
            return l;
        }
        /// <summary>Between all four without touching one.</summary>
        internal static bool Clean(List<Cone> cones) { int n = 0; foreach (var k in cones) if (k.Race) { if (k.Down || k.Near > 3.6f) return false; n++; } return n > 0; }
        internal static void Again(List<Cone> cones) { foreach (var k in cones) k.Near = 9f; }
    }
}
