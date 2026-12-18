namespace Observability.Shared.DTOs;

public record StockCheckAndPaymentProcessRequestDto(string OrderCode, List<OrderItemDto> OrderItems);