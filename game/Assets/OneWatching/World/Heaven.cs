using System.Collections.Generic;
using UnityEngine;
namespace OneWatching.World
{
    /// <summary>The sky, and the land that lies under it at night. It stands behind everything out of doors and is drawn only while the forecourt, the roof or the glass roof can be seen; the shader lets it through the front doors and the glass roof and nowhere else, so a gap in a wall stays black. Gives no light itself: what falls from it on the ground goes into the light of these two zones.</summary>
    sealed class Heaven : System.IDisposable
    {
        /// <summary>The name under which a scene reaches it: World.Lamp("sky").Intensity, 0 = as the state has it, 1 = what the state calls "later".</summary>
        public const string Id = "sky"; const float Radius = 60, Pace = .5f;
        static readonly int Top = Shader.PropertyToID("_OwSkyTop"), Edge = Shader.PropertyToID("_OwSkyEdge"), Town = Shader.PropertyToID("_OwSkyTown"), Rise = Shader.PropertyToID("_OwSkyRise"), At = Shader.PropertyToID("_OwSkyAt");
        readonly MallScene mall; readonly int roof; readonly GameObject dome; readonly Material look; readonly List<Renderer> land = new(); Skies from, to, later, now; float t = 1, dur, hour; bool day, known; public readonly Hand Scene = new();
        /// <summary>The hand of a scene on the clock of the sky.</summary>
        public sealed class Hand : ILamp { public string Id => Heaven.Id; public bool On { get; set; } = true; float k; public float Intensity { get => k; set => k = Mathf.Clamp01(value); } public Color Color { get; set; } = Color.white; public Vector3 Position { get; set; } public void Blink(float period, float onSeconds) { } }
        /// <summary>what it gives the open ground, from above and from below; true since the last frame something moved</summary>
        public Color Light => now.Light; public Color Back => now.Back; public bool Moved { get; private set; } = true; public Skies Now => now; public bool Outdoors(int zone) => zone == mall.StreetZone || zone == roof && roof >= 0;

        public Heaven(Transform root, MallScene m)
        {
            mall = m; roof = m.Rooms.Index("roof"); int hall = m.Rooms.Index("concourse_f"); RoomMask open = RoomMask.Bit(m.StreetZone), glass; if (roof >= 0) open |= RoomMask.Bit(roof); glass = open; if (hall >= 0) glass |= RoomMask.Bit(hall);
            var shader = Sh.Get("OneWatching/Sky", "OneWatchingSky"); known = shader && shader.name == "OneWatching/Sky";
            if (known) { look = new Material(shader) { name = "sky" }; dome = new GameObject("Sky") { layer = Lay.World }; dome.transform.SetParent(root, false); dome.AddComponent<MeshFilter>().sharedMesh = Ball(); var r = dome.AddComponent<MeshRenderer>(); r.sharedMaterial = look; Plain(r); m.Shared.Add((r, glass)); }
            var prefab = WorldBuilder.RoomModel(m, "night_view"); if (prefab)
            {
                // No lightmap: lamps die and the morning comes while one looks at it.
                var g = Object.Instantiate(prefab, root); g.name = "night_view"; if (m.Turn != 0) g.transform.rotation = Quaternion.Euler(0, m.Turn, 0) * g.transform.rotation; foreach (var c in g.GetComponentsInChildren<Collider>(true)) Object.Destroy(c); m.Bank.Dress(g, m.StreetZone, default, false);
                foreach (var r in g.GetComponentsInChildren<Renderer>(true)) { r.gameObject.layer = Lay.World; Plain(r); land.Add(r); m.Shared.Add((r, open)); }
            }
            Shader.SetGlobalVector(At, new Vector4(m.StreetZone, roof < 0 ? -9 : roof, known ? 1 : 0, 0)); from = to = later = now = Skies.Of(LightPreset.Open);
        }
        static void Plain(Renderer r) { r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.lightProbeUsage = UnityEngine.Rendering.LightProbeUsage.Off; r.reflectionProbeUsage = UnityEngine.Rendering.ReflectionProbeUsage.Off; r.motionVectorGenerationMode = MotionVectorGenerationMode.Camera; }
        /// <summary>A ball round the eye, seen from within. Its bounds are wide because the shader carries it to where the eye is.</summary>
        static Mesh Ball()
        {
            const int n = 32, m = 16; var P = new Vector3[(n + 1) * (m + 1)]; var T = new int[n * m * 6]; for (int j = 0; j <= m; j++) for (int i = 0; i <= n; i++) { float e = Mathf.PI * (j / (float)m - .5f), a = 2 * Mathf.PI * i / n; P[j * (n + 1) + i] = new Vector3(Mathf.Cos(e) * Mathf.Cos(a), Mathf.Sin(e), Mathf.Cos(e) * Mathf.Sin(a)) * Radius; }
            int t = 0; for (int j = 0; j < m; j++) for (int i = 0; i < n; i++) { int a = j * (n + 1) + i, b = a + n + 1; T[t++] = a; T[t++] = b; T[t++] = a + 1; T[t++] = a + 1; T[t++] = b; T[t++] = b + 1; } return new Mesh { name = "sky", vertices = P, triangles = T, bounds = new Bounds(Vector3.zero, Vector3.one * 4000) };
        }
        /// <summary>A new state of the night; it slides there as fast as the rest of the picture.</summary>
        public void Aim(LightPlan.State s, LightPreset p, float seconds)
        {
            from = Here(); hour = 0; to = s?.Dome ?? Skies.Of(p); later = s?.Later ?? to; t = 0; dur = Mathf.Max(0, seconds); day = p is LightPreset.Open or LightPreset.FakeMorning; Moved = true; foreach (var r in land) if (r) r.enabled = !day;
        }
        /// <summary>The next beat finds the sky as the plan has it.</summary>
        public void Free() { Scene.Intensity = 0; Scene.On = true; }
        float Slide => dur <= 0 ? 1 : Mathf.SmoothStep(0, 1, t / dur); Skies Here() => Skies.Lerp(Skies.Lerp(from, to, Slide), later, hour);
        public void Tick(float dt)
        {
            bool still = t >= dur && Mathf.Approximately(hour, Scene.Intensity); if (still && !Moved) return; t += dt; hour = dt <= 0 || dur <= 0 && t <= dt ? Scene.Intensity : Mathf.MoveTowards(hour, Scene.Intensity, dt * Pace); now = Here(); Moved = !still;
            Shader.SetGlobalVector(Top, V(now.Top, now.Cloud)); Shader.SetGlobalVector(Edge, V(now.Edge, now.Fall)); Shader.SetGlobalVector(Town, V(now.Town, now.Lamp)); Shader.SetGlobalVector(Rise, V(now.Rise, now.Haze));
        }
        static Vector4 V(Color c, float w) => new(c.r, c.g, c.b, w);
        public void Dispose() { if (look) Object.Destroy(look); if (dome) { var f = dome.GetComponent<MeshFilter>(); if (f) Object.Destroy(f.sharedMesh); Object.Destroy(dome); } Shader.SetGlobalVector(At, Vector4.zero); }
    }
}
