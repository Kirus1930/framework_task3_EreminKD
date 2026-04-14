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

// Middleware
app.UseMiddleware<SecurityMiddleware>();

app.MapControllers();

app.Run($"http://localhost:{config.Port}");