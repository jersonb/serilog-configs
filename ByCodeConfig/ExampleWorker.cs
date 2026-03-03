using System.Diagnostics;

namespace ByCodeConfig;

public class ExampleWorker(ILogger<ExampleWorker> logger, ActivitySource source) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            _ = source.StartActivity(nameof(ExampleWorker));

            logger.LogInformation("Show");
            logger.LogWarning("Show");
            logger.LogError("Show");

            await Task.Delay(1000, stoppingToken);
        }
    }
}