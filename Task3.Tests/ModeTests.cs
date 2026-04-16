using System;
using Xunit;
using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;
using System.Collections.Generic;

public class ModeTests
{
    [Fact]
    public async Task DevModeDoesNotHideErrors()
    {
        var config = new AppConfig
        {
            Mode = "dev",
            AllowedOrigins = new List<string> { "http://localhost" },
            RateLimitPerMinute = 100
        };

        var rateLimiter = new RateLimiterService(100);

        var context = new DefaultHttpContext();

        var middleware = new SecurityMiddleware(
            (ctx) => throw new Exception("Test error"),
            config,
            rateLimiter
        );

        await Assert.ThrowsAsync<Exception>(() => middleware.Invoke(context));
    }
}