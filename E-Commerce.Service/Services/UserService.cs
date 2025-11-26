using E_Commerce.Domain.Entities.Auth;
using E_Commerce.Shared.common;
using E_Commerce.Shared.DataTranferObject.AuthDtos;
using E_Commerce.Shared.DataTranferObject.UserDto;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Service.Services
{
    public class UserService(
        UserManager<ApplicationUser> userManager
        , ITokenService tokenService
        , IMapper mapper) : 
        IUserService
    {
        public async Task<Result<AddressDto>> GetAddressAync(string email)
        {
            var user = await userManager.Users.
                Include(e=> e.Address)
                .FirstOrDefaultAsync(e=> e.Email==email);
            if (user == null)
            {
                return Error.NotFound("user Not Found", $"user With Email{email} Not Found");

            }
            if (user.Address == null)
            {
                return Error.NotFound("Adderss Not Found", $"Address With Email{email} Not Found");

            }
            return mapper.Map<AddressDto>(user.Address);


        }

        public async Task<Result<UserResponse>> GetEmailAsync(string email)
        {
            var user = await userManager.FindByEmailAsync(email);
            if (user == null)
            {
                return Error.NotFound("user Not Found", $"user With Email{email} Not Found");

            }
            var roles = await userManager.GetRolesAsync(user);

            return new UserResponse(user.Email, user.DisplayName, tokenService.GetToken(user, roles));
        }

        public async Task<Result<AddressDto>> UpdateAddressAsync(string email, AddressDto address)
        {
            var user = await userManager.Users.
                            Include(e => e.Address)
                            .FirstOrDefaultAsync(e => e.Email == email);
            if (user == null)
            {
                return Error.NotFound("user Not Found", $"user With Email{email} Not Found");

            }
            if (user.Address is not null)
            {
                user.Address.FirstName = address.FirstName;
                user.Address.LastName = address.LastName;
                user.Address.City = address.City;
                user.Address.country = address.country;
            }
            else 
            {
                user.Address = mapper.Map<Address>(address);
            }

            await userManager.UpdateAsync(user);
            return mapper.Map<AddressDto>(address); 
        }
    }
}
