using Microsoft.Extensions.Caching.Hybrid;
using Observability.Order.API.Models;
using Observability.Order.API.Services;
using Observability.Shared.DTOs;
using Observability.Shared.OpenTelemetry;
using System.Diagnostics;
using System.Net;

namespace Observability.Order.API.Orders;

public class OrderService(AppDbContext context, StockService stockService, HybridCache cache, ILogger<OrderService> logger)
{
    public async Task<ResponseDto<OrderCreateResponseDto>> CreateOrderAsync(OrderCreateRequestDto orderCreateRequest, CancellationToken ct)
    {
        Activity.Current?.SetBaggage("order.userid", orderCreateRequest.UserId.ToString());


        var _ = await cache.GetOrCreateAsync(key: $"user-{orderCreateRequest.UserId}", async entry =>
        {
            return orderCreateRequest.UserId;
        }, tags: ["users", $"user-{orderCreateRequest.UserId}"], cancellationToken: ct);

        Activity.Current?.SetTag("Asp.Net Core (instrumentation) tag 1", "Asp.Net Core (instrumentation) tag value");
        using var activity = ActivitySourceProvider.Instance.StartActivity("CreateOrderAsync");
        activity?.AddEvent(new System.Diagnostics.ActivityEvent("Order creation started"));



        var order = new Models.Order
        {
            UserId = orderCreateRequest.UserId,
            Created = DateTime.UtcNow,
            OrderCode = $"ORD-{Guid.NewGuid().ToString().Substring(0, 8).ToUpper()}",
            OrderItems = [.. orderCreateRequest.OrderItems.Select(item => new Models.OrderItem
            {
                ProductId = item.ProductId,
                Count = item.Count,
                Price = item.Price
            })]
        };
        
        throw new StackOverflowException("Simulated StackOverflowException for testing purposes.");

        context.Orders.Add(order);
        await context.SaveChangesAsync(ct);

        logger.LogInformation("Order created with OrderCode: {@OrderCode} for UserId: {@UserId}", order.OrderCode, order.UserId);

        var (isSuccess, failMessage) = await stockService.CheckAndPaymentProcessAsync(new StockCheckAndPaymentProcessRequestDto(order.OrderCode, orderCreateRequest.OrderItems));

        if (!isSuccess)
        {
            return ResponseDto<OrderCreateResponseDto>.Fail(HttpStatusCode.InternalServerError.GetHashCode(), failMessage);
        }

        activity.SetTag("order.userid", orderCreateRequest.UserId);
        activity.AddEvent(new System.Diagnostics.ActivityEvent("Order creation completed"));

        return ResponseDto<OrderCreateResponseDto>.Success(new OrderCreateResponseDto(order.Id));
    }
}
