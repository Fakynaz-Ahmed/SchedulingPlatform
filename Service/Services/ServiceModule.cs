using Domain.Contracts;
using Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Caching.Memory;
using ServiceAbstraction;
using Shared;
using Shared.Dtos.ServiceModule;
using System;


namespace Service.Services
{
    public class ServiceModule(IUnitOfWork _unitOfWork , ICurrentUserService _currentUserService , IMemoryCache _memoryCache) : IServiceModule
    {
        public async Task<ResponseResult<string>> CreateServiceAsync(CreateServiceDto createServiceDto)
        {
            if (string.IsNullOrEmpty(createServiceDto.Name))
                return ResponseResult<string>.FailResponse("Service name is required" , statusCode: StatusCodes.Status400BadRequest);

            if (createServiceDto.DurationMinutes <= 0)
                return ResponseResult<string>.FailResponse("Duration must be greater than zero", statusCode: StatusCodes.Status400BadRequest);

            if (createServiceDto.Price < 0)
                return ResponseResult<string>.FailResponse("Price cannot be negative" , statusCode: StatusCodes.Status400BadRequest);
            var providerId = _currentUserService.GetCurrentUserId();
            if(providerId <= 0)
                return ResponseResult<string>.FailResponse("User must be authenticated" , statusCode: StatusCodes.Status401Unauthorized);
            var service = new Domain.Entities.Service
            {
                Name = createServiceDto.Name,
                Description = createServiceDto.Description,
                DurationMinutes = createServiceDto.DurationMinutes,
                Price = createServiceDto.Price,
                ProviderId = providerId
            };
            await _unitOfWork._serviceRepository.AddAsync(service);
            var rowsAffected = await _unitOfWork.SaveChangesAsync();
            if(rowsAffected <= 0)
                return ResponseResult<string>.FailResponse("Failed to create service" , statusCode: StatusCodes.Status500InternalServerError);
            _memoryCache.Remove("servicesList");
            return ResponseResult<string>.SuccessResponse(service.Id.ToString(), "Service created successfully");
        }

        public async Task<ResponseResult<List<ServiceResponseDto>>> GetServices(int pageNumber, int pageSize, string nameToSearch)
        {
            if (pageNumber <= 0)
                return ResponseResult<List<ServiceResponseDto>>.FailResponse("Page number must be greater than zero" , statusCode: StatusCodes.Status400BadRequest);
            if (pageSize <= 0)
                return ResponseResult<List<ServiceResponseDto>>.FailResponse("Page size must be greater than zero" , statusCode: StatusCodes.Status400BadRequest);

            string cacheKey = $"servicesList_Page{pageNumber}_Size{pageSize}_Search{nameToSearch ?? ""}";
            if (!_memoryCache.TryGetValue(cacheKey, out IEnumerable<Domain.Entities.Service> services))
            {
                services = await _unitOfWork._serviceRepository.GetAllAsync(pageNumber, pageSize, nameToSearch);
                if (services == null)
                    return ResponseResult<List<ServiceResponseDto>>.SuccessResponse([], "No services yet");
                var cacheEntryOptions = new MemoryCacheEntryOptions()
                                        .SetSlidingExpiration(TimeSpan.FromMinutes(5));
                _memoryCache.Set(cacheKey, services, cacheEntryOptions);
            }

            var serviceDtos = services.Select(s => new ServiceResponseDto
            {
                Id = s.Id,
                Name = s.Name,
                Description = s.Description,
                DurationMinutes = s.DurationMinutes,
                Price = s.Price
            }).ToList();
            return ResponseResult<List<ServiceResponseDto>>.SuccessResponse(serviceDtos, "Services retrieved successfully");
        }

    
    }
}
