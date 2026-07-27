using System;
using System.Threading.Tasks;

namespace SimplyScalable.Core.Contracts;

/// <summary>
/// Minimal SignalR client abstraction for platform-level consumers.
/// Keep surface area intentionally small: start/stop, register simple handlers, send messages.
/// Implementations may wrap HubConnection or other transports.
/// </summary>
public interface ISignalRClient
{
    Task StartAsync();

    Task StopAsync();

    void On<T>(string eventName, Action<T> handler);

    Task SendAsync(string method, object? payload = null);
}
