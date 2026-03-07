using Shared;
using Shared.Dtos.Booking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceAbstraction
{
    public interface IBookingService
    {
        Task<ResponseResult<BookingResponseDto>> CreateBooking(CreateBookingDto createBookingDto);
        Task<ResponseResult<List<BookingResponseDto>>> GetUserBookings();
        Task<ResponseResult<string>> CancelBookingAsync(int bookingId);
    }
}
