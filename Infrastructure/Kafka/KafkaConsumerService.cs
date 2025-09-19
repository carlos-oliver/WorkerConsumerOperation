using Business.Interfaces;
using Confluent.Kafka;
using Microsoft.Extensions.Options;

namespace Infrastructure.Kafka;

public class KafkaConsumerService : IKafkaConsumerService
{
    private readonly KafkaSettings _settings;
    private readonly IConsumer<Ignore, string> _consumer;

    public KafkaConsumerService(IOptions<KafkaSettings> options)
    {
        _settings = options.Value ?? throw new ArgumentNullException(nameof(options));

        var config = new ConsumerConfig
        {
            BootstrapServers = _settings.BootstrapServers,
            GroupId = _settings.GroupId,
            AutoOffsetReset = AutoOffsetReset.Earliest,
            EnableAutoCommit = true
        };

        _consumer = new ConsumerBuilder<Ignore, string>(config).Build();
        _consumer.Subscribe(_settings.Topic);
    }

    public Task<string?> ConsumeAsync(CancellationToken cancellationToken)
    {
        try
        {
            var cr = _consumer.Consume(cancellationToken);
            return Task.FromResult(cr?.Message?.Value);
        }
        catch (OperationCanceledException)
        {
            return Task.FromResult<string?>(null);
        }
        catch (ConsumeException e)
        {
            Console.WriteLine($"[KAFKA] Erro no consumo: {e.Error.Reason}");
            return Task.FromResult<string?>(null);
        }
    }

}
