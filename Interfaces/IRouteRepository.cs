
namespace BussPassApi.Interfaces
{
    using BussPassApi.ViewModels;
    public interface IRouteRepository
    {
        Task<IEnumerable<RouteVm>> GetLocationsAsync();
        Task<IEnumerable<RouteVm>> GetRoutesByLocationAsync(string location, int serviceType, int empId);
        // Add SP stubs later
    }
}
