using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
namespace OneWatching
{
    /// <summary>Every camera beside his eyes: the picture on the phone, the stream page, the cameras of the house, the mirrors. In one frame there is one of them at most, and none of them pays for what nobody would see on it.</summary>
    public static class ExtraView
    {
        static int taken = -1; static Volume plain;
        /// <summary>Nobody has drawn one in this frame yet, and the frame itself is drawn. In frames that are left out (OnDemandRendering) nothing is sent to the graphics card: what is drawn beside the eyes would pile up until the next picture, hundreds of mirrors in one go.</summary>
        public static bool Free => taken != Time.frameCount && OnDemandRendering.willCurrentFrameRender;
        /// <summary>This frame is mine. False: somebody was quicker, the picture waits for the next one.</summary>
        public static bool Take() { if (!Free) return false; taken = Time.frameCount; return true; }
        /// <summary>
        /// Shade in corners and mirrored floors come from the look of his eyes and draw everything that is in view a second time, for depth and normals. This camera has a look of its own that leaves both out.
        /// The beams in the air want the depth of the picture: it is copied from what has been drawn, which draws nothing again.
        /// </summary>
        public static void Plain(Camera cam)
        {
            cam.allowMSAA = false; var d = NoFloorMirror(cam); d.renderShadows = false; d.renderPostProcessing = false; d.antialiasing = AntialiasingMode.None; d.requiresColorOption = CameraOverrideOption.Off; d.requiresDepthOption = CameraOverrideOption.On;
        }
        /// <summary>
        /// For every camera that draws without the finishing touches (post-processing): it draws straight into its target, and the mirrored floors need a picture in between. With both the render pipeline throws in every frame and this camera stays black.
        /// </summary>
        public static UniversalAdditionalCameraData NoFloorMirror(Camera cam)
        {
            const int layer = 17; /* nobody else has a look there */ if (!plain)
            {
                var g = new GameObject("Plain look") { layer = layer }; if (Application.isPlaying) Object.DontDestroyOnLoad(g); plain = g.AddComponent<Volume>(); plain.isGlobal = true; plain.priority = 100f; var p = ScriptableObject.CreateInstance<VolumeProfile>(); p.name = "Plain look"; p.hideFlags = HideFlags.DontSave;
                p.Add<ScreenSpaceReflectionVolumeSettings>(true).mode.Override(ScreenSpaceReflectionVolumeSettings.ReflectionMode.Disabled); p.Add<ScreenSpaceAmbientOcclusionVolumeOverride>(true).intensity = 0f; plain.sharedProfile = p;
            }
            var d = cam.GetUniversalAdditionalCameraData(); d.volumeLayerMask = 1 << layer; return d;
        }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Reset() { taken = -1; plain = null; }
    }

    /// <summary>When a live picture is due. A cheap phone films about fourteen times a second, whatever the machine around it manages, and never twice in a row: the frame between belongs to his eyes or to another camera.</summary>
    public sealed class LiveRate
    {
        float age = 99f; int rest;
        public void Restart() { age = 99f; rest = 0; }
        /// <summary>One frame has passed. Is a new picture due? It stays due until Done.</summary>
        public bool Due(float dt, float rate) { age += dt; if (rest > 0) { rest--; return false; } return rate > 0f && age >= 1f / rate; }
        /** carries what was too late over, so that the average stays the rate */ public void Done(float rate) { age = Mathf.Min(age - 1f / rate, .5f / rate); rest = 1; }
    }
}
