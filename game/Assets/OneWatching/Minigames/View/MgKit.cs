using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;
using Object = UnityEngine.Object;
namespace OneWatching.Minigames
{
    /// <summary>Materials, labels, lamps, sparks and steam for one piece of hardware. Everything it makes dies with it.</summary>
    public sealed class MgKit
    {
        public readonly Transform Root; readonly List<Object> own = new(); static readonly HashSet<string> warned = new();
        public readonly Material Paint, Dark, Cream, Bakelite, Steel, Copper, Ink, Rubber, Wood, LampOn, LampOff, SegOn, SegOff, Ceramic, Soot;
        static readonly int BaseColor = Shader.PropertyToID("_BaseColor"), BaseMap = Shader.PropertyToID("_BaseMap"), Metallic = Shader.PropertyToID("_Metallic"), Smooth = Shader.PropertyToID("_Smoothness"), Macro = Shader.PropertyToID("_Macro"), Occlusion = Shader.PropertyToID("_OcclusionStrength");
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetStatics() => warned.Clear();
        static void WarnOnce(string k) { if (warned.Add(k)) Debug.LogWarning("Minigames: " + k); }

        public MgKit(string name)
        {
            Root = new GameObject(name).transform;
            Paint = Lit(0x59666D, .1f, .42f, "T_paintworn_A", 1.2f); Dark = Lit(0x23272B, .2f, .4f); Cream = Lit(0xDDD6C3, 0, .28f); Bakelite = Lit(0x211815, 0, .72f); Steel = Lit(0xB6BABD, .85f, .62f, "T_steel_A", 2); Copper = Lit(0x9C6448, .9f, .55f); Ink = Lit(0x17181C, 0, .15f); Rubber = Lit(0x141516, 0, .18f); Wood = Lit(0x5B4434, 0, .4f, "T_wood_dark_A", 2);
            Ceramic = Lit(0xE9E6DD, 0, .78f); Soot = Lit(0x0E0D0C, 0, .05f); LampOn = Glow(new Color(1.9f, 2.1f, 2.3f)); LampOff = Lit(0x3A4148, 0, .85f); SegOn = Glow(new Color(1.1f, 1.65f, 1.9f)); SegOff = Glow(new Color(.02f, .028f, .032f));
        }
        public T Own<T>(T o) where T : Object { own.Add(o); return o; }
        public void Destroy() { foreach (var o in own) if (o) Object.Destroy(o); own.Clear(); if (Root) Object.Destroy(Root.gameObject); }

        static Color Hex(int c) => new(((c >> 16) & 255) / 255f, ((c >> 8) & 255) / 255f, (c & 255) / 255f);
        static Shader Find(string name) { var s = Shader.Find(name); if (s) return s; WarnOnce($"shader '{name}' is not in the build; add it to Always Included Shaders"); var rp = GraphicsSettings.currentRenderPipeline; return rp ? rp.defaultShader : Shader.Find("Standard"); }
        /// <summary>The surface of the building: under it the torch is held back close by (OwLit.hlsl, OW_TORCH), so what he works on can be read.</summary>
        static Material House()
        {
            var s = AssetCatalog.Get<Shader>("OneWatchingWorld"); if (!s) s = Shader.Find("OneWatching/World"); if (!s) return new Material(Find("Universal Render Pipeline/Lit")); var m = new Material(s); m.SetFloat(Macro, 0); m.SetFloat(Occlusion, 0); return m;
        }
        public Material Lit(int hex, float metal, float smooth, string tex = null, float tile = 1)
        {
            var m = Own(House()); m.SetColor(BaseColor, Hex(hex)); m.SetFloat(Metallic, metal); m.SetFloat(Smooth, smooth); var t = tex == null ? null : AssetCatalog.Get<Texture2D>(tex); if (t) { m.SetTexture(BaseMap, t); m.SetTextureScale(BaseMap, Vector2.one * tile); m.SetColor(BaseColor, Color.Lerp(Hex(hex), Color.white, .35f)); } return m;
        }
        public Material LitMap(Texture tex, float smooth) { var m = Own(House()); m.SetColor(BaseColor, Color.white); m.SetFloat(Smooth, smooth); m.SetFloat(Metallic, 0); m.SetTexture(BaseMap, tex); return m; }
        public Material Glow(Color c, Texture tex = null) { var m = Own(new Material(Find("Universal Render Pipeline/Unlit"))); m.SetColor(BaseColor, c); if (tex) m.SetTexture(BaseMap, tex); return m; }

