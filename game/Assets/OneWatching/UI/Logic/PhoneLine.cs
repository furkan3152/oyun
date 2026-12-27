// What stands where the bars are, and the four small things the phone does with a held key, a call, a text and a voicemail. No Unity objects: all of it is tested without a scene.
using System;
using System.Collections.Generic;
using System.Text;
namespace OneWatching.UI
{
    /// <summary>What works since when (beat sheet, 0.14).</summary>
    public static class PhoneLine
    {
        /// <summary>The signal a beat has when it says nothing. Null: a beat beside the way, it keeps what was there.</summary>
        public static PhoneSignal? At(string beat)
        {
            string s = Beats.Short(beat); if (s.StartsWith("co1", StringComparison.Ordinal)) return PhoneSignal.Full; if (s.StartsWith("co", StringComparison.Ordinal)) return PhoneSignal.Wifi; if (s.StartsWith("end.", StringComparison.Ordinal)) return PhoneSignal.WifiCalling;
            return Beats.Chapter(beat) switch { 0 => PhoneSignal.Full, 1 => s == "c1.12" ? PhoneSignal.Wifi : PhoneSignal.Full, 2 or 3 => PhoneSignal.Wifi, 4 => s == "c4.10" ? PhoneSignal.OneBar : PhoneSignal.Wifi, 5 => PhoneSignal.WifiCalling, _ => null };
        }
        /// <summary>From the fall in c5.03 on.</summary>
        public static bool Cracked(string beat) { string s = Beats.Short(beat); return s.StartsWith("end.", StringComparison.Ordinal) || Beats.Chapter(beat) == 5 && s is not ("c5.21" or "c5.01" or "c5.02"); }
        /// <summary>Chat and stream need the Wi-Fi or a real network.</summary>
        public static bool Online(PhoneSignal s) => s != PhoneSignal.None;
        /// <summary>Somebody can ring him.</summary>
        public static bool Rings(PhoneSignal s) => s is PhoneSignal.Full or PhoneSignal.WifiCalling;
        /// <summary>The older half of every page loads: once there has been a bar, tonight.</summary>
        public static bool Loads(PhoneSignal s) => s is PhoneSignal.OneBar or PhoneSignal.WifiCalling;
        public static string Word(PhoneSignal s) => s switch { PhoneSignal.None => "ui_phone_none", PhoneSignal.Wifi => "ui_phone_noservice", PhoneSignal.OneBar => "ui_phone_bar", PhoneSignal.WifiCalling => "ui_phone_wificalling", _ => "ui_phone_wifi" };
        /// <summary>How far a voicemail has played: line n of these, and the part of it. Long lines weigh more.</summary>
        public static float Share(IReadOnlyList<string> lines, int line, float part) { float all = 0f, now = 0f; for (int i = 0; i < lines.Count; i++) { float w = 12f + lines[i].Length; all += w; now += i < line ? w : i == line ? w * Math.Min(1f, Math.Max(0f, part)) : 0f; } return all > 0f ? now / all : 1f; }
        /// <summary>What the phone says when he rings somebody himself. Calls can come in after the roof, none can go out.</summary>
        public static string Refuses(PhoneSignal s) => s == PhoneSignal.WifiCalling ? "ui_phone_noaddress" : "ui_phone_callfailed";
    }
    /// <summary>The story sets a signal, and it holds until the evening itself moves on to another one.</summary>
    public sealed class SignalKeeper
    {
        PhoneSignal evening = PhoneSignal.Full; PhoneSignal? set; public PhoneSignal Now => set ?? evening;
        /// <summary>True when what stands there has changed.</summary>
        public bool Beat(string beat) { var was = Now; if (PhoneLine.At(beat) is { } s && s != evening) { evening = s; set = null; } return was != Now; }
        public bool Set(PhoneSignal s) { var was = Now; set = s; return was != Now; }
        public string Save() => (int)evening + (set is { } s ? "," + (int)s : "");
        public void Load(string s) { evening = PhoneSignal.Full; set = null; var p = (s ?? "").Split(','); if (int.TryParse(p[0], out int e)) evening = (PhoneSignal)e; if (p.Length > 1 && int.TryParse(p[1], out int o)) set = (PhoneSignal)o; }
    }

    /// <summary>One key, held for a moment, and only when the hand is free: whoever opens a drawer does not answer anybody, and a key that was down before does not count.</summary>
    public sealed class HoldKey
    {
        public readonly float Need; float t; bool armed; public HoldKey(float need = .4f) => Need = need; public float Share => Math.Min(1f, t / Need);
        public bool Tick(bool free, bool down, bool held, float dt)
        {
            if (!free || !held) { armed = false; t = 0f; return false; } if (down) armed = true; if (!armed) return false; t += dt; if (t < Need) return false; t = 0f; armed = false; return true;
        }
        public void Drop() { armed = false; t = 0f; }
    }

