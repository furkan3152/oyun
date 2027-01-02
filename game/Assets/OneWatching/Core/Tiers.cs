// What a machine gets. Every number that differs between a cheap phone and a strong computer stands in this one table. No engine calls but constants, so all of it is tested without the engine.
using System;
using System.Collections.Generic;
namespace OneWatching
{
    public enum Tier { PhoneLow, PhoneHigh, PcLow, PcMiddle, PcHigh }

    /// <summary>What one frame may hold on the weakest phone of a level. A place above it needs a lighter version of its things; tools/dev/phone_budget.py counts every place against these numbers.</summary>
    public sealed class FrameLimits
    {
        /** points the world is drawn with */ public int Pixels; /** how often each of them is painted: once by the wall behind everything, the rest by what overlaps, glass, haze and glow */ public float Layers;
        /** draws of the picture, without those of the shadows */ public int Draws; /** triangles sent for the picture, those that turn their back included */ public int Triangles; /** the same for the shadow maps of one frame */ public int ShadowTriangles;
        /** pictures of everything that is in view, in the size this level loads them */ public int TextureMB; public int Lamps, ShadowLamps;
    }
    /// <summary>The graphics unit the level "phone low" is made for: Mali-G52 MC2 in a Helio G88 (mediatek.com/products/smartphones-2/mediatek-helio-g88). Two cores, each two fragments, two texels and 32 or 48 operations in a cycle (Arm, Mali GPU datasheet 102849).
    /// The clock is the "Max GPU frequency" of the same page of the maker, 1 GHz. A warm phone does not keep it.</summary>
    public static class WeakestGpu
    {
        public const int Cores = 2; public const float Mhz = 1000f; /** left after half an hour in a warm hand: assumed, only the phone can say it */ public const float Warm = .7f; /** no frame keeps the cores busy all the time (Arm, GPU Best Practices 101897, "fragment budget") */ public const float Busy = .8f;
        /** cycles for one time a point is painted, on the average of a room: counted in the compiled plain shaders, with two lamps, the light thrown back by the floor, two and a half opaque layers for each thin one. A wall alone needs 36 to 39, a small prop 31, a shell of fur 44, glazed porcelain 86. Within a third; only the phone can say it */ public const float Need = 30f;
        /** cycles of all cores in one frame */ public static float Frame(int fps, float warm = Warm) => Cores * Mhz * 1e6f * warm * Busy / fps;
        // What is paid before the first wall is painted, in cycles for a point: assumed from the number of samples each pass takes.
        const float Grade = 3f, Smooth = 4f, Enlarge = 1.5f, Shine = .6f; /** a corner of a triangle: placed, sorted into tiles, lit */ const float Corner = 6f;
        public static float Fixed(FrameLimits l, int screenPixels) => l.Pixels * (Grade + Smooth + Shine) + screenPixels * Enlarge + (l.Triangles + l.ShadowTriangles) * .7f * Corner;
        /// <summary>Cycles that are left for each time a point is painted.</summary>
        public static float PerFragment(FrameLimits l, int fps, int screenPixels, float warm = Warm) => (Frame(fps, warm) - Fixed(l, screenPixels)) / (l.Pixels * l.Layers);
        /// <summary>Triangles for a picture of so many points: ten points or more for each that is seen, and half of all turn their back (Arm, 101897 and the counter guide of the G52).</summary>
        public static int TrianglesFor(int pixels, float opaque = 1.3f) => (int)(pixels * opaque / 10f * 2f);
    }

