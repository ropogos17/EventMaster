using EventMaster.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace EventMaster.Data
{
    public class EventMasterDbContext : IdentityDbContext<User>
    {
        public EventMasterDbContext(DbContextOptions options) : base(options)
        {
        }

    }
}
