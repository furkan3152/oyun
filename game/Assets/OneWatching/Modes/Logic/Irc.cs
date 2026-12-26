using System;
using System.Collections.Generic;
using System.Text;
namespace OneWatching.Modes
{
    /// <summary>One line of the chat protocol: @tags :prefix COMMAND params :trailing</summary>
    public sealed class IrcLine
    {
        public readonly Dictionary<string, string> Tags = new(StringComparer.Ordinal); public string Nick, Command; public readonly List<string> Params = new(); public string Trailing;
        public string Tag(string k) => Tags.TryGetValue(k, out var v) ? v : null;
        public string Channel => Params.Count > 0 && Params[0].StartsWith("#") ? Params[0].Substring(1) : null;

        /// <summary>Null for anything that is not a line of this protocol.</summary>
        public static IrcLine Parse(string s)
        {
            if (string.IsNullOrEmpty(s) || s.Length > 16384) return null; s = s.TrimEnd('\r', '\n'); var l = new IrcLine(); int i = 0;
            if (i < s.Length && s[i] == '@')
            {
                int e = s.IndexOf(' '); if (e < 0) return null;
                foreach (var part in s.Substring(1, e - 1).Split(';')) { int q = part.IndexOf('='); if (part.Length == 0) continue; if (q < 0) l.Tags[part] = ""; else l.Tags[part.Substring(0, q)] = Unescape(part.Substring(q + 1)); }
                i = e; while (i < s.Length && s[i] == ' ') i++;
            }
            if (i < s.Length && s[i] == ':') { int e = s.IndexOf(' ', i); if (e < 0) return null; var prefix = s.Substring(i + 1, e - i - 1); int b = prefix.IndexOf('!'); l.Nick = b >= 0 ? prefix.Substring(0, b) : prefix; i = e; while (i < s.Length && s[i] == ' ') i++; }
            int c = i; while (i < s.Length && s[i] != ' ') i++; if (i == c) return null; l.Command = s.Substring(c, i - c); foreach (char ch in l.Command) if (!(ch < 128 && char.IsLetterOrDigit(ch))) return null;
            while (i < s.Length)
            {
                while (i < s.Length && s[i] == ' ') i++; if (i >= s.Length) break;
                if (s[i] == ':') { l.Trailing = s.Substring(i + 1); break; }
                int e = s.IndexOf(' ', i); if (e < 0) e = s.Length; l.Params.Add(s.Substring(i, e - i)); i = e;
            }
            return l;
        }
        static string Unescape(string v)
        {
            if (v.IndexOf('\\') < 0) return v; var sb = new StringBuilder(v.Length);
            for (int i = 0; i < v.Length; i++) { if (v[i] != '\\') { sb.Append(v[i]); continue; } if (++i >= v.Length) break; sb.Append(v[i] switch { ':' => ';', 's' => ' ', 'r' => '\r', 'n' => '\n', var o => o }); }
            return sb.ToString();
        }
    }

    public struct RawChat { public string Id, Login, Name, Text, Color; public bool Mod, Broadcaster; }
    public enum TwitchState { Off, Connecting, Live, Retry, NoChannel, BadName, Suspended }

    /// <summary>
    /// The conversation with the chat server, without the socket: what to send, what a line means, when to give up and when to try again.
    /// Reads only. The login is the public guest name (justinfan + number) that needs no password; there is no code path that sends a chat message.
    /// </summary>
    public sealed class TwitchSession
    {
        public const string Url = "wss://irc-ws.chat.twitch.tv:443"; public const double JoinWait = 12, PingEvery = 240, DeadAfter = 330, StableAfter = 60;
        readonly string nick; double openedAt, lastLine, lastPing; int fails; bool open; readonly Random rng;
        public TwitchState State { get; private set; } = TwitchState.Off; public string Channel { get; private set; } public double RetryAt { get; private set; }
        public Action<string> Send; public Action<RawChat> OnChat; /// <summary>A moderator removed one user (login) or everyone (null).</summary>
        public Action<string> OnCleared; public Action<string> OnDeleted; /// <summary>Close the socket; Tick says when to open a new one.</summary>
        public Action Drop;
        public TwitchSession(int seed) { rng = new Random(seed); nick = "justinfan" + rng.Next(10000, 99999); }

