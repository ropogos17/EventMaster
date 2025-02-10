using System.ComponentModel.DataAnnotations;

namespace EventMaster.Models
{
    public class EventType
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public virtual ICollection<Event> Events { get; set; }
        public virtual ICollection<Organizer> Organizers { get; set; }
    }

}
