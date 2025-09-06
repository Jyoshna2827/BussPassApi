
using System.Data;
using System.Data.SqlClient;
using BussPassApi.Interfaces;
using BussPassApi.ViewModels;

namespace BussPassApi.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly IConfiguration _config;
        public EmployeeRepository(IConfiguration config)
        {
            _config = config;
        }


public async Task<EmployeeVm> GetEmployeeAsync(int empId)
{
    // Stored procedure stub: BPR_GetDetailsByMEmpID or similar
    // Fill parameters after connecting to VM
    throw new NotImplementedException("Add ADO.NET code and parameters here to call the SP and map result to EmployeeVm");
}

    }
}
