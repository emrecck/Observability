using System.Diagnostics;

namespace Observability.Shared.OpenTelemetry;

public static class ActivitySourceProvider
{
    public static ActivitySource Instance { get; set; }
}
