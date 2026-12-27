using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;
namespace OneWatching
{
    /// <summary>What blood is in this game (docs/tasarim/17-blood-and-death.md): twenty-four traces on one sheet, wet or dry, each with a cause. Reduced: every scene, sound and meaning stays, it is cut earlier and the stains stay dark.</summary>
    public static class Blood
    {
        /// <summary>The setting "Blood: Full / Reduced". Until the menu has it, "Reduce sensitive content" decides alone.</summary>
        public const string Setting = "blood_reduced";
        public static bool Reduced => G.Settings != null && (G.Settings.On(Cfg.ReduceSensitive) || Cfg.TryGet(Setting, out _) && G.Settings.On(Setting));

        public readonly struct Trace { /** corner and size on the sheet, 0..1 */ public readonly Rect Uv; /** metres */ public readonly Vector2 Size; public readonly bool Lies; public Trace(float u0, float v0, float u1, float v1, float w, float h, bool lies = false) { Uv = Rect.MinMaxRect(u0, v0, u1, v1); Size = new Vector2(w, h); Lies = lies; } }
        /// <summary>The same rectangles as tools/blender/props/w2_blood_uv.json. Only what has to move or to bend is drawn from here; a stain in a room is the prop "blood_" + name.</summary>
        static readonly Dictionary<string, Trace> traces = new(StringComparer.Ordinal)
        {
            ["drop_a"] = new(.49609375f, .0234375f, .546875f, .125f, .026f, .026f, true), ["runs"] = new(.263671875f, .4990234375f, .319091796875f, 1f, .084f, .38f), ["stitches"] = new(.58203125f, .0234375f, .69775390625f, .1484375f, .074f, .040f), ["temple_run"] = new(.376953125f, .10546875f, .43310546875f, .41796875f, .046f, .128f),
            ["glove_stroke"] = new(.322265625f, .57177734375f, .446533203125f, .8984375f, .134f, .176f), ["sleeve_wipe"] = new(.44921875f, .6171875f, .56640625f, .8984375f, .20f, .24f), ["sticker_run"] = new(.435546875f, .1298828125f, .57958984375f, .41796875f, .118f, .118f, true), ["ten_nails"] = new(.09765625f, .46240234375f, .26025390625f, 1f, .52f, .86f, true),
            ["thumb_glass"] = new(.7109375f, .7421875f, .7890625f, 1f, .040f, .066f), ["finger_tips"] = new(.767578125f, .0908203125f, .915283203125f, .296875f, .126f, .088f), ["soak_2"] = new(.8515625f, .638671875f, .9453125f, .796875f, .064f, .054f), ["pool"] = new(.767578125f, .30419921875f, .8994140625f, .51171875f, .15f, .118f, true),
        };
        public static bool Knows(string trace) => traces.ContainsKey(trace); public static Trace Of(string trace) => traces[trace];

        static readonly int BaseMap = Shader.PropertyToID("_BaseMap"), BaseColor = Shader.PropertyToID("_BaseColor"), BumpMap = Shader.PropertyToID("_BumpMap"), BumpScale = Shader.PropertyToID("_BumpScale"), Mask = Shader.PropertyToID("_MaskMap"), Smooth = Shader.PropertyToID("_Smoothness"), Cull = Shader.PropertyToID("_Cull"), Clip = Shader.PropertyToID("_AlphaClip"), Cutoff = Shader.PropertyToID("_Cutoff"), Occlusion = Shader.PropertyToID("_OcclusionStrength"), Macro = Shader.PropertyToID("_Macro");
        /// <summary>Reduced: brown to black, without the wet light on it.</summary>
        static readonly Color Dark = new(.30f, .24f, .22f, 1f);
        static readonly Material[] made = new Material[4]; static MaterialPropertyBlock block; static Shader shader;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Reset() { Array.Clear(made, 0, made.Length); block = null; shader = null; }

