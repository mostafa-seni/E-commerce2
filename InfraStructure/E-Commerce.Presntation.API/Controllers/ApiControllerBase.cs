using E_Commerce.Shared.common;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Presntation.API.Controllers;
[ApiController , Route ("api/[Controller]")]

public class ApiControllerBase : ControllerBase
{
    //void
    private ActionResult HandelResult(Result result)
    {
        if (result.IsSuccess)
            return NoContent();
        return Problem(result.Errors);
    }
    public ActionResult<TValue> HandelResult<TValue>(Result<TValue> result)
    {
        if (result.IsSuccess)
            return NoContent();
        return Problem(result.Errors);
    }
    private ActionResult Problem(IReadOnlyList<Error> errors) 
    {
        if (errors.Count == 0)
            return Problem("InternalServerError", "",statusCode: 500,title:"unExpected Error");
        if(errors.All(e=>e.Type==ErrorType.Validation))
            return HandelVAlidationProblem(errors);
        return HandelSingleErrorProblem(errors[0]);
    }
    private ActionResult HandelSingleErrorProblem(Error error)
    {
        var statusCode = error.Type switch
        {
            ErrorType.NotFound => StatusCodes.Status404NotFound,
            ErrorType.Conflict => StatusCodes.Status409Conflict,
            ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
            ErrorType.Validation => StatusCodes.Status400BadRequest,
            _ => StatusCodes.Status500InternalServerError,
        };
        return Problem(statusCode: statusCode, title:error.Description, type:error.Code);
        

    }

    private ActionResult HandelVAlidationProblem(IReadOnlyList<Error> errors)
    {
        var model= new ModelStateDictionary();
        foreach(var error in errors)
        {
            model.AddModelError(error.Code, error.Description);
        }
        return ValidationProblem(model);
    }
}
