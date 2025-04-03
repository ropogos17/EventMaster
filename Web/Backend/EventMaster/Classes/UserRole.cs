using EventMaster.Controllers;
using EventMaster.Data;
using EventMaster.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace EventMaster.Classes
{
    /// <summary>
    /// Provides functionality for initializing and managing user roles within the application.
    /// Handles the creation of default roles and admin users during application startup.
    /// Supports the setup of role-based authorization and initial user accounts.
    /// </summary>
    public class UserRole
    {
        /// <summary>
        /// Creates predefined application roles if they don't already exist.
        /// Sets up roles including SuperAdmin, Admin, Organizer, and Client.
        /// Also initializes default admin users for the application.
        /// </summary>
        /// <param name="serviceProvider">Service provider for dependency resolution</param>
        /// <returns>A task representing the asynchronous operation</returns>
        public static async Task CreateRolesAsync(IServiceProvider serviceProvider)
        {
            
            RoleManager<IdentityRole> _roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            UserManager<User> _userManager = serviceProvider.GetRequiredService<UserManager<User>>();
            ILogger<UserRole> _logger = serviceProvider.GetRequiredService<ILogger<UserRole>>();

            string[] roleNames = 
                [
                    "SuperAdmin",     // Full access
                    "Admin",          // Administrative access
                    "Organizer",      // Only for organizing events
                    "Client"          // Only for creating events
                ];

            foreach (var roleName in roleNames)
            {
                if (!await _roleManager.RoleExistsAsync(roleName))
                {
                    var result = await _roleManager.CreateAsync(new IdentityRole(roleName));

                    if (result.Succeeded)
                        _logger.LogInformation($"Role created: {roleName}");
                    else
                        _logger.LogError($"Hiba a szerepkör létrehozásakor: {roleName}");
                }
            }

            // Create default users
            await CreateDefaultUsersAsync(serviceProvider);
        }

        /// <summary>
        /// Creates default admin users for the application if they don't exist.
        /// Sets up a SuperAdmin user with predefined credentials and assigns appropriate roles.
        /// Also creates necessary related records like TwoFA and Billing profiles.
        /// </summary>
        /// <param name="serviceProvider">Service provider for dependency resolution</param>
        /// <returns>A task representing the asynchronous operation</returns>
        private static async Task CreateDefaultUsersAsync(IServiceProvider serviceProvider)
        {
            UserManager<User> _userManager = serviceProvider.GetRequiredService<UserManager<User>>();
            ILogger<UserRole> _logger = serviceProvider.GetRequiredService<ILogger<UserRole>>();
            EventMasterDbContext _context = serviceProvider.GetRequiredService<EventMasterDbContext>();
            ITokenService _tokenService = serviceProvider.GetRequiredService<ITokenService>();

            string adminEmail = "admin@eventmaster.de";
            User? adminUser = await _userManager.FindByEmailAsync(adminEmail);

            if (adminUser != null)
            {
                return;
            }

            adminUser = new User
            {
                UserName = "Super Admin",
                Email = adminEmail,
                EmailConfirmed = true,
            };

            var createResult = await _userManager.CreateAsync(
                adminUser,
                "SuperAdminjelszo123!"
            );

            if (createResult.Succeeded)
            {
                // Assign role to admin user
                await _userManager.AddToRoleAsync(adminUser, "SuperAdmin");
                _logger.LogInformation("SuperAdmin user created.");

                var userProfile = new TwoFA
                {
                    UserId = adminUser.Id
                };
                _context.TwoFAs.Add(userProfile);

                var billing = new Billing
                {
                    UserId = adminUser.Id,
                    Name = adminUser.UserName
                };
                _context.Billings.Add(billing);
                await _context.SaveChangesAsync();
                await _tokenService.CreateUserSessionAsync(adminUser);
            }
        }

        //private async Task InitializeClaimsAsync()
        //{
        //    // Egyedi jogosultságok létrehozása
        //    var claims = new Dictionary<string, string[]>
        //    {
        //        ["User"] = ["Read", "Update", "Delete"],
        //        ["Role"] = ["Create", "Read", "Update", "Delete"],
        //        ["Thread"] = ["Create", "Read", "Update", "Delete"],
        //        ["Post"] = ["Create", "Read", "Update", "Delete"],
        //    };

        //    foreach (var claimGroup in claims)
        //    {
        //        foreach (var claimAction in claimGroup.Value)
        //        {
        //            var claim = new Claim(
        //                $"{claimGroup.Key}Permission",
        //                claimAction
        //            );

        //            // Szerepkörökhöz jogosultságok hozzárendelése
        //            var adminRole = await _roleManager.FindByNameAsync("SuperAdmin");
        //            if (adminRole != null)
        //            {
        //                await _roleManager.AddClaimAsync(adminRole, claim);
        //            }
        //        }
        //    }
        //}

        //// Opcionális: Adatbázis alaphelyzetbe állítása
        //public async Task ResetDatabaseAsync()
        //{
        //    // Figyelmeztetés: Éles rendszerben óvatosan használja!
        //    await _context.Database.EnsureDeletedAsync();
        //    await _context.Database.MigrateAsync();
        //    await InitializeDatabaseAsync();
        //}
    }
}