        public MeshMaker M => new();
        public Transform Part(string name, Transform parent, Vector3 pos, MeshMaker mesh, Material mat, bool shadow = true) => Part(name, parent, pos, Own(mesh.Bake(name)), mat, shadow);
        public Transform Part(string name, Transform parent, Vector3 pos, Mesh mesh, Material mat, bool shadow = true)
        {
            var go = new GameObject(name) { layer = 8 }; go.transform.SetParent(parent ? parent : Root, false); go.transform.localPosition = pos; go.AddComponent<MeshFilter>().sharedMesh = mesh; var r = go.AddComponent<MeshRenderer>(); r.sharedMaterial = mat; r.shadowCastingMode = shadow ? ShadowCastingMode.On : ShadowCastingMode.Off; return go.transform;
        }
        public Transform Pivot(string name, Transform parent, Vector3 pos) { var t = new GameObject(name).transform; t.SetParent(parent ? parent : Root, false); t.localPosition = pos; return t; }

        // ---- lettering. Print is dark ink on a light plate, so it is as dark as the room it hangs in.
        static readonly Color InkColor = new(.075f, .08f, .095f);
        public static Font Face(string id) { var f = AssetCatalog.Get<Font>(id); if (f) return f; WarnOnce($"font '{id}' is missing"); return Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); }
        /// <summary>size = height of a line in metres.</summary>
        public Text Label(Transform parent, Vector3 pos, string text, float size, float width, string font = "Onest-SemiBold", TextAnchor align = TextAnchor.MiddleCenter, float alpha = 1, float turn = 0, Color? color = null)
        {
            var go = new GameObject("print", typeof(RectTransform)) { layer = 8 }; var rt = (RectTransform)go.transform; rt.SetParent(parent ? parent : Root, false); var c = go.AddComponent<Canvas>(); c.renderMode = RenderMode.WorldSpace; go.AddComponent<CanvasScaler>().dynamicPixelsPerUnit = 4;
            const float unit = .001f; rt.localPosition = pos; rt.localRotation = Quaternion.Euler(0, 0, turn); rt.localScale = Vector3.one * unit * (size / .03f); rt.sizeDelta = new Vector2(width / unit * (.03f / size), 120);
            var t = go.AddComponent<Text>(); t.font = Face(font); t.fontSize = 26; t.alignment = align; t.horizontalOverflow = HorizontalWrapMode.Wrap; t.verticalOverflow = VerticalWrapMode.Overflow; t.supportRichText = false; t.raycastTarget = false; t.lineSpacing = .92f; var k = color ?? InkColor; k.a = alpha; t.color = k; t.text = text; return t;
        }
        /// <summary>An enamel plate with a heading and one line that says what to do.</summary>
        public Transform Plate(Vector3 pos, float w, float h, string title, string line)
        {
            var p = Part("plate", null, pos, M.Box(Vector3.zero, new Vector3(w, h, .003f), .001f), Cream); float z = -.0022f; for (int s = -1; s <= 1; s += 2) Part("rivet", p, new Vector3(s * (w * .5f - .008f), 0, -.002f), M.Rod(Vector3.zero, .0028f, .002f, .0008f, 10), Steel, false);
            Label(p, new Vector3(0, h * .2f, z), title, h * .42f, w - .04f, "Anton-Regular"); Label(p, new Vector3(0, -h * .24f, z), line, h * .33f, w - .02f); return p;
        }
        /// <summary>An open steel box: back, four walls, a rolled front edge, and the door swung away to the left.</summary>
        public void Cabinet(float w, float h, float depth, bool door = true)
        {
            const float t = .006f; Part("back", null, Vector3.zero, M.Box(new Vector3(0, 0, -t / 2), new Vector3(w, h, t)), Paint); var sides = M; float zc = -depth / 2;
            for (int s = -1; s <= 1; s += 2) { sides.Box(new Vector3(s * (w - t) / 2, 0, zc), new Vector3(t, h, depth)); sides.Box(new Vector3(0, s * (h - t) / 2, zc), new Vector3(w - t * 2, t, depth)); sides.Box(new Vector3(s * (w / 2 - .007f), 0, -depth), new Vector3(.02f, h, .005f), .0018f); sides.Box(new Vector3(0, s * (h / 2 - .007f), -depth), new Vector3(w - .034f, .02f, .005f), .0018f); }
            Part("walls", null, Vector3.zero, sides, Paint); var bolts = M; for (int x = -1; x <= 1; x += 2) for (int y = -1; y <= 1; y += 2) bolts.Rod(new Vector3(x * (w / 2 - .03f), y * (h / 2 - .03f), -t - .002f), .006f, .005f, .0015f, 6); Part("bolts", null, Vector3.zero, bolts, Steel);
            if (!door) return; var hinge = Pivot("door", null, new Vector3(-w / 2, 0, -depth)); hinge.localRotation = Quaternion.Euler(0, 104, 0); Part("leaf", hinge, Vector3.zero, M.Box(new Vector3(w / 2, 0, 0), new Vector3(w - .004f, h - .004f, .005f)).Box(new Vector3(w - .03f, 0, .004f), new Vector3(.012f, .05f, .012f)), Paint);
        }
        public void Post(float height, float depth) { Part("post", null, new Vector3(0, -height / 2, .02f), M.Box(Vector3.zero, new Vector3(.055f, height, .035f), .004f), Dark); Part("foot", null, new Vector3(0, -height + .01f, -.02f), M.Box(Vector3.zero, new Vector3(.36f, .02f, .3f), .005f), Dark); }

