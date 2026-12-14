using ECom.Models;
using Microsoft.EntityFrameworkCore;

namespace ECom.context
{
    public class EComDbContext : DbContext

    {
        public EComDbContext(DbContextOptions options) : base(options)
        {
        }

       public DbSet<Register> Register { get; set; }
        

    }
}
