using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEngine;
namespace OneWatching.EditorTools
{
    /// <summary>What the characters need after their first import: an exact humanoid mapping and materials with textures.</summary>
    public static class CharacterSetup
    {
        [MenuItem("OneWatching/Set Up Characters", priority = 21)]
        public static void Run()
        {
            foreach (var path in Models())
            {
                var m = (ModelImporter)AssetImporter.GetAtPath(path); bool dirty = Materials(m, path); if (m.isReadable != ArtNames.Read(path)) { m.isReadable = !m.isReadable; dirty = true; } if (path.StartsWith(ArtNames.Humans, StringComparison.Ordinal)) dirty |= Avatar(m, path);
                if (dirty) m.SaveAndReimport();
                if (path.StartsWith(ArtNames.Humans, StringComparison.Ordinal)) Check(path);
            }
        }
        static IEnumerable<string> Models() => !AssetDatabase.IsValidFolder(ArtNames.Chars.TrimEnd('/')) ? Enumerable.Empty<string>() : AssetDatabase.FindAssets("t:Model", new[] { ArtNames.Chars.TrimEnd('/') }).Select(AssetDatabase.GUIDToAssetPath).Distinct().OrderBy(p => p, StringComparer.Ordinal);

        // ---- humanoid
        /// <summary>The generated skeletons use Unity's own bone names without spaces ("LeftUpperArm", "LeftIndexProximal"), and rest in a T-pose.</summary>
        public static List<HumanBone> Map(ICollection<string> bones, IEnumerable<string> traits)
        {
            var r = new List<HumanBone>(); foreach (var t in traits) { string b = t.Replace(" ", ""); if (bones.Contains(b)) r.Add(new HumanBone { humanName = t, boneName = b, limit = new HumanLimit { useDefaultValues = true } }); }
            return r;
        }
        /// <summary>Files that are being read without their clips. A file with clips comes out of the import standing in the first frame of the first one, and an avatar measured on that takes the frame for the T-pose: every clip is then bent by it, arms behind the back, hips askew.</summary>
        public static readonly HashSet<string> Still = new(); const string Measured = "measured in its T-pose";
        /// <summary>Arms out to both sides, straight, and legs down: the pose an avatar has to be measured in.</summary>
        public static bool TPose(Transform root, out string why)
        {
            var at = new Dictionary<string, Vector3>(); void Walk(Transform t, Vector3 p, Quaternion q) { at[t.name] = p; for (int i = 0; i < t.childCount; i++) { var c = t.GetChild(i); Walk(c, p + q * c.localPosition, q * c.localRotation); } }
            Walk(root, Vector3.zero, Quaternion.identity); why = null; foreach (var (from, to, way) in new[] { ("LeftUpperArm", "LeftLowerArm", 0), ("LeftLowerArm", "LeftHand", 0), ("RightUpperArm", "RightLowerArm", 0), ("RightLowerArm", "RightHand", 0), ("LeftUpperLeg", "LeftLowerLeg", 1), ("RightUpperLeg", "RightLowerLeg", 1) })
            {
                if (!at.TryGetValue(from, out var a) || !at.TryGetValue(to, out var b)) continue; var d = (b - a).normalized; float k = way == 0 ? Mathf.Abs(d.x) : -d.y; if (k < .94f) { why = $"{from} points to {d:0.00}"; return false; }
            }
            return true;
        }
        static bool Avatar(ModelImporter m, string path)
        {
            var go = AssetDatabase.LoadAssetAtPath<GameObject>(path); if (go == null) return false; var all = go.GetComponentsInChildren<Transform>(true); var human = Map(new HashSet<string>(all.Select(t => t.name)), HumanTrait.BoneName);
            if (human.Count < 15) { Debug.LogWarning($"Characters: {path} has only {human.Count} known bones, humanoid mapping is left to the importer"); return false; }
            var d = m.humanDescription; bool known = d.human != null && d.human.Length == human.Count && d.skeleton != null && d.skeleton.Length == all.Length && d.human.Zip(human, (a, b) => a.humanName == b.humanName && a.boneName == b.boneName).All(x => x);
            // the importer's own guess straightens the arms of that first frame but leaves them twisted, so the look of the skeleton proves nothing: a file that was measured here says so
            bool moves = m.importedTakeInfos is { Length: > 0 }; if (known && (!moves || m.userData == Measured)) return false;
            if (moves)
            {
                Still.Add(path); try { m.SaveAndReimport(); go = AssetDatabase.LoadAssetAtPath<GameObject>(path); all = go.GetComponentsInChildren<Transform>(true); } finally { Still.Remove(path); }
                if (!TPose(go.transform, out var why)) Debug.LogError($"Characters: {path} does not rest in a T-pose, its clips will be bent: {why}");
            }
            d.human = human.ToArray(); d.skeleton = all.Select(t => new SkeletonBone { name = t.name, position = t.localPosition, rotation = t.localRotation, scale = t.localScale }).ToArray();
            d.upperArmTwist = d.lowerArmTwist = d.upperLegTwist = d.lowerLegTwist = .5f; d.armStretch = d.legStretch = .05f; d.feetSpacing = 0f; d.hasTranslationDoF = false; m.humanDescription = d; m.autoGenerateAvatarMappingIfUnspecified = false; if (moves) m.userData = Measured; Debug.Log($"Characters: {path} measured in its T-pose"); return true;
        }
        static void Check(string path) { var a = AssetDatabase.LoadAllAssetsAtPath(path).OfType<Avatar>().FirstOrDefault(); if (a == null || !a.isValid || !a.isHuman) Debug.LogError($"Characters: {path} has no valid humanoid avatar"); }

