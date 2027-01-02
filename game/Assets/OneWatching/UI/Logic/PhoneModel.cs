// What is on Danny's phone. Saved with the run and kept through death: messages do not un-arrive.
using System;
using System.Collections.Generic;
using Newtonsoft.Json;
namespace OneWatching.UI
{
    public sealed class PhoneModel
    {
        /// <summary>File: it came over the Wi-Fi, without a voicemail service behind it. Share: how far it was heard at most.</summary>
        public sealed class Voicemail { public string Id; public int Minute; public bool Heard, File; public float Share; }
        public enum Sent { /** saved before the phone knew */ Unknown, Delivered, Failed, Sending }
        public sealed class Message { public string From, Line, Text; public int Minute, At = -1; public bool Mine; public Sent State; }
        /// <summary>A call that rang and was not taken.</summary>
        public sealed class Missed { public string From; public int Minute; public bool Seen; }
        public List<Voicemail> Voicemails = new(); public List<Message> Messages = new(); public List<string> Notes = new(); public List<string> Albums = new(); public List<Missed> Calls = new(); /** voicemails that wait for a signal */ public List<string> Waiting = new(); public int UnreadMessages;
        [JsonIgnore] public int Version; public const string Code = "0614";
        public int NewVoicemails { get { int n = 0; foreach (var v in Voicemails) if (!v.Heard) n++; return n; } }
        /// <summary>False when it is there already, or has to wait because the phone has no connection of any kind.</summary>
        public bool AddVoicemail(string id, int minute, PhoneSignal signal = PhoneSignal.Full)
        {
            if (string.IsNullOrEmpty(id) || Voicemails.Exists(v => v.Id == id)) return false; if (signal == PhoneSignal.None) { if (!Waiting.Contains(id)) { Waiting.Add(id); Version++; } return false; }
            Waiting.Remove(id); Voicemails.Add(new Voicemail { Id = id, Minute = minute, File = signal != PhoneSignal.Full }); Version++; return true;
        }
        public void Heard(string id) => HeardTo(id, 1f);
        /// <summary>Listened as far as share. It never gets less, and the end counts as heard.</summary>
        public void HeardTo(string id, float share) { var v = Voicemails.Find(x => x.Id == id); if (v == null || share <= v.Share && v.Heard) return; if (share > v.Share) v.Share = Math.Min(1f, share); if (v.Share >= 1f && !v.Heard) { v.Heard = true; Version++; } }
        public float Share(string id) { var v = Voicemails.Find(x => x.Id == id); return v == null ? 0f : v.Heard ? 1f : v.Share; }
        public void MissCall(string from, int minute) { Calls.Add(new Missed { From = from, Minute = minute }); Version++; }
        /// <summary>Whose calls he has not seen yet, and how many. The last caller.</summary>
        public (string from, int count) Unseen() { string who = null; int n = 0; for (int i = Calls.Count - 1; i >= 0; i--) { if (Calls[i].Seen) continue; who ??= Calls[i].From; if (Calls[i].From == who) n++; } return (who, n); }
        public void SeeCalls() { foreach (var c in Calls) c.Seen = true; }
        public static bool IsMine(string from) => string.IsNullOrEmpty(from) || string.Equals(from, "me", StringComparison.OrdinalIgnoreCase) || string.Equals(from, "danny", StringComparison.OrdinalIgnoreCase);
        /// <summary>The same line from the same person arrives once: a reloaded checkpoint must not double a thread.</summary>
        public bool AddMessage(string from, string line, string text, int minute, PhoneSignal signal = PhoneSignal.Full)
        {
            if (line != null && Messages.Exists(m => m.Line == line && m.From == from)) return false; bool mine = IsMine(from); Messages.Add(new Message { From = from, Line = line, Text = text, Minute = minute, Mine = mine, State = !mine ? Sent.Unknown : signal switch { PhoneSignal.Full => Sent.Delivered, PhoneSignal.OneBar => Sent.Sending, _ => Sent.Failed } }); if (!mine) UnreadMessages++; Version++; return true;
        }
        /// <summary>What hung at "Sending..." has gone through, at that minute.</summary>
        public bool Deliver(int minute) { bool any = false; foreach (var m in Messages) if (m.State == Sent.Sending) { m.State = Sent.Delivered; m.At = minute; any = true; } if (any) Version++; return any; }
        /// <summary>No cell service in the mall until its router wakes up at c4.04. Only for messages saved before they knew it themselves.</summary>
        public static Sent StateOf(Message m) => m.State != Sent.Unknown ? m.State : m.Minute >= 451 && m.Minute < 888 ? Sent.Failed : Sent.Delivered;
        public bool AddNote(string id) { if (string.IsNullOrEmpty(id) || Notes.Contains(id)) return false; Notes.Add(id); Version++; return true; }
        public bool Unlocked(string album) => Albums.Contains(album.ToLowerInvariant());
        public bool Unlock(string album) { album = (album ?? "").ToLowerInvariant(); if (album.Length == 0 || Albums.Contains(album)) return false; Albums.Add(album); Version++; return true; }
        public string ToJson() => JsonConvert.SerializeObject(this);
        public static PhoneModel FromJson(string s) { try { return string.IsNullOrEmpty(s) ? new() : JsonConvert.DeserializeObject<PhoneModel>(s) ?? new(); } catch (JsonException) { return new(); } }
    }

    /// <summary>Four digits. 1996 and 0614 are both good guesses; only one is right.</summary>
    public sealed class CodeLock
    {
        public string Entered { get; private set; } = ""; public int Wrong { get; private set; } public bool Open { get; private set; } readonly string code; public CodeLock(string code) { this.code = code; }
        /// <returns>0 more digits needed, 1 open, -1 wrong</returns>
        public int Press(int digit) { if (Open) return 1; if (digit < 0 || digit > 9) return 0; Entered += digit; if (Entered.Length < code.Length) return 0; Open = Entered == code; Entered = ""; if (!Open) Wrong++; return Open ? 1 : -1; }
        public void Back() { if (Entered.Length > 0) Entered = Entered.Substring(0, Entered.Length - 1); }
    }
}
