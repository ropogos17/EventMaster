using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Security.Cryptography;

namespace EventMaster.Models
{
    public class User : IdentityUser
    {
        string Name { get; set; }
        public string Salt { get; set; } = GenerateRandomSalt();
        DateTime LastPasswordChange { get; set; } = DateTime.Now;
        DateTime? BirthDate { get; set; } = null;
        int? Gender { get; set; } = null;
        bool HasAvatar { get; set; } = false;
        bool IsAuthenticated { get; set; }
        bool IsDeleted { get; set; } = false;
        DateTime CreatedAt { get; set; } = DateTime.Now;

        public int? OrganizerId { get; set; }
        [ForeignKey("OrganizerId")]
        public virtual Organizer? Organizer { get; set; }

        public int TwoFAId { get; set; }

        [ForeignKey("TwoFAId")]
        public virtual TwoFA TwoFA { get; set; }

        public virtual ICollection<Coupon> Coupons { get; set; }
        public virtual ICollection<Chat> Chats { get; set; }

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