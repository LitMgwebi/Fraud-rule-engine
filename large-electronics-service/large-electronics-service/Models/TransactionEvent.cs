using System.ComponentModel.DataAnnotations;

namespace large_electronics_service.Models;

public class TransactionEvent
{
    [Key]
    public string TransactionId { get; set; } = default!;

    public string? AccountId { get; set; }
    public string? CustomerId { get; set; }

    public decimal Amount { get; set; }
    public string? Currency { get; set; }
    public DateTime Timestamp { get; set; }

    public bool IsFlagged { get; set; }
    public string? RuleId { get; set; }
    public int? RuleVersion { get; set; }
    public string? RuleSeverity { get; set; }
    public string? RuleDescription { get; set; }
    public string? RuleReason { get; set; }
    public DateTime? FlaggedAt { get; set; }

    public Account? Account { get; set; }
    public Merchant? Merchant { get; set; }
    public Customer? Customer { get; set; }

    public Audit? Audit { get; set; }
}