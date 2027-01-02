using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
namespace OneWatching.Chars
{
    enum Skin { Peeky, Peeky1996, Mannequin, Person }

    /// <summary>Puts our own materials on whatever model arrives: cloth, fur, glazed porcelain and glass all react to the building's light zones.</summary>
    static class Dress
    {
        static readonly Dictionary<(Object, int, int), Material> made = new(); static readonly Dictionary<string, Shader> shaders = new();
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Reset() { made.Clear(); shaders.Clear(); }
        public static void Release() { foreach (var m in made.Values) if (m) Object.Destroy(m); made.Clear(); }

        public static Shader Find(string name)
        {
            if (shaders.TryGetValue(name, out var s) && s) return s; string id = "OneWatching" + name; s = AssetCatalog.Has<Shader>(id) ? AssetCatalog.Get<Shader>(id) : Shader.Find("OneWatching/" + name);
            if (!s || !s.isSupported) { Env.Warn($"shader OneWatching/{name} is missing or not supported; plain URP materials are used"); s = Shader.Find("Universal Render Pipeline/Lit"); } shaders[name] = s; return s;
        }
        static readonly Color[] cloths = { new(.36f, .11f, .10f), new(.12f, .19f, .24f), new(.46f, .36f, .20f), new(.17f, .24f, .15f), new(.38f, .36f, .33f), new(.24f, .15f, .23f), new(.50f, .27f, .13f), new(.10f, .11f, .13f) };
        static readonly Color[] trousers = { new(.09f, .12f, .19f), new(.13f, .11f, .09f), new(.20f, .19f, .18f), new(.07f, .07f, .08f), new(.24f, .20f, .13f) };
        static readonly Color[] skins = { new(.71f, .50f, .39f), new(.55f, .36f, .26f), new(.36f, .22f, .15f), new(.78f, .58f, .47f) }; static readonly Color[] hairs = { new(.05f, .035f, .025f), new(.13f, .07f, .035f), new(.27f, .17f, .08f), new(.32f, .31f, .30f) };
        static Color Pick(Color[] c, int seed) => c[(seed & 0x7fffffff) % c.Length];

