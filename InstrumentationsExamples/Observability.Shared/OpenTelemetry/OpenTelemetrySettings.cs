namespace Observability.Shared.OpenTelemetry
{
    public class OpenTelemetrySettings
    {
        public string ServiceName { get; set; } = default!;
        public string ServiceVersion {get;set; } = default!;
        public string ActivitySourceName {get;set; } = default!;
    }
}
