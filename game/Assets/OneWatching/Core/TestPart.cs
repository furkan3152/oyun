// Only in packages for tests and in the Editor. A release is built without the word below: there the night is always whole.
#if UNITY_EDITOR || DEVELOPMENT_BUILD || OW_TEST
using UnityEngine;
namespace OneWatching
{
    /// <summary>A package for tests may hold only the first chapters (AssetCatalog.LastChapter, written by Editor/PhoneContent). When a later one begins, the picture goes black, the menu comes back and says so. The save stays: a whole package goes on from there.
    /// "-lastchapter 1" does the same in a development build that has everything.</summary>
    [ServiceProvider(70)]
    public sealed class TestPart : MonoBehaviour
    {
        const float Rest = 2f, Reading = 10f; int last; bool over; float at;
        /// <summary>Is this beat behind the end of what the package holds? Endings, the epilogue and the scenes for two are.</summary>
        public static bool Beyond(string beat, int last) { if (last <= 0 || string.IsNullOrEmpty(beat)) return false; int c = Beats.Chapter(beat); return c < 0 || c > last; }
        void Awake() { last = (int)GameState.Args.Num("lastchapter", AssetCatalog.LastChapter); if (last <= 0) { enabled = false; return; } Ev.BeatStarted += OnBeat; Ev.MenuEntered += OnMenu; }
        void OnDestroy() { Ev.BeatStarted -= OnBeat; Ev.MenuEntered -= OnMenu; }
        void OnBeat(string beat) { if (over || !Beyond(beat, last) || G.Game == null) return; over = true; Debug.Log($"TestPart: {beat} is not in this package"); _ = G.UI?.Fade(1f, 0f, destroyCancellationToken); G.Game.QuitToMenu(); }
        void OnMenu() => at = over ? Time.unscaledTime + Rest : 0f;
        void Update()
        {
            if (!over || at <= 0f || Time.unscaledTime < at) return; over = false; at = 0f;
            G.UI?.Toast($"This test package ends here. It holds the story up to the end of chapter {last}. What was played is saved.", Reading);
        }
    }
}
#endif
