using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace EventMaster.Models
{
    /// <summary>
    /// Represents the type of an event.
    /// </summary>
    public class EventType
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        [JsonIgnore]
        public virtual ICollection<Event> Events { get; set; }
        [JsonIgnore]
        public virtual ICollection<Organizer> Organizers { get; set; }
    }

}
