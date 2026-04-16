using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

public class AppConfig
{
    public int Port { get; set; }
    public string Mode { get; set; } = "prod";
    public List<string> AllowedOrigins { get; set; } = new();
    public int RateLimitPerMinute { get; set; }
}

public class ConfigService
{
    public static AppConfig Load(string[] args, IConfiguration configuration)
    {
        var config = configuration.GetSection("AppConfig").Get<AppConfig>();

        if (config == null)
        {
            throw new Exception("Config is null");
        }
        
        var envPort = Environment.GetEnvironmentVariable("PORT");
        if (!string.IsNullOrEmpty(envPort))
            config.Port = int.Parse(envPort);

        var envMode = Environment.GetEnvironmentVariable("MODE");
        if (!string.IsNullOrEmpty(envMode))
            config.Mode = envMode;

        foreach (var arg in args)
        {
            if (arg.StartsWith("--port="))
                config.Port = int.Parse(arg.Split("=")[1]);

            if (arg.StartsWith("--mode="))
                config.Mode = arg.Split("=")[1];
        }

        Validate(config);
        return config;
    }

    private static void Validate(AppConfig config)
    {
        if (config.Port <= 0 || config.Port > 65535)
        {
            throw new Exception("Invalid port");
        }

        if (config.Mode != "dev" && config.Mode != "prod")
            throw new Exception("Invalid mode");

        if (config.AllowedOrigins == null || !config.AllowedOrigins.Any())
            throw new Exception("AllowedOrigins required");

        if (config.RateLimitPerMinute <= 0)
            throw new Exception("Invalid rate limit");

        foreach (var origin in config.AllowedOrigins)
        {
            if (!Regex.IsMatch(origin, @"^https?:\/\/"))
                throw new Exception($"Invalid origin: {origin}");
        }
    }
}
