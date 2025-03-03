using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace EventMaster.Models
{
    public class TwoFA
    {
        [Key]
        public int Id { get; set; }
        public bool MobileApp { get; set; } = false;
        public bool SmsAuth { get; set; } = false;
        public bool Authenticator { get; set; } = false;

        public string UserId { get; set; }
        [ForeignKey("UserId")]
        [JsonIgnore]
        public virtual User User { get; set; }
    }
}