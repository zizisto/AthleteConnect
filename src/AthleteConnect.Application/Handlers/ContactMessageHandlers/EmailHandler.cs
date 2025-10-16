using AthleteConnect.Application.Interfaces.SystemServices;
using AthleteConnect.Domain.Entities.Contacts;
//using Microsoft.AspNetCore.Identity.UI.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AthleteConnect.Application.Handlers.ContactMessageHandlers
{
    public class EmailHandler : BaseContactHandler
    {
        private readonly IEmailSender _emailSender;

        public EmailHandler(IEmailSender emailSender)
        {
            _emailSender = emailSender;
        }

        public override async Task HandleAsync(ContactMessage message)
        {
            var subject = $"New Contact Message from {message.Name}";
            var body = $"Name: {message.Name}\nEmail: {message.Email}\nMessage:\n{message.Message}";
            await _emailSender.SendEmailAsync("mazizis@outlook.com", subject, body);

            await base.HandleAsync(message);
        }
    }
}
