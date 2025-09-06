
using BussPassApi.Interfaces;
using BussPassApi.ViewModels;

namespace BussPassApi.Services
{
    public class RouteService : IRouteService
    {
        private readonly IRouteRepository _repo;
        public RouteService(IRouteRepository repo)
        {
            _repo = repo;
        }


public async Task<IEnumerable<RouteVm>> GetLocationsAsync()
{
    return await _repo.GetLocationsAsync();
}

public async Task<IEnumerable<RouteVm>> GetRoutesByLocationAsync(string location, int serviceType, int empId)
{
    // You can add additional business rules here (e.g., disable de-registration during registration)
    return await _repo.GetRoutesByLocationAsync(location, serviceType, empId);
}

    }
}
