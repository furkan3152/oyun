using System;
using System.Collections.Generic;
using UnityEngine;
namespace OneWatching.Minigames
{
    /// <summary>One frame of the player's hands. Positions are metres on the face of the hardware, x right, y up, origin in the middle.</summary>
    public struct MgInput { public Vector2 Move, Stick; public bool Held, Down, Up, Away; public int Digit; }
    public enum MgOut { Sound, Noise, Step, Switch, Code, Shock }
    public struct MgEvent { public MgOut Kind; public string Name; public float A, B; public int I, N; public Vector2 At; }

    /// <summary>Rules of one repair, without Unity objects. The view reads its fields; the bot plays through the same input as a person.</summary>
    public abstract class MgLogic
    {
        public const float StepLen = 1f / 60f;
        public readonly int Level; public readonly Difficulty Diff; protected readonly System.Random Rng; public bool Assist, Split; public string Code;
        public int Mistakes { get; protected set; } public bool Done { get; protected set; } public bool Ok { get; protected set; } public float Seconds { get; private set; }
        public Vector2 Ptr; public Vector2 Area = new(.23f, .27f); public readonly List<MgEvent> Out = new(16); public abstract float Progress { get; } public abstract MinigameKind Kind { get; }
        /// <summary>The player is looking over the shoulder: the hands let go.</summary>
        public bool Away { get; private set; }
        float carry;

        protected MgLogic(int level, Difficulty d, int seed) { Level = Mathf.Clamp(level, 1, 3); Diff = d; Rng = new System.Random(seed * 7919 + level * 31 + (int)GetTypeSeed()); }
        uint GetTypeSeed() { uint h = 2166136261; foreach (char c in GetType().Name) h = (h ^ c) * 16777619; return h % 9973; }
        protected float Pick(float viewer, float creator, float lost) => Diff == Difficulty.Viewer ? viewer : Diff == Difficulty.Creator ? creator : lost;
        protected float R(float a, float b) => a + (float)Rng.NextDouble() * (b - a);
        protected void Shuffle<T>(IList<T> l) { for (int i = l.Count - 1; i > 0; i--) { int k = Rng.Next(i + 1); (l[i], l[k]) = (l[k], l[i]); } }

        /// <summary>Fixed sub-steps, so eight times the speed plays by the same rules.</summary>
        public void Tick(float dt, MgInput i, bool auto)
        {
            if (Done || dt <= 0) return; carry += dt; int n = Mathf.Min(40, (int)(carry / StepLen)); if (n == 0) { if (!i.Down && !i.Up && i.Digit < 0) { pendingMove += i.Move; return; } n = 1; carry = StepLen; }
            carry -= n * StepLen; if (carry > StepLen) carry = 0; var move = (i.Move + pendingMove) / n; pendingMove = default;
            for (int s = 0; s < n && !Done; s++)
            {
                var j = i; j.Move = move; if (s > 0) { j.Down = j.Up = false; j.Digit = -1; }
                if (auto) { j = new MgInput { Digit = -1 }; aimed = null; Auto(ref j); Hands?.Bend(this, ref j, aimed, i.Away); j.Down = j.Held && !autoHeld; j.Up = !j.Held && autoHeld; autoHeld = j.Held; }
                if (i.Away && !auto) { j = new MgInput { Away = true, Digit = -1, Up = !Away }; }
                Away = j.Away; Ptr += j.Move; Ptr = new Vector2(Mathf.Clamp(Ptr.x, -Area.x, Area.x), Mathf.Clamp(Ptr.y, -Area.y, Area.y)); Seconds += StepLen; Step(StepLen, j);
            }
        }
        bool autoHeld; Vector2 pendingMove; /** the automatic player has the hands of a beginner: null, it has those of a machine */ public FirstHands Hands;
        protected abstract void Step(float dt, in MgInput i);
        /// <summary>The bot's hands for this step.</summary>
        protected abstract void Auto(ref MgInput o);
        /// <summary>Which part comes next: what a good hand would touch now. Null where the wheel or the beat is the whole thing, and at a door code.</summary>
        public Vector2? NextPart() { if (Done || !Points) return null; aimed = null; var o = new MgInput { Digit = -1 }; Auto(ref o); return aimed; }
        protected virtual bool Points => false; Vector2? aimed;
        protected bool Reach(ref MgInput o, Vector2 p, float speed = 1.1f) { aimed = p; var d = p - Ptr; float m = speed * StepLen; o.Move = d.magnitude <= m ? d : d.normalized * m; return d.magnitude < .004f; }

        protected void Sound(string n, float vol = 1, float pitch = 1) => Out.Add(new MgEvent { Kind = MgOut.Sound, Name = n, A = vol, B = pitch, At = Ptr });
        /// <summary>Loudness as the enemies hear it, 0..1.</summary>
        protected void Noise(float loud) => Out.Add(new MgEvent { Kind = MgOut.Noise, A = loud, At = Ptr });
        protected void StepDone(int i, int n) => Out.Add(new MgEvent { Kind = MgOut.Step, I = i, N = n });
        protected void Switched(int i, bool on) => Out.Add(new MgEvent { Kind = MgOut.Switch, I = i, N = on ? 1 : 0 });
        protected void Mistake(string sound, float noise, bool shock = false) { Mistakes++; Sound(sound); Noise(noise); if (shock) Out.Add(new MgEvent { Kind = MgOut.Shock, A = noise, At = Ptr }); }
        protected void Finish(bool ok = true) { if (Done) return; Done = true; Ok = ok; if (ok) Sound("mg_done"); }
        /// <summary>What only the partner may know when the information is split. Short, live, language free; the card formats it.</summary>
        public virtual string Clue => "";

        public static MgLogic Create(MinigameKind k, MinigameArgs a, Difficulty d, int seed) => k switch
        {
            MinigameKind.Wires => new Wires(a.Level, d, seed), MinigameKind.Fuses => new Fuses(a.Level, d, seed), MinigameKind.Breakers => new Breakers(a.Level, d, seed).Found(a.Code), MinigameKind.Valve => new Valve(a.Level, d, seed),
            MinigameKind.Keypad => new Keypad(a.Level, d, seed, a.Code), MinigameKind.Signal => new Signal(a.Level, d, seed, a.Code == "phone" || (a.Anchor ?? "").StartsWith("coffee", StringComparison.Ordinal)),
            MinigameKind.Crank => new Crank(a.Level, d, seed, a.From, a.To, string.IsNullOrEmpty(a.Shutter) ? null : G.World?.Shutter(a.Shutter), a.Code), MinigameKind.Projector => new Projector(a.Level, d, seed), _ => new Rhythm(a.Level, d, seed, a.Code == "breathe" || string.IsNullOrEmpty(a.Anchor))
        };
    }

