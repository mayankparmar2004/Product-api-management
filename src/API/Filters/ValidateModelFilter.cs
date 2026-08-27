using Microsoft.AspNetCore.Mvc.Filters;

namespace API.Filters;

public sealed class ValidateModelFilter : IActionFilter
{
    public void OnActionExecuting(ActionExecutingContext context)
    {
        // ASP.NET Core [ApiController] automatically handles model-state errors.
    }

    public void OnActionExecuted(ActionExecutedContext context)
    {
    }
}
