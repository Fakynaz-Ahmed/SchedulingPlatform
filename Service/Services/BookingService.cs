using Domain.Contracts;
using Domain.Enums;
using Microsoft.AspNetCore.Http;
using ServiceAbstraction;
using Shared;
using Shared.Dtos.Booking;

namespace Service.Services
{
    public class BookingService(ICurrentUserService _currentUserService, IUnitOfWork _unitOfWork) : IBookingService
    {
        public async Task<ResponseResult<BookingResponseDto>> CreateBooking(CreateBookingDto createBookingDto)
        {
            await _unitOfWork.BeginTransactionAsync();
            try
            {
                var currentUserId = _currentUserService.GetCurrentUserId();
                var service = await _unitOfWork._serviceRepository.GetByIdAsync(createBookingDto.ServiceId);
                if (service == null)
                    return ResponseResult<BookingResponseDto>.FailResponse("Service not found", statusCode: StatusCodes.Status404NotFound);
                if (service.ProviderId == currentUserId)
                    return ResponseResult<BookingResponseDto>.FailResponse("You cannot book your own service", statusCode: StatusCodes.Status400BadRequest);
                var startTime = createBookingDto.StartTime.ToUniversalTime();
                if (startTime < DateTime.UtcNow)
                    return ResponseResult<BookingResponseDto>.FailResponse("Start time must be in the future", statusCode: StatusCodes.Status400BadRequest);
                var endTime = startTime.AddMinutes(service.DurationMinutes);
                var slot = await _unitOfWork._availabilityRepository.GetAvailableSlotAsync(service.ProviderId, startTime, endTime);
                if (slot == null)
                    return ResponseResult<BookingResponseDto>.FailResponse("The selected time slot is not available", statusCode: StatusCodes.Status400BadRequest);
                bool BookingOverlap = await _unitOfWork._bookingRepository.GetOverlappingBookingAsync(service.Id, startTime, endTime);
                if (BookingOverlap)
                    return ResponseResult<BookingResponseDto>.FailResponse("The selected time slot is already booked", statusCode: StatusCodes.Status409Conflict);

                var booking = new Domain.Entities.Booking
                {
                    CustomerId = currentUserId,
                    ServiceId = createBookingDto.ServiceId,
                    StartTime = startTime,
                    EndTime = endTime,
                    Status = BookingStatus.Confirmed,
                    CreatedAt = DateTime.UtcNow
                };
                await _unitOfWork._bookingRepository.AddAsync(booking);
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();
                var bookingResponseDto = new BookingResponseDto
                {
                    Id = booking.Id,
                    StartTime = booking.StartTime,
                    EndTime = booking.EndTime,
                    Status = booking.Status.ToString(),
                };
                return ResponseResult<BookingResponseDto>.SuccessResponse(bookingResponseDto, "Booking created successfully");
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                return ResponseResult<BookingResponseDto>.FailResponse("An error occurred while creating the booking", errors: new List<string> { ex.Message }, statusCode: StatusCodes.Status500InternalServerError);
            }
        }

        public async Task<ResponseResult<List<BookingResponseDto>>> GetUserBookings()
        {
            var userId = _currentUserService.GetCurrentUserId();
            var user = await _unitOfWork._userRepository.GetByIdAsync(userId);
            if (user == null)
                return ResponseResult<List<BookingResponseDto>>.FailResponse("User not found" , statusCode: StatusCodes.Status404NotFound);
            var bookingResponseDtos = new List<BookingResponseDto>();
            if (user.Role.ToString() == "Provider")
            {
                var Services = await _unitOfWork._serviceRepository.GetAllByProviderIdAsync(userId);
                if (Services == null || Services.Count == 0)
                    return ResponseResult<List<BookingResponseDto>>.SuccessResponse(new List<BookingResponseDto>(), "No bookings found for your services", statusCode: StatusCodes.Status404NotFound);
                bookingResponseDtos = Services.SelectMany(s => s.Bookings.Select(b => new BookingResponseDto
                {
                    Id = b.Id,
                    ServiceName = s.Name,
                    StartTime = b.StartTime,
                    EndTime = b.EndTime,
                    Status = b.Status.ToString(),
                })).ToList();
            }
            else
            {
                var bookings = _unitOfWork._bookingRepository.GetAllByCustomerIdAsync(userId).ToList();
                if (bookings == null || bookings.Count == 0)
                    return ResponseResult<List<BookingResponseDto>>.SuccessResponse(new List<BookingResponseDto>(), "No bookings found for you");
                bookingResponseDtos = bookings.Select(b => new BookingResponseDto
                {
                    Id = b.Id,
                    CustomerId = b.CustomerId,
                    ServiceName = b.Service.Name,
                    StartTime = b.StartTime,
                    EndTime = b.EndTime,
                    Status = b.Status.ToString(),
                }).ToList();
            }
            return ResponseResult<List<BookingResponseDto>>.SuccessResponse(bookingResponseDtos, "Bookings retrieved successfully");
        }


        public async Task<ResponseResult<string>> CancelBookingAsync(int bookingId)
        {
            var userId = _currentUserService.GetCurrentUserId();
            var booking = await _unitOfWork._bookingRepository.GetByIdAsync(bookingId);
            if (booking == null)
                return ResponseResult<string>.FailResponse("Booking not found" , statusCode: StatusCodes.Status404NotFound);
            if (booking.CustomerId != userId)
                return ResponseResult<string>.FailResponse("You can not cancel", statusCode: StatusCodes.Status400BadRequest);
            if (booking.Status == BookingStatus.Cancelled)
                return ResponseResult<string>.FailResponse("Booking is already cancelled" , statusCode: StatusCodes.Status400BadRequest);
            if (booking.StartTime - DateTime.Now < TimeSpan.FromHours(1))
                return ResponseResult<string>.FailResponse("Cannot cancel a booking that has already started" , statusCode: StatusCodes.Status400BadRequest);

            booking.Status = BookingStatus.Cancelled;
            await _unitOfWork._bookingRepository.UpdateAsync(booking);
            await _unitOfWork.SaveChangesAsync();
            return ResponseResult<string>.SuccessResponse("Booking cancelled successfully");
        }

    }
}
