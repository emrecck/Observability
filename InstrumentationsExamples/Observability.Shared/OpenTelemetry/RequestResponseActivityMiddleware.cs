using Microsoft.AspNetCore.Http;
using Microsoft.IO;
using System.Diagnostics;

namespace Observability.Shared.OpenTelemetry
{
    public class RequestResponseActivityMiddleware(RequestDelegate next)
    {
        private readonly RecyclableMemoryStreamManager _recyclableMemoryStreamManager = new();

        public async Task InvokeAsync(HttpContext context)
        {
            await AddRequestBodyIntoActivityAsync(context);
            await AddResponseBodyIntoActivityAsync(context);
        }

        private async Task AddRequestBodyIntoActivityAsync(HttpContext context)
        {
            context.Request.EnableBuffering();

            var requestBodyStreamReader = new StreamReader(context.Request.Body);
            var requestBody = await requestBodyStreamReader.ReadToEndAsync(context.RequestAborted);
            Activity.Current?.SetTag("http.request.body", requestBody);
            context.Request.Body.Position = 0; // Reset the stream position to allow further reading of the request body by other middleware or controllers.
        }

        private async Task AddResponseBodyIntoActivityAsync(HttpContext context)
        {
            var response = context.Response.Body;
            await using var responseBodyStream = _recyclableMemoryStreamManager.GetStream();
            context.Response.Body = responseBodyStream;

            await next(context);

            responseBodyStream.Position = 0; // Reset the stream position to read the response body from the beginning.
            var responseBody = await new StreamReader(responseBodyStream).ReadToEndAsync(context.RequestAborted);
            Activity.Current?.SetTag("http.response.body", responseBody);
            responseBodyStream.Position = 0;
            await responseBodyStream.CopyToAsync(response, context.RequestAborted); // Copy the response body back to the original response stream.
        }
    }
}
