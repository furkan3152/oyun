using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;
namespace OneWatching
{
    /// <summary>Every generated art and audio asset by name. The asset itself is written by Editor/CatalogBuilder; id = file name without extension.
    /// Animation clips inside a model are listed under their clip name and under "model@clip".</summary>
    public sealed class AssetCatalog : ScriptableObject
    {
        [Serializable] public struct Entry { public string Id; public Object Asset; }
        /// <summary>The same, but read from the package only when somebody asks for it: how a phone gets its assets. File is a small holder in a Resources folder.</summary>
        [Serializable] public struct Part { public string Id, Type, File; }
        [SerializeField] List<Entry> entries = new(); [SerializeField] List<Part> parts = new(); [SerializeField] int lastChapter; /** 0: the package holds the whole game. Otherwise the last chapter a test package holds, see Core/TestPart.cs */ public static int LastChapter { get { Load(); return instance ? instance.lastChapter : 0; } }
        public const string ResourceName = "AssetCatalog", /** models of rooms are listed as "room:<id>" as well */ RoomPrefix = "room:";

        static AssetCatalog instance; static bool loaded;
        static readonly Dictionary<string, List<Object>> map = new(StringComparer.OrdinalIgnoreCase);
        static readonly HashSet<string> warned = new();
        sealed class Waiting { public Type Type; public string File; public Object Asset; } static readonly Dictionary<string, List<Waiting>> waiting = new(StringComparer.OrdinalIgnoreCase);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() { instance = null; loaded = false; map.Clear(); warned.Clear(); waiting.Clear(); }

        static void Load()
        {
            if (loaded) return; loaded = true;
            instance = Resources.Load<AssetCatalog>(ResourceName);
            if (instance == null) { Debug.LogWarning("AssetCatalog: no catalog asset; run OneWatching/Rebuild Asset Catalog. Art and audio will be missing."); return; }
            foreach (var e in instance.entries) if (e.Asset != null) Add(e.Id, e.Asset);
            foreach (var p in instance.parts) { var t = KindOf(p.Type); if (t == null) { Debug.LogWarning($"AssetCatalog: '{p.Id}' is a {p.Type}, which this build does not know"); continue; } if (!waiting.TryGetValue(p.Id, out var l)) waiting[p.Id] = l = new List<Waiting>(1); l.Add(new Waiting { Type = t, File = p.File }); }
        }
        static readonly Type[] kinds = { typeof(GameObject), typeof(Texture2D), typeof(Material), typeof(AudioClip), typeof(AnimationClip), typeof(TextAsset), typeof(Shader), typeof(ComputeShader), typeof(Font), typeof(Mesh), typeof(Cubemap), typeof(Texture2DArray), typeof(Texture3D), typeof(RenderTexture), typeof(UnityEngine.UIElements.StyleSheet), typeof(UnityEngine.UIElements.VisualTreeAsset), typeof(UnityEngine.UIElements.PanelSettings), typeof(UnityEngine.TextCore.Text.FontAsset) };
        /// <summary>The types a part can have, by name. Null for any other.</summary>
        public static Type KindOf(string name) { foreach (var t in kinds) if (t.Name == name) return t; return null; }
        static bool Fits(Type want, Type have) => want.IsAssignableFrom(have) || have == typeof(GameObject) && typeof(Component).IsAssignableFrom(want);
        static List<Waiting> Parts(string id) => waiting.Count == 0 ? null : waiting.TryGetValue(id, out var l) || waiting.TryGetValue(Normalize(id), out l) ? l : null;
        static T FromParts<T>(string id) where T : Object
        {
            var l = Parts(id); if (l == null) return null;
            foreach (var w in l)
            {
                if (!Fits(typeof(T), w.Type)) continue; if (w.Asset == null) { var h = Resources.Load<AssetPart>(w.File); w.Asset = h ? h.Asset : null; if (w.Asset == null) { if (warned.Add(w.File)) Debug.LogWarning($"AssetCatalog: '{id}' is listed but not in this build"); continue; } }
                if (w.Asset is T t) return t; if (w.Asset is GameObject g && g.TryGetComponent(typeof(T), out var c)) return c as T;
            }
            return null;
        }
        /// <summary>Reads one asset ahead of time without stopping the game. Null when there is nothing to wait for.</summary>
        public static ResourceRequest Ahead(string id) { Load(); var l = Parts(id); if (l != null) foreach (var w in l) if (w.Asset == null) { var r = Resources.LoadAsync<AssetPart>(w.File); r.completed += _ => { if (r.asset is AssetPart h && w.Asset == null) w.Asset = h.Asset; }; return r; } return null; }
        /// <summary>Forgets what was read on demand. What nobody uses any more leaves the memory; the rest is found again when it is asked for. Does nothing where everything is always loaded.</summary>
        public static AsyncOperation Trim() { if (waiting.Count == 0) return null; foreach (var l in waiting.Values) foreach (var w in l) w.Asset = null; return Resources.UnloadUnusedAssets(); }
        static void Add(string id, Object asset) { if (!map.TryGetValue(id, out var l)) map[id] = l = new List<Object>(1); if (!l.Contains(asset)) l.Add(asset); }
        static T Pick<T>(List<Object> l) where T : Object
        {
            for (int i = 0; i < l.Count; i++) if (l[i] is T t) return t;
            if (typeof(Component).IsAssignableFrom(typeof(T)))
                for (int i = 0; i < l.Count; i++) if (l[i] is GameObject g && g.TryGetComponent(typeof(T), out var c)) return c as T;
            return null;
        }

