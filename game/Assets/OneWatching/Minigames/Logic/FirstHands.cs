using System;
using UnityEngine;
namespace OneWatching.Minigames
{
    /// <summary>
    /// The hands of somebody who has never seen this box. The machine's hands know every answer and are there at once; these take the same way, only as a person does: he reads the plate, finds the part, moves the tool to it at the speed a hand has, rests before he presses, slips, mixes two up, and where nothing but a needle or a picture answers him he searches.
    /// All times come from FirstTime and from what each repair asks for. Nothing is given away to him but what he has found.
    /// </summary>
    public sealed class FirstHands
    {
        const float Step = MgLogic.StepLen; readonly FirstTime me; bool began, held; float wait, speed = 1f, rest, slip = -1f, still; Vector2? target, wrong; int key = -1, trips, seen;
        public FirstHands(FirstTime me) => this.me = me;

        /// <summary>Before he touches anything: the line at the foot of the picture, and what the box itself has to be read for.</summary>
        public float Study(MgLogic g) => me.Reading(8) + me.Of(FirstTime.Thinks) + g switch
        {
            Wires w => me.Finds(w.N + w.T), Fuses f => me.Finds(f.All.Count), // which of them are black, which tags belong together
            Breakers { Level: 1 } b => b.N * me.Of(FirstTime.Sums), // three numbers and a limit
            Breakers b => Live(b) * me.Of(FirstTime.Sums) * (b.Legs ? 2f : 1f), // eight numbers, added up; with two legs every one of them twice. What he has switched off before is no number any more
            Projector p => p.N * me.Of(FirstTime.Each) * 2f, // the path on the side plate, roller by roller
            _ => 0f
        };
        static int Live(Breakers b) { int n = 0; foreach (int l in b.Leg) if (l != 0) n++; return n; }
        /// <summary>How many things he must tell apart to find the next one.</summary>
        static int Among(MgLogic g) => g switch { Wires w => w.Grab >= 0 ? w.T : w.N, Fuses f => f.Grab != null ? f.Need.Length : f.All.Count, Breakers b => b.N, Keypad => 12, _ => 2 };
        /** what he is at now: another number is another movement */ static int Key(MgLogic g, Vector2 a) => g is Projector p ? p.Threaded * 4 + (p.Grabbed ? 1 : 0) + (p.GateShut ? 2 : 0) : Mathf.RoundToInt(a.x * 60f) * 1000 + Mathf.RoundToInt(a.y * 60f);
        /// <summary>Another of the same kind that he could take for the right one.</summary>
        Vector2? Other(MgLogic g, Vector2 right)
        {
            Vector2[] all = g switch { Wires { Grab: >= 0 } w => w.Term, Breakers b => b.Pos, _ => null }; if (all == null || all.Length < 2) return null; for (int i = 0; i < 6; i++) { var o = all[me.Next(all.Length)]; if ((o - right).magnitude > .05f) return o; } return null;
        }

