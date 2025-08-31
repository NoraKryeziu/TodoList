using api.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace api.Data;

public class InitializeDb
{
    public static async Task SeedData(DbContext context, UserManager<User> userManager, RoleManager<IdentityRole> roleManager)
    {
        var roles = new[] { "Admin", "User" };

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }
        var adminEmail = "admin@gmail.com";
        if (await userManager.FindByEmailAsync(adminEmail) == null)
        {
            var adminUser = new User
            {
                FirstName = "Sandra",
                LastName = "Andersson",
                Email = adminEmail,
                UserName = adminEmail
            };
            var result = await userManager.CreateAsync(adminUser, "AdminPa$$w0rd");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(adminUser, "Admin");
            }
        }

        if (!userManager.Users.Any(u => u.Email != adminEmail))
        {
            var users = new List<User>
            {
                new(){FirstName="Sara", LastName="Svensson", UserName="sara@gmail.com", Email="sara@gmail.com" },
                new(){FirstName="Erik", LastName="Eriksson", UserName="erik@gmail.com", Email="erik@gmail.com" },
                new(){FirstName="Lovisa", LastName="Magnusson", UserName="lovis@gmail.com", Email="lovis@gmail.com" },
            };

            foreach (var user in users)
            {
                var result = await userManager.CreateAsync(user, "Pa$$w0rd");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(user, "User");
                }
            }

        }
    }
}