    /// <summary>[E] Answer. One stands under the chat, and on the roof one under each of her last questions.</summary>
    public sealed class Answers
    {
        /// <summary>How long his eyes have to rest on a message before the prompt stands under it.</summary>
        public const float Rest = 1f;
        sealed class One { public string Id, Under; public float Left; }
        readonly List<One> all = new(); string rested; float rest; public int Version { get; private set; }
        /// <param name="seconds">0: until it is taken away</param>
        public void Ask(string id, float seconds, string under)
        {
            if (string.IsNullOrEmpty(id)) { if (all.Count > 0) Version++; all.Clear(); return; } if (string.IsNullOrEmpty(under)) under = null;
            all.RemoveAll(o => o.Id == id || o.Under == under); all.Add(new One { Id = id, Under = under, Left = seconds > 0f ? seconds : float.PositiveInfinity }); Version++;
        }
        /// <summary>Under the chat, or null.</summary>
        public string Chat => all.Find(o => o.Under == null)?.Id;
        /// <summary>Under this message, or null.</summary>
        public string Under(string message) => message == null ? null : all.Find(o => o.Under == message)?.Id;
        /// <summary>The prompt that can be answered right now: the one under the message he rests on, else the one under the chat.</summary>
        public string Now => rest >= Rest && Under(rested) is { } u ? u : Chat; /** the message with the prompt under it */ public string Resting => rest >= Rest && Under(rested) != null ? rested : null;
        /// <summary>Any that waits, seen or not.</summary>
        public string First => Now ?? (all.Count > 0 ? all[0].Id : null);
        /// <param name="message">the message in the phone he looks at, or null</param> <param name="pale">his hand has something else to do: the prompt stays, and its time runs at half the speed</param>
        public void Tick(string message, bool pale, float dt)
        {
            if (message != rested) { rested = message; rest = 0f; } else if (message != null) rest += dt;
            for (int i = all.Count - 1; i >= 0; i--) { var o = all[i]; if ((o.Left -= pale ? dt * .5f : dt) > 0f) continue; all.RemoveAt(i); Version++; }
        }
        /// <summary>He has answered it. Returns its id.</summary>
        public string Take() { var id = Now; if (id == null) return null; all.RemoveAll(o => o.Id == id); rest = 0f; Version++; return id; }
    }

    /// <summary>A text that writes itself. Whatever keys are pressed, the letters that appear are his; left alone for a while, the thumbs go on without him.</summary>
    public sealed class SelfWriting
    {
        /// <summary>Letters a second when nobody presses anything, and while a key stays down.</summary>
        public const float Alone = 5.5f, Held = 9f, Repeat = .35f;
        readonly Func<IReadOnlyList<WriteStep>> ask; readonly float wait; IReadOnlyList<WriteStep> steps; int step = -1, done; float pause, idle, down, owed; readonly StringBuilder text = new();
        public string Text => text.ToString(); public readonly List<string> Sent = new(); public bool Begun => steps != null; public bool Done => steps != null && step >= steps.Count; /** he looks at what stands there; keys do nothing */ public bool Waits => pause > 0f; public bool ByItself { get; private set; }
        /// <summary>A letter came or went; the letters of step n stand there (its pause begins); a message went out.</summary>
        public Action<bool> Letter; public Action<int> Typed; public Action<string> Send;
        /// <param name="steps">asked for once, when the first letter is typed</param>
        public SelfWriting(Func<IReadOnlyList<WriteStep>> steps, float alone = 20f) { ask = steps; wait = alone; }
        public void Key() { idle = 0f; One(); }
        void One()
        {
            if (Done || Waits) return; if (steps == null) { steps = ask() ?? Array.Empty<WriteStep>(); step = 0; done = 0; if (Done) return; } var s = steps[step];
            if (done < s.Delete) { done++; if (text.Length > 0) text.Length--; Letter?.Invoke(false); } else if (done - Math.Max(0, s.Delete) < (s.Text?.Length ?? 0)) { text.Append(s.Text[done - Math.Max(0, s.Delete)]); done++; Letter?.Invoke(true); }
            if (done < Math.Max(0, s.Delete) + (s.Text?.Length ?? 0)) return; pause = Math.Max(s.Pause, 1e-3f); Typed?.Invoke(step);
        }
        void After()
        {
            if (steps[step].Send) { var t = text.ToString(); text.Clear(); Sent.Add(t); Send?.Invoke(t); } step++; done = 0;
        }
        /// <param name="held">some key is down</param>
        public void Tick(bool held, float dt)
        {
            if (Done) return; if (Waits) { pause -= dt; if (pause <= 0f) { pause = 0f; After(); } return; }
            down = held ? down + dt : 0f; idle = held ? 0f : idle + dt; if (idle >= wait) ByItself = true; float rate = down > Repeat ? Held : ByItself ? Alone : 0f; if (rate <= 0f) { owed = 0f; return; }
            for (owed += rate * dt; owed >= 1f && !Done && !Waits; owed--) One();
        }
    }

    /// <summary>Somebody rings. It stops by itself, he takes it, or he puts it away.</summary>
    public sealed class Incoming
    {
        public readonly string From; public float Left { get; private set; } public string Result { get; private set; } public float Talks { get; private set; } public bool Rings => Result == null; public bool Talking => Result == "answered" && !Over; public bool Over { get; private set; }
        public Incoming(string from, float seconds) { From = from; Left = seconds > 0f ? seconds : float.PositiveInfinity; }
        public void Answer() { if (Rings) Result = "answered"; } public void Decline() { if (Rings) { Result = "declined"; Over = true; } } public void HangUp() { if (Rings) Result = "missed"; Over = true; }
        public void Tick(float dt) { if (Rings) { if ((Left -= dt) <= 0f) { Result = "missed"; Over = true; } } else if (!Over) Talks += dt; }
    }
}
