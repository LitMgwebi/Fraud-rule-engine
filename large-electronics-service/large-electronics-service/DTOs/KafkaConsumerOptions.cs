namespace large_electronics_service.Configurations;

public class KafkaConsumerOptions
{
    public string? BootstrapServers { get; set; }
    public string? GroupId { get; set; }
    public string? AutoOffsetReset { get; set; }
}