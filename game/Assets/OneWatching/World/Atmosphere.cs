using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
namespace OneWatching.World
{
    /// <summary>Air and picture: fog, ambient, dust, shafts, and the grade. The grade is one volume whose numbers slide between looks.</summary>
    sealed class Atmosphere
    {
        public struct Grade
        {
            public float Exposure, Contrast, Saturation, Temperature, Tint, Bloom, Vignette, Grain; public Color Filter, Shadow, High;
            public static Grade Lerp(in Grade a, in Grade b, float t) => new() { Exposure = Mathf.Lerp(a.Exposure, b.Exposure, t), Contrast = Mathf.Lerp(a.Contrast, b.Contrast, t), Saturation = Mathf.Lerp(a.Saturation, b.Saturation, t), Temperature = Mathf.Lerp(a.Temperature, b.Temperature, t), Tint = Mathf.Lerp(a.Tint, b.Tint, t), Bloom = Mathf.Lerp(a.Bloom, b.Bloom, t), Vignette = Mathf.Lerp(a.Vignette, b.Vignette, t), Grain = Mathf.Lerp(a.Grain, b.Grain, t), Filter = Color.Lerp(a.Filter, b.Filter, t), Shadow = Color.Lerp(a.Shadow, b.Shadow, t), High = Color.Lerp(a.High, b.High, t) };
        }
        static Color C(float r, float g, float b) => new(r, g, b);
        public static Grade Of(LightPreset p) => p switch
        {
            LightPreset.Open => new Grade { Exposure = .1f, Contrast = 6, Saturation = 4, Temperature = 4, Bloom = .1f, Vignette = .16f, Grain = .1f, Filter = Color.white, Shadow = C(.48f, .5f, .52f), High = C(.52f, .5f, .47f) },
            LightPreset.ClosedNight => new Grade { Exposure = .15f, Contrast = 12, Saturation = -4, Temperature = -9, Bloom = .16f, Vignette = .24f, Grain = .18f, Filter = Color.white, Shadow = C(.44f, .49f, .58f), High = C(.54f, .5f, .45f) },
            LightPreset.Blackout => new Grade { Exposure = .2f, Contrast = 14, Saturation = -14, Temperature = -7, Bloom = .12f, Vignette = .28f, Grain = .24f, Filter = Color.white, Shadow = C(.46f, .49f, .55f), High = C(.51f, .5f, .48f) },
            LightPreset.Generator => new Grade { Exposure = .1f, Contrast = 12, Saturation = -10, Temperature = 2, Tint = -6, Bloom = .14f, Vignette = .25f, Grain = .2f, Filter = Color.white, Shadow = C(.46f, .51f, .49f), High = C(.52f, .52f, .45f) },
            LightPreset.Flashback1996 => new Grade { Exposure = .2f, Contrast = -4, Saturation = 8, Temperature = 12, Tint = 3, Bloom = .24f, Vignette = .3f, Grain = .4f, Filter = C(1, .97f, .92f), Shadow = C(.53f, .49f, .47f), High = C(.55f, .51f, .43f) },
            _ => new Grade { Exposure = .3f, Contrast = -6, Saturation = 6, Temperature = 16, Bloom = .28f, Vignette = .1f, Grain = .06f, Filter = C(1, .98f, .95f), Shadow = C(.54f, .5f, .47f), High = C(.56f, .51f, .43f) },
        };

        readonly Volume volume; readonly VolumeProfile profile; readonly Tonemapping tone; readonly Bloom bloom; readonly ColorAdjustments color; readonly WhiteBalance white; readonly SplitToning split; readonly Vignette vignette; readonly FilmGrain grain; readonly ChromaticAberration fringe; readonly LensDistortion lens; readonly MotionBlur blur;
        Grade from = Of(LightPreset.Open), to = Of(LightPreset.Open); LightPresets.Air airFrom = LightPresets.AirOf(LightPreset.Open), airTo = LightPresets.AirOf(LightPreset.Open), air; float t = 1, dur; float sanity = 100, panic, rec; Color sky, ground; readonly Material dust; readonly Renderer dustR; readonly List<(Renderer r, bool sun, float strength)> shafts = new(); float dustAmount = -1;

