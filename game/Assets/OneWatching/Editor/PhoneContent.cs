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
        public static void Pack()
        {
            var cat = AssetDatabase.LoadAssetAtPath<AssetCatalog>(CatalogBuilder.AssetPath); if (cat == null || cat.Entries.Count == 0) throw new BuildFailedException("no catalog to pack"); var stay = new List<AssetCatalog.Entry>(); var parts = new List<AssetCatalog.Part>(); var known = new Dictionary<Object, string>(); var all = new List<AssetCatalog.Entry>(cat.Entries);
            Clean(); Directory.CreateDirectory(Folder); AssetDatabase.Refresh();
            AssetDatabase.StartAssetEditing();
            try
            {
                foreach (var e in all)
                {
                    if (e.Asset == null) continue; string type = e.Asset.GetType().Name; if (AssetCatalog.KindOf(type) == null || e.Asset is Shader or ComputeShader) { stay.Add(e); continue; }
                    if (!known.TryGetValue(e.Asset, out var file)) { known[e.Asset] = file = "p" + known.Count.ToString("00000"); var h = ScriptableObject.CreateInstance<AssetPart>(); h.Asset = e.Asset; AssetDatabase.CreateAsset(h, $"{Folder}/{file}.asset"); }
                    parts.Add(new AssetCatalog.Part { Id = e.Id, Type = type, File = "Parts/" + file });
                }
                foreach (var f in Directory.GetFiles(Source, "*.json", SearchOption.AllDirectories)) { string to = Path.Combine(Texts, Path.GetRelativePath(Source, f)); Directory.CreateDirectory(Path.GetDirectoryName(to)); File.Copy(f, to, true); }
            }
            finally { AssetDatabase.StopAssetEditing(); }
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport); cat.SetEntries(stay, parts); EditorUtility.SetDirty(cat); AssetDatabase.SaveAssets(); Debug.Log($"Phone content: {parts.Count} names in {known.Count} parts, {stay.Count} always loaded");
        }
        public static void Clean() { foreach (var f in new[] { Folder, Texts }) if (AssetDatabase.IsValidFolder(f)) AssetDatabase.DeleteAsset(f); else if (Directory.Exists(f)) { Directory.Delete(f, true); AssetDatabase.Refresh(); } }
    }
}