        // ---- small parts
        public Transform Screw(Transform parent, Vector3 pos, float r = .009f) { var s = Part("screw", parent, pos, M.Lathe(Vector3.zero, 18, 0, 360, new(0, -.004f), new(r * .7f, -.004f), new(r, -.002f), new(r, .003f)), Steel, false); Part("slot", s, new Vector3(0, 0, -.0043f), M.Box(Vector3.zero, new Vector3(r * 1.6f, .0021f, .0008f), .0002f), Ink, false); return s; }
        public Renderer Lamp(Transform parent, Vector3 pos, float r = .006f) { Part("bezel", parent, pos, M.Ring(Vector3.zero, r, .0016f, 18, 6), Steel, false); return Part("lamp", parent, pos, M.Lathe(Vector3.zero, 14, 0, 360, new(0, -r * .8f), new(r * .6f, -r * .6f), new(r, 0)), LampOff, false).GetComponent<Renderer>(); }
        public void Light(Renderer lamp, bool on) { var m = on ? LampOn : LampOff; if (lamp.sharedMaterial != m) lamp.sharedMaterial = m; }

        /// <summary>Moving-iron meter: cream dial, black needle. The good range is a thick printed arc with end posts, so it needs no colour.</summary>
        public sealed class Meter
        {
            public Transform T, Needle, Band; const float A0 = 215, A1 = -35; float shown; readonly MgKit k; readonly float r; static float Ang(float v) => Mathf.Lerp(A0, A1, v);
            public Meter(MgKit k, Transform parent, Vector3 pos, float r, int ticks, string unit, float full)
            {
                this.k = k; this.r = r; T = k.Pivot("meter", parent, pos); k.Part("case", T, Vector3.zero, k.M.Lathe(Vector3.zero, 40, 0, 360, new(r * .99f, -.012f), new(r * 1.06f, -.016f), new(r * 1.13f, -.012f), new(r * 1.13f, .012f)), k.Bakelite); k.Part("dial", T, new Vector3(0, 0, -.004f), k.M.Arc(Vector3.zero, 0, r, 0, 360, 40), k.Cream, false);
                var m = k.M; for (int i = 0; i <= ticks; i++) { float a = Ang(i / (float)ticks); bool big = i % 2 == 0; var d = Dir(a); m.Quad(d * r * (big ? .86f : .89f) + Vector3.back * .0046f, r * (big ? .16f : .1f), r * .022f, a); if (big && full > 0) k.Label(T, d * r * .66f + Vector3.back * .0048f, Mathf.RoundToInt(full * i / ticks).ToString(), r * .2f, r * .5f); }
                k.Part("ticks", T, Vector3.zero, m, k.Ink, false); if (unit != null) k.Label(T, new Vector3(0, -r * .5f, -.0048f), unit, r * .22f, r * 1.5f); Needle = k.Pivot("needle", T, new Vector3(0, 0, -.008f)); k.Part("hand", Needle, Vector3.zero, k.M.Box(new Vector3(r * .34f, 0, 0), new Vector3(r * .96f, r * .032f, .0012f), .0003f).Rod(Vector3.zero, r * .09f, .005f, .001f, 14), k.Ink); Set(0, 1);
            }
            static Vector3 Dir(float a) => new(Mathf.Cos(a * Mathf.Deg2Rad), Mathf.Sin(a * Mathf.Deg2Rad), 0);
            public void Range(float a, float b)
            {
                a = Mathf.Clamp01(a); b = Mathf.Clamp01(b); if (Band) Object.Destroy(Band.gameObject); Band = k.Part("range", T, new Vector3(0, 0, -.0044f), k.M.Arc(Vector3.zero, r * .74f, r * .84f, Ang(a), Ang(b), 20).Quad(Dir(Ang(a)) * r * .84f, r * .3f, r * .04f, Ang(a)).Quad(Dir(Ang(b)) * r * .84f, r * .3f, r * .04f, Ang(b)), k.Ink, false);
            }
            public void Set(float v, float dt, float shake = 0) { shown = Mathf.Lerp(shown, v, dt >= 1 ? 1 : 1 - Mathf.Exp(-dt * 14)); Needle.localRotation = Quaternion.Euler(0, 0, Ang(Mathf.Clamp(shown, -.02f, 1.03f)) + shake); }
        }
        /// <summary>Seven segment tubes.</summary>
        public sealed class Digits
        {
            readonly Renderer[,] s; readonly MgKit k; string shown; const string Order = "0123456789E- r"; static readonly int[] Bits = { 0x3F, 6, 0x5B, 0x4F, 0x66, 0x6D, 0x7D, 7, 0x7F, 0x6F, 0x79, 0x40, 0, 0x50 };
            public Digits(MgKit k, Transform parent, Vector3 pos, int n, float h)
            {
                this.k = k; s = new Renderer[n, 7]; float w = h * .52f, t = h * .11f; var flat = k.Own(k.M.Quad(Vector3.zero, w - t * 1.2f, t).Bake("seg h")); var up = k.Own(k.M.Quad(Vector3.zero, t, h / 2 - t * 1.2f).Bake("seg v"));
                for (int i = 0; i < n; i++) { var o = pos + Vector3.right * (i - (n - 1) * .5f) * h * .78f; Vector3[] at = { new(0, h / 2), new(w / 2, h / 4), new(w / 2, -h / 4), new(0, -h / 2), new(-w / 2, -h / 4), new(-w / 2, h / 4), Vector3.zero }; for (int j = 0; j < 7; j++) s[i, j] = k.Part("seg", parent, o + at[j], j is 0 or 3 or 6 ? flat : up, k.SegOff, false).GetComponent<Renderer>(); }
                Set("");
            }
            public void Set(string text) { if (shown == text) return; shown = text; for (int i = 0; i < s.GetLength(0); i++) { int c = i < text.Length ? Order.IndexOf(text[i]) : -1, b = c < 0 ? 0 : Bits[c]; for (int j = 0; j < 7; j++) s[i, j].sharedMaterial = (b >> j & 1) != 0 ? k.SegOn : k.SegOff; } }
        }

