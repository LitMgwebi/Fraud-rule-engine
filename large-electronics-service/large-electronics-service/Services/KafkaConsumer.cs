using System.Text.Json;
using Confluent.Kafka;
using large_electronics_service.Configurations;
using large_electronics_service.Models;
using Microsoft.Extensions.Options;

namespace large_electronics_service.Services;

public sealed class KafkaConsumer(
    IServiceScopeFactory scopeFactory,
    IOptions<KafkaConsumerOptions> kafkaOptions,
    IOptions<KafkaTopicOptions> topicOptions,
    ILogger<KafkaConsumer> logger)
    : BackgroundService
{
    private readonly KafkaConsumerOptions _kafka = kafkaOptions.Value;
    private readonly KafkaTopicOptions _topics = topicOptions.Value;

   protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (string.IsNullOrWhiteSpace(_kafka.GroupId))
        {
            throw new InvalidOperationException(
                "Kafka group-id is missing. Check spring:kafka configuration."
            );
        }
        var config = new ConsumerConfig
        {
            BootstrapServers = _kafka.BootstrapServers,
            GroupId = _kafka.GroupId,
            AutoOffsetReset = _kafka.AutoOffsetReset?.ToLower() == "earliest"
                ? AutoOffsetReset.Earliest
                : AutoOffsetReset.Latest
        };


        logger.LogInformation(
            "Kafka consumer starting. Topic={Topic}, Group={Group}",
            _topics.Flagged,
            _kafka.GroupId
        );

        while (!stoppingToken.IsCancellationRequested)
        {
            using var consumer = new ConsumerBuilder<string, string>(config).Build();

            try
            {
                consumer.Subscribe(_topics.Flagged);

                logger.LogInformation("Kafka consumer subscribed. Waiting for messages...");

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
                        var jsonOptions = new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        };

                        jsonOptions.Converters.Add(new UnixEpochDateTimeConverter());

                        fraudEvent = JsonSerializer.Deserialize<FraudEvent>(
                            result.Message.Value,
                            jsonOptions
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
                            "Malformed FraudEvent received. Origin={Origin} | FlaggedAt={FlaggedAt}",
                            fraudEvent?.Origin,
                            fraudEvent?.FlaggedAt
                        );
                        continue;
                    }

                    logger.LogInformation(
                        "Fraud event consumed | TxnId={TransactionId} | Rule={RuleId} | Severity={Severity} | Amount={Amount}",
                        fraudEvent.Transaction.TransactionId,
                        fraudEvent.Rule.RuleId,
                        fraudEvent.Rule.Severity,
                        fraudEvent.Transaction.Amount
                    );

                    using var scope = scopeFactory.CreateScope();
                    var transactionService =
                        scope.ServiceProvider.GetRequiredService<ITransactionService>();

                    await transactionService.AddTransaction(fraudEvent, stoppingToken);
                }
            }
            catch (ConsumeException ex)
            {
                logger.LogError(
                    ex,
                    "Kafka consume error. Retrying in 5 seconds..."
                );
            }
            catch (KafkaException ex)
            {
                logger.LogError(
                    ex,
                    "Kafka unavailable. Retrying in 5 seconds..."
                );
            }
            catch (OperationCanceledException)
            {
                logger.LogInformation("Kafka consumer shutting down.");
                break;
            }
            catch (Exception ex)
            {
                logger.LogError(
                    ex,
                    "Unexpected error in Kafka consumer. Retrying in 5 seconds..."
                );
            }
            finally
            {
                try
                {
                    consumer.Close();
                }
                catch (Exception ex)
                {
                    logger.LogError(
                        ex,
                        "Unexpected error while closing consumer."
                    );
                }
            }

            await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
        } 
        logger.LogInformation("Kafka consumer stopped.");
    }
}