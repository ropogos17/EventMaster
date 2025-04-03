using EventMasterAdmin.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace EventMasterAdmin.Models
{
    /// <summary>
    /// Represents the billing information of a user.
    /// </summary>
    public class Billing
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Country { get; set; } = null;
        public string? Zip { get; set; } = null;
        public string? City { get; set; } = null;
        public string? Address { get; set; } = null;
        public required string UserId { get; set; }
        [JsonIgnore]
        [ForeignKey("UserId")]
        public virtual User User { get; set; }

    }

}
