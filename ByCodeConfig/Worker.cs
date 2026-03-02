using System.Diagnostics;

namespace ByCodeConfig;

public class Worker(ILogger<Worker> logger, ActivitySource source) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            _ = source.StartActivity();
            if (logger.IsEnabled(LogLevel.Information))
            {
                var model = new { value = Random.Shared.Next(), name = "Teste" };
                logger.LogInformation("Data as value: {Model}", model);
                logger.LogInformation("Data as object: {@Model}", model);

                var ex = new InvalidCastException("Problem with cast", new AbandonedMutexException());
                logger.LogError(ex, "Error:");
            }
            await Task.Delay(1000, stoppingToken);
        }
    }
}