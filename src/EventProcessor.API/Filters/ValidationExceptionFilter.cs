using EventProcessor.Core.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace EventProcessor.API.Filters;

public class ValidationExceptionFilter : IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        if (context.Exception is ArgumentException argEx)
        {
            var errorResponse = new ErrorResponse
            {
                StatusCode = 400,
                Message = "Bad Request",
                Errors = new() { { "validation", new[] { argEx.Message } } }
            };
            context.Result = new BadRequestObjectResult(errorResponse);
            context.ExceptionHandled = true;
        }
        else if (context.Exception is InvalidOperationException invalidOpEx)
        {
            var errorResponse = new ErrorResponse
            {
                StatusCode = 400,
                Message = "Invalid Operation",
                Errors = new() { { "operation", new[] { invalidOpEx.Message } } }
            };
            context.Result = new BadRequestObjectResult(errorResponse);
            context.ExceptionHandled = true;
        }
    }
}
