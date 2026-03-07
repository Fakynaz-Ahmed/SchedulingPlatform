using Domain.Contracts;
using Domain.Entities;
using Microsoft.AspNetCore.Http;
using ServiceAbstraction;
using Shared;
using Shared.Dtos.Availability;


namespace Service.Services
{
    public class AvailabilityService(IUnitOfWork _unitOfWork , ICurrentUserService _currentUserService) : IAvailabilityService
    {
        public async Task<ResponseResult<AvailabilityResponseDto>> CreateAvailabilitySlotAsync(CreateAvailabilityDto createAvailabilityDto)
        {
            int providerId =_currentUserService.GetCurrentUserId();
            if (createAvailabilityDto == null) 
                return ResponseResult<AvailabilityResponseDto>.FailResponse("Invalid availability data", statusCode: StatusCodes.Status400BadRequest);
            if (createAvailabilityDto.StartTime >= createAvailabilityDto.EndTime)
                return ResponseResult<AvailabilityResponseDto>.FailResponse("Start time must be before end time", statusCode: StatusCodes.Status400BadRequest);
            if (createAvailabilityDto.StartTime < DateTime.UtcNow)
                return ResponseResult<AvailabilityResponseDto>.FailResponse("Start time cannot be in the past", statusCode: StatusCodes.Status400BadRequest);
            if (await _unitOfWork._availabilityRepository.IsExist(a =>
                (a.ProviderId == providerId&&createAvailabilityDto.StartTime < a.EndTime && createAvailabilityDto.EndTime > a.StartTime)))
            {
                return ResponseResult<AvailabilityResponseDto>.FailResponse("The specified time slot overlaps with an existing availability", statusCode: StatusCodes.Status409Conflict);
            }

            var availability = new AvailabilitySlot
            {
                ProviderId = providerId,
                StartTime = createAvailabilityDto.StartTime,
                EndTime = createAvailabilityDto.EndTime
            };
            await _unitOfWork._availabilityRepository.AddAsync(availability);
            await _unitOfWork.SaveChangesAsync();
            var availabilityResponseDto = new AvailabilityResponseDto
            {
                Id = availability.Id,
                ProviderId = availability.ProviderId,
                StartTime = availability.StartTime,
                EndTime = availability.EndTime
            };
            return ResponseResult<AvailabilityResponseDto>.SuccessResponse(availabilityResponseDto,"Availability slot created successfully");
        }
    }
}
