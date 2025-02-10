using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EventMaster.Models
{
    public class Review
    {
        [Key]
        public int Id { get; set; }
        public string Text { get; set; }
        public int Value { get; set; }
        public int EventId { get; set; }
        public int ClientId { get; set; }
        public int OrganizerId { get; set; }

        [ForeignKey("EventId")]
        public virtual Event Event { get; set; }

        [ForeignKey("ClientId")]
        public virtual User Client { get; set; }

        [ForeignKey("OrganizerId")]
        public virtual Organizer Organizer { get; set; }
    }

}
