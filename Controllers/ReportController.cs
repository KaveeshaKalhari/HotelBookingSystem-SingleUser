using Microsoft.AspNetCore.Mvc;
using HotelBookingSystem.Services;

namespace HotelBookingSystem.Controllers
{
    public class ReportController : Controller
    {
        private readonly ReportService _reportService;

        public ReportController(ReportService reportService)
        {
            _reportService = reportService;
        }

        //-------------------Report Generation Functionality-------------------
        
        public async Task<IActionResult> Weekly()
        {
            var weeklyBookings = await _reportService.GetWeeklyReport();
            return View(weeklyBookings);
        }
        
        //------------------XML Export Functionality------------------
        
        // Export weekly report to XML
        public async Task<IActionResult> ExportWeeklyXml()
        {
            string filePath = Path.Combine(Environment.CurrentDirectory, "weekly_report.xml");
            await _reportService.ExportWeeklyReportToXml(filePath);

            var fileBytes = await System.IO.File.ReadAllBytesAsync(filePath);
            return File(fileBytes, "application/xml", "weekly_report.xml");
        }
    }
}