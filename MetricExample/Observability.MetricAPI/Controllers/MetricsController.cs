using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Observability.MetricAPI.OpenTelemetry;

namespace Observability.MetricAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MetricsController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetCounterMetrics()
        {
            OpenTelemetryMetric.OrderCreatedEventCounter.Add(1,
                new KeyValuePair<string, object?>("event", "add"),
                new KeyValuePair<string, object?>("queue.name", "event.created.queue"));

            return Ok();
        }
    }
}
