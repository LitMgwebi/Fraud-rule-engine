namespace high_value_service.Configurations;

public class KafkaConsumerOptions
{
    public string? BootstrapServers { get; set; } = null;
    public string? GroupId { get; set; } = null;
    public string? AutoOffsetReset { get; set; } = "earliest";
}