using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;
namespace OneWatching.World
{
    /// <summary>A bulb or a spot that the story can switch.</summary>
    sealed class Lamp : ILamp
    {
        public string Id { get; } public Light Light; public Renderer Bulb, Shaft; public Material BulbMat, ShaftMat; public Vector3 Dir; public float Range, Angle; public int Zone; public bool BuiltIn; /** in a part of the mall that is asleep */ public bool Away; /** the plan has this lamp too and lights it: only the bulb and the switch are here */ public bool Twin;
        bool on; float intensity = 1, period, onFor, t, shown; Color color; Vector3 pos;
        public Lamp(string id) { Id = id; }
        public bool On { get => on; set { if (on == value) return; on = value; G.Audio?.Sfx(value ? "lamp_on" : "lamp_off", pos, .6f); } } public float Intensity { get => intensity; set => intensity = Mathf.Max(0, value); }
        public Color Color { get => color; set { color = value; if (Light) Light.color = value; } } public Vector3 Position { get => pos; set { pos = value; if (Light) Light.transform.position = value; } }
        /// <summary>0..1 as shown now, warm-up and cooling of the filament included.</summary>
        public float Now => shown * intensity;
        public void Blink(float p, float onSeconds) { period = p <= 0 ? 0 : Mathf.Max(.7f, p); onFor = Mathf.Clamp(onSeconds, .35f, Mathf.Max(.35f, period - .35f)); t = 0; }
        public void Silent(bool v) { on = v; shown = v ? 1 : 0; Show(); }
        public void Tick(float dt)
        {
            bool lit = on; if (period > 0 && on) { float old = t; t = Mathf.Repeat(t + dt, period); lit = t < onFor; if (old < onFor != lit) G.Audio?.Sfx(lit ? "lamp_on" : "lamp_off", pos, .4f); }
            float to = lit ? 1 : 0; if (Mathf.Abs(shown - to) < .001f && Light && Light.enabled == (shown > .001f && !Away && !Twin)) { if (shown != 0 && Mathf.Abs(Light.intensity - Power) > .01f) Show(); return; } shown = Mathf.MoveTowards(shown, to, dt * (lit ? 9f : 5f)); Show();
        }
        float Power => Now * (Angle > 0 ? 26f : 7f); static readonly int Emission = Sh.EmissionColor;
        void Show() { if (!Light) return; Light.intensity = Power; Light.enabled = Now > .001f && !Away && !Twin; if (BulbMat) BulbMat.SetColor(Emission, WorldManifest.Linear(color) * (Now * 9f)); if (ShaftMat) { ShaftMat.SetColor(Sh.Color, WorldManifest.Linear(color)); ShaftMat.SetFloat(Sh.Strength, Now * .28f); } if (Shaft) Shaft.enabled = Now > .01f; }
        /** the shaft is separate from the housing: a spot added by the story has air in it but no body */ public void Destroy() { if (BulbMat) Object.Destroy(BulbMat); if (ShaftMat) Object.Destroy(ShaftMat); if (Light) Object.Destroy(Light.gameObject); }
        public float At(Vector3 p) => Now <= .001f ? 0 : LightField.LampAt(pos, Dir, Now, Range, Angle, p);
    }

    /// <summary>A few real lights that stand where the nearest working fixtures are, so people and loose things belong to the baked room.</summary>
    sealed class LightPool
    {
        sealed class Slot { public Light Light; public LightField.Fixture F; public bool Used; public float W; }
        readonly List<Slot> slots = new(); readonly LightField.Fixture[] want = new LightField.Fixture[8], have = new LightField.Fixture[8]; float next; public int Max = 4; public int Burning { get { int n = 0; foreach (var s in slots) if (s.Light && s.Light.enabled) n++; return n; } }
        public LightPool(Transform root) { for (int i = 0; i < 6; i++) { var g = new GameObject("fixture light"); g.transform.SetParent(root, false); var l = g.AddComponent<Light>(); l.type = LightType.Point; l.range = Sh.PoolRange; l.shadows = LightShadows.None; l.enabled = false; slots.Add(new Slot { Light = l }); } }
        public void Tick(float dt, Vector3 focus, LightField field, LightRig rig, RoomMask near)
        {
            next -= dt; if (next <= 0)
            {
                next = .1f; int h = 0; foreach (var s in slots) if (s.Used) have[h++] = s.F; int n = field.Nearest(focus, rig, near, want, Mathf.Clamp(Max, 0, slots.Count), have, h);
                foreach (var s in slots) { if (!s.Used) continue; bool keep = false; for (int i = 0; i < n; i++) if (want[i].Pos == s.F.Pos) keep = true; if (!keep) s.Used = false; }
                for (int i = 0; i < n; i++) { bool there = false; Slot free = null; foreach (var s in slots) { if (s.Used && s.F.Pos == want[i].Pos) there = true; else if (!s.Used && s.W <= .001f) free ??= s; } if (!there && free != null) { free.F = want[i]; free.Used = true; free.Light.transform.position = want[i].Pos + Vector3.down * .12f; } }
            }
            foreach (var s in slots)
            {
                s.W = Mathf.MoveTowards(s.W, s.Used ? 1 : 0, dt * 4); bool on = s.W > .001f; if (s.Light.enabled != on) s.Light.enabled = on; if (!on) continue; bool main = s.F.Layer == LightLayer.Main; float k = main ? rig.MainAt(s.F.Zone, s.F.Pos) : rig.Get(s.F.Zone, LightLayer.Emergency); /* below full mains the lamps of the plan burn as real lights */ if (main && s.F.Gang1 > 0) k *= LightField.Mains(k); else if (!main) k *= s.F.Head ? rig.Heads : .05f * Mathf.InverseLerp(5, 1.5f, (s.F.Pos - focus).magnitude); var c = main ? s.F.Color * rig.Tint(s.F.Zone) : s.F.Head ? s.F.Color : Color.Lerp(s.F.Color, Color.white, .5f); s.Light.color = c; s.Light.intensity = s.W * k * s.F.Intensity * 6.5f;
            }
        }
    }

