using System;
using System.Threading.Tasks;
using Orbit.Debugging;

namespace Orbit.Helpers;

// SPT 5.0 port: the relay listener used websocket-sharp, which only exists as an IL2CPP copy on 5.0. The relay
// links a Fika host's and clients' debug exports, and there is no Fika for SPT 5.0 yet, so it is a no-op here.
internal sealed class DebugRelayListener : IDisposable
{
    internal readonly Task Completion = Task.CompletedTask;

    internal DebugRelayListener(Uri backend, string profile, DebugRaidLink raid, bool final, Action<string> warning)
    {
        warning?.Invoke("Debug relay is unavailable on SPT 5.0 (no Fika); only this client's export is written.");
    }

    internal DebugRelayReply TakeRequest() => null;

    public void Dispose() { }
}
