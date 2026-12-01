using Azure.Messaging.ServiceBus;
using OpsPilot.Application.Common.Interfaces;

namespace OpsPilot.Infrastructure.Messaging;

public sealed class ServiceBusPublisher(
    ServiceBusSender sender) : IMessagePublisher
{
    public async Task PublishAsync(
        string messageId,
        string type,
        string payload,
        CancellationToken cancellationToken)
    {
        var message = new ServiceBusMessage(payload)
        {
            MessageId = messageId,
            Subject = type,
            ContentType = "application/json"
        };

        await sender.SendMessageAsync(
            message,
            cancellationToken);
    }
}