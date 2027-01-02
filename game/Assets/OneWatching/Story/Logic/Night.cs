// Decisions of the night that can be tested without a scene: her questions and what becomes of them, the one queue she writes through, the text on the roof, the thirty seconds on the plinth.
using System;
using System.Collections.Generic;
using Newtonsoft.Json;
namespace OneWatching
{
    /// <summary>What user_4471829 has asked tonight and what became of it. Three chances: under her message, once more when it is quiet, and on the roof, where his mother's name stands above it. Kept through death.</summary>
    [JsonObject(MemberSerialization.OptIn)]
    public sealed class QuestionBook
    {
        /** Queued: written, not sent yet. Waits: went by, comes back when it is quiet. Thumb: went by twice, his thumb has sent "im fine" */
        public enum Step { Queued, Open, Waits, Again, Thumb, Answered }
        public const float OpenFor = 20f, /** nothing within so many metres is quiet */ Far = 18f, /** it does not come back in the same breath */ Breather = 8f; public const int OnTheRoof = 3;
        [JsonObject(MemberSerialization.OptIn)]
        public sealed class Question
        {
            [JsonProperty] public string Id; [JsonProperty] public Step Step; /** a voicemail that was broken off: comes back like a question, never as "im fine", never on the roof */ [JsonProperty] public bool Voice; /** it could once be read in peace */ [JsonProperty] public bool Calm; /** seconds after the answer until she writes back */ [JsonProperty] public float Reply = 4f;
            /** from a beat that lies ahead again: sleeps until it is asked anew */ [JsonProperty] public bool Held; /** it stood there before a death */ [JsonProperty] public bool Second; internal float Since; public string Beat => BeatOf(Id);
        }
        [JsonProperty] readonly List<Question> all = new();
        /// <summary>"c2_07_chat_01" -> "c2.07".</summary>
        public static string BeatOf(string id) { var p = (id ?? "").Split('_'); return p.Length < 2 ? id ?? "" : p[0] + "." + p[1]; }
        public Question Of(string id) => all.Find(q => q.Id == id); public int Thumbs => all.FindAll(q => q.Step == Step.Thumb).Count;
        /// <summary>The prompt that belongs on the screen now, or null.</summary>
        public Question Stands => all.Find(q => !q.Held && q.Step is Step.Open or Step.Again);
        /// <summary>He may still answer it for twenty seconds: nobody writes over it.</summary>
        public bool Open => all.Exists(q => q.Step == Step.Open && !q.Held);
        /// <summary>A scene asks. False when there is nothing left to ask: he has answered, or his thumb has.</summary>
        public bool Ask(string id, float reply = 4f)
        {
            var q = Of(id); if (q == null) { all.Add(new Question { Id = id, Reply = reply }); return true; } if (q.Step is Step.Thumb or Step.Answered) return false; if (!q.Held) return false;
            q.Held = false; q.Second = true; q.Step = Step.Queued; q.Since = 0f; return true;
        }
        /// <summary>Her message stands in the chat. One that went by before a death does not start from the beginning.</summary>
        public void Sent(string id) { var q = Of(id); if (q != null && q.Step == Step.Queued) { q.Step = q.Second ? Step.Waits : Step.Open; q.Since = 0f; } }
        /// <summary>He has broken off a voicemail. It can be had again.</summary>
        public void Broken(string id) { var q = Of(id); if (q != null) return; all.Add(new Question { Id = id, Voice = true, Step = Step.Waits }); }
        /// <summary>True the first time.</summary>
        public bool Answer(string id) { var q = Of(id); if (q == null) all.Add(q = new Question { Id = id }); if (q.Step == Step.Answered) return false; q.Step = Step.Answered; q.Held = false; return true; }
        /// <param name="quiet">nothing within 18 m</param> <param name="shown">the prompt is still on the screen: a hand that has something else to do gets more time</param>
        public void Tick(float dt, bool quiet, bool shown = false)
        {
            foreach (var q in all)
            {
                if (q.Held) continue; q.Since += dt; if (q.Step is Step.Open or Step.Again && quiet) q.Calm = true;
                if (q.Step == Step.Open && q.Since >= (shown ? OpenFor * 2f : OpenFor)) { q.Step = Step.Waits; q.Since = 0f; } else if (q.Step == Step.Waits && quiet && q.Since >= Breather && Stands == null) { q.Step = Step.Again; q.Since = 0f; q.Calm = true; }
            }
        }
        /// <summary>She is about to write something else. What stood there for the second time goes by for good, and so does whatever still waits when she asks something new. Returns the question his thumb answers now, or null.</summary>
        public Question Passes(bool question)
        {
            Question gone = null; foreach (var q in all) { if (q.Held || !(q.Step == Step.Again || question && q.Step is Step.Waits or Step.Open)) continue; q.Step = Step.Thumb; if (!q.Voice) gone = q; }
            return gone;
        }
        /// <summary>The last ones he never answered, oldest first. Nothing else of them is left to come.</summary>
        public List<Question> Roof() { var l = all.FindAll(q => q.Step != Step.Answered && !q.Voice && !q.Held); return l.Count > OnTheRoof ? l.GetRange(l.Count - OnTheRoof, OnTheRoof) : l; }
        /// <summary>After a load or a death. before: the beat of a question lies behind the place where he goes on.</summary>
        public void Reload(Func<string, bool> before)
        {
            foreach (var q in all) { if (q.Step is Step.Open or Step.Again) q.Step = Step.Waits; q.Since = 0f; }
            foreach (var q in all.ToArray()) { bool past = q.Voice || before(q.Beat); if (past) q.Held = false; else if (q.Step == Step.Queued && !q.Second) all.Remove(q); else if (q.Step is Step.Queued or Step.Waits) q.Held = true; }
        }
        /// <summary>Written and not sent when he left: they go out where he is now.</summary>
        public List<string> Queued() => all.FindAll(q => q.Step == Step.Queued && !q.Held).ConvertAll(q => q.Id);
    }

