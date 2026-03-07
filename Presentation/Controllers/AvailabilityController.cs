using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServiceAbstraction;
using Shared;
using Shared.Dtos.Availability;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AvailabilityController(IAvailabilityService _availabilityService) : ControllerBase
    {
        [Authorize(Roles = "Provider")]
        [HttpPost]
        public async Task<ActionResult<ResponseResult<AvailabilityResponseDto>>> CreateAvailabilitySlot([FromBody] CreateAvailabilityDto createAvailabilityDto)
        {
            var result = await _availabilityService.CreateAvailabilitySlotAsync(createAvailabilityDto);
            return StatusCode(result.StatusCode, result);
        }

    }
}
