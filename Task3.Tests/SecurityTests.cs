using System;
using Xunit;
using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;
using System.Collections.Generic;

public class SecurityTests
{
    [Fact]
    public async Task BlocksInvalidOrigin()
    {
        var config = new AppConfig
        {
            AllowedOrigins = new List<string> { "http://good.com" },
            RateLimitPerMinute = 100,
            Mode = "dev"
        };

        var rateLimiter = new RateLimiterService(100);

        var context = new DefaultHttpContext();
        context.Request.Headers["Origin"] = "http://evil.com";

        var middleware = new SecurityMiddleware(
            (ctx) => Task.CompletedTask,
            config,
            rateLimiter
        );

        await middleware.Invoke(context);

        Assert.Equal(403, context.Response.StatusCode);
    }

    [Fact]
    public async Task AllowsValidOrigin()
    {
        var config = new AppConfig
        {
            AllowedOrigins = new List<string> { "http://good.com" },
            RateLimitPerMinute = 100,
            Mode = "dev"
        };

        var rateLimiter = new RateLimiterService(100);

        var context = new DefaultHttpContext();
        context.Request.Headers["Origin"] = "http://good.com";

        var middleware = new SecurityMiddleware(
            (ctx) => Task.CompletedTask,
            config,
            rateLimiter
        );

        await middleware.Invoke(context);

        Assert.NotEqual(403, context.Response.StatusCode);
    }
}