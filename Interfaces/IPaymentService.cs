
namespace BussPassApi.Interfaces
{
    using BussPassApi.ViewModels;
    public interface IPaymentService
    {
        Task<string> InitiatePaymentAsync(PaymentVm vm);
    }
}
