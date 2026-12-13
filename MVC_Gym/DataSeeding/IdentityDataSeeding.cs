using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MVC_Gym.Entities.Identity;

namespace MVC_Gym.DataSeeding
{
    public static class IdentityDataSeeding
    {
        public static async Task SeedIdentityAsync(
            RoleManager<IdentityRole> roleManager,
            UserManager<ApplicationUser> userManager,
            ILogger logger)
        {
            try
            {
                if (!await roleManager.Roles.AnyAsync())
                {
                    await roleManager.CreateAsync(new IdentityRole("SuperAdmin"));
                    await roleManager.CreateAsync(new IdentityRole("Admin"));
                    logger.LogInformation("Seeded SuperAdmin and Admin roles.");
                }

                if (!await userManager.Users.AnyAsync())
                {
                    var superAdmin = new ApplicationUser
                    {
                        FirstName = "Super",
                        LastName = "Admin",
                        UserName = "superadmin@gym.com",
                        Email = "superadmin@gym.com",
                        EmailConfirmed = true,
                        PhoneNumber = "01000000001"
                    };

                    var superAdminResult = await userManager.CreateAsync(superAdmin, "Pa$$w0rd");
                    if (superAdminResult.Succeeded)
                        await userManager.AddToRoleAsync(superAdmin, "SuperAdmin");

                    var admin = new ApplicationUser
                    {
                        FirstName = "Gym",
                        LastName = "Admin",
                        UserName = "admin@gym.com",
                        Email = "admin@gym.com",
                        EmailConfirmed = true,
                        PhoneNumber = "01000000002"
                    };

                    var adminResult = await userManager.CreateAsync(admin, "Pa$$w0rd");
                    if (adminResult.Succeeded)
                        await userManager.AddToRoleAsync(admin, "Admin");

                    logger.LogInformation("Seeded default SuperAdmin and Admin users.");
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Identity Data Seeding Failed.");
            }
        }
    }
}