    static class LightKit
    {
        public static Lamp Make(string id, Vector3 pos, Vector3 dir, Color color, float intensity, float range, float angle, Transform root, MallScene m, int zone, bool body = true)
        {
            var g = new GameObject("lamp " + id); g.transform.SetParent(root, false); g.transform.position = pos; if (angle > 0) g.transform.rotation = Quaternion.LookRotation(dir, Mathf.Abs(dir.normalized.y) > .95f ? Vector3.forward : Vector3.up); var l = g.AddComponent<Light>(); l.type = angle > 0 ? LightType.Spot : LightType.Point; l.range = Mathf.Approximately(range, Sh.PoolRange) ? range + .1f : range; l.color = color; if (angle > 0) { l.spotAngle = angle; l.innerSpotAngle = angle * .86f; l.cookie = Cookies.Get(angle < 25 ? "stage" : "halogen"); } l.shadows = LightShadows.None; var data = g.AddComponent<UniversalAdditionalLightData>(); data.customShadowLayers = true; data.shadowRenderingLayers = Merged.Everything;
            var lamp = new Lamp(id) { Light = l, Dir = dir.normalized, Range = range, Angle = angle, Zone = zone, Color = color, Intensity = intensity, Position = pos };
            if (body) Body(lamp, g, angle, m, zone);
            if (angle > 0 && angle < 90) { float len = range * .8f, half = Mathf.Tan(Mathf.Min(angle, 100) * .5f * Mathf.Deg2Rad) * len; lamp.Shaft = Shaft("shaft", g.transform, Vector3.zero, Vector3.forward, len, .05f, half, color, .28f, 2, zone); lamp.ShaftMat = lamp.Shaft.sharedMaterial; }
            lamp.Silent(false); return lamp;
        }
        static void Body(Lamp lamp, GameObject g, float angle, MallScene m, int zone)
        {
            var b = new Shell.Builder(); if (angle > 0) { b.Box("mat_darkmetal", new Vector3(0, 0, -.12f), new Vector3(.16f, .16f, .22f)); b.Box("bulb", new Vector3(0, 0, .0f), new Vector3(.11f, .11f, .015f)); } else { b.Box("mat_darkmetal", new Vector3(0, .075f, 0), new Vector3(.045f, .06f, .045f)); b.Box("bulb", Vector3.zero, new Vector3(.06f, .085f, .06f)); b.Box("bulb", Vector3.zero, new Vector3(.075f, .055f, .045f)); b.Box("bulb", Vector3.zero, new Vector3(.045f, .055f, .075f)); }
            var body = b.Build("bulb", g.transform, n => n == "bulb" ? lamp.BulbMat = new Material(m.Bank.Shared("emi_bulb")) : m.Bank.Shared(n), false); lamp.Bulb = body.GetComponent<Renderer>(); MaterialBank.SetZone(lamp.Bulb, zone); if (zone >= 0) m.Shared.Add((lamp.Bulb, RoomMask.Bit(zone)));
        }
        /// <summary>A volume of lit air. layer 0 main, 1 emergency, 2 always. round: a cone of a lamp, otherwise a shaft through a window.</summary>
        public static Renderer Shaft(string name, Transform parent, Vector3 localPos, Vector3 localDir, float length, float top, float bottom, Color color, float strength, int layer, int zone, bool round = true)
        {
            var mesh = new Mesh { name = "shaft" }; var P = new Vector3[8]; var U = new Vector2[8]; for (int i = 0; i < 8; i++) { float y = i < 4 ? 0 : 1, s = i < 4 ? top : bottom; int k = i & 3; P[i] = new Vector3(k is 0 or 3 ? -s : s, y, k < 2 ? -s : s); U[i] = new Vector2(top, bottom); }
            mesh.vertices = P; mesh.uv = U; mesh.triangles = new[] { 0, 1, 2, 0, 2, 3, 4, 6, 5, 4, 7, 6, 0, 5, 1, 0, 4, 5, 1, 6, 2, 1, 5, 6, 2, 7, 3, 2, 6, 7, 3, 4, 0, 3, 7, 4 }; mesh.RecalculateBounds();
            var g = new GameObject(name); g.transform.SetParent(parent, false); g.transform.localPosition = localPos; g.transform.localRotation = Quaternion.FromToRotation(Vector3.up, localDir); g.transform.localScale = new Vector3(1, length, 1); g.AddComponent<MeshFilter>().sharedMesh = mesh; var r = g.AddComponent<MeshRenderer>(); var m = new Material(Sh.Get("OneWatching/Shaft", "OneWatchingShaft")) { name = name }; m.SetColor(Sh.Color, WorldManifest.Linear(color)); m.SetFloat(Sh.Strength, strength); m.SetFloat(Sh.Layer, layer); m.SetFloat(Sh.ZoneId, zone); m.SetFloat(Round, round ? 1 : 0); r.sharedMaterial = m; Bare(r); return r;
        }
        static readonly int Round = Shader.PropertyToID("_Round"); static void Bare(Renderer r) { r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.receiveShadows = false; r.lightProbeUsage = UnityEngine.Rendering.LightProbeUsage.Off; r.reflectionProbeUsage = UnityEngine.Rendering.ReflectionProbeUsage.Off; }
        static Mesh quad; static Mesh Quad => quad ? quad : quad = new Mesh { name = "glow", vertices = new Vector3[4], uv = new[] { new Vector2(-1, -1), new Vector2(1, -1), new Vector2(1, 1), new Vector2(-1, 1) }, triangles = new[] { 0, 2, 1, 0, 3, 2 }, bounds = new Bounds(Vector3.zero, Vector3.one) };
        /// <summary>The glare round a burning lens, only for who can see into it.</summary>
        public static Renderer Glow(Transform parent, float size, float angle) { var g = new GameObject("glow"); g.transform.SetParent(parent, false); g.AddComponent<MeshFilter>().sharedMesh = Quad; var r = g.AddComponent<MeshRenderer>(); var m = new Material(Sh.Get("OneWatching/Glow", "OneWatchingGlow")) { name = "glow" }; m.SetVector(Shape, new Vector4(size, angle <= 0 ? -2 : Mathf.Cos(Mathf.Min(178, angle * .5f + 22) * Mathf.Deg2Rad), 0, 0)); r.sharedMaterial = m; Bare(r); return r; }
        static readonly int Shape = Shader.PropertyToID("_Shape");
    }

