using RestaurantManagement.Web.Common;
using RestaurantManagementSystem.Application.Common.Exceptions;

namespace RestaurantManagement.Web.Middlewares
{
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionMiddleware> _logger;

        public GlobalExceptionMiddleware(
            RequestDelegate next,
            ILogger<GlobalExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception exception)
            {
                await HandleExceptionAsync(context, exception);
            }
        }

        private async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            var statusCode = exception switch
            {
                NotFoundException => StatusCodes.Status404NotFound,
                BadRequestException => StatusCodes.Status400BadRequest,
                ApplicationValidationException => StatusCodes.Status400BadRequest,
                _ => StatusCodes.Status500InternalServerError
            };

            if (statusCode == StatusCodes.Status500InternalServerError)
            {
                _logger.LogError(exception, "Unhandled exception occurred.");
            }

            context.Response.StatusCode = statusCode;
            context.Response.ContentType = "application/json";

            var response = exception switch
            {
                ApplicationValidationException validationException => new ApiErrorResponse
                {
                    StatusCode = statusCode,
                    Message = validationException.Message,
                    Errors = validationException.Errors,
                    TraceId = context.TraceIdentifier
                },

                _ => new ApiErrorResponse
                {
                    StatusCode = statusCode,
                    Message = exception.Message,
                    TraceId = context.TraceIdentifier
                }
            };

            await context.Response.WriteAsJsonAsync(response);
        }
    }
}
