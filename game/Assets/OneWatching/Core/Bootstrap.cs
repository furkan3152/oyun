using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace OneWatching
{
    /// <summary>Creates every [ServiceProvider] before the first scene loads, whatever scene is open. Order: data, then services by Order, then GameState.Boot.</summary>
    public sealed class Bootstrap : MonoBehaviour
    {
        public static GameObject Root { get; private set; }
        /// <summary>PlayMode tests set this in their own SubsystemRegistration hook to build only what they need with Run.</summary>
        public static bool Manual;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            Root = null; G.Game = null; G.World = null; G.Player = null; G.Enemies = null; G.Audio = null; G.UI = null; G.Story = null; G.Net = null; G.Minigames = null; G.Modes = null; G.Things = null; G.Settings = null; G.Layout = null; G.Lines = null;
        }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Auto() { if (!Manual) Run(); }

        public static void Run(Func<Type, bool> only = null)
        {
            if (Root) return;
            Root = new GameObject("OneWatching"); DontDestroyOnLoad(Root); Root.SetActive(true);
            G.Layout = Load("layout.json", () => Layout.Load(GameState.Args.Str("layout"))); G.Lines = Load("lines", () => LineDb.Load());
            if (G.Lines != null && G.Lines.Count == 0) Debug.LogWarning("Bootstrap: no lines in StreamingAssets/lines; see OneWatching/Check Lines.");
            foreach (var t in Providers(only))
            {
                var go = new GameObject(t.Name); go.transform.SetParent(Root.transform, false);
                // one broken service must not take the others down; the game degrades and the log says why
                try { go.AddComponent(t); } catch (Exception x) { Debug.LogException(x); }
            }
            Root.AddComponent<Bootstrap>();
        }
        static T Load<T>(string what, Func<T> f) where T : class { try { return f(); } catch (Exception x) { Debug.LogError($"Bootstrap: cannot load {what}: {x.Message}"); return null; } }

        /// <summary>Services in creation order. Same order on every machine: Order, then name.</summary>
        public static List<Type> Providers(Func<Type, bool> only = null)
        {
            var found = new List<(int order, Type type)>();
            foreach (var a in AppDomain.CurrentDomain.GetAssemblies())
            {
                if (!a.GetName().Name.StartsWith("OneWatching", StringComparison.Ordinal)) continue;
                Type[] types; try { types = a.GetTypes(); } catch (ReflectionTypeLoadException x) { types = Array.FindAll(x.Types, t => t != null); }
                foreach (var t in types)
                {
                    var p = t.GetCustomAttribute<ServiceProviderAttribute>(false); if (p == null || t.IsAbstract || (only != null && !only(t))) continue;
                    if (!typeof(MonoBehaviour).IsAssignableFrom(t)) { Debug.LogError($"Bootstrap: [ServiceProvider] {t.Name} is not a MonoBehaviour"); continue; }
                    found.Add((p.Order, t));
                }
            }
            found.Sort((x, y) => x.order != y.order ? x.order.CompareTo(y.order) : string.CompareOrdinal(x.type.FullName, y.type.FullName));
            return found.ConvertAll(f => f.type);
        }

        System.Collections.IEnumerator Start()
        {
            yield return null; // every service has had its Start
            if (G.Game is GameState g) g.Boot(); Destroy(this);
        }
    }
}
