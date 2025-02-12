using System.ComponentModel.DataAnnotations;

namespace EventMaster.Models
{
    public class Service
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public virtual ICollection<EventService> EventServices { get; set; }
        public virtual ICollection<OfferGift> OfferGifts { get; set; }
    }
}