    /// <summary>Loose cloth-covered wires go back under their screws. Every wire carries a tag; the terminal with the same tag is its place. Holding the screw is the long part, with your back to the room.</summary>
    public sealed class Wires : MgLogic
    {
        public override MinigameKind Kind => MinigameKind.Wires; protected override bool Points => true; public readonly int N, T; public readonly int[] Tag, TermTag; public readonly Vector2[] End, Rest, Term; public readonly float[] Tight; public readonly int[] Seat; public readonly bool[] Fixed; public int Grab = -1, Touch = -1; public readonly float HoldSeconds; float touching, tick; int fixedCount; public int Turning = -1;
        const float Near = .042f;
        public Wires(int level, Difficulty d, int seed) : base(level, d, seed)
        {
            N = Level + 2; T = N + (Level == 3 ? 2 : 0); HoldSeconds = Pick(1.5f, 2f, 2.5f); var tags = new List<int> { 0, 1, 2, 3, 4, 5, 6, 7 }; Shuffle(tags); Tag = new int[N]; TermTag = new int[T]; var order = new List<int>(); for (int i = 0; i < T; i++) order.Add(tags[i]); for (int i = 0; i < N; i++) Tag[i] = tags[i]; do Shuffle(order); while (N > 2 && order[0] == Tag[0] && order[1] == Tag[1]); for (int i = 0; i < T; i++) TermTag[i] = order[i];
            End = new Vector2[N]; Rest = new Vector2[N]; Term = new Vector2[T]; Tight = new float[N]; Seat = new int[N]; Fixed = new bool[N];
            for (int i = 0; i < N; i++) { Rest[i] = End[i] = new Vector2(-.075f + R(-.018f, .012f), Row(i, N) - .012f + R(-.008f, .008f)); Seat[i] = -1; } for (int i = 0; i < T; i++) Term[i] = new Vector2(.115f, Row(i, T)); Ptr = new Vector2(0, -.02f);
        }
        static float Row(int i, int n) => .165f - i * (.36f / Mathf.Max(1, n - 1));
        public override float Progress => (fixedCount + (Turning >= 0 ? Tight[Turning] : 0)) / N;
        public int TermOf(int wire) { for (int i = 0; i < T; i++) if (TermTag[i] == Tag[wire]) return i; return -1; }
        protected override void Step(float dt, in MgInput i)
        {
            Turning = -1; if (i.Away || !i.Held) { if (Grab >= 0) { Sound("mg_drop", .5f); Grab = -1; } Touch = -1; touching = 0; }
            if (i.Down)
            {
                int best = -1; float bd = Near; for (int w = 0; w < N; w++) if (!Fixed[w]) { float m = Vector2.Distance(Ptr, End[w]); if (m < bd) { bd = m; best = w; } }
                if (best >= 0) { if (Seat[best] >= 0) { } else { Grab = best; Sound("mg_grab"); } }
            }
            if (i.Held && !i.Away)
                for (int w = 0; w < N; w++) if (!Fixed[w] && Seat[w] >= 0 && Vector2.Distance(Ptr, Term[Seat[w]]) < Near * 1.25f)
                {
                    Turning = w; Tight[w] += dt / HoldSeconds; tick -= dt; if (tick <= 0) { tick = .17f; Sound("mg_screw", .8f, .85f + Tight[w] * .4f); }
                    if (Tight[w] >= 1) { Fixed[w] = true; Tight[w] = 1; Turning = -1; fixedCount++; Sound("mg_tight"); Noise(.12f); StepDone(fixedCount, N); if (fixedCount == N) Finish(); }
                    break;
                }
            for (int w = 0; w < N; w++)
            {
                if (Fixed[w]) continue; if (w != Turning && Tight[w] > 0) Tight[w] = Mathf.Max(0, Tight[w] - dt * 1.4f); // the screw backs out; only this one is lost
                if (w == Grab) End[w] = Vector2.Lerp(End[w], Ptr, 1 - Mathf.Exp(-dt * 26)); else if (Seat[w] < 0) End[w] = Vector2.Lerp(End[w], Rest[w], 1 - Mathf.Exp(-dt * 7));
            }
            if (Grab < 0) return; int t = -1; for (int k = 0; k < T; k++) if (!Taken(k) && Vector2.Distance(Ptr, Term[k]) < Near * .9f) t = k;
            if (t < 0) { Touch = -1; touching = 0; return; }
            if (t != Touch) { Touch = t; touching = 0; }
            touching += dt; if (touching < (TermTag[t] == Tag[Grab] ? .06f : .28f)) return; // a moment to pull back from the wrong one
            if (TermTag[t] == Tag[Grab]) { Seat[Grab] = t; End[Grab] = Term[t]; Sound("mg_wire_seat"); Grab = -1; Touch = -1; tick = .1f; } else { Mistake("mg_spark", .55f, true); Grab = -1; Touch = -1; touching = 0; }
        }
        bool Taken(int t) { for (int w = 0; w < N; w++) if (Seat[w] == t) return true; return false; }
        protected override void Auto(ref MgInput o)
        {
            int w = 0; while (w < N - 1 && Fixed[w]) w++; if (Seat[w] >= 0) { o.Held = Reach(ref o, Term[Seat[w]]) || Turning == w || Vector2.Distance(Ptr, Term[Seat[w]]) < Near; return; }
            if (Grab == w) { o.Held = true; Reach(ref o, Term[TermOf(w)]); return; } o.Held = Reach(ref o, End[w]) && Grab < 0;
        }
        public override string Clue { get { var s = ""; for (int i = 0; i < T; i++) s += (char)('0' + TermTag[i]); return s; } }
    }

