using Microsoft.EntityFrameworkCore;

namespace Ado_SP.Context
{
    public class MyDbContext : DbContext
    {
        public MyDbContext(DbContextOptions options) : base(options)
        {
        }

    }
}
