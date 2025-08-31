namespace BankingAPI.Domain.Entities
{
    public class Card
    {
        public Guid Id { get; set; }
        public string CardNumber { get; set; } = string.Empty;
        public string CardHolderName { get; set; } = string.Empty;
        public DateTime ExpiryDate { get; set; }
        public string CVV { get; set; } = string.Empty;
        public CardType Type { get; set; }
        public CardStatus Status { get; set; } = CardStatus.Active;
        public decimal CreditLimit { get; set; }
        public Guid UserId { get; set; }
        public Guid AccountId { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        
        // Navigation properties
        public User User { get; set; } = null!;
        public Account Account { get; set; } = null!;
    }

    public enum CardType
    {
        Debit = 1,
        Credit = 2
    }

    public enum CardStatus
    {
        Active = 1,
        Blocked = 2,
        Expired = 3,
        Cancelled = 4,
        PendingApproval = 5
    }
}