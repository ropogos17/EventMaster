using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EventMaster.Models
{
    public class TwoFA
    {
        [Key]
        public int Id { get; set; }
        public bool MobileApp { get; set; }
        public bool SmsAuth { get; set; }
        public bool Authenticator { get; set; }

        public int UserId { get; set; }
        [ForeignKey("UserId")]
        public virtual User User { get; set; }
    }
}