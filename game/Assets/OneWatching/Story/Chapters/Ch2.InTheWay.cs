using System;
using UnityEngine;
namespace OneWatching
{
    // Somebody is in the way. Three times in this chapter, and each time something else helps: to lose interest in him, to turn one's back on them, to be one of them until he has gone by.
    public sealed partial class Ch2
    {
        // ---- c2.06 : he stands before the steps. Stared at he stays, and comes. Whoever finds the floor more interesting sees him go back to what he was about to do
        const string Cone = "cone_upright", ConeStood = "cone_stood"; static bool inWay; static Vector3 ConeAt => By("esc_bottom", 7f, 3.9f);
        /// <summary>One of his own, from the evening: it went over the rail. Later it stands, square to the tiles.</summary>
        static void ConeLies(StoryContext c) { if (c.Get(ConeStood, false)) { ConeStands(c); return; } if (G.World?.Prop(Cone)) return; if (c.Spawn("traffic_cone", ConeAt, 0f, Cone, true) is { } go && go) LapCones.Topple(go, ConeAt, 65f); }
        static void ConeStands(StoryContext c) { c.Set(ConeStood, true); var go = c.Spawn("traffic_cone", ConeAt, 0f, Cone, true); if (!go) return; go.transform.SetPositionAndRotation(ConeAt, Quaternion.identity); LapCones.Solid(go, true); }

        static async Awaitable BeforeTheSteps(StoryContext c, IPeeky p, Func<Vector3> head, Func<bool> over)
        {
            Vector3 foot = By("esc_bottom", -.7f); bool turned = false, touched = false, took = false; void Did(string what) { if (what == "care_cone") took = true; } Ev.PeekyDid += Did; c.OnLeave(() => { Ev.PeekyDid -= Did; inWay = false; }); inWay = true;
            c.Beside(async b => { await b.Until(() => !inWay || Flat(b.Me, foot) < 8f); await b.Wait(2f); await Quiet(b); if (inWay && b.First("shoes_at_the_steps")) b.TrySay("bark_near_05"); }); c.Beside(async b => { await b.Wait(24f); if (inWay && !over()) b.Aside("c2_06_chat_01", 12f); });
            while (!over())
            {
                p.SetPose(null); p.State = PeekyState.Lurk; p.Lethal = false; float bored = 0f; StoryContext.GoalScope? eyes = null;
                try
                {
                    while (!over() && bored < 5f)
                    {
                        await c.Frame(); if (watching) continue; float d = Flat(head(), c.Me); if (eyes == null && d < 9f) eyes = c.Goal("look_away", "peeky", head(), 20f); bored = c.Looking(head(), Gaze.PeekyHalfAngle + 3f) ? 0f : d < 13f ? bored + c.Dt : bored;
                        if (!touched && d < 1.3f && bored > .4f) { touched = true; p.Touch("shoulder", 1.6f); } // he is not pushed aside. A hand comes to rest, and that is all
                    }
                    if (over()) return; took = false; eyes ??= c.Goal("look_away", "peeky", head(), 20f); p.Care("cone", ConeAt, 7f); float stare = 0f; bool again = false; // towards the player, past him, with the tune in his belly
                    while (!over() && p.State == PeekyState.Caring && !took)
                    {
                        await c.Frame(); stare = c.Looking(head(), Gaze.PeekyHalfAngle) ? stare + c.Dt : 0f; if (!turned && (stare > Gaze.PeekyDwell(c.Diff) + .4f || G.Player is { IsRunning: true } && Flat(head(), c.Me) < 6f)) { turned = again = true; break; }
                    }
                    if (again) { c.Sfx("lens_focus", head(), .8f); c.Caption("cap_lens", head()); p.State = PeekyState.Display; p.LookAt(G.Player?.Transform); await c.Wait(1.1f); if (over()) return; p.LeadTo(foot); await c.Until(() => over() || Flat(head(), foot) < .8f, 9f); p.LookAt(null); continue; } // somebody cares after all: back, once
                }
                finally { eyes?.Dispose(); }
                if (over()) return; if (took) ConeStands(c); inWay = false; await c.Until(() => over() || p.State != PeekyState.Caring, 12f); if (!over()) p.LeadTo(StoryContext.Pos("corridor_g_e")); return;
            }
        }

