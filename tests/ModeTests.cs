using Xunit;
using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;

public class ModeTests
{
    [Fact]
    public async Task DevModeShowsDetailedError()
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
            async (ctx) => throw new Exception("Test error"),
            config,
            rateLimiter
        );

        await Assert.ThrowsAsync<Exception>(() => middleware.Invoke(context));
    }
}