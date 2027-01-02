using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;
namespace OneWatching
{
    /// <summary>
    /// Band, gloves, plaster and stitch on the two who play together: on the hands each sees himself, on his body in a mirror, and on the friend. It reads the state of the night, which is the same on both machines, and nobody has to call anything.
    /// A scene that puts one of them before a camera as a figure of its own says so with Dress.
    /// </summary>
    [DefaultExecutionOrder(161)]
    public sealed class PairWear : MonoBehaviour
    {
        /** Player/Phys.cs */ const int PlayerLayer = 9, OtherEyes = 17; const string Partner = "coop_partner", BandProp = "band_collab";
        /** it sits round the end of the cuff, where he sees it himself; the band is made 53 mm up the sleeve, and both sleeves are fuller than the wrist it was made on */ const float Short = .6f, Out = .018f + .053f * Short, Aside = .009f; static readonly Vector3 Wide = new(1.16f, Short, 1.24f);
        sealed class Worn
        {
            public Transform Root; public int Who; public bool Own, Fp; string state; bool right, banded; GameObject band; Renderer[] bandSkins; SkinnedMeshRenderer arm; readonly Dictionary<Material, Material> was = new(); float again; readonly List<SkinnedMeshRenderer> skins = new();
            public void Look(string look, bool on, bool onRight)
            {
                if (Debug.isDebugBuild && (look != state || on != banded || onRight != right)) Debug.Log($"WORN {(Who == 0 ? "danny" : "zoe")}, {(Own ? Fp ? "own hands" : "own body" : "seen by the friend")}: '{look}', band {(!on ? "not yet" : onRight ? "right" : "left")}");
                again -= Poll; if (look != state || again <= 0f) { state = look; again = 2f; Paint(); } if (on != banded || onRight != right || on && !band) { banded = on; right = onRight; Tie(); }
                if (band && Own && !Fp) Layer(G.Player is { View: ViewMode.First } ? OtherEyes : PlayerLayer); // his own sleeves are not in his picture, the mirrors have a whole him
            }
            /// <summary>Every skin of his in the pictures of this state. A copy is made once; the clean one comes back when it is asked for.</summary>
            void Paint()
            {
                if (!Root) return; Root.GetComponentsInChildren(true, skins); foreach (var r in skins)
                {
                    var ms = r.sharedMaterials; bool changed = false; for (int i = 0; i < ms.Length; i++)
                    {
                        var m = ms[i]; if (!m) continue; if (was.TryGetValue(m, out var clean)) m = clean; if (!m || !m.HasProperty("_BaseMap")) continue; var want = m; var skin = m.GetTexture("_BaseMap"); string n = skin ? PairSkin.Picture(skin.name, state) : null; if (n != null && Made(m, n) is { } made) { want = made; was[made] = m; }
                        if (want != ms[i]) { ms[i] = want; changed = true; }
                    }
                    if (changed) r.sharedMaterials = ms;
                }
            }
            void Tie()
            {
                if (band) Object.Destroy(band); band = null; if (!banded || !Root || AssetCatalog.Get<GameObject>(BandProp) is not { } src) return; string side = right ? "Right" : "Left"; arm = null; int low = -1, hand = -1, idx = -1, rng = -1; Transform[] bones = null;
                foreach (var r in Root.GetComponentsInChildren<SkinnedMeshRenderer>(true)) { if (!r.sharedMesh) continue; bones = r.bones; int Joint(string n) => Array.FindIndex(bones, b => b && b.name == side + n); low = Joint("LowerArm"); hand = Joint("Hand"); idx = Joint("IndexProximal"); rng = Joint("RingProximal"); if (low >= 0 && hand >= 0 && idx >= 0 && rng >= 0) { arm = r; break; } } if (!arm) return;
                var bind = arm.sharedMesh.bindposes; if (bind.Length <= Mathf.Max(Mathf.Max(low, hand), Mathf.Max(idx, rng))) { arm = null; return; } Vector3 P(int b) => bind[b].inverse.MultiplyPoint3x4(Vector3.zero); // measured where the sleeve was sewn on, whatever the arm does now
                Vector3 wrist = P(hand), along = (wrist - P(low)).normalized, thumb = Vector3.ProjectOnPlane(P(idx) - P(rng), along).normalized; var bone = bones[low]; band = Object.Instantiate(src, bone, false); band.name = BandProp; foreach (var c in band.GetComponentsInChildren<Collider>()) Object.Destroy(c);
                band.transform.localPosition = bind[low].MultiplyPoint3x4(wrist + along * Out + thumb * Aside); band.transform.localRotation = Quaternion.LookRotation(bind[low].MultiplyVector(thumb), bind[low].MultiplyVector(along)); var k = bone.lossyScale; band.transform.localScale = new Vector3(Wide.x / Mathf.Max(1e-4f, k.x), Wide.y / Mathf.Max(1e-4f, k.y), Wide.z / Mathf.Max(1e-4f, k.z));
                bandSkins = band.GetComponentsInChildren<Renderer>(); foreach (var r in bandSkins) if (Fp) r.shadowCastingMode = ShadowCastingMode.Off; Layer(arm.gameObject.layer);
            }
            void Layer(int layer) { if (band.layer == layer) return; foreach (var t in band.GetComponentsInChildren<Transform>()) t.gameObject.layer = layer; }
            /// <summary>It is there when the sleeve under it is there.</summary>
            public void Follow() { if (!band) return; bool seen = arm && arm.enabled && !arm.forceRenderingOff && arm.gameObject.activeInHierarchy; foreach (var r in bandSkins) if (r && r.enabled != seen) r.enabled = seen; }
            public void Drop() { state = ""; if (Root) Paint(); if (band) Object.Destroy(band); band = null; }
        }