        // ---- weave of the cloth cover on old wire: a second cue next to the tag
        public Material Weave(int id)
        {
            const int n = 32; var t = Own(new Texture2D(n, n, TextureFormat.RGBA32, true) { wrapMode = TextureWrapMode.Repeat, name = "weave" + id }); var px = new Color32[n * n]; int[] ground = { 0x2B2E33, 0xCFC8B6, 0x47586A, 0x6B4A3E, 0x8D9296, 0x1D2A38, 0xB9B2A4, 0x54433A }, thread = { 0xD8D2C2, 0x2A2B2E, 0xC9CED1, 0xD9CFBE, 0x24272B, 0x9FB2BF, 0x5B2F2A, 0x15161A }; Color a = Hex(ground[id & 7]), b = Hex(thread[id & 7]);
            for (int y = 0; y < n; y++) for (int x = 0; x < n; x++) { bool on = (id & 7) switch { 0 => (x + y) % 16 < 3, 1 => y % 16 < 5, 2 => (x + y) % 16 < 6 || (x - y + 64) % 32 < 3, 3 => x % 16 < 4, 4 => x % 8 < 3 && y % 8 < 3, 5 => (y / 8 + x / 16) % 2 == 0, 6 => y % 32 < 4, _ => (x - y + 64) % 16 < 8 }; float knit = .86f + .14f * Mathf.Sin((x + y) * 1.57f) * Mathf.Cos((x - y) * 1.57f); px[y * n + x] = (on ? b : a) * knit; px[y * n + x].a = 255; }
            t.SetPixels32(px); t.Apply(true, true); return LitMap(t, .22f);
        }

