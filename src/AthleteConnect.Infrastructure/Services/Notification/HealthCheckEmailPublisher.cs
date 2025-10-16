using AthleteConnect.Application.Interfaces.SystemServices;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.DependencyInjection;
using System.Threading;
using System.Threading.Tasks;

namespace AthleteConnect.Infrastructure.Services.Notification
{
    public class HealthCheckEmailPublisher : IHealthCheckPublisher
    {
        private readonly ILogger<HealthCheckEmailPublisher> _logger;
        private readonly IServiceScopeFactory _scopeFactory;

        public HealthCheckEmailPublisher(
            ILogger<HealthCheckEmailPublisher> logger,
            IServiceScopeFactory scopeFactory)
        {
            _logger = logger;
            _scopeFactory = scopeFactory;
        }

        public async Task PublishAsync(HealthReport report, CancellationToken cancellationToken)
        {
            using var scope = _scopeFactory.CreateScope();
            var notificationService = scope.ServiceProvider.GetRequiredService<INotificationService>();

            foreach (var entry in report.Entries)
            {
                if (entry.Value.Status == HealthStatus.Unhealthy)
                {
                    var subject = $"Health Check Failed: {entry.Key}";
                    var body = $"Status: {entry.Value.Status}\nDescription: {entry.Value.Description}";
                    await notificationService.SendEmailAsync("admin@athleteconnect.com", subject, body);
                    _logger.LogWarning($"Health check failed: {entry.Key}");
                }
                else if (entry.Value.Status == HealthStatus.Healthy)
                {
                    _logger.LogInformation($"Health check passed: {entry.Key}");
                }
                else
                {
                    _logger.LogInformation($"Health check status unknown for: {entry.Key}");
                }
            }
        }
    }
}