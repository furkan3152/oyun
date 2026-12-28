using System;
using UnityEngine;
namespace OneWatching
{
    // co3.01. The drum stands further on than they left it. A door is held, a cone is put aside, the light is on where they have to go, and for two minutes nothing moves.
    public sealed partial class CoopNight3
    {
        /* made when it is first asked for: the places of another file are still empty while this one is set up */ static DrumWay ladderWay; static DrumWay toLadder => ladderWay ??= new(WayDrum); const int MovedIt = 1, Easy = 2, TagRead = 4; const float DoorAt = 21.5f; static readonly string[] helpers = { "third_door" };
        static Beat Helps() => new PairBeat
        {
            Id = "co3.01_he_helps", Checkpoint = true, Building = "c4.09", Setup = HelpsSetup, End = c => Gone(helpers), Assume = c => { if (!c.Decides) return; c.Two.Put(TheDrum, new ThingPlace(RopeFoot)); },
            Steps = new[]
            {
                new PairStep
                {
                    Goal = "co3_01_ui_02", Job = night => new PairJob("third_drum", toLadder.Steps, toLadder.StepSeconds, JobKind.Carry, refusals: night.Refusals), First = () => End3(1f), Second = () => End3(-1f), FirstDoes = "co2_04_ui_02", SecondDoes = "co2_04_ui_02", Reach = 1.5f, Way = () => drumWay,
                    Enter = c => Put3(toLadder.At(c.Two.Job?.Work ?? 0f)), Danny = c => Carry(c, toLadder), Zoe = c => Carry(c, toLadder), Done = (c, night) => { night.Put(TheDrum, new ThingPlace(RopeFoot)); Free(c, night); night.Rest = "home_entry"; }
                }
            }
        };
        static Vector3 drumAt, drumWay = Vector3.forward; static Vector3 End3(float side) => drumAt + drumWay * (side * PairCarry.Drum * .5f); static void Put3((Vector3 pos, Vector3 way) p) { drumAt = p.pos; drumWay = p.way; }

