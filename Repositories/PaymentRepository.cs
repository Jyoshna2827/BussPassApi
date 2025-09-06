
using System.Data;
using System.Data.SqlClient;
using BussPassApi.Interfaces;
using BussPassApi.ViewModels;

namespace BussPassApi.Repositories
{
    public class PaymentRepository : IPaymentRepository
    {
        private readonly IConfiguration _config;
        public PaymentRepository(IConfiguration config)
        {
            _config = config;
        }


public async Task<string> InitiatePaymentAsync(PaymentVm vm)
{
    // Implement payment SP call or integration
    throw new NotImplementedException("Add ADO.NET code to call payment SP or integrate payment gateway here");
}

    }
}
