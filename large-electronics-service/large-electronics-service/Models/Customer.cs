namespace large_electronics_service.Models;

public class Customer
{
    public string CustomerId { get; set; } = default!;
    public Cohort? Cohort { get; set; } = null;
    public Kyc? Kyc { get; set; } = null;
}