        // ---- sparks and steam: canvas sprites, because that shader is in every build
        sealed class Bit { public RectTransform R; public Image I; public Vector3 V; public float Life, Max, Grow, Fall; public Color C; }
        Bit[] bits; Sprite dot; int nextBit; static float Rnd(float a, float b) => Random.Range(a, b);
        void MakeBits()
        {
            const int n = 32; var t = Own(new Texture2D(n, n, TextureFormat.RGBA32, false) { name = "puff" }); var px = new Color32[n * n]; for (int y = 0; y < n; y++) for (int x = 0; x < n; x++) { float d = new Vector2(x - 15.5f, y - 15.5f).magnitude / 15.5f; float a = Mathf.Clamp01(1 - d); px[y * n + x] = new Color(1, 1, 1, a * a * (3 - 2 * a)); } t.SetPixels32(px); t.Apply(false, true); dot = Own(Sprite.Create(t, new Rect(0, 0, n, n), Vector2.one * .5f)); bits = new Bit[36];
            var go = new GameObject("sparks and steam", typeof(RectTransform)) { layer = 8 }; go.transform.SetParent(Root, false); go.AddComponent<Canvas>().renderMode = RenderMode.WorldSpace; go.transform.localScale = Vector3.one * .001f;
            for (int i = 0; i < bits.Length; i++) { var g = new GameObject("bit", typeof(RectTransform)) { layer = 8 }; g.transform.SetParent(go.transform, false); var im = g.AddComponent<Image>(); im.sprite = dot; im.raycastTarget = false; im.enabled = false; bits[i] = new Bit { R = (RectTransform)g.transform, I = im }; }
        }
        void Emit(Vector3 at, Vector3 vel, float size, float life, float grow, float fall, Color c) { if (bits == null) MakeBits(); var b = bits[nextBit++ % bits.Length]; b.R.localPosition = at * 1000; b.R.sizeDelta = Vector2.one * size * 1000; b.V = vel; b.Life = b.Max = life; b.Grow = grow; b.Fall = fall; b.C = c; b.I.enabled = true; b.I.color = c; }
        public void Sparks(Vector3 at, int n) { for (int i = 0; i < n; i++) Emit(at, new Vector3(Rnd(-.7f, .7f), Rnd(-.1f, .9f), Rnd(-.6f, -.05f)), Rnd(.003f, .007f), Rnd(.18f, .5f), 0, 4.5f, new Color(.86f, .95f, 1f, 1)); }
        public void Steam(Vector3 at, Vector3 dir, int n, float light) { for (int i = 0; i < n; i++) Emit(at, dir * Rnd(.5f, 1.4f) + new Vector3(Rnd(-.12f, .12f), Rnd(-.05f, .15f), Rnd(-.15f, 0)), Rnd(.02f, .05f), Rnd(.5f, 1.2f), .35f, -.25f, new Color(light, light, light * 1.03f, .28f)); }
        public void Tick(float dt)
        {
            if (bits == null) return; foreach (var b in bits) { if (b.Life <= 0) continue; b.Life -= dt; if (b.Life <= 0) { b.I.enabled = false; continue; } b.V += Vector3.down * b.Fall * dt; b.R.localPosition += b.V * dt * 1000; if (b.Grow > 0) b.R.sizeDelta += Vector2.one * b.Grow * dt * 1000; var c = b.C; c.a *= b.Life / b.Max; b.I.color = c; }
        }
    }
}
