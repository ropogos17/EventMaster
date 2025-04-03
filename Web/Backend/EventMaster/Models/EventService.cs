using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace EventMaster.Models
{
    /// <summary>
    /// Represents a service associated with an event.
    /// </summary>
    public class EventService
    {
        [Key]
        public int Id { get; set; }
        public int? Price { get; set; } = null;
        public bool IsCoupon { get; set; } = false;
        public bool IsGift { get; set; } = false;
        public int? EventStateId { get; set; } = null;
        public int ServiceId { get; set; }
        public int EventId { get; set; }

        [ForeignKey("EventStateId")]
        public virtual EventState? EventState { get; set; } = null;
        [ForeignKey("ServiceId")]
        public virtual Service Service { get; set; }
        [ForeignKey("EventId")]
        [JsonIgnore]
        public virtual Event Event { get; set; }

        [JsonIgnore]
        public virtual ICollection<OfferEventService> OfferEventServices { get; set; }

    }
}