    /// <summary>One quality level. The three of the computer are the presets Low, Medium and High as they always were; a phone or tablet has the first two names with numbers of its own.</summary>
    public sealed class TierSpec
    {
        public Tier Tier; /** the preset in the settings */ public int Preset; public bool Phone; /** the asset in Assets/Settings it starts from */ public string Urp;
        // the picture
        /** lines the world is drawn with; the interface keeps those of the screen. 0: those of the screen */ public int Lines; public string Upscaler = "amd.fsr1"; /** what trouble may take away from the render scale at most */ public float LeastScale = .7f;
        // light
        /** lamps of the plan that are real lights at once */ public int Lamps = 999; /** of these, with a shadow. The torch in the hand comes on top */ public int ShadowLamps = 999; /** 0: as the shadow setting says */ public int ShadowMap; public float ShadowDistance;
        /** glowing glass and light thrown back that one point of a wall counts */ public int Lit = 48, Back = 14;
        // the live picture on the phone in his hand and on its stream page
        /** pictures a second */ public float LiveRate = 14f; /** lines of it */ public int LiveLines = 220; /** metres it sees */ public float LiveFar = 40f;
        // things
        /** how far small props are drawn: 1 = until they are 32 lines high in a picture of 1080 */ public float Sight = 1f; /** crowd, fur and the shadows of the crowd: 0 to 2. Read on a phone; a computer takes the preset of the graphics, which is the same number */ public int Crowd; /** the building is joined room by room around him, and characters and sound are read when they are needed */ public bool Lean; /** the plain version of the shaders of the building: see OwLit.hlsl */ public bool Plain;
        /** longest side a texture has in the package for this machine, before the setting for textures halves it. Written down for whoever plans memory, and held by TierTests: the import rules decide, no code reads it */ public int TextureMax = 4096;
        // budgets
        /** what one frame may hold; null on a computer */ public FrameLimits Most; public int Fps = 60; /** what the whole game may use, in MB; the machine has more */ public int Memory;
        /** the values of Tiers.Keys */ public float[] Values;
        public float Value(string key) { int i = Array.IndexOf(Tiers.Keys, key); return i < 0 ? throw new ArgumentException(key) : Values[i]; }
    }

    public static class Tiers
    {
        /// <summary>The only settings a quality level writes. Each of them is a cost. Everything else, above all what is in Untouchable, is the player's.</summary>
        public static readonly string[] Keys = { Cfg.RenderScale, Cfg.Shadows, Cfg.Ao, Cfg.Dust, Cfg.Aa, Cfg.Bloom, Cfg.Textures, Cfg.Reflections, Cfg.DynamicLights };
        /// <summary>What frightens, and what is needed to understand it. No quality level, no measurement and no heat may change one of these.</summary>
        public static readonly string[] Untouchable = { Cfg.Brightness, Cfg.Grain, Cfg.Captions, Cfg.Subtitles, Cfg.SubtitleSpeakers, Cfg.SubtitleSize, Cfg.SubtitleTime, Cfg.VolMaster, Cfg.VolSfx, Cfg.VolVoice, Cfg.VolAmbience, Cfg.VolMusic, Cfg.ReduceFlicker, Cfg.ReduceSensitive, Cfg.BloodReduced, Cfg.Fov, Cfg.RhythmAssist };

        public static readonly TierSpec[] All =
        {
            //                                                                                                                                                                                                                                             scale shadow ao  dust  aa bloom tex refl moving
            new() { Tier = Tier.PhoneLow, Preset = 0, Phone = true, Urp = "Low", Lines = 576, Upscaler = "unity.bilinear", LeastScale = .7f, Lamps = 10, ShadowLamps = 1, ShadowMap = 1024, ShadowDistance = 12, Lit = 16, Back = 8, Sight = .6f, Crowd = 0, Lean = true, Plain = true, LiveRate = 8f, LiveLines = 146, LiveFar = 28f, TextureMax = 1024, Fps = 30, Memory = 1500, Most = new FrameLimits { Pixels = 756000, Layers = 1.6f, Draws = 450, Triangles = 200000, ShadowTriangles = 60000, TextureMB = 120, Lamps = 10, ShadowLamps = 1 }, Values = new[] { 1f, 0, 0, .2f, 1, 1, 1, 0, 2 } },
            new() { Tier = Tier.PhoneHigh, Preset = 1, Phone = true, Urp = "Low", Lines = 756, LeastScale = .75f, Lamps = 14, ShadowLamps = 2, ShadowMap = 2048, ShadowDistance = 18, Lit = 24, Back = 10, Sight = .75f, Crowd = 0, Lean = true, LiveRate = 10f, LiveLines = 184, LiveFar = 32f, TextureMax = 1024, Fps = 30, Memory = 2400, Values = new[] { 1f, 1, 0, .5f, 1, 1, 2, 0, 3 } },
            new() { Tier = Tier.PcLow, Preset = 0, Urp = "Low", Crowd = 0, Memory = 4000, Values = new[] { .75f, 0, 0, .25f, 1, 1, 1, 0, 3 } },
            new() { Tier = Tier.PcMiddle, Preset = 1, Urp = "Medium", Crowd = 1, Memory = 6000, Values = new[] { 1f, 1, 1, .6f, 1, 1, 2, 1, 4 } },
            new() { Tier = Tier.PcHigh, Preset = 2, Urp = "High", Crowd = 2, Memory = 7000, Values = new[] { 1f, 2, 1, 1, 2, 1, 2, 2, 6 } },
        };

