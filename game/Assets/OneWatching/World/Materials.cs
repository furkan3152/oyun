using System.Collections.Generic;
using UnityEngine;
namespace OneWatching.World
{
    /// <summary>Makes the materials. One instance per name and zone; everything shares one shader, so the SRP batcher keeps them together.</summary>
    sealed class MaterialBank
    {
        readonly WorldManifest manifest; readonly Dictionary<(string, int, bool), Material> made = new(); readonly Dictionary<Material, Material> converted = new(); readonly Shader world, terrazzo, glass;
        public MaterialBank(WorldManifest m) { manifest = m; world = Sh.Get("OneWatching/World", "OneWatchingWorld"); terrazzo = Sh.Get("OneWatching/Terrazzo", "OneWatchingTerrazzo"); glass = Sh.Get("OneWatching/Glass", "OneWatchingGlass"); }
        public struct Zone { public int Index; public Texture Main, Emer; public Vector4 Decode; public Vector4 Rect, Hole, PanelOrigin, PanelGrid; public bool Mapped => Main || Emer; }

        /// <summary>A material of the building. mapped = the mesh has lightmap uvs.</summary>
        public Material Get(string name, in Zone z, bool mapped, float tiling = 1f)
        {
            mapped &= z.Mapped; var key = (name + (tiling != 1f ? "@" + tiling : ""), z.Index, mapped); if (made.TryGetValue(key, out var m)) return m;
            var s = manifest.Find(Clean(name)); if (s == null) { Sh.Once($"no description for material '{name}'"); s = new MatSpec { Name = name, Base = "smooth_a", Mask = "smooth_m", Color = new Color(.6f, .58f, .54f) }; }
            m = Make(s, tiling, z.Index, name.Contains("terrazzo")); if (mapped) { m.EnableKeyword("_OW_LIGHTMAPS"); m.SetFloat(Sh.HasLm, 1); m.SetTexture(Sh.LmMain, z.Main ? z.Main : Texture2D.blackTexture); m.SetTexture(Sh.LmEmer, z.Emer ? z.Emer : Texture2D.blackTexture); m.SetVector(Sh.LmDecode, z.Decode); }
            if (m.shader == terrazzo) { m.SetVector(Sh.ZoneRect, z.Rect); m.SetVector(Sh.PanelHole, z.Hole); m.SetVector(Sh.PanelOrigin, z.PanelOrigin); m.SetVector(Sh.PanelGrid, z.PanelGrid); }
            return made[key] = m;
        }
        public Material Shared(string name) => Get(name, new Zone { Index = -1 }, false);
        static string Clean(string n) { int i = n.IndexOf(" (Instance)", System.StringComparison.Ordinal); if (i > 0) n = n.Substring(0, i); i = n.LastIndexOf('.'); return i > 0 && i == n.Length - 4 && char.IsDigit(n[i + 1]) ? n.Substring(0, i) : n; }

