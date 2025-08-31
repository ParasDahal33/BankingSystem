namespace BankingAPI.Domain.Entities
{
    public class Payment
    {
        public Guid Id { get; set; }
        public PaymentType Type { get; set; }
        public decimal Amount { get; set; }
        public string Description { get; set; } = string.Empty;
        public string PayeeDetails { get; set; } = string.Empty;
        public Guid FromAccountId { get; set; }
        public PaymentStatus Status { get; set; } = PaymentStatus.Pending;
        public DateTime? ScheduledDate { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? ProcessedAt { get; set; }
        
        // Navigation properties
        public Account FromAccount { get; set; } = null!;
    }

    public enum PaymentType
    {
        Utility = 1,
        MobileRecharge = 2,
        OnlineShopping = 3,
        BillPayment = 4
    }

    public enum PaymentStatus
    {
        Pending = 1,
        Completed = 2,
        Failed = 3,
        Scheduled = 4
    }
}