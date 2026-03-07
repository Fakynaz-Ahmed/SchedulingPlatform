using Microsoft.AspNetCore.Http;
using ServiceAbstraction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Services
{
    public class CurrentUserService(IHttpContextAccessor _httpContextAccessor) : ICurrentUserService
    {
        public int GetCurrentUserId()
        {
            var userIdClaim = _httpContextAccessor.HttpContext?.User?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);        
            if (!(userIdClaim != null && int.TryParse(userIdClaim.Value, out int userId)))
                   throw new Exception("User ID not found.");
            return userId;
        }
    }
}
