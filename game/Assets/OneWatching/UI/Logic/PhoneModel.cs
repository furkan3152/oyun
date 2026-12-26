// OWNER IN THIS WAVE: area "tasks" (docs/tech/architecture.md, "Who owns which file"). Night: please do not write here. Tasks removes this line when done.
// What is on Danny's phone. Saved with the run and kept through death: messages do not un-arrive.
using System;
using System.Collections.Generic;
using Newtonsoft.Json;
namespace OneWatching.UI
{
    public sealed class PhoneModel
    {
        public sealed class Voicemail { public string Id; public int Minute; public bool Heard; }
        public sealed class Message { public string From, Line, Text; public int Minute; public bool Mine; }
        public List<Voicemail> Voicemails = new(); public List<Message> Messages = new(); public List<string> Notes = new(); public List<string> Albums = new(); public int UnreadMessages;
        [JsonIgnore] public int Version; public const string Code = "0614";
        public int NewVoicemails { get { int n = 0; foreach (var v in Voicemails) if (!v.Heard) n++; return n; } }
        public bool AddVoicemail(string id, int minute) { if (string.IsNullOrEmpty(id) || Voicemails.Exists(v => v.Id == id)) return false; Voicemails.Add(new Voicemail { Id = id, Minute = minute }); Version++; return true; }
        public void Heard(string id) { var v = Voicemails.Find(x => x.Id == id); if (v != null && !v.Heard) { v.Heard = true; Version++; } }
        public static bool IsMine(string from) => string.IsNullOrEmpty(from) || string.Equals(from, "me", StringComparison.OrdinalIgnoreCase) || string.Equals(from, "danny", StringComparison.OrdinalIgnoreCase);
        /// <summary>The same line from the same person arrives once: a reloaded checkpoint must not double a thread.</summary>
        public bool AddMessage(string from, string line, string text, int minute)
        {
            if (line != null && Messages.Exists(m => m.Line == line && m.From == from)) return false; bool mine = IsMine(from); Messages.Add(new Message { From = from, Line = line, Text = text, Minute = minute, Mine = mine }); if (!mine) UnreadMessages++; Version++; return true;
        }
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
