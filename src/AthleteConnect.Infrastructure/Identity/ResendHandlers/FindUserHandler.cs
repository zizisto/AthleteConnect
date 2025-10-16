using AthleteConnect.Application.DTOs.Users;
using AthleteConnect.Application.Handlers.ResendHandlers;
using AthleteConnect.Application.Models.ResendHandlers;
using AthleteConnect.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AthleteConnect.Infrastructure.Identity.ResendHandlers
{
    public class FindUserHandler : BaseResendVerificationHandler
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public FindUserHandler(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public override async Task HandleAsync(ResendVerificationRequest request)
        {
            var user = await _userManager.FindByEmailAsync(request.Email);
            if (user == null || user.EmailConfirmed)
                throw new Exception("User not found or already verified.");

            request.User = new ResendUserDto
            {
                Id = user.Id,
                Email = user.Email,
                EmailConfirmed = user.EmailConfirmed,
                EmailVerificationToken = Guid.NewGuid().ToString(),
                EmailVerificationTokenExpiry = DateTime.UtcNow.AddMinutes(10)
            };

            user.EmailVerificationToken = request.User.EmailVerificationToken;
            user.EmailVerificationTokenExpiry = request.User.EmailVerificationTokenExpiry;
            await _userManager.UpdateAsync(user);

            await base.HandleAsync(request);
        }
    }
}
