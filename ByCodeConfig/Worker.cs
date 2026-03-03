using System.Diagnostics;

namespace ByCodeConfig;

public class Worker(ILogger<Worker> logger, ActivitySource source) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            _ = source.StartActivity(nameof(Worker));

            logger.LogInformation("Show");
            logger.LogWarning("Show");
            logger.LogError("Show");

            await Task.Delay(1000, stoppingToken);
        }
    }
}