using System.Text.Json;
using Confluent.Kafka;
using high_value_service.Configurations;
using high_value_service.Models;
using Microsoft.Extensions.Options;

namespace high_value_service.Services;

public sealed class KafkaConsumer(
    IServiceScopeFactory scopeFactory,
    IOptions<KafkaConsumerOptions> kafkaOptions,
    IOptions<KafkaTopicOptions> topicOptions,
    ILogger<KafkaConsumer> logger)
    : BackgroundService
{
    private readonly KafkaConsumerOptions _kafka = kafkaOptions.Value;
    private readonly KafkaTopicOptions _topics = topicOptions.Value;

    protected override async Task<Task> ExecuteAsync(CancellationToken stoppingToken)
    {
        var config = new ConsumerConfig
        {
            BootstrapServers = _kafka.BootstrapServers,
            GroupId = _kafka.GroupId,
            AutoOffsetReset = _kafka.AutoOffsetReset.ToLower() == "earliest"
                ? AutoOffsetReset.Earliest
                : AutoOffsetReset.Latest
        };

        using var consumer = new ConsumerBuilder<string, string>(config).Build();

        logger.LogInformation(
            "Starting Kafka consumer. Topic={Topic}, Group={Group}",
            _topics.Flagged,
            _kafka.GroupId
        );

        consumer.Subscribe(_topics.Flagged);

        try
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                var result = consumer.Consume(stoppingToken);

                if (result?.Message?.Value is null)
                {
                    logger.LogDebug("No message received");
                    continue;
                }

                FraudEvent? fraudEvent;

                try
                {
                    fraudEvent = JsonSerializer.Deserialize<FraudEvent>(
                        result.Message.Value,
                        new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        }
                    );
                }
                catch (JsonException ex)
                {
                    logger.LogError(
                        ex,
                        "Failed to deserialize FraudEvent. Payload={Payload}",
                        result.Message.Value
                    );
                    continue;
                }

                if (fraudEvent?.Transaction is null || fraudEvent.Rule is null)
                {
                    logger.LogWarning(
                        "Malformed FraudEvent received. Origin={Origin} | Flagged={Flagged}",
                        fraudEvent?.Origin,
                        fraudEvent?.FlaggedAt
                    );
                    continue;
                }
                logger.LogInformation(
                    "Fraud event consumed | EventId={TransactionId} | Rule={RuleId} | Severity={Severity} | Amount={Amount}",
                    fraudEvent.Transaction.TransactionId,
                    fraudEvent.Rule.RuleId,
                    fraudEvent.Rule.Severity,
                    fraudEvent.Transaction.Amount
                );

                using var scope = scopeFactory.CreateScope();
                var transactionService = scope.ServiceProvider.GetRequiredService<ITransactionService>();
                await transactionService.AddTransaction(fraudEvent, stoppingToken);
            }
        }
        catch (OperationCanceledException)
        {
            logger.LogInformation("Kafka consumer shutting down.");
        }
        finally
        {
            consumer.Close();
        }

        return Task.CompletedTask;
    }
}