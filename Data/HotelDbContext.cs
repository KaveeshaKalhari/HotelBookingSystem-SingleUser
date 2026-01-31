using Microsoft.EntityFrameworkCore;
using HotelBookingSystem.Models;

// Represents the database context for hotel bookings
public class HotelDbContext : DbContext
{
    public DbSet<Booking> Bookings { get; set; }

    public HotelDbContext(DbContextOptions<HotelDbContext> options) : base(options) {}
}