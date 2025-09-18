namespace TaskBoardManagement.Middleware
{
    public class CorrelationIdMiddleware
    {
        private readonly RequestDelegate _next;

        public CorrelationIdMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            const string headerKey = "X-Correlation-ID";

            // Try to read from incoming request header
            if (!context.Request.Headers.TryGetValue(headerKey, out var correlationId))
            {
                correlationId = Guid.NewGuid().ToString();
                context.Request.Headers[headerKey] = correlationId;
            }

            // Add to response headers
            context.Response.OnStarting(() =>
            {
                context.Response.Headers[headerKey] = correlationId!;
                return Task.CompletedTask;
            });

            // Store in Items so other components can access
            context.Items["CorrelationId"] = correlationId.ToString();

            await _next(context);
        }
    }

}
