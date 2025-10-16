using Microsoft.AspNetCore.Identity.UI.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AthleteConnect.Infrastructure.Adapters
{

    public class IdentityEmailSenderAdapter : IEmailSender
    {
        private readonly AthleteConnect.Application.Interfaces.SystemServices.IEmailSender _customEmailSender;

        public IdentityEmailSenderAdapter(AthleteConnect.Application.Interfaces.SystemServices.IEmailSender customEmailSender)
        {
            _customEmailSender = customEmailSender;
        }

        public async Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            await _customEmailSender.SendEmailAsync(email, subject, htmlMessage);
        }
    }

}
