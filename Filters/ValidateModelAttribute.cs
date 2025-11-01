using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace SakilaBackend.API.Filters
{
    // Automatically checks if the incoming model (DTO) is valid before controller action executes
    public class ValidateModelAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            if (!context.ModelState.IsValid)
            {
                var errors = context.ModelState
                    .Where(e => e.Value?.Errors.Count > 0)
                    .Select(e => new
                    {
                        Field = e.Key,
                        Errors = e.Value?.Errors.Select(er => er.ErrorMessage)
                    });

                context.Result = new BadRequestObjectResult(new
                {
                    Message = "Validation failed.",
                    Details = errors
                });
            }
        }
    }
}