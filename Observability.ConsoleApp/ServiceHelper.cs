using System;
using System.Collections.Generic;
using System.Text;

namespace Observability.ConsoleApp;

internal class ServiceHelper
{
    internal async Task Work1()
    {
        using var activity = ActivitySourceProvider.Instance.StartActivity();

        var serviceOne = new ServiceOne();

        Console.WriteLine($"MakeRequestGoogle çağrıldı: {await serviceOne.MakeRequestGoogle()}");
        Console.WriteLine("Work1 tamamlandı");
    }
}
