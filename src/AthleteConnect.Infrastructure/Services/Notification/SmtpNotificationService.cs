using AthleteConnect.Application.Interfaces.SystemServices;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace AthleteConnect.Infrastructure.Services.Notification
{
    public class SmtpNotificationService : INotificationService
    {
        private readonly IConfiguration _config;

        public SmtpNotificationService(IConfiguration config)
        {
            _config = config;
        }

        public async Task SendNotificationAsync(Guid userId, string message)
        {
            // Placeholder: Lookup user email by ID
            var email = "user@example.com";
            await SendEmailAsync(email, "New Message", message);
        }

        public async Task SendEmailAsync(string toEmail, string subject, string body)
        {
            var smtpClient = new SmtpClient(_config["Smtp:Host"])
            {
                Port = int.Parse(_config["Smtp:Port"]),
                Credentials = new NetworkCredential(_config["Smtp:Username"], _config["Smtp:Password"]),
                EnableSsl = true
            };

            var mailMessage = new MailMessage
            {
                From = new MailAddress(_config["Smtp:From"]),
                Subject = subject,
                Body = body,
                IsBodyHtml = false
            };

            mailMessage.To.Add(toEmail);
            await smtpClient.SendMailAsync(mailMessage);
        }
    }

}
