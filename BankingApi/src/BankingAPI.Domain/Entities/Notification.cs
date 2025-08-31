namespace BankingAPI.Domain.Entities
{
    public class Notification
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public NotificationType Type { get; set; }
        public bool IsRead { get; set; }
        public Guid UserId { get; set; }
        public DateTime CreatedAt { get; set; }
        
        // Navigation properties
        public User User { get; set; } = null!;
    }

    public enum NotificationType
    {
        Transaction = 1,
        Security = 2,
        Account = 3,
        Card = 4,
        Payment = 5
    }
}