    /// <summary>Pull what is black, put back what the label asks for. The big slow-blow fuses of a 1990s TV cart.</summary>
    public sealed class Fuses : MgLogic
    {
        public override MinigameKind Kind => MinigameKind.Fuses; protected override bool Points => true; public static readonly int[] Ratings = { 5, 10, 15, 20, 30 };
        public sealed class Fuse { public int Rating; public bool Blown; public int Slot = -1; public Vector2 Pos, Home; public bool Gone; }
        public readonly int[] Need; public readonly List<Fuse> All = new(); public readonly Vector2[] SlotPos; public Fuse Grab; public bool HasMain, MainOn; public Vector2 MainPos = new(.185f, .1f); int fixedCount; readonly int bad; float leverHold;
        const float Near = .04f;
        public Fuses(int level, Difficulty d, int seed) : base(level, d, seed)
        {
            int n = Level + 2; bad = Level == 1 ? 2 : 3; HasMain = Level == 3; MainOn = HasMain; Need = new int[n]; SlotPos = new Vector2[n]; var blown = new List<int>(); for (int i = 0; i < n; i++) { Need[i] = Ratings[Rng.Next(5)]; SlotPos[i] = new Vector2((i - (n - 1) * .5f) * (n > 4 ? .066f : .075f) - (HasMain ? .035f : 0), .1f); blown.Add(i); }
            Shuffle(blown); for (int i = 0; i < n; i++) All.Add(new Fuse { Rating = Need[i], Slot = i, Pos = SlotPos[i], Home = SlotPos[i], Blown = blown.IndexOf(i) < bad });
            var spare = new List<Fuse>(); for (int i = 0; i < bad; i++) spare.Add(new Fuse { Rating = Need[blown[i]] }); for (int i = 0; i < Level + (Diff == Difficulty.Viewer ? 0 : 1); i++) spare.Add(new Fuse { Rating = Ratings[Rng.Next(5)], Blown = Level == 3 && i == 0 }); Shuffle(spare);
            for (int i = 0; i < spare.Count; i++) { spare[i].Home = spare[i].Pos = new Vector2((i - (spare.Count - 1) * .5f) * .062f, -.15f + (i % 2) * .012f); All.Add(spare[i]); } Ptr = new Vector2(0, -.02f);
        }
        public Fuse In(int slot) { foreach (var f in All) if (f.Slot == slot) return f; return null; }
        public bool Good(int slot) { var f = In(slot); return f != null && f != Grab && !f.Blown && f.Rating == Need[slot]; }
        public override float Progress => Done ? 1 : fixedCount / (float)(bad + (HasMain ? 1 : 0));
        protected override void Step(float dt, in MgInput i)
        {
            if (HasMain) { bool on = i.Held && Grab == null && Vector2.Distance(Ptr, MainPos) < .05f; leverHold = on ? leverHold + dt : 0; if (on && leverHold > .18f && leverHold - dt <= .18f) { if (MainOn) { MainOn = false; Sound("mg_main", .7f, 1.1f); Noise(.2f); Switched(0, false); } else if (AllGood()) { MainOn = true; Sound("mg_main"); Noise(.35f); Switched(0, true); Finish(); return; } else Mistake("mg_trip", .8f, true); } }
            if (i.Down) { Fuse b = null; float bd = Near; foreach (var f in All) { if (f.Gone) continue; float m = Vector2.Distance(Ptr, f.Pos); if (m < bd) { bd = m; b = f; } } if (b != null) { if (HasMain && MainOn && b.Slot >= 0) Mistake("mg_spark", .6f, true); else if (b.Slot >= 0 && !b.Blown) Sound("mg_knob"); else { Grab = b; Sound(b.Slot >= 0 ? "mg_fuse_pull" : "mg_grab"); } } }
            foreach (var f in All) { if (f.Gone) continue; f.Pos = Vector2.Lerp(f.Pos, f == Grab ? Ptr : f.Home, 1 - Mathf.Exp(-dt * (f == Grab ? 30 : 12))); }
            if (Grab != null && Clear(Ptr, Grab)) { Grab.Slot = -1; } // out of the clips once it has been pulled clear
            if (Grab == null || (i.Held && !i.Away)) return; var g = Grab; Grab = null; if (i.Away) { if (g.Slot < 0 && g.Blown) Trash(g); else Sound("mg_drop", .6f); return; }
            int s = -1; for (int k = 0; k < Need.Length; k++) if (Vector2.Distance(Ptr, SlotPos[k]) < Near * 1.1f) s = k; var held = s >= 0 ? In(s) : null;
            if (g.Blown && g.Slot < 0 && s < 0) { Trash(g); return; }
            if (s < 0 || held != null) { Sound("mg_drop", .7f); return; }
            if (g.Blown) { Sound("mg_drop", .7f); return; }
            if (g.Rating != Need[s]) { Mistake("mg_fuse_blow", .8f, true); return; }
            g.Slot = s; g.Home = SlotPos[s]; fixedCount++; Sound("mg_fuse_in"); Noise(.1f); StepDone(fixedCount, bad + (HasMain ? 1 : 0)); if (!HasMain && AllGood()) Finish();
        }
        static bool Clear(Vector2 p, Fuse x) => x.Slot >= 0 && Vector2.Distance(p, x.Home) > .05f;
        void Trash(Fuse f) { f.Gone = true; Sound("mg_drop"); Noise(.06f); }
        public bool AllGood() { for (int k = 0; k < Need.Length; k++) if (!Good(k)) return false; return true; }
        protected override void Auto(ref MgInput o)
        {
            if (HasMain && MainOn || HasMain && AllGood()) { o.Held = Reach(ref o, MainPos) && leverHold < .3f; return; }
            if (Grab != null) { if (Grab.Blown) { o.Held = !Reach(ref o, new Vector2(-.18f, -.04f)); return; } int s = -1; for (int k = 0; k < Need.Length; k++) if (In(k) == null && Need[k] == Grab.Rating) s = k; o.Held = !Reach(ref o, SlotPos[Mathf.Max(0, s)]); return; }
            foreach (var f in All) if (f.Slot >= 0 && f.Blown) { o.Held = Reach(ref o, f.Pos); return; }
            for (int k = 0; k < Need.Length; k++) if (In(k) == null) foreach (var f in All) if (!f.Gone && !f.Blown && f.Slot < 0 && f.Rating == Need[k]) { o.Held = Reach(ref o, f.Pos); return; }
        }
        public override string Clue => string.Join(" ", Need);
    }

