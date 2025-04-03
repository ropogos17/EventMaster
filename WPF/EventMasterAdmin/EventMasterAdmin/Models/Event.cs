using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using Newtonsoft.Json;

namespace EventMasterAdmin.Models
{
    /// <summary>
    /// Represents an event in the system.
    /// </summary>
    public class Event
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime Date { get; set; }
        public bool IsPaid { get; set; } = false;
        public bool IsContractSigned { get; set; } = false;
        public bool IsDeleted { get; set; } = false;
        public bool RequestedCancel { get; set; } = false;
        public DateTime? RequestedCancelAt { get; set; } = null;
        public string? Location { get; set; } = null;
        public int EventServiceCount { get; set; } = 0;
        public required string ClientId { get; set; }
        public string? OrganizerId { get; set; } = null;
        public int EventTypeId { get; set; }

        [ForeignKey("ClientId")]
        [JsonIgnore]
        public virtual User Client { get; set; }

        [ForeignKey("OrganizerId")]
        public virtual User? Organizer { get; set; }

        [ForeignKey("EventTypeId")]
        public virtual EventType EventType { get; set; }

    }
}