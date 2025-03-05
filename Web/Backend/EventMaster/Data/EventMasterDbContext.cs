using EventMaster.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace EventMaster.Data
{
    public class EventMasterDbContext : IdentityDbContext<User>
    {
        public EventMasterDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<TwoFA> TwoFAs { get; set; }
        public DbSet<Billing> Billings { get; set; }
        public DbSet<Event> Events { get; set; }
        public DbSet<EventType> EventTypes { get; set; }
        public DbSet<Service> Services { get; set; }
        public DbSet<Organizer> Organizers { get; set; }
        public DbSet<Review> Reviews { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<TwoFA>()
                .HasOne(u => u.User)
                .WithOne(t => t.TwoFA)
                .HasForeignKey<TwoFA>(u => u.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Billing>()
                .HasOne(u => u.User)
                .WithOne(b => b.Billing)
                .HasForeignKey<Billing>(u => u.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<UserSession>();

            modelBuilder.Entity<EventType>()
                .HasData(
                    new EventType { Id = 1, Name = "Canceled" },
                    new EventType { Id = 2, Name = "Pending" },
                    new EventType { Id = 3, Name = "Organized" }
                );
        }
    }
}
