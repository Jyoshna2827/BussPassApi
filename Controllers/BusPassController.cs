using Microsoft.AspNetCore.Mvc;
using BussPassApi.ViewModels;
using BussPassApi.Interfaces;

namespace BussPassApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BusPassController : ControllerBase
    {
        private readonly ITempPassService _tempPassService;
        private readonly IPaymentService _paymentService;
        private readonly IRouteService _routeService;

        public BusPassController(ITempPassService tempPassService, IPaymentService paymentService, IRouteService routeService)
        {
            _tempPassService = tempPassService;
            _paymentService = paymentService;
            _routeService = routeService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] TempPassVm vm)
        {
            // Registration flow - placeholder; add validation/business rules later
            throw new NotImplementedException("Implement registration using repository SP stub and business rules");
        }

        [HttpPost("deregister")]
        public async Task<IActionResult> Deregister([FromBody] TempPassVm vm)
        {
            // De-registration flow - placeholder
            throw new NotImplementedException("Implement de-registration using repository SP stub and business rules");
        }

        [HttpPost("change")]
        public async Task<IActionResult> ChangeRoute([FromBody] TempPassVm vm)
        {
            // Change route flow - placeholder
            throw new NotImplementedException("Implement change route using repository SP stub and business rules");
        }

        [HttpGet("report/{empId:int}")]
        public async Task<IActionResult> GetReport(int empId)
        {
            // Provide pass/report details for employee
            throw new NotImplementedException("Implement report retrieval via repository SP stub");
        }
    }
}
