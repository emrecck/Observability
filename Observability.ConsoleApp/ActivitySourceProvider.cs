using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace Observability.ConsoleApp
{
    internal static class ActivitySourceProvider
    {
        public static readonly ActivitySource Instance = new(OpenTelemetryConstants.ActivitySourceName);
        public static readonly ActivitySource FileInstance = new("Observability.ConsoleApp.File");
    }
}
