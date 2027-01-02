using System;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using OneWatching.PlayerLogic;
namespace OneWatching
{
    /// <summary>The flashlight beam. It hangs from a wrist: late when the head turns, a little past the mark, then steady.</summary>
    sealed class Torch : IDisposable
    {
        public const float Half = 27f, Range = 17f, WideHalf = 34f, Power = 34f, ReservePower = 1.7f, /** what the lamp itself is given: OwLit.hlsl (OW_TORCH) knows the torch by this number and holds it back close by */ Reach = 17.03f;
        readonly Transform tr; readonly Light light, spill; Texture2D made; Spring px, py; bool snap = true; float glow; float yaw, pitch, half = Half; public bool On;
        public Torch(Transform parent)
        {
            tr = new GameObject("Torch").transform; tr.SetParent(parent, false); light = tr.gameObject.AddComponent<Light>(); light.type = LightType.Spot; light.spotAngle = Half * 2f; light.innerSpotAngle = Half * 1.1f; light.range = Reach; light.color = new Color(1f, 0.93f, 0.80f); light.shadows = LightShadows.Soft; light.shadowStrength = 1f; light.shadowNearPlane = 0.18f; light.renderingLayerMask = Phys.Shadows; light.renderMode = LightRenderMode.ForcePixel;
            light.cullingMask = ~(1 << Phys.CameraHolder); var d = tr.gameObject.AddComponent<UniversalAdditionalLightData>(); d.usePipelineSettings = true;
            // Light that comes back from walls and sleeves, so the hands and the floor at his feet are never pure black.
            var s = new GameObject("Spill"); s.transform.SetParent(tr, false); s.transform.localPosition = new Vector3(0f, 0.05f, 0.35f); spill = s.AddComponent<Light>(); spill.type = LightType.Point; spill.range = 2.6f; spill.shadows = LightShadows.None; spill.color = new Color(1f, 0.9f, 0.76f);
            light.enabled = spill.enabled = false;
        }
        public void Snap() => snap = true;
        void Cookie() { if (light.cookie != null) return; var c = AssetCatalog.Get<Texture2D>("cookie_flashlight"); if (c == null) c = made = MakeCookie(); light.cookie = c; }
        /// <summary>A cheap reflector: hot centre, two soft rings, an off-centre smear and dust on the lens.</summary>
        static Texture2D MakeCookie()
        {
            const int n = 256; var t = new Texture2D(n, n, TextureFormat.RGBA32, true, true) { name = "cookie_flashlight_made", wrapMode = TextureWrapMode.Clamp }; var px = new Color32[n * n];
            for (int y = 0; y < n; y++) for (int x = 0; x < n; x++)
            {
                float u = (x + 0.5f) / n * 2f - 1f, v = (y + 0.5f) / n * 2f - 1f, a = Mathf.Atan2(v, u), r = Mathf.Sqrt(u * u + v * v) * (1f + 0.012f * Mathf.Sin(a * 3f + 0.7f) + 0.006f * Mathf.Sin(a * 11f)); float hot = Mathf.Exp(-Mathf.Pow(Mathf.Sqrt((u - 0.03f) * (u - 0.03f) + (v + 0.02f) * (v + 0.02f)) / 0.30f, 2f));
                float ring = 0.10f * Mathf.Exp(-Mathf.Pow((r - 0.50f) / 0.045f, 2f)) + 0.07f * Mathf.Exp(-Mathf.Pow((r - 0.80f) / 0.03f, 2f)), smear = 0.05f * Mathf.Sin(u * 9f + v * 4f + 1f) * Mathf.Exp(-r * 1.5f), speck = Ease.Hash(x / 5 * 131 + y / 5) > 0.992f ? -0.05f : 0f;
                float i = (0.30f + 0.70f * hot + ring + smear + speck) * Mathf.SmoothStep(1f, 0f, Mathf.InverseLerp(0.84f, 0.98f, r)); byte b = (byte)(Mathf.Clamp01(i) * 255f); px[y * n + x] = new Color32(b, b, (byte)(b * 0.96f), b);
            }
            t.SetPixels32(px); t.Apply(true, true); return t;
        }
        public void Tick(Vector3 hand, Vector3 dir, PlayerLogic.Battery battery, float time, float jolt, bool calmFlicker, bool wide, float dt)
        {
            Vector2 to = Ease.YawPitch(dir); if (snap) { snap = false; yaw = to.x; pitch = to.y; px.Set(0f); py.Set(0f); }
            // springs work on the angle still to go, so a full turn never unwinds the wrong way
            float gy = Mathf.DeltaAngle(yaw, to.x), gp = to.y - pitch; px.X = -gy; py.X = -gp; px.Step(0f, 2.9f, 0.62f, dt); py.Step(0f, 3.1f, 0.66f, dt); yaw = to.x + Mathf.Clamp(px.X, -32f, 32f); pitch = to.y + Mathf.Clamp(py.X, -24f, 24f);
            if (float.IsNaN(yaw)) { yaw = to.x; pitch = to.y; px.Set(0f); py.Set(0f); }
            tr.SetPositionAndRotation(hand, Quaternion.Euler(pitch + Ease.Drift(time * 1.1f, 41f) * 0.35f + jolt, yaw + Ease.Drift(time * 0.9f, 42f) * 0.35f, 0f));
            float want = On ? battery.Glow(time, calmFlicker) : 0f; glow = On ? Mathf.MoveTowards(glow, want, dt * 14f) : 0f; bool lit = glow > 0.005f; if (lit) Cookie(); if (light.enabled != lit) light.enabled = spill.enabled = lit; if (!lit) return;
            bool res = battery.Reserve; half = wide && !res ? WideHalf : Half; light.intensity = res ? ReservePower : Power * glow * (wide ? 1.15f : 1f); light.range = res ? 5f : Reach; light.color = res ? new Color(0.72f, 0.82f, 1f) : Color.Lerp(new Color(1f, 0.70f, 0.40f), wide ? new Color(1f, 0.84f, 0.60f) : new Color(1f, 0.93f, 0.80f), Mathf.InverseLerp(0.4f, 0.9f, glow)); light.spotAngle = res ? 84f : half * 2f; light.innerSpotAngle = res ? 30f : half * 1.1f; spill.intensity = res ? 0.06f : 0.22f * glow; spill.color = light.color;
        }
        public float Angle(Vector3 p) => GazeMath.Angle(tr.position, tr.forward, p);
        public float At(Vector3 p, bool reserve) { float v = PlayerLogic.Battery.BeamAt(Vector3.Distance(tr.position, p), Angle(p), half, Range, reserve); return v > 0f && Phys.Sight(tr.position, p) ? v : 0f; }
        public void Dispose() { if (made) UnityEngine.Object.Destroy(made); }
    }
}
