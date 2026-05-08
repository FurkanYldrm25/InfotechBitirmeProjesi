using System;
using System.Collections.Generic;
using System.Text;

namespace TarimETicaret.Entity
{
    public class Payment : BaseEntity
    {
        public DateTime PaymentDate { get; set; } = DateTime.Now;
        public decimal Amount { get; set; }
        public string PaymentMethod { get; set; } = null!;
        public bool IsSuccessful { get; set; }
        public string? TransactionReference { get; set; }
        //Aslında ödeme referansıdır. Örneğin bankaya ödeme yapıldığında sanal postan dönen işlem kayıt numarası buraya kaydedilebilir. Böylece müşterinin ödemeyi ne şekilde hangi tarihte neye istinaden yaptığını ispatlar nitelikte bir veri elde edilir. Burası şimdilik ? ile nullable yapılmıştır çünkü ödeme altyapısı simüle edilecektir.

        public int OrderId { get; set; }
        public Order Order { get; set; } = null!;
    }
}
