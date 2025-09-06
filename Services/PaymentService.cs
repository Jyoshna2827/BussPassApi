
using BussPassApi.Interfaces;
using BussPassApi.ViewModels;

namespace BussPassApi.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IPaymentRepository _repo;
        public PaymentService(IPaymentRepository repo)
        {
            _repo = repo;
        }


public async Task<string> InitiatePaymentAsync(PaymentVm vm)
{
    return await _repo.InitiatePaymentAsync(vm);
}

    }
}