    /// <summary>There is not enough power for everybody. Level 1 and 2: get under the red line. Level 3: two legs that must both carry their share, and shops that must stay lit.</summary>
    public sealed class Breakers : MgLogic
    {
        public override MinigameKind Kind => MinigameKind.Breakers; public readonly int N; public readonly int[] Amps, Leg; public readonly bool[] Keep; public readonly Vector2[] Pos; public readonly float Limit; public bool Legs => Level == 3; public float Main, NeedleA, NeedleB; public bool MainOn; public readonly int[] Solution; readonly Vector2 mainPos = new(.175f, -.02f); public Vector2 MainPos => mainPos; float idle, lockout; public readonly int Target = -1; public const float IdleOff = 40f;
        public Breakers(int level, Difficulty d, int seed) : base(level, d, seed)
        {
            N = Level == 1 ? 3 : 8; Amps = new int[N]; Leg = new int[N]; Keep = new bool[N]; Solution = new int[N]; Pos = new Vector2[N];
            if (Level == 1) { Limit = 25; Target = Rng.Next(3); for (int i = 0; i < N; i++) { Amps[i] = i == Target ? 20 : 10; Leg[i] = i == Target ? 0 : 1; Solution[i] = i == Target ? 1 : 0; } Keep[Target] = true; }
            else if (Level == 2) { Limit = 40; for (int i = 0; i < N; i++) { Amps[i] = Cabinets[i]; Leg[i] = 1; } int sum = 0; var o = new List<int>(); for (int i = 0; i < N; i++) o.Add(i); Shuffle(o); foreach (int i in o) if (sum + Amps[i] <= Limit) { sum += Amps[i]; Solution[i] = 1; } }
            else
            {
                Limit = 40; int[] sum = { 0, 0, 0 }; for (int i = 0; i < N; i++) { int leg = i < 5 ? 1 + i % 2 : 0; Amps[i] = 5 * Rng.Next(2, i < 5 ? 4 : 5); if (leg > 0 && sum[leg] + Amps[i] > Limit) Amps[i] = 10; Solution[i] = leg; Keep[i] = leg > 0; sum[leg] += Amps[i]; Leg[i] = 1; }
                for (int i = N - 1; i > 0; i--) { int k = Rng.Next(i + 1); (Amps[i], Amps[k]) = (Amps[k], Amps[i]); (Solution[i], Solution[k]) = (Solution[k], Solution[i]); (Keep[i], Keep[k]) = (Keep[k], Keep[i]); }
            }
            for (int i = 0; i < N; i++) Pos[i] = N == 3 ? new Vector2(-.05f, .1f - i * .085f) : new Vector2(i % 2 == 0 ? -.125f : .015f, .125f - i / 2 * .082f); Ptr = new Vector2(0, -.02f);
        }
        /// <summary>What stands on the eight machines of the arcade (c2_07_cab_01 to _08). The board cannot say anything else.</summary>
        public static readonly int[] Cabinets = { 14, 9, 12, 8, 11, 7, 13, 10 };
        /// <summary>Args.Code: how he finds the board, one digit for each switch. '0' is off already: by his own hand, before he died here.</summary>
        public Breakers Found(string code) { if (Level == 2 && code != null && code.Length == N) for (int i = 0; i < N; i++) if (code[i] == '0') Leg[i] = 0; return this; }
        public float Load(int leg) { float s = 0; for (int i = 0; i < N; i++) if (Leg[i] == leg) s += Amps[i]; return s; }
        public bool Balanced { get { if (Load(1) > Limit || (Legs && Load(2) > Limit)) return false; for (int i = 0; i < N; i++) if (Keep[i] && Leg[i] == 0) return false; return true; } }
        public override float Progress { get { float over = Mathf.Max(0, Load(1) - Limit) + Mathf.Max(0, Load(2) - Limit), keep = 0; for (int i = 0; i < N; i++) if (Keep[i] && Leg[i] == 0) keep++; return Done ? 1 : .9f * Mathf.Clamp01(1 - over / 60f - keep * .2f); } }
        protected override void Step(float dt, in MgInput i)
        {
            NeedleA += (Load(1) - NeedleA) * (1 - Mathf.Exp(-dt * 7)); NeedleB += (Load(2) - NeedleB) * (1 - Mathf.Exp(-dt * 7)); lockout -= dt; idle += dt;
            if (i.Down) for (int k = 0; k < N; k++) if (Mathf.Abs(Ptr.x - Pos[k].x) < .064f && Mathf.Abs(Ptr.y - Pos[k].y) < .034f) { bool was = Leg[k] != 0; Leg[k] = (Leg[k] + 1) % (Legs ? 3 : 2); idle = 0; Sound("mg_breaker", 1, 1 + (k % 3) * .03f); Noise(.14f); if (was != (Leg[k] != 0)) Switched(k, Leg[k] != 0); break; }
            if (Level == 2 && idle > IdleOff) { idle = 0; for (int k = 0; k < N; k++) if (Leg[k] != 0) { Leg[k] = 0; Sound("mg_breaker", .8f, .92f); Switched(k, false); break; } } // the cabinets time out by themselves
            bool pull = i.Held && !i.Away && lockout <= 0 && Vector2.Distance(Ptr, mainPos) < .06f; Main = Mathf.Clamp01(Main + dt * (pull ? 2.1f : -4f)); if (Main < 1) return;
            if (Balanced) { MainOn = true; Sound("mg_main"); Noise(.5f); StepDone(1, 1); Finish(); } else { Mistake("mg_trip", 1f, true); Main = 0; lockout = .7f; }
        }
        protected override void Auto(ref MgInput o)
        {
            if (press) { press = false; return; } // release between two presses
            for (int k = 0; k < N; k++) if (Leg[k] != Solution[k] && (Level != 2 || Load(1) > Limit)) { if (Level == 2 && Leg[k] == 0) continue; if (Reach(ref o, Pos[k])) { o.Held = true; press = true; } return; }
            o.Held = Reach(ref o, mainPos) || Main > 0;
        }
        bool press;
        public override string Clue { get { var s = ""; for (int i = 0; i < N; i++) s += (i > 0 ? " " : "") + Amps[i] + (Keep[i] ? "!" : ""); return s; } }
    }

