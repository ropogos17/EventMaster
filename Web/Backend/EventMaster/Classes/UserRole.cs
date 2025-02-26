using EventMaster.Data;
using EventMaster.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace EventMaster.Classes
{
    public class UserRole : IdentityRole
    {
        public UserRole() : base() { }

        public UserRole(string roleName) : base(roleName) { }
    }

    public class InstallService
    {
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly UserManager<User> _userManager;
        private readonly EventMasterDbContext _context;
        private readonly ILogger<InstallService> _logger;

        public InstallService(
            RoleManager<IdentityRole> roleManager,
            UserManager<User> userManager,
            EventMasterDbContext context,
            ILogger<InstallService> logger)
        {
            _roleManager = roleManager;
            _userManager = userManager;
            _context = context;
            _logger = logger;
        }

        public async Task InitializeDatabaseAsync()
        {
            // Adatbázis migrációk alkalmazása
            await _context.Database.MigrateAsync();

            // Alapvető szerepkörök létrehozása
            await CreateRolesAsync();

            // Alapértelmezett felhasználók létrehozása
            await CreateDefaultUsersAsync();

            // Jogosultságok inicializálása
            await InitializeClaimsAsync();
        }

        private async Task CreateRolesAsync()
        {
            var rolesToCreate = new[]
            {
            "SuperAdmin",     // Teljes hozzáférés
            "Admin",          // Adminisztrátori jogok
            "Organizer",      // Szervező
            "Client" // Megrendelő
        };

            foreach (var roleName in rolesToCreate)
            {
                if (!await _roleManager.RoleExistsAsync(roleName))
                {
                    var role = new IdentityRole(roleName);
                    var result = await _roleManager.CreateAsync(role);

                    if (result.Succeeded)
                    {
                        _logger.LogInformation($"Szerepkör létrehozva: {roleName}");
                    }
                    else
                    {
                        _logger.LogError($"Hiba a szerepkör létrehozásakor: {roleName}");
                    }
                }
            }
        }

        private async Task CreateDefaultUsersAsync()
        {
            // Alapértelmezett admin felhasználó létrehozása
            var adminEmail = "admin@eventmaster.de";
            var adminUser = await _userManager.FindByEmailAsync(adminEmail);

            if (adminUser == null)
            {
                adminUser = new User
                {
                    UserName = "admin",
                    Email = adminEmail,
                    EmailConfirmed = true
                };

                var createResult = await _userManager.CreateAsync(
                    adminUser,
                    "Adminjelszo123!"  // Éles rendszerben biztonságos jelszót használjon!
                );

                if (createResult.Succeeded)
                {
                    // Admin szerepkör hozzárendelése
                    await _userManager.AddToRoleAsync(adminUser, "SuperAdmin");
                    _logger.LogInformation("Admin felhasználó létrehozva");
                }
            }
        }

        private async Task InitializeClaimsAsync()
        {
            // Egyedi jogosultságok létrehozása
            var claims = new Dictionary<string, string[]>
            {
                ["User"] = ["Read", "Update", "Delete"],
                ["Role"] = ["Create", "Read", "Update", "Delete"],
                ["Thread"] = ["Create", "Read", "Update", "Delete"],
                ["Post"] = ["Create", "Read", "Update", "Delete"],
            };

            foreach (var claimGroup in claims)
            {
                foreach (var claimAction in claimGroup.Value)
                {
                    var claim = new Claim(
                        $"{claimGroup.Key}Permission",
                        claimAction
                    );

                    // Szerepkörökhöz jogosultságok hozzárendelése
                    var adminRole = await _roleManager.FindByNameAsync("SuperAdmin");
                    if (adminRole != null)
                    {
                        await _roleManager.AddClaimAsync(adminRole, claim);
                    }
                }
            }
        }

        // Opcionális: Adatbázis alaphelyzetbe állítása
        public async Task ResetDatabaseAsync()
        {
            // Figyelmeztetés: Éles rendszerben óvatosan használja!
            await _context.Database.EnsureDeletedAsync();
            await _context.Database.MigrateAsync();
            await InitializeDatabaseAsync();
        }
    }
}
