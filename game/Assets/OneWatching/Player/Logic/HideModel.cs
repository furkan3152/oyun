using System;
using UnityEngine;
namespace OneWatching.PlayerLogic
{
    /// <summary>What just happened in there. The controller turns it into sound, noise and light.</summary>
    [Flags] public enum HideCue { None = 0, /** he is in */ Settled = 1, /** what he brushed against goes on ringing */ Rings = 2, FeetUp = 4, FeetDown = 8, /** the place answered a movement of the head */ Stir = 16, /** one shift, or something under a hand */ Step = 32, /** a seat flips up */ Seat = 64, /** he is out */ Out = 128 }
    /// <summary>Head and hands of one frame. The same numbers come from mouse, keys and stick.</summary>
    public struct HideInput
    {
        /** degrees a second */ public float Turn; /** to the right, to the opening, -1..1 */ public float MoveX, MoveY; /** [Crouch] was pressed */ public bool Feet; /** [Peek] and [Run] are held */ public bool Peek, Run; /** how far a finger holds it open, 0..1. 0: all the way, as with a key */ public float Gap; public bool Breath, Gasp, Light, Backlit; /** 0..1, how hard he breathes */ public float Effort;
    }

    /// <summary>Danny inside a hiding place. There is no clock in it that ends anything: the place gives him away by what he does, and what he does he can stop doing.</summary>
    public sealed class HideModel
    {
        public enum Phase { None, In, Inside, Out }
        const float Seen = 30f, StirCooldown = 1.1f, Between = .22f, Walk = .35f, Early = 1.2f, SeatEvery = .8f;
        public HideStyle Style { get; private set; } public Phase State { get; private set; } /** 0 outside .. 1 in there */ public float Depth { get; private set; } /** since the first step in */ public float Seconds { get; private set; }
        /** 0 on the floor .. 1 pulled up */ public float FeetUp { get; private set; } public bool HasFeet => Style != null && Style.Feet > 0f; public bool CanLift { get; private set; } /** 0..1 leaning to the opening */ public float Peek { get; private set; } /** 0..1 how much the place moves */ public float Stir { get; private set; } /** 0..1 on the slats */ public float Fog { get; private set; }
        /** how far he is from the place, along it and out of it */ public Vector2 Moved { get; private set; } /** seconds the mark is still seen */ public float DentLeft { get; private set; } /** loudness of this frame */ public float Noise { get; private set; } public bool Leaves => State == Phase.Out;
        bool wantUp, light, backlit, breath, released; float turn, cooldown, walkOut, effort, stepT, seat, crawled, ring; Vector2 stepDir; int seed;

        /// <param name="good">the better one of its kind: it has something to stand on</param>
        public void Begin(HideStyle style, bool good, int placeSeed)
        {
            Style = style; State = Phase.In; Depth = Seconds = FeetUp = Peek = Stir = Fog = DentLeft = Noise = turn = cooldown = walkOut = effort = stepT = seat = crawled = ring = 0f; Moved = stepDir = Vector2.zero; seed = placeSeed; CanLift = style.Feet > 0f && style.FeetUp && good; wantUp = CanLift; light = backlit = breath = released = false;
        }
        /// <summary>The scene opens with him already in there: no way in.</summary>
        public void Settle() { if (State != Phase.In) return; State = Phase.Inside; Depth = 1f; Seconds = Style.Enter; if (CanLift) FeetUp = 1f; }
        public void End() { State = Phase.None; Depth = Stir = Peek = Noise = 0f; }
        /// <summary>He wants out. Slow places are slow in both directions.</summary>
        public void Leave() { if (State is Phase.In or Phase.Inside) { State = Phase.Out; Peek = 0f; } }
        public void Place(Vector2 moved) => Moved = moved;

