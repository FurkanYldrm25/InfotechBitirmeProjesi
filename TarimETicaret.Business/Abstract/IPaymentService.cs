using TarimETicaret.Entity.DTOs;

namespace TarimETicaret.Business.Abstract
{
    public interface IPaymentService
    {
        Task<PaymentResult> ProcessPaymentAsync(PaymentRequest request);
    }
}
