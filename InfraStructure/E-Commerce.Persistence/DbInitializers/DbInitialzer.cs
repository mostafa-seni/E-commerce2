using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities.Auth;
using E_Commerce.Domain.Entities.Products;
using E_Commerce.Persistence.AuthContext;
using E_Commerce.Persistence.Context;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace E_Commerce.Persistence.DbInitializers;

internal class DbInitialzer(ApplicationDbContext dbContext,
    AuthDbContext authDbContext,
    RoleManager<IdentityRole> roleManager,
    UserManager<ApplicationUser> userManager,
    ILogger<DbInitialzer> logger)
    : IDbIntializer
{
    public async Task IntializerAsync()
    {
        try
        {
            if ((await dbContext.Database.GetPendingMigrationsAsync()).Any())
                await dbContext.Database.MigrateAsync();

            if (!dbContext.ProductBrands.Any())
            {
                //Read from json file
                var BrandData = await File.ReadAllTextAsync(@"C:\Users\Dell\source\repos\E-Commerce\InfraStructure\E-Commerce.Persistence\Context\DataSeed\brands.json");
                //Deseralize 
                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };

                var brands = JsonSerializer.Deserialize<List<ProductBrand>>(BrandData, options);
                if (brands != null && brands.Any())
                {
                    dbContext.ProductBrands.AddRange(brands);
                }
                await dbContext.SaveChangesAsync();
            }
            if (!dbContext.ProductTypes.Any())
            {
                //Read from json file
                var TypesData = await File.ReadAllTextAsync(@"C:\Users\Dell\source\repos\E-Commerce\InfraStructure\E-Commerce.Persistence\Context\DataSeed\types.json");
                //Deseralize 
                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };
                var types = JsonSerializer.Deserialize<List<ProductType>>(TypesData, options);
                if (types.Any() && types != null)
                {
                    dbContext.ProductTypes.AddRange(types);
                }
                await dbContext.SaveChangesAsync();
            }

            if (!dbContext.Products.Any())
            {
                //Read from json file
                var productsData = await File.ReadAllTextAsync(@"C:\Users\Dell\source\repos\E-Commerce\InfraStructure\E-Commerce.Persistence\Context\DataSeed\Products.json");
                //Deseralize 
                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };
                var products = JsonSerializer.Deserialize<List<Product>>(productsData, options);
                if (products.Any() && products != null)
                {
                    dbContext.Products.AddRange(products);
                }
                await dbContext.SaveChangesAsync();
            }
        }
        catch
        {
        }
    }

    public async Task IntialzerAuthAync()
    {
        await authDbContext.Database.MigrateAsync();


        if (!roleManager.Roles.Any())
        {
            await roleManager.CreateAsync(new IdentityRole("Admin"));
            await roleManager.CreateAsync(new IdentityRole("SuperAdmin"));
        }

        if (!userManager.Users.Any())
        {
            var superAdminUser = new ApplicationUser
            {
                DisplayName = "Super Admin",
                Email = "SuperAdmin@gmail.com",
                UserName = "SuperAdmin",
                PhoneNumber = "0123465789"
            };

            var adminUser = new ApplicationUser
            {
                DisplayName = "Admin",
                Email = "Admin@gmail.com",
                UserName = "Admin",
                PhoneNumber = "0123465789"
            };

            await userManager.CreateAsync(superAdminUser, "Passw0rd");
            await userManager.CreateAsync(adminUser, "Passw0rd");


            await userManager.AddToRoleAsync(superAdminUser, "SuperAdmin");
            await userManager.AddToRoleAsync(adminUser, "Admin");
        }
    }
}