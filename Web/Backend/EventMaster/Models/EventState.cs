using System.ComponentModel.DataAnnotations;

namespace EventMaster.Models
{
    public class EventState
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; } = "Pending";

        public virtual ICollection<EventService> EventServices { get; set; }
    }
}
