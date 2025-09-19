namespace Business.Interfaces;

public interface IMessageHandler
{
    Task HandleAsync(string message, CancellationToken cancellationToken);
}
