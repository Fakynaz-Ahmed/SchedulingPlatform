using Microsoft.AspNetCore.Mvc;
using ServiceAbstraction;
using Shared;
using Shared.Dtos.Authentication;

namespace Presentation.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]
    public class AuthenticationController(IAuthenticationService _authenticationService): ControllerBase
    {
        [HttpPost("Login")] 
        public async Task<ActionResult<ResponseResult<UserToReturnDto>>> Login(LoginDto loginDto)
        {
            var result = await _authenticationService.LoginAsync(loginDto);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("Register")] 
        public async Task<ActionResult<UserToReturnDto>> Register(RegisterDto registerDto)
        {
            var result = await _authenticationService.RegisterAsync(registerDto);
            return StatusCode(result.StatusCode, result);
        }
    }
}
