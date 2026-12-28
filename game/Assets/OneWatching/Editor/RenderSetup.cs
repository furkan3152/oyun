using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
namespace OneWatching.EditorTools
{
    /// <summary>URP assets for the quality levels Low, Medium and High, one shared Forward+ renderer. SettingsService fine-tunes a copy of them at run time.</summary>
    public static class RenderSetup
    {
        public const string Folder = "Assets/Settings"; static readonly string[] levels = { "Low", "Medium", "High" };
        public static void Run()
        {
            Always(); Directory.CreateDirectory(Folder); AssetDatabase.Refresh(); var renderer = Renderer(); var assets = new UniversalRenderPipelineAsset[levels.Length]; for (int i = 0; i < levels.Length; i++) assets[i] = Pipeline(levels[i], i, renderer);
            GraphicsSettings.defaultRenderPipeline = assets[1]; int was = QualitySettings.GetQualityLevel(); var names = QualitySettings.names; if (names.Length != levels.Length) Debug.LogError("Render setup: ProjectSettings/QualitySettings.asset must have exactly the levels Low, Medium, High");
            for (int i = 0; i < Mathf.Min(names.Length, levels.Length); i++) { QualitySettings.SetQualityLevel(i, false); QualitySettings.renderPipeline = assets[i]; } QualitySettings.SetQualityLevel(Mathf.Clamp(was, 0, levels.Length - 1), true);
            // The look is a volume made at run time, so the build cannot see in the project which effects are used
            var strip = GraphicsSettings.GetRenderPipelineSettings<URPShaderStrippingSetting>(); if (strip != null) { strip.stripUnusedPostProcessingVariants = false; strip.stripUnusedVariants = true; var global = GraphicsSettings.GetSettingsForRenderPipeline<UniversalRenderPipeline>(); if (global) EditorUtility.SetDirty(global); }
            else Debug.LogWarning("Render setup: URP global settings are not there yet; run the setup once more so that no post effect is stripped from builds");
            AssetDatabase.SaveAssets();
        }

        /// <summary>Shaders that only code asks for, by name. No material of the project uses them, so without this list a player has none of them and draws lamps, displays and mirrors with the lit shader: dark.</summary>
        public static readonly string[] ByName = { "Universal Render Pipeline/Unlit" };
        public static void Always()
        {
            var s = new SerializedObject(GraphicsSettings.GetGraphicsSettings()); var list = s.FindProperty("m_AlwaysIncludedShaders"); if (list == null) { Debug.LogError("Render setup: the graphics settings have no list of shaders"); return; }
            foreach (var name in ByName) { var sh = Shader.Find(name); if (!sh) { Debug.LogError($"Render setup: shader '{name}' does not exist"); continue; } bool have = false; for (int i = 0; i < list.arraySize; i++) have |= list.GetArrayElementAtIndex(i).objectReferenceValue == sh; if (have) continue; int n = list.arraySize; list.InsertArrayElementAtIndex(n); list.GetArrayElementAtIndex(n).objectReferenceValue = sh; }
            s.ApplyModifiedPropertiesWithoutUndo(); AssetDatabase.SaveAssets();
        }

        static UniversalRendererData Renderer()
        {
            string path = Folder + "/Renderer.asset"; var r = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(path); if (r == null) { r = ScriptableObject.CreateInstance<UniversalRendererData>(); AssetDatabase.CreateAsset(r, path); }
            if (r.postProcessData == null) r.postProcessData = AssetDatabase.LoadAssetAtPath<PostProcessData>(UniversalRenderPipelineAsset.packagePath + "/Runtime/Data/PostProcessData.asset"); ResourceReloader.ReloadAllNullIn(r, UniversalRenderPipelineAsset.packagePath);
            r.renderingMode = RenderingMode.ForwardPlus; r.depthPrimingMode = DepthPrimingMode.Disabled; r.copyDepthMode = CopyDepthMode.AfterOpaques; r.shadowTransparentReceive = false;
            Feature<ScreenSpaceAmbientOcclusion>(r);
            // The waxed floors. Reads the picture of the frame before, so the world shader can lay it over its own reflection instead of over the finished picture.
            Feature<ScreenSpaceReflectionRendererFeature>(r).afterOpaque = false;
            r.SetDirty(); EditorUtility.SetDirty(r); return r;
        }

