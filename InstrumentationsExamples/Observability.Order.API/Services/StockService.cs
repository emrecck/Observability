using Observability.Shared.DTOs;

namespace Observability.Order.API.Services;

public class StockService(HttpClient httpClient)
{
    public async Task<(bool isSucces, string? failMessage)> CheckAndPaymentProcessAsync(StockCheckAndPaymentProcessRequestDto request)
    {
        var response = await httpClient.PostAsJsonAsync("check-and-payment-process", request);
        var responseContent = await response.Content.ReadFromJsonAsync<ResponseDto<StockCheckAndPaymentProcessResponseDto>>();

        return response.IsSuccessStatusCode ? (true, null) : (false, responseContent?.Errors.FirstOrDefault());
    }
}
