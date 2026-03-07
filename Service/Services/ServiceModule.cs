using Domain.Contracts;
using Domain.Entities;
using ServiceAbstraction;
using Shared;
using Shared.Dtos.ServiceModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Services
{
    public class ServiceModule(IUnitOfWork _unitOfWork) : IServiceModule
    {
        public async Task<ResponseResult<string>> CreateServiceAsync(CreateServiceDto createServiceDto)
        {
            if (string.IsNullOrEmpty(createServiceDto.Name))
                return ResponseResult<string>.FailResponse("Service name is required");

            if (createServiceDto.DurationMinutes <= 0)
                return ResponseResult<string>.FailResponse("Duration must be greater than zero");

            if (createServiceDto.Price < 0)
                return ResponseResult<string>.FailResponse("Price cannot be negative");

            var service = new Domain.Entities.Service
            {
                Name = createServiceDto.Name,
                Description = createServiceDto.Description,
                DurationMinutes = createServiceDto.DurationMinutes,
                Price = createServiceDto.Price
            };
            await _unitOfWork._serviceRepository.AddAsync(service);
            await _unitOfWork.SaveChangesAsync();
            return ResponseResult<string>.SuccessResponse(service.Id.ToString(), "Service created successfully");
        }

        public async Task<ResponseResult<List<ServiceResponseDto>>> GetServices(int pageNumber, int pageSize, string nameToSearch)
        {
            if (pageNumber <= 0)
                return ResponseResult<List<ServiceResponseDto>>.FailResponse("Page number must be greater than zero");
            if (pageSize <= 0)
                return ResponseResult<List<ServiceResponseDto>>.FailResponse("Page size must be greater than zero");
            var services = await _unitOfWork._serviceRepository.GetAllAsync(pageNumber, pageSize, nameToSearch);
            if (services == null)
                return ResponseResult<List<ServiceResponseDto>>.SuccessResponse([], "Services retrieved successfully");

            var serviceDtos = services.Select(s => new ServiceResponseDto
            {
                Name = s.Name,
                Description = s.Description,
                DurationMinutes = s.DurationMinutes,
                Price = s.Price
            }).ToList();
            return ResponseResult<List<ServiceResponseDto>>.SuccessResponse(serviceDtos, "Services retrieved successfully");
        }

    
    }
}