    /// <summary>A hand wheel, a needle with a mind of its own, and a band to keep it in.</summary>
    public sealed class Valve : MgLogic
    {
        public override MinigameKind Kind => MinigameKind.Valve; int squeal; public float Angle, Pressure = .12f, Centre, Width, Held01, Relief; public int Stage; public readonly int Stages; public bool Grabbed; float lastAng, phase, tick, velocity; readonly float need; const float Turns = 2.2f;
        public Valve(int level, Difficulty d, int seed) : base(level, d, seed) { Stages = Level == 3 ? 2 : 1; need = Level == 1 ? 3f : 4f; Width = Pick(.17f, .125f, .095f) - (Level - 1) * .012f; Next(); phase = R(0, 6); Area = new Vector2(.2f, .2f); Ptr = new Vector2(.1f, 0); }
        void Next() { float old = Centre; do Centre = R(.42f, .76f); while (Mathf.Abs(Centre - old) < .15f); }
        public float Open => Mathf.Clamp01(Angle / (Turns * 2 * Mathf.PI)); public bool InBand => Mathf.Abs(Pressure - Centre) <= Width * .5f; public override float Progress => Done ? 1 : (Stage + Held01) / Stages;
        protected override void Step(float dt, in MgInput i)
        {
            phase += dt; float ang = lastAng; bool stick = i.Stick.magnitude > .55f; Vector2 from = stick ? i.Stick : Ptr; bool on = !i.Away && (stick || (i.Held && Ptr.magnitude > .035f)); if (on) { ang = Mathf.Atan2(from.y, from.x); if (!Grabbed) { lastAng = ang; Sound("mg_grab", .7f); } }
            Grabbed = on; float turn = on ? Mathf.DeltaAngle(lastAng * Mathf.Rad2Deg, ang * Mathf.Rad2Deg) * Mathf.Deg2Rad : 0; lastAng = ang; turn = Mathf.Clamp(turn, -9f * dt, 9f * dt); Angle = Mathf.Clamp(Angle - turn, 0, Turns * 2 * Mathf.PI); // clockwise opens the feed
            tick += Mathf.Abs(turn); if (tick > .5f) { tick = 0; if (squeal++ % 3 == 0) Sound("mg_valve", .8f, .92f + Pressure * .3f); Noise(.09f); }
            float drift = Level == 1 ? 0 : Mathf.Sin(phase * .55f) * .026f * Level + Mathf.Sin(phase * 1.7f) * .012f; float want = Mathf.Clamp01(Open * 1.08f + (driftNow = drift * Mathf.Clamp01(Open * 4))); velocity = Mathf.Lerp(velocity, (want - Pressure) * 1.25f, 1 - Mathf.Exp(-dt * 5)); Pressure = Mathf.Clamp01(Pressure + velocity * dt); Relief -= dt;
            if (Pressure > .955f && Relief <= 0) { Relief = 2f; Pressure = .3f; velocity = -.2f; Angle *= .35f; Held01 = 0; Mistake("mg_relief", 1f); }
            if (InBand) { float before = Held01; Held01 += dt / need; if ((int)(before * need) != (int)(Held01 * need)) Sound("mg_knob", .8f, 1 + Held01 * .3f); if (Held01 >= 1) { Stage++; StepDone(Stage, Stages); Held01 = 0; Sound("mg_lock"); if (Stage >= Stages) Finish(); else Next(); } } else Held01 = Mathf.Max(0, Held01 - dt * .35f / need * 2);
        }
        protected override void Auto(ref MgInput o) { float want = (Centre - driftNow) / 1.08f + (Centre - Pressure) * .3f, err = want - Open; auto -= Mathf.Clamp(err * 26f, -6f, 6f) * StepLen; o.Stick = new Vector2(Mathf.Cos(auto), Mathf.Sin(auto)); }
        float auto, driftNow; public override string Clue => $"{Mathf.RoundToInt(Pressure * 100)} {Mathf.RoundToInt((Centre - Width / 2) * 100)} {Mathf.RoundToInt((Centre + Width / 2) * 100)}";
    }

    /// <summary>Twelve worn keys and a display that remembers nothing.</summary>
    public sealed class Keypad : MgLogic
    {
        public override MinigameKind Kind => MinigameKind.Keypad; public const string Layout = "123456789C0E"; static readonly string[] tones = { "keypad_key_10", "keypad_key_1", "keypad_key_2", "keypad_key_3", "keypad_key_4", "keypad_key_5", "keypad_key_6", "keypad_key_7", "keypad_key_8", "keypad_key_9" }; public string Entry = ""; public readonly string Right; public int Pressed = -1; public float PressAge = 9, Message, Lock; public bool Wrong; public readonly bool[] Worn = new bool[10]; /** no code was given by the story: somebody left it on a strip of tape, from level 2 with one digit rubbed out that the worn keys give away */ public readonly string NoteText; public readonly int Smudge = -1; float since; int bad; float autoWait = .3f;
        public Keypad(int level, Difficulty d, int seed, string code) : base(level, d, seed) { bool good = code != null && code.Length is >= 3 and <= 6; if (good) foreach (char c in code) good &= c is >= '0' and <= '9'; Right = good ? code : Rng.Next(1000, 9999).ToString(); if (Level >= 2) foreach (char c in Right) Worn[c - '0'] = true; if (!good) { NoteText = Right; if (Level >= 2) Smudge = Rng.Next(Right.Length); } Area = new Vector2(.13f, .2f); Ptr = new Vector2(0, .03f); }
        public static Vector2 KeyPos(int k) => new((k % 3 - 1) * .062f, .035f - k / 3 * .058f); public override float Progress => Done ? 1 : Entry.Length / (float)Right.Length * .9f;
        protected override void Step(float dt, in MgInput i)
        {
            PressAge += dt; since += dt; Message -= dt; if (Lock > 0) { float b = Lock; Lock -= dt; if ((int)(b / .9f) != (int)(Lock / .9f)) { Sound("mg_lockout", .8f); Noise(.45f); } return; }
            int key = i.Digit is >= 0 and <= 9 ? Layout.IndexOf((char)('0' + i.Digit)) : -1; if (i.Down) for (int k = 0; k < 12; k++) { var p = KeyPos(k); if (Mathf.Abs(Ptr.x - p.x) < .029f && Mathf.Abs(Ptr.y - p.y) < .027f) key = k; }
            if (Level == 3 && Entry.Length > 0 && since > 6f) { Entry = ""; Sound("mg_key_soft", .5f, .6f); since = 0; } // it goes back to sleep
            if (key < 0) return; Pressed = key; PressAge = 0; since = 0; char c = Layout[key]; if (c is 'C' or 'E') Sound("mg_key_soft", 1, c == 'C' ? .85f : .9f); else Sound(tones[c - '0']); /* like a telephone: the ear learns the code too */ Noise(.05f); if (Message > 0) { Message = 0; }
            if (c == 'C') { Entry = ""; return; } if (c != 'E') { if (Entry.Length < Right.Length) Entry += c; if (Entry.Length < Right.Length) return; } if (Entry.Length == 0) return;
            bool ok = Entry == Right; Out.Add(new MgEvent { Kind = MgOut.Code, Name = Entry, I = ok ? 1 : 0 }); if (ok) { Sound("mg_key_ok"); StepDone(1, 1); Finish(); return; }
            Wrong = true; Message = 1.2f; Entry = ""; Mistake("mg_key_wrong", .3f); if (++bad >= 3) { bad = 0; Lock = Pick(3.5f, 5.4f, 7.2f); }
        }
        protected override void Auto(ref MgInput o) { autoWait -= StepLen; if (Lock > 0) return; if (Entry.Length >= Right.Length) return; bool at = Reach(ref o, KeyPos(Layout.IndexOf(Right[Entry.Length]))); if (at && autoWait <= 0) { o.Held = true; autoWait = .16f; } }
        public override string Clue => Right;
    }

