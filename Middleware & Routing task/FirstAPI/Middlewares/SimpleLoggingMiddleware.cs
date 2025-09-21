using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace FirstAPI.Middlewares
{
    public class SimpleLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<SimpleLoggingMiddleware> _logger;

        public SimpleLoggingMiddleware(RequestDelegate next, ILogger<SimpleLoggingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            _logger.LogInformation("[SimpleLoggingMiddleware] Request: {Method} {Path}", context.Request.Method, context.Request.Path);
            await _next(context);
        }
    }
}
