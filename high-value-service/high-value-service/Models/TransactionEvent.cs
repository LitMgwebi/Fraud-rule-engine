using System.ComponentModel.DataAnnotations;

namespace high_value_service.Models;

public class TransactionEvent
{
    [Key]
    public string TransactionId { get; set; } = default!;

    public string? AccountId { get; set; }
    public string? CustomerId { get; set; }

    public decimal Amount { get; set; }
    public string? Currency { get; set; }
    public DateTime Timestamp { get; set; }

    // Fraud decision
    public bool IsFlagged { get; set; }
    public string? RuleId { get; set; }
    public int? RuleVersion { get; set; }
    public string? RuleSeverity { get; set; }
    public string? RuleDescription { get; set; }
    public string? RuleReason { get; set; }
    public DateTime? FlaggedAt { get; set; }

    // Snapshots
    public Account? Account { get; set; }
    public Merchant? Merchant { get; set; }
    public Customer? Customer { get; set; }

    // ✅ NEW: Audit
    public Audit? Audit { get; set; }
}