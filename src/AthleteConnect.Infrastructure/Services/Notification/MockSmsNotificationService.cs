using AthleteConnect.Application.Interfaces.SystemServices;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AthleteConnect.Infrastructure.Services.Notification
{
    public class MockSmsNotificationService : INotificationService
    {
        private readonly ILogger<MockSmsNotificationService> _logger;

        public MockSmsNotificationService(ILogger<MockSmsNotificationService> logger)
        {
            _logger = logger;
        }

        public async Task SendNotificationAsync(Guid userId, string message)
        {
            // Simulate SMS sending
            _logger.LogInformation($"[Mock SMS] Sent to User {userId}: {message}");
            await Task.CompletedTask;
        }

        public async Task SendEmailAsync(string toEmail, string subject, string body)
        {
            // Simulate email sending
            _logger.LogInformation($"[Mock Email] To: {toEmail}, Subject: {subject}, Body: {body}");
            await Task.CompletedTask;
        }
    }

}
