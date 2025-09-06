
using BussPassApi.Interfaces;
using BussPassApi.ViewModels;

namespace BussPassApi.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _repo;
        public EmployeeService(IEmployeeRepository repo)
        {
            _repo = repo;
        }


public async Task<EmployeeVm> GetEmployeeAsync(int empId)
{
    // Business logic wrapper - call repository
    return await _repo.GetEmployeeAsync(empId);
}

    }
}
