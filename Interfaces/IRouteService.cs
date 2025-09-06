
namespace BussPassApi.Interfaces
{
    using BussPassApi.ViewModels;
    public interface IRouteService
    {
        Task<IEnumerable<RouteVm>> GetLocationsAsync();
        Task<IEnumerable<RouteVm>> GetRoutesByLocationAsync(string location, int serviceType, int empId);
    }
}
