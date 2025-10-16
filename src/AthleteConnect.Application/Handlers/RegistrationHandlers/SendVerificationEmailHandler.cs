using AthleteConnect.Application.Handlers.RegistrationHandlers;
using AthleteConnect.Application.Interfaces.SystemServices;
using AthleteConnect.Application.Models.RegistrationHandlers;
using Microsoft.Extensions.Configuration;

namespace AthleteConnect.Application.Handlers.Users
{
    public class SendVerificationEmailHandler : BaseRegistrationHandler
    {
        private readonly IEmailSender _emailSender;
        private readonly IConfiguration _config;

        public SendVerificationEmailHandler(IEmailSender emailSender, IConfiguration config)
        {
            _emailSender = emailSender;
            _config = config;
        }

        public override async Task HandleAsync(RegisterUserRequest request)
        {
            var user = request.CreatedUser;
            var verificationUrl = $"{_config["App:BaseUrl"]}/Account/VerifyEmail?token={user.VerificationToken}";

            var body = $"Click to verify your email: {verificationUrl} (expires in 10 minutes)";

            await _emailSender.SendEmailAsync(user.Email, "Verify your email", body);
            await base.HandleAsync(request);
        }
    }


}
