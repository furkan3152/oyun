using System;
using System.Collections.Generic;
using UnityEngine;
namespace OneWatching
{
    // The night: what counts, what she asks, the text on the roof, the plinth, the hand, the end.
    public sealed partial class StoryContext
    {
        static Func<string, object> Tonight => G.Run != null ? G.Run.Night.Value : null; string Here => Beats.Short(S.Acting);

        // ---- what counts. Once per chance and run; a chance endings.json does not list counts nothing. beat: where the chance belongs, when it is finished somewhere else
        /// <summary>He did not do as he was told. Only for what somebody meant: never for a slip, a lost breath or a catch.</summary>
        public bool Refuse(string beat = null) { G.Run?.Mind.Note(Habit.OBEY, false, (beat ?? Here) + ".refuse"); return G.Run != null && G.Run.Night.Once(NightCounters.Refusals, beat ?? Here); }
        /// <summary>He went back for somebody.</summary>
        public bool Return(string beat = null) { G.Run?.Mind.Note(Habit.CARE, true, (beat ?? Here) + ".return"); return G.Run != null && G.Run.Night.Once(NightCounters.Returns, beat ?? Here); }
        /// <summary>He let somebody in without a prompt of hers: the call of c1.07. Her questions and voicemails count by themselves.</summary>
        public bool LetIn(string beat = null) { bool had = Counted(NightCounters.Answers, beat ?? Here); S.Desk.Count(beat ?? Here); return !had && Counted(NightCounters.Answers, beat ?? Here); }
        /// <summary>Things nobody asked him to touch, next to the way: used, or in reach and passed (PROBE). One chance, whichever of them he takes.</summary>
        public void Extras(string what, params StorySpot[] things) => S.Sides.Add(new SideChance(Here + "." + what, () => { foreach (var t in things) if (t != null && Near(t.Focus + Vector3.down * 1.1f, 3.5f)) return true; return false; }, () => { foreach (var t in things) if (t != null && t.Uses > 0) return true; return false; }));
        /// <summary>A room beside the way that the scene does not need: he goes in, or he comes by and does not (PROBE).</summary>
        public void SideRoom(string room) { if (G.Layout == null || !G.Layout.Rooms.TryGetValue(room, out var r)) { WarnOnce($"room '{room}' is not in the layout"); return; } S.Sides.Add(new SideChance(Here + "." + room, () => { var p = Me; return Mathf.Abs(p.y - r.Y) < 1.8f && Mathf.Max(r.XZ.xMin - p.x, p.x - r.XZ.xMax, 0f) + Mathf.Max(r.XZ.yMin - p.z, p.z - r.XZ.yMax, 0f) < 4f; }, () => Room == room)); }
        /// <summary>The same for anything else, said by the scene itself.</summary>
        public void Probe(string what, bool used = true) => G.Run?.Mind.Note(Habit.PROBE, used, Here + "." + what);
        public bool Counted(string counter, string beat) => G.Run != null && G.Run.Night.Has(counter, beat); public int Count(string counter) => G.Run?.Night.Count(counter) ?? 0;
        /** Little Echo, c2.04 or c4.03 */ public void TakeHerAlong() => Keep("doll_in_bag", true); public bool SheIsWithHim => Get("doll_in_bag", false);
        /// <summary>The version of a slot of mind.json for this night: "neutral", "hide+" and so on. The same answer every time, also after a death.</summary>
        public string Version(string slot) => G.Run?.Mind.Pick(slot, G.Game?.RunTime ?? 0f) ?? Mind.Neutral;
        /// <summary>Whether the moment of an ending leads anywhere tonight.</summary>
        public static bool Offered(string ending) => EndingBook.Current.Offered(ending, Tonight);

