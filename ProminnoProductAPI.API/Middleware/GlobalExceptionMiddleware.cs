using System.Net;
using System.Text.Json;

namespace ProminnoProductAPI.API.Middleware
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
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "An unhandled exception occurred.");

                await HandleExceptionAsync(context, ex);
            }
        }

        private static async Task HandleExceptionAsync(
            HttpContext context,
            Exception exception)
        {
            var statusCode = exception switch
            {
                UnauthorizedAccessException =>
                    (int)HttpStatusCode.Unauthorized,

                ArgumentException =>
                    (int)HttpStatusCode.BadRequest,

                KeyNotFoundException =>
                    (int)HttpStatusCode.NotFound,

                InvalidOperationException =>
                    (int)HttpStatusCode.Conflict,

                _ =>
                    (int)HttpStatusCode.InternalServerError
            };

            var response = new
            {
                success = false,
                statusCode,
                message = exception.Message
            };

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = statusCode;

            await context.Response.WriteAsync(
                JsonSerializer.Serialize(response));
        }
    }
}