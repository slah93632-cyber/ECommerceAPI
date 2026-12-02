using E.Commerce.Application.Common;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.API.Controllers
{
    public class ApiBaseController : ControllerBase
    {
        public static ActionResult<T> ToActionResult<T>(Result result)
        {
            if (result.IsSuccess) 
            {
                    return new OkObjectResult(result);
            }
            else
            {
                return  ToProblem(result.Errors);
            }           
        }

        public static ActionResult<T> ToActionResult<T>(Result<T> result)
        {
            if (result.IsSuccess)
            {
                return new OkObjectResult(result.Data);
            }
            else
            {
                return ToProblem(result.Errors);
            }
        }

        protected static ObjectResult ToProblem(IReadOnlyList<Error> errors)
        {
            var firstError = errors[0];
            var statusCode = firstError.ErrorType switch
            {
                ErrorType.NotFound => StatusCodes.Status404NotFound,
                ErrorType.Validation => StatusCodes.Status400BadRequest,
                ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
                ErrorType.Confilct => StatusCodes.Status409Conflict,
                ErrorType.Failure => StatusCodes.Status403Forbidden,
                _ => StatusCodes.Status500InternalServerError,
            };

            var problems = new ProblemDetails()
            {
                Detail = firstError.Description,
                Title = firstError.Code,
                Status = statusCode,
                Extensions = { ["Error"] = errors }
            };

            return new ObjectResult(problems) { StatusCode = statusCode };
        }
    }
}
