using System.ComponentModel.DataAnnotations;

namespace high_value_service.Models;

public class Audit
{
    [Key]
    public string TransactionId { get; set; } = default!;
    public string? ProcessedBy { get; set; }
    public DateTime ProcessedAt { get; set; }
    // navigation
    public TransactionEvent Transaction { get; set; } = default!;
}