using System;
using UnityEngine;
using OneWatching.PlayerLogic;
namespace OneWatching
{
    /// <summary>Danny's breath on the window in front of him. Drawn by the glass itself (OneWatching/Glass: _Breath, _BreathAmount).</summary>
    sealed class BreathFog : IDisposable
    {
        static readonly int Breath = Shader.PropertyToID("_Breath"), Amount = Shader.PropertyToID("_BreathAmount");
        readonly MaterialPropertyBlock mpb = new(); Renderer pane; Vector3 at; float shown, look; Transform cam; bool had;
        public BreathFog(Transform _) { }
        public void Tick(float fog, bool posing, float dt)
        {
            shown = posing ? Ease.To(shown, fog, 0.12f, dt) : Mathf.MoveTowards(shown, 0f, dt * 0.12f); // it stays on the glass after he has left
            if (posing && !had) look = 0f; had = posing;
            if (posing && (look -= dt) <= 0f)
            {
                look = 0.4f; var c = G.Player?.Cam; if (c != null && Physics.Raycast(c.transform.position + Vector3.down * 0.07f, Vector3.ProjectOnPlane(c.transform.forward, Vector3.up).normalized, out var h, 2.2f, 1 << Phys.World, QueryTriggerInteraction.Ignore))
                { var r = h.collider.GetComponentInParent<Renderer>(); if (r == null) r = h.collider.GetComponentInChildren<Renderer>(); if (r != null && r.sharedMaterial != null && r.sharedMaterial.HasProperty(Amount)) { if (pane != r) { Clear(); pane = r; } if (shown < 0.05f) at = h.point; } }
            }
            if (pane == null) return; if (!posing && shown <= 0f) { Clear(); return; }
            pane.GetPropertyBlock(mpb); mpb.SetVector(Breath, new Vector4(at.x, at.y, at.z, Mathf.Lerp(0.12f, 0.42f, Mathf.Sqrt(shown)))); mpb.SetFloat(Amount, shown); pane.SetPropertyBlock(mpb);
        }
        void Clear() { if (pane != null) { pane.GetPropertyBlock(mpb); mpb.SetFloat(Amount, 0f); pane.SetPropertyBlock(mpb); } pane = null; }
        public void Dispose() => Clear();
    }

    /// <summary>The small live picture on the phone, as wide as its glass. As often, as fine and as far as the level of the machine says (TierSpec.Live...), without shadows or effects, and never in the frame of another camera. What it shows is what stands there.</summary>
    sealed class PhoneCamera : IDisposable
    {
        const float Wide = 576f / 264f; /** degrees up and down; a little longer than his own eyes */ const float Fov = 34f;
        readonly Camera main, cam; RenderTexture rt; bool on; readonly LiveRate rate = new(); public Texture Picture => on ? rt : null;
        public PhoneCamera(Camera main)
        {
            this.main = main; var g = new GameObject("PhoneCamera"); g.transform.SetParent(main.transform, false); cam = g.AddComponent<Camera>(); cam.enabled = false; cam.nearClipPlane = 0.5f; cam.fieldOfView = Fov; cam.depth = main.depth - 1f; cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = Color.black; cam.cullingMask = ~(1 << Phys.CameraHolder | 1 << Phys.FirstPerson | 1 << Phys.Player | 1 << Phys.OtherEyes);
            ExtraView.Plain(cam);
        }
        public void Tick(bool want, float dt)
        {
            want &= SystemInfo.graphicsDeviceType != UnityEngine.Rendering.GraphicsDeviceType.Null; var tier = Tiers.Now; if (want != on)
            {
                on = want; cam.enabled = false; if (on)
                {
                    rate.Restart(); if (rt != null && rt.height != tier.LiveLines) Drop(); if (rt == null) { rt = new RenderTexture(Mathf.RoundToInt(tier.LiveLines * Wide), tier.LiveLines, 24, RenderTextureFormat.DefaultHDR) { name = "PhoneLive" }; cam.targetTexture = rt; cam.aspect = Wide; }
                    var was = RenderTexture.active; RenderTexture.active = rt; GL.Clear(true, true, Color.black); RenderTexture.active = was; // never the place he filmed last
                }
            }
            if (!on) return; cam.farClipPlane = tier.LiveFar; bool now = rate.Due(dt, tier.LiveRate) && ExtraView.Take(); if (now) rate.Done(tier.LiveRate); cam.enabled = now;
        }
        /// <summary>The game stands still: the picture stands still with it.</summary>
        public void Rest() => cam.enabled = false;
        void Drop() { if (cam) cam.targetTexture = null; if (rt) { rt.Release(); UnityEngine.Object.Destroy(rt); } rt = null; }
        public void Dispose() => Drop();
    }

    /// <summary>The real last frame, without any interface on it, for the thumbnail.</summary>
    static class FrameGrab
    {
        const int W = 960, H = 540;
        public static Texture2D Take(Camera cam, Texture2D reuse)
        {
            if (Application.isBatchMode && SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null) return reuse;
            var rt = RenderTexture.GetTemporary(W, H, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB); var old = RenderTexture.active; var part = cam.rect;
            try
            {
                var req = new UnityEngine.Rendering.RenderPipeline.StandardRequest { destination = rt }; if (!UnityEngine.Rendering.RenderPipeline.SupportsRenderRequest(cam, req)) { Debug.LogWarning("Player: this pipeline cannot render the death frame."); return reuse; }
                cam.rect = new Rect(0f, 0f, 1f, 1f); cam.aspect = (float)W / H; // a narrow window has bars; the picture has none
                UnityEngine.Rendering.RenderPipeline.SubmitRenderRequest(cam, req);
                if (reuse == null) reuse = new Texture2D(W, H, TextureFormat.RGB24, false) { name = "DeathFrame" }; RenderTexture.active = rt; reuse.ReadPixels(new Rect(0, 0, W, H), 0, 0); reuse.Apply(false); return reuse;
            }
            finally { cam.rect = part; cam.ResetAspect(); RenderTexture.active = old; RenderTexture.ReleaseTemporary(rt); }
        }
    }
}
