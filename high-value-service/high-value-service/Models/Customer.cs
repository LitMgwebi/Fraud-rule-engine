using System.ComponentModel.DataAnnotations;

namespace high_value_service.Models;

public class Customer
{
    [Key]
    public required Guid CustomerId { get; set; }
    public Cohort? Cohort { get; set; } = null;
    public Kyc? Kyc { get; set; } = null;
}