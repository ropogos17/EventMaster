using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EventMaster.Models
{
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
        [ForeignKey("UserId")]
        public virtual User User { get; set; }

    }

}
