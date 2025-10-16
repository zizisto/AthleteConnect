using AthleteConnect.Application.Handlers.ResendHandlers;
using AthleteConnect.Application.Interfaces.SystemServices;
using AthleteConnect.Infrastructure.Identity;
using AthleteConnect.Infrastructure.Identity.RegistrationHandlers;
using AthleteConnect.Infrastructure.Identity.ResendHandlers;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AthleteConnect.Application.Handlers.RegistrationHandlers
{
    public static class ResendVerificationChainBuilder
    {
        public static IResendVerificationHandler Build(
            UserManager<ApplicationUser> userManager,
            IEmailSender emailSender,
            IConfiguration config)
        {
            var generate = new GenerateTokenHandler(userManager); // now in Infrastructure
            var send = new SendEmailHandler(emailSender, config); // in Application

            generate.SetNext(send);
            return generate;
        }
    }

}
