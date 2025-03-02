using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EventMaster.Models
{
    public class Organizer
    {
        [Key]
        public int Id { get; set; }
        public string Description { get; set; } = "";
        public string Location { get; set; } = "";
        public string UserId { get; set; }

        [ForeignKey("UserId")]
        public virtual User User { get; set; }

        public virtual ICollection<Event> Events { get; set; }
        public virtual ICollection<EventType> EventTypes { get; set; }
        public virtual ICollection<Chat> Chats { get; set; }
        public virtual ICollection<Review> Reviews { get; set; }
        public virtual ICollection<Offer> Offers { get; set; }
    }
}
