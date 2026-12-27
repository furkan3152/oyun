using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;
namespace OneWatching.World
{
    /// <summary>A bulb or a spot that the story can switch.</summary>
    sealed class Lamp : ILamp
    {
        public string Id { get; } public Light Light; public Renderer Bulb, Shaft; public Material BulbMat, ShaftMat; public Vector3 Dir; public float Range, Angle; public int Zone; public bool BuiltIn; /** in a part of the mall that is asleep */ public bool Away;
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
            float to = lit ? 1 : 0; if (Mathf.Abs(shown - to) < .001f && Light && Light.enabled == (shown > .001f && !Away)) { if (shown != 0 && Mathf.Abs(Light.intensity - Power) > .01f) Show(); return; } shown = Mathf.MoveTowards(shown, to, dt * (lit ? 9f : 5f)); Show();
        }
        float Power => Now * (Angle > 0 ? 26f : 7f); static readonly int Emission = Sh.EmissionColor;
        void Show() { if (!Light) return; Light.intensity = Power; Light.enabled = Now > .001f && !Away; if (BulbMat) BulbMat.SetColor(Emission, WorldManifest.Linear(color) * (Now * 9f)); if (ShaftMat) { ShaftMat.SetColor(Sh.Color, WorldManifest.Linear(color)); ShaftMat.SetFloat(Sh.Strength, Now * .28f); } if (Shaft) Shaft.enabled = Now > .01f; }
        /** the shaft is separate from the housing: a spot added by the story has air in it but no body */ public void Destroy() { if (BulbMat) Object.Destroy(BulbMat); if (ShaftMat) Object.Destroy(ShaftMat); if (Light) Object.Destroy(Light.gameObject); }
        public float At(Vector3 p) => Now <= .001f ? 0 : LightField.LampAt(pos, Dir, Now, Range, Angle, p);
    }

    /// <summary>A few real lights that stand where the nearest working fixtures are, so people and loose things belong to the baked room.</summary>
    sealed class LightPool
    {
        sealed class Slot { public Light Light; public LightField.Fixture F; public bool Used; public float W; }
        readonly List<Slot> slots = new(); readonly LightField.Fixture[] want = new LightField.Fixture[8], have = new LightField.Fixture[8]; float next; public int Max = 4;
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
                s.W = Mathf.MoveTowards(s.W, s.Used ? 1 : 0, dt * 4); bool on = s.W > .001f; if (s.Light.enabled != on) s.Light.enabled = on; if (!on) continue; bool main = s.F.Layer == LightLayer.Main; float k = main ? rig.MainAt(s.F.Zone, s.F.Pos) : rig.Get(s.F.Zone, LightLayer.Emergency); var c = main ? s.F.Color * rig.Tint(s.F.Zone) : s.F.Color; s.Light.color = c; s.Light.intensity = s.W * k * s.F.Intensity * 6.5f;
            }
        }
    }

    static class LightKit
    {
        public static Lamp Make(string id, Vector3 pos, Vector3 dir, Color color, float intensity, float range, float angle, Transform root, MallScene m, int zone, bool body = true)
        {
            var g = new GameObject("lamp " + id); g.transform.SetParent(root, false); g.transform.position = pos; if (angle > 0) g.transform.rotation = Quaternion.LookRotation(dir, Mathf.Abs(dir.normalized.y) > .95f ? Vector3.forward : Vector3.up); var l = g.AddComponent<Light>(); l.type = angle > 0 ? LightType.Spot : LightType.Point; l.range = Mathf.Approximately(range, Sh.PoolRange) ? range + .1f : range; l.color = color; if (angle > 0) { l.spotAngle = angle; l.innerSpotAngle = angle * .55f; } l.shadows = LightShadows.None; g.AddComponent<UniversalAdditionalLightData>();
            var lamp = new Lamp(id) { Light = l, Dir = dir.normalized, Range = range, Angle = angle, Zone = zone, Color = color, Intensity = intensity, Position = pos };
            if (body) Body(lamp, g, angle, m, zone);
            if (angle > 0 && angle < 90) { float len = range * .8f, half = Mathf.Tan(Mathf.Min(angle, 100) * .5f * Mathf.Deg2Rad) * len; lamp.Shaft = Shaft("shaft", g.transform, Vector3.zero, Vector3.forward, len, .05f, half, color, .28f, 2, zone); lamp.ShaftMat = lamp.Shaft.sharedMaterial; }
            lamp.Silent(false); return lamp;
        }
        static void Body(Lamp lamp, GameObject g, float angle, MallScene m, int zone)
        {
            var b = new Shell.Builder(); if (angle > 0) { b.Box("mat_darkmetal", new Vector3(0, 0, -.12f), new Vector3(.16f, .16f, .22f)); b.Box("bulb", new Vector3(0, 0, .0f), new Vector3(.11f, .11f, .015f)); } else { b.Box("mat_darkmetal", new Vector3(0, .075f, 0), new Vector3(.045f, .06f, .045f)); b.Box("bulb", Vector3.zero, new Vector3(.06f, .085f, .06f)); b.Box("bulb", Vector3.zero, new Vector3(.075f, .055f, .045f)); b.Box("bulb", Vector3.zero, new Vector3(.045f, .055f, .075f)); }
            var body = b.Build("bulb", g.transform, n => n == "bulb" ? lamp.BulbMat = new Material(m.Bank.Shared("emi_bulb")) : m.Bank.Shared(n), false); lamp.Bulb = body.GetComponent<Renderer>(); MaterialBank.SetZone(lamp.Bulb, zone);
        }
        /// <summary>layer 0 main, 1 emergency, 2 always</summary>
        public static Renderer Shaft(string name, Transform parent, Vector3 localPos, Vector3 localDir, float length, float top, float bottom, Color color, float strength, int layer, int zone)
        {
            var mesh = new Mesh { name = "shaft" }; var P = new Vector3[8]; var U = new Vector2[8]; for (int i = 0; i < 8; i++) { float y = i < 4 ? 0 : 1, s = i < 4 ? top : bottom; int k = i & 3; P[i] = new Vector3(k is 0 or 3 ? -s : s, y, k < 2 ? -s : s); U[i] = new Vector2(top, bottom); }
            mesh.vertices = P; mesh.uv = U; mesh.triangles = new[] { 0, 1, 2, 0, 2, 3, 4, 6, 5, 4, 7, 6, 0, 5, 1, 0, 4, 5, 1, 6, 2, 1, 5, 6, 2, 7, 3, 2, 6, 7, 3, 4, 0, 3, 7, 4 }; mesh.RecalculateBounds();
            var g = new GameObject(name); g.transform.SetParent(parent, false); g.transform.localPosition = localPos; g.transform.localRotation = Quaternion.FromToRotation(Vector3.up, localDir); g.transform.localScale = new Vector3(1, length, 1); g.AddComponent<MeshFilter>().sharedMesh = mesh; var r = g.AddComponent<MeshRenderer>(); var m = new Material(Sh.Get("OneWatching/Shaft", "OneWatchingShaft")) { name = name }; m.SetColor(Sh.Color, WorldManifest.Linear(color)); m.SetFloat(Sh.Strength, strength); m.SetFloat(Sh.Layer, layer); m.SetFloat(Sh.ZoneId, zone); r.sharedMaterial = m; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.receiveShadows = false; r.lightProbeUsage = UnityEngine.Rendering.LightProbeUsage.Off; r.reflectionProbeUsage = UnityEngine.Rendering.ReflectionProbeUsage.Off; return r;
        }
    }
}
