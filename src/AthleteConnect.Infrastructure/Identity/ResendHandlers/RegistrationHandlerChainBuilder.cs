using AthleteConnect.Application.Handlers.RegistrationHandlers;
using AthleteConnect.Application.Handlers.Users;
using AthleteConnect.Application.Interfaces.SystemServices;
using AthleteConnect.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;

namespace AthleteConnect.Infrastructure.Identity.RegistrationHandlers
{
    public static class RegistrationHandlerChainBuilder
    {
        public static IRegistrationHandler Build(
            UserManager<ApplicationUser> userManager,
            IEmailSender emailSender,
            IConfiguration config)
        {
            var validate = new ValidateRegistrationHandler();
            var create = new CreateUserHandler(userManager);
            var notify = new SendVerificationEmailHandler(emailSender, config);

            validate.SetNext(create);
            create.SetNext(notify);

            return validate;
        }
    }

}
