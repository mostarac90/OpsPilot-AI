using Azure.Messaging.ServiceBus;
using MediatR;
using OpsPilot.Application.Common.Interfaces;
using OpsPilot.Application.Investigations.Commands;
using OpsPilot.Domain.Events;

public sealed class InvestigationWorker(
    ServiceBusProcessor processor,
    IServiceScopeFactory scopeFactory,
    IProcessedMessageRepository processedMessageRepository,
    ILogger<InvestigationWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        processor.ProcessMessageAsync += HandleMessageAsync;
        processor.ProcessErrorAsync += HandleErrorAsync;

        await processor.StartProcessingAsync(stoppingToken);

        try
        {
            await Task.Delay(Timeout.Infinite, stoppingToken);
        }
        catch (OperationCanceledException)
        {
            // Host is shutting down.
        }
    }

    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        await processor.StopProcessingAsync(cancellationToken);
        await base.StopAsync(cancellationToken);
    }

    private async Task HandleMessageAsync(ProcessMessageEventArgs args)
    {
        var incidentEvent = args.Message.Body.ToObjectFromJson<IncidentCreatedEvent>();

        var incidentId = incidentEvent!.IncidentId;

        //Check if the message has already been processed
        var processedMessage = await processedMessageRepository.GetByMessageIdAsync(
            args.Message.MessageId,
            args.CancellationToken);

        if (processedMessage != null)
        {
            logger.LogInformation(
                "Message {MessageId} has already been processed.",
                args.Message.MessageId);

            await args.CompleteMessageAsync(args.Message, args.CancellationToken);
            return;
        }
        else
        {
            //Execute logic and mark the message as processed

            await using var scope = scopeFactory.CreateAsyncScope();
            var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

            await mediator.Send(new CreateInvestigationCommand(incidentId));

            // Complete the message. This will remove it from the queue.
            await args.CompleteMessageAsync(args.Message, args.CancellationToken);
        }
    }

    private Task HandleErrorAsync(ProcessErrorEventArgs args)
    {
        logger.LogError(
            args.Exception,
            "Service Bus error from {EntityPath}.",
            args.EntityPath);

        return Task.CompletedTask;
    }
}
