
using BussPassApi.Interfaces;
using BussPassApi.ViewModels;

namespace BussPassApi.Services
{
    public class TempPassService : ITempPassService
    {
        private readonly ITempPassRepository _repo;
        public TempPassService(ITempPassRepository repo)
        {
            _repo = repo;
        }


public async Task<string> CreateTempPassAsync(TempPassVm vm)
{
    return await _repo.CreateTempPassAsync(vm);
}

    }
}
