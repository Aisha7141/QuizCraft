using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using QuizCraft.Api.Models;

namespace QuizCraft.Api.Data;

// Runs at startup: makes sure the two roles exist and that there is at least one admin.
public static class IdentitySeeder
{
    public static void ValidateConfiguration(IConfiguration config) =>
        _ = GetSeedAdminConfiguration(config);

    private static (string UserName, string Email, string Password) GetSeedAdminConfiguration(IConfiguration config)
    {
        var userName = config["SeedAdmin:UserName"];
        var email = config["SeedAdmin:Email"];
        var password = config["SeedAdmin:Password"];
        if (string.IsNullOrWhiteSpace(userName)
            || string.IsNullOrWhiteSpace(email)
            || string.IsNullOrWhiteSpace(password))
        {
            throw new InvalidOperationException(
                "Seed admin configuration is required. Set SeedAdmin:UserName, SeedAdmin:Email, and SeedAdmin:Password using .NET user-secrets or environment variables.");
        }
        return (userName, email, password);
    }

    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var config = scope.ServiceProvider.GetRequiredService<IConfiguration>();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("IdentitySeeder");
        var seedAdmin = GetSeedAdminConfiguration(config);

        // 0. Make sure the Identity database exists and has all tables (AspNetRoles, AspNetUsers, ...)
        //    before we query it. Without this the app crashes with "no such table: AspNetRoles".
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await db.Database.MigrateAsync();

        // 1. Create the roles
        foreach (var role in Roles.All)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                var result = await roleManager.CreateAsync(new IdentityRole(role));
                if (!result.Succeeded)
                {
                    throw new InvalidOperationException(
                        $"Could not create role '{role}': {string.Join(", ", result.Errors.Select(error => error.Description))}");
                }
            }
        }

        // 2. Create the first admin from local secrets or environment configuration.
        var adminUserName = seedAdmin.UserName;
        var adminEmail = seedAdmin.Email;
        var adminPassword = seedAdmin.Password;

        var admin = await userManager.FindByNameAsync(adminUserName);
        if (admin == null)
        {
            admin = new ApplicationUser
            {
                UserName = adminUserName,
                Email = adminEmail,
                EmailConfirmed = true
            };

            var result = await userManager.CreateAsync(admin, adminPassword);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(error => error.Description));
                logger.LogError("Could not create seed admin: {Errors}", errors);
                throw new InvalidOperationException($"Could not create the configured seed admin: {errors}");
            }
            logger.LogInformation("Seed admin {UserName} was created.", adminUserName);
        }

        if (!await userManager.IsInRoleAsync(admin, Roles.Admin))
        {
            var result = await userManager.AddToRoleAsync(admin, Roles.Admin);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(error => error.Description));
                logger.LogError("Could not assign the admin role: {Errors}", errors);
                throw new InvalidOperationException($"Could not assign the admin role: {errors}");
            }
        }
    }
}
