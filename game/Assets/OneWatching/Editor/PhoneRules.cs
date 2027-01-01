using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;
using UnityEngine.Rendering;
namespace OneWatching.EditorTools
{
    /// <summary>What is different for Android: player settings, sizes of textures, bits of sound, and the signature.</summary>
    public static class PhoneRules
    {
        public const string Platform = "Android"; /** the names of the variables that say where the key is. None of it is ever written into the project */ public const string Store = "OW_KEYSTORE", StorePass = "OW_KEYSTORE_PASS", Alias = "OW_KEY_ALIAS", KeyPass = "OW_KEY_PASS";
        /// <summary>Android 10: the first that says how warm it is, and every device that came with it has a usable Vulkan.</summary>
        public const AndroidSdkVersions Oldest = AndroidSdkVersions.AndroidApiLevel29, Target = AndroidSdkVersions.AndroidApiLevel36;

        /// <summary>Can be repeated. Works without the Android module; only a build needs it.</summary>
        public static void PlayerValues()
        {
            var a = NamedBuildTarget.Android; PlayerSettings.SetApplicationIdentifier(a, ProjectSetup.AppId); PlayerSettings.SetScriptingBackend(a, ScriptingImplementation.IL2CPP); PlayerSettings.SetApiCompatibilityLevel(a, ApiCompatibilityLevel.NET_Standard); PlayerSettings.SetIl2CppCompilerConfiguration(a, Il2CppCompilerConfiguration.Release); PlayerSettings.SetIl2CppCodeGeneration(a, Il2CppCodeGeneration.OptimizeSpeed);
            PlayerSettings.SetManagedStrippingLevel(a, ManagedStrippingLevel.Low); // services and json are found by name; Core/link.xml keeps our own code
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64; PlayerSettings.Android.minSdkVersion = Oldest; PlayerSettings.Android.targetSdkVersion = Target; if (PlayerSettings.Android.bundleVersionCode < 1) PlayerSettings.Android.bundleVersionCode = 1;
            // Vulkan alone. The lamps of a room are more numbers than OpenGL ES lets a shader have, and it has no light layers, which keep a lamp inside its room.
            PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, false); PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, new[] { GraphicsDeviceType.Vulkan });
            PlayerSettings.Android.renderOutsideSafeArea = true; PlayerSettings.Android.optimizedFramePacing = true; PlayerSettings.Android.forceInternetPermission = false; PlayerSettings.Android.forceSDCardPermission = false; PlayerSettings.Android.splitApplicationBinary = false; PlayerSettings.Android.requestedVisibleInsets = AndroidWindowInsetsType.None; PlayerSettings.Android.predictiveBackSupport = false; PlayerSettings.Android.applicationEntry = AndroidApplicationEntry.Activity; // the older entry needs nothing from the net
            PlayerSettings.SetNormalMapEncoding(a, NormalMapEncoding.XYZ); PlayerSettings.enableFrameTimingStats = true; VulkanFilter(); Icons();
        }

        public const string FilterPath = "Assets/Settings/Phones.vulkandevicefilter";
        /// <summary>The engine keeps some phones away from Vulkan by lists of its own, and this game has no other way to draw: such a phone would not start it at all. This list lets every phone with Vulkan in, first of all the weakest that must carry the game. Which driver is too old for it the first start finds out, and PhoneGate says it in words.</summary>
        public static VulkanDeviceFilterData[] Allowed() => new[] { new VulkanDeviceFilterData { vendorName = "ARM", deviceName = "Mali-G52.*" }, new VulkanDeviceFilterData { vendorName = ".*" }, new VulkanDeviceFilterData { deviceName = ".*" } };
        public static void VulkanFilter()
        {
            var list = AssetDatabase.LoadAssetAtPath<VulkanDeviceFilterLists>(FilterPath); if (list == null) { Directory.CreateDirectory(Path.GetDirectoryName(FilterPath)); AssetDatabase.Refresh(); list = new VulkanDeviceFilterLists(Path.GetFileNameWithoutExtension(FilterPath)); AssetDatabase.CreateAsset(list, FilterPath); }
            // a new list begins with the engine's own refusals
            list.vulkanDeviceDenyFilters = Array.Empty<VulkanDeviceFilterData>(); list.vulkanDeviceAllowFilters = Allowed(); list.EnsureValidOrThrow(); EditorUtility.SetDirty(list); AssetDatabase.SaveAssets(); PlayerSettings.Android.androidVulkanDeviceFilterListAsset = list;
            if (PlayerSettings.Android.androidVulkanDeviceFilterListAsset == null) throw new BuildFailedException("the list of phones with Vulkan was not taken by the player settings");
        }

        /// <summary>The picture of the game at 68 percent on its own dark ground: a round mask then leaves the number and the red light whole. The file lies beside the Editor code, so no catalog lists it.</summary>
        public const string IconPath = "Assets/OneWatching/Editor/Icons/phone_icon.png";
        /// <summary>Every kind of icon this Android asks for: the old square, the round one, and the one in two layers. Both layers get the whole picture, so nothing depends on which lies on top. The one-coloured layer stays empty: the system then uses the picture.</summary>
        public static int Icons()
        {
            var t = NamedBuildTarget.Android; var kinds = PlayerSettings.GetSupportedIconKinds(t); if (kinds == null || kinds.Length == 0) return 0; /* no Android module in this Editor */
            /* a new file can come in as a cube */ if (AssetImporter.GetAtPath(IconPath) is TextureImporter i && (i.textureCompression != TextureImporterCompression.Uncompressed || i.mipmapEnabled || i.textureShape != TextureImporterShape.Texture2D)) { i.textureType = TextureImporterType.Default; i.textureShape = TextureImporterShape.Texture2D; i.textureCompression = TextureImporterCompression.Uncompressed; i.mipmapEnabled = false; i.SaveAndReimport(); }
            var picture = AssetDatabase.LoadAssetAtPath<Texture2D>(IconPath); if (!picture) throw new BuildFailedException(IconPath + " is missing"); int n = 0;
            foreach (var kind in kinds) { var icons = PlayerSettings.GetPlatformIcons(t, kind); foreach (var icon in icons) { icon.SetTextures(Enumerable.Range(0, icon.maxLayerCount).Select(l => l < 2 ? picture : null).ToArray()); n++; } PlayerSettings.SetPlatformIcons(t, kind, icons); }
            return n;
        }

        /// <summary>Longest side on a phone. Pictures of the interface stay sharp; light maps are soft anyway.</summary>
        public static int TextureSize(TextureKind kind, int side) => kind switch { TextureKind.UI => 2048, TextureKind.Lightmap => Mathf.Clamp(Mathf.ClosestPowerOfTwo(side) / 2, 256, 1024), _ => side > 2048 ? 2048 : 1024 };
        public static TextureImporterFormat Format(TextureKind kind, string path)
        {
            // The dark needs a wide range: a light map with 8 bits falls into steps. ASTC has it too, at a quarter of the size; a phone that cannot read that kind gets RGB9E5 made of it while loading, which is what all of them had before.
            if (kind == TextureKind.Lightmap && path.EndsWith(".exr", StringComparison.OrdinalIgnoreCase)) return path.EndsWith("_emer.exr", StringComparison.OrdinalIgnoreCase) ? TextureImporterFormat.ASTC_HDR_6x6 : TextureImporterFormat.ASTC_HDR_4x4;
            return Block(kind, path) switch { 5 => TextureImporterFormat.ASTC_5x5, 8 => TextureImporterFormat.ASTC_8x8, _ => TextureImporterFormat.ASTC_6x6 };
        }
        /** what is read or looked at: signs, papers, numbers, lit pictures, blood, the palette of the props */ static readonly string[] read = { "poster", "papers", "portrait", "prints", "things", "_emi", "number", "wallhands", "blood", "detail", "palette", "backdrop", "glassroof", "nightsky" };
        static readonly string[] faces = { "_head", "_hair", "_teeth", "_eye" }, beside = { "/Danny/", "/Danny_FP/", "/Zoe_FP/", "/Peeky/", "/Echo/" }, photos = { "menu_lamp_", "menu_sit_", "menu_window", "ending_" };
        /// <summary>How coarse ASTC may be, in points per side of a block: 5 and 6 for the interface, faces, hands and whatever is read, 8 for walls, floors, cloth and the things of the shops, which a small screen never shows point by point.</summary>
        static int Block(TextureKind kind, string path)
        {
            string name = Path.GetFileNameWithoutExtension(path), low = name.ToLowerInvariant(); bool Any(string[] l, string s) => Array.Exists(l, w => s.Contains(w)); bool relief = kind == TextureKind.Normal;
            if (kind == TextureKind.UI) return Array.Exists(photos, w => name.StartsWith(w, StringComparison.Ordinal)) ? 6 : 5; if (Any(read, low)) return 6;
            if (path.StartsWith(ArtNames.Chars, StringComparison.Ordinal))
            {
                bool crowd = path.Contains("/Crowd_") || path.Contains("/Kid_"), face = Any(faces, low); if (Any(beside, path) || face && !crowd && kind != TextureKind.Data) return relief ? 5 : 6;
                return kind == TextureKind.Data ? 8 : face || relief && !crowd ? 6 : 8;
            }
            return path.StartsWith(ArtNames.Art, StringComparison.Ordinal) ? 8 : relief ? 5 : 6;
        }
        /// <summary>ASTC with smaller copies wants sides that are powers of two; without that a picture stays uncompressed, six times as large. Only asked where the import is for Android, so a computer keeps the picture as it was drawn. Stretched to the next larger side: nothing is lost, and the thing it lies on shows it in the old shape.</summary>
        public static bool Square(BuildTarget target, TextureImporter t, TextureKind kind) { if (target != BuildTarget.Android || kind is TextureKind.UI or TextureKind.Cookie) return false; t.GetSourceTextureWidthAndHeight(out int w, out int h); return !Mathf.IsPowerOfTwo(w) || !Mathf.IsPowerOfTwo(h); }

        /// <summary>Imports again every picture whose finished form is not the one the rules above ask for, and nothing else: a copy that was imported for Android before a rule changed needs no new start. Reads the finished pictures, not the settings. Only while the Editor stands on Android (-buildTarget Android). Fails when one is still wrong afterwards.</summary>
        public static void Pictures()
        {
            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android) throw new BuildFailedException("start the Editor with -buildTarget Android"); var w = System.Diagnostics.Stopwatch.StartNew(); var all = AssetDatabase.FindAssets("t:Texture2D", new[] { ArtNames.Art.TrimEnd('/') }).Select(AssetDatabase.GUIDToAssetPath).Distinct().ToArray(); var old = Wrong(all);
            if (old.Count > 0) { AssetDatabase.StartAssetEditing(); try { foreach (var p in old) AssetDatabase.ImportAsset(p, ImportAssetOptions.ForceUpdate); } finally { AssetDatabase.StopAssetEditing(); } }
            var left = Wrong(old); Debug.Log($"Phone pictures: {all.Length}, {old.Count} imported again, {w.Elapsed.TotalMinutes:0.0} min"); if (left.Count > 0) throw new BuildFailedException($"{left.Count} pictures are not in the form a phone wants. First: {left[0]} is {AssetDatabase.LoadAssetAtPath<Texture2D>(left[0])?.format}");
        }
        static List<string> Wrong(IReadOnlyList<string> paths)
        {
            var r = new List<string>(); int n = 0;
            foreach (var p in paths) { var kind = ArtNames.Texture(p); if (kind == TextureKind.Cookie || AssetImporter.GetAtPath(p) is not TextureImporter) continue; var t = AssetDatabase.LoadAssetAtPath<Texture2D>(p); if (!t || t.format.ToString() != Format(kind, p).ToString()) r.Add(p); if (++n % 40 == 0) EditorUtility.UnloadUnusedAssetsImmediate(); }
            EditorUtility.UnloadUnusedAssetsImmediate(); return r;
        }
        public static float SoundQuality(bool music, bool voice, bool bed) => music ? .5f : voice ? .45f : bed ? .5f : .55f;

        /// <summary>During the build only: the finished engine library is used as it is. The package gets a little larger, but the libraries to link it anew, more than half a gigabyte, need not be installed.</summary>
        public static void WholeEngine(bool on) => PlayerSettings.stripEngineCode = !on;

        /// <summary>A release has a real key or it is not built. The file must lie outside the project, so that it can never be given away with it.</summary>
        public static void Sign(bool dev, Func<string, string> env)
        {
            Unsign(); if (dev) return; string file = env(Store), why = Problem(file, Path.GetFullPath("."), env(StorePass), env(Alias), File.Exists); if (why != null) throw new BuildFailedException(why);
            PlayerSettings.Android.useCustomKeystore = true; PlayerSettings.Android.keystoreName = Path.GetFullPath(file); PlayerSettings.Android.keystorePass = env(StorePass); PlayerSettings.Android.keyaliasName = env(Alias); PlayerSettings.Android.keyaliasPass = string.IsNullOrEmpty(env(KeyPass)) ? env(StorePass) : env(KeyPass);
        }
        /// <summary>Null when the key can be used, otherwise what is wrong with it.</summary>
        public static string Problem(string file, string project, string pass, string alias, Func<string, bool> exists)
        {
            if (string.IsNullOrEmpty(file) || string.IsNullOrEmpty(pass) || string.IsNullOrEmpty(alias)) return $"a release needs a key: set {Store}, {StorePass}, {Alias} and, when it has its own, {KeyPass}"; string full = Path.GetFullPath(file); if (!exists(full)) return $"{Store} names a file that does not exist";
            string root = Path.GetFullPath(project); for (var d = new DirectoryInfo(root); d != null; d = d.Parent) if (Directory.Exists(Path.Combine(d.FullName, ".git"))) { root = d.FullName; break; } return full.StartsWith(root.TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar, StringComparison.Ordinal) ? "the key lies inside the project; keep it somewhere else" : null;
        }
        /// <summary>Takes the four variables out of this process as soon as they are read. A step of the build that fails writes the whole environment into the log, and every program the Editor starts would inherit them. A second release in the same Editor needs a new start.</summary>
        public static void Forget() { foreach (var v in new[] { Store, StorePass, Alias, KeyPass }) { Environment.SetEnvironmentVariable(v, null); if (Application.platform != RuntimePlatform.WindowsEditor) try { unsetenv(v); } catch (Exception) { /* no such library: the line above is all there is */ } } }
        [System.Runtime.InteropServices.DllImport("libc")] static extern int unsetenv(string name);

        /// <summary>Path and name of the key are forgotten again, so that they are not written into ProjectSettings.</summary>
        public static void Unsign() { PlayerSettings.Android.useCustomKeystore = false; PlayerSettings.Android.keystoreName = PlayerSettings.Android.keystorePass = PlayerSettings.Android.keyaliasName = PlayerSettings.Android.keyaliasPass = ""; }
    }
}
