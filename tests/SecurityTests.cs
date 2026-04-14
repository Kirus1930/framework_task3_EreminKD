using Xunit;
using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;

public class SecurityTests
{
    [Fact]
    public async Task BlocksInvalidOrigin()
    {
        var config = new AppConfig
        {
            AllowedOrigins = new List<string> { "http://good.com" },
            RateLimitPerMinute = 100
        };

        var rateLimiter = new RateLimiterService(100);

        var context = new DefaultHttpContext();
        context.Request.Headers["Origin"] = "http://evil.com";

        var middleware = new SecurityMiddleware(
            (innerHttpContext) => Task.CompletedTask,
            config,
            rateLimiter
        );

        await middleware.Invoke(context);

        Assert.Equal(403, context.Response.StatusCode);
    }
}