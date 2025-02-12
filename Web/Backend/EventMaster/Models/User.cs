using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EventMaster.Models
{
    public class User : IdentityUser
    {
        string Name { get; set; }
        public string Salt { get; set; } //= BCrypt.Net.BCrypt.GenerateSalt(12);
        DateTime LastPasswordChange { get; set; }
        DateTime? BirthDate { get; set; }
        int? Gender { get; set; }
        bool HasAvatar { get; set; }
        bool IsAuthenticated { get; set; }
        bool IsDeleted { get; set; }
        DateTime CreatedAt { get; set; }
        public int TwoFAId { get; set; }

        [ForeignKey("TwoFAId")]
        public virtual TwoFA TwoFA { get; set; }

        public virtual ICollection<Coupon> Coupons { get; set; }
        public virtual ICollection<Chat> Chats { get; set; }
    }

}
