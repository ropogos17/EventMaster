using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace EventMaster.Data
{
    public class EventMasterDbContext : IdentityDbContext<IdentityUser>
    {
        public EventMasterDbContext(DbContextOptions options) : base(options)
        {
        }
    }
}
