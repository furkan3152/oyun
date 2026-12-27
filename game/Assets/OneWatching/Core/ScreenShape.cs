// The shape of the picture. It is always wide: a window that is not gets black bars above and below, never a narrow picture. And the shape of the phone in it, because two modules hold that phone: the interface draws it, the player's hand carries it.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UIElements;
namespace OneWatching
{
    /// <summary>Keeps every camera and every panel that goes to the screen inside a picture of at least 16:10. Wider screens are filled to the edge: the view gets wider, the interface keeps its size.</summary>
    [ServiceProvider(-1000), DefaultExecutionOrder(-1000)]
    public sealed class ScreenShape : MonoBehaviour
    {
        /// <summary>Everything narrower gets bars.</summary>
        public const float Narrowest = 16f / 10f; /** the interface is laid out for a picture this high */ public const float Reference = 1080f;

        // ---- numbers, without a screen
        /// <summary>Height of one bar in pixels. A difference of less than two pixels in all is a rounded resolution, not a narrow window.</summary>
        public static int Bar(int width, int height) { if (width <= 0 || height <= 0) return 0; float over = height - width / Narrowest; return over < 2f ? 0 : Mathf.FloorToInt(over / 2f); }
        /// <summary>The part of the window the cameras draw into, 0..1.</summary>
        public static Rect View(int width, int height) { int bar = Bar(width, height); return bar == 0 ? new Rect(0f, 0f, 1f, 1f) : new Rect(0f, bar / (float)height, 1f, 1f - 2f * bar / height); }
        /// <summary>Width of the picture in reference pixels: 1728 at 16:10 and in everything narrower, 1920 at 16:9, 2520 at 21:9.</summary>
        public static float WidthInReference(int width, int height) => width <= 0 || height <= 0 ? 1920f : Reference * width / (height - 2 * Bar(width, height));
        /// <summary>The bar in reference pixels, for the panels.</summary>
        public static float BarInReference(int width, int height) { int bar = Bar(width, height); return bar == 0 ? 0f : bar * WidthInReference(width, height) / width; }

        // ---- cameras and panels
        /// <summary>The picture inside the window right now, 0..1.</summary>
        public static Rect Now { get; private set; } = new(0f, 0f, 1f, 1f);
        int w, h; bool touched; float next; Camera black; static Camera[] cams = new Camera[8]; static readonly Rect full = new(0f, 0f, 1f, 1f);
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetStatics() => Now = full;
        void Update()
        {
            if (Screen.width != w || Screen.height != h) { w = Screen.width; h = Screen.height; Now = View(w, h); next = 0f; } bool bars = Bar(w, h) > 0; if (!bars && !touched) return;
            Cameras(); if (Time.unscaledTime < next && bars) return; next = Time.unscaledTime + .5f; Panels(bars); touched = bars;
        }
        void Cameras()
        {
            int n = Camera.allCamerasCount; if (n > cams.Length) cams = new Camera[n * 2]; n = Camera.GetAllCameras(cams); for (int i = 0; i < n; i++) { var c = cams[i]; if (c != black && c.targetTexture == null && c.rect != Now) c.rect = Now; }
            bool want = Now != full; if (want && black == null)
            {
                // nobody else clears what lies outside the picture
                var g = new GameObject("Bars"); g.transform.SetParent(transform, false); black = g.AddComponent<Camera>(); black.depth = -100f; black.cullingMask = 0; black.clearFlags = CameraClearFlags.SolidColor; black.backgroundColor = Color.black; black.allowHDR = false; black.allowMSAA = false; var d = black.GetUniversalAdditionalCameraData(); d.renderShadows = false; d.renderPostProcessing = false; d.requiresColorOption = CameraOverrideOption.Off; d.requiresDepthOption = CameraOverrideOption.Off;
            }
            if (black != null && black.enabled != want) black.enabled = want;
        }
        /// <summary>By height as always; by width in a narrow window, so that the picture between the bars is 1080 high again. The root moves in, and nothing that slides out of the picture lies on the bars.</summary>
        void Panels(bool bars)
        {
            float bar = BarInReference(w, h); foreach (var doc in FindObjectsByType<UIDocument>())
            {
                var ps = doc.panelSettings; var root = doc.rootVisualElement; if (ps == null || root == null || ps.targetTexture != null || ps.scaleMode != PanelScaleMode.ScaleWithScreenSize) continue;
                float match = bars ? 0f : 1f; var size = bars ? new Vector2Int(Mathf.RoundToInt(Reference * Narrowest), (int)Reference) : new Vector2Int(1920, (int)Reference); if (ps.match != match) ps.match = match; if (ps.referenceResolution != size) ps.referenceResolution = size;
                var s = root.style; if (!bars) { s.position = StyleKeyword.Null; s.left = s.right = s.top = s.bottom = StyleKeyword.Null; s.overflow = StyleKeyword.Null; continue; } s.position = Position.Absolute; s.left = s.right = 0f; s.top = s.bottom = bar; s.overflow = Overflow.Hidden;
            }
        }
    }

