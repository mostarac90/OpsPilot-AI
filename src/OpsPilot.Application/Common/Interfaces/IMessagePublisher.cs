namespace OpsPilot.Application.Common.Interfaces;    

public interface IMessagePublisher
{
    Task PublishAsync(
       string messageId,
       string type,
       string payload,
       CancellationToken cancellationToken);
}
