using System;
using System.IO;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
namespace OneWatching.Coop
{
    /// <summary>
    /// Asks the router of this home for one port, only when the player has switched it on, only while he hosts, and gives it back afterwards. It asks for UDP on the port of the game
    /// and never for anything else, and it never changes what is already there. What it got it says as it is. Everything runs beside the game; nothing here touches the engine.
    /// </summary>
    public sealed class PortDoor
    {
        public LineKind Line { get; private set; } = LineKind.Unknown; public IPAddress Outer { get; private set; } public ushort OuterPort { get; private set; }
        /** asking takes up to about four seconds */ public bool Asking { get; private set; }
        CancellationTokenSource life; Func<Task> giveBack; readonly IPAddress router; readonly int pmpPort; readonly IPEndPoint search;
        /// <param name="router">for tests: the machine that plays the router. The game finds it by itself.</param>
        public PortDoor(IPAddress router = null, int pmpPort = PortTalk.PmpPort, IPEndPoint search = null) { this.router = router; this.pmpPort = pmpPort; this.search = search ?? new IPEndPoint(IPAddress.Parse(PortTalk.Multicast), PortTalk.SearchPort); }

        /// <summary>Never throws. Afterwards Line says what the code of the room is good for.</summary>
        public async Task Open(ushort port, IPAddress me)
        {
            Close(); var mine = life = new CancellationTokenSource(); var ct = mine.Token; Asking = true; Line = LineKind.Unknown; Outer = null;
            try
            {
                bool open = await Upnp(port, me, ct).ConfigureAwait(false) || await Pmp(port, me, ct).ConfigureAwait(false); if (ct.IsCancellationRequested) { await Back().ConfigureAwait(false); return; }
                Line = PortTalk.Judge(open, Outer); if (Line != LineKind.Open) await Back().ConfigureAwait(false); // an open port behind a shared address helps nobody
            }
            catch (Exception x) when (x is SocketException or IOException or OperationCanceledException or ObjectDisposedException or InvalidOperationException) { Line = LineKind.House; }
            finally { if (life == mine) Asking = false; }
            if (Line == LineKind.Open) _ = Renew(port, me, ct);
        }
        async Task Renew(ushort port, IPAddress me, CancellationToken ct)
        {
            try { while (true) { await Task.Delay(TimeSpan.FromSeconds(PortTalk.Lease / 2), ct).ConfigureAwait(false); if (!(await Upnp(port, me, ct).ConfigureAwait(false) || await Pmp(port, me, ct).ConfigureAwait(false))) return; } }
            catch (Exception x) when (x is SocketException or IOException or OperationCanceledException or ObjectDisposedException or InvalidOperationException) { }
        }
        async Task Back() { var g = giveBack; giveBack = null; if (g != null) await g().ConfigureAwait(false); }
        /// <summary>Gives the port back. wait: the program ends, so up to a second and a half is spent on it.</summary>
        public void Close(bool wait = false)
        {
            life?.Cancel(); life = null; Asking = false; Line = LineKind.Unknown; var g = giveBack; giveBack = null; if (g == null) return; var t = Task.Run(async () => { try { await g().ConfigureAwait(false); } catch (Exception x) when (x is SocketException or IOException or OperationCanceledException or ObjectDisposedException or InvalidOperationException) { } }); if (wait) t.Wait(1500);
        }

