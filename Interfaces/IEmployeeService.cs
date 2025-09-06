
namespace BussPassApi.Interfaces
{
    using BussPassApi.ViewModels;
    public interface IEmployeeService
    {
        Task<EmployeeVm> GetEmployeeAsync(int empId);
    }
}
