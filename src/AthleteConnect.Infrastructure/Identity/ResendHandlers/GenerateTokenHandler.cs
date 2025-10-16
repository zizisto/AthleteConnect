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
    public class GenerateTokenHandler : BaseResendVerificationHandler
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public GenerateTokenHandler(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public override async Task HandleAsync(ResendVerificationRequest request)
        {
            var user = await _userManager.FindByEmailAsync(request.Email);
            if (user == null || user.EmailConfirmed)
                throw new Exception("User not found or already verified.");

            // Generate new token and expiry
            user.EmailVerificationToken = Guid.NewGuid().ToString();
            user.EmailVerificationTokenExpiry = DateTime.UtcNow.AddMinutes(10);

            await _userManager.UpdateAsync(user);

            // Populate DTO
            request.User = new ResendUserDto
            {
                Id = user.Id,
                Email = user.Email,
                EmailConfirmed = user.EmailConfirmed,
                EmailVerificationToken = user.EmailVerificationToken,
                EmailVerificationTokenExpiry = user.EmailVerificationTokenExpiry.Value
            };

            await base.HandleAsync(request);
        }
    }

}
