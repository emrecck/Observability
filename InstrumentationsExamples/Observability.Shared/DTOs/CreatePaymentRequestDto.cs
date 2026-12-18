namespace Observability.Shared.DTOs;

public record CreatePaymentRequestDto(string OrderCode, decimal Balance);
