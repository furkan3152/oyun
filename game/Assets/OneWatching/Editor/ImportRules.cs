using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEditor.AssetImporters;
using UnityEngine;
namespace OneWatching.EditorTools
{
    public enum TextureKind { Color, Normal, Data, Lightmap, UI, Cookie }

    /// <summary>What a file is, decided by its folder and its name only, so a rebuilt asset always imports the same way.</summary>
    public static class ArtNames
    {
        public const string Art = "Assets/Art/", Audio = "Assets/Audio/", Humans = Art + "Chars/Humans/", Chars = Art + "Chars/", Mannequins = Chars + "Monsters/Mannequins/";
        /// <summary>Meshes that are taken apart while the game runs: rooms and props are joined per room, Danny's own arms are cut out of his body, people and mannequins become crowds and full houses.</summary>
        public static bool Read(string model) => !model.StartsWith(Chars, StringComparison.Ordinal) || model.StartsWith(Humans, StringComparison.Ordinal) || model.StartsWith(Mannequins, StringComparison.Ordinal);
        public static bool Ours(string path) => path.StartsWith(Art, StringComparison.Ordinal) || path.StartsWith(Audio, StringComparison.Ordinal);
        static readonly string[] normal = { "_n", "_N", "_normal" }, data = { "_m", "_M", "_MS", "_MOS", "_mask", "_rough", "_ao", "_height", "_detail" };
        public static TextureKind Texture(string path)
        {
            string n = Path.GetFileNameWithoutExtension(path);
            if (path.StartsWith(Art + "Lightmaps/", StringComparison.Ordinal)) return TextureKind.Lightmap;
            if (n.StartsWith("cookie_", StringComparison.Ordinal)) return TextureKind.Cookie;
            foreach (var s in normal) if (n.EndsWith(s, StringComparison.Ordinal)) return TextureKind.Normal;
            foreach (var s in data) if (n.EndsWith(s, StringComparison.Ordinal)) return TextureKind.Data;
            return path.StartsWith(Art + "UI/", StringComparison.Ordinal) ? TextureKind.UI : TextureKind.Color;
        }
        /// <summary>"HumanRig|walk" is the clip "walk".</summary>
        public static string Clip(string take) { int i = take.LastIndexOf('|'); return i < 0 ? take : take.Substring(i + 1); }
        static readonly string[] once = { "start", "end", "in", "out", "peek", "jump", "open", "fall", "get", "die", "collapse", "turn", "kill", "grab" }, loops = { "loop", "idle", "walk", "run", "breath", "sleep", "dance", "statue", "cycle", "crawl", "sway" };
        /// <summary>Only for clips that no manifest describes. People loop unless the name says it happens once; monsters loop only when the name says so.</summary>
        public static bool GuessLoop(string clip, bool human) { var w = clip.ToLowerInvariant().Split('_', '-', '.'); foreach (var p in w) if (Array.IndexOf(once, p) >= 0) return false; if (human) return true; foreach (var p in w) if (Array.IndexOf(loops, p) >= 0) return true; return false; }

