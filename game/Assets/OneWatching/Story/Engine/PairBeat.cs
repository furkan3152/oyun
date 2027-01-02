using System;
using UnityEngine;
namespace OneWatching
{
    /// <summary>A scene for two, in numbered steps. Every step can be begun from nothing but G.Coop.State: that is how a friend comes back in the middle. The step is saved on both machines before anybody has turned round.</summary>
    public sealed class PairBeat
    {
        public string Id; public bool Checkpoint; /** the step of the plan the building stands in: "c3.08" */ public string Building;
        /// <summary>The whole place at this step, on both machines, from the state alone. 0 = the beginning, Steps.Length = everything is done.</summary>
        public Action<StoryContext, int> Setup; public PairStep[] Steps = Array.Empty<PairStep>(); /** flags later scenes need: as in every beat */ public Action<StoryContext> End; public Action<StoryContext> Assume;
        public static implicit operator Beat(PairBeat p) => new() { Id = p.Id, Checkpoint = p.Checkpoint, Step = p.Building, End = p.End, Assume = p.Assume, Setup = c => p.Setup?.Invoke(c, Mathf.Clamp(c.Two.Step, 0, p.Steps.Length)), Run = c => new PairRun(p).Run(c) };
    }

    /// <summary>One step. With a Job it is over when the job is finished, without one when Over says so. Only one machine decides (c.Decides); the other one hears of it.</summary>
    public sealed class PairStep
    {
        /** line of the goal, or null */ public string Goal; /** both machines: what is put up, moved or said for this step. It is called again after every way back into it */ public Action<StoryContext> Enter;
        /** what each of them sees and hears of it, each on his own machine; ends with the step */ public Func<StoryContext, Awaitable> Danny, Zoe;
        public Func<CoopState, PairJob> Job; /** the two places of the work: anchors, or points */ public string FirstAt, SecondAt; public Func<Vector3> First, Second; /** what the hand does there: a line id */ public string FirstDoes, SecondDoes; public float Reach = 1.3f; /** the first place is Danny's and the second Zoe's; else either may take either */ public bool Halves;
        /** the key thing without which nothing moves (IThings), and where it goes back to by itself */ public string Thing; /** carrying: the way to the goal from here */ public Func<Vector3> Way; /** he is close: fear is not refusal */ public Func<StoryContext, bool> Near;
        /** both machines, for pictures and sounds; the guest a moment later */ public Action<StoryContext, JobCue> Cue; /** without a Job. Asked where it is decided */ public Func<StoryContext, bool> Over; /** once, where it is decided, before the next step is saved: what the state has to know */ public Action<StoryContext, CoopState> Done;
    }

    /// <summary>Plays a PairBeat. One loop on both machines: the state says which step it is, whoever decides moves it on.</summary>
    public sealed class PairRun
    {
        public const string Helper = "pair_helper"; readonly PairBeat beat; public PairRun(PairBeat b) { beat = b; }
        // On the other machine the state may already speak of the next scene: this one is over then, and the runner is told so by the net
        int Now(StoryContext c) => c.Two.Beat == c.S.Beat.Id || c.Decides ? c.Two.Step : -1;
        public async Awaitable Run(StoryContext c)
        {
            c.OnLeave(() => { if (G.Coop is { } o) { o.StandAt = null; o.Hauling = false; } if (G.Authority) G.Enemies?.Despawn(Helper); });
            while (true) { int n = Now(c); if (n >= 0 && n < beat.Steps.Length) { await Play(c, beat.Steps[n], n); continue; } if (c.Decides) return; await c.Frame(); }
        }
        async Awaitable Play(StoryContext c, PairStep s, int n)
        {
            if (s.Goal != null) c.Objective(s.Goal); s.Enter?.Invoke(c); var night = c.Two; var job = s.Job != null ? night.Begin(s.Job(night)) : null; if (job == null && c.Decides) night.Job = null; bool places = s.First != null || s.FirstAt != null;
            using var a = places ? Spot(s, 0) : null; using var b = places ? Spot(s, 1) : null; int me = (int)Side.Role; using var goal = places ? new StoryContext.GoalScope(c.S, new BotGoal { Kind = "hold", Id = (me == 0 ? a : b).Id, Target = (me == 0 ? a : b).Focus, Radius = 1f, Travels = true }) : default; var half = me == 1 ? s.Zoe : s.Danny; using var mine = half != null ? c.BesideUntil(half) : null;
            try
            {
                while (Now(c) == n)
                {
                    bool over; if (job != null) { if (!ReferenceEquals(night.Job, job)) job = night.Begin(s.Job(night)); var cue = Work(c, s, job, a, b); if ((cue & JobCue.Step) != 0) c.S.Progress(); if (cue != JobCue.None) s.Cue?.Invoke(c, cue); over = job.Finished; } else over = c.Decides && (s.Over == null || s.Over(c));
                    if (over && c.Decides) { s.Done?.Invoke(c, night); if (G.Coop is { State: not null } o) o.StepTo(n + 1); else night.Enter(night.Beat, n + 1); if (Now(c) == n) await c.Frame(); } else await c.Frame();
                }
            }
            finally { if (G.Coop is { } o) { o.StandAt = null; o.Hauling = false; } a?.LetGo(); b?.LetGo(); if (s.Goal != null) c.Done(); }
        }
        static Vector3 Place(PairStep s, int i) => (i == 0 ? s.First : s.Second)?.Invoke() ?? StoryContext.Pos(i == 0 ? s.FirstAt : s.SecondAt);
        StorySpot Spot(PairStep s, int i) { string does = i == 0 ? s.FirstDoes : s.SecondDoes; return new StorySpot($"{beat.Id}_{(i == 0 ? "first" : "second")}", () => Place(s, i) + Vector3.up * 1.1f, () => does != null ? StoryContext.T(does) : null) { Once = false, NeedsHands = s.Way != null, Only = s.Halves ? (CoopRole)i : null }.Add(); }

