using System;
using System.Linq;
using UnityEngine;
namespace OneWatching
{
    // Talking, chatting, calling.
    public sealed partial class StoryContext
    {
        /// <summary>Speaks a line and waits until it is over. Waits politely for the line before it.</summary>
        /// <param name="cut">seconds before the end at which the scene already goes on: the next line overlaps</param>
        public async Awaitable Say(string id, float cut = 0f, float pause = 0.12f)
        {
            if (Speedrun) { S.SayAside(id); await Frame(); return; } while (S.Speaking) await Frame();
            float len = S.StartLine(id); if (len <= 0f) return; await Hold(Mathf.Max(0.05f, len - cut + (cut > 0f ? 0f : pause))); if (cut <= 0f) await ForTheReader();
        }
        /// <summary>The words are only written: the next sentence waits until he has nearly read this one. Never in a hunt, and never for two, where the other one would stand waiting.</summary>
        async Awaitable ForTheReader() { for (float t = 0f; t < Reader.Patience && Reader.Late && !(G.Enemies?.AnyoneHunting ?? false) && !(G.Net != null && G.Net.Active); t += S.Dt) await Frame(); }
        /// <summary>Several lines in a row.</summary>
        public async Awaitable Talk(params string[] ids) { foreach (var i in ids) await Say(i); }
        /// <summary>Speaks at once over whoever is talking (they keep talking).</summary>
        public float SayOver(string id) => S.StartLine(id);
        /// <summary>Cuts the running line off mid-word, then speaks.</summary>
        public Awaitable Interrupt(string id) { S.Hush(); return Say(id); }
        public void Hush() => S.Hush();
        /// <summary>Says a line only if nobody is speaking. Never blocks.</summary>
        public bool TrySay(string id) { if (S.Talking || !Has(id)) return false; S.StartLine(id); return true; }
        /// <summary>Once per run (survives death through the flags of the checkpoint).</summary>
        public bool First(string key) { key = "once." + key; if (Get(key, false)) return false; Set(key, true); return true; }
        /// <summary>A random short remark from a pool of ids, at most once per cooldown and never over other lines.</summary>
        public bool Bark(string pool, float cooldown = 25f)
        {
            if (S.Talking || G.Lines == null || !S.Barks.Ready(pool, Now)) return false;
            var id = S.Barks.Pick(pool, G.Lines.Pool(pool).Where(l => l.Who != "chat" && l.Who != "ui").Select(l => l.Id).ToList(), Now, cooldown); if (id == null) return false; S.StartLine(id); return true;
        }
        /// <summary>Sound caption for players who cannot hear it. Shown by the interface only when captions are on.</summary>
        public void Caption(string id, Vector3? pos = null, float seconds = 2f) { if (Has(id)) G.UI?.Caption(id, pos, seconds); if (Told) Debug.Log(FormattableString.Invariant($"HEARS {id} {S.Beat?.Id} t={Now:0.0} {(pos is { } p ? Vector3.Distance(p, Me) : 0f):0.0} m")); }
        /** the log of a test says what a scene lets him hear, and from how far */ static bool Told => GameState.Args.Autoplay && GameState.Args.Has("trace");

        // ---- the stream
        public void Live(bool on) => S.SetLive(on); public void Rec(bool on) => S.SetRec(on);
        public void Viewers(int n, float seconds = 0f) { if (seconds <= 0f) { S.Count.Snap(n); if (S.Live) G.UI?.SetViewers(n); } else S.Count.To(n, seconds); }
        public void Chat(string id, float patience = 12f) => S.Post(id, patience);
        /// <summary>Also arrives when the next scene has begun by then.</summary>
        public void ChatLater(string id, float seconds) => S.PostLater(id, seconds);
        public void Text(string id) { if (!Has(id)) { T(id); return; } G.UI?.AddMessage(T("who_mom"), id); Sfx("phone_message_in", null, 0.7f); }
        /// <summary>Scripted chat beside the scene. Times are seconds from now.</summary>
        public void ChatAt(params (float at, string id)[] lines) => Beside(async c => { float t0 = c.Now; foreach (var (at, id) in lines) { while (c.Now - t0 < at) await c.Frame(); c.Chat(id); } });
        public void Feed(string pools, float rate = 1f) => S.UseFeed(pools, rate);
        /// <summary>Waits until her voice may be heard: sixty seconds after her last message. She writes nothing new meanwhile.</summary>
        public async Awaitable MomMaySpeak() { if (Speedrun) return; S.Desk.Voices++; try { while (S.Mom.UntilVoice(Now) > 0f) await Frame(); } finally { S.Desk.Voices = Mathf.Max(0, S.Desk.Voices - 1); } }

        // ---- phone
        /// <summary>Rings until answered. The prompt works wherever the player looks. timeout: it stops ringing.</summary>
        public async Awaitable<bool> Ring(string callerLine, string answerLine, float timeout = 40f)
        {
            await MomMaySpeak(); using var g = Goal("interact", "answer_phone", Me); bool answered = false; int ring = G.Audio?.Loop("phone_ringtone_loop", G.Player?.Transform, 0.9f) ?? -1; G.UI?.Toast(T(callerLine), timeout);
            using var spot = new StorySpot("answer_phone", InFront, () => T(answerLine)) { Range = 60f, Used = _ => answered = true }.Add();
            try { return await Until(() => answered, timeout); } finally { G.Audio?.StopLoop(ring, 0.05f); G.UI?.Toast("", 0.01f); }
        }
        public Vector3 InFront() { var p = G.Player; if (p == null) return Vector3.zero; return p.View == ViewMode.Third && p.Cam ? p.Cam.transform.position + p.Cam.transform.forward * 2.6f : p.EyePos + p.LookDir * 0.9f; }
        /// <summary>Voicemail n (1 to 5) arrives and plays; he can stop it and hear it later. Heard to the end it is worth a little sanity, once.</summary>
        /// <param name="counts">hearing it to the end lets her in (night_answers): c3.01 and c4.01. Broken off it comes back once, when it is quiet, and still counts for this scene</param>
        /// <returns>true when he has heard it to the end. Against the clock it plays while he walks and the scene goes on at once: false</returns>
        public async Awaitable<bool> Voicemail(int n, bool play = true, bool counts = false)
        {
            string id = "mom_vm" + n; if (counts && Get("vm" + n + "_counts", "") == "") Keep("vm" + n + "_counts", Beats.Short(S.Beat.Id)); G.UI?.AddVoicemail(id); if (G.Player?.Transform) G.Audio?.Sfx("phone_buzz", Me, 0.8f); if (Speedrun) { if (play && G.Lines != null) S.PlayAside(id, G.Lines.Pool(id + "_mom_").Select(l => l.Id).OrderBy(x => x, StringComparer.Ordinal).ToArray()); await Frame(); return false; } await Wait(1.1f); if (!play) return false;
            await MomMaySpeak(); if (G.UI != null) return await G.UI.Page("voicemail", new PageArgs { Thread = new[] { id } }, Token) == "heard"; foreach (var l in G.Lines?.Pool(id + "_mom_").Select(l => l.Id).OrderBy(x => x, StringComparer.Ordinal).ToArray() ?? Array.Empty<string>()) await Say(l, 0f, 0.55f); Ev.VoicemailStopped?.Invoke(id, 1f); return true;
        }
    }
}
