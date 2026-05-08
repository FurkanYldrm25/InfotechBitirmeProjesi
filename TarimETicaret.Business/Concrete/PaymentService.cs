using System;
using System.Collections.Generic;
using System.Text;
using TarimETicaret.Business.Abstract;
using TarimETicaret.Entity.DTOs;

namespace TarimETicaret.Business.Concrete
{
    public class PaymentService : IPaymentService
    {
        //Bu servis, gerçek ödeme işlemini simüle etmek için yazılmıştır.
        public Task<PaymentResult> ProcessPaymentAsync(PaymentRequest request)
        {
            var result = new PaymentResult
            {
                IsSuccessful = true,
                TransactionReference = Guid.NewGuid().ToString()
            };

            return Task.FromResult(result);
        }
    }
}