        /// <summary>The asset with this id and type, or null when it does not exist. A path or an extension in the id is ignored.</summary>
        public static T Get<T>(string id) where T : Object
        {
            if (string.IsNullOrEmpty(id)) return null;
            Load();
            if (!map.TryGetValue(id, out var l) && !map.TryGetValue(Normalize(id), out l)) return FromParts<T>(id);
            return Pick<T>(l) ?? FromParts<T>(id);
        }
        /// <summary>Same as Get, but logs one warning per missing id.</summary>
        public static T Need<T>(string id) where T : Object
        {
            var a = Get<T>(id);
            if (a == null && warned.Add(typeof(T).Name + ":" + id)) Debug.LogWarning($"AssetCatalog: missing {typeof(T).Name} '{id}'");
            return a;
        }
        public static bool Has<T>(string id) where T : Object { if (string.IsNullOrEmpty(id)) return false; Load(); var l = Parts(id); if (l != null) foreach (var w in l) if (typeof(T).IsAssignableFrom(w.Type)) return true; return Get<T>(id) != null; }
        /// <summary>All assets of a type whose id starts with the prefix, sorted by id (e.g. footstep_tile_01, _02 ...). Allocates: cache the result.</summary>
        public static List<T> All<T>(string prefix) where T : Object
        {
            Load(); var ids = new List<string>();
            foreach (var k in map.Keys) if (k.StartsWith(prefix ?? "", StringComparison.OrdinalIgnoreCase) && Pick<T>(map[k]) != null) ids.Add(k);
            foreach (var (k, l) in waiting) if (k.StartsWith(prefix ?? "", StringComparison.OrdinalIgnoreCase) && !ids.Contains(k) && l.Exists(w => typeof(T).IsAssignableFrom(w.Type))) ids.Add(k);
            ids.Sort(StringComparer.Ordinal);
            var r = new List<T>(ids.Count); foreach (var k in ids) if (Get<T>(k) is { } a) r.Add(a); return r;
        }
        /// <summary>Adds an asset made at run time (a render texture, a procedural clip) so others can find it by name. The newest one wins.</summary>
        public static void Register(string id, Object asset)
        {
            if (string.IsNullOrEmpty(id) || asset == null) return;
            Load(); if (!map.TryGetValue(id, out var l)) map[id] = l = new List<Object>(1);
            l.RemoveAll(o => o == null || o.GetType() == asset.GetType()); l.Insert(0, asset);
        }
        public static string Normalize(string id)
        {
            int s = Math.Max(id.LastIndexOf('/'), id.LastIndexOf('\\')); if (s >= 0) id = id.Substring(s + 1);
            int d = id.LastIndexOf('.'); return d > 0 ? id.Substring(0, d) : id;
        }
        public int Count => entries.Count + parts.Count; public IReadOnlyList<Part> OnDemand => parts; public IReadOnlyList<Entry> Entries => entries;
#if UNITY_EDITOR
        /// <summary>Editor only: replaces the whole table.</summary>
        public void SetEntries(List<Entry> list, List<Part> later = null, int last = 0) { entries = list; parts = later ?? new(); lastChapter = last; }
        public static void Reload() { ResetStatics(); }
#endif
    }
}
