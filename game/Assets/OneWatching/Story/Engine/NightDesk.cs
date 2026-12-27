using System;
using System.Collections.Generic;
using UnityEngine;
namespace OneWatching
{
    /// <summary>What goes on between him and user_4471829, across all scenes: sends what she writes, lets the prompt stand and come back, says his answers, and counts them. Ticked by StoryState.</summary>
    public sealed class NightDesk
    {
        public const string Key = "night_questions", KnownKey = "night_known", FineLine = "ui_im_fine", Stays = "mind_mom_16"; const float Loud = .35f;
        readonly StoryState s; public readonly MomQueue Queue = new(); QuestionBook book = new(); public QuestionBook Book => book;
        /// <summary>Scenes in which her voice waits for its turn: until then she writes nothing new.</summary>
        internal int Voices; /** plays a voicemail again; set by the runner */ internal Action<int> Replay;
        string shown; float shownFor, quietIn, slow; bool quiet = true, roof; readonly Queue<(string line, string back, float after)> say = new(); (string back, float after)? then; float dirty = -1f;
        public NightDesk(StoryState state) => s = state;

        // ---- run, save, death
        /// <param name="before">the beat (short id) lies behind the place where he goes on</param>
        internal void Reload(Func<string, bool> before)
        {
            Take(); Queue.Clear(); say.Clear(); then = null; roof = false; Voices = 0; slow = 0f; string j = G.Game?.Get(Key, ""); book = string.IsNullOrEmpty(j) ? new QuestionBook() : SaveJson.Safe<QuestionBook>(j) ?? new QuestionBook(); book.Reload(before);
            s.Mom.Known = G.Game != null && G.Game.Get(KnownKey, false); foreach (var id in book.Queued()) Queue.Add(id, MomQueue.Kind.Question, s.Now + 5f);
        }
        void Save() => G.Game?.Set(Key, SaveJson.Text(book));
        void Take() { if (shown != null) G.UI?.AnswerPrompt(null); shown = null; shownFor = 0f; }
        /// <summary>Since the roof he knows. Her voice and her messages need not be kept apart any more.</summary>
        internal void Know() { s.Mom.Known = true; G.Game?.Set(KnownKey, true); G.Game?.Keep(KnownKey); }

        // ---- the scenes ask
        internal void Ask(string id, float reply) { if (!StoryState.Has(id)) { StoryState.T(id); return; } if (book.Ask(id, reply)) { Queue.Add(id, MomQueue.Kind.Question, s.Now); Save(); } }
        internal void Write(string id, MomQueue.Kind kind, float after, float patience) { if (!StoryState.Has(id)) { StoryState.T(id); return; } Queue.Add(id, kind, s.Now + after, patience < float.MaxValue ? s.Now + after + patience : float.MaxValue); }
        /// <summary>On the roof every question he left alone tonight stands under his mother's name, and can be answered there.</summary>
        internal List<string> Roof()
        {
            Take(); roof = true; Know(); var l = new List<string>(); foreach (var q in book.Roof()) { l.Add(q.Id); Queue.Remove(q.Id); G.UI?.AnswerPrompt(q.Id, 0f, q.Id); } return l;
        }
        internal void RoofDone() { if (!roof) return; G.UI?.AnswerPrompt(null); roof = false; }
        /// <summary>His voice, or what she writes back to it, is still to come.</summary>
        public bool Busy => say.Count > 0 || then != null;

        // ---- he presses, or he does not
        internal void OnAnswered(string id)
        {
            if (id == shown) { shown = null; shownFor = 0f; } if (id.StartsWith("mom_vm", StringComparison.Ordinal)) { book.Answer(id); Save(); if (int.TryParse(id.Substring(6), out int n)) Replay?.Invoke(n); return; }
            var q = book.Of(id); if (q == null || !book.Answer(id)) return; Save(); G.Player?.LowerLight(2.6f); string beat = q.Beat, p = id.IndexOf("_chat_", StringComparison.Ordinal) is var i && i > 0 ? id.Substring(0, i) : id;
            Count(beat); string late = p + "_reply_02"; say.Enqueue((roof && StoryState.Has(late) ? late : p + "_reply_01", roof ? null : p + "_reply_chat_01", q.Reply));
        }
        /// <summary>He has let her in.</summary>
        internal void Count(string beat) { if (G.Run is not { } r) return; r.Night.Once(NightCounters.Answers, beat); r.Mind.Note(Habit.TALK, true, Beats.Short(beat) + ".answer"); }
        /// <summary>A voicemail has come to its end or was broken off. The first one of a scene that counts it lets her in, whenever it is heard.</summary>
        internal void OnVoicemail(string id, float share)
        {
            if (G.Game == null || id == null || !id.StartsWith("mom_vm", StringComparison.Ordinal)) return; string n = id.Substring(4), beat = G.Game.Get(n + "_counts", "");
            if (share >= 1f) { book.Answer(id); if (shown == id) Take(); if (!G.Game.Get(n, false)) { G.Game.Set(n, true); G.Game.Keep(n); G.Game.Set("did_" + n, "1"); G.Game.AddSanity(4f, "voicemail:" + n); G.Run?.Mind.AddStrain(Mind.By.Joke); } if (beat != "") Count(beat); }
            else if (beat != "") { if (quiet && G.Run is { } r) r.Mind.Note(Habit.TALK, false, beat + ".answer"); book.Broken(id); }
            Save();
        }

