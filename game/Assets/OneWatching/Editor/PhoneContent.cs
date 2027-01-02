using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json.Linq;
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
        /// <param name="lightRooms">The lighter model of a room for strong phones as well.</param>
        public static void Pack(int last = 0, bool lightRooms = false)
        {
            var cat = AssetDatabase.LoadAssetAtPath<AssetCatalog>(CatalogBuilder.AssetPath); if (cat == null || cat.Entries.Count == 0) throw new BuildFailedException("no catalog to pack"); var stay = new List<AssetCatalog.Entry>(); var parts = new List<AssetCatalog.Part>(); var known = new Dictionary<Object, string>(); var all = new List<AssetCatalog.Entry>(cat.Entries);
            int left = 0, light = 0; var small = SmallThings(); Clean(); Directory.CreateDirectory(Folder); AssetDatabase.Refresh();
            AssetDatabase.StartAssetEditing();
            try
            {
                foreach (var e in all)
                {
                    if (e.Asset == null) continue; var asset = e.Asset; string path = AssetDatabase.GetAssetPath(asset); if (Unasked(path) || LaterOnly(path, last)) { left++; continue; } if (asset is GameObject && Lighter(path, lightRooms, small) is { } other && AssetDatabase.LoadAssetAtPath<GameObject>(other) is { } g && g) { asset = g; light++; } string type = asset.GetType().Name; if (AssetCatalog.KindOf(type) == null || asset is Shader or ComputeShader) { stay.Add(e); continue; }
                    if (!known.TryGetValue(asset, out var file)) { known[asset] = file = "p" + known.Count.ToString("00000"); var h = ScriptableObject.CreateInstance<AssetPart>(); h.Asset = asset; AssetDatabase.CreateAsset(h, $"{Folder}/{file}.asset"); }
                    parts.Add(new AssetCatalog.Part { Id = e.Id, Type = type, File = "Parts/" + file });
                }
                foreach (var f in Directory.GetFiles(Source, "*.json", SearchOption.AllDirectories)) { string to = Path.Combine(Texts, Path.GetRelativePath(Source, f)); Directory.CreateDirectory(Path.GetDirectoryName(to)); File.Copy(f, to, true); }
            }
            finally { AssetDatabase.StopAssetEditing(); }
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport); cat.SetEntries(stay, parts, last); EditorUtility.SetDirty(cat); AssetDatabase.SaveAssets(); Debug.Log($"Phone content: {parts.Count} names in {known.Count} parts, {stay.Count} always loaded, {light} names with the lighter model" + (last > 0 ? $"; only up to chapter {last}, {left} names left out" : ""));
        }
        /// <summary>The model a phone gets under this name, or null: its own. Every phone draws the near version of a thing (World/Logic/LightModels), so the full one would lie in the package for nothing; its name stays and gives the near one, whoever asks. Things smaller than 60 cm keep their full model, because he may hold them before his eyes.</summary>
        public static string Lighter(string path, bool rooms, ICollection<string> small)
        {
            if (!path.EndsWith(".fbx", StringComparison.OrdinalIgnoreCase)) return null; string name = Path.GetFileNameWithoutExtension(path), dir = Path.GetDirectoryName(path).Replace('\\', '/') + "/", ending = dir == ArtNames.Art + "Props/Models/" ? small.Contains(name) ? null : "_near" /* World/Logic/LightModels.Near */ : rooms && dir == ArtNames.Art + "Env/" ? "_low" : null;
            return ending != null && !name.EndsWith(ending, StringComparison.Ordinal) && File.Exists(dir + name + ending + ".fbx") ? dir + name + ending + ".fbx" : null;
        }
        /// <summary>Things no side of which reaches 60 cm, from the list of the props.</summary>
        static HashSet<string> SmallThings()
        {
            var r = new HashSet<string>(StringComparer.Ordinal); var types = JObject.Parse(File.ReadAllText(ArtNames.Art + "Props/catalog.json"))["types"] as JObject ?? throw new BuildFailedException("Art/Props/catalog.json has no types");
            foreach (var (id, v) in types) if (v["size"] is JArray s && s.All(x => (float)x < .6f)) r.Add(id); return r;
        }
        /// <summary>Pictures that were made and are asked for by nobody: the single columns of an older menu. They are not in the catalog either, so no build carries them.</summary>
        public static bool Unasked(string path) => path.StartsWith(ArtNames.Art + "UI/menu_col_", StringComparison.Ordinal);
        /** what the menu shows only after an ending, and what two players see: each is asked for with "is it there?" first */ static readonly string[] laterPictures = { "menu_sit_", "menu_eight_hand", "photo_duo_" };
        /** who comes on only after chapter 1, by folder */ static readonly string[] laterPeople = { "Zoe_FP", "Nell", "Officer", "Officer_b", "Detective", "Doctor" }; static readonly string[] laterMusic = { "EndingCold", "EndingWarm", "Credits", "Chapel" };
        /// <summary>Is this something only chapters behind the last one need? Careful on purpose: the building is one piece and nearly every door is open in the first night, so nothing of it is ever left out.</summary>
        public static bool LaterOnly(string path, int last)
        {
            if (last <= 0) return false; string name = Path.GetFileNameWithoutExtension(path);
            if (path.StartsWith(ArtNames.Audio + "VO/", StringComparison.Ordinal)) { string b = name.Split('_')[0]; return b.StartsWith("co", StringComparison.Ordinal) || b == "ep" || b.Length == 2 && char.IsDigit(b[1]) && (b[0] == 'e' || b[0] == 'c' && b[1] - '0' > last); }
            if (path.StartsWith(ArtNames.Audio + "Music/", StringComparison.Ordinal)) return Array.IndexOf(laterMusic, name) >= 0;
            if (path.StartsWith(ArtNames.Art + "UI/", StringComparison.Ordinal)) return Array.Exists(laterPictures, p => name.StartsWith(p, StringComparison.Ordinal));
            foreach (var p in laterPeople) if (path.StartsWith(ArtNames.Humans + p + "/", StringComparison.Ordinal)) return true; return false;
        }
        public static void Clean() { foreach (var f in new[] { Folder, Texts }) if (AssetDatabase.IsValidFolder(f)) AssetDatabase.DeleteAsset(f); else if (Directory.Exists(f)) { Directory.Delete(f, true); AssetDatabase.Refresh(); } }
    }
}
