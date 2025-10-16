using AthleteConnect.Application.Interfaces.SystemServices;
using AthleteConnect.Application.Models.ResendHandlers;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AthleteConnect.Application.Handlers.ResendHandlers
{
    public class SendEmailHandler : BaseResendVerificationHandler
    {
        private readonly IEmailSender _emailSender;
        private readonly IConfiguration _config;

        public SendEmailHandler(IEmailSender emailSender, IConfiguration config)
        {
            _emailSender = emailSender;
            _config = config;
        }

        public override async Task HandleAsync(ResendVerificationRequest request)
        {
            var user = request.User;
            var url = $"{_config["App:BaseUrl"]}/Account/VerifyEmail?token={user.EmailVerificationToken}";
            var body = $"Click to verify your email: {url} (expires in 10 minutes)";
            await _emailSender.SendEmailAsync(user.Email, "Verify your email", body);

            await base.HandleAsync(request);
        }
    }

}
