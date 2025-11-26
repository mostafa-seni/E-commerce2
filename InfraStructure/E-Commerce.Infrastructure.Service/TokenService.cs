using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities.Auth;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Infrastructure.Service
{
    public class TokenService(IOptions<Jawoptins> options) : ITokenService
    {
        public string GetToken(ApplicationUser user, IList<string> roles)
        {
            var Options = options.Value;
            List<Claim> claims =
                [
                    new (JwtRegisteredClaimNames.Name ,user.DisplayName),
                    new(JwtRegisteredClaimNames.Email,user.Email),        
                ];
            foreach (var role in roles)
                claims.Add(new(ClaimTypes.Role, role));
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Options.Key));
            var cer = new SigningCredentials(key,SecurityAlgorithms.HmacSha256);
            var token = new JwtSecurityToken(claims: claims
                , issuer: Options.Issuer,
                audience: Options.Audience,
                expires:DateTime.Now.AddHours(1),
                signingCredentials:cer);
            return new JwtSecurityTokenHandler().WriteToken(token);

        }
    }
}
