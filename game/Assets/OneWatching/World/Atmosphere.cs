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
            public float Exposure, Contrast, Saturation, Temperature, Tint, Bloom, Vignette, Grain; public Color Filter, Shadow, High, Sky, Ground; public float Heads, Steep; public TonemappingMode Tone;
            public static Grade Lerp(in Grade a, in Grade b, float t) => new() { Exposure = Mathf.Lerp(a.Exposure, b.Exposure, t), Contrast = Mathf.Lerp(a.Contrast, b.Contrast, t), Saturation = Mathf.Lerp(a.Saturation, b.Saturation, t), Temperature = Mathf.Lerp(a.Temperature, b.Temperature, t), Tint = Mathf.Lerp(a.Tint, b.Tint, t), Bloom = Mathf.Lerp(a.Bloom, b.Bloom, t), Vignette = Mathf.Lerp(a.Vignette, b.Vignette, t), Grain = Mathf.Lerp(a.Grain, b.Grain, t), Filter = Color.Lerp(a.Filter, b.Filter, t), Shadow = Color.Lerp(a.Shadow, b.Shadow, t), High = Color.Lerp(a.High, b.High, t), Sky = Color.Lerp(a.Sky, b.Sky, t), Ground = Color.Lerp(a.Ground, b.Ground, t), Heads = Mathf.Lerp(a.Heads, b.Heads, t), Steep = Mathf.Lerp(a.Steep, b.Steep, t), Tone = t > .5f ? b.Tone : a.Tone };
            /// <summary>The numbers of a state of lighting.json.</summary>
            public static Grade From(LightPlan.State s) => new() { Exposure = s.Exposure, Contrast = s.Contrast, Saturation = s.Saturation, Temperature = s.Temperature, Tint = s.TintShift, Bloom = s.Bloom, Vignette = s.Vignette, Grain = s.Grain, Filter = s.Filter, Shadow = s.Shadows, High = s.Highlights, Sky = WorldManifest.Linear(s.Sky) * s.Level, Ground = WorldManifest.Linear(s.Ground) * s.Level, Heads = s.Heads, Steep = s.Steep, Tone = System.Enum.TryParse(s.Tone, out TonemappingMode m) ? m : TonemappingMode.ACES };
        }
        static Color C(float r, float g, float b) => new(r, g, b);
        public static Grade Of(LightPreset p) => p switch
        {
            LightPreset.Open => new Grade { Steep = 1, Tone = TonemappingMode.ACES, Exposure = .1f, Contrast = 6, Saturation = 4, Temperature = 4, Bloom = .1f, Vignette = .16f, Grain = .1f, Filter = Color.white, Shadow = C(.48f, .5f, .52f), High = C(.52f, .5f, .47f) },
            LightPreset.ClosedNight => new Grade { Steep = 1.2f, Tone = TonemappingMode.ACES, Exposure = .3f, Contrast = 8, Saturation = -6, Temperature = -2, Bloom = .2f, Vignette = .26f, Grain = .16f, Filter = Color.white, Shadow = C(.49f, .5f, .515f), High = C(.52f, .5f, .48f), Sky = C(.004f, .0043f, .005f), Ground = C(.002f, .002f, .002f) },
            LightPreset.Blackout => new Grade { Steep = 1.2f, Tone = TonemappingMode.ACES, Exposure = .4f, Contrast = 8, Saturation = -10, Temperature = -2, Bloom = .2f, Vignette = .3f, Grain = .2f, Filter = Color.white, Shadow = C(.49f, .5f, .515f), High = C(.51f, .5f, .49f), Sky = C(.003f, .0033f, .004f), Ground = C(.0015f, .0015f, .0015f) },
            LightPreset.Generator => new Grade { Steep = 1.2f, Tone = TonemappingMode.ACES, Exposure = .3f, Contrast = 8, Saturation = -8, Bloom = .2f, Vignette = .27f, Grain = .18f, Filter = Color.white, Shadow = C(.49f, .5f, .51f), High = C(.52f, .5f, .47f), Sky = C(.004f, .004f, .004f), Ground = C(.002f, .002f, .002f) },
            LightPreset.Flashback1996 => new Grade { Steep = 1, Tone = TonemappingMode.ACES, Exposure = .2f, Contrast = -4, Saturation = 8, Temperature = 12, Tint = 3, Bloom = .24f, Vignette = .3f, Grain = .4f, Filter = C(1, .97f, .92f), Shadow = C(.53f, .49f, .47f), High = C(.55f, .51f, .43f) },
            _ => new Grade { Steep = 1, Tone = TonemappingMode.ACES, Exposure = .3f, Contrast = -6, Saturation = 6, Temperature = 16, Bloom = .28f, Vignette = .1f, Grain = .06f, Filter = C(1, .98f, .95f), Shadow = C(.54f, .5f, .47f), High = C(.56f, .51f, .43f) },
        };

        readonly Volume volume; readonly VolumeProfile profile; readonly Tonemapping tone; readonly Bloom bloom; readonly ColorAdjustments color; readonly WhiteBalance white; readonly SplitToning split; readonly Vignette vignette; readonly FilmGrain grain; readonly ChromaticAberration fringe; readonly LensDistortion lens; readonly MotionBlur blur;
        Grade from = Of(LightPreset.Open), to = Of(LightPreset.Open); LightPresets.Air airFrom = LightPresets.AirOf(LightPreset.Open), airTo = LightPresets.AirOf(LightPreset.Open), air; float t = 1, dur; float sanity = 100, panic, rec; Color sky, ground; readonly Material dust; readonly Renderer dustR; readonly List<(Renderer r, bool sun, float strength)> shafts = new(); float dustAmount = -1; readonly LightDirector lamps; LightPreset preset = LightPreset.Open; readonly ScreenSpaceReflectionVolumeSettings mirror; float kind = 1; readonly MallScene mall; public readonly Heaven Heaven; static readonly int FillSky = Shader.PropertyToID("_OwFillSky"), FillGround = Shader.PropertyToID("_OwFillGround"), Night = Shader.PropertyToID("_OwNight");

        public Atmosphere(Transform root, MallScene m)
        {
            mall = m; lamps = new LightDirector(root, m); Heaven = new Heaven(root, m);
            var g = new GameObject("Grade"); g.transform.SetParent(root, false); volume = g.AddComponent<Volume>(); volume.isGlobal = true; volume.priority = 10; profile = ScriptableObject.CreateInstance<VolumeProfile>(); profile.name = "World grade"; volume.profile = profile; T Add<T>() where T : VolumeComponent => profile.Add<T>(true);
            tone = Add<Tonemapping>(); tone.mode.Override(TonemappingMode.ACES); bloom = Add<Bloom>(); bloom.threshold.Override(1.15f); bloom.scatter.Override(.62f); bloom.clamp.Override(4f); /* a screw that mirrors a lamp is no lamp: one dot of it was a white ball over the work. It has to stand here, this volume lies over the one of the settings */ color = Add<ColorAdjustments>(); white = Add<WhiteBalance>(); split = Add<SplitToning>(); vignette = Add<Vignette>(); vignette.smoothness.Override(.5f); vignette.color.Override(C(.01f, .01f, .015f)); grain = Add<FilmGrain>(); grain.type.Override(FilmGrainLookup.Medium1); grain.response.Override(.75f); fringe = Add<ChromaticAberration>(); fringe.intensity.Override(0); lens = Add<LensDistortion>(); lens.intensity.Override(0); blur = Add<MotionBlur>(); blur.intensity.Override(0); blur.quality.Override(MotionBlurQuality.Low);
            // Eyes and film see no colours in the dark: what is nearly black is grey, whatever colour it has by day.
            var dark = Add<ColorCurves>(); dark.lumVsSat.Override(new TextureCurve(new[] { new Keyframe(0, .08f, 0, 14), new Keyframe(.006f, .2f, 14, 14), new Keyframe(.03f, .44f, 3, 3), new Keyframe(.09f, .5f, 0, 0), new Keyframe(1, .5f, 0, 0) }, .5f, false, new Vector2(0, 1)));
            // The waxed floor: what stands on it and what burns over it, from the picture of the frame before.
            mirror = Add<ScreenSpaceReflectionVolumeSettings>(); mirror.mode.Override(ScreenSpaceReflectionVolumeSettings.ReflectionMode.OpaquesOnly); mirror.resolution.Override(ScreenSpaceReflectionVolumeSettings.Resolution.Half); mirror.minimumSmoothness.Override(.42f); mirror.smoothnessFadeStart.Override(.60f); mirror.screenEdgeFadeDistance.Override(.12f); mirror.maxRayLength.Override(26); mirror.rayLengthFade.Override(8); mirror.maxRaySteps.Override(96); mirror.objectThickness.Override(.12f); mirror.clampReflectedColor.Override(true); mirror.maxColorValue.Override(6);
            dust = new Material(Sh.Get("OneWatching/Dust", "OneWatchingDust")) { name = "dust" }; var d = new GameObject("Dust"); d.transform.SetParent(root, false); d.AddComponent<MeshFilter>().sharedMesh = DustMesh(900); dustR = d.AddComponent<MeshRenderer>(); dustR.sharedMaterial = dust; dustR.shadowCastingMode = ShadowCastingMode.Off; dustR.lightProbeUsage = LightProbeUsage.Off; dustR.reflectionProbeUsage = ReflectionProbeUsage.Off;
            // Moonlight through the skylight, and the evening through the main doors.
            int f = m.Rooms.Index("concourse_f"), e = m.Rooms.Index("entrance"); var moon = C(.86f, .92f, 1); if (!lamps.Works) for (int i = -1; i <= 1; i++) shafts.Add((LightKit.Shaft("moon " + i, root, new Vector3(i * 5.6f, 9.6f, .8f), new Vector3(.09f, -1, -.05f), 9.7f, 1.6f, 2.5f, moon, .2f, 1, f, false), false, .2f)); if (!lamps.Works) shafts.Add((LightKit.Shaft("evening", root, new Vector3(0, 2.6f, -23.8f), new Vector3(.1f, -.33f, 1), 8.5f, 1.4f, 2.2f, C(1, .74f, .46f), .2f, 1, e, false), true, .2f));
            static RoomMask Bit(int i) => RoomMask.Bit(i); foreach (var s in shafts) m.Shared.Add((s.r, s.sun ? Bit(e) | Bit(m.StreetZone) : Bit(f) | Bit(m.Rooms.Index("concourse_g")) | Bit(m.Rooms.Index("chapel"))));
            var again = new GameObject("Light plan").AddComponent<PlanReader>(); again.transform.SetParent(root, false); again.Act = Read; Ev.BeatStarted += OnBeat; Ev.RunStarted += OnRun; lamps.Go(preset); Aim(0); from = to; airFrom = airTo; Claim(); air = airTo; Apply(0);
        }
        /// <summary>Render settings belong to the active scene, so they are taken again after every scene load.</summary>
        public void Claim() { RenderSettings.fog = true; RenderSettings.fogMode = FogMode.ExponentialSquared; RenderSettings.ambientMode = AmbientMode.Trilight; RenderSettings.ambientIntensity = 1; RenderSettings.defaultReflectionMode = DefaultReflectionMode.Custom; RenderSettings.reflectionIntensity = 0; }
        static Mesh DustMesh(int n)
        {
            var P = new Vector3[n * 4]; var U = new Vector2[n * 4]; var T = new int[n * 6]; var r = new System.Random(77); for (int i = 0; i < n; i++) { var s = new Vector3((float)r.NextDouble(), (float)r.NextDouble(), (float)r.NextDouble()); for (int k = 0; k < 4; k++) { P[i * 4 + k] = s; U[i * 4 + k] = new Vector2(k is 0 or 3 ? -1 : 1, k < 2 ? -1 : 1); } int a = i * 4, t = i * 6; T[t] = a; T[t + 1] = a + 2; T[t + 2] = a + 1; T[t + 3] = a; T[t + 4] = a + 3; T[t + 5] = a + 2; }
            return new Mesh { name = "dust", vertices = P, uv = U, triangles = T, bounds = new Bounds(Vector3.zero, Vector3.one * 2000) };
        }
        public void Go(LightPreset p, float seconds) { preset = p; lamps.Go(p); Aim(seconds); }
        // A beat changes the air slowly, and behind the black at once.
        /// <summary>A lamp of lighting.json for a scene to dim or put out; null when the plan has none.</summary>
        /** lights that are not in the plan and burn now */ public int Taken { set => lamps.Taken = value; } public ILamp Ask(string id) => id == Heaven.Id ? Heaven.Scene : lamps.Ask(id); public void Tie(Lamp l) => lamps.Tie(l);
        /// <summary>The light of another beat of the plan, in the middle of a scene.</summary>
        public void As(string id) => OnBeat(id);
        void OnBeat(string id) { float ev = lamps.Beat?.Ev ?? 0; lamps.Free(); Heaven.Free(); if (lamps.Go(id) | !Mathf.Approximately(ev, lamps.Beat?.Ev ?? 0)) Aim(G.Player?.Transform == null || G.Game == null || G.Game.Busy ? 0 : 2.5f); } void OnRun() { lamps.Free(); Heaven.Free(); if (lamps.Go((string)null)) Aim(0); }
        public void Read() { lamps.Read(); lamps.Go(preset); Aim(0); from = to; airFrom = airTo; }
        void Aim(float seconds)
        {
            float k = Blend; from = Grade.Lerp(from, to, k); airFrom = air; var s = lamps.State; if (s == null) { to = Of(preset); airTo = LightPresets.AirOf(preset); } else { to = Grade.From(s); if (lamps.Beat != null && lamps.Beat.State == s.Id) to.Exposure += lamps.Beat.Ev; airTo = new LightPresets.Air { Fog = s.Fog, Density = s.Density, Moon = s.Moon, Sun = s.Sun }; bloom.threshold.Override(s.Threshold); bloom.scatter.Override(s.Scatter); } t = 0; dur = Mathf.Max(0, seconds); Heaven.Aim(s, preset, seconds);
        }
        static Color Most(Color a, Color b) => new(Mathf.Max(a.r, b.r), Mathf.Max(a.g, b.g), Mathf.Max(a.b, b.b));
        float Blend => dur <= 0 ? 1 : Mathf.SmoothStep(0, 1, t / dur);
        /// <summary>Picture and air for the camera that is looking. zone = where it stands.</summary>
        public void Tick(float dt, int zone, LightRig rig, in LightPresets.ZoneLook look, bool service, bool inBedroom)
        {
            t += dt; float k = Blend; Heaven.Tick(dt); air = new LightPresets.Air { Fog = Color.Lerp(airFrom.Fog, airTo.Fog, k), Density = Mathf.Lerp(airFrom.Density, airTo.Density, k), Moon = Mathf.Lerp(airFrom.Moon, airTo.Moon, k), Sun = Mathf.Lerp(airFrom.Sun, airTo.Sun, k) };
            float a = dt <= 0 || dur <= 0 && t < .5f ? 1 : 1 - Mathf.Exp(-dt * 3f); sky = Color.Lerp(sky, look.Sky, a); ground = Color.Lerp(ground, look.Ground, a); var cam = G.Player?.Cam; if (!cam || !cam.isActiveAndEnabled) cam = Camera.main; lamps.Tick(dt, rig, cam);
            float want = 1; if (lamps.State != null && zone >= 0 && zone < mall.Rooms.Count && LightPlan.Current != null && LightPlan.Current.Zones.TryGetValue(mall.Rooms[zone].Id, out var z) && z.Kind != null) lamps.State.Kinds.TryGetValue(z.Kind, out want); kind = Mathf.Lerp(kind, want, a); var now = Grade.Lerp(from, to, k); if (inBedroom) kind = 0; rig.Heads = lamps.State == null ? 1 : now.Heads;
            Shader.SetGlobalVector(FillSky, (Vector4)now.Sky * kind); Shader.SetGlobalVector(FillGround, (Vector4)now.Ground * kind); Shader.SetGlobalVector(Night, new Vector4(now.Heads, now.Steep <= 0 ? 1 : now.Steep, 0, 0)); var near = cam ? lamps.Around(cam.transform.position) : Color.black; near *= .5f / (.5f + near.maxColorComponent); var up = Most(Most(sky, now.Sky * kind), near * .5f); var low = Most(Most(ground, now.Ground * kind), near); /* people and things in the hand get the same trace of light as the walls. These three are read as colours of a screen, ours are amounts of light: handed over as they are, he stood in a quarter of the light by day and a tenth at night */ RenderSettings.ambientSkyColor = up.gamma; RenderSettings.ambientEquatorColor = ((up + low) * .5f).gamma; RenderSettings.ambientGroundColor = low.gamma;
            RenderSettings.fogColor = inBedroom ? C(.02f, .018f, .02f) : air.Fog; RenderSettings.fogDensity = inBedroom ? .002f : air.Density * (service ? 1.5f : 1f); if (zone >= 0) dust.SetFloat(Sh.ZoneId, zone); Apply(dt);
        }
        void Apply(float dt)
        {
            var set = G.Settings; var g = Grade.Lerp(from, to, Blend); float S(string key, float d) => set?.Get(key, d) ?? d; float ease = 1 - Mathf.Exp(-dt * 2.5f); sanity = Mathf.Lerp(sanity, G.Game?.Sanity ?? 100, ease); panic = Mathf.Lerp(panic, G.Game?.Panic ?? 0, ease);
            // Until the camera is lost, the picture belongs to a camera: flatter, noisier, a little bent.
            bool filmed = G.Player != null && G.Player.View != ViewMode.First; rec = Mathf.MoveTowards(rec, filmed ? 1 : 0, dt <= 0 ? 1 : dt * 4); float low = Mathf.InverseLerp(38, 8, sanity), fear = Mathf.InverseLerp(35, 100, panic);
            color.postExposure.Override(g.Exposure + Mathf.Log(Mathf.Clamp(S(Cfg.Brightness, 1), .4f, 2), 2) * .9f); color.contrast.Override(g.Contrast - rec * 7); color.saturation.Override(g.Saturation - rec * 6 - low * 24); color.colorFilter.Override(g.Filter); white.temperature.Override(g.Temperature); white.tint.Override(g.Tint + rec * 2); split.shadows.Override(g.Shadow); split.highlights.Override(g.High); split.balance.Override(-10); tone.mode.Override(g.Tone); mirror.reflectionStrength.Override(S(Cfg.Reflections, 1) > .5f ? 1 : 0); mirror.mode.Override(S(Cfg.Reflections, 1) > .5f ? ScreenSpaceReflectionVolumeSettings.ReflectionMode.OpaquesOnly : ScreenSpaceReflectionVolumeSettings.ReflectionMode.Disabled);
            bloom.intensity.Override(S(Cfg.Bloom, 1) > .5f ? g.Bloom : 0); vignette.intensity.Override(Mathf.Clamp(g.Vignette + fear * .14f + low * .06f - rec * .05f, 0, .5f)); grain.intensity.Override(Mathf.Clamp01((g.Grain + rec * .16f + low * .12f) * S(Cfg.Grain, 1)));
            bool calm = S(Cfg.ReduceFlicker, 0) > .5f; fringe.intensity.Override(calm ? 0 : low * .32f); float breathe = calm ? 0 : Mathf.Sin(Time.time * .7f) * low * .05f; lens.intensity.Override(rec * -.07f - low * .08f + breathe); lens.scale.Override(1 + rec * .02f + low * .03f); blur.intensity.Override(S(Cfg.MotionBlur, 0) > .5f ? .22f : 0);
            float da = S(Cfg.Dust, .6f); if (!Mathf.Approximately(da, dustAmount)) { dustAmount = da; dustR.enabled = da > .01f; dust.SetFloat(Sh.Strength, .5f + da * .7f); } foreach (var (r, sun, s) in shafts) { float p = (sun ? air.Sun : air.Moon) * s * Mathf.Lerp(.4f, 1, da); r.sharedMaterial.SetFloat(Sh.Strength, p); bool on = p > .003f; if (r.enabled != on) r.enabled = on; }
        }
        public void Dispose() { Ev.BeatStarted -= OnBeat; Ev.RunStarted -= OnRun; lamps.Dispose(); Heaven.Dispose(); if (profile) Object.Destroy(profile); if (dust) Object.Destroy(dust); foreach (var s in shafts) if (s.r) Object.Destroy(s.r.sharedMaterial); }
    }
    /// <summary>The picture tool asks for lighting.json again without a restart.</summary>
    sealed class PlanReader : MonoBehaviour { public System.Action Act; void ReadAgain() { LightPlan.Forget(); Act?.Invoke(); } }
}
