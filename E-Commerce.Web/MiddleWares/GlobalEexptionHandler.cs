using E_Commerce.Service.Exeptions;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.Web.MiddleWares;

public class GlobalEexptionHandler(RequestDelegate Next, ILogger<GlobalEexptionHandler> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await Next.Invoke(context);
            if(context.Response.StatusCode == StatusCodes.Status404NotFound)
            {
                var problem = new ProblemDetails
                {
                    Title = "Error Will Processing HTTP - End Point Not Found",
                    Detail = $"the End Point {context.Request.Path} Not Found",
                    Instance = context.Request.Path,
                    Status = StatusCodes.Status500InternalServerError
                };
                await context.Response.WriteAsJsonAsync(problem);
            }
        }
        catch (Exception ex)
        {
            logger.LogError("Something went wrong", ex.Message);

            var problem = new ProblemDetails
            {
                Title = "Error Will Processing HTTP ",
                Detail = ex.Message,
                Instance = context.Request.Path,
                Status = ex switch
                {
                    NotFoundExeption=>StatusCodes.Status404NotFound,
                    _=>StatusCodes.Status500InternalServerError,
                },
            };
            context.Response.StatusCode = problem.Status.Value;
            await context.Response.WriteAsJsonAsync(problem);
        }
    }
}

public static class GlobalExpetionHandlerExtintions
    {
        public static WebApplication UseCustomExeptions(this WebApplication app)
    {
        app.UseMiddleware<GlobalEexptionHandler>();
        return app;
    }

    }
