using Microsoft.AspNetCore.Identity;

namespace EventMaster.Models
{
    public class UserRole : IdentityRole
    {
        public UserRole() : base() { }

        public UserRole(string roleName) : base(roleName) { }
    }
}
