using E_Commerce.Service.Exeptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.Web.Handlers
{
    public class NotFoundExecptionHandler(ILogger<NotFoundExecptionHandler> logger) 
        : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception ex, CancellationToken cancellationToken)
        {
            if (ex is NotFoundExeption notFound)
            {
                logger.LogError("Something went wrong", ex.Message);

                var problem = new ProblemDetails
                {
                    Title = "Error Will Processing HTTP ",
                    Detail = notFound.Message,
                    Instance = context.Request.Path,
                    Status = StatusCodes.Status404NotFound,

                };
                context.Response.StatusCode = problem.Status.Value;
                await context.Response.WriteAsJsonAsync(problem,cancellationToken);
                return true;
            }
            return false;
        }
    }
}
