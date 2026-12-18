using Microsoft.AspNetCore.Mvc;
using Observability.Shared.DTOs;

namespace Observability.Payment.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentProcessController : ControllerBase
    {

        [HttpPost]
        public IActionResult Create(CreatePaymentRequestDto request)
        {
            decimal balance = 1100;
            if (request.Balance > balance)
            {
                return BadRequest(ResponseDto<CreatePaymentResponseDto>.Fail(400, "Insufficient balance"));
            }
            return Ok(ResponseDto<CreatePaymentResponseDto>.Success(new CreatePaymentResponseDto("Payment Process is completed successfully")));
        }
    }
}
