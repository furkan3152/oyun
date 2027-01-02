// The picture that goes out on the stream, for the page on the phone.
using UnityEngine;
namespace OneWatching
{
    /// <summary>Small and wide, without shadows or effects, as often as the level of the machine says, never in the frame of another camera, and only while he looks at that page.</summary>
    sealed class PhoneFeed : MonoBehaviour
    {
        const float Wide = 16f / 9f; const int /** himself: Player and FirstPerson */ Himself = 1 << 9 | 1 << 16; Camera cam; RenderTexture rt; readonly LiveRate rate = new(); bool on; public Texture Picture => on ? rt : null;
        public static PhoneFeed Under(Transform parent)
        {
            var g = new GameObject("PhoneFeed"); g.transform.SetParent(parent, false); var f = g.AddComponent<PhoneFeed>(); int h = Mathf.Min(270, Mathf.RoundToInt(Tiers.Now.LiveLines * 1.23f)); f.rt = new RenderTexture(Mathf.RoundToInt(h * Wide), h, 24) { name = "PhoneFeed" }; var c = f.cam = g.AddComponent<Camera>(); c.enabled = false; c.targetTexture = f.rt; c.nearClipPlane = .3f; c.fieldOfView = 50f; c.clearFlags = CameraClearFlags.SolidColor; c.backgroundColor = Color.black; ExtraView.Plain(c); return f;
        }
        /// <summary>The phone hangs low in his left hand and looks a little down.</summary>
        public void Tick(bool want, Camera eyes)
        {
            want &= eyes != null && SystemInfo.graphicsDeviceType != UnityEngine.Rendering.GraphicsDeviceType.Null; if (want != on) { on = want; rate.Restart(); cam.enabled = false; if (!on) rt.Release(); } if (!on) return;
            var t = eyes.transform; transform.SetPositionAndRotation(t.TransformPoint(-.1f, -.2f, .1f), t.rotation * Quaternion.Euler(5f, 0f, 0f)); cam.cullingMask = eyes.cullingMask & ~Himself; cam.depth = eyes.depth - 1f; var tier = Tiers.Now; cam.farClipPlane = tier.LiveFar; bool now = rate.Due(Time.unscaledDeltaTime, tier.LiveRate) && ExtraView.Take(); if (now) rate.Done(tier.LiveRate); cam.enabled = now;
        }
        void OnDestroy() { if (cam) cam.targetTexture = null; if (rt) { rt.Release(); Destroy(rt); } }
    }
}
