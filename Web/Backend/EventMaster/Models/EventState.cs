using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace EventMaster.Models
{
    public class EventState
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; } = "Pending";

        [JsonIgnore]
        public virtual ICollection<EventService> EventServices { get; set; }
    }
}
