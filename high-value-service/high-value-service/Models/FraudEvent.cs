namespace high_value_service.Models;

public class FraudEvent
{
    public Guid EventId { get; set; }
    public string? EventType { get; set; } = null;
    public int EventVersion { get; set; }
    public DateTime OccurredAt { get; set; }
    public string? Source { get; set; } = null;
    public RuleInfo? Rule { get; set; } = null;
    public TransactionEvent? Transaction { get; set; } = null;
}