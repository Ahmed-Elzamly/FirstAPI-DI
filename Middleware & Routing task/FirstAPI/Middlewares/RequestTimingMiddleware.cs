using System.Diagnostics;
using Microsoft.AspNetCore.Http;

namespace FirstAPI.Middlewares
{
    public class RequestTimingMiddleware : IMiddleware
    {
        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            var sw = Stopwatch.StartNew();

            context.Response.OnStarting(() =>
            {
                sw.Stop();
                context.Response.Headers["X-Request-Duration-ms"] = sw.ElapsedMilliseconds.ToString();
                return Task.CompletedTask;
            });

            await next(context);
        }
    }
}
