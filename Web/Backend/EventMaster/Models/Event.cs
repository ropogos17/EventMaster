using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace EventMaster.Models
{
    /// <summary>
    /// Represents an event in the system.
    /// </summary>
    public class Event
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; } = "";
        public DateTime? Date { get; set; } = null;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? PayDate { get; set; } = null;
        public string PreferredCity { get; set; }
        public int PreferredCapacity { get; set; }
        public bool IsPaid { get; set; } = false;
        public bool IsContractSigned { get; set; } = false;
        public bool IsDeleted { get; set; } = false;
        public bool RequestedCancel { get; set; } = false;
        public DateTime? RequestedCancelAt { get; set; } = null;
        public int? LocationId { get; set; } = null;
        public required string ClientId { get; set; }
        public int? OrganizerId { get; set; } = null;
        public int EventTypeId { get; set; }

        [ForeignKey("LocationId")]
        public virtual Location? Location { get; set; }

        [ForeignKey("ClientId")]
        public virtual User Client { get; set; }

        [ForeignKey("OrganizerId")]
        public virtual Organizer? Organizer { get; set; }

        [ForeignKey("EventTypeId")]
        public virtual EventType EventType { get; set; }

        public virtual ICollection<EventService> EventServices { get; set; }
        [JsonIgnore]
        public virtual ICollection<Offer> Offers { get; set; }
    }

}
