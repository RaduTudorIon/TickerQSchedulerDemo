using TickerQ;
using TickerQ.Utilities.Base;
using TickerQ.Utilities.Models;
using TickerQSchedulerDemo.Services;

namespace TickerQSchedulerDemo.Jobs;

/// <summary>
/// A class to hold our job logic. TickerQ uses the [TickerFunction] attribute
/// to discover jobs at compile time, avoiding reflection for better performance.
/// </summary>
public class ScheduledJobs
{
    private readonly ILogger<ScheduledJobs> _logger;
    private readonly InMemoryNotificationService _notificationService;

    // TickerQ fully supports constructor injection from the DI container.
    public ScheduledJobs(ILogger<ScheduledJobs> logger, InMemoryNotificationService notificationService)
    {
        _logger = logger;
        _notificationService = notificationService;
    }

    /// <summary>
    /// A job that runs on a CRON schedule.
    /// This runs at the top of every minute.
    /// Cron format: (min) (hour) (day_of_month) (month) (day_of_week)
    /// </summary>
    [TickerFunction("GenerateMinuteReport", "*/1 * * * *")]
    public Task GenerateMinuteReport(CancellationToken cancellationToken)
    {
        var message = $"Report generated at {DateTime.UtcNow:F}";
        _logger.LogInformation("[CRON Job] {Message}", message);
        _notificationService.AddNotification(message);

        return Task.CompletedTask;
    }

    /// <summary>
    /// A one-time job that can be triggered dynamically.
    /// It receives a 'request' payload, which is the username in this case.
    /// </summary>
    [TickerFunction("SendWelcomeNotification")]
    public Task SendWelcomeNotification(TickerFunctionContext<string> context, CancellationToken cancellationToken)
    {
        var userName = context.Request; // The payload passed when the job was created.
        _logger.LogInformation("[One-Time Job] Sending welcome notification to user: {UserName}", userName);
        _notificationService.AddNotification($"Welcome, {userName}! Glad to have you with us.");

        return Task.CompletedTask;
    }
}
