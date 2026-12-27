using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
namespace OneWatching
{
    /// <summary>The files of StreamingAssets. On a phone they lie inside the package, where no file can be opened: there the build has put a copy of each among the resources (Editor/PhoneContent).</summary>
    public static class Shipped
    {
        public const string Folder = "Shipped"; /** the package cannot be read as files */ static bool Sealed(string root) => root.Contains("://");
        public static string PathOf(string name) => Path.Combine(Application.streamingAssetsPath, name);
        /// <summary>"lighting.json" is the resource "Shipped/lighting".</summary>
        public static string Resource(string name) => Folder + "/" + (name.EndsWith(".json", StringComparison.OrdinalIgnoreCase) ? name.Substring(0, name.Length - 5) : name).Replace('\\', '/');
        /// <summary>The text of a file, or null when the game has none of that name.</summary>
        public static string Text(string name) { if (Sealed(Application.streamingAssetsPath)) { var t = Resources.Load<TextAsset>(Resource(name)); return t ? t.text : null; } string p = PathOf(name); return File.Exists(p) ? File.ReadAllText(p) : null; }
        public static byte[] Bytes(string name) { if (Sealed(Application.streamingAssetsPath)) { var t = Resources.Load<TextAsset>(Resource(name)); return t ? t.bytes : null; } string p = PathOf(name); return File.Exists(p) ? File.ReadAllBytes(p) : null; }
        /// <summary>All json files of a folder in it, by name: the file name and its text.</summary>
        public static List<(string file, string text)> All(string folder)
        {
            var r = new List<(string, string)>(); if (Sealed(Application.streamingAssetsPath)) { foreach (var t in Resources.LoadAll<TextAsset>(Folder + "/" + folder)) r.Add((t.name + ".json", t.text)); }
            else r = In(PathOf(folder)); r.Sort((a, b) => string.CompareOrdinal(a.Item1, b.Item1)); return r;
        }
        /// <summary>The same for any folder that can be read as files.</summary>
        public static List<(string file, string text)> In(string dir) { var r = new List<(string, string)>(); if (Directory.Exists(dir)) foreach (var f in Directory.GetFiles(dir, "*.json")) r.Add((Path.GetFileName(f), File.ReadAllText(f))); return r; }
    }
}