        /// <summary>The shader of the building: light, fog and zones are those of everything else in the room.</summary>
        public static Shader Lit { get { if (!shader) shader = AssetCatalog.Get<Shader>("OneWatchingWorld"); if (!shader) shader = Shader.Find("OneWatching/World"); if (!shader) shader = Shader.Find("Universal Render Pipeline/Lit"); return shader; } }
        public static Material Plain(string name, Color colour, float smooth = .3f, bool both = true)
        {
            if (!Lit) return null; var m = new Material(Lit) { name = name }; m.SetColor(BaseColor, colour); m.SetFloat(Smooth, smooth); m.SetFloat(Cull, both ? 0f : 2f); m.SetFloat(Macro, 0f); m.SetFloat(Occlusion, 0f); return m;
        }
        static Material Sheet(bool dry, bool dark)
        {
            int i = (dry ? 1 : 0) + (dark ? 2 : 0); if (made[i]) return made[i]; var m = Plain("blood_" + (dry ? "dry" : "wet") + (dark ? "_dark" : ""), dark ? Dark : Color.white, dark ? .25f : 1f); if (!m) return null; string way = dry ? "dry" : "wet"; var a = AssetCatalog.Get<Texture2D>($"T_w2_blood_{way}_A"); if (a) m.SetTexture(BaseMap, a);
            var n = AssetCatalog.Get<Texture2D>("T_w2_blood_N"); if (n) m.SetTexture(BumpMap, n); m.SetFloat(BumpScale, dry ? .55f : 1f); var k = AssetCatalog.Get<Texture2D>($"T_w2_blood_{way}_MS"); if (k) m.SetTexture(Mask, k); m.EnableKeyword("_ALPHATEST_ON"); m.SetFloat(Clip, 1f); m.SetFloat(Cutoff, .5f); m.renderQueue = 2450; return made[i] = m;
        }
        public static Material Wet(bool dry = false) => Sheet(dry, Reduced);

        /// <summary>A stain that stands in the building as a prop: how old it is now. Never while somebody looks at it, a dry edge does not come in a second.</summary>
        public static void Look(GameObject prop, bool dry)
        {
            if (!prop) return; block ??= new MaterialPropertyBlock(); var m = Sheet(dry, Reduced); if (!m) return;
            foreach (var r in prop.GetComponentsInChildren<Renderer>(true)) { var ms = r.sharedMaterial; if (!ms || ms.name.IndexOf("wallhands", StringComparison.Ordinal) >= 0) { if (Reduced && ms) { r.GetPropertyBlock(block); block.SetColor(BaseColor, Dark); r.SetPropertyBlock(block); } continue; } r.sharedMaterial = m; }
        }

        static Layout zonesOf; static readonly Dictionary<string, uint> zones = new();
        /// <summary>The number of a room for the light of the building: the rooms in the order of the plan.</summary>
        public static void Room(Renderer r, Vector3 at)
        {
            var l = G.Layout; if (l == null || r == null) return; if (zonesOf != l) { zonesOf = l; zones.Clear(); foreach (var x in l.Rooms.Values) zones[x.Id] = (uint)Mathf.Min(RoomMask.Size - 1, zones.Count); }
            var id = l.RoomAt(at + Vector3.up * .3f); uint z = id != null && zones.TryGetValue(id, out uint v) ? v : 0u; if (r is MeshRenderer m) m.SetShaderUserValue(z); else if (r is SkinnedMeshRenderer s) s.SetShaderUserValue(z);
        }
    }

    /// <summary>One trace that runs: on a hand, a sleeve, a face, a number eight. It faces along its z, y is up. It can be bent round something and let down from its upper edge, the way it comes.</summary>
    sealed class Trickle : IDisposable
    {
        const int Columns = 9, Rows = 5; readonly Blood.Trace trace; readonly Mesh mesh; readonly Vector3[] v = new Vector3[Columns * Rows], n = new Vector3[Columns * Rows]; readonly Vector2[] uv = new Vector2[Columns * Rows]; readonly float bend, scale; float shown = -1f; public readonly GameObject Go; public Transform T => Go.transform; readonly MeshRenderer skin;
        /// <param name="radius">metres; 0 lies flat, else it goes round a cylinder that stands along y</param>
        public Trickle(string name, Transform on, Vector3 at, Quaternion turn, bool dry = false, float radius = 0f, float size = 1f, bool local = true)
        {
            trace = Blood.Of(name); bend = radius; scale = size; Go = new GameObject("blood " + name); if (on) { Go.transform.SetParent(on, false); Go.layer = on.gameObject.layer; } if (local) Go.transform.SetLocalPositionAndRotation(at, turn); else Go.transform.SetPositionAndRotation(at, turn);
            mesh = new Mesh { name = "blood " + name }; mesh.MarkDynamic(); var t = new int[(Columns - 1) * (Rows - 1) * 6]; int k = 0; for (int y = 0; y < Rows - 1; y++) for (int x = 0; x < Columns - 1; x++) { int a = y * Columns + x, b = a + 1, c = a + Columns, d = c + 1; t[k++] = a; t[k++] = c; t[k++] = b; t[k++] = b; t[k++] = c; t[k++] = d; }
            Fill(1f); mesh.SetVertices(v); mesh.SetNormals(n); mesh.SetUVs(0, uv); mesh.SetTriangles(t, 0); mesh.RecalculateTangents(); mesh.bounds = new Bounds(Vector3.zero, Vector3.one * (Mathf.Max(trace.Size.x, trace.Size.y) * size * 1.6f)); Go.AddComponent<MeshFilter>().sharedMesh = mesh; skin = Go.AddComponent<MeshRenderer>(); skin.shadowCastingMode = ShadowCastingMode.Off; skin.sharedMaterial = Blood.Wet(dry); Blood.Room(skin, Go.transform.position);
        }
        void Fill(float k)
        {
            shown = k; float w = trace.Size.x * scale, h = trace.Size.y * scale; for (int y = 0; y < Rows; y++) for (int x = 0; x < Columns; x++)
            {
                float a = x / (float)(Columns - 1), b = y / (float)(Rows - 1) * k, across = (a - .5f) * w; int i = y * Columns + x; // seen from the front, x runs to the left of whoever looks
                if (bend > .001f) { float q = across / bend; v[i] = new Vector3(Mathf.Sin(q) * bend, h * (.5f - b), (Mathf.Cos(q) - 1f) * bend); n[i] = new Vector3(Mathf.Sin(q), 0f, Mathf.Cos(q)); } else { v[i] = new Vector3(across, h * (.5f - b), 0f); n[i] = Vector3.forward; }
                uv[i] = new Vector2(Mathf.Lerp(trace.Uv.xMax, trace.Uv.xMin, a), Mathf.Lerp(trace.Uv.yMax, trace.Uv.yMin, b));
            }
        }
        /// <summary>0 nothing yet .. 1 it has stopped running.</summary>
        public float Down { get => shown; set { value = Mathf.Clamp01(value); if (Mathf.Abs(value - shown) < .002f || !mesh) return; if (Go.activeSelf != value > .01f) Go.SetActive(value > .01f); Fill(value); mesh.SetVertices(v); mesh.SetUVs(0, uv); } }
        public void Dispose() { if (Go) Object.Destroy(Go); if (mesh) Object.Destroy(mesh); }
    }

