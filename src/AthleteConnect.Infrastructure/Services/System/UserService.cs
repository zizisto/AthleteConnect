using AthleteConnect.Application.Handlers.Users;
using AthleteConnect.Application.Interfaces.SystemServices;
using Microsoft.EntityFrameworkCore;

namespace AthleteConnect.Application.Services
{
    using global::AthleteConnect.Application.Handlers.RegistrationHandlers;
    using global::AthleteConnect.Application.Models.RegistrationHandlers;
    using global::AthleteConnect.Application.Models.ResendHandlers;
    using global::AthleteConnect.Infrastructure.Identity;
    using global::AthleteConnect.Infrastructure.Identity.RegistrationHandlers;
    using Microsoft.AspNetCore.Identity;
    using Microsoft.Extensions.Configuration;
    using System;
    using System.Threading.Tasks;

    namespace AthleteConnect.Application.Services
    {
        public class UserService : IUserService
        {
            private readonly UserManager<ApplicationUser> _userManager;
            private readonly IEmailSender _emailSender;
            private readonly IConfiguration _config;

            public UserService(
                UserManager<ApplicationUser> userManager,
                IEmailSender emailSender,
                IConfiguration config)
            {
                _userManager = userManager;
                _emailSender = emailSender;
                _config = config;
            }

            public async Task RegisterAsync(RegisterUserRequest request)
            {
                var chain = RegistrationHandlerChainBuilder.Build(_userManager, _emailSender, _config);
                await chain.HandleAsync(request);
            }

            public async Task<VerificationResult> VerifyEmailAsync(string token)
            {
                if (string.IsNullOrWhiteSpace(token))
                    return VerificationResult.FailureResult("Token is missing.");

                var user = await _userManager.Users.FirstOrDefaultAsync(u => u.EmailVerificationToken == token);
                if (user == null)
                    return VerificationResult.FailureResult("Invalid token.");

                if (user.EmailVerificationTokenExpiry < DateTime.UtcNow)
                    return VerificationResult.FailureResult("Token has expired.");

                user.EmailConfirmed = true;
                user.EmailVerificationToken = null;
                user.EmailVerificationTokenExpiry = null;

                await _userManager.UpdateAsync(user);
                return VerificationResult.SuccessResult("Email verified successfully.");
            }

            public async Task ResendVerificationEmailAsync(string email)
            {
                var request = new ResendVerificationRequest { Email = email };
                var chain = ResendVerificationChainBuilder.Build(_userManager, _emailSender, _config);
                await chain.HandleAsync(request);
            }
        }
    }


}
