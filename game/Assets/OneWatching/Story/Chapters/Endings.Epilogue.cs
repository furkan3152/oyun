using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
namespace OneWatching
{
    /// <summary>The two officers. An evidence player, the recordings of this very run seen from the other side, and two bored voices. They never ask who. They ask how tall. In The Red Light they stand in the middle, after Morning they are only heard.</summary>
    public sealed class Officers : Chapter
    {
        public override string Id => "ep"; public override int Order => 20;
        public override IEnumerable<Beat> Beats() { yield return new Beat { Id = StoryRunner.Epilogue, Setup = Setup, Run = Run }; }
        static string Which(StoryContext c) { string e = c.S.Ending?.Id ?? c.Get("ending", ""); return string.IsNullOrEmpty(e) ? Endings.Viral : e; }

        static void Setup(StoryContext c)
        {
            Kit.NamesOver(); c.Hush(); c.Music(MusicState.None, 1.5f); c.Beside(b => b.Fade(1f, 0f)); if (Which(c) == Endings.Morning) return;
            c.Stage(new Stage { At = "atrium_center", View = ViewMode.Third, Light = LightPreset.Open, Live = false, Rec = false, Flashlight = false, Hud = false, Fade = 0f }); G.Enemies?.Peeky?.Vanish(); c.Allow(false, false, false, false, false, false);
        }
        static async Awaitable Run(StoryContext c)
        {
            using var hold = c.Freeze("officers"); using var goal = c.Goal("wait", "officers"); string ending = Which(c); await c.Fade(1f, 0f);
            if (ending == Endings.Morning)
            {
                // black, and no longer than it takes to say it. They run it back once and look again
                await c.Wait(0.5f); foreach (var id in EvidenceCut.Coda(c.Get(EndMorning.Stopped, false))) if (id == "") { for (int i = 0; i < 3; i++) { c.Sfx("mouse_click", null, 0.5f, i == 1 ? 0.92f : 1f); await c.Wait(i == 1 ? 0.7f : 0.35f); } } else await c.Say(id, 0f, 0.25f); await c.Wait(1.5f); return; // nobody answers
            }
            using var card = new Card(c, EvidenceCut.For(ending)); float share = 0f; bool closed = false, spoken = false; int room = c.LoopAt("amb_pc_fan", c.Me, 0.12f, 60f);
            c.Beside(async b => { await Voices(b, () => closed ? 1f : share, EvidenceCut.Words(ending, c.NG)); spoken = true; });
            var args = new PageArgs { Frame = card.Picture, Seconds = card.Cut.Seconds, RulerAt = card.Cut.RulerAt, RulerFeet = 9f, Seek = k => { share = k; card.Show(k); } }; if (G.UI != null) await G.UI.Page("evidence", args, c.Token); else await c.Wait(2f);
            closed = true; await c.Until(() => spoken, 14f); if (ending is Endings.RedLight or Endings.TakeHisHand || !c.NG) { await c.Wait(ending == Endings.RedLight ? 0.5f : 1.4f); G.Audio?.StopLoop(room, 0.3f); return; }

            // a second file, as long as everything that has just been played. Nobody opens it here
            c.Sfx("mouse_click", null, 0.5f); float length = Mathf.Max(60f, G.Game?.RunTime ?? 0f); using var enough = CancellationTokenSource.CreateLinkedTokenSource(c.Token); bool shut = false; c.Beside(async b => { await b.Wait(4.2f); if (!shut) enough.Cancel(); });
            if (G.UI != null) try { await G.UI.Page("evidence", new PageArgs { Item = 2, Seconds = length, Frame = null }, enough.Token); } catch (Exception) when (!c.Token.IsCancellationRequested && enough.IsCancellationRequested) { } shut = true; G.Audio?.StopLoop(room, 0.1f); await c.Wait(0.8f);
        }
        static async Awaitable Voices(StoryContext c, Func<float> share, List<(float at, string[] ids)> words)
        {
            for (int i = 0; i < words.Count; i++)
            {
                float at = words[i].at; await c.Until(() => share() >= at); if (i + 1 < words.Count && share() > words[i + 1].at + 0.03f) continue; foreach (var id in words[i].ids) if (id == "") { c.Sfx("mg_paper", null, 0.5f); await c.Wait(1.1f); } else await c.Say(id, 0f, 0.3f);
            }
        }

