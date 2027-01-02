namespace OneWatching
{
    /// <summary>He feels a lens that rests on him. A glance costs nothing; whoever stares sees him slow down and turn his head, and has a breath to look elsewhere. After that he comes and turns the camera to the wall, gently, and that picture is gone for tonight.</summary>
    public sealed class LensPatience
    {
        public enum Mood { Calm, Feels, Turned }
        /** seconds of staring until he feels it, and until he comes */ public readonly float Feels, Comes; /** rested on him; a look away takes back twice as much */ public float Rest { get; private set; } public Mood Now { get; private set; } /** he has been seen on it at all */ public bool Found { get; private set; }
        public LensPatience(float feels, float grace) { Feels = feels; Comes = feels + grace; }
        /// <summary>True when the mood has just changed.</summary>
        public bool Tick(bool watched, float dt)
        {
            if (Now == Mood.Turned) return false; Found |= watched; Rest = watched ? Rest + dt : System.Math.Max(0f, Rest - 2f * dt); var was = Now;
            if (Rest >= Comes) Now = Mood.Turned; else if (Rest >= Feels) Now = Mood.Feels; else if (Rest < Feels * .35f) Now = Mood.Calm; return Now != was;
        }
    }
}