        // ---- c2.08 : they have all seen what he showed the one on the walkway. Two of them keep the door of the cinema, arm up, shoulder to shoulder. Looked at they will stand there until morning
        const string UsherA = "usher_a", UsherB = "usher_b", Hall = "d_cinema_hall";
        static Vector3 HallDoor => G.World?.Door(Hall)?.Position ?? By("cinema_box", 2.5f); static float ToTheFoyer => Mathf.Sign(StoryContext.Pos("cinema_box").z - HallDoor.z);
        static Vector3 AtTheHall(float side, float away = .7f) => new(HallDoor.x + side, StoryContext.Pos("cinema_box").y, HallDoor.z + ToTheFoyer * away);
        static void UshersStand(StoryContext c)
        {
            if (c.Speedrun || Among(c.Room, "cinema") || InView(AtTheHall(0f) + Vector3.up * 1.4f)) return; float yaw = ToTheFoyer > 0f ? 0f : 180f; string pose = c.Get(ArmUp, false) ? "wave" : "stand"; foreach (var (id, side) in new[] { (UsherA, -.44f), (UsherB, .44f) }) if (Figure(id, AtTheHall(side), yaw, pose) is { } m) m.Lethal = false; // never: a death here would cost the whole arcade again
        }
        static void UshersGo() { foreach (var id in new[] { UsherA, UsherB }) if (G.Enemies?.Mannequin(id) is { } m) { m.State = MannequinState.Prop; if (!InView(Face(m))) G.Enemies.Despawn(id); } }
        static async Awaitable Ushers(StoryContext c)
        {
            bool In() => Among(c.Room, "cinema"); IMannequin a = G.Enemies?.Mannequin(UsherA), b2 = G.Enemies?.Mannequin(UsherB); Vector3 door = AtTheHall(0f), through = AtTheHall(0f, -1.6f), back = AtTheHall(-3.4f, 3f); if (a == null || b2 == null) { using (c.Goal("goto", "past_them", through, 1.2f)) await c.Until(In); return; }
            bool Stands(IMannequin m) { if (!m.Transform) return false; var d = m.Transform.position - door; return Mathf.Abs(d.x) < 1f && Mathf.Abs(d.z) < 1.1f; } bool Shut() => Stands(a) && Stands(b2);
            foreach (var m in new[] { a, b2 }) if (m.Transform && !m.SeenNow) m.SetPose("wave"); // his hand in the air, once, and every arm in the house is up
            c.Beside(async b => { float here = 0f; await b.Until(() => b.Near(door, 6.5f) && (b.Looking(Face(a), 30f) || (here += b.Dt) > 3f)); foreach (var m in new[] { a, b2 }) if (m.Transform) m.State = MannequinState.Hunting; await b.Wait(1.2f); await Quiet(b); if (b.First("you_first")) b.TrySay("bark_refuse_01"); });
            c.Beside(async b => { float t = 0f; while (t < 22f) { await b.Frame(); if (b.Near(door, 8f) && Shut()) t += b.Dt; if (In()) return; } Sign("c2_08_ui_01", 6f); });
            // from too near they have nowhere to go to. Then one of them makes room, as one does for a guest: beside the frame, arm up
            c.Beside(async b => { float t = 0f; Vector3 aside = AtTheHall(-1.4f, .5f); while (t < 2.5f) { await b.Frame(); if (In()) return; t = b.Near(door, 3.6f) && Shut() && !a.SeenNow && !b2.SeenNow && !InView(aside + Vector3.up * 1.4f) ? t + b.Dt : 0f; } a.Teleport(aside, ToTheFoyer > 0f ? 0f : 180f); a.State = MannequinState.Prop; b.Sfx("mannequin_scrape", aside, .8f); b.Caption("cap_scrape", aside + Vector3.up); });
            c.Beside(async b => { await b.Until(() => b.Near(door, 8f) && !Shut()); await b.Wait(.8f); b.Sfx("glass_tap", Pane, .7f); b.Caption("cap_glass_tap", Pane); }); // he has seen it from behind his pane, and he is pleased
            while (!In())
            {
                if (!Shut()) { using (c.Goal("goto", "past_them", through, 1.2f)) await c.Until(() => In() || Shut()); continue; }
                using (c.Goal("goto", "ushers", back, 1.4f)) await c.Until(() => In() || !Shut() || c.Near(back, 1.6f) && a.State == MannequinState.Hunting); if (In() || !Shut()) continue;
                using (c.Goal("look_away", UsherA, door + Vector3.up * 1.4f, 50f)) await c.Until(() => In() || !Shut() || !c.Near(back, 5f));
            }
        }

