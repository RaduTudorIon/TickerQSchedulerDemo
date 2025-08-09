using Microsoft.AspNetCore.Mvc;
using TickerQ.Utilities;
using TickerQ.Utilities.Interfaces.Managers;
using TickerQ.Utilities.Models.Ticker;

namespace TickerQSchedulerDemo.Controllers;

[ApiController]
[Route("[controller]")]
public class UsersController : ControllerBase
{
    private readonly ITimeTickerManager<TimeTicker> timeTickerManager;
    private readonly ILogger<UsersController> logger;

    public UsersController(
        ITimeTickerManager<TimeTicker> timeTickerManager,
        ILogger<UsersController> logger)
    {
        this.timeTickerManager = timeTickerManager;
        this.logger = logger;
    }

    [HttpPost("register")]
    public async Task<IActionResult> RegisterUser([FromBody] string userName)
    {
        // 1. Logic to register the user...
        logger.LogInformation("New user registered: {UserName}", userName);

        // 2. Trigger the TickerQ one-time job with the username as the payload.
        await timeTickerManager.AddAsync(new TimeTicker
        {
            Function = "SendWelcomeNotification", // This must match the TickerFunction attribute name
            ExecutionTime = DateTime.UtcNow,     // Schedule it to run immediately
            Request = TickerHelper.CreateTickerRequest(userName), // The payload
            Retries = 3,                         // Optional: Number of retries on failure
            RetryIntervals = new[] { 30, 60, 120 } // Optional: Retry after 30s, 60s, then 2min
        });

        return Ok($"User '{userName}' registered and welcome notification job has been queued.");
    }
}