    /// <summary>What a lamp throws besides brightness: the reflector, its ring and its dirt. Made once, in code.</summary>
    static class Cookies
    {
        static readonly Dictionary<string, Texture2D> made = new(); [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Reset() => made.Clear();
        public static string For(LightPlan.Fit f) => f == null ? null : f.Id switch { "downlight" or "bulkhead" => "halogen", "track" or "window_spot" => "track", "dome" or "pull_cord" or "work_lamp" or "bay" => "dome", "stage" or "follow_spot" or "projector" or "headlight" => "stage", "flashlight" or "torch" => "torch", "moon" or "sky_glass" => "roof", "sun" => "sun", _ => null };
        public static Texture2D Get(string kind) { if (kind == null) return null; if (!made.TryGetValue(kind, out var t) || !t) made[kind] = t = Make(kind); return t; }
        static float S(float a, float b, float x) { x = Mathf.Clamp01((x - a) / (b - a)); return x * x * (3 - 2 * x); } static float Bell(float x, float at, float w) { x = (x - at) / w; return Mathf.Exp(-x * x); }
        static float Noise(float x, float y) => Mathf.PerlinNoise(x + 31.7f, y + 8.3f);
        static Texture2D Make(string kind)
        {
            int n = kind is "roof" or "sun" ? 512 : 256; var t = new Texture2D(n, n, kind == "torch" ? TextureFormat.RGBAHalf : TextureFormat.RGBA32, false, true) { name = "cookie " + kind, wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear }; var px = new Color32[n * n]; var deep = kind == "torch" ? new Color[n * n] : null; // the middle of the torch is far brighter than its rim
            for (int y = 0; y < n; y++) for (int x = 0; x < n; x++)
            {
                float u = (x + .5f) / n * 2 - 1, v = (y + .5f) / n * 2 - 1, a = Mathf.Atan2(v, u), r = Mathf.Sqrt(u * u + v * v), k, dirt = .8f + .4f * Noise(u * 3.1f, v * 3.1f) * Noise(u * 9f, v * 7f) * 2; var c = Color.white;
                switch (kind)
                {
                    case "halogen": r *= 1 + .008f * Mathf.Sin(a * 5 + .4f); k = (.34f + .66f * Bell(r, 0, .42f) + .10f * Bell(r, .80f, .07f)) * (1 + .05f * Mathf.Cos(a * 26) * S(.25f, .7f, r)) * S(.985f, .88f, r) * Mathf.Lerp(1, dirt, .35f); c = Color.Lerp(Color.white, new Color(1, .86f, .7f), S(.45f, .95f, r)); break;
                    case "track": { float q = Mathf.Sqrt((u - .05f) * (u - .05f) + (v + .07f) * (v + .07f)); k = (.22f + .78f * Bell(q, 0, .38f) + .07f * Bell(r, .84f, .04f)) * S(.98f, .9f, r) * Mathf.Lerp(1, dirt, .25f); break; }
                    case "dome": r *= 1 + .012f * Mathf.Sin(a * 3 + 1); k = (.62f + .38f * Bell(r, 0, .5f)) * S(.99f, .80f, r) * Mathf.Lerp(1, dirt, .5f); c = Color.Lerp(Color.white, new Color(1, .84f, .62f), S(.6f, 1, r)); break;
                    case "stage": k = (.7f + .3f * Bell(r, 0, .5f)) * (1 + .045f * Mathf.Sin(r * 70)) * S(.99f, .93f, r) * Mathf.Lerp(1, dirt, .2f); break;
                    case "torch": { float q = Mathf.Sqrt((u - .04f) * (u - .04f) + (v + .03f) * (v + .03f)), w = r * (1 + .02f * Mathf.Sin(a * 3 + .7f) + .008f * Mathf.Sin(a * 11)); k = (.34f + 2f * Bell(q, 0, .20f) + 1.0f * Bell(q, 0, .46f) + .15f * Bell(w, .47f, .045f) - .05f * Bell(w, .57f, .05f) + .10f * Bell(w, .80f, .035f)) * S(.985f, .84f, w) * Mathf.Lerp(1, dirt, .7f); c = Color.Lerp(Color.white, new Color(1, .87f, .66f), S(.35f, .85f, r)); break; }
                    case "sun": { float q = u + v * .06f + (Noise(u * 9, v * 9) - .5f) * .03f, leaf = Mathf.Lerp(.35f, 1, S(.38f, .56f, Noise(u * 21, v * 17))); k = Mathf.Max(S(-.13f, -.115f, q) * S(.065f, .05f, q), .8f * S(.155f, .165f, q) * S(.225f, .215f, q)); k = Mathf.Max(k, .55f * leaf * S(-.40f, -.385f, q) * S(-.29f, -.305f, q)); k *= S(1, .9f, r); break; } // between the columns of the canopy and one thin tree
                    default: { float gx = (u * .5f + .5f) * 7, gy = (v * .5f + .5f) * 5, fx = gx - Mathf.Floor(gx), fy = gy - Mathf.Floor(gy), h = Mathf.Repeat(Mathf.Sin(Mathf.Floor(gx) * 12.99f + Mathf.Floor(gy) * 78.23f) * 43758.5f, 1); float bar = S(.02f, .055f, Mathf.Min(fx, 1 - fx)) * S(.02f, .05f, Mathf.Min(fy, 1 - fy)); k = S(1, .9f, r) * bar * Mathf.Lerp(.12f, 1, h * h) * (.75f + .5f * Noise(u * 5, v * 5) * Noise(u * 17, v * 17) * 2); break; } // panes that nobody has washed for years: each lets through another part of the moon
                }
                if (deep != null) { deep[y * n + x] = new Color(k * c.r, k * c.g, k * c.b, k); continue; } k = Mathf.Clamp01(k); px[y * n + x] = new Color32((byte)(k * c.r * 255), (byte)(k * c.g * 255), (byte)(k * c.b * 255), (byte)(k * 255));
            }
            if (deep != null) t.SetPixels(deep); else t.SetPixels32(px); t.Apply(false, true); return t;
        }
    }

