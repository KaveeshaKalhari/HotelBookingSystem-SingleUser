using System.Xml.Serialization;
using Microsoft.EntityFrameworkCore;
using HotelBookingSystem.Models;

namespace HotelBookingSystem.Services
{
    public class ReportService
    {
        private readonly HotelDbContext _context;

        public ReportService(HotelDbContext context)
        {
            _context = context;
        }

        //----------------SQL DB Operations----------------
        
        // Get weekly report
        public async Task<List<Booking>> GetWeeklyReport()
        {
            var startOfWeek = DateTime.Today.AddDays(-(int)DateTime.Today.DayOfWeek);
            return await _context.Bookings
                .Where(b => b.CheckIn >= startOfWeek)
                .ToListAsync();
        }
        
        //-------------------XML Operations-------------------
        
        // Export weekly report to XML
        public async Task ExportWeeklyReportToXml(string filePath)
        {
            var weeklyBookings = await GetWeeklyReport();
            var serializer = new XmlSerializer(typeof(List<Booking>));
            using var writer = new StreamWriter(filePath);
            serializer.Serialize(writer, weeklyBookings);
        }
    }
}