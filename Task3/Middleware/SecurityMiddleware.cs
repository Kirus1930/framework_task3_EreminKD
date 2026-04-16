using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;
using System.Linq;

public class SecurityMiddleware
{
    private readonly RequestDelegate _next;
    private readonly AppConfig _config;
    private readonly RateLimiterService _rateLimiter;

    public SecurityMiddleware(RequestDelegate next, AppConfig config, RateLimiterService rateLimiter)
    {
        _next = next;
        _config = config;
        _rateLimiter = rateLimiter;
    }

    public async Task Invoke(HttpContext context)
    {
        var ip = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";

        if (!_rateLimiter.IsAllowed(ip))
        {
            context.Response.StatusCode = 429;
            await context.Response.WriteAsync("Too many requests");
            return;
        }

        var origin = context.Request.Headers["Origin"].ToString();
        if (!string.IsNullOrEmpty(origin) && !_config.AllowedOrigins.Contains(origin))
        {
            context.Response.StatusCode = 403;
            await context.Response.WriteAsync("Forbidden origin");
            return;
        }

        context.Response.OnStarting(() =>
        {
            context.Response.Headers["X-Frame-Options"] = "DENY";
            context.Response.Headers["Cache-Control"] = "no-store";
            context.Response.Headers["X-Content-Type-Options"] = "nosniff";
            return Task.CompletedTask;
        });

        await _next(context);
    }
}
