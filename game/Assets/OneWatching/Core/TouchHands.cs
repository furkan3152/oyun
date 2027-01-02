// What fingers mean. No engine calls in here: fingers go in, movement, looking and buttons come out, so that every rule of it can be tested without a phone.
using System;
using System.Collections.Generic;
using UnityEngine;
namespace OneWatching
{
    public struct Finger { public int Id; /** screen pixels, origin lower left */ public Vector2 At; /** it has left the glass since the last frame, or in the very frame it came */ public bool Ended; }
    /// <summary>What a finger does that stays on a button and slides. Look: it turns the head, so a held breath and the eyes need one thumb. Own: the button reads it itself (lean left or right, the four signs). Gap: up and down belongs to the button, sideways to the head.</summary>
    public enum TouchSlide { Look, Own, Gap }
    public struct TouchSpot { public GameAction Action; public Vector2 At; public float Reach; public TouchSlide Slide; }

    /// <summary>What the glass is right now. The interface writes it after every layout, the input reads it one frame later.</summary>
    public sealed class TouchPlan
    {
        public readonly List<TouchSpot> Spots = new(); public Rect Stick; /** nobody walks or looks: a page has the screen */ public bool Closed; /** a panel or a desk: the finger is the hand, and touching is using */ public bool Points;
        /** a short tap beside all buttons is a use */ public bool Taps; public float PixelsPerMm = 16f; /** something under this point takes the finger itself */ public Func<Vector2, bool> Taken;
    }

    /// <summary>All fingers of the player. A finger keeps the job it had when it came down until it is lifted, whatever appears under it.</summary>
    public sealed class TouchHands
    {
        /// <summary>Millimetres: from the middle of the stick to full walking, to running, back to walking, and to where the stick comes along.</summary>
        public const float Full = 8f, RunFrom = 11f, RunUntil = 9.2f, Follow = 14f, Dead = 1.1f;
        /// <summary>A thumb that rests is never quite still. Inside this much of slack nothing turns; it is taken up at once and never makes the picture jump.</summary>
        public const float Slack = .35f, SlackMoving = .08f; /** so far a finger may slip on a button before it looks */ public const float Slip = 2.6f; /** a tap is shorter and stiller than this */ public const float TapSeconds = .26f, TapMm = 2.2f; /** a slide of this length is a whole one */ public const float SlideMm = 11f;
        enum Job { Page, Stick, Look, Button, Point }
        sealed class Hand { public int Id; public Job Job; public GameAction Action; public TouchSlide Slide; public Vector2 From, At, Rope, Calm; public float Since, Far, Still, Give; public bool Loose, Seen, Ending; }
        readonly List<Hand> hands = new(); int held, pressed, tapFor; bool running;

        public bool Any => hands.Count > 0; /** -1..1, already without a dead zone */ public Vector2 Move { get; private set; } /** millimetres of this frame */ public Vector2 Look { get; private set; } /** where the finger is that does the work, screen pixels */ public Vector2? Pointer { get; private set; }
        public bool Held(GameAction a) => (held & 1 << (int)a) != 0; public bool Pressed(GameAction a) => (pressed & 1 << (int)a) != 0; public bool Running => running; /** any finger came down in this frame, on whatever */ public bool Came { get; private set; }
        /** where the stick stands and how far it is pushed, for the drawing */ public Vector2? StickAt { get; private set; } public Vector2 StickBy { get; private set; }
        /// <summary>How far the finger on this button has slid, 1 = a whole slide.</summary>
        public Vector2 SlideOf(GameAction a) { foreach (var h in hands) if (h.Job == Job.Button && h.Action == a) return slides[(int)a]; return Vector2.zero; } readonly Vector2[] slides = new Vector2[32];
        /** the slide of a finger that has just been lifted from it */ public Vector2 LastSlide(GameAction a) => slides[(int)a];

        public void Clear() { hands.Clear(); held = pressed = tapFor = 0; running = false; Move = Look = StickBy = Vector2.zero; Pointer = StickAt = null; Came = false; }

        public void Tick(IReadOnlyList<Finger> fingers, TouchPlan plan, float dt)
        {
            // a finger that came and went within one frame was held for that frame, and only now it is gone
            for (int i = hands.Count - 1; i >= 0; i--) if (hands[i].Ending) hands.RemoveAt(i); else hands[i].Seen = false;
            pressed = tapFor; held = tapFor; tapFor = 0; Look = Vector2.zero; Pointer = null; Came = false; float mm = Mathf.Max(1f, plan.PixelsPerMm);
            for (int i = 0; i < fingers.Count; i++)
            {
                var f = fingers[i]; Hand h = null; for (int k = 0; k < hands.Count; k++) if (hands[k].Id == f.Id) { h = hands[k]; break; } if (h == null) { hands.Add(h = Begin(f, plan)); Came = true; }
                h.Seen = true; h.Ending = f.Ended; h.Since += dt; var by = f.At - h.At; h.At = f.At; h.Far = Mathf.Max(h.Far, (f.At - h.From).magnitude / mm);
                switch (h.Job)
                {
                    case Job.Look: Look += Pull(h, mm, dt) / mm; if (f.Ended && plan.Taps && !plan.Closed && h.Since <= TapSeconds + dt && h.Far <= TapMm) tapFor |= 1 << (int)GameAction.Interact; break;
                    case Job.Point: Pointer = f.At; held |= 1 << (int)GameAction.Interact; break;
                    case Job.Button:
                        held |= 1 << (int)h.Action; slides[(int)h.Action] = (f.At - h.From) / (mm * SlideMm); if (h.Slide == TouchSlide.Own) break;
                        if (!h.Loose) { if (h.Far < Slip) break; h.Loose = true; h.Rope = f.At; break; } var turn = Pull(h, mm, dt) / mm; if (h.Slide == TouchSlide.Gap) turn.y = 0f; Look += turn; break;
                }
            }
            for (int i = hands.Count - 1; i >= 0; i--) if (!hands[i].Seen) hands.RemoveAt(i);
            Stick(mm); if (plan.Closed) { Move = Look = Vector2.zero; running = false; }
            if (running) held |= 1 << (int)GameAction.Run;
        }