        // ---- she writes
        /// <summary>A message of hers that can be answered. Everything after it runs by itself, also when this scene is over: twenty seconds, once more when it is quiet, his thumb, the roof; his answer (_reply_01), and what she writes back (_reply_chat_01).</summary>
        /// <param name="id">"c2_07_chat_01"</param> <param name="reply">seconds after his answer until she writes back</param>
        public void Question(string id, float reply = 4f) => S.Desk.Ask(id, reply);
        /// <summary>A message of hers that belongs to the scene. It is never lost: if it has not come when he leaves, it comes in the next scene.</summary>
        public void FromHer(string id, float after = 0f) => S.Desk.Write(id, MomQueue.Kind.Story, after, float.MaxValue);
        /// <summary>A warning, or something she writes because of a habit: only when nothing of the story is near, and dropped after some seconds.</summary>
        public void Aside(string id, float patience = 30f) => S.Desk.Write(id, MomQueue.Kind.Habit, 0f, patience);
        /// <summary>A real audience may decide something that harms nobody (16-two-player-and-modes.md, 4.2). Danny never waits for it. Without an audience, or when nobody votes, nothing happens and everything stays as it was.</summary>
        public void Vote(string prompt, string[] options, Action<StoryContext, int> picked)
        {
            if (G.Modes == null || Speedrun) return; var text = new string[options.Length]; for (int i = 0; i < text.Length; i++) text[i] = T(options[i]); var t = Token; G.Modes.StartVote(T(prompt), text, 20f, w => { if (w >= 0 && !t.IsCancellationRequested) picked(this, w); });
        }
        /// <summary>He is answering, or she is about to write back. For a scene that should not end in the middle of it.</summary>
        public bool Answering => !Speedrun && S.Desk.Busy; // against the clock nobody waits for him: the question stays open on the phone
        /// <summary>"user_4471829 is typing..." stands there for a while, and nothing comes.</summary>
        /// <param name="line">what she writes and deletes again, letter by letter. Null: only that she is typing</param>
        public void Typing(float seconds, string line = null) => G.UI?.Fake(line == null ? "typing" : "typing:" + line, seconds);

        // ---- c4.10
        /// <summary>The text on the roof. Above it the thread, below that what he left unanswered tonight, each with the prompt under it; what is written is decided with the first letter. Speedrun: the thumbs begin at once.</summary>
        /// <param name="thread">line ids above it, oldest first; "me:" in front of his own</param>
        /// <returns>"stage", "come" or "fine"; also the flag night_text</returns>
        public async Awaitable<string> NightText(params string[] thread)
        {
            string text = null; var lines = new List<string>(thread ?? Array.Empty<string>()); lines.AddRange(S.Desk.Roof()); var args = new PageArgs { Thread = lines }; if (Speedrun) args.WriteAlone = 0f;
            void Decide() { if (text != null) return; S.Desk.RoofDone(); text = EndingBook.Current.NightText(S.Beat?.Id, Tonight) ?? EndingBook.Current.NightText("c4.10", Tonight) ?? RoofText.Fine; Keep("night_text", text); args.Write = RoofText.Steps(text, T("c4_10_ui_10"), T("c4_10_ui_15"), T("c4_10_ui_14"), T("c4_10_ui_09")); }
            args.Event = e => { if (e == "first") Decide(); else if (e == "typed:0" && text == RoofText.Fine) Beside(async c => { await c.Wait(.9f); await c.Say("c4_10_danny_05"); }); };
            S.Progress(); if (G.UI != null) using (Goal("wait", "night_text")) await G.UI.Page("write", args, Token); Decide(); S.Progress(); G.Game?.AddSanity(RoofText.Sanity(text), SanityReason.Story + ":c4.10"); return text;
        }
        /// <summary>Speedrun: what he left unanswered comes in while he walks, one after the other.</summary>
        public async Awaitable LateWhileWalking(float each = 3f)
        {
            foreach (var id in S.Desk.Roof()) { S.FromHer(id); G.UI?.AnswerPrompt(id, each); bool Answered() => S.Desk.Book.Of(id) is { Step: QuestionBook.Step.Answered }; if (await Until(Answered, each)) await Until(() => !S.Desk.Busy, 6f); }
            S.Desk.RoofDone();
        }

