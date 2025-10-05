using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Prabodh_Satyal.Data;
using System;
using System.Threading.Tasks;

namespace Prabodh_Satyal.Data
{
    public static class DbSeeder
    {
        public static async Task SeedAdminUserAsync(
            AppDbContext context,
            UserManager<IdentityUser> userManager,
            RoleManager<IdentityRole> roleManager,
            ILoggerFactory loggerFactory)
        {
            var logger = loggerFactory.CreateLogger("DbSeeder");

            try
            {
                // Ensure database is created
                await context.Database.EnsureCreatedAsync();

                // Seed Admin Role
                if (!await roleManager.RoleExistsAsync("Admin"))
                {
                    var role = new IdentityRole("Admin");
                    var roleResult = await roleManager.CreateAsync(role);
                    if (!roleResult.Succeeded)
                    {
                        logger.LogError("Failed to create Admin role: {Errors}", string.Join(", ", roleResult.Errors.Select(e => e.Description)));
                        throw new Exception("Failed to create Admin role.");
                    }
                    logger.LogInformation("Admin role created.");
                }

                // Seed Admin User
                var adminUser = await userManager.FindByNameAsync("admin");
                if (adminUser == null)
                {
                    adminUser = new IdentityUser { UserName = "admin", Email = "admin@example.com" };
                    var userResult = await userManager.CreateAsync(adminUser, "Admin@123");
                    if (!userResult.Succeeded)
                    {
                        logger.LogError("Failed to create admin user: {Errors}", string.Join(", ", userResult.Errors.Select(e => e.Description)));
                        throw new Exception("Failed to create admin user.");
                    }
                    logger.LogInformation("Admin user created.");

                    // Assign Admin Role
                    var roleResult = await userManager.AddToRoleAsync(adminUser, "Admin");
                    if (!roleResult.Succeeded)
                    {
                        logger.LogError("Failed to assign Admin role to user: {Errors}", string.Join(", ", roleResult.Errors.Select(e => e.Description)));
                        throw new Exception("Failed to assign Admin role.");
                    }
                    logger.LogInformation("Admin role assigned to user.");
                }

                // Seed sample data
                if (!context.FacebookPosts.Any())
                {
                    context.FacebookPosts.Add(new FacebookPost
                    {
                        PostUrl = "https://www.facebook.com/plugins/post.php?href=https%3A%2F%2Fwww.facebook.com%2Fexample%2Fposts%2F123",
                        PostedOn = DateTime.UtcNow
                    });
                    await context.SaveChangesAsync();
                    logger.LogInformation("Sample Facebook post seeded.");
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error seeding database.");
                throw;
            }
        }
    }
}