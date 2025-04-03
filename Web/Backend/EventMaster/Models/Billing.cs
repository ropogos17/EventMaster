using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace EventMaster.Models
{
    /// <summary>
    /// Represents the billing information for a user in the EventMaster application.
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
