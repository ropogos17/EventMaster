using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EventMaster.Models
{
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
        public virtual Event Event { get; set; }

        public virtual ICollection<OfferEventService> OfferEventServices { get; set; }
        public virtual ICollection<OfferGift> OfferGifts { get; set; }
    }
}