using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EventMaster.Models
{
    /// <summary>
    /// Represents a review in the system.
    /// </summary>
    public class Review
    {
        [Key]
        public int Id { get; set; }
        public required string Comment { get; set; }
        public required int Rating { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public int EventId { get; set; }
        public required string ClientId { get; set; }
        public required int OrganizerId { get; set; }

        [ForeignKey("EventId")]
        public virtual Event Event { get; set; }

        [ForeignKey("ClientId")]
        public virtual User Client { get; set; }

        [ForeignKey("OrganizerId")]
        public virtual Organizer Organizer { get; set; }
    }

}
