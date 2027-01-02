using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
namespace OneWatching.EditorTools
{
    /// <summary>Player builds, from the menu or with -executeMethod OneWatching.EditorTools.PlayerBuild.Windows (Linux, Android, WindowsDev, LinuxDev, AndroidDev, AndroidTest). For Android start the Editor with -buildTarget Android. Results go to game/Builds. "-out folder" changes that. "-packed" makes a development build half as large.</summary>
    public static class PlayerBuild
    {
        const BuildOptions Dev = BuildOptions.Development | BuildOptions.AllowDebugging;
        [MenuItem("OneWatching/Build/Windows", priority = 40)] public static void Windows() => Build(BuildTarget.StandaloneWindows64, false);
        [MenuItem("OneWatching/Build/Linux", priority = 41)] public static void Linux() => Build(BuildTarget.StandaloneLinux64, false);
        [MenuItem("OneWatching/Build/Windows (development)", priority = 52)] public static void WindowsDev() => Build(BuildTarget.StandaloneWindows64, true);
        [MenuItem("OneWatching/Build/Linux (development)", priority = 53)] public static void LinuxDev() => Build(BuildTarget.StandaloneLinux64, true);

        /// <summary>For phones and tablets. The release is signed with a key from outside the project, see PhoneRules.Sign; the development build with the key Android makes for tests.</summary>
        [MenuItem("OneWatching/Build/Android", priority = 42)] public static void Android() => Build(BuildTarget.Android, false);
        [MenuItem("OneWatching/Build/Android (development)", priority = 54)] public static void AndroidDev() => Build(BuildTarget.Android, true);
        /// <summary>What goes to a phone to be measured: the same code as the release, as fast as the release, with the key for tests and with the counter (Core/PhoneCounter.cs). A development build is slower and would measure itself. "-lastchapter 1" leaves out what only later chapters need. "-lightrooms" takes the lighter model of a room on strong phones too, so the full one stays out. "-smallcode" shares the code of generic types: it builds with half the disk and is smaller, but a little slower, so numbers for the release are measured without it.</summary>
        [MenuItem("OneWatching/Build/Android (test, with the counter)", priority = 55)] public static void AndroidTest() => Build(BuildTarget.Android, false, true); /** switches the counter on in the code */ public const string TestWord = "OW_TEST";