        public Atmosphere(Transform root, MallScene m)
        {
            var g = new GameObject("Grade"); g.transform.SetParent(root, false); volume = g.AddComponent<Volume>(); volume.isGlobal = true; volume.priority = 10; profile = ScriptableObject.CreateInstance<VolumeProfile>(); profile.name = "World grade"; volume.profile = profile; T Add<T>() where T : VolumeComponent => profile.Add<T>(true);
            tone = Add<Tonemapping>(); tone.mode.Override(TonemappingMode.Neutral); bloom = Add<Bloom>(); bloom.threshold.Override(1.15f); bloom.scatter.Override(.62f); color = Add<ColorAdjustments>(); white = Add<WhiteBalance>(); split = Add<SplitToning>(); vignette = Add<Vignette>(); vignette.smoothness.Override(.5f); vignette.color.Override(C(.01f, .01f, .015f)); grain = Add<FilmGrain>(); grain.type.Override(FilmGrainLookup.Medium1); grain.response.Override(.75f); fringe = Add<ChromaticAberration>(); fringe.intensity.Override(0); lens = Add<LensDistortion>(); lens.intensity.Override(0); blur = Add<MotionBlur>(); blur.intensity.Override(0); blur.quality.Override(MotionBlurQuality.Low);
            dust = new Material(Sh.Get("OneWatching/Dust", "OneWatchingDust")) { name = "dust" }; var d = new GameObject("Dust"); d.transform.SetParent(root, false); d.AddComponent<MeshFilter>().sharedMesh = DustMesh(900); dustR = d.AddComponent<MeshRenderer>(); dustR.sharedMaterial = dust; dustR.shadowCastingMode = ShadowCastingMode.Off; dustR.lightProbeUsage = LightProbeUsage.Off; dustR.reflectionProbeUsage = ReflectionProbeUsage.Off;
            // Moonlight through the skylight, and the evening through the main doors.
            int f = m.Rooms.Index("concourse_f"), e = m.Rooms.Index("entrance"); var moon = C(.52f, .66f, 1); for (int i = -1; i <= 1; i++) shafts.Add((LightKit.Shaft("moon " + i, root, new Vector3(i * 5.6f, 9.6f, .8f), new Vector3(.09f, -1, -.05f), 9.7f, 1.6f, 2.5f, moon, .2f, 1, f), false, .2f)); shafts.Add((LightKit.Shaft("evening", root, new Vector3(0, 2.6f, -23.8f), new Vector3(.1f, -.33f, 1), 8.5f, 1.4f, 2.2f, C(1, .74f, .46f), .2f, 1, e), true, .2f));
            static RoomMask Bit(int i) => RoomMask.Bit(i); foreach (var s in shafts) m.Shared.Add((s.r, s.sun ? Bit(e) | Bit(m.StreetZone) : Bit(f) | Bit(m.Rooms.Index("concourse_g")) | Bit(m.Rooms.Index("chapel"))));
Claim(); air = airTo; Apply(0);
        }
        /// <summary>Render settings belong to the active scene, so they are taken again after every scene load.</summary>
        public void Claim() { RenderSettings.fog = true; RenderSettings.fogMode = FogMode.ExponentialSquared; RenderSettings.ambientMode = AmbientMode.Trilight; RenderSettings.defaultReflectionMode = DefaultReflectionMode.Custom; RenderSettings.reflectionIntensity = 0; }
        static Mesh DustMesh(int n)
        {
            var P = new Vector3[n * 4]; var U = new Vector2[n * 4]; var T = new int[n * 6]; var r = new System.Random(77); for (int i = 0; i < n; i++) { var s = new Vector3((float)r.NextDouble(), (float)r.NextDouble(), (float)r.NextDouble()); for (int k = 0; k < 4; k++) { P[i * 4 + k] = s; U[i * 4 + k] = new Vector2(k is 0 or 3 ? -1 : 1, k < 2 ? -1 : 1); } int a = i * 4, t = i * 6; T[t] = a; T[t + 1] = a + 2; T[t + 2] = a + 1; T[t + 3] = a; T[t + 4] = a + 3; T[t + 5] = a + 2; }
            return new Mesh { name = "dust", vertices = P, uv = U, triangles = T, bounds = new Bounds(Vector3.zero, Vector3.one * 2000) };
        }
        public void Go(LightPreset p, float seconds) { float k = Blend; from = Grade.Lerp(from, to, k); airFrom = air; to = Of(p); airTo = LightPresets.AirOf(p); t = 0; dur = Mathf.Max(0, seconds); }
        float Blend => dur <= 0 ? 1 : Mathf.SmoothStep(0, 1, t / dur);
        /// <summary>Picture and air for the camera that is looking. zone = where it stands.</summary>
        public void Tick(float dt, int zone, LightRig rig, in LightPresets.ZoneLook look, bool service, bool inBedroom)
        {
            t += dt; float k = Blend; air = new LightPresets.Air { Fog = Color.Lerp(airFrom.Fog, airTo.Fog, k), Density = Mathf.Lerp(airFrom.Density, airTo.Density, k), Moon = Mathf.Lerp(airFrom.Moon, airTo.Moon, k), Sun = Mathf.Lerp(airFrom.Sun, airTo.Sun, k) };
            float a = 1 - Mathf.Exp(-dt * 3f); if (dt > 0) { sky = Color.Lerp(sky, look.Sky, a); ground = Color.Lerp(ground, look.Ground, a); } RenderSettings.ambientSkyColor = sky; RenderSettings.ambientEquatorColor = (sky + ground) * .5f; RenderSettings.ambientGroundColor = ground;
            RenderSettings.fogColor = inBedroom ? C(.02f, .018f, .02f) : air.Fog; RenderSettings.fogDensity = inBedroom ? .002f : air.Density * (service ? 1.5f : 1f); if (zone >= 0) dust.SetFloat(Sh.ZoneId, zone); Apply(dt);
        }
        void Apply(float dt)
        {
            var set = G.Settings; var g = Grade.Lerp(from, to, Blend); float S(string key, float d) => set?.Get(key, d) ?? d; float ease = 1 - Mathf.Exp(-dt * 2.5f); sanity = Mathf.Lerp(sanity, G.Game?.Sanity ?? 100, ease); panic = Mathf.Lerp(panic, G.Game?.Panic ?? 0, ease);
            // Until the camera is lost, the picture belongs to a camera: flatter, noisier, a little bent.
            bool filmed = G.Player != null && G.Player.View != ViewMode.First; rec = Mathf.MoveTowards(rec, filmed ? 1 : 0, dt <= 0 ? 1 : dt * 4); float low = Mathf.InverseLerp(38, 8, sanity), fear = Mathf.InverseLerp(35, 100, panic);
            color.postExposure.Override(g.Exposure + Mathf.Log(Mathf.Clamp(S(Cfg.Brightness, 1), .4f, 2), 2) * .9f); color.contrast.Override(g.Contrast - rec * 7); color.saturation.Override(g.Saturation - rec * 6 - low * 24); color.colorFilter.Override(g.Filter); white.temperature.Override(g.Temperature); white.tint.Override(g.Tint + rec * 2); split.shadows.Override(g.Shadow); split.highlights.Override(g.High); split.balance.Override(-10);
            bloom.intensity.Override(S(Cfg.Bloom, 1) > .5f ? g.Bloom : 0); vignette.intensity.Override(Mathf.Clamp(g.Vignette + fear * .14f + low * .06f - rec * .05f, 0, .5f)); grain.intensity.Override(Mathf.Clamp01((g.Grain + rec * .16f + low * .12f) * S(Cfg.Grain, 1)));
            bool calm = S(Cfg.ReduceFlicker, 0) > .5f; fringe.intensity.Override(calm ? 0 : low * .32f); float breathe = calm ? 0 : Mathf.Sin(Time.time * .7f) * low * .05f; lens.intensity.Override(rec * -.07f - low * .08f + breathe); lens.scale.Override(1 + rec * .02f + low * .03f); blur.intensity.Override(S(Cfg.MotionBlur, 0) > .5f ? .22f : 0);
            float da = S(Cfg.Dust, .6f); if (!Mathf.Approximately(da, dustAmount)) { dustAmount = da; dustR.enabled = da > .01f; dust.SetFloat(Sh.Strength, .5f + da * .7f); } foreach (var (r, sun, s) in shafts) { float p = (sun ? air.Sun : air.Moon) * s * Mathf.Lerp(.4f, 1, da); r.sharedMaterial.SetFloat(Sh.Strength, p); bool on = p > .003f; if (r.enabled != on) r.enabled = on; }
        }
        public void Dispose() { if (profile) Object.Destroy(profile); if (dust) Object.Destroy(dust); foreach (var s in shafts) if (s.r) Object.Destroy(s.r.sharedMaterial); }
    }
}
