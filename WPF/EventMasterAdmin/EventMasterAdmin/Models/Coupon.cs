using EventMasterAdmin.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using System.Windows;

namespace EventMasterAdmin.Models
{
    /// <summary>
    /// Represents a coupon for a user.
    /// </summary>
    public class Coupon
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public int Value { get; set; } = 0;
        public string? ValueString => Value == 0 ? null : Value + " Ft";
        public required string ClientId { get; set; }

        [JsonIgnore]
        [ForeignKey("ClientId")]
        public virtual User Client { get; set; }
    }

}
