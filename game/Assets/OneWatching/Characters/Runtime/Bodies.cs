using System.Collections.Generic;
using UnityEngine;
namespace OneWatching.Chars
{
    /// <summary>Finds the sculpted model of a figure, or turns one on the lathe (Figure) when the building has none.</summary>
    static class Bodies
    {
        static readonly Dictionary<(FigureKind, int), Mesh[]> turned = new(); static readonly Dictionary<string, Material> plain = new(); static List<GameObject> mannequins;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Reset() { turned.Clear(); plain.Clear(); mannequins = null; tags.Clear(); }
        public static void Release() { foreach (var a in turned.Values) foreach (var m in a) if (m) Object.Destroy(m); foreach (var m in plain.Values) if (m) Object.Destroy(m); foreach (var t in tags.Values) if (t) Object.Destroy(t); Reset(); }

        static GameObject Spawn(GameObject prefab, Transform parent)
        {
            var g = Object.Instantiate(prefab, parent, false); g.name = prefab.name; g.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity); foreach (var c in g.GetComponentsInChildren<Collider>(true)) Object.Destroy(c); return g;
        }
        static bool Skinned(GameObject g) => g && g.GetComponentInChildren<SkinnedMeshRenderer>(true);

        public static GameObject Peeky(Transform parent, bool old, out bool sculpted)
        {
            GameObject g = null; sculpted = false; foreach (var id in new[] { "Peeky", "Peeky_Rig", "peeky_suit" }) { if (!AssetCatalog.Has<GameObject>(id)) continue; var p = AssetCatalog.Get<GameObject>(id); if (!Skinned(p)) continue; g = Spawn(p, parent); if (new RigMap(g.transform).Complete) { sculpted = true; break; } Env.Warn($"model '{id}' has no usable skeleton"); Object.Destroy(g); g = null; }
            if (!g) { Env.Warn("model 'Peeky' is missing; the turned figure is used"); g = Turn(FigureKind.Peeky, 0, parent); }
            if (sculpted) { foreach (var r in g.GetComponentsInChildren<Renderer>(true)) if (r.name == "Peeky_Inner") r.gameObject.SetActive(false); /** who is inside stays inside until the head tears */ new Shape(g, "suit_1996").Set(old ? 1 : 0); }
            Dress.Apply(g, old ? Skin.Peeky1996 : Skin.Peeky, 0); return g;
        }
        /// <param name="number">1 to 8 are the people who stood in the contest; each has a figure of their own. -1 and -2: the figure in Danny's and in Zoe's clothes.</param>
        public static GameObject Mannequin(Transform parent, int seed, int number = 0)
        {
            if (mannequins == null)
            {
                mannequins = new List<GameObject>(); var seen = new HashSet<GameObject>(); foreach (var p in AssetCatalog.All<GameObject>("mannequin")) if (Skinned(p) && seen.Add(p) && new RigMap(p.transform).Complete) mannequins.Add(p);
                if (mannequins.Count == 0) Env.Warn("no rigged model named 'mannequin*'; turned figures are used");
            }
            string who = number switch { -1 => "StandIn_Danny", -2 => "StandIn_Zoe", _ => "Contestant_" + number }; var p1 = number is > 0 and < 9 or -1 or -2 && AssetCatalog.Has<GameObject>(who) ? AssetCatalog.Get<GameObject>(who) : null; if (p1 && !(Skinned(p1) && new RigMap(p1.transform).Complete)) p1 = null;
            var g = p1 ? Spawn(p1, parent) : mannequins.Count > 0 ? Spawn(mannequins[(seed & 0x7fffffff) % mannequins.Count], parent) : Turn(FigureKind.Mannequin, seed & 1, parent); foreach (var a in g.GetComponentsInChildren<Animator>(true)) a.enabled = false; Dress.Apply(g, Skin.Mannequin, seed); return g;
        }
        /// <summary>Which model plays a role. The first name that exists wins.</summary>
        public static string[] Cast(string kind)
        {
            switch ((kind ?? "").ToLowerInvariant())
            {
                case "kid": case "waving_kid": case "kid_a": return new[] { "Kid_a", "Kid_b" }; case "kid_b": case "boy": return new[] { "Kid_b", "Kid_a" }; case "girl": return new[] { "Kid_a", "Kid_b" };
                case "mother": case "mom": return new[] { "Mom", "Crowd_B", "Crowd_F", "Crowd_D" }; case "woman": return new[] { "Crowd_B", "Crowd_D" }; case "man": case "father": return new[] { "Crowd_A", "Crowd_C" }; case "young_woman": return new[] { "Crowd_D", "Crowd_B" }; case "old_man": return new[] { "Crowd_E", "Crowd_A" }; case "old_woman": return new[] { "Crowd_F", "Crowd_B" };
                case "food_worker": case "worker": case "clerk": return new[] { "Crowd_C", "Crowd_A" }; case "guard": case "security": return new[] { "Guard", "Crowd_A", "Crowd_C" }; case "officer_b": return new[] { "Officer_b", "Officer", "Crowd_C", "Crowd_A" }; case "officer": case "police": return new[] { "Officer", "Crowd_C", "Crowd_A" };
                case "detective": return new[] { "Detective" }; case "doctor": return new[] { "Doctor" }; case "nell": return new[] { "Nell" }; case "ricky": return new[] { "Ricky" }; case "zoe": return new[] { "Zoe" }; case "danny": return new[] { "Danny" };
                default: return new[] { kind, "Crowd_A", "Crowd_B" };
            }
        }
        public static bool IsKid(string kind) { kind = (kind ?? "").ToLowerInvariant(); return kind.Contains("kid") || kind is "boy" or "girl" or "nell" or "ricky"; }
        public static bool IsWoman(string kind, int seed) { kind = (kind ?? "").ToLowerInvariant(); return kind.Contains("woman") || kind is "zoe" or "mother" or "mom" or "doctor" or "detective" || kind.Contains("crowd") && (seed & 1) == 1; }
        public static GameObject Person(Transform parent, string kind, int seed)
        {
            foreach (var id in Cast(kind)) if (!string.IsNullOrEmpty(id) && AssetCatalog.Has<GameObject>(id)) { var p = AssetCatalog.Get<GameObject>(id); if (!Skinned(p)) continue; var g = Spawn(p, parent); Dress.Apply(g, Skin.Person, seed); return g; }
            Env.Warn($"no model for '{kind}'; a turned figure is used"); var t = Turn(IsKid(kind) ? FigureKind.Kid : IsWoman(kind, seed) ? FigureKind.Woman : FigureKind.Man, 1 + (seed & 3), parent); Dress.Apply(t, Skin.Person, seed); return t;
        }

