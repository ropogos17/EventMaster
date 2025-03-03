using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace EventMaster.Models
{
    public class OfferEventService
    {
        [Key]
        public int Id { get; set; }
        public int Price { get; set; }
        public int EventServiceId { get; set; }
        public int OfferId { get; set; }
        [JsonIgnore]
        [ForeignKey("EventServiceId")]
        public virtual EventService EventService { get; set; }
        [JsonIgnore]
        [ForeignKey("OfferId")]
        public virtual Offer Offer { get; set; }
    }
}
