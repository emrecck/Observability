using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace Observability.ConsoleApp
{
    internal class ServiceOne
    {
        static HttpClient httpClient = new HttpClient();
        internal async Task<int> MakeRequestGoogle()
        {
            using var activity = ActivitySourceProvider.Instance.StartActivity();

            var tags = new ActivityTagsCollection
            {
                { "http.method", "GET" },
                { "http.url", "https://www.google.com" }
            };
            activity?.AddEvent(new ActivityEvent("MakeRequestGoogle called", tags: tags));

            var result = await httpClient.GetAsync("https://www.google.com");

            var response = await result.Content.ReadAsStringAsync();

            tags.Add("http.status_code", (int)result.StatusCode);
            tags.Add("response length", response.Length);
            activity?.AddEvent(new ActivityEvent("MakeRequestGoogle completed", tags: tags));

            var serviceTwo = new ServiceTwo();

            var fileLength = await serviceTwo.WriteToFile("Hello World");


            return response.Length;
        }
    }
}
