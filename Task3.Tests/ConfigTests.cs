using System;
using Xunit;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;

public class ConfigTests
{
    [Fact]
    public void CliOverridesEnvAndFile()
    {
        var inMemory = new Dictionary<string, string>
        {
            {"AppConfig:Port", "8000"},
            {"AppConfig:Mode", "dev"},
            {"AppConfig:RateLimitPerMinute", "10"},
            {"AppConfig:AllowedOrigins:0", "http://localhost"}
        };

        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(inMemory)
            .Build();

        Environment.SetEnvironmentVariable("PORT", "9000");

        var args = new[] { "--port=7000" };

        var result = ConfigService.Load(args, config);

        Assert.Equal(7000, result.Port);
    }

    [Fact]
    public void InvalidConfigThrows()
    {
        var inMemory = new Dictionary<string, string>
        {
            {"AppConfig:Port", "-1"},
            {"AppConfig:Mode", "dev"},
            {"AppConfig:RateLimitPerMinute", "10"},
            {"AppConfig:AllowedOrigins:0", "http://localhost"}
        };

        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(inMemory)
            .Build();

        Assert.Throws<Exception>(() => ConfigService.Validate(new AppConfig
            {
                Port = -1,
                Mode = "dev",
                AllowedOrigins = new List<string> { "http://localhost" },
                RateLimitPerMinute = 10
            })
        );
    }
}