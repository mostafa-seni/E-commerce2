using E_Commerce.Shared.common;
using E_Commerce.Shared.DataTranferObject.AuthDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.ServiceAbstraction
{
    public interface IAuthService
    {
        Task<Result<UserResponse>> LoginAsync(LoginRequest loginRequest);
        Task<Result<UserResponse>> RegisterAsync(RegisterRequest registerRequest);
        Task<bool> CkeckEmailAsync(string email);
    }
}
