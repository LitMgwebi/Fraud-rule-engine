namespace large_electronics_service.Configurations;

public class KafkaTopicOptions
{
    public string? Input { get; set; }
    public string? Flagged { get; set; }
    public string? DeadLetter { get; set; }
}