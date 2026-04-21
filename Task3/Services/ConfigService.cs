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

public static class ConfigService
{
    public static AppConfig Load(string[] args, IConfiguration configuration)
    {
        var config = new AppConfig();

        // Из файла
        configuration.Bind("AppConfig", config);

        // Из env
        var portEnv = Environment.GetEnvironmentVariable("PORT");
        if (!string.IsNullOrEmpty(portEnv))
        {
            config.Port = int.Parse(portEnv);
        }

        // 3. из CLI
        foreach (var arg in args)
        {
            if (arg.StartsWith("--port="))
                config.Port = int.Parse(arg.Split('=')[1]);

            if (arg.StartsWith("--mode="))
                config.Mode = arg.Split('=')[1];
        }

        // Проверка до возврата
        Validate(config);
        Console.WriteLine($"PORT = {config.Port}");
        return config;
        
    }

    public static void Validate(AppConfig config)
    {
        if (config == null)
            throw new Exception("Config is null");

        if (config.Port <= 0 || config.Port > 65535)
            throw new Exception("Invalid port");

        if (string.IsNullOrWhiteSpace(config.Mode))
            throw new Exception("Mode is required");

        if (config.AllowedOrigins == null || config.AllowedOrigins.Count == 0)
            throw new Exception("AllowedOrigins must not be empty");

        if (config.RateLimitPerMinute <= 0)
            throw new Exception("RateLimit must be positive");
    }
}