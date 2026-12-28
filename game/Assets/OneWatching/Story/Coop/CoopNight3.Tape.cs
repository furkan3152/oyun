using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.UIElements;
namespace OneWatching
{
    // co3.08. Two officers, two phones. Each of the two sees what is on the other one's: the friend, at real moments of this night at which one was not there. Played after the credits, by each machine for itself.
    public sealed partial class CoopNight3
    {
        static Beat OtherTape() => new() { Id = "co3.08_the_other_tape", When = _ => false, Setup = TapeSetup, Run = Tape8, End = _ => { } }; const float Eye8 = 2.7f, Closing8 = 13f;
        static void TapeSetup(StoryContext c) { Kit.NamesOver(); c.Hush(); c.Music(MusicState.None, 1.5f); c.Stage(new Stage { At = "atrium_center", View = ViewMode.Third, Light = LightPreset.Blackout, Live = false, Rec = false, Flashlight = false, Hud = false, Fade = 0f }); c.Beside(b => b.Fade(1f, 0f)); c.Allow(false, false, false, false, false, false); HeGoes(); Shown(false); c.OnLeave(() => Shown(true)); }
        static async Awaitable Tape8(StoryContext c)
        {
            using var hold = c.Freeze("officers"); using var goal = c.Goal("wait", "officers"); await c.Fade(1f, 0f); var all = PairTape.Kept(); var shown = TapeRing.Shown(all); var both = all.Find(x => x.Kind == Moment.Together); if (both != null) shown.Add(both); int fan = c.LoopAt("amb_pc_fan", c.Me, .12f, 60f); float share = 0f; bool closed = false, spoken = false;
            using (var card = new Card8(c, shown, both != null))
            {
                float length = card.Seconds, lastFrom = card.LastFrom / length; string mine = I == 0 ? "co3_08_danny_01" : "co3_08_zoe_01", clap = I == 0 ? "co4_04_danny_01" : "co4_04_zoe_01"; var words = new List<(float at, string[] ids)> { (.02f, L("co3_08_detective_01")), (lastFrom * .3f, L("co4_04_detective_01")), (lastFrom * .5f, L("co4_04_detective_02", mine)), (lastFrom * .78f, L(clap, "co4_04_detective_03")) }; if (card.Two8) words.Add((lastFrom + (1f - lastFrom) * .3f, L("co3_08_detective_02", "co3_08_detective_03"))); // where nobody has filmed both of them, nobody counts two
                c.Beside(async b => { foreach (var (at, ids) in words) { await b.Until(() => closed || share >= at); foreach (var id in ids) await b.Say(id, 0f, .45f); } spoken = true; });
                var args = new PageArgs { Frame = card.Picture, Seconds = length, RulerAt = -1f, Seek = k => { share = k; card.Show(k); } }; if (G.UI != null) await G.UI.Page("evidence", args, c.Token); else await c.Wait(2f); closed = true; await c.Until(() => spoken, 24f);
            }
            G.Audio?.StopLoop(fan, .5f); await c.Wait(.8f); await Strip8(c);
        }