    /// <summary>A picture that is almost there. Turn until it holds still. The phone variant is the same search with the whole arm.</summary>
    public sealed class Signal : MgLogic
    {
        public override MinigameKind Kind => MinigameKind.Signal; public readonly bool Phone; public readonly int Knobs; public readonly float[] Value, Target, Drift, Howl; public float Quality, Locked01, HowlFor; public int Active = -1; public Vector2 Sweet; readonly float width; float time, detent, howlRest; const float Need = 2.4f;
        public Signal(int level, Difficulty d, int seed, bool phone) : base(level, d, seed)
        {
            Phone = phone; Knobs = phone ? 0 : Level; width = Pick(.1f, .07f, .052f); Value = new float[Knobs]; Target = new float[Knobs]; Drift = new float[Knobs]; Howl = new float[Knobs];
            for (int i = 0; i < Knobs; i++) { do { Value[i] = R(.1f, .9f); Target[i] = R(.15f, .85f); } while (Mathf.Abs(Value[i] - Target[i]) < .28f); do Howl[i] = R(.05f, .95f); while (Mathf.Abs(Howl[i] - Target[i]) < width * 3 || Mathf.Abs(Howl[i] - Value[i]) < .1f); if (Level == 1) Howl[i] = -9; }
            if (phone) { Area = new Vector2(.3f, .22f); do Sweet = new Vector2(R(-.25f, .25f), R(-.05f, .18f)); while (Sweet.magnitude < .16f); } Ptr = phone ? new Vector2(0, -.08f) : new Vector2(0, -.12f);
        }
        public Vector2 KnobPos(int i) => new((i - (Knobs - 1) * .5f) * .115f, -.15f); public float TargetNow(int i) => Target[i] + Drift[i]; public override float Progress => Done ? 1 : Mathf.Max(Quality * .4f, .4f + Locked01 * .6f * (Quality > .7f ? 1 : .5f));
        protected override void Step(float dt, in MgInput i)
        {
            time += dt; if (!i.Held || i.Away) Active = -1; float q = 1;
            if (Phone) { var s = Sweet + new Vector2(Mathf.Sin(time * .4f), Mathf.Cos(time * .31f)) * .012f; q = Mathf.Exp(-(Ptr - s).sqrMagnitude / (width * width * 1.1f)); if (i.Away) q *= .3f; }
            else
            {
                if (i.Down) { float b = .062f; for (int k = 0; k < Knobs; k++) { float m = Vector2.Distance(Ptr, KnobPos(k)); if (m < b) { b = m; Active = k; } } if (Active >= 0) Sound("mg_grab", .5f); }
                if (Active >= 0) { float mv = (i.Move.x + i.Move.y * .35f) * 1.9f; Value[Active] = Mathf.Clamp01(Value[Active] + mv); detent += Mathf.Abs(mv); if (detent > .035f) { detent = 0; Sound("mg_knob"); } Ptr = KnobPos(Active); }
                bool howl = false; for (int k = 0; k < Knobs; k++) { Drift[k] = Level == 1 ? 0 : Mathf.Sin(time * (.23f + k * .07f) + k * 2) * width * .55f * (Level - 1); float e = (Value[k] - TargetNow(k)) / width; q *= Mathf.Exp(-e * e * .5f); howl |= Mathf.Abs(Value[k] - Howl[k]) < .022f; }
                howlRest -= dt; HowlFor = howl && howlRest <= 0 ? HowlFor + dt : 0; if (HowlFor > .32f) { HowlFor = 0; howlRest = 2.5f; Mistake("mg_howl", .6f); }
            }
            Quality = Mathf.Lerp(Quality, q, 1 - Mathf.Exp(-dt * 9)); Locked01 = Quality > .72f ? Locked01 + dt / Need : Mathf.Max(0, Locked01 - dt * .8f); if (Locked01 >= 1) { Locked01 = 1; Sound("mg_lock"); StepDone(1, 1); Finish(); }
        }
        protected override void Auto(ref MgInput o)
        {
            if (Phone) { Reach(ref o, Sweet, .3f); return; } int k = 0; float w = 0; for (int j = 0; j < Knobs; j++) { float e = Mathf.Abs(Value[j] - TargetNow(j)); if (e > w) { w = e; k = j; } } if (Active >= 0) { float e = TargetNow(Active) - Value[Active]; if (Mathf.Abs(e) < width * .12f && Active != k) return; o.Held = true; o.Move = new Vector2(Mathf.Clamp(e / 1.9f, -.5f * StepLen, .5f * StepLen), 0); return; } o.Held = Reach(ref o, KnobPos(k));
        }
        public override string Clue => Mathf.RoundToInt(Quality * 100).ToString();
    }

