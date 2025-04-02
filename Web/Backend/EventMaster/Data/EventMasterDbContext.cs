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
        public DbSet<EventState> EventStates { get; set; }
        public DbSet<Service> Services { get; set; }
        public DbSet<Organizer> Organizers { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<Location> Locations { get; set; }
        public DbSet<Chat> Chats { get; set; }
        public DbSet<Message> Messages { get; set; }
        public DbSet<Offer> Offers { get; set; }
        public DbSet<Coupon> Coupons { get; set; }
        public DbSet<UserExternalLogin> UserExternalLogins { get; set; }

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

            modelBuilder.Entity<UserExternalLogin>()
                .HasOne(u => u.User)
                .WithMany()
                .HasForeignKey(u => u.UserId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<UserSession>();

            modelBuilder.Entity<EventState>()
                .HasData(
                    new EventState { Id = 1, Name = EventStateType.Canceled },
                    new EventState { Id = 2, Name = EventStateType.Pending },
                    new EventState { Id = 3, Name = EventStateType.Completed }
                );
        }
    }
}
