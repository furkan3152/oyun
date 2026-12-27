// The thing in his hands when the game runs on a phone or a tablet: it stays awake while he plays, lies on its side, shakes, and knows how it is turned.
using System;
using UnityEngine;
using UnityEngine.InputSystem;
namespace OneWatching
{
    [ServiceProvider(-880), DefaultExecutionOrder(-880)]
    public sealed class HandDevice : MonoBehaviour
    {
        static bool turning; bool awake;
        /// <summary>How fast it is being turned, radians a second in the axes of the screen. Null: there is no such sensor, or the player has not asked for it.</summary>
        public static Vector3? Spin => turning && UnityEngine.InputSystem.Gyroscope.current is { enabled: true } g ? g.angularVelocity.ReadValue() : null;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetStatics() => turning = false;

        void Awake()
        {
            if (!Application.isMobilePlatform) return;
            Screen.autorotateToPortrait = Screen.autorotateToPortraitUpsideDown = false; Screen.autorotateToLandscapeLeft = Screen.autorotateToLandscapeRight = true; Screen.orientation = ScreenOrientation.AutoRotation; Application.backButtonLeavesApp = false; // back is Esc: it asks first
        }
        void OnDestroy() { Turn(false); if (awake) Screen.sleepTimeout = SleepTimeout.SystemSetting; }
        void Update()
        {
            bool play = G.Game is { InMenu: false, Paused: false }; Turn(play && GameInput.UsingTouch && G.Settings != null && G.Settings.On(Cfg.TouchGyro)); if (!Application.isMobilePlatform || play == awake) return;
            awake = play; Screen.sleepTimeout = play ? SleepTimeout.NeverSleep : SleepTimeout.SystemSetting; // whoever hides and holds his breath touches nothing for a long time
        }
        static void Turn(bool on) { var g = UnityEngine.InputSystem.Gyroscope.current; if (g == null) { turning = false; return; } if (on == turning) return; turning = on; if (on) InputSystem.EnableDevice(g); else InputSystem.DisableDevice(g); }
        /// <summary>A call has taken the sound; now it is his again.</summary>
        void OnApplicationPause(bool gone) { if (gone || !Application.isMobilePlatform) return; if (!AudioSettings.Mobile.audioOutputStarted) AudioSettings.Mobile.StartAudioOutput(); }
    }

    /// <summary>The short shake of a phone. The gamepad has its own; this one only answers fingers.</summary>
    public static class Buzz
    {
        static float until, strong;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetStatics() { until = strong = 0f; }
        /// <summary>What a small motor makes of it. It needs a moment to start at all, and the simplest ones know only one strength: there a weak shake is a shorter one, and the faintest is left out.</summary>
        public static (int ms, int strength) Plan(float amount, float seconds, bool knowsStrength)
        {
            amount = Mathf.Clamp01(amount); if (amount < .02f || seconds <= 0f) return (0, 0); float felt = Mathf.Sqrt(amount), ms = Mathf.Clamp(seconds * 1000f, 18f, 400f);
            if (knowsStrength) return (Mathf.RoundToInt(ms), Mathf.Clamp(Mathf.RoundToInt(felt * 255f), 1, 255)); return amount < .08f ? (0, 0) : (Mathf.RoundToInt(Mathf.Clamp(ms * felt, 12f, 400f)), 255);
        }
        public static void Do(float amount, float seconds)
        {
            if (!GameInput.UsingTouch) return; amount *= G.Settings?.Get(Cfg.TouchVibration, .8f) ?? .8f; float now = Time.unscaledTime; if (amount < .02f || now < until && amount <= strong) return; strong = amount; until = now + seconds; Shake(amount, seconds);
        }
#if UNITY_ANDROID && !UNITY_EDITOR
        static AndroidJavaObject motor; static AndroidJavaClass effect; static bool asked, knows;
        static void Shake(float amount, float seconds)
        {
            try
            {
                if (!asked)
                {
                    asked = true; using var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"); using var activity = player.GetStatic<AndroidJavaObject>("currentActivity"); var m = activity.Call<AndroidJavaObject>("getSystemService", "vibrator");
                    if (m != null && m.Call<bool>("hasVibrator")) { knows = m.Call<bool>("hasAmplitudeControl"); effect = new AndroidJavaClass("android.os.VibrationEffect"); motor = m; }
                }
                if (motor == null) return; var (ms, strength) = Plan(amount, seconds, knows); if (ms <= 0) return; using var one = effect.CallStatic<AndroidJavaObject>("createOneShot", (long)ms, strength); motor.Call("vibrate", one);
            }
            catch (Exception x) { motor = null; Debug.LogWarning("Buzz: the phone does not shake: " + x.Message); }
        }
        /// <summary>Never called. The build looks for this one call and only then asks the system for the right to shake.</summary>
        [UnityEngine.Scripting.Preserve] static void Permission() => UnityEngine.Handheld.Vibrate();
#else
        static void Shake(float amount, float seconds) { }
#endif
    }

    /// <summary>What the buttons on the glass are called, in a prompt and beside their picture.</summary>
    public static class TouchWords
    {
        public static string Of(GameAction a) { string id = "touch_" + a.ToString().ToLowerInvariant(); return G.Lines != null && G.Lines.Has(id) ? G.Lines.Get(id).Text : Plain(a); }
        public static string Plain(GameAction a) => a switch { GameAction.Move => "Left thumb", GameAction.Look => "Right thumb", GameAction.Run => "Push further", GameAction.Interact => "Use", GameAction.Flashlight => "Light", GameAction.Pose => "Freeze", GameAction.HoldBreath => "Hold breath", GameAction.Talk => "Sign", GameAction.Peek => "Lean", GameAction.LookBack => "Look back", GameAction.Skip => "Forward", _ => a.ToString() };
    }
}