    /// <summary>Lights the building by lighting.json: the lamps of the night circuit as real pools, the lamps of a beat with real shadows, the air in their light, the lenses that burn. It never decides what has power (LightRig does), only what one sees of it.
    /// Not more than 24 lamps are lit at a time and four throw shadows; on Low ten and one.</summary>
    sealed class LightDirector : System.IDisposable
    {
        sealed class Real
        {
            public string Id, Branch; public LightPlan.Fit Fit; public bool Story, Sky, Head, CanShadow; public int Zone, Gang; public Vector3 Pos, Dir; public Color Color; public float Intensity, Range, Angle, Inner, Haze, Want, Shown, Weight, Score, Red, Power; public int Rank; /** which of the shadow meshes are its own */ public int Slot = -1; public bool Chosen, Shadow; public Light Light; public UniversalAdditionalLightData Data; public Renderer Glow, Beam; public LightField.Live Live; public Vector3 Hit; public float Pool; public Color Back; public Vector4 Box; public bool Coded;
            /** the prop it is taped to or lies in; null: it hangs where it hangs */ public string Follow; public Color Own; public Vector3 Home, Way;
            /** what the scene says; it counts until the next beat */ public bool? On; public float? Share; public float Period, OnFor, Clock; /** the switch of a lamp one can put out by hand */ public Lamp Switch; public Held Held;
            /// <summary>What the plan gives it, or what the scene made of it.</summary>
            public float Wanted(float plan, float dt)
            {
                float k = Switch != null ? Switch.On ? (plan > 0 ? plan : 1) * Switch.Intensity : 0 : On.HasValue || Share.HasValue ? On ?? plan > 0 ? Share ?? (plan > 0 ? plan : 1) : 0 : plan; if (Period > 0 && k > 0) { Clock = Mathf.Repeat(Clock + dt, Period); if (Clock >= OnFor) k = 0; } return k;
            }
        }
        /// <summary>A lamp of the plan in the hands of a scene. Intensity is the share of what the plan gives the lamp, 0 to 1. It makes no sound: the scene knows whether a relay, a hand or a clock did it. The next beat finds the lamp as the plan has it.</summary>
        sealed class Held : ILamp
        {
            readonly LightDirector d; readonly Real r; public Held(LightDirector d, Real r) { this.d = d; this.r = r; } public string Id => r.Id;
            public bool On { get => r.On ?? d.Planned(r) > 0; set => r.On = value; } public float Intensity { get => r.Share ?? (d.Planned(r) is > 0 and var k ? k : 1); set => r.Share = Mathf.Max(0, value); }
            public Color Color { get => r.Color; set { r.Color = value; d.Return(r); } } public Vector3 Position { get => r.Pos; set { r.Pos = value; d.Moved(r); } } public void Turn(Vector3 way) { if (way.sqrMagnitude < 1e-6f) return; r.Dir = way.normalized; d.Moved(r); }
            public void Blink(float period, float onSeconds) { r.Period = period <= 0 ? 0 : Mathf.Max(.7f, period); r.OnFor = Mathf.Clamp(onSeconds, .35f, Mathf.Max(.35f, r.Period - .35f)); r.Clock = 0; }
        }
        /// <summary>Lights of the pool for people and loose things that burn now: together with the lamps of the plan there are never more than the plan allows.</summary>
        public int Taken; readonly MallScene mall; readonly Transform root; readonly List<Real> all = new(), near = new(); readonly Dictionary<string, Real> story = new(); LightPlan plan; LightPlan.Beat beat; LightPreset preset; float next; readonly Plane[] frustum = new Plane[6]; readonly Vector4[] lit = new Vector4[MaxLit], litK = new Vector4[MaxLit]; string[] zoneIds; LightPlan.Show[] shows; bool[] planned, over; LightRig rig; Vector3 lastEye;
        const int MaxLit = 48, MaxBack = 14; readonly Vector4[] back = new Vector4[MaxBack], backK = new Vector4[MaxBack], backBox = new Vector4[MaxBack]; Vector4[] boxes; Vector2[] tall; readonly List<Real> byBack = new(); static readonly int Lit = Shader.PropertyToID("_OwLit"), LitK = Shader.PropertyToID("_OwLitColor"), LitCount = Shader.PropertyToID("_OwLitCount"), Back = Shader.PropertyToID("_OwBack"), BackK = Shader.PropertyToID("_OwBackColor"), BackBox = Shader.PropertyToID("_OwBackBox"), BackCount = Shader.PropertyToID("_OwBackCount"), Boxes = Shader.PropertyToID("_OwBox"), Tall = Shader.PropertyToID("_OwBoxY"), BeamLight = Shader.PropertyToID("_LightPos");
        public LightPlan.State State { get; private set; } public bool Works => plan != null; public LightPlan.Beat Beat => beat;
        /// <summary>A lamp of the plan by its name, whether it burns in this beat or not. Null: the plan has none, or its room is not in this mall.</summary>
        public ILamp Ask(string id) => id != null && story.TryGetValue(id, out var r) ? r.Held ??= new Held(this, r) : null;
        float Planned(Real r) => now != null && now.Lamps.TryGetValue(r.Id, out var k) ? k : 0;
        /// <summary>A lamp that hangs in the shop and in the plan: the hand on its switch counts, the plan says how it looks.</summary>
        public void Tie(Lamp l) { if (!ties.Contains(l)) ties.Add(l); l.Twin = story.TryGetValue(l.Id, out var r); if (l.Twin) r.Switch = l; } readonly List<Lamp> ties = new();
        /// <summary>What the last scene did with its lamps is over.</summary>
        public void Free() { foreach (var r in story.Values) { r.On = null; r.Share = null; r.Period = 0; bool moved = r.Follow == null && (r.Pos != r.Home || r.Dir != r.Way); if (!moved && r.Color == r.Own) continue; r.Color = r.Own; if (moved) { r.Pos = r.Home; r.Dir = r.Way; } Moved(r); } }
        void Moved(Real x) { if (x.Live != null) { x.Live.Pos = x.Pos; x.Live.Dir = x.Dir; x.Live.Zone = x.Zone; } if (!x.Light) return; x.Light.transform.SetPositionAndRotation(x.Pos, Quaternion.LookRotation(x.Dir, Mathf.Abs(x.Dir.y) > .95f ? Vector3.forward : Vector3.up)); if (x.Beam) x.Beam.sharedMaterial.SetVector(BeamLight, new Vector4(x.Pos.x, x.Pos.y, x.Pos.z, 1)); Return(x); }
        // Carried by a thing: as long as the thing is there it burns where the thing is. Or in his own hand: a candle, or his phone, which shines on him while it is up or as long as a scene says so.
        float Carried(Real x)
        {
            Vector3 at, way;
            if (x.Follow == "player")
            {
                var p = G.Player; if (p == null || !p.Transform || x.On == null && x.Share == null && G.UI is not { PhoneOpen: true }) return 0; var body = p.Transform; if (p.View == ViewMode.First) { way = p.LookDir; at = p.EyePos + way * .4f + Vector3.down * .18f; } else { way = body.forward; at = body.position + way * .36f + Vector3.up * 1.28f; }
            }
            else { var g = G.World?.Prop(x.Follow); if (!g || !g.activeInHierarchy) return 0; at = g.transform.position; way = g.transform.forward; }
            if (at != x.Pos || way != x.Dir) { x.Pos = at; x.Dir = way; int z = mall.Zone(at); if (z >= 0) x.Zone = Mathf.Min(z, mall.Rooms.Count - 1); Moved(x); } return 1;
        }