        public void Bend(MgLogic g, ref MgInput j, Vector2? aimed, bool away)
        {
            if (away) { j = new MgInput { Away = true, Digit = -1 }; held = false; wait = Mathf.Max(wait, me.At(FirstTime.React) * .7f); return; } // he has turned round, and his eyes have to find the place again
            if (!began) { began = true; wait = g is Rhythm ? me.Of(FirstTime.Startle) /* the ring does not wait until he has read the line */ : me.Between(.8f, 1.2f) * Study(g) * me.Left; trips = g is Breakers { Level: > 1 } && me.Again == 0 && me.Does(new FirstTime.Pair(.4f, .8f)) ? 1 : 0; seen = g.Mistakes; }
            if (g.Mistakes > seen) { seen = g.Mistakes; trips = 0; if (g is not (Signal or Rhythm)) /* a howl: he turns on */ wait = Mathf.Max(wait, me.Of(FirstTime.Startle) + me.Of(FirstTime.Thinks)); wrong = null; held = false; } // sparks, a bang: he takes his hands away and thinks
            if (wait > 0f) { wait -= Step; bool keeps = held && j.Held; j = new MgInput { Digit = -1, Held = keeps && g is not (Crank or Rhythm) }; return; }
            switch (g) { case Valve v: Turns(v, ref j); return; case Signal { Phone: false } s: Tunes(s, ref j); return; case Crank c: Pushes(c, ref j); return; case Rhythm r: Beats(r, ref j); return; case Signal: j.Move = Vector2.ClampMagnitude(j.Move, .12f * Step); return; /* his whole arm, slowly, with an eye on the bars */ }
            // he believes the sum is right and pulls MAIN. It trips: with eight numbers in the head that is to be expected once
            if (trips > 0 && g is Breakers b) { if (b.Balanced) trips = 0; else { Go(g, b.MainPos, ref j); j.Held = (g.Ptr - b.MainPos).magnitude < .02f; held = j.Held; return; } }
            if (wrong is { } w) { Go(g, w, ref j); bool there = (g.Ptr - w).magnitude < .012f, drags = g is Wires; still = there ? still + Step : 0f; j.Held = drags ? held : there && still > .2f; held = drags ? held : j.Held; if (still > (drags ? .5f : .25f)) { wrong = null; still = 0f; wait = me.Of(FirstTime.React); if (!drags) held = false; } return; }
            if (aimed is { } a)
            {
                int k = Key(g, a); if (k != key) { key = k; target = a; float far = (a - g.Ptr).magnitude; speed = Mathf.Max(.15f, far / me.Reaches(far, .03f)); if (g is Projector { Grabbed: true }) speed = Mathf.Min(speed, me.Between(.1f, .2f)); /* film is led, not thrown */ wait = me.Finds(Among(g)) * Mathf.Max(.5f, me.Left); rest = me.Of(new FirstTime.Pair(.12f, .35f)); slip = j.Held && held && me.Does(FirstTime.Slips) ? me.Between(.1f, .6f) : -1f; if (me.Does(FirstTime.Misreads) && me.Between(0f, 1f) < me.Left) wrong = Other(g, a); held = held && j.Held; return; }
                j.Move = Vector2.ClampMagnitude(j.Move, speed * Step); if ((a - g.Ptr).magnitude < .012f) rest -= Step;
            }
            if (slip > 0f && (slip -= Step) <= 0f) { j.Held = false; held = false; wait = me.Of(FirstTime.React) + .4f; key = -1; return; } // the finger came off
            if (j.Held && !held && rest > 0f) { j.Held = false; return; } held = j.Held;
        }
        void Go(MgLogic g, Vector2 to, ref MgInput j) { var d = to - g.Ptr; j = new MgInput { Digit = -1, Move = Vector2.ClampMagnitude(d, .25f * Step) }; }

