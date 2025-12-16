namespace high_value_service.Models;

public class Kyc
{
    public required Guid CustomerId { get; set; }
    public string? Level { get; set; } = null;
    public bool Verified { get; set; }

}