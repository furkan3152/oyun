// What a machine gets. Every number that differs between a cheap phone and a strong computer stands in this one table. No engine calls but constants, so all of it is tested without the engine.
using System;
using System.Collections.Generic;
namespace OneWatching
{
    public enum Tier { PhoneLow, PhoneHigh, PcLow, PcMiddle, PcHigh }

    /// <summary>One quality level. The three of the computer are the presets Low, Medium and High as they always were; a phone or tablet has the first two names with numbers of its own.</summary>
    public sealed class TierSpec
    {
        public Tier Tier; /** the preset in the settings */ public int Preset; public bool Phone; /** the asset in Assets/Settings it starts from */ public string Urp;
        // the picture
        /** lines the world is drawn with; the interface keeps those of the screen. 0: those of the screen */ public int Lines; public string Upscaler = "amd.fsr1"; /** what trouble may take away from the render scale at most */ public float LeastScale = .7f;
        // light
        /** lamps of the plan that are real lights at once */ public int Lamps = 999; /** of these, with a shadow. The torch in the hand comes on top */ public int ShadowLamps = 999; /** 0: as the shadow setting says */ public int ShadowMap; public float ShadowDistance;
        /** glowing glass and light thrown back that one point of a wall counts */ public int Lit = 48, Back = 14;
        // things
        /** how far small props are drawn: 1 = until they are 32 lines high in a picture of 1080 */ public float Sight = 1f; /** crowd, fur and the shadows of the crowd: 0 to 2 */ public int Crowd; /** the building is joined room by room around him, and characters and sound are read when they are needed */ public bool Lean;
        /** longest side of a texture on the disk of this machine, and what the settings halve from it */ public int TextureMax = 4096;
        // budgets
        public int Fps = 60; /** what the whole game may use, in MB; the machine has more */ public int Memory;
        /** the values of Tiers.Keys */ public float[] Values;
        public float Value(string key) { int i = Array.IndexOf(Tiers.Keys, key); return i < 0 ? throw new ArgumentException(key) : Values[i]; }
    }

    public static class Tiers
    {
        /// <summary>The only settings a quality level writes. Each of them is a cost. Everything else, above all what is in Untouchable, is the player's.</summary>
        public static readonly string[] Keys = { Cfg.RenderScale, Cfg.Shadows, Cfg.Ao, Cfg.Dust, Cfg.Aa, Cfg.Bloom, Cfg.Textures, Cfg.Reflections, Cfg.DynamicLights };
        /// <summary>What frightens, and what is needed to understand it. No quality level, no measurement and no heat may change one of these.</summary>
        public static readonly string[] Untouchable = { Cfg.Brightness, Cfg.Grain, Cfg.Captions, Cfg.Subtitles, Cfg.SubtitleSpeakers, Cfg.SubtitleSize, Cfg.VolMaster, Cfg.VolSfx, Cfg.VolVoice, Cfg.VolAmbience, Cfg.VolMusic, Cfg.ReduceFlicker, Cfg.ReduceSensitive, Cfg.BloodReduced, Cfg.Fov, Cfg.RhythmAssist };

        public static readonly TierSpec[] All =
        {
            //                                                                                                                                                                                                                                             scale shadow ao  dust  aa bloom tex refl moving
            new() { Tier = Tier.PhoneLow, Preset = 0, Phone = true, Urp = "Low", Lines = 576, Upscaler = "unity.bilinear", LeastScale = .8f, Lamps = 10, ShadowLamps = 1, ShadowMap = 1024, ShadowDistance = 12, Lit = 16, Back = 8, Sight = .6f, Crowd = 0, Lean = true, TextureMax = 1024, Fps = 30, Memory = 1500, Values = new[] { 1f, 0, 0, .2f, 1, 1, 1, 0, 2 } },
            new() { Tier = Tier.PhoneHigh, Preset = 1, Phone = true, Urp = "Low", Lines = 756, LeastScale = .75f, Lamps = 14, ShadowLamps = 2, ShadowMap = 2048, ShadowDistance = 18, Lit = 24, Back = 10, Sight = .75f, Crowd = 0, Lean = true, TextureMax = 1024, Fps = 30, Memory = 2400, Values = new[] { 1f, 1, 0, .5f, 1, 1, 2, 0, 3 } },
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
