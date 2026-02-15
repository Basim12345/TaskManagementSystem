using System.Net;
using System.Text.Json;

namespace TaskManagement.API.Middleware
{
    /// <summary>
    /// Catches unhandled exceptions: logs full details server-side only (files/database),
    /// returns generic user-facing message (no exception details in response).
    /// </summary>
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;
        private readonly IHostEnvironment _env;

        public ExceptionHandlingMiddleware(
            RequestDelegate next,
            ILogger<ExceptionHandlingMiddleware> logger,
            IHostEnvironment env)
        {
            _next = next;
            _logger = logger;
            _env = env;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                // Back-end: log full exception (message, stack trace) to logs only — never to client
                _logger.LogError(ex, "Unhandled exception. Path: {Path}, Method: {Method}",
                    context.Request.Path, context.Request.Method);
                await HandleExceptionAsync(context, ex);
            }
        }

        private async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

            // User-facing: generic message only; exception details only in Development
            var userMessage = "An error occurred while processing your request.";
            var response = new
            {
                StatusCode = context.Response.StatusCode,
                Message = userMessage,
                Details = _env.IsDevelopment() ? exception.Message : (string?)null
            };

            var json = JsonSerializer.Serialize(response);
            await context.Response.WriteAsync(json);
        }
    }
}
