using Observability.ConsoleApp;
using OpenTelemetry;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using System.Diagnostics;

Console.WriteLine("Hello, World!");

ActivitySource.AddActivityListener(new ActivityListener
{
    ShouldListenTo = source => source.Name == ActivitySourceProvider.FileInstance.Name,
    ActivityStarted = activity => Console.WriteLine($"Activity started: {activity.DisplayName}"),
    ActivityStopped = activity => Console.WriteLine($"Activity stopped: {activity.DisplayName}")
});

using var fileTraceProvider = Sdk.CreateTracerProviderBuilder()
    .AddSource(ActivitySourceProvider.FileInstance.Name)
    .Build();

using var traceProvider = Sdk.CreateTracerProviderBuilder()
    .AddSource(OpenTelemetryConstants.ActivitySourceName)
    .ConfigureResource(configure =>
    {
        configure.AddService(OpenTelemetryConstants.ServiceName, serviceVersion: OpenTelemetryConstants.ServiceVersion)
        .AddAttributes(new Dictionary<string, object>
        {
            ["environment"] = "development",
            ["application"] = "Observability.ConsoleApp"
        });
    })
    .AddConsoleExporter()
    .AddOtlpExporter(options =>
    {
        if (Environment.GetEnvironmentVariable("OTEL_EXPORTER_OTLP_TRACES_ENDPOINT") is null &&
            Environment.GetEnvironmentVariable("OTEL_EXPORTER_OTLP_ENDPOINT") is null)
        {
            options.Endpoint = new Uri("http://localhost:14317");
        }
    })
    .Build();

var serviceHelper = new ServiceHelper();
await serviceHelper.Work1();

if (!traceProvider.ForceFlush())
{
    Console.Error.WriteLine("Trace verileri zamanında dışa aktarılamadı.");
}

Console.ReadLine();