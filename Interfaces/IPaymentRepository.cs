
namespace BussPassApi.Interfaces
{
    using BussPassApi.ViewModels;
    public interface IPaymentRepository
    {
        Task<string> InitiatePaymentAsync(PaymentVm vm);
        // Add payment SP stubs
    }
}