        /// <summary>This machine is a phone or a tablet. Set before anything else starts.</summary>
        public static bool Phone;
        static TierSpec now; public static TierSpec Now { get => now ??= Of(Phone, 1); set => now = value; }
        /// <summary>What long trouble or heat takes from the render scale right now, 1 = nothing. Written by MachineService, applied by the settings.</summary>
        public static float Ease = 1f;
        public static int Presets(bool phone) => phone ? 2 : 3;
        public static TierSpec Of(Tier t) => All[(int)t];
        /// <param name="preset">-1, the player's own mixture, counts as the middle one; on a phone as the better one</param>
        public static TierSpec Of(bool phone, int preset) { int want = preset < 0 ? 1 : Math.Min(preset, Presets(phone) - 1); foreach (var s in All) if (s.Phone == phone && s.Preset == want) return s; return All[(int)Tier.PcMiddle]; }

        /// <summary>First start: which preset fits. ram is what the system reports, which is a few hundred MB less than the box says.</summary>
        public static int Guess(bool phone, string gpu, int vram, int ram, int cores)
        {
            if (!phone) return ram > 0 && ram < 6500 ? 0 : SettingsStore.Guess(gpu, vram, cores);
            return ram >= 5300 && cores >= 6 && Strong(gpu) ? 1 : 0;
        }
        /// <summary>Is this the graphics unit of a phone that can afford the better level? Unknown ones are weak: the measurement can still raise them.</summary>
        public static bool Strong(string gpu)
        {
            gpu = (gpu ?? "").ToLowerInvariant(); int n = Number(gpu);
            if (gpu.Contains("adreno")) return n is >= 640 and < 700 or >= 725; if (gpu.Contains("immortalis")) return true; if (gpu.Contains("mali")) return n is >= 76 and < 100 or >= 610; if (gpu.Contains("xclipse")) return n >= 920; return gpu.Contains("apple");
        }
        static int Number(string s) { int n = 0; bool any = false; foreach (char c in s) { if (c is >= '0' and <= '9') { n = n * 10 + c - '0'; any = true; if (n > 99999) return 0; } else if (any) return n; } return n; }
        /// <summary>May the measurement raise this machine by one level? Speed alone is not enough: the better level needs the memory for it too.</summary>
        public static bool MayRise(bool phone, int preset, int vram, int ram) => phone ? preset == 0 && ram >= 5300 : preset == 0 && vram >= 2600 && ram >= 7000;
        /// <summary>Null when the game can run here, otherwise why not. A phone below 4 GB kills the game in the middle of the night, and without Vulkan nothing can be drawn at all.</summary>
        public static string Unfit(bool phone, bool vulkan, int ram) => !phone ? null : !vulkan ? "no Vulkan" : ram > 0 && ram < 3400 ? "less than 4 GB of memory" : null;
        /// <summary>Of the lines of this screen, how much the world is drawn with.</summary>
        public static float Scale(TierSpec t, float setting, int screenLines) => Math.Max(.35f, setting * (t.Lines > 0 && screenLines > t.Lines ? (float)t.Lines / screenLines : 1f) * Math.Max(Ease, t.LeastScale));
    }
}
