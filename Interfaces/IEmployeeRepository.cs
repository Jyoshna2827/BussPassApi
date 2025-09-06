
namespace BussPassApi.Interfaces
{
    using BussPassApi.ViewModels;
    public interface IEmployeeRepository
    {
        Task<EmployeeVm> GetEmployeeAsync(int empId);
        // Add other stored-procedure stubs here later
    }
}
