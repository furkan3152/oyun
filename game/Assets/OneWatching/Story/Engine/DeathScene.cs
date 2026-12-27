using UnityEngine;
namespace OneWatching
{
    /// <summary>One of the eight deaths (docs/tasarim/17-blood-and-death.md), written in the language of the scenes. The runner finds every subclass in this assembly. It plays between the catch and the death page: he is dead already, the scene he was in has stopped, everybody else stands still. Nothing here changes the night.
    /// Until a number is written the enemies play the hug or the grab they have.</summary>
    public abstract class DeathScene
    {
        /// <summary>"1" to "8", the key in layout.json, "deaths".</summary>
        public abstract string Id { get; }
        /// <summary>Length of the full scene. After that it is cut, finished or not; 12 at most.</summary>
        public virtual float Seconds => 9f;
        /// <summary>The last picture stays until it is black. Skipping works after two seconds.</summary>
        public abstract Awaitable Play(StoryContext c, DeathShot d);
    }

    public readonly struct DeathShot
    {
        /** "peeky", "peeky_hug", "mannequin" ... */ public readonly string Cause; /** seen before in this run: a second and a half, start in the middle */ public readonly bool Brief; /** where the plan wants it played, null = on the spot */ public readonly Layout.Anchor At;
        public DeathShot(string cause, bool brief, Layout.Anchor at) { Cause = cause; Brief = brief; At = at; }
        public bool ByPeeky => DeathLog.IsPeeky(Cause);
        /// <summary>The player wants less of it: same scene, same sounds, cut earlier, dark stains.</summary>
        public bool Reduced => G.Settings != null && G.Settings.On(Cfg.ReduceSensitive);
    }
}
