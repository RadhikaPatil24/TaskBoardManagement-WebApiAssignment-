using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Builder;

namespace TaskBoardManagement.Middleware
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;

        public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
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
                var correlationId = EnsureCorrelationId(context);

                // Determine appropriate status code based on exception type
                var (statusCode, message) = MapExceptionToResponse(ex);

                // Log exception with correlation ID and user info
                _logger.LogError(ex,
                    "Unhandled exception | Path: {Path} | CorrelationId: {CorrelationId} | UserId: {UserId} | StatusCode: {StatusCode}",
                    context.Request.Path,
                    correlationId,
                    context.User?.Identity?.Name ?? "anonymous",
                    (int)statusCode
                );

                // Return JSON error response
                context.Response.Clear();
                context.Response.StatusCode = (int)statusCode;
                context.Response.ContentType = "application/json";

                var errorResponse = new
                {
                    message,
                    correlationId
                };

                await context.Response.WriteAsync(JsonSerializer.Serialize(errorResponse));
            }
        }

        private static (HttpStatusCode statusCode, string message) MapExceptionToResponse(Exception ex)
        {
            return ex switch
            {
                NotFoundException => (HttpStatusCode.NotFound, ex.Message),
                ValidationException => (HttpStatusCode.BadRequest, ex.Message),
                KeyNotFoundException => (HttpStatusCode.NotFound, ex.Message),
                ArgumentException or InvalidOperationException => (HttpStatusCode.BadRequest, ex.Message),
                _ => (HttpStatusCode.InternalServerError, "An unexpected error occurred.")
            };
        }


        private static string EnsureCorrelationId(HttpContext context)
        {
            if (!context.Response.Headers.TryGetValue("X-Correlation-ID", out var correlationId) ||
                string.IsNullOrWhiteSpace(correlationId))
            {
                correlationId = Guid.NewGuid().ToString();
                context.Response.Headers["X-Correlation-ID"] = correlationId;
            }

            return correlationId!;
        }
    }

    public static class ExceptionHandlingMiddlewareExtensions
    {
        public static IApplicationBuilder UseGlobalExceptionHandling(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<ExceptionHandlingMiddleware>();
        }
    }
}
