using UnityEngine;
namespace OneWatching
{
    // co1.03: a mattress, two pairs of arms, and left and right.
    public sealed partial class CoopNight1
    {
        static readonly string[] Camps = { "camp_sofa", "camp_pit", "camp_row" }; const float NearCamp = 2f, LongEnough = 90f; static readonly Vector3 Leaning = P(-4.5f, 5f, -48.7f);
        static Beat Camp()
        {
            float idle = 0f; string camp = null; Vector3 last = default; float moved = 0f;
            return new PairBeat
            {
                Id = "co1.03_make_camp", Checkpoint = true, Building = "c1.09", Setup = CampSetup,
                Steps = new[]
                {
                    new PairStep
                    {
                        Enter = c => { idle = moved = 0f; camp = null; last = c.Two.Thing(Mattress)?.Pos ?? Leaning; c.Objective("co1_03_ui_02", null, "co1_03_ui_02_hint"); }, Danny = Carry, Zoe = Carry,
                        // near one of the three it is a camp. Nobody carries: then they sleep on the sofa, and nobody says anything
                        Over = c =>
                        {
                            var at = c.Two.Thing(Mattress)?.Pos ?? Leaning; moved += c.Dt; if (Holds(0) || Holds(1)) { idle = 0f; if ((at - last).sqrMagnitude > .04f) { last = at; moved = 0f; } } else idle += c.Dt; foreach (var id in Camps) if (Close(at, StoryContext.Pos(id), NearCamp)) { camp = id; return true; } return idle > LongEnough || moved > LongEnough * 2f;
                        },
                        Done = (c, night) => { night.Rest = camp ?? Camps[0]; var to = StoryContext.At(night.Rest); if (camp == null) night.Put(Mattress, new ThingPlace(to.Pos + to.Forward * 1.1f, to.Yaw + 90f, -1)); c.Done(); }
                    },
                    Scene(null, async c => { c.Sfx(Kit.Sound("mattress_dip", "bag_drop"), c.Two.Thing(Mattress)?.Pos ?? c.Me, .6f); await c.Wait(2.5f); })
                }
            };
        }
        static void CampSetup(StoryContext c, int step) { c.Stage(new Stage { At = "home_cross", Light = LightPreset.ClosedNight, Music = MusicState.NightFun, Viewers = 31 }); c.Allow(); G.World?.OwnPower("lamp_home_", true); for (int i = 1; i <= LampRound.Rooms; i++) G.World?.SetLamps(LampOf(i), i == 15, "player"); if (step > 0) Lay(c); }

        /// <summary>The thing itself: a model when there is one, else the size of one.</summary>
        static Transform Body(StoryContext c)
        {
            var g = G.World?.Prop("first_mattress"); if (g) return g.transform; g = Kit.Thing(c, "mattress", Leaning, 0f, "first_mattress"); return g ? g.transform : Kit.Plank(c, "first_mattress", Leaning, new Vector3(.2f, .9f, 1.9f), new Color(.78f, .76f, .7f), .05f);
        }
        /// <summary>Flat on the floor of the camp, for every scene that comes back there.</summary>
        static void Lay(StoryContext c) { if (c.Two.Thing(Mattress) is not { } at) return; var t = Body(c); t.SetPositionAndRotation(at.Pos + Vector3.up * .12f, Quaternion.Euler(0f, at.Yaw, 90f)); }

