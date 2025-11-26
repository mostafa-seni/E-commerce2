
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Shared.DataTranferObject.UserDto
{
    public class AddressDto
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? street { get; set; }
        public string? country { get; set; }
        public string? City { get; set; }
    }
}