        public LightDirector(Transform parent, MallScene m) { mall = m; root = new GameObject("Lamps of the plan").transform; root.SetParent(parent, false); Small(m); Read(); }
        /// <summary>A lamp pays as much for a small thing as for a large one. Under a hand's width nothing throws a shadow, and what would be only a few pixels high is left out of the picture and of every shadow map.</summary>
        static void Small(MallScene m)
        {
            var things = new Dictionary<Transform, List<Renderer>>(); void Take(Renderer r) { if (!r) return; var t = r.transform; while (t.parent && t.parent != m.Static && t.parent != m.Moving) t = t.parent; if (!t.parent) return; if (!things.TryGetValue(t, out var l)) things[t] = l = new List<Renderer>(); if (!l.Contains(r)) l.Add(r); }
            foreach (var l in m.Renderers) foreach (var r in l) Take(r); foreach (var o in m.Loose) if (o) foreach (var r in o.GetComponentsInChildren<Renderer>(true)) Take(r);
            foreach (var (t, l) in things)
            {
                var b = l[0].bounds; foreach (var r in l) { b.Encapsulate(r.bounds); var s = r.bounds.size; if (Mathf.Max(s.x, s.y, s.z) < .2f) r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; }
                if (Mathf.Max(b.size.x, b.size.y, b.size.z) > 1.2f || t.TryGetComponent<LODGroup>(out _)) continue; var far = t.gameObject.AddComponent<LODGroup>(); far.SetLODs(new[] { new LOD(.03f, l.ToArray()) }); far.RecalculateBounds();
            }
        }
        public void Read()
        {
            Boxed();
            foreach (var r in all) Drop(r); System.Array.Clear(slots, 0, slots.Length); all.Clear(); story.Clear(); near.Clear(); mall.Field.Lamps.Clear(); plan = LightPlan.Current; int n = mall.Rooms.Count; zoneIds = new string[n]; shows = new LightPlan.Show[n]; planned = new bool[n]; over = new bool[n]; for (int i = 0; i < n; i++) zoneIds[i] = mall.Rooms[i].Id; if (plan == null) return;
            for (int i = 0; i < n; i++)
            {
                if (!plan.Zones.TryGetValue(zoneIds[i], out var z) || z.Bays.Count == 0) { mall.Field.SetGangs(i, null); continue; } planned[i] = true; var bays = z.Bays; mall.Field.SetGangs(i, at => { float best = .5f; int g = 6; foreach (var b in bays) { float d = (b.Pos - at).sqrMagnitude; if (d < best) { best = d; g = b.Gang; } } return g; });
                var f = z.Fit; if (f == null) continue; foreach (var b in bays) all.Add(new Real { Id = zoneIds[i], Fit = f, Zone = i, Gang = b.Gang, Branch = b.Branch, Pos = b.Pos, Dir = Vector3.down, Color = f.Color, Intensity = f.Intensity, Range = f.Range, Angle = f.Form == "spot" ? f.Angle : 0, Inner = f.Inner, CanShadow = f.Shadow, Haze = f.Form == "spot" && f.Angle < 120 ? .0025f : 0 });
            }
            ReadHeads();
            foreach (var l in plan.Lamps.Values)
            {
                int z = mall.Rooms.Index(l.Room); bool person = l.Follow is "gary" or "officer_1" or "officer_2" || l.Follow == "player" && l.Fit?.Id is "torch" or "phone_torch"; /* people carry their own torches */ if (person || z < 0 && l.Follow == null) continue; if (z < 0) z = 0; bool sky = l.Fit?.Id is "moon" or "sky_glass" or "sun"; var r = new Real { Id = l.Id, Fit = l.Fit, Story = true, Sky = sky, Zone = z, Gang = -1, Pos = l.Pos, Dir = l.Dir, Color = l.Color, Intensity = l.Intensity, Range = l.Range, Angle = l.Angle, Inner = l.Inner, CanShadow = l.Shadow, Haze = l.Haze, Follow = l.Follow, Own = l.Color, Home = l.Pos, Way = l.Dir }; all.Add(r); story[l.Id] = r;
                if (!sky) { r.Live = new LightField.Live { Pos = r.Pos, Dir = r.Dir, Range = r.Range, Angle = r.Angle, Zone = z }; mall.Field.Lamps.Add(r.Live); }
            }
            foreach (var l in ties.ToArray()) Tie(l);
        }
        void ReadHeads() { foreach (var h in plan.Heads) { int z = mall.Rooms.Index(h.Room); if (z < 0) continue; var r = new Real { Id = h.Id, Fit = h.Fit, Head = true, Zone = z, Gang = -1, Pos = h.Pos, Dir = h.Dir, Color = h.Color, Intensity = h.Intensity, Range = h.Range, Angle = h.Angle, Inner = h.Inner, Haze = h.Haze }; all.Add(r); r.Live = new LightField.Live { Pos = r.Pos, Dir = r.Dir, Range = r.Range, Angle = r.Angle, Zone = z }; mall.Field.Lamps.Add(r.Live); } }
        // A lamp without a shadow stops at the walls of its own room instead of shining through them. Its room is written into the last digits of its range, so the shader needs no list of its own.
        void Boxed()
        {
            int n = mall.Rooms.Count; boxes = new Vector4[RoomMask.Size]; var y = new Vector4[RoomMask.Size]; tall = new Vector2[RoomMask.Size]; for (int i = 0; i < RoomMask.Size; i++) { boxes[i] = new Vector4(-9999, -9999, 9999, 9999); tall[i] = new Vector2(-9999, 9999); }
            for (int i = 0; i < n; i++) { var r = mall.Rooms[i]; boxes[i] = new Vector4(r.XZ.xMin, r.XZ.yMin, r.XZ.xMax, r.XZ.yMax); tall[i] = new Vector2(r.Y, r.Y + r.H); }
            for (int i = 0; i < RoomMask.Size; i++) y[i] = tall[i]; Shader.SetGlobalVectorArray(Boxes, boxes); Shader.SetGlobalVectorArray(Tall, y);
        }
        static float Coded(float range, int zone) => Mathf.Round(range * 10) * .1f + .0113f + (zone + 1) * .0004f;
        // Where the beam meets the floor: that spot lights the room a second time.
        void Return(Real x)
        {
            x.Pool = 0; if (x.Fit?.Id is "screen_bounce" || x.Zone < 0) return; var r = mall.Rooms[x.Zone]; x.Box = boxes[x.Zone]; float floor = r.Y;
            if (x.Fit?.Id is "cabinet" or "vending" or "tv_wall" or "crt" or "monitor") { x.Hit = x.Pos + x.Dir * .7f; x.Pool = 1.3f; x.Back = WorldManifest.Linear(x.Color) * (x.Intensity * .055f); return; } // a screen shines in all directions
            if (x.Angle <= 0) { x.Hit = x.Pos; x.Pool = .5f; x.Back = WorldManifest.Linear(x.Color) * (x.Intensity * .05f); return; }
            if (x.Dir.y > -.12f) { x.Hit = x.Pos + x.Dir * 1.2f; x.Pool = .6f; x.Back = WorldManifest.Linear(x.Color) * (x.Intensity * .06f); return; }
            if (x.Sky) for (int i = 0; i < mall.Rooms.Count; i++) { var o = mall.Rooms[i]; if (o.Y >= x.Pos.y || o.Outdoor) continue; var at = x.Pos + x.Dir * ((x.Pos.y - o.Y) / -x.Dir.y); if (o.Y <= floor && o.XZ.Contains(new Vector2(at.x, at.z)) && !mall.Layout.Holes.Exists(h => h.Id == o.Storey && Solids.RectOf(h).Contains(new Vector2(at.x, at.z)))) { floor = o.Y; var b = boxes[i]; x.Box = new Vector4(Mathf.Min(x.Box.x, b.x), Mathf.Min(x.Box.y, b.y), Mathf.Max(x.Box.z, b.z), Mathf.Max(x.Box.w, b.w)); } }
            float d = Mathf.Min((x.Pos.y - floor) / -x.Dir.y, x.Range); x.Hit = x.Pos + x.Dir * d; x.Pool = Mathf.Min(Mathf.Tan(Mathf.Min(x.Angle, 110) * .5f * Mathf.Deg2Rad) * d * .8f, 4.5f); float win = d / x.Range; win = Mathf.Clamp01(1 - win * win * win * win); x.Back = WorldManifest.Linear(x.Color) * (x.Intensity / (d * d) * win * win * .42f * -x.Dir.y);
        }
        /// <summary>true when the building now stands in another state</summary>
        public bool Go(LightPreset p) { preset = p; return Pick(); }
        public bool Go(string beatId) { if (plan == null) return false; var b = plan.BeatOf(beatId); if (b == null && beatId != null) return false; beat = b; return Pick(); }
        bool Pick()
        {
            if (plan == null) return false; var s = plan.StateOf(preset, beat); bool changed = s != State; State = s; next = 0; bool mine = beat != null && s != null && beat.State == s.Id;
            for (int i = 0; i < zoneIds.Length; i++) { shows[i] = null; over[i] = false; if (s == null) continue; if (mine && beat.Zones.TryGetValue(zoneIds[i], out var b)) { shows[i] = b; over[i] = true; } else if (s.Zones.TryGetValue(zoneIds[i], out var z)) shows[i] = z; }
            var lamps = beat != null && (mine || preset == LightPreset.ClosedNight || preset == LightPreset.Blackout || preset == LightPreset.Generator) ? beat : null; if (lamps == null && s != null) foreach (var x in plan.Beats.Values) if (x.State == s.Id) { lamps = x; break; } now = lamps;
            foreach (var r in story.Values) r.Rank = 0; if (now != null) for (int i = 0; i < now.Shadows.Length; i++) if (story.TryGetValue(now.Shadows[i], out var r)) r.Rank = 10 - i; return changed;
        }
        LightPlan.Beat now;
        /// <summary>What the finished maps show at a level of the circuit: everything on the mains, only the light that comes back from the pools below that.</summary>
        public float Shown(int zone, float level) { float maps = State?.Maps ?? 1; if (zone >= planned.Length || !planned[zone]) return level * maps; if (over[zone] && level < .55f) level = Mathf.Min(level, shows[zone].Main); float mains = LightField.Mains(level); return level * Mathf.Lerp(.11f, maps, mains) + (1 - mains) * .02f * Mathf.Clamp01(level * 20); }

