using FluentValidation;
using System.Net;
using System.Text.Json;

namespace ServiceRequestCQRS.Middleware
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionMiddleware> _logger;

        public ExceptionMiddleware(
            RequestDelegate next,
            ILogger<ExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (ValidationException ex)
            {
                context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
                context.Response.ContentType = "application/json";

                var errors = ex.Errors
                    .Select(e => new
                    {
                        e.PropertyName,
                        e.ErrorMessage
                    });

                await context.Response.WriteAsync(
                    JsonSerializer.Serialize(errors));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled exception");

                context.Response.StatusCode = 500;

                await context.Response.WriteAsync(
                    "Something went wrong.");
            }
        }
    }
}
