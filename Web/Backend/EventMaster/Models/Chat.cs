using MailKit;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace EventMaster.Models
{
    /// <summary>
    /// Represents a chat between a client and an organizer.
    /// </summary>
    public class Chat
    {
        [Key]
        public int Id { get; set; }
        public bool IsSupport { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public string? ClientId { get; set; }
        [JsonIgnore]
        [ForeignKey("ClientId")]
        public virtual User? Client { get; set; }

        public int? OrganizerId { get; set; }
        [ForeignKey("OrganizerId")]
        public virtual Organizer? Organizer { get; set; }

        [JsonIgnore]
        public virtual ICollection<Message> Messages { get; set; }
    }

}