        const float Poll = .3f; static PairWear me; static readonly bool[] bare = new bool[2]; readonly List<Worn> worn = new(4); float next;
        static readonly Dictionary<(Material, string), Material> made = new();
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Reset() { me = null; made.Clear(); bare[0] = bare[1] = false; }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)] static void Begin() { if (me) return; var g = new GameObject("PairWear"); DontDestroyOnLoad(g); me = g.AddComponent<PairWear>(); }
        void OnEnable() { Ev.MenuEntered += Forget; Ev.RunStarted += Forget; } void OnDisable() { Ev.MenuEntered -= Forget; Ev.RunStarted -= Forget; } void OnDestroy() { Forget(); if (me == this) me = null; }
        void Forget() { foreach (var w in worn) w.Drop(); worn.Clear(); foreach (var m in made.Values) if (m) Destroy(m); made.Clear(); bare[0] = bare[1] = false; next = 0f; }
        /// <summary>The skin in another picture; null when this build has none: then his hands stay clean.</summary>
        static Material Made(Material clean, string picture)
        {
            if (made.TryGetValue((clean, picture), out var m) && m) return m; var c = AssetCatalog.Has<Texture2D>(picture) ? AssetCatalog.Get<Texture2D>(picture) : null; if (!c) return null; m = new Material(clean) { name = picture }; m.SetTexture("_BaseMap", c); string b = picture.Substring(0, picture.LastIndexOf('_'));
            if (AssetCatalog.Has<Texture2D>(b + "_N")) m.SetTexture("_BumpMap", AssetCatalog.Get<Texture2D>(b + "_N")); if (AssetCatalog.Has<Texture2D>(b + "_MOS") && AssetCatalog.Get<Texture2D>(b + "_MOS") is { } mos) { m.SetTexture("_MetallicGlossMap", mos); m.SetTexture("_OcclusionMap", mos); } return made[(clean, picture)] = m;
        }

        /// <summary>A figure of a scene that is one of the two.</summary>
        public static void Dress(Transform body, int who) { if (me && body && who is 0 or 1) { me.On(body, who, false, false); me.next = 0f; } }
        /// <summary>He pulls the gloves off. Only in the car, when it is over.</summary>
        public static void GlovesOff(int who) { if (who is not (0 or 1)) return; bare[who] = true; if (me) me.next = 0f; }
        /// <summary>Does he wear any?</summary>
        public static bool Gloved(int who) => who is 0 or 1 && G.Coop?.State is { } s && (s.Marked[who] & Marks.Gloves) != 0 && !bare[who];
        void On(Transform root, int who, bool own, bool fp) { if (!root) return; foreach (var w in worn) if (w.Root == root) return; worn.Add(new Worn { Root = root, Who = who, Own = own, Fp = fp }); }
        void Update()
        {
            if (Time.unscaledTime < next) return; next = Time.unscaledTime + Poll; var s = G.Coop?.State; var p = G.Player; if (s == null || G.Game == null || G.Game.InMenu || G.Game.Mode != GameMode.Coop || p == null || !p.Transform) { if (worn.Count > 0) Forget(); return; }
            int mine = (int)Side.Role; On(p.Cam ? p.Cam.transform.Find("Arms") : null, mine, true, true); On(p.Transform.Find("Body"), mine, true, false); var friend = G.Enemies?.Character(Partner); On(friend?.Transform ? friend.Transform : null, 1 - mine, false, false); string beat = G.Story?.CurrentBeat; bool tape = G.World is { Era: Era.Y1996 };
            for (int i = worn.Count - 1; i >= 0; i--)
            {
                var w = worn[i]; if (!w.Root || w.Own && w.Who != mine) { w.Drop(); worn.RemoveAt(i); continue; } var m = tape ? Marks.None : s.Marked[w.Who]; bool cut = !tape && s.Cut[w.Who]; int wrist = s.Num(w.Who == 0 ? PairSkin.WristD : PairSkin.WristZ);
                w.Look(w.Fp ? PairSkin.Hands(m, cut, beat, bare[w.Who]) : PairSkin.Body(m, cut, beat, bare[w.Who]), !tape && PairSkin.Banded(beat, wrist), PairSkin.OnTheRight(w.Who, wrist, m));
            }
        }
        void LateUpdate() { foreach (var w in worn) w.Follow(); }
    }
}