    /// <summary>The sounds of the eight deaths by the name they will be recorded under, and what is heard until then.</summary>
    static class Heard
    {
        static readonly Dictionary<string, (string name, float pitch, float volume)> until = new(StringComparer.Ordinal)
        {
            ["death_rib"] = ("mannequin_snap", .62f, .8f), ["death_gravel"] = ("foot_stone", 1.35f, .5f), ["death_breath_out"] = ("body_out", .78f, 1f), ["death_stroke"] = ("peeky_fur", .8f, .8f), ["death_wipe"] = ("cloth_move", .72f, .9f), ["death_tape"] = ("paper_slide", 1.5f, .8f), ["death_tape_snap"] = ("mg_film_snap", 1.25f, .6f), ["death_tape_tight"] = ("mg_tight", .8f, .9f),
            ["death_needle"] = ("mg_paper", 1.7f, .5f), ["death_thread"] = ("peeky_stitch", 1f, .9f), ["death_thread_skin"] = ("peeky_stitch", .72f, 1f), ["death_joint"] = ("mannequin_turn", .6f, 1f), ["death_joint_last"] = ("mannequin_snap", .5f, 1f), ["death_rod"] = ("mg_ratchet", .7f, 1f), ["death_rod_up"] = ("peeky_squeeze", .7f, 1f), ["death_nails"] = ("mannequin_step_carpet", .7f, .9f), ["death_drag"] = ("slide_body", .85f, .9f),
            ["death_shears_open"] = ("mg_ratchet", 1.5f, .5f), ["death_shears"] = ("mg_film_snap", .7f, 1f), ["death_drop"] = ("drip", 1.25f, .6f), ["death_lids"] = ("cloth_move", 1.6f, .35f), ["death_grip"] = ("mannequin_hand", .8f, .9f), ["death_dust"] = ("cloth_move", 1.2f, .5f), ["death_hood"] = ("cloth_move", .8f, .8f), ["death_feet"] = ("foot_shuffle", .9f, .7f), ["death_sticker"] = ("paper_slide", 1.2f, .5f),
        };
        static readonly Dictionary<string, bool> there = new(StringComparer.Ordinal); [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Reset() => there.Clear();
        static bool Recorded(string n) { if (!there.TryGetValue(n, out bool y)) there[n] = y = AssetCatalog.Has<AudioClip>(n) || AssetCatalog.Has<AudioClip>(n + "_1") || AssetCatalog.Has<AudioClip>(n + "_01"); return y; }
        public static IEnumerable<string> Names => until.Keys;
        public static void Play(string name, Vector3? at = null, float volume = 1f, float pitch = 1f) { if (until.TryGetValue(name, out var u) && !Recorded(name)) G.Audio?.Sfx(u.name, at, volume * u.volume, pitch * u.pitch); else G.Audio?.Sfx(name, at, volume, pitch); }
    }
}
