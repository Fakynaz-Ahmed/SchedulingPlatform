using Shared;
using Shared.Dtos.Availability;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceAbstraction
{
    public interface IAvailabilityService
    {
        Task<ResponseResult<AvailabilityResponseDto>> CreateAvailabilitySlotAsync(CreateAvailabilityDto createAvailabilityDto);
    }
}
