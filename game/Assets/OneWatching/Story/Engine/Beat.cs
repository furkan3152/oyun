using System;
using System.Collections.Generic;
using UnityEngine;
namespace OneWatching
{
    /// <summary>One scene of the story. Setup puts the world into the state the scene starts from; when a save is loaded straight into it, c.Loading is true and Setup must rebuild everything.
    /// Run plays the scene. End is always applied when the scene is left on purpose (finished, skipped, jumped over by a speedrun), so later scenes can rely on it.
    /// Assume fills in the flags an earlier, never played scene would have left (jumping to a chapter). The panels need nothing there: whatever the plan has brought back by then works.</summary>
    public sealed class Beat
    {
        public string Id; public bool Checkpoint; public Action<StoryContext> Setup, End, Assume; public Func<StoryContext, Awaitable> Run; public Func<StoryContext, bool> When;
        /// <summary>The player has done the work of this scene before it began (G.Run.Panels, G.Things). The scene is played all the same; c.Early tells it to leave the work out. Asked once, before Setup.</summary>
        public Func<StoryContext, bool> Already;
        /// <summary>The beat of the plan (steps of layout.json) the building stands in while this scene is played. Null: the scene has a step of its own. The night for two names one: Step = "c3.08".</summary>
        public string Step;
        /// <summary>Filled by the runner.</summary>
        public Chapter Chapter { get; internal set; } public int CheckpointIndex { get; internal set; } = -1;
        public string Prefix { get { int u = Id.IndexOf('_'); return u < 0 ? Id : Id.Substring(0, u); } }
    }

    /// <summary>A chapter lists its beats in story order. Every non-abstract subclass in this assembly is found by the runner.</summary>
    public abstract class Chapter
    {
        public abstract string Id { get; } public abstract int Order { get; }
        public abstract IEnumerable<Beat> Beats();
    }

    /// <summary>Where a scene happens and what it looks and sounds like. Null fields are left alone while playing and set to the default when loading.</summary>
    public sealed class Stage
    {
        public string At; public Vector3? Pos; public float? Yaw; public ViewMode View = ViewMode.First; public LightPreset Light = LightPreset.Blackout; public MusicState Music = MusicState.None; public string Crowd = "none"; public Era Era = Era.Now; public string Set;
        public bool Live = true, Rec, Flashlight = true, Hud = true; public int? Viewers; public DoorPlan Doors; public float Fade = 1.5f; public string Chat;
    }

    /// <summary>Which doors stand open. Everything not named is closed; Locked wins.</summary>
    public sealed class DoorPlan
    {
        public readonly HashSet<string> Open, Locked; public DoorPlan(string open, string locked) { Open = new HashSet<string>(open.Split(' ', StringSplitOptions.RemoveEmptyEntries)); Locked = new HashSet<string>(locked.Split(' ', StringSplitOptions.RemoveEmptyEntries)); }
        const string Staff = "d_bell_toys d_toys_volt d_stairs_g d_stairs_f d_stairs_b d_play_arcade d_cinema_play d_security d_exit_corr d_exit_lobby d_exit d_storage d_storage_studio d_archive d_archive_load d_studio d_generator d_studio_gen d_boiler d_boiler_load d_loading d_lift_g d_lift_f d_lift_b";
        /// <summary>Last day of business: shops open, staff doors locked. The main doors belong to the story: they can be pushed.</summary>
        public static readonly DoorPlan Day = new("d_bellamys d_toys d_volt d_playhouse d_arcade d_cinema_hall d_cinema_hall2", Staff + " d_main");
        /// <summary>After closing: the ground floor shops are shuttered, the fun ones upstairs were forgotten.</summary>
        public static readonly DoorPlan Night = new("d_playhouse d_cinema_hall d_cinema_hall2", Staff + " d_main d_bellamys d_toys d_volt d_arcade");
    }

}
