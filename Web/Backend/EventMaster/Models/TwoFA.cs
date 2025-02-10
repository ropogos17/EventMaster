using System.ComponentModel.DataAnnotations;

namespace EventMaster.Models
{
    public class TwoFA
    {
        [Key]
        public int Id { get; set; }
        public bool MobileApp { get; set; }
        public bool SmsAuth { get; set; }
        public bool Authenticator { get; set; }
    }
}