        // ---- the wheel: he sees the needle a moment late and it follows the wheel late, so he turns too far. Every time it runs past the band he turns more slowly and looks further ahead
        float angle, late, calm = 1f, side; readonly float[] past = new float[64]; int at;
        void Turns(Valve v, ref MgInput j)
        {
            if (late <= 0f) late = Mathf.Min(.5f, me.Of(FirstTime.React)); past[at++ & 63] = v.Pressure; int back = Mathf.Min(Mathf.Min(at - 1, 40), (int)(late / Step)); float saw = past[(at - 1 - back) & 63], goes = (saw - past[(at - 1 - Mathf.Min(at - 1, back + 15)) & 63]) * 4f;
            float err = v.Centre - saw; if (side != 0f && Mathf.Sign(err) != side && Mathf.Abs(err) > v.Width * .5f) { calm = Mathf.Max(.3f, calm * .6f); side = Mathf.Sign(err); } else if (side == 0f) side = Mathf.Sign(err);
            float ahead = err - goes * Mathf.Lerp(1.3f, .3f, calm), rate = Mathf.Abs(ahead) < v.Width * .15f ? 0f : Mathf.Clamp(ahead * 9f, -1f, 1f) * Mathf.Lerp(5.5f, 3.5f, me.Pace) * calm; /* at most three quarters of a turn in a second, or half a turn */ angle -= rate * Step; j = new MgInput { Digit = -1, Stick = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) };
        }
        // ---- the television. As long as one knob is wrong there is nothing but snow, whatever the others do: he turns the last one from end to end, the first one a little further, and again
        const float Notch = .12f; float way = 1f, sight, moved; float[] turn; int stepping = -1; bool found;
        void Tunes(Signal s, ref MgInput j)
        {
            turn ??= Enumerable(s.Knobs); int last = s.Knobs - 1; float v = Mathf.Lerp(.45f, .22f, me.Pace) * Step; if (s.Quality > .25f) sight += Step; else sight = 0f; if (sight > me.At(FirstTime.React)) found = true; else if (found && s.Quality < .02f) { found = false; stepping = -1; }
            int k = stepping >= 0 ? stepping : last; if (found) { float most = -1f; for (int i = 0; i < s.Knobs; i++) { float e = Mathf.Abs(s.TargetNow(i) - s.Value[i]); if (e > most) { most = e; k = i; } } if (s.Quality > .85f) { j = new MgInput { Digit = -1, Held = s.Active >= 0 }; return; } if (s.Active >= 0 && Mathf.Abs(s.TargetNow(s.Active) - s.Value[s.Active]) > .02f) k = s.Active; }
            if (s.Active != k) { var p = s.KnobPos(k); j = new MgInput { Digit = -1, Held = s.Active < 0 && (s.Ptr - p).magnitude < .01f, Move = s.Active >= 0 ? default : Vector2.ClampMagnitude(p - s.Ptr, .2f * Step) }; return; }
            if (found) { float e = s.TargetNow(k) - s.Value[k]; j = new MgInput { Digit = -1, Held = true, Move = new Vector2(Mathf.Clamp(e, -v * .3f, v * .3f) / 1.9f, 0f) }; return; }
            float to = k == last ? way : turn[k]; bool end = to > 0f ? s.Value[k] >= .99f : s.Value[k] <= .01f; j = new MgInput { Digit = -1, Held = true, Move = new Vector2(to * v / 1.9f, 0f) }; if (k != last) moved += v;
            if (k == last) { if (end) { way = -way; if (s.Knobs > 1) { stepping = 0; moved = 0f; } } } else if (end) { turn[k] = -to; stepping = k + 1 < last ? k + 1 : -1; moved = 0f; } else if (moved >= Notch) { stepping = -1; moved = 0f; }
        }
        static float[] Enumerable(int n) { var a = new float[Mathf.Max(1, n)]; for (int i = 0; i < a.Length; i++) a[i] = 1f; return a; }
        // ---- the handle: push while it goes down, let go when it comes back. He feels that a moment late, and at the first strokes he does not know it
        int strokes; float edge, last; bool over;
        void Pushes(Crank c, ref MgInput j)
        {
            if (strokes == 0 || c.Phase < last - .4f) { strokes++; over = strokes <= 4 && me.Does(new FirstTime.Pair(.15f, .4f)); edge = Mathf.Abs(me.Bell()) * Mathf.Lerp(.04f, .07f, me.Pace); wait = strokes < 5 ? me.Of(FirstTime.React) * .5f : Mathf.Lerp(.03f, .2f, me.Pace) * me.Between(.5f, 1.5f); } last = c.Phase;
            j = new MgInput { Digit = -1, Held = c.Phase < (over ? .95f : Crank.Power + .01f + edge) };
        }
        // ---- the beat: people tap within .04 to .08 s of it. The next tap is decided while the ring empties
        float press, release, was = 1f; void Beats(Rhythm r, ref MgInput j)
        {
            if (was < .7f && r.Phase >= .7f || was == 1f) { float sd = Mathf.Lerp(.04f, .08f, me.Pace) / r.Period; press = me.Bell() * sd; release = Rhythm.Half + me.Bell() * sd; } was = r.Phase; float p = r.Phase + Step / r.Period; if (p > .75f) p -= 1f; j = new MgInput { Digit = -1, Held = p > press && p < release };
        }
    }
}
