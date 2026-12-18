using Observability.Shared.DTOs;

namespace Observability.Order.API.Orders
{
    public record OrderCreateRequestDto(int UserId, List<OrderItemDto> OrderItems);
}
