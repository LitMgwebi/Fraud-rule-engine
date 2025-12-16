namespace high_value_service.Configurations;

public class KafkaTopicOptions
{
    public string? Input { get; set; } = null;
    public string? Flagged { get; set; } = null;
    public string? DeadLetter { get; set; } = null;
}