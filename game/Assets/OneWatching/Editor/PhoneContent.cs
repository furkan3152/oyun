using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;
using Object = UnityEngine.Object;
namespace OneWatching.EditorTools
{
    /// <summary>Arranges the assets for a phone while it is being built. On the desktop the catalog names every asset and all of them are loaded at the start. Here each gets a small holder of its own among the resources and is read when it is asked for.
    /// The files of StreamingAssets, which a phone cannot open, are copied next to them. Everything made here is removed again by the next Rebuild of the catalog.</summary>
    public static class PhoneContent
    {
        public const string Folder = CatalogBuilder.Folder + "/Parts", Texts = CatalogBuilder.Folder + "/" + Shipped.Folder; const string Source = "Assets/StreamingAssets";

        /// <summary>Call after the catalog was rebuilt, just before the build. CatalogBuilder.Rebuild brings back the catalog of the desktop.</summary>
        /// <param name="last">0: everything. Otherwise the last chapter of a package for tests: what only later chapters use stays out, and Core/TestPart.cs ends the story there.</param>
        public static void Pack(int last = 0)
        {
            var cat = AssetDatabase.LoadAssetAtPath<AssetCatalog>(CatalogBuilder.AssetPath); if (cat == null || cat.Entries.Count == 0) throw new BuildFailedException("no catalog to pack"); var stay = new List<AssetCatalog.Entry>(); var parts = new List<AssetCatalog.Part>(); var known = new Dictionary<Object, string>(); var all = new List<AssetCatalog.Entry>(cat.Entries);
            int left = 0; Clean(); Directory.CreateDirectory(Folder); AssetDatabase.Refresh();
            AssetDatabase.StartAssetEditing();
            try
            {
                foreach (var e in all)
                {
                    if (e.Asset == null) continue; if (LaterOnly(AssetDatabase.GetAssetPath(e.Asset), last)) { left++; continue; } string type = e.Asset.GetType().Name; if (AssetCatalog.KindOf(type) == null || e.Asset is Shader or ComputeShader) { stay.Add(e); continue; }
                    if (!known.TryGetValue(e.Asset, out var file)) { known[e.Asset] = file = "p" + known.Count.ToString("00000"); var h = ScriptableObject.CreateInstance<AssetPart>(); h.Asset = e.Asset; AssetDatabase.CreateAsset(h, $"{Folder}/{file}.asset"); }
                    parts.Add(new AssetCatalog.Part { Id = e.Id, Type = type, File = "Parts/" + file });
                }
                foreach (var f in Directory.GetFiles(Source, "*.json", SearchOption.AllDirectories)) { string to = Path.Combine(Texts, Path.GetRelativePath(Source, f)); Directory.CreateDirectory(Path.GetDirectoryName(to)); File.Copy(f, to, true); }
            }
            finally { AssetDatabase.StopAssetEditing(); }
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport); cat.SetEntries(stay, parts, last); EditorUtility.SetDirty(cat); AssetDatabase.SaveAssets(); Debug.Log($"Phone content: {parts.Count} names in {known.Count} parts, {stay.Count} always loaded" + (last > 0 ? $"; only up to chapter {last}, {left} names left out" : ""));
        }
        /** who comes on only after chapter 1, by folder */ static readonly string[] laterPeople = { "Nell", "Officer", "Officer_b", "Detective", "Doctor" }; static readonly string[] laterMusic = { "EndingCold", "EndingWarm", "Credits", "Chapel" };
        /// <summary>Is this something only chapters behind the last one need? Careful on purpose: the building is one piece and nearly every door is open in the first night, so nothing of it is ever left out.</summary>
        public static bool LaterOnly(string path, int last)
        {
            if (last <= 0) return false; string name = Path.GetFileNameWithoutExtension(path);
            if (path.StartsWith(ArtNames.Audio + "VO/", StringComparison.Ordinal)) { string b = name.Split('_')[0]; return b.StartsWith("co", StringComparison.Ordinal) || b == "ep" || b.Length == 2 && char.IsDigit(b[1]) && (b[0] == 'e' || b[0] == 'c' && b[1] - '0' > last); }
            if (path.StartsWith(ArtNames.Audio + "Music/", StringComparison.Ordinal)) return Array.IndexOf(laterMusic, name) >= 0;
            foreach (var p in laterPeople) if (path.StartsWith(ArtNames.Humans + p + "/", StringComparison.Ordinal)) return true; return false;
        }
        public static void Clean() { foreach (var f in new[] { Folder, Texts }) if (AssetDatabase.IsValidFolder(f)) AssetDatabase.DeleteAsset(f); else if (Directory.Exists(f)) { Directory.Delete(f, true); AssetDatabase.Refresh(); } }
    }
}
