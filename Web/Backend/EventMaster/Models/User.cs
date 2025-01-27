using Microsoft.AspNetCore.Identity;

namespace EventMaster.Models
{
    public class User : IdentityUser
    {
        string PhoneNumber { get; set; }

    }
}