        public static string CleanChannel(string s)
        {
            s = (s ?? "").Trim().ToLowerInvariant(); int i = s.LastIndexOf("twitch.tv/", StringComparison.Ordinal); if (i >= 0) s = s.Substring(i + 10); int q = s.IndexOfAny(new[] { '?', '/', '#' }, s.StartsWith("#") ? 1 : 0); if (q >= 0) s = s.Substring(0, q); s = s.TrimStart('#', '@');
            if (s.Length < 2 || s.Length > 25) return null; foreach (char c in s) if (!(c >= 'a' && c <= 'z' || c >= '0' && c <= '9' || c == '_')) return null; return s;
        }
        /// <returns>true when a socket should be opened now</returns>
        public bool Start(string channel, double now) { Channel = CleanChannel(channel); fails = 0; open = false; if (Channel == null) { State = TwitchState.BadName; return false; } State = TwitchState.Connecting; RetryAt = now; return true; }
        public void Stop() { State = TwitchState.Off; open = false; Channel = null; }

        public void Opened(double now)
        {
            if (Channel == null) return; open = true; openedAt = lastLine = lastPing = now; State = TwitchState.Connecting;
            Send?.Invoke("CAP REQ :twitch.tv/tags twitch.tv/commands"); Send?.Invoke("NICK " + nick); Send?.Invoke("JOIN #" + Channel);
        }
        /// <summary>The socket closed or could not open.</summary>
        public void Closed(double now)
        {
            open = false; if (State is TwitchState.Off or TwitchState.BadName or TwitchState.NoChannel or TwitchState.Suspended) return;
            fails++; double wait = Math.Min(60, Math.Pow(2, Math.Min(fails, 7) - 1)); RetryAt = now + wait * (0.75 + rng.NextDouble() * 0.5); State = TwitchState.Retry; // 1 2 4 .. 60 s, spread so that not everybody returns at once
        }
        /// <returns>true when it is time to open a socket</returns>
        public bool Tick(double now)
        {
            if (open)
            {
                if (State == TwitchState.Connecting && now - openedAt > JoinWait) { State = TwitchState.NoChannel; open = false; Drop?.Invoke(); return false; } // an unknown channel is simply never confirmed
                if (now - lastLine > DeadAfter) { Drop?.Invoke(); Closed(now); return false; }
                if (now - lastLine > PingEvery && now - lastPing > 30) { lastPing = now; Send?.Invoke("PING :1w"); }
                if (fails > 0 && State == TwitchState.Live && now - openedAt > StableAfter) fails = 0; return false;
            }
            if (State == TwitchState.Retry && now >= RetryAt) { State = TwitchState.Connecting; return true; }
            return false;
        }
        public void Receive(string raw, double now)
        {
            if (!open || raw == null) return; lastLine = now;
            foreach (var one in raw.Split('\n'))
            {
                var l = IrcLine.Parse(one); if (l == null) continue;
                switch (l.Command)
                {
                    case "PING": Send?.Invoke("PONG :" + (l.Trailing ?? (l.Params.Count > 0 ? l.Params[0] : "tmi.twitch.tv"))); break;
                    case "366": case "ROOMSTATE": if (State == TwitchState.Connecting) State = TwitchState.Live; break;
                    case "RECONNECT": Drop?.Invoke(); open = false; State = TwitchState.Retry; RetryAt = now + 0.5 + rng.NextDouble(); break; // planned restart of their server, not our failure
                    case "NOTICE": { var id = l.Tag("msg-id"); if (id is "msg_channel_suspended" or "tos_ban") { State = TwitchState.Suspended; open = false; Drop?.Invoke(); } break; }
                    case "CLEARCHAT": OnCleared?.Invoke(string.IsNullOrEmpty(l.Trailing) ? null : l.Trailing); break;
                    case "CLEARMSG": OnDeleted?.Invoke(l.Tag("target-msg-id")); break;
                    case "PRIVMSG": if (State == TwitchState.Connecting) State = TwitchState.Live; Chat(l); break;
                }
                if (!open) return;
            }
        }
        void Chat(IrcLine l)
        {
            if (l.Trailing == null || string.IsNullOrEmpty(l.Nick) || !string.Equals(l.Channel, Channel, StringComparison.OrdinalIgnoreCase)) return; var t = l.Trailing;
            if (t.Length > 9 && t[0] == '\u0001') { if (!t.StartsWith("\u0001ACTION ")) return; t = t.Substring(8).TrimEnd('\u0001'); }
            var badges = l.Tag("badges") ?? ""; var name = l.Tag("display-name");
            OnChat?.Invoke(new RawChat { Id = l.Tag("id"), Login = l.Nick.ToLowerInvariant(), Name = string.IsNullOrWhiteSpace(name) ? l.Nick : name.Trim(), Text = t, Color = l.Tag("color"), Broadcaster = badges.Contains("broadcaster/"), Mod = l.Tag("mod") == "1" });
        }
    }
}
