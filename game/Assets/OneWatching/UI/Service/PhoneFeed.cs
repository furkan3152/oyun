// The picture that goes out on the stream, for the page on the phone.
using UnityEngine;
using UnityEngine.Rendering.Universal;
namespace OneWatching
{
    /// <summary>Small and wide, without shadows or effects, every third frame, and only while he looks at that page.</summary>
    sealed class PhoneFeed : MonoBehaviour
    {
        const int W = 480, H = 270, Every = 3, /** himself: Player and FirstPerson */ Himself = 1 << 9 | 1 << 16; Camera cam; RenderTexture rt; int frame; bool on; public Texture Picture => on ? rt : null;
        public static PhoneFeed Under(Transform parent)
        {
            var g = new GameObject("PhoneFeed"); g.transform.SetParent(parent, false); var f = g.AddComponent<PhoneFeed>(); f.rt = new RenderTexture(W, H, 24) { name = "PhoneFeed" }; var c = f.cam = g.AddComponent<Camera>(); c.enabled = false; c.targetTexture = f.rt; c.nearClipPlane = .3f; c.farClipPlane = 40f; c.fieldOfView = 50f; c.clearFlags = CameraClearFlags.SolidColor; c.backgroundColor = Color.black; c.allowMSAA = false;
            var d = c.GetUniversalAdditionalCameraData(); d.renderShadows = false; d.renderPostProcessing = false; d.requiresColorOption = CameraOverrideOption.Off; d.requiresDepthOption = CameraOverrideOption.Off; return f;
        }
        /// <summary>The phone hangs low in his left hand and looks a little down.</summary>
        public void Tick(bool want, Camera eyes)
        {
            want &= eyes != null && SystemInfo.graphicsDeviceType != UnityEngine.Rendering.GraphicsDeviceType.Null; if (want != on) { on = want; frame = 0; cam.enabled = false; if (!on) rt.Release(); } if (!on) return;
            var t = eyes.transform; transform.SetPositionAndRotation(t.TransformPoint(-.1f, -.2f, .1f), t.rotation * Quaternion.Euler(5f, 0f, 0f)); cam.cullingMask = eyes.cullingMask & ~Himself; cam.enabled = frame++ % Every == 0;
        }
        void OnDestroy() { if (cam) cam.targetTexture = null; if (rt) { rt.Release(); Destroy(rt); } }
    }
}