        // ---- c5.05
        /// <summary>He stands on number eight and the red light is out. Counts until he steps down or the time is full; the ending decides itself when the scene is over.</summary>
        /// <param name="cue">0 to 3: the four moments (8, 15, 24, 30 s)</param> <param name="stuck">the first step of somebody who has never refused anything does nothing yet</param>
        /// <returns>"stays" · "down" he stepped down · "gone" nobody was there · and when it is not offered, after four seconds: "come" his mother is coming, "doll" he has people, "no" he has had enough</returns>
        public async Awaitable<string> Plinth(Action<int> cue = null, Action stuck = null)
        {
            const string Seconds = "plinth_seconds", Input = "plinth_input"; Set(Seconds, 0); Set(Input, false);
            if (!Offered(Endings.NumberEight)) { await Wait(4f); G.Player?.LeavePose(); return Get("night_text", "") == RoofText.Come ? "come" : Offered(Endings.TakeHisHand) ? "doll" : "no"; }
            float need = (float)(EndingBook.Current.Variables[Seconds].Max ?? 30); var m = new PlinthMeter(need, Count(NightCounters.Refusals) == 0); using var g = Goal("wait", "plinth");
            while (true)
            {
                bool stopped = Dt <= 0f || !Application.isFocused && !Application.isBatchMode || (G.Game?.Paused ?? false); float dt = stopped ? 0f : Dt; bool eyes = dt > 0f && GameInput.LookDelta(Time.unscaledDeltaTime).magnitude / dt > 4f, breath = GameInput.Held(GameAction.HoldBreath) || GameInput.Held(GameAction.Breathe);
                var now = m.Tick(dt, stopped, GameInput.Move.magnitude, eyes, breath); if (!stopped) { Set(Seconds, (int)m.Seconds); Set(Input, m.Input); }
                switch (now)
                {
                    case PlinthMeter.Is.Beat: cue?.Invoke(m.Cue); break; case PlinthMeter.Is.Stuck: stuck?.Invoke(); break;
                    case PlinthMeter.Is.Stays: cue?.Invoke(PlinthMeter.Cues.Length - 1); Set(Seconds, (int)need); return "stays";
                    case PlinthMeter.Is.Down: Set(Seconds, Mathf.Min((int)m.Seconds, (int)need - 1)); G.Player?.LeavePose(); return "down"; case PlinthMeter.Is.Gone: G.Player?.LeavePose(); return "gone";
                }
                await Frame();
            }
        }
        // ---- c5.06
        /// <summary>He has taken the hand. True when it leads somewhere: then the scene goes the way, and Take His Hand follows by itself. False: it pulls, lets go, and is held out again.</summary>
        public bool TakeHand() { Set("hand_taken", true); return Offered(Endings.TakeHisHand); }

        // ---- the end
        /// <summary>His hand has decided the night: second 30 on the plinth, the hand held, turn 140. Against the clock the run is over here, the card comes, and whoever wants to see the ending goes on from this line as in any other night. Otherwise nothing happens.</summary>
        public async Awaitable ByHand() { if (Speedrun && G.Modes != null && G.Run is { } run && EndingBook.Current.Resolve(S.Beat.Id, run.Night.Value) is { } e) await G.Modes.Decided(e.Id, Token); }
        /// <summary>The ending that is playing, or has just played: for the two officers. Null before the night is decided.</summary>
        public EndingBook.Ending Ending => S.Ending;
        /// <summary>The credits run over this picture instead of black. What is playing (music, birds, applause) goes on under them until the next scene changes it.</summary>
        public void CreditsOver(Texture picture) => S.CreditsPicture = picture;
        /// <summary>The two officers inside another scene (The Red Light: "middle"). In the other endings they come by themselves.</summary>
        public async Awaitable Officers() => await runner.Inside(StoryRunner.Epilogue, this);
    }
}
