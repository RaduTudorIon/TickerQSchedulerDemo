using System.Collections.Concurrent;

namespace TickerQSchedulerDemo.Services;

/// <summary>
/// A simple in-memory store to act as a "database" for this demo.
/// It helps demonstrate that jobs are successfully running and modifying application state.
/// </summary>
public class InMemoryNotificationService
{
    private readonly ConcurrentQueue<string> _notifications = new();

    public void AddNotification(string message)
    {
        _notifications.Enqueue($"[{DateTime.UtcNow:HH:mm:ss}] - {message}");
        // Keep only the last 20 notifications for this demo
        while (_notifications.Count > 20)
        {
            _notifications.TryDequeue(out _);
        }
    }

    public IEnumerable<string> GetNotifications() => _notifications.Reverse();
}
