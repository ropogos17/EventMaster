using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Security.Cryptography;
using System.Text.Json.Serialization;

namespace EventMasterAdmin.Models
{
    /// <summary>
    /// Represents a user in the system.
    /// </summary>
    public class User
    {
        [Key]
        public string Id { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public bool HasAvatar { get; set; } = false;
        public bool IsAuthenticated { get; set; }
        public bool IsDeleted { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public bool IsOrganizer { get; set; } = false;
        public string Role { get; set; }

        public int BillingId { get; set; }
        [ForeignKey("BillingId")]
        public virtual Billing Billing { get; set; }
        [JsonIgnore]
        public virtual ICollection<Coupon> Coupons { get; set; }
        [JsonIgnore]
        public virtual ICollection<Event> Events { get; set; }
    }
}