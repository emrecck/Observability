using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Caching.StackExchangeRedis;
using Observability.Logging;
using Observability.Order.API.Models;
using Observability.Order.API.Orders;
using Observability.Order.API.Services;
using Observability.Shared.Extensions;
using Observability.Shared.OpenTelemetry;
using Serilog;
using StackExchange.Redis;

var builder = WebApplication.CreateBuilder(args);
//builder.Host.UseSerilog(Logging.ConfigureLogging);
builder.AddOpenTelemetryLogExtension();

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<OrderService>();
builder.Services.AddScoped<StockService>();
builder.Services.AddHttpClient<StockService>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["ExternalServices:StockService:BaseUrl"]);
});
builder.Services.AddOpenTelemetryExtension(builder.Configuration);
var applicationInsightsConnectionString = builder.Configuration["APPLICATIONINSIGHTS_CONNECTION_STRING"]
    ?? builder.Configuration["ApplicationInsights:ConnectionString"];
if (!string.IsNullOrWhiteSpace(applicationInsightsConnectionString))
{
    builder.Services.AddApplicationInsightsTelemetry(options =>
        options.ConnectionString = applicationInsightsConnectionString);
}
builder.Services.AddDbContext<AppDbContext>(optionsBuilder =>
{
    optionsBuilder.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

#region Redis And Hybrid Cache Integration Commands


// 1. Tek bir paylaşımlı ConnectionMultiplexer'ı DI konteynerine kaydet
builder.Services.AddSingleton<IConnectionMultiplexer>(_ =>
{
    var connectionString = builder.Configuration.GetConnectionString("Redis")
        ?? throw new InvalidOperationException("Redis connection string tanımlı değil.");

    /// Redis konteyneri geç ayağa kalkarsa uygulamanın çökmemesi için
    /// connection string'de abortConnect=false olduğundan emin ol
    return ConnectionMultiplexer.Connect(connectionString);
});


// 1. L2 (Dağıtık Katman) olarak Redis'i kaydet
builder.Services.AddStackExchangeRedisCache(options =>
{
    options.InstanceName = "Observability.OrderApi";
});


// 3. RedisCache'in DI'daki AYNI IConnectionMultiplexer nesnesini kullanmasını sağla
builder.Services.AddOptions<RedisCacheOptions>()
    .Configure<IConnectionMultiplexer>((options, multiplexer) =>
    {
        options.ConnectionMultiplexerFactory = () => Task.FromResult(multiplexer);
    });


// 2. HybridCache (L1 RAM + L2 Redis) yapılandırması
builder.Services.AddHybridCache(options =>
{
    options.MaximumPayloadBytes = 1024 * 1024; // 1 MB max kayıt boyutu
    options.MaximumKeyLength = 1024;
    options.DefaultEntryOptions = new HybridCacheEntryOptions
    {
        Expiration = TimeSpan.FromMinutes(30),          // L2 (Redis) ömrü
        LocalCacheExpiration = TimeSpan.FromMinutes(5)  // L1 (In-Memory) ömrü
    };
});

#endregion

builder.Services.AddMassTransit(cfg =>
{
    cfg.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host("localhost", "/", host =>
        {
            host.Username("guest");
            host.Password("guest");
        });
    });

});


var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseMiddleware<OpenTelemetryTraceIdMiddleware>();

app.UseMiddleware<RequestResponseActivityMiddleware>();

app.UseExceptionMiddleware();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

await app.RunAsync();
