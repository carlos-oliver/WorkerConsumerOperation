using Business.Interfaces;

namespace Business.Handlers;

public class ConsoleLogMessageHandler : IMessageHandler
{
    public Task HandleAsync(string message, CancellationToken cancellationToken)
    {
        Console.WriteLine($"[HANDLER] Mensagem recebida: {message}");
        return Task.CompletedTask;
    }
}
