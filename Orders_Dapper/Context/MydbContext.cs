using Dapper_1.Model;
using Microsoft.EntityFrameworkCore;

namespace Dapper_1.Context
{
    public class MydbContext : DbContext
    {
        public MydbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Order_Model>Orders { get; set; }
    }
}
