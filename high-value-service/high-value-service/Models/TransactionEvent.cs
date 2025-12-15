namespace high_value_service.Models;

public class TransactionEvent
{
    public string? TransactionId { get; set; } = null;
    public string? AccountId { get; set; } = null;
    public string? CustomerId { get; set; } = null;
    public decimal Amount { get; set; }
    public string? Currency { get; set; } = null;
    public DateTime Timestamp { get; set; }

    public Account? Account { get; set; } = null;
    public Merchant? Merchant { get; set; } = null;
    public Customer? Customer { get; set; } = null;
}