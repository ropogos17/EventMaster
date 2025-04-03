using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace EventMaster.Models
{
    /// <summary>
    /// Represents a service that can be associated with an event.
    /// </summary>
    public class Service
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        [JsonIgnore]
        public virtual ICollection<EventService> EventServices { get; set; }
        [JsonIgnore]
        public virtual ICollection<OfferGift> OfferGifts { get; set; }
    }
}
