#if ONEWATCHING_UGS
// Switch on: link the project to a Unity Cloud project, add com.unity.services.multiplayer, define ONEWATCHING_UGS.
// Then room codes work over the internet, without port forwarding. Nothing else changes.
using System;
using System.Threading;
using System.Threading.Tasks;
using Unity.Netcode.Transports.UTP;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Relay;
using Unity.Services.Relay.Models;
using UnityEngine;
namespace OneWatching.Coop
{
    public sealed class RelayProvider : ISessionProvider
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)] static void Install() => SessionProviders.Register(new RelayProvider());
        public string Id => "relay"; public int Order => 10; public bool CanHost => !string.IsNullOrEmpty(Application.cloudProjectId) && Application.internetReachability != NetworkReachability.NotReachable;
        public bool Understands(string s) { s = Clean(s); if (s.Length != 6) return false; foreach (char c in s) if (!char.IsLetterOrDigit(c) || c > 127) return false; return true; }
        static string Clean(string s) => (s ?? "").Replace("-", "").Replace(" ", "").ToUpperInvariant();

        static async Task SignIn()
        {
            if (UnityServices.State != ServicesInitializationState.Initialized) await UnityServices.InitializeAsync();
            if (!AuthenticationService.Instance.IsSignedIn) await AuthenticationService.Instance.SignInAnonymouslyAsync();
        }
        public async Awaitable<string> PrepareHost(UnityTransport t, int attempt, CancellationToken ct)
        {
            try
            {
                await SignIn(); ct.ThrowIfCancellationRequested();
                var a = await RelayService.Instance.CreateAllocationAsync(1); ct.ThrowIfCancellationRequested();
                string code = await RelayService.Instance.GetJoinCodeAsync(a.AllocationId); ct.ThrowIfCancellationRequested();
                t.SetRelayServerData(a.ToRelayServerData("dtls")); return code;
            }
            catch (RequestFailedException e) { throw new SessionException("co_err_online", e); }
        }
        public async Awaitable PrepareJoin(UnityTransport t, string code, CancellationToken ct)
        {
            try
            {
                await SignIn(); ct.ThrowIfCancellationRequested();
                var a = await RelayService.Instance.JoinAllocationAsync(Clean(code)); ct.ThrowIfCancellationRequested();
                t.SetRelayServerData(a.ToRelayServerData("dtls"));
            }
            catch (RelayServiceException e) { throw new SessionException(e.Reason == RelayExceptionReason.JoinCodeNotFound ? "co_err_code" : "co_err_online", e); }
            catch (RequestFailedException e) { throw new SessionException("co_err_online", e); }
        }
        public void Closed() { }
    }
}
#endif
