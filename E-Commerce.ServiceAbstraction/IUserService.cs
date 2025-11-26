using E_Commerce.Shared.common;
using E_Commerce.Shared.DataTranferObject.AuthDtos;
using E_Commerce.Shared.DataTranferObject.UserDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.ServiceAbstraction
{
    public interface IUserService
    {
        Task<Result<UserResponse>> GetEmailAsync(string email);

        Task<Result<AddressDto>> GetAddressAync(string email);
        Task<Result<AddressDto>> UpdateAddressAsync(string email, AddressDto address);
    }
}
