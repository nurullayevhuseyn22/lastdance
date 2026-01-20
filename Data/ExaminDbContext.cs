using Examin.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Examin.Data
{
    public class ExaminDbContext : IdentityDbContext<AppUser>
    {
        public ExaminDbContext(DbContextOptions options) : base(options)
        {
        }

       public DbSet<Product> products { get; set; }
    }
}
