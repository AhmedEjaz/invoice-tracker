using InvoiceTracker.Infrastructure;

namespace InvoiceTracker.Api;

/// <summary>Puts the original sample data back every hour, because anyone can change the public demo.</summary>
public class DemoResetService(IServiceScopeFactory scopes, ILogger<DemoResetService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromHours(1));
        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            try
            {
                using var scope = scopes.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                await SampleData.ResetAsync(db, DateOnly.FromDateTime(DateTime.Now));
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                logger.LogError(exception, "The demo data could not be reset. Trying again in an hour.");
            }
        }
    }
}
