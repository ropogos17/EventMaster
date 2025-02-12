using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EventMaster.Models
{
    public class Chat
    {
        [Key]
        public int Id { get; set; }
        public int IsSupport { get; set; }
      
        public string? ClientId { get; set; }
        [ForeignKey("ClientId")]
        public virtual User? Client { get; set; }

        public int? OrganizerId { get; set; }
        [ForeignKey("OrganizerId")]
        public virtual Organizer? Organizer { get; set; }

        public virtual ICollection<Message> Messages { get; set; }
    }

}