        /// <summary>How fast a held breath runs out in here, 1 = in the open.</summary>
        public float AirRate => Style == null ? 1f : Style.Air * Mathf.Lerp(1f, Style.FeetCost, FeetUp);
        /// <summary>How much of the world he does not hear, 0..1.</summary>
        public float Deaf => Style == null ? 0f : Mathf.Lerp(Style.Deaf, Style.DeafPeek, Peek) * Ease.S(Depth);
        /// <summary>An eye nearer than this, with a free line to the place, sees him now. 0: he is hidden.</summary>
        public float SeenFrom
        {
            get
            {
                if (State == Phase.None) return Seen; if (State == Phase.Out || Depth < .6f) return Seen; var s = Style; float m = 0f;
                if (s.Feet > 0f && FeetUp < .5f) m = s.Feet; m = Mathf.Max(m, Stir * s.Stirs); m = Mathf.Max(m, Peek * s.Peek); if (light) m = Mathf.Max(m, s.Lamp); if (backlit) m = Mathf.Max(m, s.Outline);
                if (!breath) m = Mathf.Max(m, s.Breathes * Mathf.Lerp(.5f, 1.4f, effort)); if (Fog > .5f) m = Mathf.Max(m, s.Fogs); if (DentLeft > 0f && Seconds > s.Enter) m = Mathf.Max(m, s.Dent * Mathf.Min(1f, DentLeft / 4f)); return m;
            }
        }
        /// <summary>true: seen by an eye at this distance. ahead: -1 behind the place .. 1 in front of its opening.</summary>
        public bool SeenBy(float distance, float ahead) => distance < SeenFrom && (State != Phase.Inside || !Style.Front || ahead > -.2f);

