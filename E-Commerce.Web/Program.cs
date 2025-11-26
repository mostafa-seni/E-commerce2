using E_Commerce.Domain.Contracts;
using E_Commerce.Persistence.DependencyInjection;
using E_Commerce.Service.DependensyInjection;
using E_Commerce.Service.Services;
using E_Commerce.ServiceAbstraction;
using E_Commerce.Web.Handlers;
using E_Commerce.Web.MiddleWares;
using Microsoft.AspNetCore.Mvc;
using E_Commerce.Infrastructure.Service;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
namespace E_Commerce.Web
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllers();
            builder.Services.AddApplicationServices();
            builder.Services.AddPersistenceService(builder.Configuration);
            builder.Services.AddInfraStructureServices(builder.Configuration);
            builder.Services.Configure<Jawoptins>(builder.Configuration.GetSection(Jawoptins.SectionName));
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            builder.Services.AddExceptionHandler<NotFoundExecptionHandler>();
            builder.Services.AddProblemDetails();
            builder.Services.Configure<ApiBehaviorOptions>(options =>
            {
                options.InvalidModelStateResponseFactory = actioncontext =>
                {
                    var errors = actioncontext.ModelState.Where(er => er.Value.Errors.Count > 0).
                    ToDictionary(er => er.Key,
                    er => er.Value.Errors.Select(er => er.ErrorMessage).ToList());
                    var problem = new ProblemDetails
                    {
                        Title = "Validation Error",
                        Detail = "One Or More VAlidation Errors occured",
                        Status = StatusCodes.Status400BadRequest,
                        Extensions = { {"error",errors } }
                    };
                    return new BadRequestObjectResult(problem);
                };  
            });

            builder.Services.AddAuthentication(options =>
            {

                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;

                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            }) .AddJwtBearer(options =>
            {
                var jwt = builder.Configuration.GetSection(Jawoptins.SectionName)
                    .Get<Jawoptins>();
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateLifetime = true,
                    ValidateAudience = true,
                    ValidateIssuer = true,
                    ValidateIssuerSigningKey = true,

                    ValidIssuer = jwt.Issuer,
                    ValidAudience = jwt.Audience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key))

                };
            });
            
            var app = builder.Build();

            var Scope = app.Services.CreateScope();

            var Intializer = Scope.ServiceProvider.GetRequiredService<IDbIntializer>();
             
            await Intializer.IntializerAsync();
            await Intializer.IntialzerAuthAync();
            // Configure the HTTP request pipeline.
            //app.UseCustomExeptions();
            //app.UseExceptionHandler();
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }
            
            app.UseStaticFiles();
            app.UseAuthorization();
            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
