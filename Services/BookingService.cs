using System.Xml.Serialization;
using HotelBookingSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace HotelBookingSystem.Services
{
    public class BookingService
    {
        private readonly HotelDbContext _context;

        public BookingService(HotelDbContext context)
        {
            _context = context;
        }
        // ---------------- SQL DB Operations ----------------
        public async Task<List<Booking>> GetAllBookings()
        {
            return await _context.Bookings.ToListAsync();
        }
        
        public async Task<Booking?> GetBookingById(int id)
        {
            return await _context.Bookings.FindAsync(id);
        }
        
        public async Task AddBooking(Booking booking)
        {
            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateBooking(Booking booking)
        {
            _context.Entry(booking).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteBooking(int id)
        {
            var booking = await _context.Bookings.FindAsync(id);
            if (booking != null)
            {
                _context.Bookings.Remove(booking);
                await _context.SaveChangesAsync();
            }
        }
        
        // ---------------- XML Operations ----------------

        // Export all bookings to XML
        public async Task SaveBookingsToXml(string filePath)
        {
            var bookings = await GetAllBookings();
            var serializer = new XmlSerializer(typeof(List<Booking>));
            using var writer = new StreamWriter(filePath);
            serializer.Serialize(writer, bookings);
        }

        // Import bookings from XML and add them to the database
        public async Task LoadBookingsFromXml(string filePath)
        {
            if (!File.Exists(filePath)) return;

            var serializer = new XmlSerializer(typeof(List<Booking>));
            using var reader = new StreamReader(filePath);
            var bookings = (List<Booking>?)serializer.Deserialize(reader);

            if (bookings != null && bookings.Count > 0)
            {
                _context.Bookings.AddRange(bookings);
                await _context.SaveChangesAsync();
            }
        }
    }
}