        /// <param name="free">how far he can go in a direction (along, out) before something is in the way; null = anywhere</param>
        public HideCue Tick(in HideInput i, float dt, Func<Vector2, float> free = null)
        {
            Noise = 0f; if (State == Phase.None || dt <= 0f) return HideCue.None; var s = Style; var cue = HideCue.None; Seconds += dt; cooldown -= dt; light = i.Light; backlit = i.Backlit; breath = i.Breath; effort = i.Effort; DentLeft = Mathf.Max(0f, DentLeft - dt);
            if (State == Phase.In) { Depth = Mathf.Min(1f, Depth + dt / s.Enter); if (Depth >= 1f) { State = Phase.Inside; Stir = 1f; ring = s.Rings; DentLeft = s.DentSeconds; cue |= HideCue.Settled; if (s.Rings > 0f) cue |= HideCue.Rings; } }
            else if (State == Phase.Out) { Depth = Mathf.Max(0f, Depth - dt / s.Leave); Stir = 1f; if (Depth <= 0f) { End(); return cue | HideCue.Out; } return cue; }

            // the feet: up by themselves once he is in, down when he bends to the gap or the air is gone
            if (CanLift)
            {
                if (i.Feet && State == Phase.Inside) wantUp = !wantUp; if (i.Gasp && s.FeetCost > 1f) wantUp = false; float before = FeetUp; bool up = wantUp && Depth > .7f && !(i.Peek && s.View == HideView.UnderDoor); FeetUp = Mathf.MoveTowards(FeetUp, up ? 1f : 0f, dt / (up ? .45f : .25f));
                if (before < 1f && FeetUp >= 1f) cue |= HideCue.FeetUp; if (before > 0f && FeetUp <= 0f) { cue |= HideCue.FeetDown; Loud(i.Gasp || before > .9f ? .26f : .1f); }
            }
            if (State != Phase.Inside) return cue;

            Peek = Mathf.MoveTowards(Peek, !i.Peek ? 0f : i.Gap > 0f ? Mathf.Clamp01(i.Gap) : 1f, dt / .4f);
            // a mouse moves in jerks: a fifth of a second decides, not one frame
            turn = Ease.To(turn, i.Turn, .09f, dt); if (s.Turn > 0f && turn > s.Turn && Seconds > s.Enter + .3f) { Stir = Mathf.Max(Stir, Mathf.Clamp01(turn / s.Turn - .6f)); if (cooldown <= 0f) { cooldown = StirCooldown; cue |= HideCue.Stir; Loud(s.TurnNoise); if (s.Dent > 0f) DentLeft = s.DentSeconds; } }
            if (ring > 0f) { ring -= dt; Stir = Mathf.Max(Stir, .5f); Loud(s.InNoise * .8f); } Stir = Ease.To(Stir, 0f, .35f, dt); if (Stir < .01f) Stir = 0f;
            if (s.Fogs > 0f) Fog = Mathf.Clamp01(Fog + (i.Breath ? -dt / 5f : dt * (Mathf.Lerp(-.04f, .16f, i.Effort) + .1f * Peek)));

            var m = new Vector2(i.MoveX, i.MoveY); float amount = m.magnitude;
            switch (s.Way)
            {
                case HideWay.Out:
                    // walking out: straight ahead, from between coats in any direction; never by a key that was still held from running in
                    bool push = (s.Front ? i.MoveY : amount) > .75f; walkOut = push && Seconds > s.Enter + (s.Enter < .5f ? .5f : Early - .75f) ? walkOut + dt : 0f; if (!push) released = true; if (released && walkOut > (s.Enter < .5f ? .12f : Walk)) { Leave(); released = false; } break;
                case HideWay.Shift:
                    if (stepT > 0f) { float was = stepT; stepT = Mathf.Max(0f, stepT - dt); float part = (Mathf.Min(was, s.StepSeconds + Between) - Mathf.Max(stepT, Between)) / s.StepSeconds; if (part > 0f) { Go(stepDir * (s.Step * part), free); Stir = 1f; } }
                    else if (amount > .5f) { stepDir = Mathf.Abs(m.x) >= Mathf.Abs(m.y) ? new Vector2(Mathf.Sign(m.x), 0f) : new Vector2(0f, Mathf.Sign(m.y)); if (free == null || free(stepDir) > .05f) { stepT = s.StepSeconds + Between; Stir = 1f; cue |= HideCue.Step; Loud(s.StepNoise); } } break;
                case HideWay.Crawl:
                    if (amount < .2f) break; bool flat = s.View == HideView.Ankles; if (flat) m.y = 0f; if (m.sqrMagnitude < .04f) break; bool fast = i.Run && flat; var by = m.normalized * (Mathf.Min(1f, amount) * s.Step * (fast ? 1.9f : 1f) * dt); float before = crawled; crawled += Go(by, free); Stir = Mathf.Max(Stir, fast ? 1f : .45f); if (s.Dent > 0f) DentLeft = s.DentSeconds;
                    if (crawled > before && Patch(before) != Patch(crawled)) { cue |= HideCue.Step; Loud(s.StepNoise * (fast ? 1.8f : 1f)); } if (fast && crawled > before && (seat += crawled - before) > SeatEvery) { seat = 0f; cue |= HideCue.Seat; Loud(.45f); } break;
            }
            return cue;
        }
        void Loud(float l) => Noise = Mathf.Max(Noise, l);
        float Go(Vector2 by, Func<Vector2, float> free)
        {
            float d = by.magnitude; if (d <= 1e-5f) return 0f; var dir = by / d; if (free != null) d = Mathf.Min(d, Mathf.Max(0f, free(dir))); var to = Moved + dir * d; if (to.magnitude > Style.Reach) to = to.normalized * Style.Reach; d = (to - Moved).magnitude; Moved = to; return d;
        }
        /// <summary>Popcorn, balls: what lies in the way is met every 0.6 to 1.4 metres, always at the same spots of the same place.</summary>
        int Patch(float along) { int n = 0; float at = 0f; while (n < 40) { at += .6f + .8f * Ease.Hash(seed + n * 31); if (at > along) break; n++; } return n; }
    }
}
