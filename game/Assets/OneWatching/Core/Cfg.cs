using System.Collections.Generic;
namespace OneWatching
{
    /// <summary>Every setting key. Values are floats; switches are 0 or 1. Read with G.Settings.Get(Cfg.Fov, 0) or G.Settings.On(Cfg.ReduceFlicker): the default below wins over the caller's fallback.</summary>
    public static class Cfg
    {
        // audio, 0..1
        public const string VolMaster = "vol_master", VolMusic = "vol_music", VolSfx = "vol_sfx", VolVoice = "vol_voice", VolAmbience = "vol_ambience", VolUi = "vol_ui", VolPartner = "vol_partner";
        // camera and input
        public const string SensMouse = "sens_mouse", SensPad = "sens_pad", InvertY = "invert_y", InvertX = "invert_x", Fov = "fov", Shake = "shake", HeadBob = "head_bob";
        // fingers
        public const string SensTouch = "sens_touch", TouchLeft = "touch_left", TouchSize = "touch_size", TouchIn = "touch_in", TouchUp = "touch_up", TouchAlpha = "touch_alpha", TouchVibration = "touch_vibration", TouchGyro = "touch_gyro", TouchGyroSens = "touch_gyro_sens", /** a wider hand for things that can be used. Never for what frightens him */ TouchAim = "touch_aim";
        // hold or toggle: "toggle_" + action name in lower case
        public const string ToggleRun = "toggle_run", ToggleCrouch = "toggle_crouch", ToggleInteract = "toggle_interact", TogglePose = "toggle_pose", ToggleHoldBreath = "toggle_holdbreath", ToggleBreathe = "toggle_breathe", ToggleSkip = "toggle_skip", ToggleTalk = "toggle_talk", TogglePeek = "toggle_peek";
        // accessibility. Subtitles = what people say, Captions = sounds. Both are on from the start: no voice in this game can be understood by ear
        public const string RhythmAssist = "rhythm_assist", ReduceFlicker = "reduce_flicker", ReduceSensitive = "reduce_sensitive", BloodReduced = "blood_reduced", Subtitles = "subtitles", SubtitleSpeakers = "subtitle_speakers", SubtitleSize = "subtitle_size", SubtitleBack = "subtitle_back", /** how long captions stand, 1 to 2 times; scenes wait for it */ SubtitleTime = "subtitle_time", Captions = "captions", CenterDot = "center_dot", Rumble = "rumble", UiScale = "ui_scale", PlainFont = "plain_font";
        // graphics; Preset 0 Low, 1 Medium, 2 High, -1 custom. What each of them means on which machine is in Tiers.cs
        public const string GfxPreset = "gfx_preset", RenderScale = "gfx_scale", Shadows = "gfx_shadows", Ao = "gfx_ao", Dust = "gfx_dust", Aa = "gfx_aa", Bloom = "gfx_bloom", Grain = "gfx_grain", MotionBlur = "gfx_motion_blur", Textures = "gfx_textures", Reflections = "gfx_reflections", DynamicLights = "gfx_dynamic_lights";
        public const string VSync = "vsync", FpsCap = "fps_cap", Fullscreen = "fullscreen", ResWidth = "res_w", ResHeight = "res_h", Brightness = "brightness";
        // online and streaming
        public const string PushToTalk = "push_to_talk", StreamDelay = "stream_delay", StreamFeed = "stream_feed", StreamFilter = "stream_filter", SpeedrunTimer = "speedrun_timer", StreamViewers = "stream_viewers", StreamVotes = "stream_votes", StreamNames = "stream_names", /** the real chat in a column of its own, never in his phone */ StreamShow = "stream_show", /** codes and addresses are dots until somebody asks for them */ StreamSafe = "stream_safe", /** 0 chapters, 1 every beat */ SpeedrunSplits = "speedrun_splits";
        // remembered answers
        public const string WarningSeen = "content_warning_seen", /** 0 nothing to do, 1 the quality was guessed and is still to be measured, 2 measured */ GfxMeasured = "quality_measured";

