
namespace BussPassApi.ViewModels
{
    public class PaymentVm
    {
        public int EmpId { get; set; }
        public decimal Amount { get; set; }
        public string? PaymentRef { get; set; }
    }
}
