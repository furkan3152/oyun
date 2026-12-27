using UnityEngine;
namespace OneWatching.World
{
    static class Lay { public const int World = 8, Player = 9, Enemy = 10, Interactable = 11, Prop = 12, Trigger = 13, Sight = 14, CameraHolder = 15, FirstPerson = 16, OtherEyes = 17; public const int SightMask = 1 << Sight; }
    static class Sh
    {
        /// <summary>Lights with exactly this range belong to the pool for moving things; the lightmapped shader skips them because its maps already hold that light.</summary>
        public const float PoolRange = 7.77f;
        public static readonly int Zone = Shader.PropertyToID("_OwZone"), Tint = Shader.PropertyToID("_OwZoneTint"), Wave = Shader.PropertyToID("_OwZoneWave"), Sky = Shader.PropertyToID("_OwZoneSky"), Ground = Shader.PropertyToID("_OwZoneGround"), FlashPos = Shader.PropertyToID("_OwFlashPos"), FlashDir = Shader.PropertyToID("_OwFlashDir"), Params = Shader.PropertyToID("_OwParams");
        public static readonly int BaseMap = Shader.PropertyToID("_BaseMap"), BaseColor = Shader.PropertyToID("_BaseColor"), BumpMap = Shader.PropertyToID("_BumpMap"), BumpScale = Shader.PropertyToID("_BumpScale"), MaskMap = Shader.PropertyToID("_MaskMap"), Metallic = Shader.PropertyToID("_Metallic"), Smoothness = Shader.PropertyToID("_Smoothness"), Occlusion = Shader.PropertyToID("_OcclusionStrength"), Macro = Shader.PropertyToID("_Macro"), EmissionMap = Shader.PropertyToID("_EmissionMap"), EmissionColor = Shader.PropertyToID("_EmissionColor"), EmissionLayer = Shader.PropertyToID("_EmissionLayer"), VertexAO = Shader.PropertyToID("_VertexAO"), Detail = Shader.PropertyToID("_Detail"), DetailMap = Shader.PropertyToID("_DetailMap"), Cull = Shader.PropertyToID("_Cull"), AlphaClip = Shader.PropertyToID("_AlphaClip");
        public static readonly int HasLm = Shader.PropertyToID("_HasLightmaps"), LmMain = Shader.PropertyToID("_LmMain"), LmEmer = Shader.PropertyToID("_LmEmer"), LmDecode = Shader.PropertyToID("_LmDecode"), ZoneId = Shader.PropertyToID("_ZoneId"), PanelGrid = Shader.PropertyToID("_PanelGrid"), PanelOrigin = Shader.PropertyToID("_PanelOrigin"), PanelHole = Shader.PropertyToID("_PanelHole"), ZoneRect = Shader.PropertyToID("_ZoneRect");
        public static readonly int MainTex = Shader.PropertyToID("_MainTex"), On = Shader.PropertyToID("_On"), Signal = Shader.PropertyToID("_Signal"), Kind = Shader.PropertyToID("_Kind"), Rec = Shader.PropertyToID("_Rec"), Gain = Shader.PropertyToID("_Gain"), Breath = Shader.PropertyToID("_Breath"), BreathAmount = Shader.PropertyToID("_BreathAmount"), Smile = Shader.PropertyToID("_Smile"), CrackOrigin = Shader.PropertyToID("_CrackOrigin"), CrackAmount = Shader.PropertyToID("_CrackAmount"), Color = Shader.PropertyToID("_Color"), Strength = Shader.PropertyToID("_Strength"), Layer = Shader.PropertyToID("_Layer"), Dirt = Shader.PropertyToID("_Dirt"), Uv1 = Shader.PropertyToID("_Uv1");
        static readonly System.Collections.Generic.HashSet<string> warned = new(); [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Reset() => warned.Clear();
        /// <summary>file: OneWatchingWorld, name: OneWatching/World</summary>
        public static Shader Get(string name, string file) { var s = AssetCatalog.Get<Shader>(file); if (!s) s = Shader.Find(name); if (!s) { Once("shader " + name + " is missing from the build (add Art/Shaders to the asset catalog or to Always Included Shaders)"); s = Shader.Find("Universal Render Pipeline/Lit"); } return s; }
        public static void Once(string msg) { if (warned.Add(msg)) Debug.LogWarning("World: " + msg); }
    }
}
