using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using RentallApp.Shared.DTOs;

namespace RentallApp.Api.Filters
{
    public class ResponseWrapperFilter : IActionFilter
    {
        public void OnActionExecuted(ActionExecutedContext context)
        {
            if (context.Result is ObjectResult objectResult)
            {
                var wrappedResponse = Activator.CreateInstance(
                    typeof(CustomResponseDto<>).MakeGenericType(objectResult.Value?.GetType() ?? typeof(object)),
                    objectResult.Value
                );

                context.Result = new ObjectResult(wrappedResponse)
                {
                    StatusCode = objectResult.StatusCode
                };
            }
        }

        public void OnActionExecuting(ActionExecutingContext context)
        { }
    }
}