        static Material Plain(string name)
        {
            if (plain.TryGetValue(name, out var m) && m) return m; return plain[name] = new Material(Dress.Find("Actor")) { name = name, hideFlags = HideFlags.DontSave };
        }
        /// <summary>Builds a skinned object from a figure. Every material of Peeky gets its own renderer, because his fur draws in layers.</summary>
        public static GameObject Turn(FigureKind kind, int seed, Transform parent)
        {
            var f = Figure.Build(kind, seed); var root = new GameObject(kind.ToString()); root.transform.SetParent(parent, false); var bones = new Transform[f.Joints.Count];
            for (int i = 0; i < bones.Length; i++) { var j = f.Joints[i]; bones[i] = new GameObject(j.Name).transform; bones[i].SetParent(j.Parent < 0 ? root.transform : bones[j.Parent], false); bones[i].localPosition = j.Parent < 0 ? j.Pos : j.Pos - f.Joints[j.Parent].Pos; }
            bool split = kind == FigureKind.Peeky; if (!turned.TryGetValue((kind, seed), out var meshes) || !meshes[0]) turned[(kind, seed)] = meshes = ToMeshes(f, split);
            for (int k = 0; k < meshes.Length; k++)
            {
                var o = new GameObject(split ? f.Parts[k] == "mat_peeky_fur" ? "Peeky_Fur" : f.Parts[k] == "mat_porcelain" ? "Peeky_Hands" : "Peeky_" + f.Parts[k] : "Body"); o.transform.SetParent(root.transform, false); var r = o.AddComponent<SkinnedMeshRenderer>(); r.sharedMesh = meshes[k]; r.bones = bones; r.rootBone = bones[0];
                var b = meshes[k].bounds; b.Expand(split ? 2.4f : 1.4f); r.localBounds = b; var ms = new Material[meshes[k].subMeshCount]; for (int i = 0; i < ms.Length; i++) ms[i] = Plain(f.Parts[split ? k : i]); r.sharedMaterials = ms;
            }
            return root;
        }
        public static Mesh[] ToMeshes(Figure f, bool split)
        {
            var poses = new Matrix4x4[f.Joints.Count]; for (int i = 0; i < poses.Length; i++) poses[i] = Matrix4x4.Translate(-f.Joints[i].Pos); if (!split) return new[] { Bake(f, poses, 0, f.Tris.Count) };
            var r = new Mesh[f.Tris.Count]; for (int i = 0; i < r.Length; i++) r[i] = Bake(f, poses, i, 1); return r;
        }
        static Mesh Bake(Figure f, Matrix4x4[] poses, int first, int count)
        {
            var map = new Dictionary<int, int>(); var v = new List<Vector3>(); var n = new List<Vector3>(); var uv = new List<Vector2>(); var c = new List<Color>(); var w = new List<BoneWeight>(); var t = new List<int>[count];
            for (int p = 0; p < count; p++) { t[p] = new List<int>(f.Tris[first + p].Count); foreach (int i in f.Tris[first + p]) { if (!map.TryGetValue(i, out int k)) { map[i] = k = v.Count; v.Add(f.V[i]); n.Add(f.N[i]); uv.Add(f.UV[i]); c.Add(f.C[i]); var s = f.S[i]; w.Add(new BoneWeight { boneIndex0 = s.A, weight0 = 1 - s.W, boneIndex1 = s.B, weight1 = s.W }); } t[p].Add(k); } }
            var m = new Mesh { name = "figure", hideFlags = HideFlags.DontSave, indexFormat = v.Count > 65000 ? UnityEngine.Rendering.IndexFormat.UInt32 : UnityEngine.Rendering.IndexFormat.UInt16 }; m.SetVertices(v); m.SetNormals(n); m.SetUVs(0, uv); m.SetColors(c); m.boneWeights = w.ToArray(); m.bindposes = poses; m.subMeshCount = count; for (int p = 0; p < count; p++) m.SetTriangles(t[p], p); m.RecalculateTangents(); m.RecalculateBounds(); return m;
        }