        public void Tick(float dt, LightRig r, Camera cam)
        {
            if (plan == null) return; if (rig != r) { rig = r; rig.Shown = Shown; } var eye = cam ? cam.transform.position : lastEye; bool jump = (eye - lastEye).sqrMagnitude > 9 || dt <= 0; lastEye = eye; bool low = (G.Settings?.Get(Cfg.Shadows, 1) ?? 1) < .5f; var tier = Tiers.Now; int max = Mathf.Max(4, Mathf.Min(tier.Lamps, low ? plan.VisibleLow : plan.Visible) - Taken), dark = Mathf.Min(tier.ShadowLamps, low ? plan.ShadowedLow : plan.Shadowed); bool calm = rig.Reduced, reel = G.Enemies is { DarkFrame: true }; if (G.Player != null && G.Player.Flashlight) dark = Mathf.Max(low ? 0 : 1, dark - 1);
            // The engine is never quite steady: a slow sag now and then, no flicker.
            float sag = 1 - (State?.Unsteady ?? 0) * (calm ? .4f : 1) * (Mathf.PerlinNoise(Time.time * .7f, 3.1f) * 1.4f + Mathf.PerlinNoise(Time.time * 2.3f, 9.7f) * .5f), pools = State?.Pools ?? 1;
            foreach (var x in all)
            {
                float want; if (x.Head) want = (State?.Heads ?? 0) * rig.Hushed; else if (x.Story) { want = x.Wanted(Planned(x), dt); if (x.Follow != null) want *= Carried(x); if (reel && x.Id is "beam" or "screen") want *= .06f; want *= rig.Hushed; } else { /* which lamps burn is the circuit's business, how bright is the scene's: a hushed level would only choose the group, and its lamps would go on burning in full */ float hush = rig.Hushed, level = hush > .001f ? rig.MainAt(x.Zone, x.Pos) / hush : 0f; want = LightField.Burn(level, x.Gang); var s = shows[x.Zone]; /* a room that a scene has taken over: its ceiling is off, the lamps of the scene do the work, until somebody switches it on */ if (over[x.Zone]) want *= LightField.Mains(level); if (s != null && want < 1) { bool on = x.Branch != null && System.Array.IndexOf(s.Branches, x.Branch) >= 0; foreach (int g in s.Gangs) on |= g == x.Gang; if (on) want = Mathf.Max(want, rig.Share(x.Zone, x.Pos)); } want *= pools * hush; }
                x.Want = want; if (want > x.Shown) x.Shown = jump ? want : Mathf.MoveTowards(x.Shown, want, dt * Rise(x.Fit?.Strike)); else if (want < x.Shown) x.Shown = jump ? want : Mathf.MoveTowards(x.Shown, want, dt * Fall(x.Fit?.Strike)); x.Red = want < x.Shown - .01f && x.Fit?.Strike == "tungsten" ? 1 - x.Shown : 0; if (x.Live != null) x.Live.Level = x.Shown * Mathf.Clamp(x.Intensity / 12f, .1f, 1.2f);
            }
            next -= dt; if (next <= 0 || jump) { next = .12f; Choose(eye, cam, max, dark); Hand(); }
            int c = 0; foreach (var x in near) { x.Weight = jump ? x.Chosen ? 1 : 0 : Mathf.MoveTowards(x.Weight, x.Chosen ? 1 : 0, dt * 3); Apply(x, sag); if (x.Shown > .01f && c < Mathf.Min(MaxLit, tier.Lit) && (x.Fit?.Lens ?? 0) > 0) { lit[c] = new Vector4(x.Pos.x, x.Pos.y, x.Pos.z, Reach(x)); var lc = WorldManifest.Linear(x.Color) * (Mathf.Min(x.Fit.Lens, 14) * (x.Story ? 1 : pools) * x.Shown * x.Weight * sag); litK[c] = new Vector4(lc.r, lc.g, lc.b, x.Zone + Mathf.Clamp(x.Shown * sag, 0, .99f)); c++; } }
            byBack.Clear(); foreach (var x in near) if (x.Pool > 0 && x.Shown * x.Weight > .01f) byBack.Add(x); backEye = eye; byBack.Sort(backOrder); int m = backs = Mathf.Min(byBack.Count, Mathf.Min(MaxBack, tier.Back)); for (int i = 0; i < m; i++) { var x = byBack[i]; float k = x.Shown * x.Weight * sag; back[i] = new Vector4(x.Hit.x, x.Hit.y, x.Hit.z, x.Pool); backK[i] = new Vector4(x.Back.r * k, x.Back.g * k, x.Back.b * k, x.Sky ? 2 : x.Angle > 0 && x.Dir.y <= -.12f ? 1 : 0); backBox[i] = x.Box; }
            Shader.SetGlobalVectorArray(Back, back); Shader.SetGlobalVectorArray(BackK, backK); Shader.SetGlobalVectorArray(BackBox, backBox); Shader.SetGlobalFloat(BackCount, m);
            Shader.SetGlobalVectorArray(Lit, lit); Shader.SetGlobalVectorArray(LitK, litK); Shader.SetGlobalFloat(LitCount, c); near.RemoveAll(x => !x.Chosen && x.Weight <= 0 && Off(x));
        }
        // The torch in his hand gets the lens of the plan: a bright middle, a dirty ring, a quick end.
        Light hand; UniversalAdditionalLightData handData; float find; void Hand() { if (hand || (find -= .12f) > 0) return; find = 1; /* looked for once a second, not eight times: he has none in half of the game */ var g = GameObject.Find("Torch"); if (g && g.TryGetComponent(out hand)) { hand.cookie = Cookies.Get("torch"); if (Tiers.Now.Lean && hand.TryGetComponent(out handData)) { handData.customShadowLayers = true; handData.shadowRenderingLayers = Merged.Slot(Merged.HandSlot); } var back = hand.transform.Find("Spill"); if (back) back.localPosition = new Vector3(-1f, .75f, -.45f); /* what the walls give back falls on the side of the hand that he sees */ } }
        /// <summary>What the burning lamps throw back from floors to a point: for the hands in front of the eye, which have an ordinary material.</summary>
        public Color Around(Vector3 p)
        {
            var e = Vector3.zero; for (int i = 0; i < backs; i++) { var b = backBox[i]; float room = Mathf.Clamp01(1 - Mathf.Max(Mathf.Max(b.x - p.x, p.x - b.z), Mathf.Max(b.y - p.z, p.z - b.w)) / 1.2f); if (room <= 0) continue; float r2 = back[i].w * back[i].w, q = ((Vector3)back[i] - p).sqrMagnitude; e += (Vector3)backK[i] * (room * r2 / (q + r2)); }
            return new Color(e.x, e.y, e.z);
        }
        int backs; /** made once: a comparison that knows the eye would be new memory in every frame */ static Vector3 backEye; static readonly System.Comparison<Real> backOrder = (a, b) => Near(b, backEye).CompareTo(Near(a, backEye));
        static float Near(Real x, Vector3 eye) => (x.Sky ? 6 : 1) * x.Pool * x.Pool * x.Back.maxColorComponent * x.Shown * x.Weight / (30 + (x.Hit - eye).sqrMagnitude);
        // the glass of a fitting lights up, or the front of the machine the light comes from
        static float Reach(Real x) => x.Fit.Id switch { "cabinet" or "vending" or "tv_wall" => 1.25f, "crt" or "monitor" or "lightbox" => .9f, "candle" or "candle_group" => .7f, "troffer" or "panel" or "batten" => 1.0f, "screen_bounce" => 3.5f, _ => .42f };
        static float Rise(string s) => s switch { "tungsten" => 5.5f, "slow" => .6f, "tube" => 3f, "none" => 1.2f, "crt" => 1.6f, _ => 14f }; static float Fall(string s) => s switch { "tungsten" => 2.3f, "none" => 1.2f, "slow" => 1f, _ => 14f };
        void Choose(Vector3 eye, Camera cam, int max, int dark)
        {
            if (cam) GeometryUtility.CalculateFrustumPlanes(cam, frustum); near.Clear();
            foreach (var x in all)
            {
                bool had = x.Chosen || x.Weight > 0; x.Chosen = false; x.Shadow = false; if (x.Shown < .004f && x.Want < .004f || !(mall.Awake.Has(x.Zone) && mall.Seen.Has(x.Zone)) && !x.Sky && x.Follow == null) { if (had) near.Add(x); continue; }
                float d = (x.Pos - eye).magnitude; bool seen = !cam || x.Follow != null || Seen(x); if (!seen && d > x.Range + 3) { if (had) near.Add(x); continue; }
                x.Score = (x.Story ? 3f : 1f) * (x.Head ? 2 : 1) * (x.Rank > 0 ? 40 : 1) * (x.Sky || Same(x.Zone, eye) ? 1 : .35f) * x.Intensity * Mathf.Max(x.Shown, x.Want) / (16 + d * d) * (seen ? 1 : .12f) * (x.Weight > 0 ? 1.25f : 1); x.Chosen = true; near.Add(x);
            }
            near.Sort((a, b) => a.Chosen != b.Chosen ? a.Chosen ? -1 : 1 : b.Score.CompareTo(a.Score)); for (int i = max; i < near.Count; i++) near[i].Chosen = false;
            for (int pass = 0; pass < 2 && dark > 0; pass++) foreach (var x in near) { if (dark <= 0) break; if (!x.Chosen || x.Shadow || !x.CanShadow || pass == 0 && x.Rank == 0) continue; x.Shadow = true; dark--; }
            // A lamp only pays for the rooms its light gets into. Doors open and shut: it is asked again each time.
            if (mall.Merged == null) return; for (int i = 0; i < slots.Length; i++) if (slots[i] is { Shadow: false } gone) { gone.Slot = -1; slots[i] = null; }
            float ball = UniversalRenderPipeline.asset is { } urp ? urp.shadowDistance : 0; /* no shadow is drawn further from the eye */ if (handData && hand.isActiveAndEnabled) mall.Merged.Reaches(Merged.HandSlot, mall.Rooms.All | RoomMask.Bit(mall.StreetZone), eye, HandReach, eye, 0);
            foreach (var x in near) { if (!x.Shadow || x.Follow != null || !x.Data) continue; if (x.Slot < 0) { x.Slot = System.Array.IndexOf(slots, null); if (x.Slot >= 0) slots[x.Slot] = x; } if (x.Slot >= 0) mall.Merged.Reaches(x.Slot, Rooms(x), x.Pos, x.Range, eye, ball, x.Story && x.Dir == x.Way ? mall.Merged.Sight?.Of(x.Id, x.Pos) : null); uint own = x.Slot >= 0 ? Merged.Slot(x.Slot) : Merged.Everything; if (x.Data.shadowRenderingLayers != own) x.Data.shadowRenderingLayers = own; }
        }
        readonly Real[] slots = new Real[Merged.Slots]; /** On phones the building throws a shadow in the light of his own torch only this near: the lamp is beside the eye, further off its shadows hide behind what throws them. What moves throws one at any distance. */ const float HandReach = 6f;
        // The moon hangs above the roof and comes down through more than one storey: whatever room it passes belongs to it, too.
        /** the sky comes from outside, through several rooms and past the walls of others: one that is left out lets it through */ RoomMask Rooms(Real x) => x.Sky ? mall.Rooms.All | RoomMask.Bit(mall.StreetZone) : mall.Rooms.Lit(x.Zone, x.Pos, x.Dir, x.Angle);
        // a lamp two storeys away behind a door matters less than the one over his head
        bool Same(int zone, Vector3 eye) { var b = boxes[zone]; var y = tall[zone]; return eye.x > b.x - 3 && eye.x < b.z + 3 && eye.z > b.y - 3 && eye.z < b.w + 3 && eye.y > y.x - 6 && eye.y < y.y + 6; }
        bool Seen(Real x) { var p = x.Pos; float r = x.Range; if (x.Angle > 0 && x.Angle < 120) { float half = x.Angle * .5f * Mathf.Deg2Rad; r = x.Range / (2 * Mathf.Cos(half)); if (half > .785f) r = x.Range * Mathf.Sin(half); p += x.Dir * (half > .785f ? x.Range * Mathf.Cos(half) : r); } foreach (var q in frustum) if (q.GetDistanceToPoint(p) < -r) return false; return true; }
        void Apply(Real x, float sag)
        {
            float k = x.Shown * x.Weight * sag; if (k <= .002f) { Off(x); return; } if (!x.Light) Build(x); var l = x.Light; bool code = !x.Shadow && !x.Sky; if (x.Coded != code) { x.Coded = code; l.range = code ? Coded(x.Range, x.Zone) : x.Range; } if (!l.gameObject.activeSelf) l.gameObject.SetActive(true); l.intensity = x.Intensity * k; if (x.Red > 0) l.color = Color.Lerp(x.Color, new Color(1, .45f, .15f), x.Red * .7f); else if (l.color != x.Color) l.color = x.Color;
            var want = x.Shadow ? LightShadows.Soft : LightShadows.None; if (l.shadows != want) l.shadows = want; if (x.Glow) { x.Glow.sharedMaterial.SetColor(Sh.Color, WorldManifest.Linear(l.color) * (Mathf.Min(x.Fit.Lens, 14) * k)); x.Glow.sharedMaterial.SetVector(Aim, x.Dir); }
            if (x.Beam) { float s = x.Haze * (State?.Haze ?? 1) * l.intensity * Dust; x.Beam.sharedMaterial.SetFloat(Sh.Strength, s); x.Beam.enabled = s > .001f; }
        }
        static float Dust => Mathf.Lerp(.35f, 1, G.Settings?.Get(Cfg.Dust, .6f) ?? .6f); static readonly int Aim = Shader.PropertyToID("_Aim"), Steps = Shader.PropertyToID("_Steps");
        static bool Off(Real x) { if (x.Light && x.Light.gameObject.activeSelf) x.Light.gameObject.SetActive(false); return true; }
        void Build(Real x)
        {
            var g = new GameObject(x.Id); g.transform.SetParent(root, false); g.transform.SetPositionAndRotation(x.Pos, Quaternion.LookRotation(x.Dir, Mathf.Abs(x.Dir.y) > .95f ? Vector3.forward : Vector3.up)); var l = g.AddComponent<Light>(); x.Light = l; Return(x); l.type = x.Angle > 0 ? LightType.Spot : LightType.Point; l.range = Mathf.Approximately(x.Range, Sh.PoolRange) ? x.Range + .1f : x.Range; l.color = x.Color; l.renderMode = LightRenderMode.ForcePixel; l.shadows = LightShadows.None; l.shadowNearPlane = x.Fit?.Id == "sun" ? Mathf.Max(1.5f, Door(x)) : x.Sky ? 1.5f : .22f; l.shadowStrength = 1;
            x.Data = g.AddComponent<UniversalAdditionalLightData>(); x.Data.customShadowLayers = true; x.Data.shadowRenderingLayers = Merged.Everything; bool key = x.Rank >= 9 || x.Sky; x.Data.additionalLightsShadowResolutionTier = key ? UniversalAdditionalLightData.AdditionalLightsShadowResolutionTierHigh : UniversalAdditionalLightData.AdditionalLightsShadowResolutionTierMedium;
            if (x.Angle > 0) { l.spotAngle = Mathf.Min(x.Angle, 170); l.innerSpotAngle = Mathf.Min(Mathf.Max(x.Inner, x.Angle * .8f), x.Angle - 1); l.cookie = Cookies.Get(Cookies.For(x.Fit)); if (!l.cookie) l.innerSpotAngle = x.Inner; }
            if ((x.Fit?.Lens ?? 0) >= 6 && !x.Sky) x.Glow = LightKit.Glow(g.transform, x.Fit.Id is "candle" or "candle_group" ? .35f : x.Fit.Lens * .035f + .15f, x.Angle);
            if (x.Haze > 0 && x.Angle > 0) { float len = Mathf.Min(x.Range * .92f, x.Sky ? 30 : 12), half = Mathf.Tan(Mathf.Min(x.Angle, 118) * .5f * Mathf.Deg2Rad) * len; x.Beam = LightKit.Shaft("air", g.transform, Vector3.zero, Vector3.forward, len, .04f, half, x.Color, 0, 2, x.Zone); x.Beam.sharedMaterial.SetVector(BeamLight, new Vector4(x.Pos.x, x.Pos.y, x.Pos.z, 1)); if (x.Sky) x.Beam.sharedMaterial.SetFloat(Steps, 28); }
        }
        // What stands outside in front of the doors is a picture of a car park. The sun comes from behind it.
        float Door(Real x) { var r = mall.Rooms[x.Zone]; var i = new Vector2(1 / (x.Dir.x == 0 ? 1e-5f : x.Dir.x), 1 / (x.Dir.z == 0 ? 1e-5f : x.Dir.z)); float a = Mathf.Min((r.XZ.xMin - x.Pos.x) * i.x, (r.XZ.xMax - x.Pos.x) * i.x), b = Mathf.Min((r.XZ.yMin - x.Pos.z) * i.y, (r.XZ.yMax - x.Pos.z) * i.y); var p = x.Pos + x.Dir * Mathf.Max(a, b); p.y = r.Y + r.H; return Vector3.Dot(p - x.Pos, x.Dir) - .3f; }
        static void Drop(Real x) { foreach (var r in new[] { x.Glow, x.Beam }) if (r) Object.Destroy(r.sharedMaterial); if (x.Light) Object.Destroy(x.Light.gameObject); }
        public void Dispose() { foreach (var x in all) Drop(x); all.Clear(); if (rig != null) rig.Shown = null; Shader.SetGlobalFloat(LitCount, 0); Shader.SetGlobalFloat(BackCount, 0); }
    }
}
