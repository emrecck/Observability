using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Observability.Shared.DTOs;
using Observability.Stock.API.Services;

namespace Observability.Stock.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StocksController(StockService stockService) : ControllerBase
    {
        [HttpGet]
        public ActionResult GetProductStockList()
        {
            return Ok(StockService.GetProductStocklist());
        }

        [HttpPost("check-and-payment-process")]
        public async Task<ActionResult> CheckAndPaymentProcess([FromBody] StockCheckAndPaymentProcessRequestDto request)
        {
            var headers = Request.Headers;

            var response = await stockService.CheckAndPaymentProcess(request);
            //if (!response.)
            //{
            //    return BadRequest(response);
            //}
            return new ObjectResult(response){ StatusCode = response.StatusCode };
        }
    }
}
