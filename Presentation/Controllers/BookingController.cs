using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServiceAbstraction;
using Shared;
using Shared.Dtos.Booking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class BookingController(IBookingService _bookingService) : ControllerBase
    {
        [HttpPost]
        public async Task<ActionResult<ResponseResult<BookingResponseDto>>> CreateBooking([FromBody] CreateBookingDto _createBookingDto)
        {
            var result = await _bookingService.CreateBooking(_createBookingDto);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet]
        public async Task<ActionResult<ResponseResult<List<BookingResponseDto>>>> GetUserBookings()
        {
            var result = await _bookingService.GetUserBookings();
            return StatusCode(result.StatusCode, result);
        }

        [HttpPut("{bookingId}/cancel")]
        public async Task<ActionResult<ResponseResult<string>>> CancelBooking(int bookingId)
        {
            var result = await _bookingService.CancelBookingAsync(bookingId);
            return StatusCode(result.StatusCode, result);
        }
    }
}