        JobCue Work(StoryContext c, PairStep s, PairJob job, StorySpot a, StorySpot b)
        {
            var o = G.Coop; var stands = o?.Standing; bool two = o is { PartnerConnected: true } or { Link: CoopLink.Reconnecting }; var him = two ? o.PartnerInfo : default; int me = (int)Side.Role; bool places = a != null, grips = places && (a.Gripped || b.Gripped); if (o != null) o.Hauling = grips;
            bool here = o is not { Caught: true } && G.Player is { Dead: false } && o?.Away(Side.Role) != true, his = two && stands == null && !him.Away && !him.Caught && !him.Dead; /* a line that stutters is not a refusal, and nobody steps in for it at once */ Vector3 first = places ? Place(s, 0) : default, second = places ? Place(s, 1) : default; Vector3? mine = here && grips ? c.Me : null, theirs = his && !him.Absent && him.Haul ? him.Position : null;
            var at = places ? PairHands.At(me == 0 ? mine : theirs, me == 0 ? theirs : mine, first, second, Mathf.Max(s.Reach + .6f, StorySpot.Arm) /* whoever could take hold of it holds it: a hand that is closed on the thing and does not count is the worst there is */, s.Halves && his) : default; if (o != null) o.StandAt = at.free < 0 ? null : at.free == 0 ? first : second;
            var help = stands != null || o is { Solo: true } ? stands : Figure(c, job, at.free < 0 ? null : at.free == 0 ? first : second); Vector3 chest = help ? help.position + Vector3.up * 1.2f : default; var way = s.Way?.Invoke() ?? Vector3.zero; Vector3 wish = o?.MyWish ?? Vector3.zero;
            var x = new JobHand { Here = here, At = me == 0 ? at.danny : at.zoe, SeesHelper = help && o?.EyesShut != true && G.Player != null && G.Player.InGaze(chest, 30f), Holds = s.Thing != null && G.Things != null && G.Things.Has(s.Thing), Wish = PairHands.Along(wish, way) };
            var y = new JobHand { Here = his, At = me == 0 ? at.zoe : at.danny, SeesHelper = help && two && o.PartnerInGaze(chest, 30f), Holds = s.Thing != null && two && G.Things?.Where(s.Thing) == ThingAt.Other, Wish = PairHands.Along(him.Wish, way) };
            var cue = o != null ? o.Work(job, c.Dt, me == 0 ? x : y, me == 0 ? y : x, s.Near?.Invoke(c) == true) : job.Tick(c.Dt, x, y, s.Near?.Invoke(c) == true);
            if ((cue & JobCue.ThingBack) != 0 && s.Thing != null && c.Decides) G.Things?.Place(s.Thing); return cue; // it stands at its place again, whoever had it
        }
        /// <summary>The friend is here and does not help: a figure from the building does his half. It comes and goes only when nobody looks.</summary>
        static Transform Figure(StoryContext c, PairJob job, Vector3? free)
        {
            var e = G.Enemies; if (e == null) return null; var m = e.Mannequin(Helper); bool Seen(Vector3 at) { for (float h = .4f; h < 1.8f; h += .6f) if (G.Player != null && G.Player.Sees(at + Vector3.up * h, .04f) || G.Coop is { PartnerConnected: true } o && o.PartnerSees(at + Vector3.up * h)) return true; return false; }
            if (c.Decides) { if (job.Helper && m == null && free is { } p && !Seen(p)) { var d = c.Me - p; m = e.SpawnMannequin(Helper, p, Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg, "reach"); if (m != null) { m.State = MannequinState.Prop; m.Lethal = false; } } else if (!job.Helper && m != null && m.Transform && !Seen(m.Transform.position)) { e.Despawn(Helper); m = null; } } return m != null && m.Transform ? m.Transform : null;
        }
    }

    public sealed partial class StoryContext
    {
        static CoopState alone; CoopState Alone() { string at = S.Beat?.Id ?? ""; if (alone == null || alone.Beat != at && !at.StartsWith("co", StringComparison.Ordinal)) alone = new CoopState(); alone.Enter(at, alone.Beat == at ? alone.Step : 0); return alone; } /** the night for two: what a scene builds itself from */ public CoopState Two => G.Coop?.State ?? Alone(); /** this machine decides: the state is written here and nowhere else */ public bool Decides => G.Authority;
    }
}
