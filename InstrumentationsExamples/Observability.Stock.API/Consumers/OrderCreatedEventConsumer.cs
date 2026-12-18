using MassTransit;
using Observability.Shared.Events;
using System.Diagnostics;

namespace Observability.Stock.API.Consumers
{
    public class OrderCreatedEventConsumer : IConsumer<OrderCreatedEvent>
    {
        public Task Consume(ConsumeContext<OrderCreatedEvent> context)
        {
            Activity.Current?.SetTag("OrderCode", context.Message.OrderCode);
            return Task.CompletedTask;
        }
    }
}
