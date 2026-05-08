namespace TarimETicaret.Entity.DTOs
{
    public class PaymentResult
    {
        public bool IsSuccessful { get; set; }
        public string? TransactionReference { get; set; }
        public string? ErrorMessage { get; set; }
    }
}
