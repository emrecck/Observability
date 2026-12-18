using Observability.Shared.DTOs;
using Observability.Stock.API.ExternalServices;
using System.Diagnostics;
using System.Net;

namespace Observability.Stock.API.Services;

public class StockService(PaymentService paymentService)
{
    public static Dictionary<int, int> GetProductStocklist() => new()
    {
        { 1, 100 },
        { 2, 50 },
        { 3, 200 },
        { 4, 75 },
        { 5, 150 }
    };

    public async Task<ResponseDto<StockCheckAndPaymentProcessResponseDto>> CheckAndPaymentProcess(StockCheckAndPaymentProcessRequestDto request)
    {

        var userId = Activity.Current?.GetBaggageItem("order.userid");




        var stockList = GetProductStocklist();

        var stockStatus = new List<(int productId, bool hasStockExist)>();

        foreach (var item in request.OrderItems)
        {
            var hasExist = stockList.Any(x => x.Key == item.ProductId && x.Value >= item.Count);

                stockStatus.Add((item.ProductId, hasExist));
        }

        if(!stockStatus.All(x => x.hasStockExist))
        {
            return ResponseDto<StockCheckAndPaymentProcessResponseDto>.Fail(HttpStatusCode.BadRequest.GetHashCode(), "Some products are out of stock.");
        }


        var paymentRequest = new CreatePaymentRequestDto(request.OrderCode, request.OrderItems.Sum(x => x.Price));

        var (isSuccess, failMessage) = await paymentService.CreatePayment(paymentRequest);

        if(!isSuccess)
        {
            return ResponseDto<StockCheckAndPaymentProcessResponseDto>.Fail(HttpStatusCode.BadRequest.GetHashCode(), failMessage);
        }

        return ResponseDto<StockCheckAndPaymentProcessResponseDto>.Success(new StockCheckAndPaymentProcessResponseDto("Stock check and payment process succeeded."));
    }
}
