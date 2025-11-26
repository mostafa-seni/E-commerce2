using E_Commerce.Domain.Contracts;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Infrastructure.Service
{
    public static class DepedencyInjection
    {
        public static IServiceCollection AddInfraStructureServices(this IServiceCollection services ,IConfiguration configuration)
        {
            services.AddScoped<ITokenService, TokenService>();
            return services;
        }
    }
}
