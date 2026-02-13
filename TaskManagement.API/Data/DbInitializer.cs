using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TaskManagement.API.Models;

namespace TaskManagement.API.Data
{
    public static class DbInitializer
    {
        public static async Task Initialize(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager)
        {
            // Ensure database is created
            await context.Database.MigrateAsync();

            // Check if roles exist
            if (!await roleManager.RoleExistsAsync("Admin"))
            {
                await roleManager.CreateAsync(new IdentityRole("Admin"));
            }

            if (!await roleManager.RoleExistsAsync("User"))
            {
                await roleManager.CreateAsync(new IdentityRole("User"));
            }

            // Check if admin user exists
            var adminEmail = "admin@taskmanagement.com";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);

            if (adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FirstName = "Admin",
                    LastName = "User",
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(adminUser, "Admin@123");

                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }

            // Check if regular user exists
            var userEmail = "user@taskmanagement.com";
            var regularUser = await userManager.FindByEmailAsync(userEmail);

            if (regularUser == null)
            {
                regularUser = new ApplicationUser
                {
                    UserName = userEmail,
                    Email = userEmail,
                    FirstName = "Regular",
                    LastName = "User",
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(regularUser, "User@123");

                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(regularUser, "User");
                }
            }
        }
    }
}

















//using Microsoft.AspNetCore.Identity;
//using TaskManagement.API.Models;

//namespace TaskManagement.API.Data
//{
//    public static class DbInitializer
//    {
//        public static async Task Initialize(
//            ApplicationDbContext context,
//            UserManager<ApplicationUser> userManager,
//            RoleManager<IdentityRole> roleManager)
//        {
//            await context.Database.EnsureCreatedAsync();

//            // Create roles
//            string[] roles = { "Admin", "User" };
//            foreach (var role in roles)
//            {
//                if (!await roleManager.RoleExistsAsync(role))
//                {
//                    await roleManager.CreateAsync(new IdentityRole(role));
//                    Console.WriteLine($"✓ Role created: {role}");
//                }
//            }

//            // Create admin user
//            var adminEmail = "admin@taskmanagement.com";
//            if (await userManager.FindByEmailAsync(adminEmail) == null)
//            {
//                var admin = new ApplicationUser
//                {
//                    UserName = adminEmail,
//                    Email = adminEmail,
//                    FirstName = "Admin",
//                    LastName = "User",
//                    EmailConfirmed = true
//                };
//                var result = await userManager.CreateAsync(admin, "Admin@123");
//                if (result.Succeeded)
//                {
//                    await userManager.AddToRoleAsync(admin, "Admin");
//                    Console.WriteLine($"✓ Admin user created: {adminEmail} / Admin@123");
//                }
//            }

//            // Create regular user
//            var userEmail = "user@taskmanagement.com";
//            if (await userManager.FindByEmailAsync(userEmail) == null)
//            {
//                var user = new ApplicationUser
//                {
//                    UserName = userEmail,
//                    Email = userEmail,
//                    FirstName = "Regular",
//                    LastName = "User",
//                    EmailConfirmed = true
//                };
//                var result = await userManager.CreateAsync(user, "User@123");
//                if (result.Succeeded)
//                {
//                    await userManager.AddToRoleAsync(user, "User");
//                    Console.WriteLine($"✓ Regular user created: {userEmail} / User@123");
//                }
//            }

//            Console.WriteLine("✓ Database initialization completed");
//        }
//    }
//}