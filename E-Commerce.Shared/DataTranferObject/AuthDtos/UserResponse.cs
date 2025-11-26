using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Shared.DataTranferObject.AuthDtos;

public record UserResponse(string Email, string DisplayName, string Token);
