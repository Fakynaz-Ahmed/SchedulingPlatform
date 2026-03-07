using Domain.Contracts;
using Domain.Entities;
using Domain.Enums;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using ServiceAbstraction;
using Shared;
using Shared.Dtos.Authentication;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Service.Services
{
    public class AuthenticationService(IUnitOfWork _unitOfWork , IConfiguration configuration) : IAuthenticationService
    {

        #region Register
        public async Task<ResponseResult<string>> RegisterAsync(RegisterDto registerDto)
        {
            var emailIsExist = await _unitOfWork._userRepository.IsEmailExist(registerDto.Email);
            if (emailIsExist)
                return ResponseResult<string>.FailResponse("Email already exists" , statusCode: StatusCodes.Status400BadRequest);
            UserRole role = Enum.TryParse(registerDto.Role.ToString(), out UserRole userRole) ? userRole : UserRole.Customer;
            var passwordHashed = await GeneratePasswordHashAsync(registerDto.Password);
            var user = new User
            {
                Email = registerDto.Email,
                PasswordHash = passwordHashed,
                FullName = registerDto.FullName,
                Role = role,
                CreatedAt = DateTime.UtcNow,
            };
            await _unitOfWork._userRepository.AddAsync(user);
            await _unitOfWork.SaveChangesAsync();
            return ResponseResult<string>.SuccessResponse("User registered successfully");
        }

        public async Task<string> GeneratePasswordHashAsync(string realPassword)
        {
            return await Task.Run(() => BCrypt.Net.BCrypt.HashPassword(realPassword));
        }
        #endregion

        #region Login
        public async Task<ResponseResult<UserToReturnDto>> LoginAsync(LoginDto loginDto)
        {
            var user = await _unitOfWork._userRepository.GetByCriteriaAsync(u => u.Email == loginDto.Email);
            if (user == null || !BCrypt.Net.BCrypt.Verify(loginDto.Password, user.PasswordHash))
                return ResponseResult<UserToReturnDto>.FailResponse("Invalid email or password" , statusCode: StatusCodes.Status400BadRequest);
            var jwtToken = GenerateJwtToken(user);
            var userToReturn = new UserToReturnDto
            {
                Email = user.Email,
                DisplayName = user.FullName,
                Token = new JwtSecurityTokenHandler().WriteToken(jwtToken)
            };
            return ResponseResult<UserToReturnDto>.SuccessResponse(userToReturn, "User logged in successfully");
        }

        private JwtSecurityToken GenerateJwtToken(User user)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Role , Enum.GetName(typeof(UserRole), user.Role) ?? "Customer"),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(JwtRegisteredClaimNames.Aud, configuration["JWT:Audience"]),
                new Claim(JwtRegisteredClaimNames.Iss, configuration["JWT:Issuer"]),
            };
            var keyInByte = Encoding.ASCII.GetBytes(configuration["JWT:Key"]);
            SymmetricSecurityKey key = new SymmetricSecurityKey(keyInByte);
            SigningCredentials signingCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var jwt = new JwtSecurityToken(
                claims: claims,
                signingCredentials: signingCredentials,
                notBefore: DateTime.UtcNow,
                expires: DateTime.UtcNow.AddMinutes(int.Parse(configuration["JWT:ExpirationInMinutes"]))
            );

            return jwt;
        } 
        #endregion
    }
}