        /** an APK that is larger is not a success */ public const long LargestApk = 1000L << 20; /** and a part of the story has to go through a door of 500 million bytes */ public const long LargestPart = 480_000_000;
        public static string PathFor(BuildTarget t, bool dev, string root, bool test = false) => t == BuildTarget.Android ? Path.Combine(root, "Android" + (dev ? "Dev" : test ? "Test" : ""), "1watching.apk") : Path.Combine(root, (t == BuildTarget.StandaloneWindows64 ? "Windows" : "Linux") + (dev ? "Dev" : ""), t == BuildTarget.StandaloneWindows64 ? ProjectSetup.Product + ".exe" : "1watching.x86_64");
        static void Build(BuildTarget target, bool dev, bool test = false)
        {
            bool phone = target == BuildTarget.Android; var group = phone ? BuildTargetGroup.Android : BuildTargetGroup.Standalone;
            try
            {
                if (!BuildPipeline.IsBuildTargetSupported(group, target)) throw new BuildFailedException($"this Editor has no {target} build support");
                var args = new CommandLine(Environment.GetCommandLineArgs()); Prepare(!dev && !test && args.Has("needvoice")); string file = PathFor(target, dev, args.Str("out", "Builds"), test); string dir = Path.GetDirectoryName(file);
                // a clean folder, but only one that an earlier build of ours has made
                if (Directory.Exists(dir)) { if (Directory.EnumerateFileSystemEntries(dir).Any() && !File.Exists(file)) throw new BuildFailedException($"{Path.GetFullPath(dir)} is not empty and holds no earlier build"); Directory.Delete(dir, true); } Directory.CreateDirectory(dir); if (phone) { PhoneRules.Sign(dev || test, Environment.GetEnvironmentVariable); PhoneRules.Forget(); PhoneRules.PlayerValues(); if (PhoneRules.Icons() == 0) throw new BuildFailedException("Android asks for no icons?"); PhoneRules.Pictures(); PhoneRules.WholeEngine(true); PlayerSettings.SetIl2CppCodeGeneration(UnityEditor.Build.NamedBuildTarget.Android, test && args.Has("smallcode") ? UnityEditor.Build.Il2CppCodeGeneration.OptimizeSize : UnityEditor.Build.Il2CppCodeGeneration.OptimizeSpeed); PhoneContent.Pack(test ? (int)args.Num("lastchapter", 0f) : 0, test && args.Has("lightrooms")); }
                var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions { scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray(), locationPathName = file, target = target, targetGroup = group, options = !dev ? BuildOptions.CompressWithLz4HC : args.Has("packed") ? Dev | BuildOptions.CompressWithLz4 : Dev, extraScriptingDefines = test ? new[] { TestWord } : null }); var sum = report.summary;
                if (sum.result != BuildResult.Succeeded) throw new BuildFailedException($"{target}: {sum.result}, {sum.totalErrors} errors");
                // a full disk leaves half a player behind and is reported as a success
                if (!phone && Path.Combine(dir, Path.GetFileNameWithoutExtension(file) + "_Data") is var data && !File.Exists(Path.Combine(data, "data.unity3d")) && !File.Exists(Path.Combine(data, "globalgamemanagers"))) throw new BuildFailedException($"{Path.GetFullPath(data)} has no game data: is the disk full?");
                if (phone && new FileInfo(file).Length is var size && size > LargestApk) throw new BuildFailedException($"the APK has {size >> 20} MB, more than {LargestApk >> 20}"); if (phone && test && args.Has("lastchapter") && new FileInfo(file).Length is var part && part > LargestPart) Debug.LogWarning($"BUILD LARGE: {part / 1000000} million bytes, wanted at most {LargestPart / 1000000}");
                foreach (var d in Directory.GetDirectories(dir).Where(d => d.EndsWith("_DoNotShip") || d.EndsWith("_BackUpThisFolder_ButDontShipItWithYourGame"))) if (!dev) Directory.Delete(d, true);
                Debug.Log($"BUILD OK {Path.GetFullPath(file)} {sum.totalSize / 1048576} MB, {sum.totalTime.TotalMinutes:0.0} min, {sum.totalWarnings} warnings");
            }
            catch (Exception x) { Debug.LogError("BUILD FAILED " + x.Message); if (Application.isBatchMode) EditorApplication.Exit(1); else throw; }
            finally { if (phone) { PhoneRules.Unsign(); PhoneRules.WholeEngine(false); CatalogBuilder.Rebuild(false); } }
        }

        /// <summary>A build must never contain a stale catalog, a missing scene or broken text.</summary>
        static void Prepare(bool needVoice)
        {
            if (LayerMask.NameToLayer(ProjectSetup.Layers[0]) != 8 || UnityEngine.Rendering.GraphicsSettings.defaultRenderPipeline == null || !SceneBuilder.Ready()) ProjectSetup.Run();
            RenderSetup.Always(); if (!SceneBuilder.Ready()) throw new BuildFailedException("the scenes are missing; run OneWatching/Set Up Project and read its errors"); CatalogBuilder.Rebuild(true); if (AssetDatabase.LoadAssetAtPath<AssetCatalog>(CatalogBuilder.AssetPath) is not { Count: > 0 }) throw new BuildFailedException("the asset catalog is empty");
            var lines = LineImporter.Run(needVoice); if (lines.Errors.Count > 0) throw new BuildFailedException($"{lines.Errors.Count} errors in the lines. First: {lines.Errors[0]}"); if (lines.Lines == 0) throw new BuildFailedException("there are no lines"); AssetDatabase.SaveAssets();
        }
    }
}
