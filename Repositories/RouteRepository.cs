
using System.Data;
using System.Data.SqlClient;
using BussPassApi.Interfaces;
using BussPassApi.ViewModels;

namespace BussPassApi.Repositories
{
    public class RouteRepository : IRouteRepository
    {
        private readonly IConfiguration _config;
        public RouteRepository(IConfiguration config)
        {
            _config = config;
        }


public async Task<IEnumerable<RouteVm>> GetLocationsAsync()
{
    // Stored procedure stub: BPR_GetLocation
    throw new NotImplementedException("Add ADO.NET code to call BPR_GetLocation and map results to RouteVm list");
}

public async Task<IEnumerable<RouteVm>> GetRoutesByLocationAsync(string location, int serviceType, int empId)
{
    // Stored procedure stub: BPR_GetRouteNo
    // Parameters to add: @Location, @MEmpID, @ServiceType
    throw new NotImplementedException("Add ADO.NET code to call BPR_GetRouteNo with parameters and map results to RouteVm list");
}

    }
}
