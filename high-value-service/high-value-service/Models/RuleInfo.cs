namespace high_value_service.Models;

public class RuleInfo
{
    public string? RuleId { get; set; } = null;
    public int RuleVersion { get; set; }
    public string? Severity { get; set; } = null;
    public string? Description { get; set; } = null;

}