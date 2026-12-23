using MassTransit;
using Observability.Logging;
using Observability.Shared.Extensions;
using Observability.Shared.OpenTelemetry;
using Observability.Stock.API.Consumers;
using Observability.Stock.API.ExternalServices;
using Observability.Stock.API.Services;

var builder = WebApplication.CreateBuilder(args);
builder.AddOpenTelemetryLogExtension();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<StockService>();
builder.Services.AddHttpClient<PaymentService>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration.GetSection("ApiServices:PaymentService:BaseUrl").Value!);
});
builder.Services.AddOpenTelemetryExtension(builder.Configuration);

builder.Services.AddMassTransit(cfg =>
{
    cfg.AddConsumer<OrderCreatedEventConsumer>();

    cfg.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host("localhost", "/", host =>
        {
            host.Username("guest");
            host.Password("guest");
        });

        cfg.ReceiveEndpoint("observability-stock-api.order-created-event.queue", e =>
        {
            e.ConfigureConsumer<OrderCreatedEventConsumer>(context);
        });
    });

});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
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
