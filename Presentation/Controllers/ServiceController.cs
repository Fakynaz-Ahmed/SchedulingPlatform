using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServiceAbstraction;
using Shared;
using Shared.Dtos.ServiceModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ServiceController(IServiceModule _serviceModular) : ControllerBase
    {
        [Authorize(Roles = "Provider")]
        [HttpPost]
        public async Task<ActionResult<ResponseResult<ServiceResponseDto>>> CreateService([FromBody] CreateServiceDto createServiceDto)
        {
            var result = await _serviceModular.CreateServiceAsync(createServiceDto);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet]
        public async Task<ActionResult<ResponseResult<List<ServiceResponseDto>>>> GetServices([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10, [FromQuery] string nameToSearch = "")
        {
            var result = await _serviceModular.GetServices(pageNumber, pageSize, nameToSearch);
            return StatusCode(result.StatusCode, result);
        }

    }
}
