using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace EventMaster.Models
{
    /// <summary>
    /// Enumeration representing the possible states of an event.
    /// </summary>
    public enum EventStateType
    {
        Canceled,
        Pending,
        Completed
    }
    /// <summary>
    /// Represents the state of an event.
    /// </summary>
    public class EventState
    {
        [Key]
        public int Id { get; set; }
        public EventStateType Name { get; set; } = EventStateType.Pending;

        [JsonIgnore]
        public virtual ICollection<EventService> EventServices { get; set; }
    }
}