        static T Feature<T>(UniversalRendererData r) where T : ScriptableRendererFeature
        {
            if (r.TryGetRendererFeature<T>(out var have)) return have; var f = ScriptableObject.CreateInstance<T>(); f.name = typeof(T).Name; AssetDatabase.AddObjectToAsset(f, r); ResourceReloader.ReloadAllNullIn(f, UniversalRenderPipelineAsset.packagePath); AssetDatabase.TryGetGUIDAndLocalFileIdentifier(f, out _, out long id);
            var s = new SerializedObject(r); var list = s.FindProperty("m_RendererFeatures"); var map = s.FindProperty("m_RendererFeatureMap"); int n = list.arraySize; list.InsertArrayElementAtIndex(n); list.GetArrayElementAtIndex(n).objectReferenceValue = f; map.arraySize = n + 1; map.GetArrayElementAtIndex(n).longValue = id; s.ApplyModifiedPropertiesWithoutUndo(); return f;
        }

        static UniversalRenderPipelineAsset Pipeline(string name, int q, ScriptableRendererData renderer)
        {
            string path = $"{Folder}/URP_{name}.asset"; var a = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(path); if (a == null) { a = UniversalRenderPipelineAsset.Create(renderer); AssetDatabase.CreateAsset(a, path); }
            a.supportsHDR = true; a.supportsCameraDepthTexture = true; a.supportsCameraOpaqueTexture = false; a.msaaSampleCount = 1; a.renderScale = 1f; a.shadowDistance = new[] { 14f, 24f, 36f }[q]; a.shadowCascadeCount = 1; a.shadowDepthBias = .6f; a.shadowNormalBias = .5f; a.maxAdditionalLightsCount = 8; a.additionalLightsShadowmapResolution = new[] { 1024, 2048, 4096 }[q]; a.useSRPBatcher = true; a.colorGradingMode = ColorGradingMode.HighDynamicRange; a.colorGradingLutSize = 48; // the low range table holds 1/255 in linear light: dark rooms fall into coloured patches
            // settings without a public setter
            var s = new SerializedObject(a);
            Set("m_MainLightRenderingMode", (int)LightRenderingMode.Disabled); // no sun in a closed mall
            Set("m_MainLightShadowsSupported", 0); Set("m_AdditionalLightsRenderingMode", (int)LightRenderingMode.PerPixel); Set("m_AdditionalLightShadowsSupported", 1); Set("m_AdditionalLightsShadowResolutionTierLow", 256); Set("m_AdditionalLightsShadowResolutionTierMedium", 512); Set("m_AdditionalLightsShadowResolutionTierHigh", new[] { 512, 1024, 2048 }[q]);
            Set("m_SoftShadowsSupported", 1); Set("m_SoftShadowQuality", new[] { 1, 2, 3 }[q]); Set("m_SupportsLightCookies", 1); Set("m_AdditionalLightsCookieResolution", 1024); Set("m_AdditionalLightsCookieFormat", (int)LightCookieFormat.ColorHDR); Set("m_SupportsLightLayers", 1); Set("m_ReflectionProbeBlending", 0); Set("m_ReflectionProbeBoxProjection", 1); Set("m_ReflectionProbeAtlas", 1); Set("m_MixedLightingSupported", 0); Set("m_ScalingMode", 0); Set("m_SupportScreenSpaceLensFlare", 0);
            s.ApplyModifiedPropertiesWithoutUndo(); EditorUtility.SetDirty(a); return a;
            void Set(string prop, int v)
            {
                var p = s.FindProperty(prop); if (p == null) { Debug.LogError($"Render setup: URP has no field '{prop}' any more"); return; }
                switch (p.propertyType) { case SerializedPropertyType.Boolean: p.boolValue = v != 0; break; case SerializedPropertyType.Enum: case SerializedPropertyType.Integer: p.intValue = v; break; default: Debug.LogError($"Render setup: '{prop}' is a {p.propertyType}"); break; }
            }
        }
    }
}
