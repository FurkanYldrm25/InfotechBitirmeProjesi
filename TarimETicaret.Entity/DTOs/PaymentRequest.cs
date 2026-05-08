namespace TarimETicaret.Entity.DTOs
{
    public class PaymentRequest
    {
        public int OrderId { get; set; }
        public decimal Amount { get; set; }
        public string CardNumber { get; set; } = null!;
        public string CardHolder { get; set; } = null!;
        public string ExpiryDate { get; set; } = null!;
        public string Cvv { get; set; } = null!;
    }
}
