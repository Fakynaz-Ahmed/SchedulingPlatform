using Shared;
using Shared.Dtos.Authentication;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceAbstraction
{
    public interface IAuthenticationService
    {
        Task<ResponseResult<string>> RegisterAsync(RegisterDto registerDto);
        Task<ResponseResult<UserToReturnDto>> LoginAsync(LoginDto loginDto);
    }
}
