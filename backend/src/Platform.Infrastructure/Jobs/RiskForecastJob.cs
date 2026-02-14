using Microsoft.Extensions.Logging;

namespace Platform.Infrastructure.Jobs;

public sealed class RiskForecastJob
{
    private readonly ILogger<RiskForecastJob> _logger;

    public RiskForecastJob(ILogger<RiskForecastJob> logger) => _logger = logger;

    public Task ExecuteAsync()
    {
        _logger.LogInformation("Risk forecast job executed at {UtcNow}", DateTime.UtcNow);
        return Task.CompletedTask;
    }
}
