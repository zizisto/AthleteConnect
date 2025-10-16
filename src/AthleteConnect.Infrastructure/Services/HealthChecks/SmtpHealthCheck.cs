using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace AthleteConnect.Infrastructure.Services.HealthChecks
{
    public class SmtpHealthCheck : IHealthCheck
    {
        private readonly IConfiguration _config;

        public SmtpHealthCheck(IConfiguration config)
        {
            _config = config;
        }

        public async Task<HealthCheckResult> CheckHealthAsync(
            HealthCheckContext context,
            CancellationToken cancellationToken = default)
        {
            try
            {
                using var client = new SmtpClient(_config["Smtp:Host"])
                {
                    Port = int.Parse(_config["Smtp:Port"]),
                    Credentials = new NetworkCredential(_config["Smtp:Username"], _config["Smtp:Password"]),
                    EnableSsl = true
                };

                // Try connecting without sending
                await client.SendMailAsync(new MailMessage(
                    _config["Smtp:From"],
                    _config["Smtp:From"],
                    "Health Check",
                    "SMTP health check"));

                return HealthCheckResult.Healthy("SMTP is reachable.");
            }
            catch (Exception ex)
            {
                return HealthCheckResult.Unhealthy("SMTP unreachable.", ex);
            }
        }
    }

}
