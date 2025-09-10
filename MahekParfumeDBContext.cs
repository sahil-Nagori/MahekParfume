using MahekParfumeAPI.Entities;
using MahekParfumeAPI.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace MahekParfumeAPI
{
    public class MahekParfumeDBContext : IdentityDbContext<ApplicationUser>
    {
        public MahekParfumeDBContext(DbContextOptions<MahekParfumeDBContext> options) : base(options) { }

        public DbSet<CustomerAddress> CustomerAddresses { get; set; }
    }
}
