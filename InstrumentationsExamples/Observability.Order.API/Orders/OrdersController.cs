using MassTransit;
using Microsoft.AspNetCore.Mvc;
using Observability.Shared.Events;

namespace Observability.Order.API.Orders;

[Route("api/[controller]")]
[ApiController]
public partial class OrdersController(OrderService orderService, IPublishEndpoint publishEndpoint) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create(OrderCreateRequestDto orderCreateRequest, CancellationToken ct)
    {
        var response = await orderService.CreateOrderAsync(orderCreateRequest, ct);

        return new ObjectResult(response) { StatusCode = response.StatusCode };
    }

    [HttpGet]
    public async Task<IActionResult> SendCreateOrderEvent()
    {
        await publishEndpoint.Publish(new OrderCreatedEvent("ORD-12345678"));

        return Ok();
    }
}
