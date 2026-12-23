using System.Diagnostics.Metrics;

namespace Observability.MetricAPI.OpenTelemetry
{
    public static class OpenTelemetryMetric
    {
        private static readonly Meter meter = new Meter("Observability.MetricAPI", "1.0.0");

        public static Counter<int> OrderCreatedEventCounter = meter.CreateCounter<int>("order.created.event.counter");
    }
}
