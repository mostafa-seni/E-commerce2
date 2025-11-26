using E_Commerce.ServiceAbstraction;
using E_Commerce.Shared.DataTranferObject.AuthDtos;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Presntation.API.Controllers
{
    public class AuthController(IAuthService authService) :ApiControllerBase
    {
        [HttpPost("Register")]
        public async Task<ActionResult<UserResponse>> Register(RegisterRequest request)
        {
            var result= await authService.RegisterAsync(request);
            return HandelResult(result);
        }

        [HttpPost("Login")]
        public async Task<ActionResult<UserResponse>> Login(LoginRequest request) 
        {
            var reuslt = await authService.LoginAsync(request);
            return HandelResult(reuslt);
        }

        [HttpGet("CheckEmail")]
        public async Task<ActionResult<bool>> CheckEmail(string email)
        {
            return Ok(await authService.CkeckEmailAsync(email));
                
        }
    }
}