        // ---- the usual way
        async Task<bool> Upnp(ushort port, IPAddress me, CancellationToken ct)
        {
            using var udp = new UdpClient(new IPEndPoint(IPAddress.Any, 0)); foreach (var t in PortTalk.Targets) { var q = Encoding.ASCII.GetBytes(PortTalk.Search(t)); try { await udp.SendAsync(q, q.Length, search).ConfigureAwait(false); } catch (SocketException) { return false; } }
            var limit = DateTime.UtcNow.AddSeconds(2.2); int seen = 0;
            while (DateTime.UtcNow < limit && seen++ < 24)
            {
                var got = await Take(udp, limit - DateTime.UtcNow, ct).ConfigureAwait(false); if (got == null) break; if (!PortTalk.Location(Encoding.ASCII.GetString(got.Value.Buffer), got.Value.RemoteEndPoint.Address, out var at)) continue;
                string about = await Http(at, PortTalk.Get(at), ct).ConfigureAwait(false); if (!PortTalk.Ok(about) || !PortTalk.Control(about, at, out var desk, out var service)) continue;
                string outer = await Http(desk, PortTalk.Post(desk, service, "GetExternalIPAddress", PortTalk.Outer(service)), ct).ConfigureAwait(false); if (PortTalk.Ok(outer) && IPAddress.TryParse(PortTalk.Tag(outer, "NewExternalIPAddress") ?? "", out var ip)) Outer = ip;
                bool ok = PortTalk.Ok(await Http(desk, PortTalk.Post(desk, service, "AddPortMapping", PortTalk.Open(service, me, port, PortTalk.Lease)), ct).ConfigureAwait(false));
                if (!ok) ok = PortTalk.Ok(await Http(desk, PortTalk.Post(desk, service, "AddPortMapping", PortTalk.Open(service, me, port, 0)), ct).ConfigureAwait(false)); // some know only ports without an end; it is taken back all the same
                if (!ok) continue; OuterPort = port; giveBack = async () => { using var c = new CancellationTokenSource(1400); await Http(desk, PortTalk.Post(desk, service, "DeletePortMapping", PortTalk.Close(service, port)), c.Token).ConfigureAwait(false); }; return Outer != null;
            }
            return false;
        }
        static async Task<UdpReceiveResult?> Take(UdpClient u, TimeSpan wait, CancellationToken ct) { if (wait <= TimeSpan.Zero) return null; var r = u.ReceiveAsync(); var first = await Task.WhenAny(r, Task.Delay(wait, ct)).ConfigureAwait(false); ct.ThrowIfCancellationRequested(); if (first != r) { _ = r.ContinueWith(x => x.Exception, TaskScheduler.Default); return null; } return await r.ConfigureAwait(false); }
        /// <summary>One question, one answer, two seconds, 64 KB at most.</summary>
        static async Task<string> Http(Uri at, byte[] ask, CancellationToken ct)
        {
            using var c = new TcpClient(); using var stop = CancellationTokenSource.CreateLinkedTokenSource(ct); stop.CancelAfter(2000); using var _ = stop.Token.Register(() => c.Close());
            try { await c.ConnectAsync(IPAddress.Parse(at.Host), at.Port).ConfigureAwait(false); var s = c.GetStream(); await s.WriteAsync(ask, 0, ask.Length).ConfigureAwait(false); var all = new MemoryStream(); var b = new byte[4096]; int n; while (all.Length < PortTalk.MostText && (n = await s.ReadAsync(b, 0, b.Length).ConfigureAwait(false)) > 0) all.Write(b, 0, n); return Encoding.UTF8.GetString(all.ToArray()); }
            catch (Exception x) when (x is SocketException or IOException or ObjectDisposedException or InvalidOperationException) { ct.ThrowIfCancellationRequested(); return null; }
        }

        // ---- the second way
        async Task<bool> Pmp(ushort port, IPAddress me, CancellationToken ct)
        {
            var gate = router ?? Gateway(me); if (gate == null || PortTalk.IsPublic(gate)) return false; using var udp = new UdpClient(new IPEndPoint(IPAddress.Any, 0)); udp.Connect(gate, pmpPort);
            var a = await Ask(udp, PortTalk.PmpOuter(), ct).ConfigureAwait(false); if (!PortTalk.PmpOuter(a, out var ip)) return false; Outer = ip; var m = await Ask(udp, PortTalk.PmpMap(port, PortTalk.Lease), ct).ConfigureAwait(false); if (!PortTalk.PmpMapped(m, port, out var outside)) return false; OuterPort = outside;
            giveBack = async () => { using var u = new UdpClient(new IPEndPoint(IPAddress.Any, 0)); u.Connect(gate, pmpPort); var q = PortTalk.PmpMap(port, 0); await u.SendAsync(q, q.Length).ConfigureAwait(false); }; return true;
        }
        static async Task<byte[]> Ask(UdpClient u, byte[] q, CancellationToken ct) { for (int i = 0; i < 3; i++) { await u.SendAsync(q, q.Length).ConfigureAwait(false); try { var r = await Take(u, TimeSpan.FromMilliseconds(250 << i), ct).ConfigureAwait(false); if (r != null) return r.Value.Buffer; } catch (SocketException) { return null; } } return null; }
        static IPAddress Gateway(IPAddress me)
        {
            try { foreach (var n in NetworkInterface.GetAllNetworkInterfaces()) { if (n.OperationalStatus != OperationalStatus.Up || n.NetworkInterfaceType == NetworkInterfaceType.Loopback) continue; foreach (var g in n.GetIPProperties().GatewayAddresses) if (g.Address.AddressFamily == AddressFamily.InterNetwork && !g.Address.Equals(IPAddress.Any)) return g.Address; } } catch (Exception x) when (x is NetworkInformationException or NotImplementedException or PlatformNotSupportedException) { }
            if (me == null || me.AddressFamily != AddressFamily.InterNetwork || IPAddress.IsLoopback(me)) return null; var b = me.GetAddressBytes(); b[3] = 1; return new IPAddress(b); // phones do not say; it is nearly always the first one
        }
    }
}
