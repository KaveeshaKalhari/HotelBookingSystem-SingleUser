using System.Xml.Serialization;
using Microsoft.EntityFrameworkCore;

namespace HotelBookingSystem.Services
{
    public class ForecastService
    {
        private readonly HotelDbContext _context;

        public ForecastService(HotelDbContext context)
        {
            _context = context;
        }

        //----------------SQL DB Operations----------------
        
        // Get forecast for the next week based on booking data
        public async Task<ForecastResult> GetForecast()
        {
            var today = DateTime.Today;
            var nextWeek = today.AddDays(7);

            var upcomingBookings = await _context.Bookings
                .Where(b => b.CheckIn < nextWeek && b.CheckOut > today)
                .ToListAsync();

            int bookingCount = upcomingBookings.Count;
            string availability;
            string pricing;

            if (bookingCount >= 10)
            {
                availability = "Limited room availability. Book early!";
                pricing = "High demand expected. Surge pricing may apply.";
            }
            else if (bookingCount >= 5)
            {
                availability = "Moderate availability for the next week.";
                pricing = "Regular pricing expected.";
            }
            else
            {
                availability = "High room availability. Good time to book.";
                pricing = "Low demand. Promotional discounts may be available.";
            }

            return new ForecastResult
            {
                BookingCount = bookingCount,
                Availability = availability,
                Pricing = pricing
            };
        }
        
        //----------------XML Operations----------------
        
        // Export forecast to XML
        public async Task ExportForecastToXml(string filePath)
        {
            var forecast = await GetForecast();
            var serializer = new XmlSerializer(typeof(ForecastResult));
            using var writer = new StreamWriter(filePath);
            serializer.Serialize(writer, forecast);
        }
    }

    public class ForecastResult
    {
        public int BookingCount { get; set; }
        public string Availability { get; set; } = string.Empty;
        public string Pricing { get; set; } = string.Empty;
    }
}