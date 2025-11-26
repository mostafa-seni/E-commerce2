using E_Commerce.Domain.Entities.Auth;
using E_Commerce.Shared.DataTranferObject.UserDto;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Service.Mapping
{
    internal class UserProfile :Profile
    {
        public UserProfile() 
        {
            CreateMap<AddressDto, Address>()
                .ReverseMap();
        }
    }
}
