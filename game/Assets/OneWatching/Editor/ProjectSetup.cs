using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;
namespace OneWatching.EditorTools
{
    /// <summary>Everything a fresh checkout needs, in one call that can be repeated:
    /// Unity -batchmode -projectPath game -executeMethod OneWatching.EditorTools.ProjectSetup.Run -quit</summary>
    public static class ProjectSetup
    {
        public const string Company = "OneWatching", Product = "1 WATCHING", AppId = "com.OneWatching.Game";
        /// <summary>User layers from 8 up, see docs/tech/architecture.md.</summary>
        public static readonly string[] Layers = { "World", "Player", "Enemy", "Interactable", "Prop", "Trigger", "SightBlock", "CameraHolder", "FirstPerson", "OtherEyes" };
        const int World = 8, Player = 9, Enemy = 10, Interactable = 11, Prop = 12, Trigger = 13;
        static readonly (int, int)[] collide = { (World, Player), (World, Enemy), (World, Interactable), (World, Prop), (Interactable, Interactable), (Player, Enemy), (Player, Interactable), (Player, Prop), (Player, Trigger), (Enemy, Interactable), (Enemy, Prop), (Enemy, Trigger), (Interactable, Prop), (Prop, Prop), (Prop, Trigger) };
        /// <summary>Do two of our layers touch? Unity's own layers keep their defaults, except that nothing of theirs touches the sight, camera and first-person layers.</summary>
        public static bool Touch(int a, int b) { if (a > b) (a, b) = (b, a); if (b < World) return true; if (a < World) return b is World or Player or Enemy or Interactable or Prop; return Array.IndexOf(collide, (a, b)) >= 0; }

        [MenuItem("OneWatching/Set Up Project", priority = 0)]
        public static void Run()
        {
            var errors = new List<string>(); Application.LogCallback catcher = (m, s, t) => { if (t is LogType.Error or LogType.Exception or LogType.Assert) errors.Add(m); }; Application.logMessageReceived += catcher;
            try
            {
                Step("player settings", PlayerValues); Step("phone settings", PhoneRules.PlayerValues); Step("layers", LayerNames); Step("physics", Physic); Step("rendering", RenderSetup.Run);
                Step("import", () => AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport)); Step("characters", CharacterSetup.Run); Step("catalog", () => CatalogBuilder.Rebuild(true)); Step("scenes", SceneBuilder.Run); Step("lines", () => LineImporter.Run(false));
                AssetDatabase.SaveAssets();
            }
            finally { Application.logMessageReceived -= catcher; }
            if (errors.Count == 0) { Debug.Log("PROJECT SETUP OK"); return; }
            Debug.LogWarning($"PROJECT SETUP finished with {errors.Count} errors. First: {errors[0]}"); if (Application.isBatchMode) EditorApplication.Exit(1);
        }
        static void Step(string name, Action a) { var w = System.Diagnostics.Stopwatch.StartNew(); try { a(); } catch (Exception x) { Debug.LogException(x); } Debug.Log($"Setup: {name}, {w.Elapsed.TotalSeconds:0.0} s"); }

        static void PlayerValues()
        {
            PlayerSettings.companyName = Company; PlayerSettings.productName = Product; PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Standalone, AppId); if (PlayerSettings.bundleVersion is "" or "0.1.0") PlayerSettings.bundleVersion = "1.0.0";
            PlayerSettings.colorSpace = ColorSpace.Linear; PlayerSettings.runInBackground = true; PlayerSettings.defaultScreenWidth = 1920; PlayerSettings.defaultScreenHeight = 1080; PlayerSettings.defaultIsNativeResolution = false; PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation; PlayerSettings.allowedAutorotateToPortrait = false; PlayerSettings.allowedAutorotateToPortraitUpsideDown = false; PlayerSettings.allowedAutorotateToLandscapeLeft = true; PlayerSettings.allowedAutorotateToLandscapeRight = true; PlayerSettings.fullScreenMode = FullScreenMode.FullScreenWindow; PlayerSettings.resizableWindow = true; PlayerSettings.allowFullscreenSwitch = true; PlayerSettings.useFlipModelSwapchain = true; PlayerSettings.gcIncremental = true;
            PlayerSettings.SplashScreen.show = false; PlayerSettings.SplashScreen.backgroundColor = Color.black; PlayerSettings.SetScriptingBackend(NamedBuildTarget.Standalone, ScriptingImplementation.Mono2x); PlayerSettings.SetManagedStrippingLevel(NamedBuildTarget.Standalone, ManagedStrippingLevel.Disabled); PlayerSettings.SetApiCompatibilityLevel(NamedBuildTarget.Standalone, ApiCompatibilityLevel.NET_Standard);
            var icon = AssetDatabase.LoadAssetAtPath<Texture2D>(ArtNames.Art + "UI/app_icon.png"); if (icon) PlayerSettings.SetIcons(NamedBuildTarget.Unknown, new[] { icon }, IconKind.Any); else Debug.LogWarning("Setup: Art/UI/app_icon.png is missing");
            var s = new SerializedObject(Asset("ProjectSettings")); var input = s.FindProperty("activeInputHandler"); if (input == null) Debug.LogError("Setup: 'activeInputHandler' not found"); else if (input.intValue != 1) { input.intValue = 1; s.ApplyModifiedPropertiesWithoutUndo(); Debug.LogWarning("Setup: switched to the Input System package; restart the Editor once"); }
            EditorSettings.serializationMode = SerializationMode.ForceText; VersionControlSettings.mode = "Visible Meta Files";
        }
        static UnityEngine.Object Asset(string name) => AssetDatabase.LoadAllAssetsAtPath($"ProjectSettings/{name}.asset").FirstOrDefault() ?? throw new InvalidOperationException($"ProjectSettings/{name}.asset is missing");
        static void LayerNames()
        {
            var s = new SerializedObject(Asset("TagManager")); var l = s.FindProperty("layers");
            for (int i = 0; i < Layers.Length; i++) { var p = l.GetArrayElementAtIndex(World + i); if (p.stringValue != Layers[i]) { if (p.stringValue != "") Debug.LogWarning($"Setup: layer {World + i} was '{p.stringValue}'"); p.stringValue = Layers[i]; } }
            s.ApplyModifiedPropertiesWithoutUndo();
        }
        static void Physic()
        {
            for (int a = 0; a < 32; a++) for (int b = a; b < 32; b++) { bool named = b >= World && b < World + Layers.Length; if (named) Physics.IgnoreLayerCollision(a, b, !Touch(a, b)); }
            Physics.reuseCollisionCallbacks = true; EditorUtility.SetDirty(Asset("DynamicsManager"));
        }
    }
}
