using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using Unity.Netcode.Transports.UTP;
using UnityEngine;
namespace OneWatching.Coop
{
    /// <summary>Raised by a provider when a room cannot be opened or found. LineId is shown to the player.</summary>
    public sealed class SessionException : Exception { public readonly string LineId; public SessionException(string lineId, Exception inner = null) : base(lineId, inner) => LineId = lineId; }

    /// <summary>How two machines find each other. It only prepares the transport; the game session itself is the same for all of them.</summary>
    public interface ISessionProvider
    {
        string Id { get; } /// <summary>Higher is tried first.</summary>
        int Order { get; } bool CanHost { get; }
        /// <summary>This text looks like a code or address for this provider.</summary>
        bool Understands(string codeOrAddress);
        /// <summary>Points the transport at a new room and returns the code to share. Attempt counts up when the port was taken.</summary>
        Awaitable<string> PrepareHost(UnityTransport transport, int attempt, CancellationToken ct);
        Awaitable PrepareJoin(UnityTransport transport, string codeOrAddress, CancellationToken ct);
        void Closed();
    }

    public static class SessionProviders
    {
        static readonly List<ISessionProvider> all = new(); public static IReadOnlyList<ISessionProvider> All => all;
        public static void Register(ISessionProvider p) { all.RemoveAll(x => x.Id == p.Id); all.Add(p); all.Sort((a, b) => b.Order.CompareTo(a.Order)); }
        public static ISessionProvider ForHost() => all.Find(p => p.CanHost);
        public static ISessionProvider ForCode(string code) => all.Find(p => p.Understands(code));
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Reset() { all.Clear(); Register(new DirectProvider()); }
    }

    /// <summary>Same network, a VPN or a forwarded port. Needs no account and no service.</summary>
    public sealed class DirectProvider : ISessionProvider
    {
        public string Id => "direct"; public int Order => 0; public bool CanHost => true;
        /// <summary>First port to try. The command line flag -coopport changes it.</summary>
        public static ushort Port => (ushort)Mathf.Clamp(G.Game?.Cmd?.Num("coopport", RoomCode.DefaultPort) ?? RoomCode.DefaultPort, 1024, 65000);
        public bool Understands(string s) => RoomCode.TryParse(s, out _, out _);
        public async Awaitable<string> PrepareHost(UnityTransport t, int attempt, CancellationToken ct)
        {
            await Awaitable.NextFrameAsync(ct); var ip = RoomCode.LocalAddress(); ushort port = FreePort((ushort)(Port + attempt));
            t.SetConnectionData(true, "127.0.0.1", port, "0.0.0.0"); return RoomCode.Encode(ip, port);
        }
        /// <summary>First port from here on that nobody uses, so that two games on one computer do not collide.</summary>
        public static ushort FreePort(ushort from)
        {
            for (int p = from; p < from + 20 && p <= ushort.MaxValue; p++) try { using var s = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp) { ExclusiveAddressUse = true }; s.Bind(new IPEndPoint(IPAddress.Any, p)); return (ushort)p; } catch (SocketException) { }
            return from;
        }
        public async Awaitable PrepareJoin(UnityTransport t, string code, CancellationToken ct)
        { await Awaitable.NextFrameAsync(ct); if (!RoomCode.TryParse(code, out var address, out var port)) throw new SessionException("co_err_code"); t.SetConnectionData(true, address, port); }
        public void Closed() { }
    }
}
