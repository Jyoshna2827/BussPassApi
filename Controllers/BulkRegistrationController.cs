using Microsoft.AspNetCore.Mvc;
using BussPassApi.Models;
using BussPassApi.Interfaces;

namespace BussPassApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BulkRegistrationController : ControllerBase
    {
        private readonly IBulkRegistrationService _service;

               public BulkRegistrationController(IBulkRegistrationService service)
        {
            _service = service;
        }

        [HttpPost("register")]
        public IActionResult Register([FromBody] BulkRegistrationDto dto)
        {
            var result = _service.RegisterBulk(dto);
            return Ok(new { success = result > 0, rowsAffected = result });
        }
    }
}
