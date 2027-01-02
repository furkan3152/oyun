using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
namespace OneWatching.Coop
{
    /// <summary>Finds rooms in the local network by UDP broadcast. Sockets run off the main thread; results are read with Poll().</summary>
    public sealed class LanSearch : IDisposable
    {
        const double Forget = 5; readonly object gate = new(); readonly Dictionary<string, (LanGame game, double at)> seen = new(); readonly List<LanGame> list = new(); readonly List<string> old = new();
        CancellationTokenSource listen, announce; double lastPoll = -1; bool dirty;
        static double Clock => System.Diagnostics.Stopwatch.GetTimestamp() / (double)System.Diagnostics.Stopwatch.Frequency;
        public bool Searching => listen != null;

        public void Announce(Hello host, ushort gamePort)
        { StopAnnounce(); announce = new CancellationTokenSource(); var ct = announce.Token; var w = new WireWriter(); int n = Beacon.Write(w, host, gamePort, false); var data = new byte[n]; Array.Copy(w.Buf, data, n); _ = Task.Run(() => AnnounceLoop(data, ct)); }
        public void StopAnnounce() { announce?.Cancel(); announce = null; }
        static async Task AnnounceLoop(byte[] data, CancellationToken ct)
        {
            try
            {
                using var u = new UdpClient(AddressFamily.InterNetwork) { EnableBroadcast = true }; var all = new IPEndPoint(IPAddress.Broadcast, Beacon.Port); var self = new IPEndPoint(IPAddress.Loopback, Beacon.Port);
                while (!ct.IsCancellationRequested)
                {
                    try { await u.SendAsync(data, data.Length, all); } catch (SocketException) { } // no network right now
                    try { await u.SendAsync(data, data.Length, self); } catch (SocketException) { } // second copy of the game on this machine
                    await Task.Delay(1000, ct);
                }
            }
            catch (OperationCanceledException) { } catch (SocketException) { } catch (ObjectDisposedException) { }
        }

        public void Start(Hello mine) { if (listen != null) return; lock (gate) { seen.Clear(); dirty = true; } listen = new CancellationTokenSource(); var ct = listen.Token; _ = Task.Run(() => ListenLoop(mine, ct)); }
        public void Stop() { listen?.Cancel(); listen = null; }
        async Task ListenLoop(Hello mine, CancellationToken ct)
        {
            try
            {
                using var u = new UdpClient(AddressFamily.InterNetwork); u.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true); u.Client.Bind(new IPEndPoint(IPAddress.Any, Beacon.Port)); using var stop = ct.Register(u.Close); var self = RoomCode.LocalAddress();
                while (!ct.IsCancellationRequested)
                {
                    UdpReceiveResult r; try { r = await u.ReceiveAsync(); } catch (SocketException) { if (ct.IsCancellationRequested) return; await Task.Delay(250, ct); continue; }
                    if (r.Buffer.Length > 128 || !Beacon.Read(r.Buffer, r.Buffer.Length, out var h, out var port, out var full)) continue;
                    var ip = IPAddress.IsLoopback(r.RemoteEndPoint.Address) ? self : r.RemoteEndPoint.Address; string key = RoomCode.Encode(ip, port);
                    var g = new LanGame { Code = key, Address = $"{ip}:{port}", HostRole = h.WantedRole == 1 ? CoopRole.Zoe : CoopRole.Danny, SameVersion = h.Protocol == mine.Protocol && h.Build == mine.Build && h.Content == mine.Content, Full = full };
                    lock (gate) { if (seen.Count < 32 || seen.ContainsKey(key)) { seen[key] = (g, Clock); dirty = true; } }
                }
            }
            catch (OperationCanceledException) { } catch (ObjectDisposedException) { } catch (SocketException e) { Debug.LogWarning("Co-op: cannot search the local network: " + e.SocketErrorCode); }
        }
        public IReadOnlyList<LanGame> Poll()
        {
            double now = Clock; if (!dirty && now - lastPoll < 1) return list; lastPoll = now;
            lock (gate)
            {
                dirty = false; old.Clear(); foreach (var kv in seen) if (now - kv.Value.at > Forget) old.Add(kv.Key); foreach (var k in old) seen.Remove(k);
                list.Clear(); foreach (var kv in seen) list.Add(kv.Value.game);
            }
            list.Sort((a, b) => string.CompareOrdinal(a.Code, b.Code)); return list;
        }
        public void Dispose() { Stop(); StopAnnounce(); }
    }
}
