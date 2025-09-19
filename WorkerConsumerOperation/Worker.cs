using Business.Interfaces;

namespace WorkerConsumerOperation;

public class Worker : BackgroundService
{
    private readonly IKafkaConsumerService _consumer;
    private readonly IMessageHandler _handler;
    private readonly ILogger<Worker> _logger;

    public Worker(IKafkaConsumerService consumer, IMessageHandler handler, ILogger<Worker> logger)
    {
        _consumer = consumer;
        _handler = handler;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("KafkaConsumerWorker iniciado.");

        while (!stoppingToken.IsCancellationRequested)
        {
            var message = await _consumer.ConsumeAsync(stoppingToken);

            if (message is null)
                continue;

            try
            {
                await _handler.HandleAsync(message, stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao processar mensagem.");
            }
        }

        _logger.LogInformation("KafkaConsumerWorker finalizando...");
    }
}