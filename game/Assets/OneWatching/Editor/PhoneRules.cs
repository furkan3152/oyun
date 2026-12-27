using System;
using System.IO;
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
            PlayerSettings.SetNormalMapEncoding(a, NormalMapEncoding.XYZ); PlayerSettings.enableFrameTimingStats = true;
        }

        /// <summary>Longest side on a phone. Pictures of the interface stay sharp; light maps are soft anyway and cost half a byte more than others per side they keep.</summary>
        public static int TextureSize(TextureKind kind, int side) => kind switch { TextureKind.UI => 2048, TextureKind.Lightmap => Mathf.Clamp(Mathf.ClosestPowerOfTwo(side) / 2, 256, 1024), _ => side > 2048 ? 2048 : 1024 };
        public static TextureImporterFormat Format(TextureKind kind, string path) => kind switch
        {
            // Not every device can read ASTC with a wide range; this one is part of Vulkan. The dark needs the range: a light map with 8 bits falls into steps.
            TextureKind.Lightmap when path.EndsWith(".exr", StringComparison.OrdinalIgnoreCase) => TextureImporterFormat.RGB9E5,
            TextureKind.UI => TextureImporterFormat.ASTC_5x5, TextureKind.Normal => TextureImporterFormat.ASTC_5x5, _ => TextureImporterFormat.ASTC_6x6
        };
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
        /// <summary>Path and name of the key are forgotten again, so that they are not written into ProjectSettings.</summary>
        public static void Unsign() { PlayerSettings.Android.useCustomKeystore = false; PlayerSettings.Android.keystoreName = PlayerSettings.Android.keystorePass = PlayerSettings.Android.keyaliasName = PlayerSettings.Android.keyaliasPass = ""; }
    }
}
