#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;
namespace OneWatching
{
    /// <summary>Editor only. Keeps Art/UI/ow_panel.asset in the project. A build finds the shaders of the interface through this asset; panels made in code alone would not bring them along.</summary>
    public static class PanelAsset
    {
        public const string File = "Assets/Art/UI/ow_panel.asset";
        [InitializeOnLoadMethod] static void Hook() => EditorApplication.delayCall += () => { if (!EditorApplication.isPlayingOrWillChangePlaymode && !EditorApplication.isCompiling && !EditorApplication.isUpdating) Ensure(); };
        /// <summary>Batch mode never reaches delayCall, so the import of the theme makes the asset too.</summary>
        sealed class OnImport : AssetPostprocessor { static void OnPostprocessAllAssets(string[] imported, string[] deleted, string[] moved, string[] movedFrom) { if (System.Array.IndexOf(imported, "Assets/Art/UI/ow_theme.tss") >= 0) Ensure(); } }
        /// <summary>Safe to call any number of times. The catalog must be built after it.</summary>
        public static void Ensure()
        {
            var p = AssetDatabase.LoadAssetAtPath<PanelSettings>(File); var theme = AssetDatabase.LoadAssetAtPath<ThemeStyleSheet>("Assets/Art/UI/ow_theme.tss"); if (theme == null) return;
            if (p == null) { p = ScriptableObject.CreateInstance<PanelSettings>(); p.themeStyleSheet = theme; AssetDatabase.CreateAsset(p, File); AssetDatabase.SaveAssets(); } else if (p.themeStyleSheet != theme) { p.themeStyleSheet = theme; EditorUtility.SetDirty(p); AssetDatabase.SaveAssets(); }
        }
    }
}
#endif