    /// <summary>Push down, let it come up, push down. Hurry and it screams; push at the wrong moment and it slips.</summary>
    public sealed class Crank : MgLogic
    {
        /// <summary>Args.Code: the grille of a shop, or a chain instead of a handle. Both show a real door while it moves, so nothing of them is kept when he lets go.</summary>
        public const string Grille = "grille", Chain = "chain";
        public override MinigameKind Kind => MinigameKind.Crank; public float Phase, Speed, Height, Slip, Strain; public readonly float From, To; public int Streak; public const float Power = .55f; readonly float turns, perStroke; bool wasHeld, noisy, back; float grind, still, lastTurns; public bool Heavy; int turn;
        /// <summary>The front shutter: the dial knows where it stands, where the winding ends and whether the shaft comes back.</summary>
        public readonly IShutter Shaft; public readonly bool Down, OnChain, Live; /** the shaft turns by itself, against him */ public bool RunsBack => back;
        public Crank(int level, Difficulty d, int seed, float from, float to, IShutter shaft = null, string look = null) : base(level, d, seed)
        {
            From = Height = Mathf.Clamp01(from); Down = to < From; To = Down ? Mathf.Clamp01(to) : to <= From ? 1 : Mathf.Clamp01(to); OnChain = look == Chain; Shaft = shaft; Live = shaft != null || look is Chain or Grille; perStroke = Pick(1.5f, 1, 1); // one time round with the arm is one turn on the dial
            if (shaft != null) { From = Height = shaft.Dial.Percent; To = shaft.Dial.Limit / ShutterDial.Full; Down = false; turns = Mathf.Max(1, (shaft.Dial.Limit - shaft.Dial.Turns) / perStroke); lastTurns = shaft.Dial.Turns; } else turns = (Pick(10, 13, 16) + (Level - 1) * 2) * (Down ? .7f : 1);
        }
        public override float Progress => Height; public bool PushNow => Phase < Power; public float Load01 => Mathf.Clamp01(Speed / 1.5f); bool There => Shaft != null ? Shaft.Dial.Done : Down ? Height <= To + 1e-5f : Height >= To - 1e-5f;
        protected override void Step(float dt, in MgInput i)
        {
            if (Shaft != null && Back(dt)) return;
            bool held = i.Held && !i.Away; Slip = Mathf.Max(0, Slip - dt * 1.6f); Strain = Mathf.MoveTowards(Strain, held && PushNow ? 1 : 0, dt * 5); float rate = (Heavy ? .5f : 1f) * (1f + Mathf.Min(Streak, 6) * .07f);
            if (Slip > .35f) { Speed = 0; wasHeld = held; return; }
            if (PushNow)
            {
                Speed = Mathf.MoveTowards(Speed, held ? rate * .85f : -.22f, dt * (held ? 4.5f : 2.2f)); if (Phase <= 0 && Speed < 0) Speed = 0; float p = Phase + Speed * dt; if (p < 0) p = 0; if (p < Power) Phase = p; else { Phase = p; grind = 0; noisy = false; Sound("mg_crank_turn", 1, .9f + Speed * .12f); } if (Speed > 0) Move(Speed * dt / Power);
                if (There) { StepDone(++turn, Mathf.CeilToInt(turns)); Sound("mg_ratchet"); Finish(); return; }
            }
            else
            {
                Speed = Mathf.MoveTowards(Speed, Mathf.Max(.75f, rate), dt * 4); if (held && Assist) held = false; grind = held ? grind + dt : 0; if (held && Phase > .72f && Phase < .93f && !noisy) noisy = true;
                if (grind > Pick(.3f, .22f, .16f)) { Slip = 1; Streak = 0; if (Shaft == null) Height = Down ? Mathf.Min(From, Height + .012f) : Mathf.Max(From, Height - .012f); Phase = 0; Speed = 0; grind = 0; Heavy = false; Mistake("mg_crank_slip", .95f); return; } // the pawl misses its tooth
                Phase += Speed * dt; if (Phase >= 1) { Phase -= 1; Streak++; turn++; Sound("mg_ratchet", .7f + Load01 * .3f, .95f + Streak * .01f); Noise(.3f + .35f * Load01); StepDone(turn, Mathf.CeilToInt(turns)); Heavy = Level == 3 && Rng.Next(3) == 0; }
            }
            wasHeld = held;
        }
        /// <param name="stroke">part of one stroke</param>
        void Move(float stroke)
        {
            if (Shaft == null) { Height = Down ? Mathf.Max(To, Height - stroke / turns) : Mathf.Min(To, Height + stroke / turns); return; }
            Shaft.Wind(stroke * perStroke); Height = Shaft.Dial.Percent; lastTurns = Shaft.Dial.Turns;
        }
        /// <summary>At the end of the slack the shaft comes back round. His hands go with it, then he stands there with a dial at 0. Not his mistake.</summary>
        bool Back(float dt)
        {
            var d = Shaft.Dial;
            if (d.RunningBack && !back) { back = true; still = 0; Streak = 0; Slip = 0; Strain = 0; Heavy = false; Sound("mg_crank_slip", .7f, .8f); Noise(.5f); }
            if (!back) return false; Height = d.Percent; Speed = Mathf.Abs(d.Turns - lastTurns) / dt; Phase = Mathf.Repeat(Phase - (lastTurns - d.Turns), 1); if ((int)d.Turns != (int)lastTurns) Sound("mg_ratchet", .45f, .8f); still = Mathf.Abs(d.Turns - lastTurns) < 1e-4f ? still + dt : 0; lastTurns = d.Turns;
            if (!d.RunningBack || still > 4) Finish(false); return true;
        }
        protected override void Auto(ref MgInput o) { o.Held = Phase < Power - .015f; }
        public override string Clue => Mathf.RoundToInt(Shaft != null ? Height * 100 : (Height - From) / (To - From) * 100).ToString();
    }

