using Microsoft.AspNetCore.Mvc;
using HotelBookingSystem.Models;
using HotelBookingSystem.Services;

namespace HotelBookingSystem.Controllers
{
    public class BookingController : Controller
    {
        private readonly BookingService _bookingService;

        public BookingController(BookingService bookingService)
        {
            _bookingService = bookingService;
        }
        
        //------------------------- SQL DB Operations ----------------

        public async Task<IActionResult> Index()
        {
            var bookings = await _bookingService.GetAllBookings();
            return View(bookings);
        }

        public IActionResult Create() => View();

        [HttpPost]
        public async Task<IActionResult> Create(Booking booking)
        {
            if (!ModelState.IsValid) return View(booking);
            
            await _bookingService.AddBooking(booking);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var booking = await _bookingService.GetBookingById(id);
            if (booking == null) return NotFound();
            return View(booking);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Booking booking)
        {
            if (!ModelState.IsValid) return View(booking);
            
            await _bookingService.UpdateBooking(booking);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            await _bookingService.DeleteBooking(id);
            return RedirectToAction(nameof(Index));
        }
        
        //------------------------- XML Export/Import Operations ----------------
        // Export bookings to XML
        public async Task<IActionResult> ExportXml()
        {
            string filePath = Path.Combine(Environment.CurrentDirectory, "bookings.xml");
            await _bookingService.SaveBookingsToXml(filePath);

            var fileBytes = await System.IO.File.ReadAllBytesAsync(filePath);
            return File(fileBytes, "application/xml", "bookings.xml");
        }

        // Import bookings from XML
        [HttpPost]
        public async Task<IActionResult> ImportXml()
        {
            var file = Request.Form.Files.FirstOrDefault();
            if (file != null && file.Length > 0)
            {
                string tempFile = Path.GetTempFileName();
                using (var stream = System.IO.File.Create(tempFile))
                {
                    await file.CopyToAsync(stream);
                }

                await _bookingService.LoadBookingsFromXml(tempFile);
            }

            return RedirectToAction(nameof(Index));
        }
    }
}