using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EventMaster.Models
{
    /// <summary>
    /// Represents an external login linked to a user account in the EventMaster application.
    /// </summary>
    public class UserExternalLogin
    {
        [Key]
        public int Id { get; set; }
        public string LoginProvider { get; set; } // e.g., "Google", "Facebook"
        public string Email { get; set; } // Email address from the external provider
        public string ProviderKey { get; set; } // External provider's unique ID for the user
        public string DisplayName { get; set; } // User name from the external provider
        public DateTime LinkedDate { get; set; } = DateTime.Now;

        public required string UserId { get; set; }
        [ForeignKey("UserId")]
        public virtual User User { get; set; }
    }
}