        Material Make(MatSpec s, float tiling, int zone, bool polished)
        {
            if (s.Transparent && !s.Emits) { var g = new Material(glass) { name = s.Name }; var gc = s.Color; gc.a = s.Alpha; g.SetColor(Sh.BaseColor, gc); g.SetFloat(Sh.Smoothness, s.Smooth); g.SetFloat(Sh.Dirt, .15f); g.SetFloat(Sh.ZoneId, zone); return g; }
            var m = new Material(polished ? terrazzo : world) { name = s.Name, enableInstancing = false }; m.SetColor(Sh.BaseColor, s.Color); m.SetFloat(Sh.ZoneId, zone);
            var a = s.Base != null ? AssetCatalog.Need<Texture2D>(s.Base) : null; if (a) m.SetTexture(Sh.BaseMap, a); float t = s.Tiling * tiling; if (t != 1) m.SetTextureScale(Sh.BaseMap, new Vector2(t, t));
            var n = s.Normal != null ? AssetCatalog.Get<Texture2D>(s.Normal) : null; if (n) m.SetTexture(Sh.BumpMap, n); m.SetFloat(Sh.BumpScale, s.NormalScale);
            var k = s.Mask != null ? AssetCatalog.Get<Texture2D>(s.Mask) : null; if (k) m.SetTexture(Sh.MaskMap, k);
            // The mask scales smoothness; metalness is one number per material, as in the light baker.
            m.SetFloat(Sh.Metallic, s.Metallic); m.SetFloat(Sh.Smoothness, k && !s.MaskHasAO ? Mathf.Clamp01(s.Smooth * 1.6f) : Mathf.Clamp01(s.Smooth));
            m.SetFloat(Sh.Occlusion, k && s.MaskHasAO ? 1 : 0); m.SetFloat(Sh.VertexAO, s.VertexAO); m.SetFloat(Sh.Macro, s.MaskHasAO ? .18f : .05f);
            if (s.Detail > 0 && AssetCatalog.Get<Texture2D>("T_props_detail") is { } d) { m.SetTexture(Sh.DetailMap, d); m.SetFloat(Sh.Detail, s.Detail); }
            if (s.Emits) { m.SetColor(Sh.EmissionColor, s.Emission); m.SetFloat(Sh.EmissionLayer, s.Layer); if (s.EmissionTex != null && AssetCatalog.Get<Texture2D>(s.EmissionTex) is { } e) m.SetTexture(Sh.EmissionMap, e); }
            if (s.Through > 0) m.SetFloat(Sh.Through, s.Through); if (s.DoubleSided) m.SetFloat(Sh.Cull, 0); if (s.Cutout) { m.EnableKeyword("_ALPHATEST_ON"); m.SetFloat(Sh.AlphaClip, 1); m.renderQueue = 2450; } return m;
        }
        /// <summary>Gives a loaded model the materials of this world: by name when the name is known, otherwise by copying what a standard material says.</summary>
        public void Dress(GameObject g, int zone, in Zone look, bool mapped)
        {
            foreach (var r in g.GetComponentsInChildren<Renderer>(true))
            {
                if (r is ParticleSystemRenderer) continue; var ms = r.sharedMaterials; bool change = false;
                for (int i = 0; i < ms.Length; i++)
                {
                    var src = ms[i]; if (src && src.shader && src.shader.name.StartsWith("OneWatching/")) continue; string n = src ? Clean(src.name) : "mat_wall_cream"; change = true;
                    ms[i] = mapped ? Get(n, look, true) : manifest.Find(n) != null ? Shared(n) : Convert(src);
                }
                if (change) r.sharedMaterials = ms; SetZone(r, zone);
            }
        }
        public static void SetZone(Renderer r, int zone) { uint v = (uint)Mathf.Max(0, zone); if (r is MeshRenderer m) m.SetShaderUserValue(v); else if (r is SkinnedMeshRenderer s) s.SetShaderUserValue(v); }
        Material Convert(Material s)
        {
            if (!s) return Shared("mat_plastic_grey"); if (converted.TryGetValue(s, out var m)) return m; m = new Material(world) { name = s.name }; m.SetFloat(Sh.ZoneId, -1); m.SetFloat(Sh.Occlusion, 0); m.SetFloat(Sh.Macro, .05f);
            if (s.HasProperty(Sh.BaseColor)) m.SetColor(Sh.BaseColor, s.GetColor(Sh.BaseColor)); if (s.HasProperty(Sh.BaseMap) && s.GetTexture(Sh.BaseMap)) { m.SetTexture(Sh.BaseMap, s.GetTexture(Sh.BaseMap)); m.SetTextureScale(Sh.BaseMap, s.GetTextureScale(Sh.BaseMap)); }
            if (s.HasProperty(Sh.BumpMap) && s.GetTexture(Sh.BumpMap)) m.SetTexture(Sh.BumpMap, s.GetTexture(Sh.BumpMap)); if (s.HasProperty(Sh.Metallic)) m.SetFloat(Sh.Metallic, s.GetFloat(Sh.Metallic)); if (s.HasProperty(Sh.Smoothness)) m.SetFloat(Sh.Smoothness, s.GetFloat(Sh.Smoothness));
            if (s.HasProperty(Sh.EmissionColor) && (s.IsKeywordEnabled("_EMISSION") || s.name.StartsWith("emi_"))) { m.SetColor(Sh.EmissionColor, s.GetColor(Sh.EmissionColor)); if (s.HasProperty(Sh.EmissionMap) && s.GetTexture(Sh.EmissionMap)) m.SetTexture(Sh.EmissionMap, s.GetTexture(Sh.EmissionMap)); if (s.name.StartsWith("emi_candle")) m.SetFloat(Sh.EmissionLayer, 2); /* a flame asks no circuit */ }
            return converted[s] = m;
        }
        public Material Glass(string name, Color tint, float dirt, int zone) { var m = new Material(glass) { name = name }; m.SetColor(Sh.BaseColor, tint); m.SetFloat(Sh.Dirt, dirt); m.SetFloat(Sh.ZoneId, zone); return m; }
        public void Dispose() { foreach (var m in made.Values) Object.Destroy(m); foreach (var m in converted.Values) Object.Destroy(m); }
    }
}
