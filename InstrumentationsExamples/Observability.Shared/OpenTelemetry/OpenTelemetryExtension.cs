using MassTransit.Logging;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using System.Diagnostics;

namespace Observability.Shared.OpenTelemetry
{
    public static class OpenTelemetryExtension
    {
        public static void AddOpenTelemetryExtension(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<OpenTelemetrySettings>(configuration.GetSection("OpenTelemetrySettings"));
            var settings = configuration.GetSection("OpenTelemetrySettings").Get<OpenTelemetrySettings>();
            ActivitySourceProvider.Instance = new ActivitySource(settings!.ActivitySourceName);

            services.AddOpenTelemetry().WithTracing(cfg =>
            {
                cfg.AddSource(settings.ActivitySourceName);
                cfg.AddSource(DiagnosticHeaders.DefaultListenerName);
                cfg.ConfigureResource(resource =>
                {
                    resource.AddService(settings.ServiceName, serviceVersion: settings.ServiceVersion);
                });
                cfg.AddAspNetCoreInstrumentation(options =>                                         // Request-response trace
                {
                    options.Filter = context => context.Request.Path.StartsWithSegments("/api", StringComparison.InvariantCultureIgnoreCase);
                    //options.RecordException = true;
                    //options.EnrichWithException = (activity, exception) =>
                    //{
                    //    activity.SetTag("exception.type", exception.GetType().FullName);
                    //    activity.SetTag("exception.message", exception.Message);
                    //    activity.SetTag("exception.stacktrace", exception.StackTrace);
                    //};
                });
                cfg.AddEntityFrameworkCoreInstrumentation(efconfigure =>
                {
                    efconfigure.Filter = (dbContext, eventData) => dbContext is not null;
                    efconfigure.EnrichWithIDbCommand = (activity, command) =>
                    {
                        activity.SetTag("db.command", command.CommandText);
                    };
                });
                cfg.AddHttpClientInstrumentation(options =>                                           // Outgoing HTTP request trace
                {
                    // Elastic e yapılan isteklerin trace edilmesini engellemek için filtreleme yapıyoruz
                    options.FilterHttpWebRequest = (request) =>
                    {
                        return !request.RequestUri.AbsoluteUri.Contains("9200", StringComparison.InvariantCulture);
                    };


                    options.EnrichWithHttpRequestMessage = async (activity, request) =>
                    {
                        activity.SetTag("http.request.headers", request.Headers.ToString());
                        var requestContent = "empty";
                        if (request.Content is not null)
                            requestContent = await request.Content.ReadAsStringAsync();
                        activity.SetTag("http.request.body", requestContent);
                    };
                    options.EnrichWithHttpResponseMessage = async (activity, response) =>
                    {
                        activity.SetTag("http.response.headers", response.Headers.ToString());
                        var responseContent = "empty";
                        if (response.Content is not null)
                            responseContent = await response.Content.ReadAsStringAsync();
                        activity.SetTag("http.response.body", responseContent);
                    };
                    options.RecordException = true;
                });
                cfg.AddRedisInstrumentation(options =>                                                        // Redis trace
                {
                    options.SetVerboseDatabaseStatements = true;
                    options.FlushInterval = TimeSpan.FromSeconds(1);
                });
                cfg.AddConsoleExporter();                                                           // Export traces to console
                cfg.AddOtlpExporter();                                                              // Export traces to OTLP endpoint (e.g., Jaeger, Zipkin, OpenTelemetry Collector)
            });
        }
    }
}
