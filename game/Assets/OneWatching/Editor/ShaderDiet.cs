using System.Collections.Generic;
using UnityEditor.Build;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
namespace OneWatching.EditorTools
{
    /// <summary>Leaves out the versions of the post effect shaders that this game cannot switch on. Unity cannot know: the look is a volume made at run time (SettingsService, Atmosphere, PanicFx).
    /// The picture uses light bloom without dirt and no transparent output. The curve (AgX by night and day, by lighting.json) is part of the table of colours that is made in every frame: as long as all pipeline assets grade in high range, the picture shaders need no curve of their own. Whoever changes that takes the word out of this list; ShaderDietTests reads the sources and complains otherwise.</summary>
    public sealed class ShaderDiet : IPreprocessShaders
    {
        public static readonly string[] Never = { "_BLOOM_HQ", "_BLOOM_LQ_DIRT", "_BLOOM_HQ_DIRT", "_USE_FAST_SRGB_LINEAR_CONVERSION", "_ENABLE_ALPHA_OUTPUT" };
        public static readonly string[] Curves = { "_TONEMAP_ACES", "_TONEMAP_NEUTRAL", "_TONEMAP_AGX" }; const string HdrGrading = "_HDR_GRADING"; static readonly string[] diet = { "Hidden/Universal Render Pipeline/UberPost", "Hidden/Universal Render Pipeline/FinalPost", "Hidden/Universal Render Pipeline/Bloom" };
        /** the plain version of the building's shaders: only a phone switches it on */ public const string Lean = "_OW_LEAN";
        /** what a glowing disc or a mirror made in code never is */ public static readonly string[] Solid = { "_SURFACE_TYPE_TRANSPARENT", "_ALPHATEST_ON", "_ALPHAMODULATE_ON", "_TRANSPARENT_RECEIVE_FOG" };
        public int callbackOrder => 100;

        public void OnProcessShader(Shader shader, ShaderSnippetData snippet, IList<ShaderCompilerData> data)
        {
            if (shader.keywordSpace.FindKeyword(Lean) is { isValid: true } lean) for (int i = data.Count - 1; i >= 0; i--) if (data[i].buildTarget != UnityEditor.BuildTarget.Android && data[i].shaderKeywordSet.IsEnabled(lean)) data.RemoveAt(i);
            // a shader that only code asks for comes with every version of itself; the code uses the plain, solid one
            if (System.Array.IndexOf(RenderSetup.ByName, shader.name) >= 0) { int all0 = data.Count; foreach (var w in Solid) if (shader.keywordSpace.FindKeyword(w) is { isValid: true } k) for (int i = data.Count - 1; i >= 0; i--) if (data[i].shaderKeywordSet.IsEnabled(k)) data.RemoveAt(i); if (data.Count != all0) Debug.Log($"Shader diet: {shader.name} {snippet.passName} {snippet.shaderType}: {all0} -> {data.Count}"); return; }
            if (System.Array.IndexOf(diet, shader.name) < 0) return; var never = new List<LocalKeyword>(); foreach (var w in Never) Add(w); var (any, all) = Graded(); if (!any) Add(HdrGrading); if (all) foreach (var w in Curves) Add(w);
            int was = data.Count; for (int i = data.Count - 1; i >= 0; i--) foreach (var k in never) if (data[i].shaderKeywordSet.IsEnabled(k)) { data.RemoveAt(i); break; }
            if (data.Count != was) Debug.Log($"Shader diet: {shader.name} {snippet.passName} {snippet.shaderType}: {was} -> {data.Count}");
            void Add(string w) { var k = shader.keywordSpace.FindKeyword(w); if (k.isValid) never.Add(k); }
        }
        /// <summary>Is there a quality level that grades in high range, and do all of them?</summary>
        public static (bool any, bool all) Graded()
        {
            bool any = false, all = true; void See(RenderPipelineAsset p) { if (!(p is UniversalRenderPipelineAsset a)) return; bool high = a.colorGradingMode == ColorGradingMode.HighDynamicRange; any |= high; all &= high; } See(GraphicsSettings.defaultRenderPipeline); for (int i = 0; i < QualitySettings.count; i++) See(QualitySettings.GetRenderPipelineAssetAt(i)); return (any, any && all);
        }
    }
}
