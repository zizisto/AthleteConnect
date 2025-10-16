using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace AthleteConnect.Api.Workers
{
    public class GeofenceWorker : BackgroundService
    {
        private readonly ILogger<GeofenceWorker> _logger;
        private readonly TimeSpan _interval = TimeSpan.FromMinutes(5);

        public GeofenceWorker(ILogger<GeofenceWorker> logger)
        {
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("GeofenceWorker started");
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    // TODO:
                    // 1. Load active geofences and events/locations from DB
                    // 2. Compute Haversine distance
                    // 3. Send notifications via INotificationService (email/SMS)
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error running geofence check");
                }
                await Task.Delay(_interval, stoppingToken);
            }
        }
    }
}