        // ---- every frame
        internal void Tick(float dt)
        {
            if (s.Reel != null) { Prompt(dt); return; } // nobody writes to him in 1996
            if ((quietIn -= dt) <= 0f) { quietIn = .25f; quiet = Quiet(); }
            book.Tick(dt, quiet, shown != null && G.UI?.Answering == shown);
            // his voice, then what she writes back
            if (then != null && !s.Talking) { var (back, after) = then.Value; then = null; if (back != null) Queue.Add(back, MomQueue.Kind.Reply, s.Now + after); else if (roof) G.UI?.Fake("typing", 3f); }
            if (say.Count > 0 && then == null && !s.Talking && s.CutDepth == 0) { var (line, back, after) = say.Dequeue(); if (StoryState.Has(line)) { s.StartLine(line); if (G.Player?.Transform) G.Enemies?.MakeNoise(G.Player.Transform.position, Loud); } else StoryState.T(line); then = (StoryState.Has(back) ? back : null, after); }
            if (s.Live && s.CutDepth == 0 && Queue.Next(s.Now, s.Mom, book.Open, book.Stands != null, Voices > 0) is { } m) Send(m.id, m.kind);
            Prompt(dt);
            // a minute in which nothing goes forward wears him down
            if (Beats.Chapter(s.Beat?.Id) >= 2 && s.CutDepth == 0 && s.ObjectiveId != null) { slow = Mathf.Min(slow + dt, s.Now - s.Moved); if (slow >= 60f) { slow -= 60f; if (GameInput.IdleSeconds < MindGate.NoInput) G.Run?.Mind.AddStrain(Mind.By.LostMinute); } } else slow = 0f;
        }
        void Send(string id, MomQueue.Kind kind)
        {
            bool question = kind == MomQueue.Kind.Question; int before = book.Thumbs; var gone = kind == MomQueue.Kind.Reply ? null : book.Passes(question);
            if (gone != null)
            {
                // his thumb is quicker than he is
                if (StoryState.Has(FineLine)) G.UI?.Chat(StoryState.Speaker(new Line { Who = "danny" }) ?? "danny", StoryState.T(FineLine)); G.Audio?.Sfx("phone_buzz", G.Player?.Transform ? G.Player.Transform.position : null, .5f); if (gone.Calm) G.Run?.Mind.Note(Habit.TALK, false, gone.Beat + ".answer");
                if (before < 2 && book.Thumbs >= 2) Write(Stays, MomQueue.Kind.Story, 9f, float.MaxValue); Save(); Queue.Hold(s.Now + MomQueue.AfterThumb); return;
            }
            Queue.Sent(id, s.Now); s.FromHer(id); if (question) { book.Sent(id); Save(); }
        }
        void Prompt(float dt)
        {
            if (roof) return; var q = book.Stands; string want = q != null && s.Live && s.CutDepth == 0 && G.Player is not { IsPosing: true } ? q.Id : null; /* whoever stands as a figure has the same key for the raised hand: an answer would give him away. She waits until he is down */ if (want == shown) { shownFor += dt; if (shown != null && q.Step == QuestionBook.Step.Again && shownFor > 1f && G.UI?.Answering == null) shown = null; return; } // somebody has cleared the screen
            Take(); if (want == null) return; shown = want; G.UI?.AnswerPrompt(want, q.Step == QuestionBook.Step.Open ? QuestionBook.OpenFor : 0f);
        }
        /// <summary>Nothing that could come for him is within 18 m.</summary>
        static bool Quiet()
        {
            var e = G.Enemies; if (e == null || !G.Player?.Transform) return true; if (e.AnyoneHunting || e.Threat >= .15f) return false; Vector3 me = G.Player.Transform.position; bool Near(IActor a) => a?.Transform && (a.Transform.position - me).sqrMagnitude < QuestionBook.Far * QuestionBook.Far;
            if (e.Peeky is { Visible: true, State: not (PeekyState.Dormant or PeekyState.Sleep or PeekyState.Caring or PeekyState.Led) } p && Near(p)) return false; if (e.Mannequins != null) foreach (var m in e.Mannequins) if (m.State is MannequinState.Stalker or MannequinState.Hunting && Near(m)) return false; return true;
        }
    }
}
