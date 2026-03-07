using Shared;
using Shared.Dtos.ServiceModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceAbstraction
{
    public interface IServiceModule
    {
        Task<ResponseResult<string>> CreateServiceAsync(CreateServiceDto createServiceDto);
        Task<ResponseResult<List<ServiceResponseDto>>> GetServices(int pageNumber, int pageSize, string nameToSearch);
    }
}
