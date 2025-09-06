
namespace BussPassApi.Interfaces
{
    using BussPassApi.ViewModels;
    public interface ITempPassRepository
    {
        Task<string> CreateTempPassAsync(TempPassVm vm);
        // Add temp-pass SP stubs
    }
}