        static void HelpsSetup(StoryContext c, int step)
        {
            Begin(c, "gallery_n", MusicState.None); Put3(toLadder.At(c.Two.Job?.Work ?? 0f)); Here(c, drumAt - drumWay * 1.5f, Yaw(Vector3.zero, drumWay)); HeGoes(); if (c.Decides) { G.Enemies?.CalmAll(); c.Two.Set("straps", 0); } G.Things?.Take(Crank); G.World?.PullLadder("ladder_home");
            foreach (var d in new[] { "d_cinema", "d_cin_rear", "d_home_f" }) G.World?.Door(d)?.Open(c.Loading ? 0f : .1f); foreach (var z in new[] { "cinema_foyer", "cinema", "svc_f_n", "home_floor" }) c.Power(z, .42f, 1.5f); // the light is already on, all the way
            if (G.World?.Prop("cone_3") is { } cone) { cone.transform.position = Cone; } Figure(c, helpers[0], HoldsDoor, Yaw(HoldsDoor, F(-13f, -27f)), "reach");
            Voices(c, (MovedIt, L("co3_01_danny_04", "co3_01_zoe_04")), (Easy, L("co3_01_zoe_05", "co3_01_danny_05"))); Hears(c, null); DrumBody(c, toLadder);
        }
        /// <summary>The drum as this machine shows it: the tag on top, wiped clean, and the crank across it like a pen on a form.</summary>
        static void DrumBody(StoryContext c, DrumWay way)
        {
            var hold = Holder(c, "drum_3", drumAt); var g = Thing(c, "drum_winch", drumAt, 0f, "drum3"); if (g) { g.transform.SetParent(hold, true); } float top = g ? Mathf.Max(.4f, Bounds_(g).max.y - drumAt.y) : .8f;
            var tag = Thing(c, "tag_winch", drumAt + Vector3.up * (top + .01f), 0f, "tag3", "note_phonebill"); if (tag) { tag.transform.rotation = Quaternion.Euler(90f, 20f, 0f); tag.transform.SetParent(hold, true); } var crank = Thing(c, Crank, drumAt + Vector3.up * (top + .04f), 65f, "crank3"); if (crank) crank.transform.SetParent(hold, true);
            Place(c, "third_tag", () => hold ? hold.position + Vector3.up * (top + .05f) : drumAt, "co1_08_ui_06", used: _ => { c.Sfx("tag_turn", drumAt + Vector3.up, .8f); G.UI?.ShowNote("co1_08_note_01"); Say(c, MovedIt); });
            c.Beside(async b => { float up = 0f; var yaw = Quaternion.LookRotation(drumWay); while (hold) { if (b.Two.Job is { } j && b.Two.Beat == b.S.Beat.Id) { var p = way.At(j.Work); drumAt = Flat(p.pos, drumAt) > 3f ? p.pos : Vector3.MoveTowards(drumAt, p.pos, 2.4f * b.Dt); drumWay = Vector3.Slerp(drumWay, p.way, 1f - Mathf.Exp(-4f * b.Dt)).normalized; } bool two = Lifts(0) && Lifts(1); up = Mathf.MoveTowards(up, two ? .16f : 0f, b.Dt * 1.2f); yaw = Quaternion.Slerp(yaw, Quaternion.LookRotation(drumWay), 1f - Mathf.Exp(-6f * b.Dt)); hold.SetPositionAndRotation(drumAt + Vector3.up * up, yaw); await b.Frame(); } });
        }
        /** he has hold of it, or the figure that does his half has */ static bool Lifts(int who) => who == I ? Holds(I) : Two ? Him.Haul && !Him.Absent : G.Coop?.Standing && Close(G.Coop.Standing.position, drumAt, 1.8f);
        /// <summary>Both machines: what the arms feel. Nothing out there hears it: tonight, for two minutes, a bump is only a bump.</summary>
        static async Awaitable Carry(StoryContext c, DrumWay way)
        {
            c.ObjectiveAt("co3_01_ui_02", RopeFoot); var carry = new PairCarry(PairCarry.Drum); float walked = 0f, apart = 0f; if (Auto) c.Beside(DrumBot3);
            while (true)
            {
                var job = c.Two.Job; if (job == null) { await c.Frame(); continue; } float m = way.Metres(job.Work); bool a = Lifts(0), b = Lifts(1), mine = Lifts(I); Vector3 me = G.Coop?.MyWish ?? Vector3.zero, him = Two ? Him.Wish : me; carry.Tick(c.Dt, a, b, I == 0 ? me : him, I == 0 ? him : me, drumWay, out var cue);
                if (mine && G.Player != null) { int end = Flat(c.Me, End3(1f)) <= Flat(c.Me, End3(-1f)) ? 1 : -1; var to = drumAt + drumWay * (end * (PairCarry.Drum * .5f + .32f)) - c.Me; to.y = 0f; float off = to.magnitude; if (off > PairCarry.Slack) G.Player.Pull(to / off * Mathf.Min(PairCarry.PullMax, (off - PairCarry.Slack) * 6f)); }
                if ((cue & CarryCue.Lifted) != 0) c.Sfx("drum_lift", drumAt, .8f); if ((cue & CarryCue.SetDown) != 0) c.Sfx("drum_set", drumAt, .8f); if ((cue & CarryCue.Knock) != 0) { c.Sfx("drum_knock", drumAt, .9f); G.Player?.Shake(.05f, .15f); } if ((cue & CarryCue.Dropped) != 0) { c.Sfx("drum_drop", drumAt); if (mine) G.Player?.Shake(.12f, .3f); }
                if (c.Decides) { walked += c.Dt; if (walked > 6f || m > 2f) Say(c, MovedIt); if (m > DoorAt + 2.5f) Say(c, Easy); if (Alone && !a && !b && m < way.Length - 1f) { apart = Seen(drumAt) ? 0f : apart + c.Dt; if (apart > .6f) { float to = m < DoorAt - 1f ? DoorAt - .5f : way.Length - .8f; if (Flat(c.Me, way.At(way.Work(m)).pos) < 7f) job.Set(way.Work(Mathf.Min(to, m + c.Dt * 1.5f))); } } } // alone: it rolls ahead of him while he does not look, and waits at the door
                await c.Frame();
            }
        }
        static async Awaitable DrumBot3(StoryContext c) { StoryContext.GoalScope g = default; bool any = false; try { while (true) { if (any) g.Dispose(); g = c.Goal("hold", c.S.Beat.Id + (I == 0 ? "_first" : "_second"), End3(I == 0 ? 1f : -1f) + Vector3.up * 1.1f, 1.4f); any = true; await c.Wait(.4f); } } finally { if (any) g.Dispose(); } }
    }
}
