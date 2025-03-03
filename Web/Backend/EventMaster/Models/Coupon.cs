using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace EventMaster.Models
{
    public class Coupon
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public int Value { get; set; } = 0;
        public required string ClientId { get; set; }

        [JsonIgnore]
        [ForeignKey("ClientId")]
        public virtual User Client { get; set; }
    }

}
