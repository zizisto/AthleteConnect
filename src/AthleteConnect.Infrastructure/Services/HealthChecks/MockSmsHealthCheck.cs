using Microsoft.Extensions.Diagnostics.HealthChecks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AthleteConnect.Infrastructure.Services.HealthChecks
{
    public class MockSmsHealthCheck : IHealthCheck
    {
        public Task<HealthCheckResult> CheckHealthAsync(
            HealthCheckContext context,
            CancellationToken cancellationToken = default)
        {
            // Always healthy for mock
            return Task.FromResult(HealthCheckResult.Healthy("Mock SMS is always healthy."));
        }
    }

}
