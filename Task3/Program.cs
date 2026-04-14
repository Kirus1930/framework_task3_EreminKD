using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;

var builder = WebApplication.CreateBuilder(args);

// Load config
AppConfig config;
try
{
    config = ConfigService.Load(args, builder.Configuration);
}
catch (Exception ex)
{
    Console.WriteLine($"Config error: {ex.Message}");
    return;
}

builder.Services.AddSingleton(config);
builder.Services.AddSingleton(new RateLimiterService(config.RateLimitPerMinute));
builder.Services.AddControllers();

var app = builder.Build();

app.UseMiddleware<SecurityMiddleware>();
app.MapControllers();

app.Run($"http://localhost:{config.Port}");