    /// <summary>Danny's phone, held sideways, low in the picture and left of the middle, in reference pixels (the picture is 1080 high). ow_ui.uss has the same numbers in its phone part.</summary>
    public static class PhoneFrame
    {
        /// <summary>It never takes more of the height than this, whatever the hand does.</summary>
        public const float MaxShare = .46f;
        /// <summary>The case, the glass in it (19.5 : 9) and the part of the glass that is lit.</summary>
        public const float CaseW = 1036f, CaseH = 495f, GlassW = 997f, GlassH = 460f, LitW = 985f, LitH = 448f;
        /// <summary>So far the case hangs below the picture. The glass does not.</summary>
        public const float Under = 10f; /** the turn it has in a quiet hand, in degrees */ public const float Tilt = .5f; /** the most the spring may lift it above its place */ public const float Lift = 3f;
        /// <summary>How far it is moved down: put away, looking out of the pocket, half out because somebody rings.</summary>
        public const float Away = 560f, Peeking = 322f, Ringing = 150f;
        /// <summary>Length of the real thing, for the hand and the model.</summary>
        public const float Metres = .158f;
        const float fromMiddle = 890f, margin = 48f;
        /// <summary>Left edge of the case. On a very wide screen it stays near the middle, where he looks.</summary>
        public static float Left(float pictureWidth) => Mathf.Max(margin, pictureWidth / 2f - fromMiddle);
        public static float Right(float pictureWidth) => Left(pictureWidth) + CaseW;
        /// <summary>Highest point of the case above the lower edge of the picture, moved down by "down" and turned by "degrees".</summary>
        public static float Top(float down = 0f, float degrees = Tilt) { float a = Mathf.Abs(degrees) * Mathf.Deg2Rad; return -Under - down + CaseH * Mathf.Cos(a) + CaseW / 2f * Mathf.Sin(a); }
        /// <summary>Large text makes the letters larger, not the phone: the page is laid out for less room and drawn bigger.</summary>
        public static float Text(float interfaceSize) => Mathf.Clamp(interfaceSize, .9f, 1.3f);

        // ---- the same phone in front of the camera
        /// <summary>How far from the eye the real phone is as large as the drawn one.</summary>
        public static float Depth(float verticalFov) => Metres * ScreenShape.Reference / (CaseW * 2f * Mathf.Tan(verticalFov * .5f * Mathf.Deg2Rad));
        /// <summary>A point of the case in camera space at this depth. along: 0 the end in his left hand, 1 the other end; up: 0 the lower edge, 1 the upper.</summary>
        public static Vector3 InCamera(float verticalFov, float aspect, float depth, float along, float up)
        {
            float k = 2f * depth * Mathf.Tan(verticalFov * .5f * Mathf.Deg2Rad) / ScreenShape.Reference, width = ScreenShape.Reference * aspect; return new Vector3((Left(width) + along * CaseW - width / 2f) * k, (-Under + up * CaseH - ScreenShape.Reference / 2f) * k, depth);
        }
    }
}
