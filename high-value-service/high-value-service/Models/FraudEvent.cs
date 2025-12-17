using System.ComponentModel.DataAnnotations;

namespace high_value_service.Models;

public class FraudEvent
{
    public DateTime FlaggedAt { get; set; }
    public string? Reason { get; set; }

    public Rule? Rule { get; set; }
    public TransactionEvent? Transaction { get; set; }

    public string? Origin { get; set; }
    public object? RawPayload { get; set; }
    public Audit? Audit { get; set; }
}