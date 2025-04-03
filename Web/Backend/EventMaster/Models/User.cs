using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Security.Cryptography;
using System.Text.Json.Serialization;

namespace EventMaster.Models
{
    /// <summary>
    /// Represents a user in the EventMaster application.
    /// </summary>
    public class User : IdentityUser
    {
        public string Salt { get; set; } = GenerateRandomSalt();
        public DateTime LastPasswordChange { get; set; } = DateTime.Now;
        public DateTime? BirthDate { get; set; } = null;
        public int? Gender { get; set; } = null;
        public bool HasAvatar { get; set; } = false;
        public bool IsAuthenticated { get; set; }
        public bool IsDeleted { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public int? OrganizerId { get; set; }
        [JsonIgnore]
        [ForeignKey("OrganizerId")]
        public virtual Organizer? Organizer { get; set; }

        public int TwoFAId { get; set; }

        [ForeignKey("TwoFAId")]
        public virtual TwoFA TwoFA { get; set; }

        public int BillingId { get; set; }
        [ForeignKey("BillingId")]
        public virtual Billing Billing { get; set; }
        public virtual UserSession UserSession { get; set; }
        [JsonIgnore]
        public virtual ICollection<Coupon> Coupons { get; set; }
        [JsonIgnore]
        public virtual ICollection<Event> Events { get; set; }
        [JsonIgnore]
        public virtual ICollection<Review> Reviews { get; set; }
        [JsonIgnore]
        public virtual ICollection<Chat> Chats { get; set; }
        [JsonIgnore]
        public virtual ICollection<UserExternalLogin> UserExternalLogins { get; set; }

        private static string GenerateRandomSalt()
        {
            byte[] saltBytes = new byte[16];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(saltBytes);
            }
            return Convert.ToBase64String(saltBytes);
        }
    }
}