        static async Awaitable Carry(StoryContext c)
        {
            var o = G.Coop; var body = Body(c); var carry = new PairCarry(PairCarry.Mattress); var from = c.Two.Thing(Mattress); Vector3 at = from?.Pos ?? Leaning; float yaw = from?.Yaw ?? 0f, told = 0f, both = 0f, rub = 0f, was = at.y; bool ran = true, bot = false, slid = false;
            Vector3 End(int i) => at + Quaternion.Euler(0f, yaw, 0f) * Vector3.forward * (i == 0 ? .95f : -.95f) + Vector3.up * .55f; int Free() { bool one = Flat(End(0), c.Me) < Flat(End(1), c.Me); if (Pair && Him.Haul) one = Flat(End(0), Him.Position) > Flat(End(1), Him.Position); return one ? 0 : 1; }
            using var spot = new StorySpot("first_mattress", () => End(Free()), () => StoryContext.T("co1_03_ui_03")) { Once = false, NeedsHands = true, Range = 2f }.Add(); c.OnLeave(() => { if (o != null) o.Hauling = false; }); c.Beside(async b => { await b.Until(() => both > 5f); await Bark(b, "co1_03_danny_03", "co1_03_zoe_03", "co1_03_danny_04", "co1_03_zoe_04"); });
            while (true)
            {
                // the automatic player takes hold once and walks to the front row, as if his hand had stayed closed
                if (Kit.Bot) { if (bot && Flat(at, c.Me) > 3.5f) bot = false; /* no arm is that long: he went somewhere else */ bot |= spot.Gripped || Flat(End(Free()), c.Me) < 1.5f && Mathf.Abs(at.y - c.Me.y) < 1.5f; if (bot) Ev.BotGoal?.Invoke(new BotGoal { Kind = "goto", Id = Camps[2], Target = StoryContext.Pos(Camps[2]), Radius = 1f }); else Ev.BotGoal?.Invoke(new BotGoal { Kind = "hold", Id = spot.Id, Target = spot.Focus, Radius = 1f }); }
                bool mine = Plays(Mine) && (spot.Gripped || bot), his = Plays(1 - Mine) && Him.Haul; if (o != null) o.Hauling = mine; Vector3 me = c.Me, friend = Him.Position, wish = o?.MyWish ?? Vector3.zero; bool danny = Mine == 0;
                carry.Tick(c.Dt, danny ? mine : his, danny ? his : mine, danny ? wish : Him.Wish, danny ? Him.Wish : wish, Vector3.zero, out var cue);
                if (mine == ran) { ran = !mine; c.Allow(run: ran, pose: ran, hide: ran); }
                if (mine && his) { both += c.Dt; var pose = carry.Draw(me, friend, .55f, yaw); at = Vector3.Lerp(at, pose.position - Vector3.up * .55f, 1f - Mathf.Exp(-14f * c.Dt)); yaw = Mathf.LerpAngle(yaw, pose.rotation.eulerAngles.y, 1f - Mathf.Exp(-14f * c.Dt)); G.Player.Pull(carry.Pull(me, friend)); }
                else if (mine || his)
                {
                    // one alone drags it by its edge. It comes along, and everybody hears it
                    Vector3 hand = mine ? me : friend, d = at - hand; d.y = 0f; float len = d.magnitude; if (len > 1.35f) at = hand + d / len * 1.35f; at.y = Mathf.Lerp(at.y, hand.y, 1f - Mathf.Exp(-6f * c.Dt)); if (len > .1f) yaw = Mathf.LerpAngle(yaw, Yaw(at, hand), 1f - Mathf.Exp(-6f * c.Dt)); if (len > 1.35f && (rub -= c.Dt) < 0f) { rub = 1.1f; c.Sfx("cloth_move", at, .6f, .7f); if (c.Decides) G.Enemies?.MakeNoise(at, PairCarry.NoiseAlone); }
                }
                else if (c.Two.Thing(Mattress) is { } there) { at = Vector3.Lerp(at, there.Pos, 1f - Mathf.Exp(-6f * c.Dt)); yaw = Mathf.LerpAngle(yaw, there.Yaw, 1f - Mathf.Exp(-6f * c.Dt)); }
                if ((cue & (CarryCue.Dropped | CarryCue.SetDown)) != 0) { bool fell = (cue & CarryCue.Dropped) != 0; c.Sfx(Kit.Sound(fell ? "mattress_whump" : "mattress_dip", "bag_drop"), at, fell ? .9f : .45f, .8f); if (fell) c.Caption("co1_03_cap_01", at, 1.5f); if (c.Decides && !mine && !his) Put(c, at, yaw); } if ((cue & CarryCue.Knock) != 0) c.Sfx("bag_drop", at, .4f, 1.2f);
                // the moving stairs are a slide for a mattress
                if (!slid && (mine || his) && was - at.y > .5f * c.Dt && at.y is > .6f and < 4.4f) { slid = true; c.Sfx("escalator_stop", at, .4f, 1.3f); c.Caption("co1_03_cap_02", at, 2f); if (c.Decides) G.Enemies?.MakeNoise(at, .4f); } was = at.y;
                if (body) { bool lies = !mine && !his && from != null; body.SetPositionAndRotation(at + Vector3.up * (lies ? .12f : .5f), Quaternion.Euler(0f, yaw, lies ? 90f : mine && his ? 0f : 12f)); } if (mine || his) from = new ThingPlace(at, yaw, -1);
                if (c.Decides && (mine || his) && (told -= c.Dt) < 0f) { told = 1f; Put(c, at, yaw); } await c.Frame();
            }
        }
        static void Put(StoryContext c, Vector3 at, float yaw) => c.Two.Put(Mattress, new ThingPlace(at, yaw, -1));
    }
}