        // ---- materials
        /// <summary>Texture files of a material: from the json next to the model ({"materials": {name: {BC, N, MOS}}}), otherwise by name.</summary>
        public static (string color, string normal, string mask) Textures(string material, JObject json, ICollection<string> files)
        {
            if (json?["materials"]?[material] is JObject j) return (S(j, "BC", "albedo", "color"), S(j, "N", "normal"), S(j, "MOS", "mask"));
            string b = Bare(material);
            return (F("_albedo", "_BC", "_A"), F("_normal", "_N"), F("_mask", "_MOS", "_MS"));
            string F(params string[] ends) { foreach (var e in ends) foreach (var p in new[] { b, "T_" + b }) { var f = files.FirstOrDefault(x => string.Equals(Path.GetFileNameWithoutExtension(x), p + e, StringComparison.OrdinalIgnoreCase)); if (f != null) return f; } return null; }
            static string S(JObject o, params string[] keys) { foreach (var k in keys) if (o[k] is { Type: JTokenType.String } t) return (string)t; return null; }
        }
        static string Bare(string material) => material.StartsWith("mat_", StringComparison.Ordinal) ? material.Substring(4) : material;
        /// <summary>Lamps ("emi_x") glow in the colour the model gives them; lenses and eyes ("x_glass") are dark and mirror-smooth. Once made, a material can be tuned by hand.</summary>
        static void Plain(Material m, bool lamp, Material from)
        {
            if (from == null) return; var c = from.HasProperty("_BaseColor") ? from.GetColor("_BaseColor") : from.color; m.SetColor("_BaseColor", lamp ? c * .2f : c); m.SetFloat("_Smoothness", lamp ? .6f : .96f); m.SetFloat("_Metallic", 0);
            if (lamp) { m.SetColor("_EmissionColor", c * 5f); m.EnableKeyword("_EMISSION"); m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeIndirectEmission; }
        }
        static bool Materials(ModelImporter m, string path)
        {
            string dir = Path.GetDirectoryName(path).Replace('\\', '/'), model = Path.GetFileNameWithoutExtension(path), jf = $"{dir}/{model}.json"; JObject json = null; if (File.Exists(jf)) try { json = JObject.Parse(File.ReadAllText(jf)); } catch (Newtonsoft.Json.JsonException x) { Debug.LogWarning($"Characters: {jf}: {x.Message}"); }
            var files = Directory.GetFiles(dir).Select(f => f.Replace('\\', '/')).Where(f => f.EndsWith(".png") || f.EndsWith(".jpg")).ToList(); var map = m.GetExternalObjectMap(); bool dirty = false;
            var names = AssetDatabase.LoadAllAssetsAtPath(path).OfType<Material>().Select(x => x.name).Concat(map.Keys.Where(k => k.type == typeof(Material)).Select(k => k.name)).Distinct().ToList();
            foreach (var n in names)
            {
                var (c, nm, mk) = Textures(n, json, files); bool lamp = n.StartsWith("emi_", StringComparison.Ordinal), glass = n.EndsWith("_glass", StringComparison.Ordinal); if (c == null && !lamp && !glass) continue; // plain colours stay as the model has them
                var mat = Asset(n); string clean = Bare(n) + "_1996"; var (cc, cn, cm) = Textures(clean, null, files); if (cc != null) { var old96 = Asset(clean); Fill(old96, Tex(cc), Tex(cn), Tex(cm), null); EditorUtility.SetDirty(old96); } // the same skin on the day of the show
                var info = json?["materials"]?[n] as JObject; if (c != null) Fill(mat, Tex(c), Tex(nm), Tex(mk), info); else Plain(mat, lamp, AssetDatabase.LoadAllAssetsAtPath(path).OfType<Material>().FirstOrDefault(x => x.name == n)); EditorUtility.SetDirty(mat);
                var id = new AssetImporter.SourceAssetIdentifier(typeof(Material), n); if (!map.TryGetValue(id, out var old) || old != mat) { m.AddRemap(id, mat); dirty = true; }
            }
            AssetDatabase.SaveAssets(); return dirty;
            Material Asset(string n) { string file = $"{dir}/{(n.EndsWith("_1996") ? "" : model + "_")}{n}.mat"; var mat = AssetDatabase.LoadAssetAtPath<Material>(file); if (mat == null) { mat = new Material(Shader.Find("Universal Render Pipeline/Lit")); AssetDatabase.CreateAsset(mat, file); } return mat; }
            Texture2D Tex(string f) => f == null ? null : AssetDatabase.LoadAssetAtPath<Texture2D>(f.Contains('/') ? f : $"{dir}/{f}");
        }
        /// <summary>R metal, G occlusion, A smoothness: one file serves URP's metallic and occlusion slots.</summary>
        static void Fill(Material m, Texture2D color, Texture2D normal, Texture2D mask, JObject info)
        {
            m.SetTexture("_BaseMap", color); m.SetColor("_BaseColor", Color.white); m.SetFloat("_WorkflowMode", 1); Slot("_BumpMap", normal, "_NORMALMAP"); Slot("_MetallicGlossMap", mask, "_METALLICSPECGLOSSMAP"); Slot("_OcclusionMap", mask, "_OCCLUSIONMAP");
            m.SetFloat("_BumpScale", 1); m.SetFloat("_OcclusionStrength", 1); m.SetFloat("_Smoothness", mask ? 1f : .3f); m.SetFloat("_Metallic", 0); m.SetFloat("_SmoothnessTextureChannel", 0);
            bool cut = (bool?)info?["cutout"] ?? false, two = (bool?)info?["double_sided"] ?? (bool?)info?["doubleSided"] ?? cut; m.SetFloat("_AlphaClip", cut ? 1 : 0); m.SetFloat("_Cutoff", .4f); if (cut) m.EnableKeyword("_ALPHATEST_ON"); else m.DisableKeyword("_ALPHATEST_ON"); m.SetOverrideTag("RenderType", cut ? "TransparentCutout" : "Opaque"); m.renderQueue = cut ? 2450 : -1;
            m.SetFloat("_Cull", two ? 0 : 2); m.doubleSidedGI = two; m.enableInstancing = false;
            void Slot(string p, Texture2D t, string key) { m.SetTexture(p, t); if (t) m.EnableKeyword(key); else m.DisableKeyword(key); }
        }
    }
}