        /// <summary>What the officers have on the screen.</summary>
        sealed class Card8 : IDisposable
        {
            readonly StoryContext c; readonly List<TapeClip> clips; readonly Camera eye; readonly Transform view; readonly RenderTexture picture; readonly ICharacter[] cast = new ICharacter[4]; readonly string[] does = new string[4]; readonly Action seen; int at = -1; Vector3 from; float yaw; public readonly bool Two8;
            public Texture Picture => picture; public float Seconds => Mathf.Max(TapeClip.Seconds, clips.Count * TapeClip.Seconds) + (Two8 ? Closing8 - TapeClip.Seconds : 0f); public float LastFrom => Two8 ? (clips.Count - 1) * TapeClip.Seconds : Seconds;
            public Card8(StoryContext c, List<TapeClip> clips, bool two)
            {
                this.c = c; this.clips = clips; Two8 = two; seen = Kit.Unseen(c); Kit.Loose(c); view = c.Shot(OutThere + new Vector3(0f, Eye8, -5f), ChainAt + Vector3.up, 0f, 0f, false); var l = Kit.Lens(c, "evidence", 1280, 720, 47f); eye = l.eye; picture = l.picture; string[] kinds = { "danny", "zoe", "Peeky" }; for (int i = 0; i < 3; i++) cast[i] = c.Person(kinds[i], "tape_" + i, OutThere + Vector3.down * 30f, 0f); foreach (var x in cast) if (x != null) x.Visible = false; Show(0f);
            }
            public void Dispose() { if (eye) eye.enabled = false; for (int i = 0; i < 3; i++) G.Enemies?.Despawn("tape_" + i); if (figure) figure.SetActive(false); seen(); } GameObject figure;
            public void Show(float k)
            {
                if (clips.Count == 0) { Look(OutThere + new Vector3(-3f, Eye8, -7f), Quaternion.LookRotation(ChainAt + Vector3.up - (OutThere + new Vector3(-3f, Eye8, -7f)))); return; } // the front of the mall, and nobody
                float t = Mathf.Clamp01(k) * Seconds; int n = Mathf.Min(clips.Count - 1, (int)(t / TapeClip.Seconds)); float s = Mathf.Min(t - n * TapeClip.Seconds, Closing8); var clip = clips[n]; bool last = Two8 && n == clips.Count - 1; if (last) s *= TapeClip.Seconds / Closing8; int friend = 1 - I; if (n != at) Change(n, clip, friend);
                for (int i = 0; i < 4; i++) Put(i, clip.At(s, i), clip.At(s + .2f, i)); var him = clip.At(s, friend).Pos;
                if (last) { var mid = (clip.At(s, 0).Pos + clip.At(s, 1).Pos) * .5f; float turn = yaw + s / TapeClip.Seconds * 70f; Look(Free(mid, Quaternion.Euler(0f, turn, 0f) * Vector3.back * 3.6f), mid + Vector3.up * 1.05f); } else { from = Vector3.MoveTowards(from, him, Mathf.Max(0f, Flat(from, him) - 2.2f)); from.y = him.y; Look(Free(from, Quaternion.Euler(0f, yaw, 0f) * Vector3.back * 3.4f), him + Vector3.up * 1.1f); }
                var body = G.Player?.Transform; if (body) body.position = him; // the rooms around him have to be there
            }
            void Change(int n, TapeClip clip, int friend) { at = n; var a = clip.At(0f, friend); from = a.Pos; var end = clip.At(9.9f, friend); var way = end.Pos - a.Pos; way.y = 0f; yaw = way.sqrMagnitude > 1f ? Quaternion.LookRotation(way).eulerAngles.y + 24f : a.Yaw + 150f; for (int i = 0; i < 4; i++) does[i] = null; if (clip.Room != "") { int lamps = 0; for (int b = 0; b < 4; b++) if (clip.Lamp(0, b)) lamps |= 1 << b; c.Power(clip.Room, Mathf.Max(.12f, lamps / 15f), 0f); } if (n > 0) c.Sfx("mouse_click", null, .4f); }
            void Put(int i, TapeBody x, TapeBody next)
            {
                bool there = x.Kind != 0; if (i == 3) { if (there && !figure) figure = Thing(c, "Mannequin_F_A", x.Pos, x.Yaw, "tape_figure", "Mannequin_M_A"); if (figure) { figure.SetActive(there); if (there) figure.transform.SetPositionAndRotation(x.Pos, Quaternion.Euler(0f, x.Yaw, 0f)); } return; }
                var who = cast[i]; if (who == null) return; if (who.Visible != there) who.Visible = there; if (!there || !who.Transform) return; who.Transform.SetPositionAndRotation(x.Pos, Quaternion.Euler(0f, x.Yaw, 0f)); float v = (next.Pos - x.Pos).magnitude / .2f; string want = v > 2.6f ? "run" : v > .25f ? "walk" : "idle_casual"; if (does[i] != want) { does[i] = want; who.Play(want, .2f); }
            }
            /** never through a wall */ static Vector3 Free(Vector3 feet, Vector3 away) { var head = feet + Vector3.up * 1.5f; var to = feet + away + Vector3.up * Eye8; var d = to - head; return Physics.Raycast(head, d.normalized, out var h, d.magnitude, 1 << 8, QueryTriggerInteraction.Ignore) ? head + d.normalized * Mathf.Max(.4f, h.distance - .25f) : to; }
            void Look(Vector3 p, Vector3 to) => Look(p, Quaternion.LookRotation((to - p).sqrMagnitude > .001f ? to - p : Vector3.forward)); void Look(Vector3 p, Quaternion q) { view.SetPositionAndRotation(p, q); if (eye) eye.transform.SetPositionAndRotation(p, q); }
        }

