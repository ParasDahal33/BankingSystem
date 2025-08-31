namespace BankingAPI.Domain.Entities
{
    public class Transaction
    {
        public Guid Id { get; set; }
        public TransactionType Type { get; set; }
        public decimal Amount { get; set; }
        public string Description { get; set; } = string.Empty;
        public Guid FromAccountId { get; set; }
        public Guid? ToAccountId { get; set; }
        public TransactionStatus Status { get; set; } = TransactionStatus.Pending;
        public string? ReferenceNumber { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime ProcessedAt { get; set; }
        
        // Navigation properties
        public Account FromAccount { get; set; } = null!;
        public Account? ToAccount { get; set; }
    }

    public enum TransactionType
    {
        Deposit = 1,
        Withdrawal = 2,
        Transfer = 3,
        Payment = 4
    }

    public enum TransactionStatus
    {
        Pending = 1,
        Completed = 2,
        Failed = 3,
        Cancelled = 4
    }
}