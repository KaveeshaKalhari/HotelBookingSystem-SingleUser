using HotelBookingSystem.Services;
using Microsoft.AspNetCore.Mvc;

namespace HotelBookingSystem.Controllers
{
    public class ForecastController : Controller
    {
        private readonly ForecastService _forecastService;

        public ForecastController(ForecastService forecastService)
        {
            _forecastService = forecastService;
        }
        
        //----------------Forecasting Functionality----------------
        
        public async Task<IActionResult> Index()
        {
            var forecast = await _forecastService.GetForecast();
            ViewData["BookingCount"] = forecast.BookingCount;
            ViewData["Availability"] = forecast.Availability;
            ViewData["Pricing"] = forecast.Pricing;
            return View();
        }
        
        //----------------XML Export Functionality----------------
        
        // Export forecast to XML
        public async Task<IActionResult> ExportForecastXml()
        {
            string filePath = Path.Combine(Environment.CurrentDirectory, "forecast.xml");
            await _forecastService.ExportForecastToXml(filePath);

            var fileBytes = await System.IO.File.ReadAllBytesAsync(filePath);
            return File(fileBytes, "application/xml", "forecast.xml");
        }
    }
}