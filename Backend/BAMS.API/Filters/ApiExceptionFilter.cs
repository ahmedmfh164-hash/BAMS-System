using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Http;

namespace BAMS.API.Filters
{
    /// <summary>
    /// Converts unhandled controller exceptions into safe, consistent HTTP responses.
    /// Expected InvalidOperationException errors are treated as client/business-rule errors;
    /// unexpected exceptions are logged and returned as HTTP 500 without leaking internals.
    /// </summary>
    public sealed class ApiExceptionFilter : IExceptionFilter
    {
        private readonly ILogger<ApiExceptionFilter> _logger;

        public ApiExceptionFilter(ILogger<ApiExceptionFilter> logger)
        {
            _logger = logger;
        }

        public void OnException(ExceptionContext context)
        {
            if (context.Exception is InvalidOperationException)
            {
                context.Result = new BadRequestObjectResult(new
                {
                    message = context.Exception.Message
                });
                context.ExceptionHandled = true;
                return;
            }

            _logger.LogError(context.Exception, "An unhandled exception occurred while processing the request.");
            context.Result = new ObjectResult(new ProblemDetails
            {
                Status = StatusCodes.Status500InternalServerError,
                Title = "An unexpected error occurred.",
                Detail = "The request could not be completed. Please try again later."
            })
            {
                StatusCode = StatusCodes.Status500InternalServerError
            };
            context.ExceptionHandled = true;
        }
    }
}
