
using Microsoft.AspNetCore.Diagnostics;
using TickerQ;
using TickerQ.Dashboard;
using TickerQ.Dashboard.DependencyInjection;
using TickerQ.DependencyInjection;
using TickerQ.Utilities;
using TickerQSchedulerDemo.Services;

namespace TickerQSchedulerDemo;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.

        builder.Services.AddControllers();
        // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
        builder.Services.AddOpenApi();

        // 1. Register application services.
        builder.Services.AddSingleton<InMemoryNotificationService>();
        // 2. Add TickerQ services to the DI container.

        builder.Services.AddTickerQ(options =>
        {
            options.SetMaxConcurrency(4); // Optional
            //options.SetExceptionHandler<MyExceptionHandler>(); // Optional
            //options.AddOperationalStore<MyDbContext>(efOpt =>
            //{
            //    efOpt.UseModelCustomizerForMigrations(); // Applies custom model customization only during EF Core migrations
            //    efOpt.CancelMissedTickersOnApplicationRestart(); // Useful in distributed mode
            //}); // Enables EF-backed storage
            options.AddDashboard(basePath: "/tickerq-dashboard"); // Dashboard path
            //options.AddDashboardBasicAuth(); // Enables simple auth
        });

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
        }

        app.UseHttpsRedirection();

        app.UseAuthorization();
        app.UseTickerQ(); // Activates job processor

        app.MapControllers();

        app.Run();
    }
}
