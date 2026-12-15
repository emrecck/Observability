using System;
using System.Collections.Generic;
using System.Text;

namespace Observability.ConsoleApp
{
    internal class ServiceTwo
    {
        internal async Task<int> WriteToFile(string text)
        {
            using var activity = ActivitySourceProvider.Instance.StartActivity("WriteToFile", kind: System.Diagnostics.ActivityKind.Internal);

            await File.WriteAllTextAsync("myFile.txt", text);

            return (await File.ReadAllTextAsync("myFile.txt")).Length;
        }
    }
}
