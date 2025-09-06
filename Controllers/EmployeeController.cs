
using Microsoft.AspNetCore.Mvc;
using BussPassApi.Interfaces;
using BussPassApi.ViewModels;

namespace BussPassApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeService _service;
        public EmployeeController(IEmployeeService service)
        {
            _service = service;
        }


[HttpGet("{id:int}")]
public async Task<IActionResult> GetEmployee(int id)
{
    var employee = await _service.GetEmployeeAsync(id);
    return Ok(employee);
}

    }
}