    /// <summary>The one queue for everything she writes. Sixty seconds from her voice (MomClock), forty between two questions, nothing over a question he may still answer. Only small talk is dropped.</summary>
    public sealed class MomQueue
    {
        public enum Kind { /** belongs to the scene */ Story, Question, /** what she writes back */ Reply, /** because of a habit, or a warning: waits behind everything else and is dropped rather than late */ Habit }
        public const float BetweenQuestions = 40f, /** nothing of the story may be this near */ Room = 10f, /** he has sent "im fine", then she writes */ AfterThumb = 2.5f;
        sealed class Item { public string Id; public Kind Kind; public float At, Until; } readonly List<Item> all = new(); float asked = -9999f, hold = -9999f;
        public int Count => all.Count; public bool Has(string id) => all.Exists(i => i.Id == id);
        public void Add(string id, Kind kind, float at, float until = float.MaxValue) { if (!Has(id)) all.Add(new Item { Id = id, Kind = kind, At = at, Until = until }); }
        public void Hold(float until) => hold = Math.Max(hold, until); public void Remove(string id) => all.RemoveAll(i => i.Id == id); public void Clear() { all.Clear(); asked = hold = -9999f; }
        /// <summary>What may go out now. The caller sends it and says so with Sent.</summary>
        /// <param name="open">a prompt has its twenty seconds</param> <param name="stands">any prompt is on the screen</param> <param name="voice">her voice is waiting for its turn: it goes first</param>
        public (string id, Kind kind)? Next(float now, MomClock clock, bool open, bool stands, bool voice)
        {
            all.RemoveAll(i => i.Until < now); if (voice || now < hold || clock.UntilChat(now) > 0f) return null;
            foreach (var i in all) if (i.Kind == Kind.Reply) { if (i.At <= now) return (i.Id, i.Kind); return null; }
            if (open) return null;
            foreach (var i in all) { if (i.Kind == Kind.Habit || i.At > now) continue; if (i.Kind == Kind.Question && now - asked < BetweenQuestions) return null; return (i.Id, i.Kind); }
            if (stands || all.Exists(i => i.Kind != Kind.Habit && i.At < now + Room)) return null; var h = all.Find(i => i.Kind == Kind.Habit && i.At <= now); return h == null ? null : (h.Id, h.Kind);
        }
        public void Sent(string id, float now) { var i = all.Find(x => x.Id == id); if (i == null) return; if (i.Kind == Kind.Question) asked = now; all.Remove(i); }
    }

