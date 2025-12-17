namespace large_electronics_service.Models;

public class Kyc
{
    public string CustomerId { get; set; } = default!;
    public string? Level { get; set; } = null;
    public bool Verified { get; set; }

}