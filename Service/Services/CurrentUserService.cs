using Microsoft.AspNetCore.Http;
using ServiceAbstraction;




namespace Service.Services
{
    public class CurrentUserService(IHttpContextAccessor _httpContextAccessor) : ICurrentUserService
    {
        public int GetCurrentUserId()
        {
            var user = _httpContextAccessor.HttpContext?.User;
            var userIdClaim = user?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)
                                                                     ?? user?.FindFirst("sub")
                                                                     ?? user?.FindFirst("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier")  ;        
            if (!(userIdClaim != null && int.TryParse(userIdClaim.Value, out int userId)))
                   throw new Exception("User ID not found");
            return userId;
        }
    }
}