        // ---- the number on a mannequin's foot
        static readonly Dictionary<int, Texture2D> tags = new();
        static readonly int[] digits = { 0b111101101101111, 0b010110010010111, 0b111001111100111, 0b111001111001111, 0b101101111001001, 0b111100111001111, 0b111100111101111, 0b111001001010010, 0b111101111101111, 0b111101111001111 };
        /// <summary>A stamped paper tag. The numbers matter to the story, so they must be readable, crooked and a little faded.</summary>
        public static Texture2D Tag(int number)
        {
            if (tags.TryGetValue(number, out var t) && t) return t; const int W = 64, H = 32; var s = number.ToString(); var px = new Color32[W * H]; var rng = new Rng(number * 7 + 3); for (int i = 0; i < px.Length; i++) { float g = .80f + rng.Range(-.05f, .04f); px[i] = new Color(g, g * .94f, g * .80f); }
            int cell = s.Length > 2 ? 4 : 5, width = s.Length * cell * 4 - cell, x0 = (W - width) / 2, y0 = (H - cell * 5) / 2; for (int d = 0; d < s.Length; d++) { int bits = digits[Mathf.Clamp(s[d] - '0', 0, 9)]; for (int y = 0; y < 5 * cell; y++) for (int x = 0; x < 3 * cell; x++) if ((bits >> (14 - (y / cell * 3 + x / cell)) & 1) == 1 && rng.Value > .07f) { int px_ = x0 + d * cell * 4 + x, py = H - 1 - (y0 + y) + (px_ > W / 2 ? 1 : 0); if (px_ >= 0 && px_ < W && py >= 0 && py < H) px[py * W + px_] = Color.Lerp(new Color(.10f, .09f, .16f), px[py * W + px_], rng.Range(0, .22f)); } }
            t = new Texture2D(W, H, TextureFormat.RGBA32, true) { name = "tag_" + number, hideFlags = HideFlags.DontSave, wrapMode = TextureWrapMode.Clamp, anisoLevel = 4 }; t.SetPixels32(px); t.Apply(true, true); return tags[number] = t;
        }
        static Mesh quad; static Mesh Quad { get { if (quad) return quad; quad = new Mesh { name = "tag", hideFlags = HideFlags.DontSave }; quad.vertices = new Vector3[] { new(-.5f, -.5f), new(.5f, -.5f), new(-.5f, .5f), new(.5f, .5f) }; quad.uv = new Vector2[] { new(0, 0), new(1, 0), new(0, 1), new(1, 1) }; quad.triangles = new[] { 0, 1, 2, 1, 3, 2, 0, 2, 1, 1, 2, 3 }; quad.RecalculateNormals(); quad.normals = new[] { Vector3.forward, Vector3.forward, Vector3.forward, Vector3.forward }; quad.tangents = new[] { new Vector4(1, 0, 0, 1), new Vector4(1, 0, 0, 1), new Vector4(1, 0, 0, 1), new Vector4(1, 0, 0, 1) }; return quad; } }
        public static Renderer HangTag(RigMap map, int number, out Material material)
        {
            string printed = $"mannequin_number_{number}_albedo"; material = new Material(Dress.Find("Actor")) { name = "tag", hideFlags = HideFlags.DontSave }; material.SetTexture("_BaseMap", AssetCatalog.Has<Texture2D>(printed) ? AssetCatalog.Get<Texture2D>(printed) : Tag(number)); material.SetFloat("_Smoothness", .15f); material.SetFloat("_Metallic", 0);
            foreach (var t in map.Model.GetComponentsInChildren<Renderer>(true)) if (t.name == "Tag") { t.sharedMaterial = material; return t; } // the shop's own card on its cord
            var g = new GameObject("Tag"); g.AddComponent<MeshFilter>().sharedMesh = Quad; var r = g.AddComponent<MeshRenderer>(); r.sharedMaterial = material;
            // tied round the right ankle, hanging over the instep
            var foot = map.Has(Bone.FootR) ? map[Bone.FootR] : map.Model; var m = map.Model; g.transform.SetParent(foot, true); g.transform.SetPositionAndRotation(foot.position + m.rotation * new Vector3(.012f, -.018f, .062f) * map.Scale, m.rotation * Quaternion.Euler(-52f, 0, 5f) * Quaternion.Euler(0, 180, 0)); var s = foot.lossyScale; g.transform.localScale = new Vector3(.058f / Mathf.Max(.001f, s.x), .029f / Mathf.Max(.001f, s.y), 1); return r;
        }
    }
}
