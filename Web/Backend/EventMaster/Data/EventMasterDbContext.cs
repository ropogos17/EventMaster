using CsvHelper.Configuration;
using EventMaster.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.CodeAnalysis.Elfie.Serialization;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

namespace EventMaster.Data
{
    /// <summary>
    /// EventMasterDbContext is the main database context for the EventMaster application.
    /// </summary>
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
        public DbSet<Dictionary> Translations { get; set; }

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

            LoadDictionaryFromCsv(modelBuilder);
        }

        private void LoadDictionaryFromCsv(ModelBuilder modelBuilder)
        {
            //try
            //{
            string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Files", "Dictionary", "wortlist.csv");

            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException("Dictionary file not found", filePath);
            }

            List<Dictionary> dictionary = [];

            var config = new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                HasHeaderRecord = false,
                Delimiter = ";"
            };

            using (var reader = new StreamReader(filePath))
            using (var csv = new CsvHelper.CsvReader(reader, config))
            {
                csv.Read();
                while (csv.Read())
                {
                    var record = csv.GetRecord<Dictionary>();
                    record.Id = dictionary.Count + 1;
                    dictionary.Add(record);
                }
                reader.Close();
                csv.Dispose();
            }
            modelBuilder.Entity<Dictionary>().HasData(dictionary);

            //}
            //catch (Exception ex)
            //{
            //    //Console.WriteLine(ex.Message);
            //    throw new Exception("Error loading dictionary from CSV", ex);
            //}
        }
    }
}
