
using Microsoft.AspNetCore.Mvc;
using BussPassApi.Interfaces;
using BussPassApi.ViewModels;

namespace BussPassApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RouteController : ControllerBase
    {
        private readonly IRouteService _service;
        public RouteController(IRouteService service)
        {
            _service = service;
        }


[HttpGet("locations")]
public async Task<IActionResult> GetLocations()
{
    var list = await _service.GetLocationsAsync();
    return Ok(list);
}

[HttpGet("routes")]
public async Task<IActionResult> GetRoutes([FromQuery] string location, [FromQuery] int serviceType, [FromQuery] int empId)
{
    var list = await _service.GetRoutesByLocationAsync(location, serviceType, empId);
    return Ok(list);
}

    }
}
