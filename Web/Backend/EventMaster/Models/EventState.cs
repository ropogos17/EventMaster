using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace EventMaster.Models
{
    public enum EventStateType
    {
        Canceled,
        Pending,
        Completed
    }

    public class EventState
    {
        [Key]
        public int Id { get; set; }
        public EventStateType Name { get; set; } = EventStateType.Pending;

        [JsonIgnore]
        public virtual ICollection<EventService> EventServices { get; set; }
    }
}