        // ---- c2.10 : the stairs are free, but for one thing: he is coming up them. He has windows to do
        static bool passing; const string StairsUp = "d_stairs_f", Plinth = "pose_cinema";
        static async Awaitable HeComesUp(StoryContext c)
        {
            try
            {
                var p = G.Enemies?.Peeky; var door = G.World?.Door(StairsUp); Vector3 stairs = StoryContext.Pos("stairs_f_door"); if (c.Speedrun || p == null || door == null) return; bool Up() => Mathf.Abs(c.Me.y - stairs.y) < 1.6f;
                await c.Until(() => !Up() || Among(c.Room, "cinema_foyer concourse_f")); if (!Up() || c.Near(stairs, 8f)) return; Vector3 inside = door.Position + (door.Position - stairs).normalized * 1.25f; inside.y = stairs.y; for (int i = 0; i < 3; i++) { c.Sfx("peeky_step_soft", inside + Vector3.down * (1.2f - i * .5f), 1f); if (i == 0) c.Caption("bark_cap_steps", inside); await c.Wait(.75f); }
                if (!door.IsOpen || !InView(inside + Vector3.up * 1.5f)) p.Appear(inside, YawTo(inside, stairs), PeekyState.Display); else return; p.Lethal = false; p.EyesOn = false; c.OnLeave(() => { p.EyesOn = true; }); c.Sfx("peeky_hum", inside + Vector3.up * 2f, .8f); var tune = G.Audio?.Jingle("box", p.Transform, -1, 6f, .3f) ?? -1; c.OnLeave(() => G.Audio?.StopLoop(tune, .4f)); door.Open(1.3f); c.Sfx("door_creak_slow", door.Position + Vector3.up, .7f);

                // the window beside the ticket booth first. Beside it there is a plinth, and nobody on it
                var first = G.Enemies.Mannequin("win_cinema"); Vector3 window = first != null && first.Transform ? first.Transform.position : StoryContext.Pos(Plinth); passing = true; int done = 0; bool dressed = false, near = false; void Did(string what) { if (what == "cared") done++; } Ev.PeekyDid += Did; c.OnLeave(() => Ev.PeekyDid -= Did); p.Care("show", window + Vector3.up * 1.4f, 6f); float seen = 0f, limit = c.ByDiff(1.5f, 1f, .7f); var plinth = StoryContext.At(Plinth);
                bool Sees() { var me = G.Player; if (me == null || me.Dead || me.HidingIn != null || me.IsPosing || me.Cover != null && me.IsCrouching) return false; Vector3 at = p.Transform.position, to = c.Me - at; if (Mathf.Abs(to.y) > 2f) return false; to.y = 0f; Vector3 eye = at + Vector3.up * 2.1f; return to.magnitude < 9f && Vector3.Angle(p.Transform.forward, to) < 65f && me.VisibleFrom(eye) && (G.World?.CanSee(eye, me.EyePos) ?? true); }
                using (c.Goal("pose", "plinth", plinth.Pos, .5f)) while (done == 0 && p.Transform && p.State != PeekyState.Dormant && Up() && !Among(c.Room, "stairs_f"))
                {
                    await c.Frame(); if (watching) continue; if (p.State == PeekyState.Display) p.Care("show", window + Vector3.up * 1.4f, 6f); if (!near && Flat(p.Transform.position, c.Me) < 4f && !Sees()) { near = true; c.TrySay(G.Player is { IsPosing: true } ? "bark_pose_01" : "bark_hide_02"); }
                    seen = !dressed && Sees() ? seen + c.Dt : Mathf.Max(0f, seen - c.Dt * .5f); if (seen < limit) continue; dressed = near = true; seen = 0f; await Dressed(c, p, plinth); p.Care("show", window + Vector3.up * 1.4f, 4f);
                }
                if (p.Transform && p.State != PeekyState.Dormant) { p.LeadTo(StoryContext.Pos("gallery_n")); c.Beside(async b => { await b.Until(() => !p.Transform || p.State == PeekyState.Dormant || Flat(p.Transform.position, b.Me) > 12f && !InView(p.Transform.position + Vector3.up * 1.7f)); G.Audio?.StopLoop(tune, 1f); if (p.Transform) p.Vanish(); p.EyesOn = true; }); await c.Until(() => !p.Transform || Flat(p.Transform.position, c.Me) > 5f || !Up(), 8f); }
            }
            finally { passing = false; }
        }
        /// <summary>He has found one that stands in the wrong place. Nobody is hurt. He is put where he belongs, chin up, arm a little higher, and for three seconds he knows what it is like to be looked at by somebody who is good at his job.</summary>
        static async Awaitable Dressed(StoryContext c, IPeeky p, Layout.Anchor plinth)
        {
            using var hold = c.Freeze("dressed"); p.State = PeekyState.Display; p.LookAt(G.Player?.Transform); c.Sfx("lens_focus", p.Transform.position + Vector3.up * 2f, .9f); c.Mute(.85f, .3f); await c.Wait(.9f); await c.Fade(1f, .35f); c.Hush(); c.Sfx("peeky_fur", c.Me + Vector3.up * 1.4f, .8f); await c.Wait(.8f); c.Sfx("cloth_move", c.Me + Vector3.up, .7f); await c.Wait(.9f);
            G.Player?.LeaveHiding(); G.Player?.Teleport(plinth.Pos, plinth.Yaw); G.Player?.EnterPose(Plinth, true); c.OnLeave(() => G.Player?.LeavePose()); Vector3 front = Ground(plinth.Pos + plinth.Rot * new Vector3(.25f, 0f, 1.25f)); p.Teleport(front, YawTo(front, plinth.Pos)); c.Sfx("mannequin_turn", c.Me + Vector3.up * 1.5f, .7f); await c.Wait(.4f); await c.Fade(0f, .7f);
            p.Touch("chin", 2.4f); await c.Wait(1.1f); c.Sfx("mannequin_hand", c.Me + Vector3.up * 1.5f, .6f); await c.Wait(1.6f); await c.Say("bark_pose_01"); c.Sfx("lens", p.Transform.position + Vector3.up * 2f, .8f); c.Caption("cap_lens", p.Transform.position + Vector3.up * 2f); await c.Wait(1.4f); p.LookAt(null); c.Mute(0f, 1.5f); G.Player?.LeavePose(); await c.Wait(.4f);
        }
    }
}
