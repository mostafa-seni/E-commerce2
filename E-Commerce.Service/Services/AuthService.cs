using E_Commerce.Domain.Entities.Auth;
using E_Commerce.Shared.common;
using E_Commerce.Shared.DataTranferObject.AuthDtos;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Service.Services
{
    public class AuthService(UserManager<ApplicationUser> userManager ,ITokenService tokenService) : IAuthService
    {
        public async Task<bool> CkeckEmailAsync(string email) 
            => await userManager.FindByEmailAsync(email) != null;

        public async Task<Result<UserResponse>> LoginAsync(LoginRequest loginRequest)
        {
            var user = await userManager.FindByEmailAsync(loginRequest.Email);
            if (user == null) 
                return Error.Unauthorized(description:"Invalid Password orEmail Address");
            var Password = await userManager.CheckPasswordAsync(user,loginRequest.Password);
            if(!Password)
                return Error.Unauthorized(description: "Invalid Password or eamil Address");
            var roles = await userManager.GetRolesAsync(user);

            var token = tokenService.GetToken(user, roles);
            return new UserResponse(user.Email!,user.DisplayName!,token);

        }

        public async Task<Result<UserResponse>> RegisterAsync(RegisterRequest registerRequest)
        {
            var user = new ApplicationUser
            {
                Email = registerRequest.Email,
                DisplayName = registerRequest.DisplayName,
                UserName = registerRequest.UserName,
                PhoneNumber = registerRequest.PhoneNumber,
            };
            var result = await userManager.CreateAsync(user, registerRequest.Password);
            if(result.Succeeded)
                return result.Errors.Select(e => Error.Validation(e.Code, e.Description))
                .ToList();

            var token = tokenService.GetToken(user, []);
            return new UserResponse(user.Email!, user.DisplayName!, token);
            
        }
    }
}
