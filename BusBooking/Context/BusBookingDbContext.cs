using BusBooking.Models;
using Microsoft.EntityFrameworkCore;

namespace BusBooking.Context
{
    public class BusBookingDbContext : DbContext
    {
        public BusBookingDbContext(DbContextOptions options) : base(options)
        {  
        }

        public DbSet<Booking> Booking { get; set; }



    }
}
