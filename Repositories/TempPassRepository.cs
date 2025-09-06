
using System.Data;
using System.Data.SqlClient;
using BussPassApi.Interfaces;
using BussPassApi.ViewModels;

namespace BussPassApi.Repositories
{
    public class TempPassRepository : ITempPassRepository
    {
        private readonly IConfiguration _config;
        public TempPassRepository(IConfiguration config)
        {
            _config = config;
        }


public async Task<string> CreateTempPassAsync(TempPassVm vm)
{
    // Stored procedure stub: BPR_TempPass_InsertDetails or similar
    throw new NotImplementedException("Add ADO.NET code to call temp pass SP and map response");
}

    }
}
