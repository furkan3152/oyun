using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
namespace OneWatching.EditorTools
{
    /// <summary>Writes the two scenes. They hold almost nothing: services come from Bootstrap, and the mall is built from layout.json and the art when a run starts.
    /// Whatever should be stored in a scene is added by a [BuildsScene] method in any assembly.</summary>
    public static class SceneBuilder
    {
        public const string Folder = "Assets/Scenes"; static string PathOf(string scene) => $"{Folder}/{scene}.unity";

        [MenuItem("OneWatching/Rebuild Scenes", priority = 22)]
        public static void Run()
        {
            Layout.Load(); // a broken layout.json must stop here, not in the player's game
            Directory.CreateDirectory(Folder); if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            Write(GameState.BootScene, () =>
            {
                // under the menu, so the screen is never undefined; the player's camera draws over it
                var g = new GameObject("Black"); var c = g.AddComponent<Camera>(); c.clearFlags = CameraClearFlags.SolidColor; c.backgroundColor = Color.black; c.cullingMask = 0; c.depth = -100; c.farClipPlane = 1f; c.nearClipPlane = .1f; var d = c.GetUniversalAdditionalCameraData(); d.renderPostProcessing = false; d.renderShadows = false; d.volumeLayerMask = 0;
            });
            Write(GameState.MallScene, null);
            EditorBuildSettings.scenes = new[] { GameState.BootScene, GameState.MallScene }.Select(s => new EditorBuildSettingsScene(PathOf(s), true)).ToArray(); EditorSceneManager.OpenScene(PathOf(GameState.BootScene));
        }
        public static bool Ready() => EditorBuildSettings.scenes.Length >= 2 && EditorBuildSettings.scenes.All(s => File.Exists(s.path)) && EditorBuildSettings.scenes[0].path == PathOf(GameState.BootScene);

        static void Write(string name, Action fill)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            // all light is baked into textures or made by the light pool; nothing may come from Unity's default sky
            RenderSettings.skybox = null; RenderSettings.sun = null; RenderSettings.ambientMode = AmbientMode.Flat; RenderSettings.ambientLight = Color.black; RenderSettings.ambientIntensity = 0f; RenderSettings.defaultReflectionMode = DefaultReflectionMode.Custom; RenderSettings.customReflectionTexture = null; RenderSettings.reflectionIntensity = 1f; RenderSettings.fog = false;
            Lightmapping.lightingSettings = Light(); fill?.Invoke();
            var hooks = TypeCache.GetMethodsWithAttribute<BuildsSceneAttribute>().SelectMany(m => m.GetCustomAttributes(typeof(BuildsSceneAttribute), false).Cast<BuildsSceneAttribute>().Where(a => a.Scene == name).Select(a => (m, a.Order))).OrderBy(x => x.Order).ThenBy(x => x.m.DeclaringType.FullName, StringComparer.Ordinal);
            foreach (var (m, _) in hooks) { if (!m.IsStatic || m.GetParameters().Length > 0) { Debug.LogError($"Scenes: [BuildsScene] {m.DeclaringType.Name}.{m.Name} must be static and have no parameters"); continue; } m.Invoke(null, null); }
            if (!EditorSceneManager.SaveScene(scene, PathOf(name))) throw new IOException("cannot save " + PathOf(name));
        }
        static LightingSettings Light()
        {
            string p = RenderSetup.Folder + "/NoBake.lighting"; var l = AssetDatabase.LoadAssetAtPath<LightingSettings>(p); if (l != null) return l; Directory.CreateDirectory(RenderSetup.Folder);
            l = new LightingSettings { name = "NoBake", bakedGI = false }; AssetDatabase.CreateAsset(l, p); return l;
        }
    }
}
