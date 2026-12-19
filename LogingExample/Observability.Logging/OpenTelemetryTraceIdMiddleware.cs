using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Diagnostics;

namespace Observability.Logging;

public class OpenTelemetryTraceIdMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context)
    {
        // Get the logger from the DI container
        var logger = context.RequestServices.GetRequiredService<ILogger<OpenTelemetryTraceIdMiddleware>>();

        // Get the current trace ID from OpenTelemetry
        var traceId = Activity.Current?.TraceId.ToString();

        using (logger.BeginScope("{@traceId}", traceId))
        {
            await next(context);
        }
    }
}
