using E_Commerce.ServiceAbstraction;
using E_Commerce.Shared.DataTranferObject.AuthDtos;
using E_Commerce.Shared.DataTranferObject.UserDto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Presntation.API.Controllers
{
    [Authorize]
    public class UserController(IUserService userService) :
        ApiControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<UserResponse>> GetUser()
        {
            var email = User.FindFirstValue(ClaimTypes.Email);

            var result = await userService.GetEmailAsync(email);
            return HandelResult(result);
        }
        [HttpGet("Address")]
        public async Task<ActionResult<AddressDto>> GetAddress() 
        {
            var email = User.FindFirstValue(ClaimTypes.Email);

            var result = await userService.GetAddressAync(email);
            return HandelResult(result);
        }

        [HttpPut("Address")]
        public async Task<ActionResult<AddressDto>> UpdateAddress(AddressDto address)
        {
            var email = User.FindFirstValue(ClaimTypes.Email);
            var result = await userService.UpdateAddressAsync(email,address);
            return HandelResult(result);

        }
    }
}