        Hand Begin(in Finger f, TouchPlan plan)
        {
            var h = new Hand { Id = f.Id, From = f.At, At = f.At, Rope = f.At, Calm = f.At, Give = SlackMoving, Job = Job.Page }; float best = float.MaxValue; int at = -1;
            for (int i = 0; i < plan.Spots.Count; i++) { var s = plan.Spots[i]; float d = (s.At - f.At).magnitude; if (d <= s.Reach && d / s.Reach < best) { best = d / s.Reach; at = i; } }
            if (at >= 0) { h.Job = Job.Button; h.Action = plan.Spots[at].Action; h.Slide = plan.Spots[at].Slide; pressed |= 1 << (int)h.Action; slides[(int)h.Action] = Vector2.zero; return h; }
            if (plan.Closed || plan.Taken != null && plan.Taken(f.At)) return h;
            if (plan.Points) { if (hands.Exists(x => x.Job == Job.Point)) return h; /* one hand works, the other only holds the phone */ h.Job = Job.Point; pressed |= 1 << (int)GameAction.Interact; return h; }
            h.Job = plan.Stick.Contains(f.At) && !hands.Exists(x => x.Job == Job.Stick) ? Job.Stick : Job.Look; return h;
        }

        /// <summary>The finger pulls the picture on a short rope. Slow and still it has some slack, moving it has almost none.</summary>
        static Vector2 Pull(Hand h, float mm, float dt)
        {
            // it trembles, but it stays on its spot: that is a thumb at rest, however often it moves. The rope gets longer and shorter slowly, so that nothing jumps when he starts
            if ((h.At - h.Calm).magnitude > Slack * 1.4f * mm) { h.Calm = h.At; h.Still = 0f; } else h.Still += dt; h.Give = Mathf.MoveTowards(h.Give, h.Still < .12f ? SlackMoving : Slack, dt * 3f);
            var d = h.At - h.Rope; float len = d.magnitude, slack = h.Give * mm; if (len <= slack) return Vector2.zero; var by = d * ((len - slack) / len); h.Rope += by; return by;
        }

        void Stick(float mm)
        {
            var h = hands.Find(x => x.Job == Job.Stick); if (h == null) { Move = StickBy = Vector2.zero; StickAt = null; running = false; return; }
            var d = (h.At - h.From) / mm; float len = d.magnitude; if (len > Follow) { h.From += d * ((len - Follow) / len * mm); d *= Follow / len; len = Follow; } // it comes along, so turning round is always one short pull
            StickAt = h.From; StickBy = d / Full; Move = len <= Dead ? Vector2.zero : d / len * Mathf.Clamp01((len - Dead) / (Full - Dead)); running = len > (running ? RunUntil : RunFrom);
        }
    }

    /// <summary>From millimetres on the glass to degrees of the head.</summary>
    public static class TouchLook
    {
        public const float Slow = 1.9f, Fast = 4.4f, SlowBelow = 18f, FastAbove = 230f;
        /// <summary>Slow fingers aim, fast ones turn round: a swipe of three centimetres is about a quarter turn, a flick a half one. The same on every screen, because it counts millimetres and not pixels.</summary>
        public static float PerMm(float mmPerSecond) { float k = Mathf.InverseLerp(SlowBelow, FastAbove, mmPerSecond); return Mathf.Lerp(Slow, Fast, k * k * (3f - 2f * k)); }
        public static Vector2 Degrees(Vector2 mm, float dt, float speed) { float len = mm.magnitude; return len <= 0f || dt <= 0f ? Vector2.zero : mm * (PerMm(len / dt) * speed); }
        /// <summary>A turning phone, radians a second in the axes of the screen: x right, y up, z out of it. x of the result is to the right, y is up.</summary>
        public static Vector2 Tilt(Vector3 spin, float dt, float speed) { var v = new Vector2(-spin.y, spin.x) * Mathf.Rad2Deg; float m = v.magnitude; return m < 1.2f ? Vector2.zero : v * (Mathf.InverseLerp(1.2f, 4f, m) * dt * speed); }
    }
}
