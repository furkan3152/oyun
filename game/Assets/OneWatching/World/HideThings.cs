using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using Object = UnityEngine.Object;
namespace OneWatching.World
{
    /// <summary>What he drags along when he shifts inside a hiding place: a carton, a hamper on wheels, a tent, a sheet with whatever is under it. It stays where he left it until the run or the scene starts again.</summary>
    public sealed class HideThings
    {
        /// <summary>Light enough for one man on his knees. A shed, a crate, a castle and a kennel stay where they are.</summary>
        public static bool Moves(string type) => type is "tv_carton" or "box_furniture" or "laundry_hamper" or "play_tent" or "bench_sheeted" or "tall_sheeted"; public const float Near = .6f;
        /// <summary>The prop of a hiding place that can move, or null.</summary>
        public static Layout.PropDef Of(Layout l, Layout.Anchor a)
        {
            if (a == null || a.Family is not ("box" or "sheet")) return null; Layout.PropDef best = null; float d = Near * Near; foreach (var p in l.Props) { if (!Moves(p.Type) || Mathf.Abs(p.Pos.y - a.Pos.y) > 1f) continue; float x = p.Pos.x - a.Pos.x, z = p.Pos.z - a.Pos.z, q = x * x + z * z; if (q < d) { d = q; best = p; } } return best;
        }
        readonly Dictionary<string, (Transform t, Vector3 home)> all = new(StringComparer.Ordinal); int seen;
        internal HideThings(MallScene m) { seen = HidePlaces.Version; foreach (var a in m.Layout.Hide.Values) if (Of(m.Layout, a) is { Id: { } id } && m.Props.TryGetValue(id, out var g) && g) all[a.Id] = (g.transform, g.transform.position); }
        public GameObject this[string hide] => hide != null && all.TryGetValue(hide, out var x) && x.t ? x.t.gameObject : null;
        public void Tick()
        {
            if (seen == HidePlaces.Version) return; seen = HidePlaces.Version; foreach (var (id, (t, home)) in all) { if (!t) continue; var to = home + HidePlaces.MovedBy(id); if (t.position == to) continue; t.position = to; Walked(t, to != home); }
        }
        /// <summary>Where it stands now nobody walks through it. The plan of the floor knows only its first place.</summary>
        static void Walked(Transform t, bool on)
        {
            if (!t.TryGetComponent<NavMeshObstacle>(out var o)) { if (!on || !t.TryGetComponent<BoxCollider>(out var c)) return; var b = new Bounds(c.center, c.size); foreach (var x in t.GetComponents<BoxCollider>()) b.Encapsulate(new Bounds(x.center, x.size)); o = t.gameObject.AddComponent<NavMeshObstacle>(); o.shape = NavMeshObstacleShape.Box; o.center = b.center; o.size = b.size; o.carving = true; } o.enabled = on;
        }
    }

    /// <summary>Nobody has stood on the plinths for years. From the third time he hides on one, somebody dusts them before he comes; never while he looks.</summary>
    sealed class PlinthDust
    {
        sealed class Plinth { public Renderer R; public Material[] Clean, Dusty; public bool IsClean; }
        readonly List<Plinth> all = new(); readonly Dictionary<Material, Material> dusty = new(); float next; static readonly Color dust = new(.62f, .6f, .56f);
        public bool Has(GameObject g) { foreach (var p in all) if (p.R && p.R.transform.IsChildOf(g.transform)) return true; return false; }
        public PlinthDust(MallScene m)
        {
            foreach (var p in m.Layout.Props) if (p.Type != null && (p.Type == "plinth_pose" || p.Type.StartsWith("pedestal_", StringComparison.Ordinal)) && p.Id != null && m.Props.TryGetValue(p.Id, out var g) && g) foreach (var r in g.GetComponentsInChildren<Renderer>(true))
            {
                var clean = r.sharedMaterials; var old = new Material[clean.Length]; for (int i = 0; i < clean.Length; i++) old[i] = Old(clean[i]); r.sharedMaterials = old; all.Add(new Plinth { R = r, Clean = clean, Dusty = old });
            }
        }
        Material Old(Material m)
        {
            if (!m || !m.HasProperty(Sh.BaseColor) || !m.HasProperty(Sh.Smoothness)) return m; if (dusty.TryGetValue(m, out var d)) return d; d = new Material(m) { name = m.name + "_dusty" }; var c = m.GetColor(Sh.BaseColor); d.SetColor(Sh.BaseColor, Color.Lerp(c, dust * c.maxColorComponent, .4f)); d.SetFloat(Sh.Smoothness, m.GetFloat(Sh.Smoothness) * .3f); return dusty[m] = d;
        }
        /// <param name="now">at once: a scene is being put up</param>
        public void Tick(float dt, bool clean, bool now) { if (!now && (next -= dt) > 0f) return; next = 1f; foreach (var p in all) if (p.IsClean != clean && p.R && (now || !p.R.isVisible)) { p.IsClean = clean; p.R.sharedMaterials = clean ? p.Clean : p.Dusty; } }
        public void Dispose() { foreach (var m in dusty.Values) if (m) Object.Destroy(m); }
    }
}
