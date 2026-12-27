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
        [SerializeField] List<Entry> entries = new();
        public const string ResourceName = "AssetCatalog", /** models of rooms are listed as "room:<id>" as well */ RoomPrefix = "room:";

        static AssetCatalog instance; static bool loaded;
        static readonly Dictionary<string, List<Object>> map = new(StringComparer.OrdinalIgnoreCase);
        static readonly HashSet<string> warned = new();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() { instance = null; loaded = false; map.Clear(); warned.Clear(); }

        static void Load()
        {
            if (loaded) return; loaded = true;
            instance = Resources.Load<AssetCatalog>(ResourceName);
            if (instance == null) { Debug.LogWarning("AssetCatalog: no catalog asset; run OneWatching/Rebuild Asset Catalog. Art and audio will be missing."); return; }
            foreach (var e in instance.entries) if (e.Asset != null) Add(e.Id, e.Asset);
        }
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
            if (!map.TryGetValue(id, out var l) && !map.TryGetValue(Normalize(id), out l)) return null;
            return Pick<T>(l);
        }
        /// <summary>Same as Get, but logs one warning per missing id.</summary>
        public static T Need<T>(string id) where T : Object
        {
            var a = Get<T>(id);
            if (a == null && warned.Add(typeof(T).Name + ":" + id)) Debug.LogWarning($"AssetCatalog: missing {typeof(T).Name} '{id}'");
            return a;
        }
        public static bool Has<T>(string id) where T : Object => Get<T>(id) != null;
        /// <summary>All assets of a type whose id starts with the prefix, sorted by id (e.g. footstep_tile_01, _02 ...). Allocates: cache the result.</summary>
        public static List<T> All<T>(string prefix) where T : Object
        {
            Load(); var ids = new List<string>();
            foreach (var k in map.Keys) if (k.StartsWith(prefix ?? "", StringComparison.OrdinalIgnoreCase) && Pick<T>(map[k]) != null) ids.Add(k);
            ids.Sort(StringComparer.Ordinal);
            var r = new List<T>(ids.Count); foreach (var k in ids) r.Add(Pick<T>(map[k])); return r;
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
        public int Count => entries.Count; public IReadOnlyList<Entry> Entries => entries;
#if UNITY_EDITOR
        /// <summary>Editor only: replaces the whole table.</summary>
        public void SetEntries(List<Entry> list) { entries = list; }
        public static void Reload() { ResetStatics(); }
#endif
    }
}