        /// <summary>The memory card: where he was and where the picture was, five times a second. What comes after the last sample nobody has recorded, and it is there all the same.</summary>
        sealed class Card : IDisposable
        {
            readonly StoryContext c; public readonly EvidenceCut Cut; public Texture Picture => picture; readonly RenderTexture picture; readonly Camera eye; readonly Transform view; readonly Footage intro, night; ICharacter he; EvidenceCut.What? reel; string clip; float side; bool studio; readonly Action seenAgain;
            public Card(StoryContext c, EvidenceCut cut)
            {
                this.c = c; Cut = cut; intro = Of("footage.c1.01", "atrium_center"); night = Of("footage.c1.11", "bellamys_window_l"); seenAgain = Kit.Unseen(c); Kit.Loose(c); view = c.Shot(intro.At(0f).Camera, intro.At(0f).Danny + Vector3.up, 0f, 0f, false); var l = Kit.Lens(c, "evidence", 1280, 720, 47f); eye = l.eye; picture = l.picture; he = c.Person("danny", "footage_danny", intro.At(0f).Danny, intro.At(0f).DannyYaw); Show(0f);
            }
            /// <summary>The Red Light goes on after this: there he has a body again, and the second lens is off.</summary>
            public void Dispose() { if (eye) eye.enabled = false; seenAgain(); G.Enemies?.Despawn("footage_danny"); G.Enemies?.SetCrowd("none"); he = null; }
            /// <summary>What this run has recorded. A night that was begun at a later scene has nothing on the card, so he walks a little for them.</summary>
            Footage Of(string flag, string anchor)
            {
                var f = Footage.Unpack(c.Get(flag, "")); if (f.Count > 10) return f; f = new Footage(); var a = StoryContext.At(anchor); var q = Quaternion.Euler(0f, a.Yaw, 0f); for (float t = 0f; t < 26f; t += Footage.Step) { float way = Mathf.Clamp(t - 3f, 0f, 5f) * 0.9f; Vector3 d = a.Pos + q * new Vector3(0f, 0f, 1.6f + way * 0.35f); f.Add(new Footage.Shot { Danny = d, Camera = d + q * new Vector3(0.45f, 2.7f, 3.1f), DannyYaw = a.Yaw, CameraYaw = a.Yaw + 180f, CameraPitch = 22f }); } return f;
            }
            public void Show(float k)
            {
                var x = Cut.At(k, out float s); if (reel != x.Reel) Change(x.Reel); float length = (x.To - x.From) * Cut.Seconds; if (reel == EvidenceCut.What.Studio) { if (studio) Sits(s); return; } if (reel == EvidenceCut.What.After) { After(s); return; }
                var f = reel == EvidenceCut.What.Intro ? intro : night; float at = EvidenceCut.Into(f.Seconds, length, s); var a = f.At(at); var b = f.At(at + 0.2f); Place(a.Danny, a.DannyYaw, (b.Danny - a.Danny).magnitude / 0.2f > 0.3f); Look(a.Camera, a.CameraYaw, a.CameraPitch);
            }
            void Change(EvidenceCut.What to)
            {
                bool day = to == EvidenceCut.What.Intro; reel = to; c.Light(day ? LightPreset.Open : to == EvidenceCut.What.Studio ? LightPreset.Flashback1996 : LightPreset.ClosedNight, 0f); G.Enemies?.SetCrowd(day ? "mall_day" : "none"); if (to == EvidenceCut.What.Studio) { studio = EndTakeHisHand.AsLeft(c); if (he != null) he.Visible = true; } else if (he != null) he.Visible = true;
                if (to == EvidenceCut.What.After) { var e = night.At(night.Seconds); Vector3 r = Quaternion.Euler(0f, e.CameraYaw, 0f) * Vector3.right, from = e.Danny + Vector3.up * 1.2f; float Free(Vector3 d) => Physics.Raycast(from, d, out var h, 12f, 1 << 8, QueryTriggerInteraction.Ignore) ? h.distance : 12f; side = Free(r) >= Free(-r) ? 1f : -1f; }
            }
            // he has walked out of the shot. It stays where it is. Then it turns its head, and then it goes after him
            void After(float s)
            {
                var e = night.At(night.Seconds); Vector3 way = Quaternion.Euler(0f, e.CameraYaw, 0f) * Vector3.right * side; Place(e.Danny + way * (1.25f * Mathf.Max(0f, s - 0.6f)), Quaternion.LookRotation(way).eulerAngles.y, true); if (he != null && s > 5f) he.Visible = false; else if (he != null) he.Visible = true;
                float turn = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((s - 5.6f) / 2.6f)), go = Mathf.Max(0f, s - 7.4f) * 0.62f, step = go / 0.9f * Mathf.PI; Look(e.Camera + way * go + Vector3.up * (0.035f * Mathf.Abs(Mathf.Sin(step)) * Mathf.Clamp01(go)), Mathf.LerpAngle(e.CameraYaw, Quaternion.LookRotation(way).eulerAngles.y, turn * 0.86f), Mathf.LerpAngle(e.CameraPitch, 6f, turn));
            }
            // a light leaves, and the picture comes down from nine feet to three
            void Sits(float s)
            {
                var (from, look, road) = EndTakeHisHand.LastPicture; float way = s * 1.05f, v = way; Vector3 at = road[^1]; float yaw = 0f; bool gone = true; for (int i = 1; i < road.Length; i++) { float d = Vector3.Distance(road[i - 1], road[i]); if (v < d) { at = Vector3.Lerp(road[i - 1], road[i], v / d); yaw = Quaternion.LookRotation(road[i] - road[i - 1]).eulerAngles.y; gone = false; break; } v -= d; }
                Place(at, yaw, true); if (he != null) he.Visible = !gone; PlanLamps.Set("candle_hand", gone ? 0f : 1f); float down = PictureSinks.At(s - 9.2f, from.y, from.y - 1.83f, 2.4f) + PictureSinks.Sway(s - 9.2f, 2.4f); var p = new Vector3(from.x, down, from.z); var e = Quaternion.LookRotation(look - p).eulerAngles; Look(p, e.y, Mathf.DeltaAngle(0f, e.x));
            }
            void Place(Vector3 at, float yaw, bool walks) { if (he?.Transform) he.Transform.SetPositionAndRotation(at, Quaternion.Euler(0f, yaw, 0f)); string want = walks ? "walk" : "idle_casual"; if (want != clip) { clip = want; he?.Play(want, 0.2f); } var t = G.Player?.Transform; if (t) t.position = at; }
            void Look(Vector3 at, float yaw, float pitch) { var q = Quaternion.Euler(pitch, yaw, 0f); view.SetPositionAndRotation(at, q); if (eye) eye.transform.SetPositionAndRotation(at, q); }
        }
    }
}