    /// <summary>What his thumbs write on the roof.</summary>
    public static class RoofText
    {
        public const string Come = "come", Stage = "stage", Fine = "fine";
        /// <param name="text">id from endings.json</param> <param name="come">"can you come get me"</param> <param name="lights">the second message of somebody who already sees it as a shot</param> <param name="start">the letters that are taken back</param>
        public static List<WriteStep> Steps(string text, string come, string lights, string start, string fine) => text switch
        {
            Stage => new() { new() { Text = come, Pause = .8f, Send = true }, new() { Text = lights, Pause = 1.1f, Send = true } },
            Come => new() { new() { Text = come, Pause = 1.6f, Send = true } },
            _ => new() { new() { Text = start, Pause = 1.8f }, new() { Delete = start?.Length ?? 0, Pause = 1.2f }, new() { Text = fine, Pause = .8f, Send = true } }
        };
        /// <summary>Beat sheet 0.4: what it does to him.</summary>
        public static float Sanity(string text) => text == Come ? 10f : -5f;
    }

    /// <summary>He stands on number eight, the red light is out, and nothing holds him. Whoever stays has known for fifteen seconds that he could go; whoever has left the room does not end here.</summary>
    public sealed class PlinthMeter
    {
        public static readonly float[] Cues = { 8f, 15f, 24f, 30f }; /** eyes or breath, on purpose, within these seconds */ public const float Alive = 15f, OnPurpose = .3f, Push = .5f, SlowLegs = 1f;
        public enum Is { Standing, /** the next cue is due: Cue says which */ Beat, /** a first step that does nothing yet */ Stuck, Down, /** the time is full and somebody is there */ Stays, /** the time is full and nobody is */ Gone }
        readonly float needed; readonly bool slow; float moved, last = -999f, stuck = -1f; bool armed; public float Seconds { get; private set; } public int Cue { get; private set; } = -1; public bool Input => Seconds - last <= Alive;
        /// <param name="slow">he has not refused anything all night</param>
        public PlinthMeter(float needed, bool slow) { this.needed = needed; this.slow = slow; }
        /// <param name="stopped">pause, or the window has no focus</param> <param name="push">movement, 0 to 1</param> <param name="eyes">the view is moved beyond the dead zone</param>
        public Is Tick(float dt, bool stopped, float push, bool eyes, bool breath)
        {
            if (stopped || dt <= 0f) return Is.Standing; Seconds += dt; if (breath) last = Seconds; moved = eyes ? moved + dt : Math.Max(0f, moved - dt * .5f); if (moved >= OnPurpose) last = Seconds;
            if (stuck >= 0f) return (stuck += dt) >= SlowLegs ? Is.Down : Is.Standing;
            if (push < Push) armed = true; else if (armed) { if (!slow) return Is.Down; stuck = 0f; last = Seconds; return Is.Stuck; } // a key that was down before the light went out is no step
            if (Seconds >= needed) return Input ? Is.Stays : Is.Gone;
            if (Cue + 1 < Cues.Length && Seconds >= Cues[Cue + 1]) { Cue++; return Is.Beat; } return Is.Standing;
        }
    }
}