    /// <summary>The film path, engraved on the side plate: over, under, over. The leader has to pass every roller on the right side.</summary>
    public sealed class Projector : MgLogic
    {
        public override MinigameKind Kind => MinigameKind.Projector; protected override bool Points => true; public readonly int N; public readonly Vector2[] Node; public readonly bool[] Over; public readonly float[] Radius; public readonly bool[] LoopHere; public int Threaded; public bool Grabbed, GateShut, Running; public Vector2 Tip; public float LoopTime, Wrong; public readonly Vector2 GatePos = new(.195f, .02f), MotorPos = new(.195f, -.17f); float press; bool released = true;
        static readonly Vector2[] Path = { new(-.175f, .185f), new(-.07f, .12f), new(.02f, .165f), new(.095f, .075f), new(.09f, -.03f), new(.01f, -.095f), new(-.075f, -.055f), new(-.1f, -.15f), new(-.185f, -.19f) };
        static readonly int[][] Use = { new[] { 0, 1, 3, 5, 8 }, new[] { 0, 1, 2, 3, 4, 6, 8 }, new[] { 0, 1, 2, 3, 4, 5, 6, 7, 8 } };
        public Projector(int level, Difficulty d, int seed) : base(level, d, seed)
        {
            var u = Use[Level - 1]; N = u.Length; Node = new Vector2[N]; Over = new bool[N]; Radius = new float[N]; LoopHere = new bool[N]; for (int i = 0; i < N; i++) { Node[i] = Path[u[i]] + (i is > 0 && i < N - 1 ? new Vector2(R(-.008f, .008f), R(-.008f, .008f)) : Vector2.zero); Radius[i] = i == 0 || i == N - 1 ? .034f : .017f; Over[i] = i > 0 && i < N - 1 && Rng.Next(2) == 0; LoopHere[i] = Level >= 2 && (i == 2 || i == 4); } Over[N - 1] = true; Threaded = 1; Tip = Wrap(0) + new Vector2(.03f, -.015f); Ptr = new Vector2(-.05f, .02f); Area = new Vector2(.24f, .24f);
        }
        /// <summary>Where the film touches roller i.</summary>
        public Vector2 Wrap(int i) => Node[i] + Vector2.up * ((Over[i] ? 1 : -1) * (Radius[i] + .006f));
        public Vector2 Goal(int i) => Node[i] + Vector2.up * ((Over[i] ? 1 : -1) * (Radius[i] + .014f)); public bool AllThreaded => Threaded >= N; public override float Progress => Done ? 1 : (Threaded - 1 + (GateShut ? 1 : 0)) / (N + 1f); public bool Looping => Threaded < N && LoopHere[Threaded] && LoopTime > 0;
        protected override void Step(float dt, in MgInput i)
        {
            Wrong = Mathf.Max(0, Wrong - dt * 2); if (i.Down) released = true; bool held = i.Held && !i.Away;
            if (AllThreaded)
            {
                Tip = Vector2.Lerp(Tip, Wrap(N - 1), 1 - Mathf.Exp(-dt * 10)); if (!i.Down) return;
                if (!GateShut) { if (Vector2.Distance(Ptr, GatePos) < .045f) { GateShut = true; Sound("mg_gate"); Noise(.1f); StepDone(N, N + 1); } } else if (Vector2.Distance(Ptr, MotorPos) < .045f) { Running = true; Sound("mg_breaker", .8f, 1.2f); StepDone(N + 1, N + 1); Finish(); } return;
            }
            if (i.Down && Vector2.Distance(Ptr, Tip) < .045f) { Grabbed = true; Sound("mg_grab", .6f, 1.4f); }
            if (!held && Grabbed) { Grabbed = false; LoopTime = 0; Sound("mg_paper", .4f, 1.3f); }
            var hang = Wrap(Threaded - 1) + new Vector2(.03f, -.02f); Tip = Vector2.Lerp(Tip, Grabbed ? Ptr : hang, 1 - Mathf.Exp(-dt * (Grabbed ? 30 : 6))); if (!Grabbed || !released) return;
            int k = Threaded; if (Vector2.Distance(Ptr, Goal(k)) < .019f) { if (LoopHere[k]) { LoopTime += dt; if (LoopTime < .55f) return; } LoopTime = 0; Threaded++; Sound("mg_film_snap", 1, .9f + k * .04f); StepDone(k, N + 1); if (Threaded == N) { Grabbed = false; Sound("mg_paper", .7f); } return; }
            LoopTime = Mathf.Max(0, LoopTime - dt); for (int j = k + 1; j < N; j++) if (Vector2.Distance(Ptr, Node[j]) < Radius[j] + .004f) { Grabbed = false; Wrong = 1; if (Threaded > 1) Threaded--; Mistake("mg_film_slip", .35f); return; } // skipped a roller: the film jumps off
        }
        protected override void Auto(ref MgInput o)
        {
            if (AllThreaded) { o.Held = Reach(ref o, GateShut ? MotorPos : GatePos) && (press = press > 0 ? 0 : 1) > 0; return; } if (!Grabbed) { o.Held = Reach(ref o, Tip) && Wrong <= 0; return; } o.Held = true;
            var goal = Goal(Threaded); for (int j = Threaded + 1; j < N; j++) { var d = goal - Ptr; float t = Mathf.Clamp01(Vector2.Dot(Node[j] - Ptr, d) / Mathf.Max(1e-6f, d.sqrMagnitude)); var c = Ptr + d * t; float m = Vector2.Distance(c, Node[j]), safe = Radius[j] + .014f; if (m < safe && t > 0 && t < 1) { var side = m > 1e-4f ? (c - Node[j]) / m : Vector2.Perpendicular(d).normalized; goal = Node[j] + side * (safe + .012f); break; } } Reach(ref o, goal, .55f);
        }
        public override string Clue { get { var s = ""; for (int i = 1; i < N; i++) s += Over[i] ? "1" : "0"; return s; } }
    }

    /// <summary>Hold on the beat, let go on the beat. A burger the size of a head, or your own lungs.</summary>
    public sealed class Rhythm : MgLogic
    {
        public override MinigameKind Kind => MinigameKind.Rhythm; public readonly bool Breath; public int Good, Fails, Streak; public readonly int Goal, MaxFails; public float Phase, Period, Judge, LastError; public bool Holding, CountIn = true; bool pressed, released, repOk; float window; int rep; public const float Half = .5f, Verdict = .755f;
        public Rhythm(int level, Difficulty d, int seed, bool breath) : base(level, d, seed) { Breath = breath; Goal = breath ? 5 : 12; MaxFails = breath ? int.MaxValue : 3; Period = breath ? 3.2f : Level == 1 ? 1.6f : Level == 2 ? 1.4f : 1.2f; window = Pick(.17f, .13f, .1f); Phase = Half; }
        public override float Progress => Done && Ok ? 1 : Good / (float)Goal; public float Window => Mathf.Min(.24f, window * (Assist ? 1.8f : 1)); /** -1..1: how full the lungs or the mouth should be now */ public float Ideal => Phase < Half ? Phase / Half : 1 - (Phase - Half) / Half;
        protected override void Step(float dt, in MgInput i)
        {
            Judge = Mathf.Max(0, Judge - dt * 2.5f); bool held = i.Held && !i.Away; float prev = Phase; Phase += dt / Period;
            if (held && !Holding) { float e = Phase > Verdict ? Phase - 1 : Phase; bool ok = Mathf.Abs(e) <= Window; LastError = e; if (Phase > Verdict || Phase < .3f) { pressed = true; repOk = ok; } else if (!Breath) { repOk = false; } Holding = true; if (!Breath) Sound("mg_bite", ok ? 1 : .6f, ok ? 1 : .85f); }
            else if (!held && Holding) { Holding = false; float e = Phase - Half; released = true; if (Assist && Phase < Half) { } else if (Mathf.Abs(e) > Window) repOk = false; LastError = e; }
            if (prev < Half && Phase >= Half && !CountIn) Sound("mg_knob", .5f, 1.2f);
            if (prev < Verdict && Phase >= Verdict) { if (CountIn) { CountIn = false; } else End(); }
            if (Phase >= 1) { Phase -= 1; Sound("mg_knob", .8f, .9f); if (Breath) Period = Mathf.Min(5f, Period + .3f); } // every cycle a little slower
        }
        void End()
        {
            rep++; bool ok = pressed && released && repOk && !Holding; pressed = released = false; repOk = false; Judge = 1;
            if (ok) { Good++; Streak++; StepDone(Good, Goal); if (Good >= Goal) Finish(); return; } Streak = 0; Fails++; if (Breath) return; Mistake("mg_choke", .25f); if (Fails >= MaxFails) Finish(false);
        }
        protected override void Auto(ref MgInput o) { float p = Phase + StepLen / Period; if (p >= 1) p -= 1; o.Held = p < Half; }
        public override string Clue => $"{Good}/{Goal}";
    }
}
