using System.ComponentModel.DataAnnotations;

namespace HotelBookingSystem.Models
{
    // Represents a hotel booking
    public class Booking
    {
        public int Id { get; set; }
        
        [Required(ErrorMessage = "Check-in date is required.")]
        public DateTime CheckIn { get; set; }
        
        [Required(ErrorMessage = "Check-out date is required.")]
        public DateTime CheckOut { get; set; }
        
        [Required(ErrorMessage = "Room type is required.")]
        public string RoomType { get; set; } = string.Empty;
        
        public string SpecialRequest { get; set; }
        public bool IsRecurring { get; set; }
    }
}