using Business.Handlers;
using Business.Interfaces;
using Infrastructure.Kafka;
using WorkerConsumerOperation;


var host = Host.CreateDefaultBuilder(args)
    .ConfigureServices((context, services) =>
    {
        // Infra (Kafka)
        services.AddKafkaConsumer(context.Configuration);

        // Handler (Application)
        services.AddSingleton<IMessageHandler, ConsoleLogMessageHandler>();

        // Worker
        services.AddHostedService<Worker>();
    })
    .Build();

await host.RunAsync();