        /// <summary>One's own half of the strip. It is written on this computer only when somebody asks for it, and only here.</summary>
        static async Awaitable Strip8(StoryContext c)
        {
            var area = G.UI?.OpenMinigame("", ""); if (area == null) return; bool open = true; void Close() { if (open) { open = false; G.UI?.CloseMinigame(); } } c.OnLeave(Close); var row = new VisualElement { pickingMode = PickingMode.Ignore }; row.style.flexDirection = FlexDirection.Column; row.style.alignItems = Align.Center; row.style.justifyContent = Justify.Center; row.style.height = Length.Percent(100f); area.Add(row); await c.Fade(0f, .3f);
            for (int i = 1; i <= 4; i++) { var tex = AssetCatalog.Get<Texture2D>("photo_strip_" + i); if (!tex) continue; float h = 190f, w = h * tex.width / tex.height; var cut = new VisualElement { pickingMode = PickingMode.Ignore }; cut.style.width = w * .5f; cut.style.height = h; cut.style.marginBottom = 4f; cut.style.overflow = Overflow.Hidden; var img = new Image { image = tex, scaleMode = ScaleMode.StretchToFill, pickingMode = PickingMode.Ignore }; img.style.position = Position.Absolute; img.style.width = w; img.style.height = h; img.style.left = I == 0 ? -w * .5f : 0f; cut.Add(img); row.Add(cut); }
            if (await Kit.Press(c, "ui_photo_save", Auto ? 1.5f : 14f) && !Auto && SaveHalf()) c.Sfx("phone_photo", null, .7f); await c.Wait(Auto ? .2f : 2.4f); await c.Fade(1f, .8f); Close();
        }
        static bool SaveHalf()
        {
            var all = new List<Texture2D>(); for (int i = 1; i <= 4; i++) if (AssetCatalog.Get<Texture2D>("photo_strip_" + i) is { } t && t) all.Add(t); if (all.Count == 0) return false; const int High = 512; int w = Mathf.Max(8, High * all[0].width / all[0].height / 2); var to = new Texture2D(w, High * all.Count, TextureFormat.RGB24, false); var old = RenderTexture.active; var rt = RenderTexture.GetTemporary(w, High, 0);
            try { for (int i = 0; i < all.Count; i++) { Graphics.Blit(all[i], rt, new Vector2(.5f, 1f), new Vector2(I == 0 ? .5f : 0f, 0f)); RenderTexture.active = rt; to.ReadPixels(new Rect(0, 0, w, High), 0, High * (all.Count - 1 - i)); } to.Apply(); string dir = Path.Combine(GameState.DataRoot, "pictures"); Directory.CreateDirectory(dir); int n = 1; string f; do f = Path.Combine(dir, $"strip_{n++:000}.png"); while (File.Exists(f)); File.WriteAllBytes(f, to.EncodeToPNG()); return true; }
            catch (Exception x) when (x is IOException or UnauthorizedAccessException) { Debug.LogWarning("Story: could not save the picture: " + x.GetType().Name); return false; } finally { RenderTexture.active = old; RenderTexture.ReleaseTemporary(rt); UnityEngine.Object.Destroy(to); }
        }
    }
}
