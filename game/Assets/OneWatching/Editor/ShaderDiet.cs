using System.Collections.Generic;
using UnityEditor.Build;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
namespace OneWatching.EditorTools
{
    /// <summary>Leaves out the versions of the post effect shaders that this game cannot switch on. Unity cannot know: the look is a volume made at run time (SettingsService, Atmosphere, PanicFx).
    /// The picture uses the Neutral curve, light bloom without dirt, and no transparent output. Whoever changes that takes the word out of this list; ShaderDietTests reads the sources and complains otherwise.</summary>
    public sealed class ShaderDiet : IPreprocessShaders
    {
        public static readonly string[] Never = { "_TONEMAP_ACES", "_TONEMAP_AGX", "_BLOOM_HQ", "_BLOOM_LQ_DIRT", "_BLOOM_HQ_DIRT", "_USE_FAST_SRGB_LINEAR_CONVERSION", "_ENABLE_ALPHA_OUTPUT" };
        const string HdrGrading = "_HDR_GRADING"; static readonly string[] diet = { "Hidden/Universal Render Pipeline/UberPost", "Hidden/Universal Render Pipeline/FinalPost", "Hidden/Universal Render Pipeline/Bloom" };
        public int callbackOrder => 100;

        public void OnProcessShader(Shader shader, ShaderSnippetData snippet, IList<ShaderCompilerData> data)
        {
            if (System.Array.IndexOf(diet, shader.name) < 0) return; var never = new List<LocalKeyword>(); foreach (var w in Never) Add(w); if (!AnyHdrGrading()) Add(HdrGrading);
            int was = data.Count; for (int i = data.Count - 1; i >= 0; i--) foreach (var k in never) if (data[i].shaderKeywordSet.IsEnabled(k)) { data.RemoveAt(i); break; }
            if (data.Count != was) Debug.Log($"Shader diet: {shader.name} {snippet.passName} {snippet.shaderType}: {was} -> {data.Count}");
            void Add(string w) { var k = shader.keywordSpace.FindKeyword(w); if (k.isValid) never.Add(k); }
        }
        static bool AnyHdrGrading()
        {
            if (GraphicsSettings.defaultRenderPipeline is UniversalRenderPipelineAsset d && d.colorGradingMode == ColorGradingMode.HighDynamicRange) return true;
            for (int i = 0; i < QualitySettings.count; i++) if (QualitySettings.GetRenderPipelineAssetAt(i) is UniversalRenderPipelineAsset a && a.colorGradingMode == ColorGradingMode.HighDynamicRange) return true; return false;
        }
    }
}
