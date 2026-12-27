using System;
using System.Collections.Concurrent;
using System.Net.WebSockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
namespace OneWatching.Modes
{
    /// <summary>The socket under TwitchSession. Encrypted, reads in the background, hands lines to the game thread. Nothing is written to disk or to the log.</summary>
    public sealed class TwitchClient : IDisposable
    {
        const int MaxQueue = 4000, MaxMessage = 256 * 1024;
        sealed class Link { public ClientWebSocket Socket; public CancellationTokenSource Stop; public readonly ConcurrentQueue<string> In = new(), Out = new(); public readonly SemaphoreSlim Wake = new(0); public volatile bool Opened, Closed; public bool Told; }
        readonly System.Diagnostics.Stopwatch spent = new(); bool told; Link link; public readonly TwitchSession Session; readonly Uri url;
        public TwitchClient(int seed, string address = TwitchSession.Url) { url = new Uri(address); Session = new TwitchSession(seed) { Send = s => { var l = link; if (l == null) return; l.Out.Enqueue(s); l.Wake.Release(); }, Drop = Drop }; }
        public void Connect(string channel, double now) { Drop(); if (Session.Start(channel, now)) Open(); }
        public void Disconnect() { Session.Stop(); Drop(); }
        public void Dispose() => Disconnect();

        /// <summary>Call every frame on the game thread.</summary>
        public void Pump(double now)
        {
            var l = link; if (l != null)
            {
                if (l.Opened && !l.Told) { l.Told = true; Session.Opened(now); }
                spent.Restart(); // a flood costs the picture two thousandths of a second and no more; what does not fit is dropped at the other end
                while (link == l && spent.Elapsed.TotalMilliseconds < 2 && l.In.TryDequeue(out var s)) try { Session.Receive(s, now); } catch (Exception x) { if (!told) { told = true; UnityEngine.Debug.LogWarning("Stream chat: a line could not be read (" + x.GetType().Name + ")"); } } // never the line itself
                if (link == l && l.Closed && l.In.IsEmpty) { Drop(); Session.Closed(now); }
            }
            if (Session.Tick(now)) Open();
        }
        void Drop() { var l = link; link = null; if (l == null) return; try { l.Stop.Cancel(); l.Socket.Abort(); } catch (ObjectDisposedException) { } }
        void Open() { Drop(); var l = link = new Link { Socket = new ClientWebSocket(), Stop = new CancellationTokenSource() }; l.Socket.Options.KeepAliveInterval = TimeSpan.FromSeconds(30); Task.Run(() => Run(l)); }

        async Task Run(Link l)
        {
            var ct = l.Stop.Token;
            try
            {
                using (var limit = CancellationTokenSource.CreateLinkedTokenSource(ct)) { limit.CancelAfter(10000); await l.Socket.ConnectAsync(url, limit.Token).ConfigureAwait(false); }
                l.Opened = true; var writer = Write(l, ct); await Read(l, ct).ConfigureAwait(false); l.Stop.Cancel(); await writer.ConfigureAwait(false);
            }
            catch (Exception) { } // whatever went wrong, the session sees a closed line and tries again
            finally { l.Closed = true; l.Socket.Dispose(); }
        }
        static async Task Write(Link l, CancellationToken ct)
        {
            try { while (!ct.IsCancellationRequested) { await l.Wake.WaitAsync(ct).ConfigureAwait(false); if (l.Out.TryDequeue(out var s)) await l.Socket.SendAsync(new ArraySegment<byte>(Encoding.UTF8.GetBytes(s + "\r\n")), WebSocketMessageType.Text, true, ct).ConfigureAwait(false); } }
            catch (Exception) { }
        }
        static async Task Read(Link l, CancellationToken ct)
        {
            var buf = new byte[16384]; int n = 0;
            while (!ct.IsCancellationRequested)
            {
                if (n == buf.Length) { if (buf.Length >= MaxMessage) return; Array.Resize(ref buf, buf.Length * 2); }
                var r = await l.Socket.ReceiveAsync(new ArraySegment<byte>(buf, n, buf.Length - n), ct).ConfigureAwait(false); if (r.MessageType == WebSocketMessageType.Close) return; n += r.Count; if (!r.EndOfMessage) continue;
                if (l.In.Count < MaxQueue) l.In.Enqueue(Encoding.UTF8.GetString(buf, 0, n)); n = 0;
            }
        }
    }
}
