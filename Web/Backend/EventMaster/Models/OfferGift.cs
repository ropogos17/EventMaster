using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EventMaster.Models
{
    /// <summary>
    /// Represents a gift associated with an offer.
    /// </summary>
    public class OfferGift
    {
        [Key]
        public int Id { get; set; }
        public int OfferId { get; set; }
        public int ServiceId { get; set; }
        [ForeignKey("OfferId")]
        public virtual Offer Offer { get; set; }
        [ForeignKey("ServiceId")]
        public virtual Service Service { get; set; }
    }
}