        public readonly struct Def { public readonly string Key, Group; public readonly float Value, Min, Max, Step; public Def(string key, string group, float value, float min = 0, float max = 1, float step = 1) { Key = key; Group = group; Value = value; Min = min; Max = max; Step = step; } }
        /// <summary>In menu order. A step of 1 on a 0..1 range is a switch.</summary>
        public static readonly Def[] All =
        {
            new(VolMaster, "audio", .9f, 0, 1, .05f), new(VolMusic, "audio", .8f, 0, 1, .05f), new(VolSfx, "audio", 1f, 0, 1, .05f), new(VolVoice, "audio", 1f, 0, 1, .05f), new(VolAmbience, "audio", 1f, 0, 1, .05f), new(VolUi, "audio", .8f, 0, 1, .05f), new(VolPartner, "audio", 1f, 0, 1, .05f),
            new(SensMouse, "controls", 1f, .1f, 4, .05f), new(SensPad, "controls", 1f, .1f, 4, .05f), new(InvertY, "controls", 0), new(InvertX, "controls", 0), new(Rumble, "controls", 1f, 0, 1, .1f),
            new(ToggleRun, "controls", 0), new(ToggleCrouch, "controls", 0), new(ToggleInteract, "controls", 0), new(TogglePose, "controls", 0), new(ToggleHoldBreath, "controls", 0), new(ToggleBreathe, "controls", 0), new(ToggleSkip, "controls", 0), new(ToggleTalk, "controls", 0), new(TogglePeek, "controls", 0),
            new(SensTouch, "touch", 1f, .2f, 4, .05f), new(TouchVibration, "touch", .8f, 0, 1, .1f), new(TouchAim, "touch", 1), new(TouchLeft, "touch", 0), new(TouchSize, "touch", 1f, 1f, 1.6f, .05f), new(TouchIn, "touch", 0f, 0, 1, .1f), new(TouchUp, "touch", 0f, 0, 1, .1f), new(TouchAlpha, "touch", .7f, .3f, 1, .1f), new(TouchGyro, "touch", 0), new(TouchGyroSens, "touch", 1f, .2f, 4, .1f),
            new(Fov, "access", 75, 60, 105, 1), new(Shake, "access", 1f, 0, 1, .1f), new(HeadBob, "access", 1f, 0, 1, .1f), new(Subtitles, "access", 1), new(SubtitleSpeakers, "access", 1), new(SubtitleSize, "access", 1f, .8f, 1.8f, .1f), new(SubtitleTime, "access", 1f, 1, 2, .25f), new(SubtitleBack, "access", .6f, 0, 1, .1f), new(Captions, "access", 1),
            new(RhythmAssist, "access", 0), new(ReduceFlicker, "access", 0), new(BloodReduced, "access", 0), new(ReduceSensitive, "access", 0), new(CenterDot, "access", 1), new(UiScale, "access", 1f, .8f, 2f, .05f), new(PlainFont, "access", 0),
            new(GfxPreset, "graphics", 1, -1, 2, 1), new(RenderScale, "graphics", 1f, .5f, 1.5f, .05f), new(Shadows, "graphics", 1, 0, 2, 1), new(Ao, "graphics", 1), new(Dust, "graphics", .6f, 0, 1, .1f), new(Aa, "graphics", 1, 0, 3, 1), new(Bloom, "graphics", 1), new(Grain, "graphics", 1f, 0, 1, .1f), new(MotionBlur, "graphics", 0),
            new(Textures, "graphics", 2, 0, 2, 1), new(Reflections, "graphics", 1, 0, 2, 1), new(DynamicLights, "graphics", 4, 2, 6, 1),
            new(VSync, "display", 1), new(FpsCap, "display", 0, 0, 240, 10), new(Fullscreen, "display", 1), new(ResWidth, "display", 0, 0, 16384, 1), new(ResHeight, "display", 0, 0, 16384, 1), new(Brightness, "display", 1f, .6f, 1.6f, .05f),
            new(StreamDelay, "stream", 0, 0, 60, 1), new(StreamFeed, "stream", .5f, 0, 1, .1f), new(StreamFilter, "stream", 1), new(StreamVotes, "stream", 0), new(StreamShow, "stream", 0), new(StreamNames, "stream", 0), new(StreamViewers, "stream", 0, 0, 100000, 10), new(StreamSafe, "stream", 1), new(SpeedrunTimer, "stream", 1), new(SpeedrunSplits, "stream", 0),
            new(WarningSeen, "hidden", 0), new(GfxMeasured, "hidden", 0, 0, 2), new(PushToTalk, "hidden", 1), // shown again when voice chat exists; until then partners use pings
#if DEVELOPMENT_BUILD || OW_TEST
            new("test_counter", "graphics", 0), new("test_file", "graphics", 0), // PhoneCounter.cs. Not in a release
#endif
        };
        static Dictionary<string, Def> index;
        public static bool TryGet(string key, out Def d) { if (index == null) { var m = new Dictionary<string, Def>(); foreach (var x in All) m[x.Key] = x; index = m; } return index.TryGetValue(key, out d); }
    }
}
