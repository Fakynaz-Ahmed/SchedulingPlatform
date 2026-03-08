

namespace Shared.Dtos.Booking
{
    public class BookingResponseDto
    {
        public int Id { get; set; }  
        public int CustomerId { get; set; }
        public string ServiceName { get; set; } = string.Empty;
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public string Status { get; set; } = string.Empty;  
    }
}
