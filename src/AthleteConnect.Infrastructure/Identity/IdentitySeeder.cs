using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace AthleteConnect.Infrastructure.Identity
{
    public static class IdentitySeeder
    {
        public static async Task SeedAsync(IServiceProvider sp)
        {
            var roleMgr = sp.GetRequiredService<RoleManager<ApplicationRole>>();
            var userMgr = sp.GetRequiredService<UserManager<ApplicationUser>>();

            string[] roles = ["Student", "Athlete", "StudentAthlete", "Recruiter", "School", "Club", "Admin", "Manager"];
            foreach (var r in roles)
                if (!await roleMgr.RoleExistsAsync(r))
                    await roleMgr.CreateAsync(new ApplicationRole(r, r));

            var adminEmail = "mazizis@outlook.com";
            var admin = await userMgr.FindByEmailAsync(adminEmail);
            if (admin is null)
            {
                admin = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true,
                    PhoneNumber = "0736383856",
                    PhoneNumberConfirmed = true
                };
                await userMgr.CreateAsync(admin, "Admin123!");
                await userMgr.AddToRoleAsync(admin, "Admin");
            }
        }
    }
}
