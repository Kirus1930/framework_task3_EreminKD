using Xunit;

public class RateLimitTests
{
    [Fact]
    public void BlocksAfterLimit()
    {
        var limiter = new RateLimiterService(5);
        var ip = "127.0.0.1";

        bool last = true;

        for (int i = 0; i < 6; i++)
        {
            last = limiter.IsAllowed(ip);
        }

        Assert.False(last);
    }

    [Fact]
    public void AllowsWithinLimit()
    {
        var limiter = new RateLimiterService(5);
        var ip = "127.0.0.1";

        bool result = true;

        for (int i = 0; i < 5; i++)
        {
            result = limiter.IsAllowed(ip);
        }

        Assert.True(result);
    }
}