        /// <summary>Loop flags from the json files next to a model: { "clips": { "walk": { "loop": true } } } or { "clips": [ { "name": "walk", "loop": true } ] }.</summary>
        public static Dictionary<string, bool> Loops(IEnumerable<string> jsonTexts)
        {
            var r = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);
            foreach (var t in jsonTexts)
            {
                JToken root; try { root = JToken.Parse(t); } catch (Newtonsoft.Json.JsonException) { continue; }
                var clips = root is JObject o ? o["clips"] ?? o["animations"] : null;
                if (clips is JObject m) foreach (var (k, v) in m) Put(k, v is JObject c ? c["loop"] : v);
                else if (clips is JArray a) foreach (var v in a) if (v is JObject c && (string)c["name"] is { } n) Put(n, c["loop"]);
            }
            return r;
            void Put(string n, JToken v) { if (v != null && v.Type is JTokenType.Boolean or JTokenType.Integer) r[Clip(n)] = (bool)v; }
        }
    }

    /// <summary>Import settings by folder. Raise Version when a rule changes and everything is imported again.</summary>
    public sealed class ImportRules : AssetPostprocessor
    {
        const uint Version = 1; public override uint GetVersion() => Version; public override int GetPostprocessOrder() => 10;
        bool Mine => ArtNames.Ours(assetPath);

        void OnPreprocessTexture()
        {
            if (!Mine) return; var t = (TextureImporter)assetImporter; var kind = ArtNames.Texture(assetPath); bool hdr = assetPath.EndsWith(".exr", StringComparison.OrdinalIgnoreCase) || assetPath.EndsWith(".hdr", StringComparison.OrdinalIgnoreCase);
            t.textureType = kind == TextureKind.Normal ? TextureImporterType.NormalMap : TextureImporterType.Default; t.textureShape = TextureImporterShape.Texture2D; t.isReadable = false; t.streamingMipmaps = false;
            t.sRGBTexture = kind is TextureKind.Color or TextureKind.UI && !hdr; t.alphaSource = TextureImporterAlphaSource.FromInput; t.alphaIsTransparency = kind == TextureKind.UI;
            t.mipmapEnabled = kind != TextureKind.UI; t.npotScale = PhoneRules.Square(context.selectedBuildTarget, t, kind) ? TextureImporterNPOTScale.ToLarger : TextureImporterNPOTScale.None; t.mipmapFilter = kind is TextureKind.Color or TextureKind.Data ? TextureImporterMipFilter.KaiserFilter : TextureImporterMipFilter.BoxFilter;
            t.wrapMode = kind is TextureKind.UI or TextureKind.Lightmap or TextureKind.Cookie ? TextureWrapMode.Clamp : TextureWrapMode.Repeat; t.filterMode = kind is TextureKind.Color or TextureKind.Normal or TextureKind.Data ? FilterMode.Trilinear : FilterMode.Bilinear;
            t.anisoLevel = kind is TextureKind.UI or TextureKind.Cookie or TextureKind.Lightmap ? 1 : 8; t.maxTextureSize = 4096;
            // BC7 / BC5 / BC6H on the desktop; the art has many soft gradients that band in BC1
            t.textureCompression = kind == TextureKind.Cookie ? TextureImporterCompression.Uncompressed : TextureImporterCompression.CompressedHQ; t.crunchedCompression = false; t.ignoreMipmapLimit = kind is TextureKind.UI or TextureKind.Lightmap or TextureKind.Cookie;
            // Phones read ASTC. The desktop does not look at this, so no version has to be raised: PhoneRules.Pictures imports for Android what is not as it should be, and nothing else.
            if (kind != TextureKind.Cookie) { t.GetSourceTextureWidthAndHeight(out int w, out int h); t.SetPlatformTextureSettings(new TextureImporterPlatformSettings { name = PhoneRules.Platform, overridden = true, maxTextureSize = PhoneRules.TextureSize(kind, Mathf.Max(w, h)), format = PhoneRules.Format(kind, assetPath), compressionQuality = 50, crunchedCompression = false }); }
        }

        void OnPreprocessAudio()
        {
            if (!Mine) return; var a = (AudioImporter)assetImporter; a.forceToMono = false; a.ambisonic = false; bool music = assetPath.StartsWith(ArtNames.Audio + "Music/", StringComparison.Ordinal), voice = assetPath.StartsWith(ArtNames.Audio + "VO/", StringComparison.Ordinal), bed = assetPath.StartsWith(ArtNames.Audio + "Ambience/", StringComparison.Ordinal);
            // Everything is loaded with the catalog and nothing streams: stems start on the same sample and no sound waits for the disk. Only short effects are kept unpacked.
            bool small = !music && !voice && !bed && new FileInfo(assetPath).Length < 48 * 1024; a.loadInBackground = false;
            var s = a.defaultSampleSettings; s.loadType = small ? AudioClipLoadType.DecompressOnLoad : AudioClipLoadType.CompressedInMemory; s.compressionFormat = AudioCompressionFormat.Vorbis; s.quality = music ? .85f : voice ? .75f : .8f; s.sampleRateSetting = AudioSampleRateSetting.PreserveSampleRate; s.preloadAudioData = true; a.defaultSampleSettings = s;
            // The same loading as on the desktop, because a stem that streams would not start on the same sample: only fewer bits. What is not needed is not in the memory there anyway, see PhoneContent.
            s.quality = PhoneRules.SoundQuality(music, voice, bed); a.SetOverrideSampleSettings(PhoneRules.Platform, s);
        }

        void OnPreprocessModel()
        {
            if (!Mine) return; var m = (ModelImporter)assetImporter; bool chars = assetPath.StartsWith(ArtNames.Chars, StringComparison.Ordinal), human = assetPath.StartsWith(ArtNames.Humans, StringComparison.Ordinal);
            m.globalScale = 1f; m.useFileScale = true; m.bakeAxisConversion = false; m.importCameras = m.importLights = m.importVisibility = m.importConstraints = false; m.addCollider = false; m.generateSecondaryUV = false; m.swapUVChannels = false;
            m.importNormals = ModelImporterNormals.Import; m.importTangents = ModelImporterTangents.CalculateMikk; m.meshCompression = ModelImporterMeshCompression.Off; m.meshOptimizationFlags = MeshOptimizationFlags.Everything; m.keepQuads = false; m.weldVertices = true; m.indexFormat = ModelImporterIndexFormat.Auto;
            m.isReadable = ArtNames.Read(assetPath);
            m.importBlendShapes = chars; if (chars) { m.importBlendShapeNormals = ModelImporterNormals.Calculate; m.normalSmoothingAngle = 180f; }
            m.materialImportMode = ModelImporterMaterialImportMode.ImportViaMaterialDescription; m.materialLocation = ModelImporterMaterialLocation.InPrefab; m.maxBonesPerVertex = 4; m.skinWeights = ModelImporterSkinWeights.Standard;
            m.optimizeGameObjects = false; m.importAnimation = chars && !CharacterSetup.Still.Contains(assetPath);
            if (!chars) { m.animationType = ModelImporterAnimationType.None; return; }
            m.animationType = human ? ModelImporterAnimationType.Human : ModelImporterAnimationType.Generic; m.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
            m.animationCompression = ModelImporterAnimationCompression.KeyframeReduction; m.animationRotationError = .1f; m.animationPositionError = .1f; m.animationScaleError = .5f; m.resampleCurves = true;
        }

        void OnPreprocessAnimation()
        {
            if (!Mine) return; var m = (ModelImporter)assetImporter; var takes = m.defaultClipAnimations; if (takes == null || takes.Length == 0) return;
            string dir = Path.GetDirectoryName(assetPath); var texts = new List<string>(); foreach (var d in new[] { dir, Path.GetDirectoryName(dir) }) if (d != null && Directory.Exists(d) && d.Replace('\\', '/').StartsWith(ArtNames.Chars.TrimEnd('/'), StringComparison.Ordinal)) foreach (var f in Directory.GetFiles(d, "*.json").OrderBy(x => x, StringComparer.Ordinal)) { context.DependsOnSourceAsset(f.Replace('\\', '/')); texts.Add(File.ReadAllText(f)); }
            var loops = ArtNames.Loops(texts);
            foreach (var c in takes)
            {
                c.name = ArtNames.Clip(c.name); bool loop = loops.TryGetValue(c.name, out var l) ? l : ArtNames.GuessLoop(c.name, assetPath.StartsWith(ArtNames.Humans, StringComparison.Ordinal)); c.loopTime = loop; c.loopPose = false;
                // the clips are made in place: whatever the root does belongs to the pose
                c.lockRootRotation = c.lockRootHeightY = c.lockRootPositionXZ = true; c.keepOriginalOrientation = c.keepOriginalPositionY = c.keepOriginalPositionXZ = true; c.maskType = ClipAnimationMaskType.None;
            }
            m.clipAnimations = takes;
        }

        static bool queued;
        static void OnPostprocessAllAssets(string[] imported, string[] deleted, string[] moved, string[] movedFrom)
        {
            if (queued || Application.isBatchMode || !imported.Concat(deleted).Concat(moved).Concat(movedFrom).Any(ArtNames.Ours)) return;
            queued = true; EditorApplication.delayCall += () => { queued = false; if (!EditorApplication.isPlayingOrWillChangePlaymode) CatalogBuilder.Rebuild(false); };
        }
    }
}
