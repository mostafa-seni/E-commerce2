using E_Commerce.Domain.Entities.Auth;
using E_Commerce.Persistence.AuthContext;
using E_Commerce.Persistence.Context;
using E_Commerce.Persistence.DbInitializers;
using E_Commerce.Persistence.Repositories;
using E_Commerce.ServiceAbstraction;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;
namespace E_Commerce.Persistence.DependencyInjection
{
    public static class PersistenceServiceExtintions
    {
        public static IServiceCollection AddPersistenceService(this IServiceCollection services ,IConfiguration configration) 
        {
            services.AddSingleton<IConnectionMultiplexer>
                ( 
                    confg =>
                    {
                        return ConnectionMultiplexer.
                        Connect(configration.GetConnectionString("RedisConnection"));
                    }
                );

            services.AddDbContext<AuthDbContext>(options =>
            {
                options.UseSqlServer(configration.GetConnectionString("AuthConnection"));
            });
            services.AddDbContext<ApplicationDbContext>(Options =>
            {
                var connection = configration.GetConnectionString("SQLConnection");
                Options.UseSqlServer(connection);
            });
            services.AddScoped<IBasketRepository, BasketRepository>();
            services.AddScoped<ICashService,CashService>();
            services.AddScoped<IUnitOfWork,UnitOfWork>();
            services.AddScoped< IDbIntializer, DbInitialzer>();
            IdentityConfigration(services, configration);
            return services;
            
        }
        private static void IdentityConfigration(IServiceCollection services,IConfiguration configuration)
        {
            services.AddIdentityCore<ApplicationUser>(cnf =>
            {
                cnf.Password.RequireNonAlphanumeric = false;
                cnf.Password.RequireUppercase = false;
                cnf.Password.RequireLowercase = false;
                cnf.Password.RequireDigit = false;
                cnf.User.RequireUniqueEmail = true;
            }).
            AddRoles<IdentityRole>().
            AddEntityFrameworkStores<AuthDbContext>();

        }
    }
}
