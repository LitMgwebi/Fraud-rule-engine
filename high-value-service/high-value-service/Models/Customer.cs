using System.ComponentModel.DataAnnotations;

namespace high_value_service.Models;

public class Customer
{
    public string CustomerId { get; set; } = default!;
    public Cohort? Cohort { get; set; } = null;
    public Kyc? Kyc { get; set; } = null;
}