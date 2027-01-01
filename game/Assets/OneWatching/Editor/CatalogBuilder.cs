using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;
namespace OneWatching.EditorTools
{
    /// <summary>Writes Resources/AssetCatalog.asset: everything under Assets/Art and Assets/Audio, listed by file name.</summary>
    public static class CatalogBuilder
    {
        public const string Folder = "Assets/OneWatching/Resources", AssetPath = Folder + "/" + AssetCatalog.ResourceName + ".asset";

        [MenuItem("OneWatching/Rebuild Asset Catalog", priority = 20)] static void Menu() => Rebuild(true);

        /// <summary>Returns the problems found: two assets of the same type and name.</summary>
        public static List<string> Rebuild(bool log)
        {
            var entries = new List<AssetCatalog.Entry>(); var seen = new Dictionary<(string, Type), string>(); var problems = new List<string>();
            var roots = new[] { ArtNames.Art.TrimEnd('/'), ArtNames.Audio.TrimEnd('/') }.Where(AssetDatabase.IsValidFolder).ToArray();
            if (roots.Length > 0) foreach (var path in AssetDatabase.FindAssets("", roots).Select(AssetDatabase.GUIDToAssetPath).Distinct().OrderBy(IsRoom).ThenBy(p => p, StringComparer.Ordinal))
            {
                if (AssetDatabase.IsValidFolder(path) || path.Contains("/Licenses/") || path.EndsWith(".md", StringComparison.OrdinalIgnoreCase) || PhoneContent.Unasked(path)) continue; string id = Path.GetFileNameWithoutExtension(path); var main = AssetDatabase.LoadMainAssetAtPath(path); if (main == null) continue;
                bool room = IsRoom(path); if (Wanted(main)) { if (room) Add(AssetCatalog.RoomPrefix + id, main, path, true); Add(id, main, path, !room); }
                if (main is GameObject) foreach (var c in AssetDatabase.LoadAllAssetsAtPath(path).OfType<AnimationClip>().Where(c => !c.name.StartsWith("__preview__", StringComparison.Ordinal)).OrderBy(c => c.name, StringComparer.Ordinal)) { Add(id + "@" + c.name, c, path, true); Add(c.name, c, path, false); }
            }
            PhoneContent.Clean(); Directory.CreateDirectory(Folder); var cat = AssetDatabase.LoadAssetAtPath<AssetCatalog>(AssetPath); bool made = cat == null; if (made) cat = ScriptableObject.CreateInstance<AssetCatalog>();
            if (made || cat.OnDemand.Count > 0 || !Same(cat.Entries, entries)) { cat.SetEntries(entries); if (made) AssetDatabase.CreateAsset(cat, AssetPath); else EditorUtility.SetDirty(cat); AssetDatabase.SaveAssetIfDirty(cat); }
            AssetCatalog.Reload(); foreach (var p in problems) Debug.LogWarning("Catalog: " + p); if (log) Debug.Log($"Catalog: {entries.Count} assets, {problems.Count} problems"); return problems;

            void Add(string name, Object a, string path, bool complain)
            {
                var key = (name.ToLowerInvariant(), a.GetType()); if (seen.TryGetValue(key, out var first)) { if (complain) problems.Add($"'{name}' exists twice as {a.GetType().Name}: {first} and {path}. The first one is used."); return; }
                seen[key] = path; entries.Add(new AssetCatalog.Entry { Id = name, Asset = a });
            }
        }
        /// <summary>Models of rooms come last and have a name of their own: a thing may be called like the room it stands in.</summary>
        public static bool IsRoom(string path) => path.StartsWith(ArtNames.Art + "Env/", StringComparison.Ordinal) && path.EndsWith(".fbx", StringComparison.OrdinalIgnoreCase);
        static bool Wanted(Object o) => o is GameObject or Texture or Material or AudioClip or AnimationClip or TextAsset or Shader or ComputeShader or Font or Mesh or UnityEngine.UIElements.StyleSheet or UnityEngine.UIElements.VisualTreeAsset or UnityEngine.UIElements.PanelSettings or UnityEngine.TextCore.Text.FontAsset;
        static bool Same(IReadOnlyList<AssetCatalog.Entry> a, List<AssetCatalog.Entry> b) { if (a.Count != b.Count) return false; for (int i = 0; i < b.Count; i++) if (a[i].Id != b[i].Id || a[i].Asset != b[i].Asset) return false; return true; }
    }
}
