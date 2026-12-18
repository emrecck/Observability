using Observability.Shared.DTOs;

namespace Observability.Stock.API.ExternalServices
{
    public class PaymentService(HttpClient client)
    {
        public async Task<(bool isSuccess, string? failMessage)> CreatePayment(CreatePaymentRequestDto request)
        {
            var response = await client.PostAsJsonAsync("paymentProcess", request);

            var responseContent = await response.Content.ReadFromJsonAsync<ResponseDto<CreatePaymentResponseDto>>();
            
            return response.IsSuccessStatusCode ? (true, null) : (false, responseContent?.Errors?.FirstOrDefault());
        }
    }
}
