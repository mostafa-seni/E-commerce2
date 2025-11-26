using E_Commerce.Domain.Contracts;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;


namespace E_Commerce.Service.DependensyInjection;

public static class ApplicationServicesExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<IBasketSevice, BasketService>();
        services.AddAutoMapper(Assembly.GetExecutingAssembly());
        
        services.AddScoped<IAuthService, AuthService>();

        services.AddScoped<IUserService, UserService>();
        return services;

    }

}
