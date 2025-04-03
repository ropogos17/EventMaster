using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace EventMaster.Models
{
    /// <summary>
    /// Represents an offer for an event.
    /// </summary>
    public class Offer
    {
        [Key]
        public int Id { get; set; }
        public DateTime EventDate { get; set; }
        public int LocationId { get; set; }
        public int OrganizerId { get; set; }
        public int EventId { get; set; }
        [ForeignKey("LocationId")]
        public virtual Location Location { get; set; }
        [ForeignKey("OrganizerId")]
        public virtual Organizer Organizer { get; set; }
        [ForeignKey("EventId")]
        [JsonIgnore]
        public virtual Event Event { get; set; }

        [JsonIgnore]
        public virtual ICollection<OfferEventService> OfferEventServices { get; set; }
        [JsonIgnore]
        public virtual ICollection<OfferGift> OfferGifts { get; set; }
    }
}