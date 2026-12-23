using Observability.Logging;
using Observability.Shared.Extensions;
using Observability.Shared.OpenTelemetry;

var builder = WebApplication.CreateBuilder(args);
builder.AddOpenTelemetryLogExtension();

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddOpenTelemetryExtension(builder.Configuration);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseMiddleware<OpenTelemetryTraceIdMiddleware>();

app.UseMiddleware<RequestResponseActivityMiddleware>();

app.UseExceptionMiddleware();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

await app.RunAsync();
