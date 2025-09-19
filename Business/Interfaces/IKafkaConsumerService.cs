namespace Business.Interfaces;

public interface IKafkaConsumerService
{
    Task<string?> ConsumeAsync(CancellationToken cancellationToken);
}