        /// <summary>Replaces the materials of a model. Materials are shared between equal figures.</summary>
        public static void Apply(GameObject model, Skin skin, int seed)
        {
            foreach (var r in model.GetComponentsInChildren<Renderer>(true))
            {
                if (r is not (SkinnedMeshRenderer or MeshRenderer)) continue; var ms = r.sharedMaterials; for (int i = 0; i < ms.Length; i++) if (ms[i]) ms[i] = Get(ms[i], skin, seed, r); r.sharedMaterials = ms;
                r.shadowCastingMode = ShadowCastingMode.On; r.lightProbeUsage = LightProbeUsage.Off; r.reflectionProbeUsage = ReflectionProbeUsage.BlendProbes; if (r is SkinnedMeshRenderer s) { s.updateWhenOffscreen = false; s.quality = SkinQuality.Bone4; s.skinnedMotionVectors = true; }
            }
        }
        /// <summary>A material this file made for a figure, by the name it had in the model.</summary>
        public static Material Get(Material from, Skin skin, int seed, Renderer on = null)
        {
            string n = from.name.ToLowerInvariant(); if (made.ContainsValue(from)) return from; bool plain = !(from.HasProperty("_BaseMap") && from.GetTexture("_BaseMap")); int variant = skin == Skin.Person && plain ? seed & 63 : 0; var key = ((Object)from, (int)skin, variant); if (made.TryGetValue(key, out var m) && m) return m;
            bool peeky = skin is Skin.Peeky or Skin.Peeky1996, glass = n.Contains("glass"), rec = n.StartsWith("emi_"), fur = peeky && n.Contains("fur"), china = skin == Skin.Mannequin && (plain || !n.Contains("cloth") && (n.EndsWith("_body") || n.EndsWith("_head") || n.Contains("porcelain") || n.Contains("lacquer"))) || peeky && (n.Contains("porcelain") || n.Contains("teeth") || on && on.name.Contains("Hands"));
            m = new Material(Find(glass && peeky ? "Lens" : fur ? "Fur" : china ? "Porcelain" : "Actor")) { name = from.name, hideFlags = HideFlags.DontSave }; made[key] = m;
            if (glass && peeky) return m; Copy(from, m);
            if (peeky)
            {
                string t = n.Contains("fur") ? "peeky_fur" : "peeky_parts"; if (skin == Skin.Peeky1996) Maps(m, t + "_1996"); else if (plain && !rec) Maps(m, t);
                m.SetFloat("_VertexAO", 1); if (fur) { m.SetFloat("_Dirt", skin == Skin.Peeky1996 ? .05f : .85f); m.SetFloat("_Matting", skin == Skin.Peeky1996 ? .08f : .75f); m.SetFloat("_FurNew", skin == Skin.Peeky1996 ? 1 : 0); if (!m.GetTexture("_BaseMap")) m.SetColor("_BaseColor", skin == Skin.Peeky1996 ? new Color(.86f, .58f, .12f) : new Color(.52f, .36f, .13f)); }
                else if (plain && !m.GetTexture("_BaseMap")) { var c = n.Contains("bow") ? new Color(.05f, .22f, .21f) : china ? new Color(.83f, .80f, .74f) : new Color(.035f, .035f, .04f); m.SetColor("_BaseColor", c); m.SetFloat("_Metallic", 0); m.SetFloat("_Smoothness", .55f); }
                if (skin == Skin.Peeky && m.HasProperty("_RimOnly")) m.SetFloat("_RimOnly", -2.4f); /* as dark as he has become he would be a hole in the picture: the light of the room comes round his edge. No room light, no edge */
                if (china) { m.SetFloat("_Coat", 1); m.SetFloat("_CoatSmoothness", .93f); m.SetFloat("_CrackAmount", .05f); }
                if (rec) { m.SetColor("_BaseColor", new Color(.10f, .006f, .004f)); m.SetColor("_EmissionColor", Color.black); }
            }
            else if (skin == Skin.Mannequin && china) { m.SetFloat("_VertexAO", plain ? 1 : 2); if (plain) { m.SetColor("_BaseColor", new Color(.74f, .71f, .66f)); m.SetFloat("_Metallic", 0); m.SetFloat("_Smoothness", .62f); } m.SetFloat("_Coat", 1); m.SetFloat("_CoatSmoothness", .9f); }
            else if (plain)
            {
                var c = n.Contains("hair") ? Pick(hairs, seed / 3) : n.Contains("cloth_a") ? Pick(cloths, seed) : n.Contains("cloth_b") ? Pick(trousers, seed / 2) : n.Contains("skin") ? Pick(skins, seed / 5) : from.HasProperty("_BaseColor") ? from.GetColor("_BaseColor") : new Color(.08f, .07f, .065f);
                m.SetColor("_BaseColor", c); m.SetFloat("_Metallic", 0); m.SetFloat("_Smoothness", n.Contains("hair") ? .5f : n.Contains("skin") ? .42f : .24f); m.SetFloat("_VertexAO", 1); if (n.Contains("cloth")) m.SetColor("_SheenColor", c * .25f); if (n.Contains("skin")) m.SetColor("_WrapColor", new Color(.30f, .09f, .05f));
            }
            else { m.SetFloat("_VertexAO", 0); if (n.Contains("head") || n.Contains("skin") || n.Contains("face")) m.SetColor("_WrapColor", new Color(.30f, .09f, .05f)); }
            return m;
        }
        static void Maps(Material m, string name)
        {
            if (AssetCatalog.Has<Texture2D>(name + "_albedo")) { m.SetTexture("_BaseMap", AssetCatalog.Get<Texture2D>(name + "_albedo")); m.SetColor("_BaseColor", Color.white); } if (AssetCatalog.Has<Texture2D>(name + "_normal")) m.SetTexture("_BumpMap", AssetCatalog.Get<Texture2D>(name + "_normal")); if (AssetCatalog.Has<Texture2D>(name + "_mask")) m.SetTexture("_MaskMap", AssetCatalog.Get<Texture2D>(name + "_mask"));
        }
        static void Copy(Material a, Material b)
        {
            void T(string x, string y) { if (a.HasProperty(x) && b.HasProperty(y)) { var t = a.GetTexture(x); if (t) b.SetTexture(y, t); } }
            T("_BaseMap", "_BaseMap"); T("_BumpMap", "_BumpMap"); T("_MetallicGlossMap", "_MaskMap"); T("_MaskMap", "_MaskMap"); if (a.HasProperty("_BaseColor")) b.SetColor("_BaseColor", a.GetColor("_BaseColor")); if (a.HasProperty("_Cull") && b.HasProperty("_Cull")) b.SetFloat("_Cull", a.GetFloat("_Cull"));
            bool mask = b.HasProperty("_MaskMap") && b.GetTexture("_MaskMap"); if (b.HasProperty("_Smoothness")) b.SetFloat("_Smoothness", mask ? 1 : .35f); if (b.HasProperty("_Metallic")) b.SetFloat("_Metallic", mask ? 1 : 0); Clip(a, b);
        }
        /// <summary>Hair with holes in its texture keeps them.</summary>
        public static void Clip(Material a, Material b)
        {
            if (!a.IsKeywordEnabled("_ALPHATEST_ON") || !b.HasProperty("_AlphaClip")) return; b.EnableKeyword("_ALPHATEST_ON"); b.SetFloat("_AlphaClip", 1); if (a.HasProperty("_Cutoff")) b.SetFloat("_Cutoff", a.GetFloat("_Cutoff")); b.SetOverrideTag("RenderType", "TransparentCutout"); b.renderQueue = (int)RenderQueue.AlphaTest;
        }
    }

