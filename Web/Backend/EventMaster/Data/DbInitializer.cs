using EventMaster.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace EventMaster.Data
{
    public static class DbInitializer
    {
        public static void Initialize(EventMasterDbContext context, UserManager<User> userManager, RoleManager<IdentityRole> roleManager)
        {
            context.Database.Migrate();

            // Seed other data
            if (!context.EventTypes.Any())
            {
                context.EventTypes.AddRange(new List<EventType>
                {
                    new() { Name = "Esküvő" },
                    new() { Name = "Konferencia" },
                    new() { Name = "Legény/Leánybúcsú" },
                    new() { Name = "Céges party" }
                });
                context.SaveChanges();
            }
            if (!context.Locations.Any())
            {
                context.Locations.AddRange(new List<Location>
                {
                    new() { Name = "Budapest", Address = "Budapest, Fő utca 1.", Capacity = 30 },
                    new() { Name = "Debrecen", Address = "Debrecen, Kossuth Lajos utca 2.", Capacity = 300 },
                    new() { Name = "Szeged", Address = "Szeged, Széchenyi tér 3.", Capacity = 8 }
                });
                context.SaveChanges();
            }
            // Seed admin user
            if (!userManager.Users.Any(x => x.Email == "admin.gabca@eventmaster.de"))
            {
                var adminUser = new User
                {
                    UserName = "gabca",
                    Email = "admin.gabca@eventmaster.de",
                    EmailConfirmed = true
                };

                userManager.CreateAsync(adminUser, "Adminjelszo123!").Wait();
                userManager.AddToRoleAsync(adminUser, "Admin").Wait();

                var client = new User
                {
                    UserName = "Fehér Anettka",
                    Email = "feher.anettka@eventmaster.de",
                    PhoneNumber = "+36301234567",
                    IsDeleted = false,
                    EmailConfirmed = true,
                };

                userManager.CreateAsync(client, "Clientjelszo123!").Wait();
                userManager.AddToRoleAsync(client, "Client").Wait();

                var organizerUser = new User
                {
                    UserName = "PMMBT KFT.",
                    Email = "info@pmmbt.hu",
                    PhoneNumber = "+36301234567",
                    IsDeleted = false,
                    EmailConfirmed = true
                };

                userManager.CreateAsync(organizerUser, "Organizerjelszo123!").Wait();
                userManager.AddToRoleAsync(organizerUser, "Organizer").Wait();

                var organizer = new Organizer
                {
                    Description = "PMMBT KFT. - Az Ön rendezvényszervező partnere",
                    User = organizerUser,
                    EventTypes = [
                        new EventType { Name = "Esküvő" },
                        new EventType { Name = "Konferencia" }
                    ],
                    Reviews = []
                };
                context.Organizers.Add(organizer);
                context.SaveChanges();

                context.Services.AddRange(new List<Service>
                {
                    new() { Name = "Catering" },
                    new() { Name = "Dekoráció" },
                    new() { Name = "Zene" }
                });

                context.SaveChanges();

                context.Events.AddRange([new Event
                {
                    ClientId = client.Id,
                    Name = "PMMBT KFT. - Esküvői csomag",
                    Description = "Esküvői csomagunk tartalmazza a teljes körű rendezvényszervezést.",
                    OrganizerId = organizer.Id,
                    PreferredCity = "Budapest",
                    PreferredCapacity = 100,
                    EventTypeId = 1,
                    LocationId = 1,
                    Date = DateTime.Now.AddDays(30),
                    EventServices = [
                        new EventService { ServiceId = 1, Price = 100000 },
                        new EventService { ServiceId = 2, Price = 200000 }
                    ],
                },
                new Event
                {
                    ClientId = client.Id,
                    Name = "PMMBT KFT. - Konferencia csomag",
                    Description = "Konferencia csomagunk tartalmazza a teljes körű rendezvényszervezést.",
                    PreferredCapacity = 100,
                    PreferredCity = "Budapest",
                    OrganizerId = organizer.Id,
                    EventTypeId = 2,
                    LocationId = 2,
                    Date = DateTime.Now.AddDays(60),
                    EventServices = [
                        new EventService { ServiceId = 1 },
                        new EventService { ServiceId = 3 }
                    ],
                }
                ]);
                context.SaveChanges();
            }

        }
    }
}
