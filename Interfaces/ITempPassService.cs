
namespace BussPassApi.Interfaces
{
    using BussPassApi.ViewModels;
    public interface ITempPassService
    {
        Task<string> CreateTempPassAsync(TempPassVm vm);
    }
}
