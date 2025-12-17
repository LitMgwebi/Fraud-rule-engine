namespace large_electronics_service.Models;

public class Merchant
{
    public string? MerchantId { get; set; } = null;
    public string? Name { get; set; } = null;
    public string? Category { get; set; } = null;
    public double? RiskScore { get; set; }
}