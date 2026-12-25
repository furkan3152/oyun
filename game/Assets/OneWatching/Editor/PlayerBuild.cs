using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
namespace OneWatching.EditorTools
{
    /// <summary>Player builds, from the menu or with -executeMethod OneWatching.EditorTools.PlayerBuild.Windows (Linux, WindowsDev, LinuxDev). Results go to game/Builds. "-out folder" changes that.</summary>
    public static class PlayerBuild
    {
        const BuildOptions Dev = BuildOptions.Development | BuildOptions.AllowDebugging;
        [MenuItem("OneWatching/Build/Windows", priority = 40)] public static void Windows() => Build(BuildTarget.StandaloneWindows64, false);
        [MenuItem("OneWatching/Build/Linux", priority = 41)] public static void Linux() => Build(BuildTarget.StandaloneLinux64, false);
        [MenuItem("OneWatching/Build/Windows (development)", priority = 52)] public static void WindowsDev() => Build(BuildTarget.StandaloneWindows64, true);
        [MenuItem("OneWatching/Build/Linux (development)", priority = 53)] public static void LinuxDev() => Build(BuildTarget.StandaloneLinux64, true);

        public static string PathFor(BuildTarget t, bool dev, string root) => Path.Combine(root, (t == BuildTarget.StandaloneWindows64 ? "Windows" : "Linux") + (dev ? "Dev" : ""), t == BuildTarget.StandaloneWindows64 ? ProjectSetup.Product + ".exe" : "1watching.x86_64");
        static void Build(BuildTarget target, bool dev)
        {
            try
            {
                if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Standalone, target)) throw new BuildFailedException($"this Editor has no {target} build support");
                var args = new CommandLine(Environment.GetCommandLineArgs()); Prepare(!dev && args.Has("needvoice")); string file = PathFor(target, dev, args.Str("out", "Builds")); string dir = Path.GetDirectoryName(file);
                // a clean folder, but only one that an earlier build of ours has made
                if (Directory.Exists(dir)) { if (Directory.EnumerateFileSystemEntries(dir).Any() && !File.Exists(file)) throw new BuildFailedException($"{Path.GetFullPath(dir)} is not empty and holds no earlier build"); Directory.Delete(dir, true); } Directory.CreateDirectory(dir);
                var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions { scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray(), locationPathName = file, target = target, targetGroup = BuildTargetGroup.Standalone, options = dev ? Dev : BuildOptions.CompressWithLz4HC }); var sum = report.summary;
                if (sum.result != BuildResult.Succeeded) throw new BuildFailedException($"{target}: {sum.result}, {sum.totalErrors} errors");
                foreach (var d in Directory.GetDirectories(dir).Where(d => d.EndsWith("_DoNotShip") || d.EndsWith("_BackUpThisFolder_ButDontShipItWithYourGame"))) if (!dev) Directory.Delete(d, true);
                Debug.Log($"BUILD OK {Path.GetFullPath(file)} {sum.totalSize / 1048576} MB, {sum.totalTime.TotalMinutes:0.0} min, {sum.totalWarnings} warnings");
            }
            catch (Exception x) { Debug.LogError("BUILD FAILED " + x.Message); if (Application.isBatchMode) EditorApplication.Exit(1); else throw; }
        }

        /// <summary>A build must never contain a stale catalog, a missing scene or broken text.</summary>
        static void Prepare(bool needVoice)
        {
            if (LayerMask.NameToLayer(ProjectSetup.Layers[0]) != 8 || UnityEngine.Rendering.GraphicsSettings.defaultRenderPipeline == null || !SceneBuilder.Ready()) ProjectSetup.Run();
            if (!SceneBuilder.Ready()) throw new BuildFailedException("the scenes are missing; run OneWatching/Set Up Project and read its errors"); CatalogBuilder.Rebuild(true); if (AssetDatabase.LoadAssetAtPath<AssetCatalog>(CatalogBuilder.AssetPath) is not { Count: > 0 }) throw new BuildFailedException("the asset catalog is empty");
            var lines = LineImporter.Run(needVoice); if (lines.Errors.Count > 0) throw new BuildFailedException($"{lines.Errors.Count} errors in the lines. First: {lines.Errors[0]}"); if (lines.Lines == 0) throw new BuildFailedException("there are no lines"); AssetDatabase.SaveAssets();
        }
    }
}
