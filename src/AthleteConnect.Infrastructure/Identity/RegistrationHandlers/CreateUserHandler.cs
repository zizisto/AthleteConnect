using AthleteConnect.Application.DTOs.Users;
using AthleteConnect.Application.Handlers.RegistrationHandlers;
using AthleteConnect.Application.Models.RegistrationHandlers;
using Microsoft.AspNetCore.Identity;

namespace AthleteConnect.Infrastructure.Identity.RegistrationHandlers
{
    public class CreateUserHandler : BaseRegistrationHandler
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public CreateUserHandler(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public override async Task HandleAsync(RegisterUserRequest request)
        {
            var user = new ApplicationUser
            {
                UserName = request.Email,
                Email = request.Email,
                EmailVerificationToken = Guid.NewGuid().ToString(),
                EmailVerificationTokenExpiry = DateTime.UtcNow.AddMinutes(10)
            };

            var result = await _userManager.CreateAsync(user, request.Password);
            if (!result.Succeeded)
                throw new Exception("User creation failed.");

            request.CreatedUser = new CreatedUserDto
            {
                Email = user.Email,
                Id = user.Id,
                VerificationToken = user.EmailVerificationToken,
                VerificationTokenExpiry = user.EmailVerificationTokenExpiry.Value
            };

            await base.HandleAsync(request);
        }
    }

}
