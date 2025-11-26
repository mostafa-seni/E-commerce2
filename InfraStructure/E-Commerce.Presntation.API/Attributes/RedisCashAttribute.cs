using E_Commerce.ServiceAbstraction;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Presntation.API.Attributes;

public class RedisCashAttribute(int TimeDuration =2)
    : ActionFilterAttribute
{
    public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var cashService = context.HttpContext.RequestServices.GetRequiredService<ICashService>();

        string key = GenerateCashKey(context.HttpContext.Request); 

        // search for the value
        var cashvalue= await cashService.GetAsync(key);

        if (cashvalue is not null) 
        {
            context.Result = new ContentResult
            {
                Content = cashvalue,
                ContentType = "application/json",
                StatusCode = 200
            };
            return;
        }
        // if not exists invoke  the action and cash it
        var ActionEceutedContext = await next.Invoke();
        var result = ActionEceutedContext.Result;
        if (result is OkObjectResult objectResult)
        {
             cashService.SetAsync(key,objectResult.Value,TimeSpan.FromMinutes(TimeDuration));
        }



    }

    private string GenerateCashKey(HttpRequest request)
    {
        var sb= new StringBuilder();
        foreach(var kvp in request.Query.OrderBy(p=>p.Key))
            sb.Append($"{kvp.Key}-{kvp.Value}");
        return sb.ToString();
        
    }
}