    /// <summary>
    /// Shell fur on one renderer: the skin plus 3 to 23 copies of it, each a little longer. The copies are extra materials, so one skinned mesh is
    /// skinned once. Few shells are drawn where the player cannot tell; the strand length stays the same.
    /// </summary>
    sealed class FurShells
    {
        static readonly int[] near = { 12, 18, 24 }; readonly Renderer r; readonly Material[][] sets; readonly int[] counts; readonly List<Material> all = new(); int set = -1; Vector4 bend;
        static readonly int Bend = Shader.PropertyToID("_FurBend"), Index = Shader.PropertyToID("_ShellIndex"), Count = Shader.PropertyToID("_ShellCount");
        public static FurShells Make(GameObject model)
        {
            foreach (var r in model.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                var ms = r.sharedMaterials; if (ms.Length == 0 || !ms[^1] || ms[^1].shader.name != "OneWatching/Fur") continue; if (r.sharedMesh && r.sharedMesh.subMeshCount > 1) { Env.Warn($"'{r.name}' has more than one submesh; the fur needs its own"); continue; } return new FurShells(r, ms[^1]);
            }
            return null;
        }
        FurShells(Renderer r, Material skin)
        {
            // Every shell costs as much as a wall and most of them lie over each other: the weakest phone gets fewer, and the outermost first, so that what it covers is not painted at all. The picture is the same in either order.
            this.r = r; bool plain = Tiers.Now.Plain; int n = near[Env.Quality]; counts = plain ? new[] { 7, 5, 4 } : new[] { n, 8, 4 }; sets = new Material[3][];
            for (int s = 0; s < 3; s++) { sets[s] = new Material[counts[s]]; for (int i = 0; i < counts[s]; i++) { var m = new Material(skin) { name = $"fur_{s}_{i}", hideFlags = HideFlags.DontSave }; m.SetFloat(Index, i); m.SetFloat(Count, counts[s]); if (i > 0) { m.SetShaderPassEnabled("ShadowCaster", false); m.SetShaderPassEnabled("DepthOnly", i == counts[s] / 2); m.SetShaderPassEnabled("DepthNormals", i == counts[s] / 2); } m.renderQueue = (int)RenderQueue.AlphaTest + Mathf.Min(plain ? counts[s] - 1 - i : i, 40); sets[s][i] = m; all.Add(m); } }
            Use(0);
        }
        void Use(int s) { if (s == set) return; set = s; r.sharedMaterials = sets[s]; var b = bend; bend = Vector4.positiveInfinity; Push(b); }
        /// <param name="lag">metres the strand tips trail behind, world space</param>
        public void Tick(float distance, Vector3 lag, float wind) { Use(distance < (set == 0 ? 9.5f : 8.5f) ? 0 : distance < (set == 2 ? 17f : 18.5f) ? 1 : 2); Push(new Vector4(lag.x, lag.y, lag.z, wind)); }
        void Push(Vector4 b) { if ((b - bend).sqrMagnitude < 1e-7f) return; bend = b; foreach (var m in sets[set]) m.SetVector(Bend, b); }
        public void Each(System.Action<Material> f) { foreach (var m in all) f(m); }
        public void Destroy() { foreach (var m in all) if (m) Object.Destroy(m); all.Clear(); }
    }
}
