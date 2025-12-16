using System.ComponentModel.DataAnnotations;

namespace high_value_service.Models;

public class FraudEvent
{
    [Key]
    public Guid EventId { get; init; }
    public string? EventType { get; init; } = null;
    public int EventVersion { get; init; }
    public DateTime OccurredAt { get; set; }
    public string? Source { get; set; } = null;
    public Rule? Rule { get; set; } = null;
    public TransactionEvent? Transaction { get; set; } = null;
}