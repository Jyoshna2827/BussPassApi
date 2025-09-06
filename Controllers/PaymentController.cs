
using Microsoft.AspNetCore.Mvc;
using BussPassApi.Interfaces;
using BussPassApi.ViewModels;

namespace BussPassApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PaymentController : ControllerBase
    {
        private readonly IPaymentService _service;
        public PaymentController(IPaymentService service)
        {
            _service = service;
        }


[HttpPost("initiate")]
public async Task<IActionResult> Initiate([FromBody] PaymentVm vm)
{
    var refId = await _service.InitiatePaymentAsync(vm);
    return Ok(new { reference = refId });
}

[HttpGet("status/{empId:int}")]
public async Task<IActionResult> Status(int empId)
{
    // Placeholder
    throw new NotImplementedException("Implement payment status lookup");
}

    }
}
