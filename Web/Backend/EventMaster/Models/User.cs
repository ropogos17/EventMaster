using Microsoft.AspNetCore.Identity;

namespace EventMaster.Models
{
    public class User : IdentityUser
    {
        public string Id { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }

    }
}
