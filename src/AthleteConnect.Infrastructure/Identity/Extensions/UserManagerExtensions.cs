using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AthleteConnect.Infrastructure.Identity.Extensions
{
    public static class UserManagerExtensions
    {
        public static async Task<ApplicationUser?> FindByEmailVerificationTokenAsync(this UserManager<ApplicationUser> userManager, string token)
        {
            return await userManager.Users.FirstOrDefaultAsync(u => u.EmailVerificationToken == token);
        }
    }

}
